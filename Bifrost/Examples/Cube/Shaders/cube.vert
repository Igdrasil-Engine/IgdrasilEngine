#version 450
layout(location = 0) in vec3 position;
layout(location = 1) in vec2 uv;
layout(location = 2) in vec3 normal;
layout(set = 0, binding = 0, std140) uniform Matrices {
    mat4 model;
    mat4 view;
    mat4 projection;
} matrices;
layout(location = 0) out vec2 textureUV;
layout(location = 1) out float lighting;
void main()
{
    gl_Position = matrices.projection * matrices.view * matrices.model * vec4(position, 1.0);
    textureUV = min(max(uv, vec2(0.01, 0.01)), vec2(0.99, 0.99));
    vec3 n = normalize(mat3(matrices.model) * normal);
    lighting = 0.3 + 0.7 * max(dot(n, normalize(vec3(0.3, 0.8, 1.0))), 0.0);
}
