using System.Runtime.CompilerServices;

namespace IgdrasilEngine.Engine.AI.Neural.Core.Optimizers;

/// <summary>
/// AdamW оптимизатор (decoupled weight decay).
/// </summary>
public sealed class AdamWOptimizer : IOptimizer
{
    private readonly float _beta1;
    private readonly float _beta2;
    private readonly float _epsilon;
    private readonly float _weightDecay;
    private readonly IGpuMathOps? _gpuOps;
    private long _t;

    private readonly Dictionary<INeuralTensor, AdamState> _state;
    private readonly Dictionary<INeuralTensor, AdamWOptimizerState> _gpuStates;

    public string Name => "AdamW";
    public float LearningRate { get; set; }
    public IReadOnlyDictionary<string, object> Hyperparameters { get; }

    public AdamWOptimizer(
        float learningRate = 1e-3f,
        float beta1 = 0.9f,
        float beta2 = 0.999f,
        float epsilon = 1e-8f,
        float weightDecay = 0.01f,
        IGpuMathOps? gpuOps = null)
    {
        LearningRate = learningRate;
        _beta1 = beta1;
        _beta2 = beta2;
        _epsilon = epsilon;
        _weightDecay = weightDecay;
        _gpuOps = gpuOps;
        _t = 0;
        _state = new Dictionary<INeuralTensor, AdamState>(ReferenceEqualityComparer<INeuralTensor>.Instance);
        _gpuStates = new Dictionary<INeuralTensor, AdamWOptimizerState>(ReferenceEqualityComparer<INeuralTensor>.Instance);

        Hyperparameters = new Dictionary<string, object>
        {
            ["beta1"] = beta1,
            ["beta2"] = beta2,
            ["epsilon"] = epsilon,
            ["weightDecay"] = weightDecay
        };
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _state.Clear();
        _gpuStates.Clear();
        _t = 0;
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
            var gpuState = _gpuStates.TryGetValue(parameters, out var s) ? s : (AdamWOptimizerState?)null;
            var (updated, newState) = await _gpuOps.ApplyAdamWAsync(
                parameters,
                gradients,
                LearningRate,
                gpuState,
                _beta1,
                _beta2,
                _epsilon,
                _weightDecay,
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

        if (!_state.TryGetValue(parameters, out var state) || state.M.Length != paramData.Length)
        {
            state = new AdamState(paramData.Length);
            _state[parameters] = state;
        }

        _t++;
        var biasCorrection1 = 1f - System.MathF.Pow(_beta1, _t);
        var biasCorrection2 = 1f - System.MathF.Pow(_beta2, _t);

        for (int i = 0; i < paramData.Length; i++)
        {
            // decoupled weight decay
            paramData[i] -= LearningRate * _weightDecay * paramData[i];

            state.M[i] = _beta1 * state.M[i] + (1 - _beta1) * gradData[i];
            state.V[i] = _beta2 * state.V[i] + (1 - _beta2) * gradData[i] * gradData[i];

            var mHat = state.M[i] / biasCorrection1;
            var vHat = state.V[i] / biasCorrection2;

            paramData[i] -= LearningRate * mHat / (System.MathF.Sqrt(vHat) + _epsilon);
        }

        await parameters.SetDataAsync(paramData);
    }

    public Task ResetStateAsync(CancellationToken cancellationToken = default)
    {
        _state.Clear();
        _gpuStates.Clear();
        _t = 0;
        return Task.CompletedTask;
    }

    private sealed class AdamState
    {
        public float[] M { get; }
        public float[] V { get; }

        public AdamState(int size)
        {
            M = new float[size];
            V = new float[size];
        }
    }

    private sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T>
        where T : class
    {
        public static readonly ReferenceEqualityComparer<T> Instance = new();

        public bool Equals(T? x, T? y) => ReferenceEquals(x, y);

        public int GetHashCode(T obj) => RuntimeHelpers.GetHashCode(obj);
    }
}
