using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render.UI.Layout;
using IgdrasilEngine.Engine.Render.UI.Rendering;

namespace IgdrasilEngine.Engine.Render.UI.Forge;

/// <summary>
/// Translates backend-neutral UI draw commands into ordered Forge draws. The supplied material must use a UI shader,
/// disable depth testing/writes, and enable premultiplied-alpha blending.
/// </summary>
public sealed class ForgeUiRenderer : IDisposable
{
    private readonly ForgeContext _context;
    private readonly ForgeMesh _quad;
    private readonly ForgeMaterial _material;
    private readonly ForgeTexture _white;
    private readonly IForgeUiImageResolver? _images;
    private readonly IForgeUiTextRenderer? _text;

    /// <summary>Creates an ordered Forge UI command adapter.</summary>
    public ForgeUiRenderer(ForgeContext context, ForgeMaterial material, IForgeUiImageResolver? images = null,
        IForgeUiTextRenderer? text = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _material = material ?? throw new ArgumentNullException(nameof(material));
        _images = images;
        _text = text;
        _quad = context.CreateMesh(
        [
            new ForgeVertex(new FVector3(0, 0, 0), new FVector2(0, 0), new FVector3(0, 0, 1)),
            new ForgeVertex(new FVector3(1, 0, 0), new FVector2(1, 0), new FVector3(0, 0, 1)),
            new ForgeVertex(new FVector3(1, 1, 0), new FVector2(1, 1), new FVector3(0, 0, 1)),
            new ForgeVertex(new FVector3(0, 1, 0), new FVector2(0, 1), new FVector3(0, 0, 1))
        ], [0, 1, 2, 2, 3, 0]);
        _white = context.CreateTexture(1, 1, [255, 255, 255, 255], srgb: false);
    }

    /// <summary>Queues commands after scene draws. Coordinates are logical pixels from the top-left of the framebuffer.</summary>
    public void Render(ForgeFrame frame, IEnumerable<IUiRenderCommand> commands, uint width, uint height)
    {
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(commands);
        if (width == 0 || height == 0) return;

        foreach (var command in commands)
        {
            switch (command)
            {
                case UiDrawRectCommand rect:
                    DrawQuad(frame, rect.Rect, _white, Premultiply(rect.Color, rect.Opacity), width, height);
                    break;
                case UiDrawImageCommand image when _images?.Resolve(image.Source) is { } texture:
                    DrawQuad(frame, image.Rect, texture, new FVector4(image.Opacity, image.Opacity, image.Opacity, image.Opacity), width, height);
                    break;
                case UiDrawTextCommand text when _text is not null:
                    _text.DrawText(frame, text, width, height, this);
                    break;
            }
        }
    }

    /// <summary>Queues one premultiplied-alpha screen-space quad. Used by image and font-atlas adapters.</summary>
    public void DrawQuad(ForgeFrame frame, UiRect rect, ForgeTexture texture, FVector4 premultipliedColor, uint width, uint height,
        ForgeUvTransform uvTransform = default)
    {
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(texture);
        if (rect.Width <= 0 || rect.Height <= 0) return;
        _material.SetTexture(texture);
        _material.SetBaseColor(premultipliedColor);
        frame.Draw(_quad, _material, ToClipTransform(rect, width, height), uvTransform == default ? ForgeUvTransform.Identity : uvTransform);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _quad.Dispose();
        _white.Dispose();
    }

    private static FVector4 Premultiply(FVector4 color, float opacity)
    {
        var alpha = Math.Clamp(color.W * opacity, 0, 1);
        return new FVector4(Math.Clamp(color.X, 0, 1) * alpha, Math.Clamp(color.Y, 0, 1) * alpha,
            Math.Clamp(color.Z, 0, 1) * alpha, alpha);
    }

    private static FMatrix4x4 ToClipTransform(UiRect rect, uint width, uint height)
    {
        var scaleX = 2 * rect.Width / width;
        var scaleY = -2 * rect.Height / height;
        var translateX = 2 * rect.X / width - 1;
        var translateY = 1 - 2 * rect.Y / height;
        return new FMatrix4x4(scaleX, 0, 0, translateX, 0, scaleY, 0, translateY, 0, 0, 1, 0, 0, 0, 0, 1);
    }
}
