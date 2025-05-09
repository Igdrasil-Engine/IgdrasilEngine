namespace IgdrasilEngine.Engine.Graphics.Advanced.Engines;

public class SamplingShader(string raySamplingShader, string colorSamplingShader)
{
    public string RaySamplingShader { get; } = raySamplingShader;
    public string ColorSamplingShader { get; } = colorSamplingShader;
}