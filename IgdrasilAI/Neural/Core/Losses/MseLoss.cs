namespace IgdrasilEngine.Engine.AI.Neural.Core.Losses;

/// <summary>
/// Mean Squared Error (MSE) loss.
/// </summary>
public sealed class MseLoss : ILossFunction
{
    public string Name => "MSE";
    public LossReduction Reduction { get; }
    private readonly IGpuMathOps? _gpuOps;

    public MseLoss(LossReduction reduction = LossReduction.Mean, IGpuMathOps? gpuOps = null)
    {
        Reduction = reduction;
        _gpuOps = gpuOps;
    }

    public async Task<float> ComputeLossAsync(
        INeuralTensor predictions,
        INeuralTensor targets,
        CancellationToken cancellationToken = default)
    {
        if (_gpuOps != null &&
            predictions.DataType == NeuralDataType.Float32 &&
            targets.DataType == NeuralDataType.Float32)
        {
            var diff = await _gpuOps.SubtractAsync(predictions, targets, cancellationToken);
            var sq = await _gpuOps.MultiplyAsync(diff, diff, cancellationToken);

            if (Reduction == LossReduction.Sum)
            {
                var sumTensor = await _gpuOps.SumAsync(sq, null, false, cancellationToken);
                var sumData = await sumTensor.GetDataAsFloatAsync();
                return sumData.Length > 0 ? sumData[0] : 0f;
            }
            else
            {
                var meanTensor = await _gpuOps.MeanAsync(sq, null, false, cancellationToken);
                var meanData = await meanTensor.GetDataAsFloatAsync();
                return meanData.Length > 0 ? meanData[0] : 0f;
            }
        }

        var pred = await predictions.GetDataAsFloatAsync();
        var tgt = await targets.GetDataAsFloatAsync();

        if (pred.Length != tgt.Length)
            throw new InvalidOperationException("Predictions and targets size mismatch");

        float sum = 0f;
        for (int i = 0; i < pred.Length; i++)
        {
            var diff = pred[i] - tgt[i];
            sum += diff * diff;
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
        if (_gpuOps != null &&
            predictions.DataType == NeuralDataType.Float32 &&
            targets.DataType == NeuralDataType.Float32)
        {
            var diff = await _gpuOps.SubtractAsync(predictions, targets, cancellationToken);
            var count = GpuTensorUtils.GetElementCount(predictions.Shape);
            var gpuScale = Reduction == LossReduction.Sum ? 2f : 2f / System.MathF.Max(1, count);
            var scaleTensor = await GpuTensorUtils.CreateFilledTensorAsync(_gpuOps, predictions.Shape, gpuScale, NeuralDataType.Float32, cancellationToken);
            return await _gpuOps.MultiplyAsync(diff, scaleTensor, cancellationToken);
        }

        var pred = await predictions.GetDataAsFloatAsync();
        var tgt = await targets.GetDataAsFloatAsync();

        if (pred.Length != tgt.Length)
            throw new InvalidOperationException("Predictions and targets size mismatch");

        var grad = new float[pred.Length];
        var scale = Reduction == LossReduction.Sum ? 2f : 2f / System.MathF.Max(1, pred.Length);

        for (int i = 0; i < pred.Length; i++)
        {
            grad[i] = scale * (pred[i] - tgt[i]);
        }

        return new SimpleTensor(predictions.Shape, NeuralDataType.Float32, predictions.Device, grad);
    }
}
