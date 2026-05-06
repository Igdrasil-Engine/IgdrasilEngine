namespace IgdrasilEngine.Engine.AI.Neural.Core;

/// <summary>
/// API для математических операций на GPU
/// </summary>
public interface IGpuMathOps
{
    /// <summary>
    /// Матричное умножение: result = A @ B
    /// </summary>
    Task<INeuralTensor> MatMulAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Поэлементное сложение: result = a + b
    /// </summary>
    Task<INeuralTensor> AddAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Поэлементное вычитание: result = a - b
    /// </summary>
    Task<INeuralTensor> SubtractAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Поэлементное умножение: result = a * b
    /// </summary>
    Task<INeuralTensor> MultiplyAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Поэлементное деление: result = a / b
    /// </summary>
    Task<INeuralTensor> DivideAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Softmax: exp(x) / sum(exp(x))
    /// </summary>
    /// <param name="tensor">Входной тензор</param>
    /// <param name="axis">Ось для применения softmax (-1 = последняя)</param>
    /// <param name="cancellationToken">Token for cancellation</param>
    Task<INeuralTensor> SoftmaxAsync(INeuralTensor tensor, int axis = -1, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Layer Normalization
    /// </summary>
    /// <param name="tensor">Входной тензор</param>
    /// <param name="normalizedShape">Размерность для нормализации</param>
    /// <param name="epsilon">Малая константа для численной стабильности</param>
    /// <param name="cancellationToken">Token for cancellation</param>
    Task<INeuralTensor> LayerNormAsync(INeuralTensor tensor, int[] normalizedShape, float epsilon = 1e-5f, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// ReLU activation: max(0, x)
    /// </summary>
    Task<INeuralTensor> ReluAsync(INeuralTensor tensor, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// GELU activation (Gaussian Error Linear Unit)
    /// </summary>
    Task<INeuralTensor> GeluAsync(INeuralTensor tensor, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Transpose: меняет местами оси
    /// </summary>
    /// <param name="tensor">Входной тензор</param>
    /// <param name="axis0">Первая ось</param>
    /// <param name="axis1">Вторая ось</param>
    /// <param name="cancellationToken">Token for cancellation</param>
    Task<INeuralTensor> TransposeAsync(INeuralTensor tensor, int axis0, int axis1, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Reshape: изменяет форму тензора
    /// </summary>
    Task<INeuralTensor> ReshapeAsync(INeuralTensor tensor, int[] newShape, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Concatenate: объединяет тензоры по указанной оси
    /// </summary>
    Task<INeuralTensor> ConcatenateAsync(INeuralTensor[] tensors, int axis, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Sum: суммирование по оси
    /// </summary>
    /// <param name="tensor">Входной тензор</param>
    /// <param name="axis">Ось для суммирования (null = все элементы)</param>
    /// <param name="keepDims">Сохранять ли размерность</param>
    /// <param name="cancellationToken">Token for cancellation</param>
    Task<INeuralTensor> SumAsync(INeuralTensor tensor, int? axis = null, bool keepDims = false, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Mean: среднее значение по оси
    /// </summary>
    /// <param name="tensor">Входной тензор</param>
    /// <param name="axis">Ось для усреднения (null = все элементы)</param>
    /// <param name="keepDims">Сохранять ли размерность</param>
    /// <param name="cancellationToken">Token for cancellation</param>
    Task<INeuralTensor> MeanAsync(INeuralTensor tensor, int? axis = null, bool keepDims = false, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Создать тензор заполненный нулями
    /// </summary>
    Task<INeuralTensor> ZerosAsync(int[] shape, NeuralDataType dataType = NeuralDataType.Float32, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Создать тензор заполненный единицами
    /// </summary>
    Task<INeuralTensor> OnesAsync(int[] shape, NeuralDataType dataType = NeuralDataType.Float32, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Создать тензор со случайными значениями из нормального распределения
    /// </summary>
    Task<INeuralTensor> RandnAsync(int[] shape, float mean = 0f, float std = 1f, NeuralDataType dataType = NeuralDataType.Float32, CancellationToken cancellationToken = default);

    /// <summary>
    /// Поэлементная экспонента
    /// </summary>
    Task<INeuralTensor> ExpAsync(INeuralTensor tensor, CancellationToken cancellationToken = default) =>
        GpuMathFallback.ElementwiseUnaryAsync(this, tensor, System.MathF.Exp, cancellationToken);

    /// <summary>
    /// Поэлементный логарифм
    /// </summary>
    Task<INeuralTensor> LogAsync(INeuralTensor tensor, CancellationToken cancellationToken = default) =>
        GpuMathFallback.ElementwiseUnaryAsync(this, tensor, x => System.MathF.Log(System.MathF.Max(x, 1e-12f)), cancellationToken);

    /// <summary>
    /// Поэлементный квадратный корень
    /// </summary>
    Task<INeuralTensor> SqrtAsync(INeuralTensor tensor, CancellationToken cancellationToken = default) =>
        GpuMathFallback.ElementwiseUnaryAsync(this, tensor, x => System.MathF.Sqrt(System.MathF.Max(x, 0f)), cancellationToken);

    /// <summary>
    /// Поэлементная степень
    /// </summary>
    Task<INeuralTensor> PowAsync(INeuralTensor tensor, float power, CancellationToken cancellationToken = default) =>
        GpuMathFallback.ElementwiseUnaryAsync(this, tensor, x => System.MathF.Pow(x, power), cancellationToken);

    /// <summary>
    /// Поэлементное абсолютное значение
    /// </summary>
    Task<INeuralTensor> AbsAsync(INeuralTensor tensor, CancellationToken cancellationToken = default) =>
        GpuMathFallback.ElementwiseUnaryAsync(this, tensor, System.MathF.Abs, cancellationToken);

    /// <summary>
    /// Условный выбор: result = condition ? trueVal : falseVal (поэлементно)
    /// </summary>
    /// <param name="condition">Булев тензор условия</param>
    /// <param name="trueVal">Значение если true</param>
    /// <param name="falseVal">Значение если false</param>
    /// <param name="cancellationToken">Token for cancellation</param>
    Task<INeuralTensor> WhereAsync(INeuralTensor condition, INeuralTensor trueVal, INeuralTensor falseVal, CancellationToken cancellationToken = default);

    /// <summary>
    /// Поэлементное сравнение: result[i] = a[i] меньше или равно b[i]
    /// </summary>
    Task<INeuralTensor> LessEqualAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default);

    /// <summary>
    /// Поэлементное сравнение: result[i] = a[i] больше или равно b[i]
    /// </summary>
    Task<INeuralTensor> GreaterEqualAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default);

    /// <summary>
    /// SGD шаг оптимизации. Если бэкенд не переопределил метод, используется композиция операций.
    /// </summary>
    async Task<(INeuralTensor Parameters, SgdOptimizerState State)> ApplySgdAsync(
        INeuralTensor parameters,
        INeuralTensor gradients,
        float learningRate,
        SgdOptimizerState? state = null,
        float momentum = 0f,
        CancellationToken cancellationToken = default)
    {
        var shape = parameters.Shape;
        var lrTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, learningRate, NeuralDataType.Float32, cancellationToken);

        if (momentum > 0f)
        {
            var velocity = state?.Velocity ?? await ZerosAsync(shape, NeuralDataType.Float32, cancellationToken);
            var momentumTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, momentum, NeuralDataType.Float32, cancellationToken);
            var scaledV = await MultiplyAsync(velocity, momentumTensor, cancellationToken);
            var newV = await AddAsync(scaledV, gradients, cancellationToken);
            var delta = await MultiplyAsync(newV, lrTensor, cancellationToken);
            var updated = await SubtractAsync(parameters, delta, cancellationToken);

            return (updated, new SgdOptimizerState(newV));
        }

        var deltaNoMom = await MultiplyAsync(gradients, lrTensor, cancellationToken);
        var updatedNoMom = await SubtractAsync(parameters, deltaNoMom, cancellationToken);
        return (updatedNoMom, new SgdOptimizerState(null));
    }

    /// <summary>
    /// Adam шаг оптимизации. Если бэкенд не переопределил метод, используется композиция операций.
    /// </summary>
    async Task<(INeuralTensor Parameters, AdamOptimizerState State)> ApplyAdamAsync(
        INeuralTensor parameters,
        INeuralTensor gradients,
        float learningRate,
        AdamOptimizerState? state = null,
        float beta1 = 0.9f,
        float beta2 = 0.999f,
        float epsilon = 1e-8f,
        CancellationToken cancellationToken = default)
    {
        var shape = parameters.Shape;
        var m = state?.M ?? await ZerosAsync(shape, NeuralDataType.Float32, cancellationToken);
        var v = state?.V ?? await ZerosAsync(shape, NeuralDataType.Float32, cancellationToken);
        var t = (state?.T ?? 0) + 1;

        var beta1Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, beta1, NeuralDataType.Float32, cancellationToken);
        var beta2Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, beta2, NeuralDataType.Float32, cancellationToken);
        var oneMinusBeta1Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, 1f - beta1, NeuralDataType.Float32, cancellationToken);
        var oneMinusBeta2Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, 1f - beta2, NeuralDataType.Float32, cancellationToken);

        var m1 = await MultiplyAsync(m, beta1Tensor, cancellationToken);
        var m2 = await MultiplyAsync(gradients, oneMinusBeta1Tensor, cancellationToken);
        var newM = await AddAsync(m1, m2, cancellationToken);

        var g2 = await MultiplyAsync(gradients, gradients, cancellationToken);
        var v1 = await MultiplyAsync(v, beta2Tensor, cancellationToken);
        var v2 = await MultiplyAsync(g2, oneMinusBeta2Tensor, cancellationToken);
        var newV = await AddAsync(v1, v2, cancellationToken);

        var biasCorr1 = 1f - System.MathF.Pow(beta1, t);
        var biasCorr2 = 1f - System.MathF.Pow(beta2, t);

        var biasCorr1Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, biasCorr1, NeuralDataType.Float32, cancellationToken);
        var biasCorr2Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, biasCorr2, NeuralDataType.Float32, cancellationToken);

        var mHat = await DivideAsync(newM, biasCorr1Tensor, cancellationToken);
        var vHat = await DivideAsync(newV, biasCorr2Tensor, cancellationToken);

        var sqrtV = await SqrtAsync(vHat, cancellationToken);
        var epsTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, epsilon, NeuralDataType.Float32, cancellationToken);
        var denom = await AddAsync(sqrtV, epsTensor, cancellationToken);

        var lrTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, learningRate, NeuralDataType.Float32, cancellationToken);
        var step = await DivideAsync(mHat, denom, cancellationToken);
        var scaledStep = await MultiplyAsync(step, lrTensor, cancellationToken);
        var updated = await SubtractAsync(parameters, scaledStep, cancellationToken);

        return (updated, new AdamOptimizerState(newM, newV, t));
    }

    /// <summary>
    /// AdamW шаг оптимизации. Если бэкенд не переопределил метод, используется композиция операций.
    /// </summary>
    async Task<(INeuralTensor Parameters, AdamWOptimizerState State)> ApplyAdamWAsync(
        INeuralTensor parameters,
        INeuralTensor gradients,
        float learningRate,
        AdamWOptimizerState? state = null,
        float beta1 = 0.9f,
        float beta2 = 0.999f,
        float epsilon = 1e-8f,
        float weightDecay = 0.01f,
        CancellationToken cancellationToken = default)
    {
        var shape = parameters.Shape;
        var m = state?.M ?? await ZerosAsync(shape, NeuralDataType.Float32, cancellationToken);
        var v = state?.V ?? await ZerosAsync(shape, NeuralDataType.Float32, cancellationToken);
        var t = (state?.T ?? 0) + 1;

        // decoupled weight decay: p = p - lr * wd * p
        var wdTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, learningRate * weightDecay, NeuralDataType.Float32, cancellationToken);
        var wdDelta = await MultiplyAsync(parameters, wdTensor, cancellationToken);
        var decayed = await SubtractAsync(parameters, wdDelta, cancellationToken);

        var beta1Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, beta1, NeuralDataType.Float32, cancellationToken);
        var beta2Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, beta2, NeuralDataType.Float32, cancellationToken);
        var oneMinusBeta1Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, 1f - beta1, NeuralDataType.Float32, cancellationToken);
        var oneMinusBeta2Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, 1f - beta2, NeuralDataType.Float32, cancellationToken);

        var m1 = await MultiplyAsync(m, beta1Tensor, cancellationToken);
        var m2 = await MultiplyAsync(gradients, oneMinusBeta1Tensor, cancellationToken);
        var newM = await AddAsync(m1, m2, cancellationToken);

        var g2 = await MultiplyAsync(gradients, gradients, cancellationToken);
        var v1 = await MultiplyAsync(v, beta2Tensor, cancellationToken);
        var v2 = await MultiplyAsync(g2, oneMinusBeta2Tensor, cancellationToken);
        var newV = await AddAsync(v1, v2, cancellationToken);

        var biasCorr1 = 1f - System.MathF.Pow(beta1, t);
        var biasCorr2 = 1f - System.MathF.Pow(beta2, t);

        var biasCorr1Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, biasCorr1, NeuralDataType.Float32, cancellationToken);
        var biasCorr2Tensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, biasCorr2, NeuralDataType.Float32, cancellationToken);

        var mHat = await DivideAsync(newM, biasCorr1Tensor, cancellationToken);
        var vHat = await DivideAsync(newV, biasCorr2Tensor, cancellationToken);

        var sqrtV = await SqrtAsync(vHat, cancellationToken);
        var epsTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, epsilon, NeuralDataType.Float32, cancellationToken);
        var denom = await AddAsync(sqrtV, epsTensor, cancellationToken);

        var lrTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, learningRate, NeuralDataType.Float32, cancellationToken);
        var step = await DivideAsync(mHat, denom, cancellationToken);
        var scaledStep = await MultiplyAsync(step, lrTensor, cancellationToken);
        var updated = await SubtractAsync(decayed, scaledStep, cancellationToken);

        return (updated, new AdamWOptimizerState(newM, newV, t));
    }

    /// <summary>
    /// RMSProp шаг оптимизации. Если бэкенд не переопределил метод, используется композиция операций.
    /// </summary>
    async Task<(INeuralTensor Parameters, RmsPropOptimizerState State)> ApplyRmsPropAsync(
        INeuralTensor parameters,
        INeuralTensor gradients,
        float learningRate,
        RmsPropOptimizerState? state = null,
        float alpha = 0.99f,
        float epsilon = 1e-8f,
        CancellationToken cancellationToken = default)
    {
        var shape = parameters.Shape;
        var v = state?.V ?? await ZerosAsync(shape, NeuralDataType.Float32, cancellationToken);

        var alphaTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, alpha, NeuralDataType.Float32, cancellationToken);
        var oneMinusAlphaTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, 1f - alpha, NeuralDataType.Float32, cancellationToken);

        var g2 = await MultiplyAsync(gradients, gradients, cancellationToken);
        var v1 = await MultiplyAsync(v, alphaTensor, cancellationToken);
        var v2 = await MultiplyAsync(g2, oneMinusAlphaTensor, cancellationToken);
        var newV = await AddAsync(v1, v2, cancellationToken);

        var sqrtV = await SqrtAsync(newV, cancellationToken);
        var epsTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, epsilon, NeuralDataType.Float32, cancellationToken);
        var denom = await AddAsync(sqrtV, epsTensor, cancellationToken);

        var lrTensor = await GpuTensorUtils.CreateFilledTensorAsync(this, shape, learningRate, NeuralDataType.Float32, cancellationToken);
        var step = await DivideAsync(gradients, denom, cancellationToken);
        var scaledStep = await MultiplyAsync(step, lrTensor, cancellationToken);
        var updated = await SubtractAsync(parameters, scaledStep, cancellationToken);

        return (updated, new RmsPropOptimizerState(newV));
    }
}

/// <summary>
/// Состояние SGD оптимизатора
/// </summary>
public readonly record struct SgdOptimizerState(INeuralTensor? Velocity);

/// <summary>
/// Состояние Adam оптимизатора
/// </summary>
public readonly record struct AdamOptimizerState(INeuralTensor M, INeuralTensor V, long T);

/// <summary>
/// Состояние AdamW оптимизатора
/// </summary>
public readonly record struct AdamWOptimizerState(INeuralTensor M, INeuralTensor V, long T);

/// <summary>
/// Состояние RMSProp оптимизатора
/// </summary>
public readonly record struct RmsPropOptimizerState(INeuralTensor V);
