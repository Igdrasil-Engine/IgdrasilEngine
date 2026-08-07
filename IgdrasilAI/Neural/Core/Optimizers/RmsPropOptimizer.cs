using System.Runtime.CompilerServices;

namespace IgdrasilEngine.Engine.AI.Neural.Core.Optimizers;

/// <summary>
/// RMSProp оптимизатор.
/// </summary>
public sealed class RmsPropOptimizer : IOptimizer
{
    private readonly float _alpha;
    private readonly float _epsilon;
    private readonly IGpuMathOps? _gpuOps;
    private readonly Dictionary<INeuralTensor, float[]> _state;
    private readonly Dictionary<INeuralTensor, RmsPropOptimizerState> _gpuStates;

    public string Name => "RMSProp";
    public float LearningRate { get; set; }
    public IReadOnlyDictionary<string, object> Hyperparameters { get; }

    public RmsPropOptimizer(float learningRate = 1e-3f, float alpha = 0.99f, float epsilon = 1e-8f, IGpuMathOps? gpuOps = null)
    {
        LearningRate = learningRate;
        _alpha = alpha;
        _epsilon = epsilon;
        _gpuOps = gpuOps;
        _state = new Dictionary<INeuralTensor, float[]>(ReferenceEqualityComparer<INeuralTensor>.Instance);
        _gpuStates = new Dictionary<INeuralTensor, RmsPropOptimizerState>(ReferenceEqualityComparer<INeuralTensor>.Instance);

        Hyperparameters = new Dictionary<string, object>
        {
            ["alpha"] = alpha,
            ["epsilon"] = epsilon
        };
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _state.Clear();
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
            var gpuState = _gpuStates.TryGetValue(parameters, out var s) ? s : (RmsPropOptimizerState?)null;
            var (updated, newState) = await _gpuOps.ApplyRmsPropAsync(
                parameters,
                gradients,
                LearningRate,
                gpuState,
                _alpha,
                _epsilon,
                cancellationToken);

            try
            {
                var updatedData = await updated.GetDataAsFloatAsync();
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

        if (!_state.TryGetValue(parameters, out var v) || v.Length != paramData.Length)
        {
            v = new float[paramData.Length];
            _state[parameters] = v;
        }

        for (int i = 0; i < paramData.Length; i++)
        {
            v[i] = _alpha * v[i] + (1 - _alpha) * gradData[i] * gradData[i];
            paramData[i] -= LearningRate * gradData[i] / (System.MathF.Sqrt(v[i]) + _epsilon);
        }

        await parameters.SetDataAsync(paramData);
    }

    public Task ResetStateAsync(CancellationToken cancellationToken = default)
    {
        _state.Clear();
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
