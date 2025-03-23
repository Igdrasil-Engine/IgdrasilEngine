using IgdrasilEngine.Engine.Graphics.Core;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing.Drawables;

public class DocumentImageDrawable : IDocumentDrawable
{
    public uint BufferShift { get; }
    public uint Size { get; }
    public void Draw(DocumentDrawableProcessor processor)
    {
        throw new NotImplementedException();
    }
}