using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Pipeline;
using IgdrasilEngine.Engine.Render.UI.Components;
using IgdrasilEngine.Engine.Render.UI.Layout;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Render.UI.Rendering;

public sealed class UiImmediateCommandRenderer : IUiCommandRenderer, IDisposable
{
    private const string VertexShader = """
        #version 330 core

        layout(location = 0) in vec2 Position;
        layout(location = 1) in vec2 UV;

        uniform ivec2 screen_size;

        out vec2 uv;

        void main(void)
        {
            uv = UV;
            vec2 ndc = vec2(
                Position.x / float(screen_size.x) * 2.0 - 1.0,
                1.0 - Position.y / float(screen_size.y) * 2.0
            );
            gl_Position = vec4(ndc, 0.0, 1.0);
        }
        """;

    private const string FragmentShader = """
        #version 330 core

        in vec2 uv;

        uniform vec4 color;
        uniform sampler2D tex;
        uniform int use_texture;

        out vec4 outputColor;

        void main(void)
        {
            vec4 source = use_texture == 1 ? texture(tex, uv) : vec4(1.0);
            outputColor = source * color;
        }
        """;

    private IShader? _shader;
    private IVertexBuffer<float>? _vertices;
    private IVertexAttributes? _attributes;
    private bool _attributesInitialized;

    public void Render(IReadOnlyList<IUiRenderCommand> commands, RenderPassContext context, UiRenderComponent component)
    {
        if (Igdrasil.Context == null || commands.Count == 0) return;
        if (!EnsureResources()) return;

        foreach (var command in commands)
        {
            switch (command)
            {
                case UiDrawRectCommand rect:
                    DrawQuad(rect.Rect, new UiUvRect(0, 0, 1, 1), rect.Color, rect.Opacity, null, context);
                    break;
                case UiDrawImageCommand image:
                    DrawImage(image, context);
                    break;
                case UiDrawTextCommand text:
                    DrawText(text, context, component);
                    break;
            }
        }
    }

    private bool EnsureResources()
    {
        var context = Igdrasil.Context;
        if (context == null) return false;

        _shader ??= context.CreateShader([
            new ShaderScript(ShaderType.VertexShader, VertexShader),
            new ShaderScript(ShaderType.FragmentShader, FragmentShader)
        ]);

        _vertices ??= context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
        _attributes ??= context.CreateVertexAttributes();

        if (_attributesInitialized) return true;

        _vertices.Load(new float[24], BufferUsageARB.DynamicDraw);
        _vertices.Bind();
        _attributes.AddAttribute(0, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
        _attributes.AddAttribute(1, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        _attributesInitialized = true;
        return true;
    }

    private void DrawImage(UiDrawImageCommand image, RenderPassContext context)
    {
        if (Igdrasil.Context == null) return;
        var textureBuffer = Igdrasil.Context.GetTextureBuffer();
        if (!textureBuffer.Contains(image.Source)) return;

        DrawQuad(image.Rect, new UiUvRect(0, 0, 1, 1), new FVector4(1, 1, 1, 1), image.Opacity, image.Source, context);
    }

    private void DrawText(UiDrawTextCommand text, RenderPassContext context, UiRenderComponent component)
    {
        if (Igdrasil.Context == null) return;
        var font = component.ResolveFont(text.FontFamily);
        if (font == null) return;

        var textureBuffer = Igdrasil.Context.GetTextureBuffer();
        if (!textureBuffer.Contains(font.Name)) return;

        var cursorX = text.Rect.X;
        var baselineY = text.Rect.Y;
        var lineHeight = MathF.Max(1, GetLineHeight(font, text.Text));
        var scale = text.FontSize / lineHeight;

        foreach (var character in text.Text)
        {
            if (character == '\n')
            {
                cursorX = text.Rect.X;
                baselineY += text.FontSize;
                continue;
            }

            var charSize = font.GetCharacterSize(character);
            if (charSize.X <= 0 || charSize.Y <= 0)
            {
                cursorX += text.FontSize * 0.5f;
                continue;
            }

            var width = charSize.X * scale;
            var height = charSize.Y * scale;
            var uv = font.GetCharacterUV(character);
            var glyphRect = new UiRect(cursorX, baselineY, width, height);
            var glyphUv = new UiUvRect(uv.Min.X, uv.Min.Y, uv.Max.X, uv.Max.Y);

            DrawQuad(glyphRect, glyphUv, text.Color, text.Opacity, font.Name, context);
            cursorX += width;
        }
    }

    private static float GetLineHeight(Font font, string text)
    {
        var height = 0f;
        foreach (var character in text)
        {
            if (character == '\n') continue;
            height = MathF.Max(height, font.GetCharacterSize(character).Y);
        }

        return height;
    }

    private void DrawQuad(UiRect rect, UiUvRect uv, FVector4 color, float opacity, string? textureName, RenderPassContext context)
    {
        if (Igdrasil.Context == null || _shader == null || _vertices == null || _attributes == null) return;
        if (rect.Width <= 0 || rect.Height <= 0) return;

        var data = BuildQuad(rect, uv);
        _vertices.Update(data);

        _shader.Apply();
        _shader.SetUniform("screen_size", context.Viewport.ViewRect);
        _shader.SetUniform("color", new FVector4(color.X, color.Y, color.Z, color.W * opacity));

        if (textureName != null)
        {
            Igdrasil.Context.SetActiveTexture(TextureUnit.Texture0);
            Igdrasil.Context.GetTextureBuffer()[textureName].Bind();
            _shader.SetUniform("tex", 0);
            _shader.SetUniform("use_texture", 1);
        }
        else
        {
            _shader.SetUniform("use_texture", 0);
        }

        Igdrasil.Context.SetBlend(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
        _attributes.Bind();
        _attributes.EnableAttribute(0);
        _attributes.EnableAttribute(1);
        Igdrasil.Context.DrawArrays(PrimitiveType.Triangles, 0, 6);
        _attributes.DisableAttribute(0);
        _attributes.DisableAttribute(1);
    }

    private static float[] BuildQuad(UiRect rect, UiUvRect uv)
    {
        var left = rect.Left;
        var right = rect.Right;
        var top = rect.Top;
        var bottom = rect.Bottom;

        return
        [
            left, top, uv.Left, uv.Top,
            right, top, uv.Right, uv.Top,
            right, bottom, uv.Right, uv.Bottom,
            left, top, uv.Left, uv.Top,
            right, bottom, uv.Right, uv.Bottom,
            left, bottom, uv.Left, uv.Bottom
        ];
    }

    public void Dispose()
    {
        _vertices?.Dispose();
        _attributes?.Dispose();
        _shader?.Dispose();
        _vertices = null;
        _attributes = null;
        _shader = null;
        _attributesInitialized = false;
    }

    private readonly record struct UiUvRect(float Left, float Top, float Right, float Bottom);
}
