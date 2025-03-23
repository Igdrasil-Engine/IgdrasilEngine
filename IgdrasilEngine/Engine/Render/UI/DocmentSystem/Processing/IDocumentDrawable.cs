using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing.Drawables;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing;

public interface IDocumentDrawable
{
    public uint BufferShift { get; }
    public uint Size { get; }
    
    public void Draw(DocumentDrawableProcessor processor);
}