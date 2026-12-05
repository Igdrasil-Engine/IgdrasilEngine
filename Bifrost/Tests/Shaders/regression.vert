#version 450

// Regression: vertex shader reads FrameUniforms at set 0 / binding 0.
// Layout matches bifrost::forge::detail::FrameUniforms exactly (std140):
//   model(0) view(64) projection(128) color(192-208) uvTransform(208-224), size 224.
// std::array<float,4> maps to a single GLSL vec4 (no per-element padding).
layout(location = 0) in vec3 position;

layout(set = 0, binding = 0, std140) uniform FrameUniforms {
    mat4 model;
    mat4 view;
    mat4 projection;
    vec4 color;
    vec4 uvTransform;
} uFrame;

layout(location = 0) out vec4 vColor; // Vertex varying - DO NOT USE FOR TEST COLOR

void main()
{
    gl_Position = uFrame.projection * uFrame.view * uFrame.model * vec4(position, 1.0);
    vColor = vec4(1.0, 1.0, 1.0, 1.0); // Dummy varying to avoid errors if needed, but fragment shader must read from uFrame.color
}
