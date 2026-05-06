namespace IgdrasilEngine.Engine.AI.Neural.Core.Losses;

/// <summary>
/// Cross Entropy loss для классификации.
/// Поддерживает цель как индекс класса (Int32) или как one-hot (Float32).
/// </summary>
public sealed class CrossEntropyLoss : ILossFunction
{
    public string Name => "CrossEntropy";
    public LossReduction Reduction { get; }
    private readonly IGpuMathOps? _gpuOps;

    public CrossEntropyLoss(LossReduction reduction = LossReduction.Mean, IGpuMathOps? gpuOps = null)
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
            var probsGpu = await _gpuOps.SoftmaxAsync(predictions, -1, cancellationToken);
            var logProbs = await _gpuOps.LogAsync(probsGpu, cancellationToken);
            var mul = await _gpuOps.MultiplyAsync(targets, logProbs, cancellationToken);
            var sumTensor = await _gpuOps.SumAsync(mul, null, false, cancellationToken);
            var sumData = await sumTensor.GetDataAsFloatAsync();
            var sumGpu = sumData.Length > 0 ? sumData[0] : 0f;
            var loss = -sumGpu;

            if (Reduction == LossReduction.Mean)
            {
                var count = GpuTensorUtils.GetElementCount(predictions.Shape);
                loss /= System.MathF.Max(1, count);
            }

            return loss;
        }

        var logits = await predictions.GetDataAsFloatAsync();
        var probs = Softmax(logits);

        if (targets.DataType == NeuralDataType.Int32 || targets.DataType == NeuralDataType.Int64)
        {
            var labels = await targets.GetDataAsIntAsync();
            var label = labels.Length > 0 ? labels[0] : 0;
            label = System.Math.Clamp(label, 0, probs.Length - 1);
            var loss = -System.MathF.Log(System.MathF.Max(probs[label], 1e-12f));
            return loss;
        }

        var tgt = await targets.GetDataAsFloatAsync();
        if (tgt.Length != probs.Length)
            throw new InvalidOperationException("Targets and predictions size mismatch");

        float sum = 0f;
        for (int i = 0; i < probs.Length; i++)
        {
            sum += -tgt[i] * System.MathF.Log(System.MathF.Max(probs[i], 1e-12f));
        }

        return Reduction switch
        {
            LossReduction.Sum => sum,
            _ => sum / System.MathF.Max(1, probs.Length)
        };
    }

    public async Task<INeuralTensor> ComputeGradientAsync(
        INeuralTensor predictions,
        INeuralTensor targets,
        CancellationToken cancellationToken = default)
    {
        var logits = await predictions.GetDataAsFloatAsync();
        var probs = Softmax(logits);

        var grad = probs.ToArray();

        if (targets.DataType == NeuralDataType.Int32 || targets.DataType == NeuralDataType.Int64)
        {
            var labels = await targets.GetDataAsIntAsync();
            var label = labels.Length > 0 ? labels[0] : 0;
            label = System.Math.Clamp(label, 0, probs.Length - 1);
            grad[label] -= 1f;
        }
        else
        {
            var tgt = await targets.GetDataAsFloatAsync();
            if (tgt.Length != probs.Length)
                throw new InvalidOperationException("Targets and predictions size mismatch");

            for (int i = 0; i < grad.Length; i++)
            {
                grad[i] -= tgt[i];
            }
        }

        if (Reduction == LossReduction.Mean)
        {
            var scale = 1f / System.MathF.Max(1, grad.Length);
            for (int i = 0; i < grad.Length; i++)
                grad[i] *= scale;
        }

        return new SimpleTensor(predictions.Shape, NeuralDataType.Float32, predictions.Device, grad);
    }

    private static float[] Softmax(float[] logits)
    {
        var max = logits.Max();
        var exps = new float[logits.Length];
        float sum = 0f;

        for (int i = 0; i < logits.Length; i++)
        {
            exps[i] = System.MathF.Exp(logits[i] - max);
            sum += exps[i];
        }

        if (sum <= 0f)
            return exps.Select(_ => 1f / logits.Length).ToArray();

        for (int i = 0; i < exps.Length; i++)
        {
            exps[i] /= sum;
        }

        return exps;
    }
}
