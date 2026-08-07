namespace IgdrasilEngine.Engine.AI.Neural.Core.Losses;

/// <summary>
/// Huber loss (smooth L1) - GPU-aware for Float32 tensors.
/// </summary>
public sealed class HuberLoss : ILossFunction
{
    public string Name => "Huber";
    public LossReduction Reduction { get; }
    private readonly float _delta;
    private readonly IGpuMathOps? _gpuOps;

    public HuberLoss(float delta = 1f, LossReduction reduction = LossReduction.Mean, IGpuMathOps? gpuOps = null)
    {
        _delta = delta;
        Reduction = reduction;
        _gpuOps = gpuOps;
    }

    public async Task<float> ComputeLossAsync(
        INeuralTensor predictions,
        INeuralTensor targets,
        CancellationToken cancellationToken = default)
    {
        if (_gpuOps != null && predictions.DataType == NeuralDataType.Float32 && targets.DataType == NeuralDataType.Float32)
        {
            return await ComputeLossGpuAsync(predictions, targets, cancellationToken);
        }

        // CPU fallback
        var pred = await predictions.GetDataAsFloatAsync();
        var tgt = await targets.GetDataAsFloatAsync();

        if (pred.Length != tgt.Length)
            throw new InvalidOperationException("Predictions and targets size mismatch");

        float sum = 0f;
        for (int i = 0; i < pred.Length; i++)
        {
            var diff = pred[i] - tgt[i];
            var abs = System.MathF.Abs(diff);
            if (abs <= _delta)
                sum += 0.5f * diff * diff;
            else
                sum += _delta * (abs - 0.5f * _delta);
        }

        return Reduction switch
        {
            LossReduction.Sum => sum,
            _ => sum / System.MathF.Max(1, pred.Length)
        };
    }

    public async Task<INeuralTensor> ComputeGradientAsync(
        INeuralTensor predictions,
        INeuralTensor targets,
        CancellationToken cancellationToken = default)
    {
        if (_gpuOps != null && predictions.DataType == NeuralDataType.Float32 && targets.DataType == NeuralDataType.Float32)
        {
            return await ComputeGradientGpuAsync(predictions, targets, cancellationToken);
        }

        // CPU fallback
        var pred = await predictions.GetDataAsFloatAsync();
        var tgt = await targets.GetDataAsFloatAsync();

        if (pred.Length != tgt.Length)
            throw new InvalidOperationException("Predictions and targets size mismatch");

        var grad = new float[pred.Length];
        for (int i = 0; i < pred.Length; i++)
        {
            var diff = pred[i] - tgt[i];
            var abs = System.MathF.Abs(diff);
            grad[i] = abs <= _delta ? diff : _delta * System.MathF.Sign(diff);
        }

        if (Reduction == LossReduction.Mean)
        {
            var scale = 1f / System.MathF.Max(1, grad.Length);
            for (int i = 0; i < grad.Length; i++)
                grad[i] *= scale;
        }

        return new SimpleTensor(predictions.Shape, NeuralDataType.Float32, predictions.Device, grad);
    }

    private async Task<float> ComputeLossGpuAsync(
        INeuralTensor predictions,
        INeuralTensor targets,
        CancellationToken cancellationToken)
    {
        // diff = pred - target
        var diff = await _gpuOps!.SubtractAsync(predictions, targets, cancellationToken);

        // absDiff = abs(diff)
        var absDiff = await _gpuOps.AbsAsync(diff, cancellationToken);

        // Create tensors for delta threshold
        var deltaShape = predictions.Shape;
        var deltaTensor = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, deltaShape, _delta, NeuralDataType.Float32, cancellationToken);

        // condition = absDiff <= delta
        var condition = await _gpuOps.LessEqualAsync(absDiff, deltaTensor, cancellationToken);

        // For small errors: 0.5 * diff^2
        var diffSq = await _gpuOps.MultiplyAsync(diff, diff, cancellationToken);
        var halfTensor = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, deltaShape, 0.5f, NeuralDataType.Float32, cancellationToken);
        var smallErrorLoss = await _gpuOps.MultiplyAsync(diffSq, halfTensor, cancellationToken);

        // For large errors: delta * (abs(diff) - 0.5 * delta)
        var halfDelta = 0.5f * _delta;
        var halfDeltaTensor = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, deltaShape, halfDelta, NeuralDataType.Float32, cancellationToken);
        var absDiffMinusHalf = await _gpuOps.SubtractAsync(absDiff, halfDeltaTensor, cancellationToken);
        var deltaScaled = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, deltaShape, _delta, NeuralDataType.Float32, cancellationToken);
        var largeErrorLoss = await _gpuOps.MultiplyAsync(absDiffMinusHalf, deltaScaled, cancellationToken);

        // loss = condition ? smallErrorLoss : largeErrorLoss
        var loss = await _gpuOps.WhereAsync(condition, smallErrorLoss, largeErrorLoss, cancellationToken);

        // Sum and reduce
        var sumLoss = await _gpuOps.SumAsync(loss, axis: null, keepDims: false, cancellationToken);
        var sumData = await sumLoss.GetDataAsFloatAsync();

        return Reduction switch
        {
            LossReduction.Sum => sumData[0],
            _ => sumData[0] / System.MathF.Max(1, predictions.Shape.Aggregate(1, (a, b) => a * b))
        };
    }

    private async Task<INeuralTensor> ComputeGradientGpuAsync(
        INeuralTensor predictions,
        INeuralTensor targets,
        CancellationToken cancellationToken)
    {
        // diff = pred - target
        var diff = await _gpuOps!.SubtractAsync(predictions, targets, cancellationToken);

        // absDiff = abs(diff)
        var absDiff = await _gpuOps.AbsAsync(diff, cancellationToken);

        // Create tensors for delta threshold
        var deltaShape = predictions.Shape;
        var deltaTensor = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, deltaShape, _delta, NeuralDataType.Float32, cancellationToken);

        // condition = absDiff <= delta
        var condition = await _gpuOps.LessEqualAsync(absDiff, deltaTensor, cancellationToken);

        // For small errors: gradient = diff
        var smallGrad = diff;

        // For large errors: gradient = delta * sign(diff)
        // sign = where(diff >= 0, 1, -1)
        var zeroTensor = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, deltaShape, 0f, NeuralDataType.Float32, cancellationToken);
        var posTensor = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, deltaShape, 1f, NeuralDataType.Float32, cancellationToken);
        var negTensor = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, deltaShape, -1f, NeuralDataType.Float32, cancellationToken);

        var signCondition = await _gpuOps.GreaterEqualAsync(diff, zeroTensor, cancellationToken);
        var sign = await _gpuOps.WhereAsync(signCondition, posTensor, negTensor, cancellationToken);

        var deltaScaled = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, deltaShape, _delta, NeuralDataType.Float32, cancellationToken);
        var largeGrad = await _gpuOps.MultiplyAsync(sign, deltaScaled, cancellationToken);

        // grad = condition ? smallGrad : largeGrad
        var grad = await _gpuOps.WhereAsync(condition, smallGrad, largeGrad, cancellationToken);

        // Apply reduction
        if (Reduction == LossReduction.Mean)
        {
            var scale = 1f / System.MathF.Max(1, predictions.Shape.Aggregate(1, (a, b) => a * b));
            var scaleTensor = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, deltaShape, scale, NeuralDataType.Float32, cancellationToken);
            return await _gpuOps.MultiplyAsync(grad, scaleTensor, cancellationToken);
        }

        return grad;
    }
}
