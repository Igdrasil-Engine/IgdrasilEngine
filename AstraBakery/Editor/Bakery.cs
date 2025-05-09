using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Advanced;
using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Editor;

public class Bakery(IRenderEngine renderEngine)
{
    public IRenderEngine RenderEngine { get; set; } = renderEngine;

    public GlobalIllumination BakeGlobalIllumination(RenderScene scene)
    {
        throw new NotImplementedException();
    }
    public RawImage[] BakeGeometry(RenderScene scene)
    {
        throw new NotImplementedException();
    }
}