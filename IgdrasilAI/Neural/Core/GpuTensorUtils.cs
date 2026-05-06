namespace IgdrasilEngine.Engine.AI.Neural.Core;

/// <summary>
/// Вспомогательные утилиты для работы с GPU тензорами.
/// </summary>
internal static class GpuTensorUtils
{
    public static int GetElementCount(int[] shape)
    {
        if (shape == null || shape.Length == 0)
            return 0;

        return shape.Aggregate(1, (a, b) => a * b);
    }

    public static async Task<INeuralTensor> CreateFilledTensorAsync(
        IGpuMathOps ops,
        int[] shape,
        float value,
        NeuralDataType dataType = NeuralDataType.Float32,
        CancellationToken cancellationToken = default)
    {
        if (dataType != NeuralDataType.Float32)
            throw new NotSupportedException("GpuTensorUtils currently supports Float32 only");

        var tensor = await ops.ZerosAsync(shape, dataType, cancellationToken);
        var count = GetElementCount(shape);
        var data = new float[count];
        Array.Fill(data, value);
        await tensor.SetDataAsync(data);
        return tensor;
    }
}

internal static class GpuMathFallback
{
    public static async Task<INeuralTensor> ElementwiseUnaryAsync(
        IGpuMathOps ops,
        INeuralTensor tensor,
        Func<float, float> fn,
        CancellationToken cancellationToken = default)
    {
        if (tensor.DataType != NeuralDataType.Float32)
            throw new NotSupportedException("ElementwiseUnaryAsync supports Float32 only");

        var data = await tensor.GetDataAsFloatAsync();
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = fn(data[i]);
        }

        var result = await ops.ZerosAsync(tensor.Shape, NeuralDataType.Float32, cancellationToken);
        await result.SetDataAsync(data);
        return result;
    }
}
