#version 450
layout(set = 0, binding = 1) uniform sampler2D colorTexture;
layout(location = 0) in vec2 textureUV;
layout(location = 1) in float lighting;
layout(location = 2) in vec4 baseColor;
layout(location = 0) out vec4 outputColor;
void main()
{
    outputColor = texture(colorTexture, textureUV) * vec4(vec3(lighting), 1.0) * baseColor;
}
