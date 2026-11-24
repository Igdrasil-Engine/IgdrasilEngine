#version 330 core
layout(location=0) in vec3 position;
layout(location=1) in vec2 uv;
layout(location=2) in vec3 normal;
uniform mat4 model;
uniform mat4 view;
uniform mat4 projection;
uniform vec4 tint;
out vec2 textureUV;
out float lighting;
out vec4 baseColor;
void main() {
    gl_Position = projection * view * model * vec4(position, 1);
    textureUV = uv;
    vec3 n = normalize(mat3(model) * normal);
    lighting = 0.3 + 0.7 * max(dot(n, normalize(vec3(0.3, 0.8, 1))), 0.0);
    baseColor = tint;
}
