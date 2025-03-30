namespace IgdrasilEngine.Engine.AstraBaker.PathTracing;

public class PathTracingShader
{
    public string RayDistributionFunction { get; }
    public string ColorFunction { get; }

    public PathTracingShader(string rayDistributionFunction, string colorFunction)
    {
        RayDistributionFunction = rayDistributionFunction;
        ColorFunction = colorFunction;
    }
}