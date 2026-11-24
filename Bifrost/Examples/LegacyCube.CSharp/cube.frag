#version 330 core
uniform sampler2D colorTexture;
in vec2 textureUV;
in float lighting;
in vec4 baseColor;
out vec4 outputColor;
void main() {
    outputColor = texture(colorTexture, textureUV) * vec4(vec3(lighting), 1) * baseColor;
}
