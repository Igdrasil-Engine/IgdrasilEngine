#version 330

out vec4 outputColor;

in vec4 color;
in vec2 uv;

uniform sampler2D tex;

void main()
{
    outputColor = texture(tex, uv) * color;
//    outputColor = color;
}
