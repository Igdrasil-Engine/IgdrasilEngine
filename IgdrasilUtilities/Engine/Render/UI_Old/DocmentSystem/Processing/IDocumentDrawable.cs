using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing.Drawables;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing;

public interface IDocumentDrawable
{
    public uint BufferShift { get; }
    public uint Size { get; }
    
    public void Draw(DocumentDrawableProcessor processor);
}