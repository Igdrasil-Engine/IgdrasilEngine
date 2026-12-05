using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Render.UI.Rendering;

namespace IgdrasilEngine.Engine.Render.UI.Forge;

/// <summary>Records glyph draws for a text command using a Forge UI renderer.</summary>
public interface IForgeUiTextRenderer
{
    /// <summary>Queues the command's glyphs in the active frame.</summary>
    void DrawText(ForgeFrame frame, UiDrawTextCommand command, uint width, uint height, ForgeUiRenderer renderer);
}
