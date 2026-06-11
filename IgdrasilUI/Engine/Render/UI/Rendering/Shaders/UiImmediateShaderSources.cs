namespace IgdrasilEngine.Engine.Render.UI.Rendering.Shaders;

public static class UiImmediateShaderSources
{
    public const string Vertex = """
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

    public const string Fragment = """
        #version 330 core

        in vec2 uv;

        uniform vec4 color;
        uniform sampler2D tex;
        uniform float texture_mix;

        out vec4 outputColor;

        void main(void)
        {
            vec4 source = mix(vec4(1.0), texture(tex, uv), texture_mix);
            outputColor = source * color;
        }
        """;
}
