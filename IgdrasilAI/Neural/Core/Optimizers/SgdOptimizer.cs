using System.Runtime.CompilerServices;

namespace IgdrasilEngine.Engine.AI.Neural.Core.Optimizers;

/// <summary>
/// Стохастический градиентный спуск (SGD) с опциональным momentum.
/// </summary>
public sealed class SgdOptimizer : IOptimizer
{
    private readonly float _momentum;
    private readonly bool _useMomentum;
    private readonly IGpuMathOps? _gpuOps;
    private readonly Dictionary<INeuralTensor, float[]> _velocity;
    private readonly Dictionary<INeuralTensor, SgdOptimizerState> _gpuStates;

    public string Name => "SGD";
    public float LearningRate { get; set; }
    public IReadOnlyDictionary<string, object> Hyperparameters { get; }

    public SgdOptimizer(float learningRate = 1e-3f, float momentum = 0f, IGpuMathOps? gpuOps = null)
    {
        LearningRate = learningRate;
        _momentum = momentum;
        _useMomentum = momentum > 0f;
        _gpuOps = gpuOps;
        _velocity = new Dictionary<INeuralTensor, float[]>(ReferenceEqualityComparer<INeuralTensor>.Instance);
        _gpuStates = new Dictionary<INeuralTensor, SgdOptimizerState>(ReferenceEqualityComparer<INeuralTensor>.Instance);
        Hyperparameters = new Dictionary<string, object>
        {
            ["momentum"] = momentum
        };
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _velocity.Clear();
        _gpuStates.Clear();
        return Task.CompletedTask;
    }

    public async Task ApplyGradientsAsync(
        INeuralTensor parameters,
        INeuralTensor gradients,
        CancellationToken cancellationToken = default)
    {
        if (_gpuOps != null &&
            parameters.DataType == NeuralDataType.Float32 &&
            gradients.DataType == NeuralDataType.Float32)
        {
            var state = _gpuStates.TryGetValue(parameters, out var s) ? s : (SgdOptimizerState?)null;
            var (updated, newState) = await _gpuOps.ApplySgdAsync(
                parameters,
                gradients,
                LearningRate,
                state,
                _momentum,
                cancellationToken);

            var updatedData = await updated.GetDataAsFloatAsync();
            try
            {
                await parameters.SetDataAsync(updatedData);
            }
            catch (NotSupportedException)
            {
                // Backend may already apply updates in-place
            }
            _gpuStates[parameters] = newState;
            return;
        }

        var paramData = await parameters.GetDataAsFloatAsync();
        var gradData = await gradients.GetDataAsFloatAsync();

        if (paramData.Length != gradData.Length)
            throw new InvalidOperationException("Parameters and gradients size mismatch");

        if (_useMomentum)
        {
            if (!_velocity.TryGetValue(parameters, out var v) || v.Length != paramData.Length)
            {
                v = new float[paramData.Length];
                _velocity[parameters] = v;
            }

            for (int i = 0; i < paramData.Length; i++)
            {
                v[i] = _momentum * v[i] + gradData[i];
                paramData[i] -= LearningRate * v[i];
            }
        }
        else
        {
            for (int i = 0; i < paramData.Length; i++)
            {
                paramData[i] -= LearningRate * gradData[i];
            }
        }

        await parameters.SetDataAsync(paramData);
    }


    public Task ResetStateAsync(CancellationToken cancellationToken = default)
    {
        _velocity.Clear();
        _gpuStates.Clear();
        return Task.CompletedTask;
    }

    private sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T>
        where T : class
    {
        public static readonly ReferenceEqualityComparer<T> Instance = new();

        public bool Equals(T? x, T? y) => ReferenceEquals(x, y);

        public int GetHashCode(T obj) => RuntimeHelpers.GetHashCode(obj);
    }
}
