#version 450
layout(location = 0) in vec3 position;
layout(location = 1) in vec2 uv;
layout(location = 2) in vec3 normal;
layout(set = 0, binding = 0, std140) uniform FrameData {
    mat4 model;
    mat4 view;
    mat4 projection;
    vec4 tint;
} frame;
layout(location = 0) out vec2 textureUV;
layout(location = 1) out float lighting;
layout(location = 2) out vec4 baseColor;
void main()
{
    gl_Position = frame.projection * frame.view * frame.model * vec4(position, 1.0);
    textureUV = uv;
    vec3 n = normalize(transpose(inverse(mat3(frame.model))) * normal);
    lighting = 0.3 + 0.7 * max(dot(n, normalize(vec3(0.3, 0.8, 1.0))), 0.0);
    baseColor = frame.tint;
}
