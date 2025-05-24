namespace IgdrasilEngine.Engine.Graphics.Advanced;

public class SamplingShader(string raySamplingShader, string colorSamplingShader)
{
    public string RaySamplingShader { get; } = raySamplingShader;
    public string ColorSamplingShader { get; } = colorSamplingShader;
}