namespace IgdrasilEngine.Engine.Math.Transforms;

public static class TransformUtils
{
    public static float TimeFromSampleRate(int arraySize, int sampleRate) => (float) arraySize / sampleRate;
    public static float TransformFrequencyFromIndex(int index, float time) => index / time;
}