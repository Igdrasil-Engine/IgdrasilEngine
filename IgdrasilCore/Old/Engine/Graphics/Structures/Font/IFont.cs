using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.IO;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Structures.Font;

public interface IFont : ISerialiable
{
    public void Draw(Text text, RenderContext context, RenderState state);
    public Box2 GetBounds(string text);
}