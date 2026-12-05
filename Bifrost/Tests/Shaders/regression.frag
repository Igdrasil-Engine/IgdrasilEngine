#version 450

// Regression: fragment shader reads FrameUniforms at set 0 / binding 0 and writes it out.
layout(set = 0, binding = 0, std140) uniform FrameUniforms {
    mat4 model;
    mat4 view;
    mat4 projection;
    vec4 color;
    vec4 uvTransform;
} uFrame;

layout(location = 0) in vec4 vColor; // Vertex varying - DO NOT USE FOR TEST COLOR
layout(location = 0) out vec4 fragColor;

void main()
{
    fragColor = uFrame.color; // MUST READ DIRECTLY FROM BINDING 0
}
