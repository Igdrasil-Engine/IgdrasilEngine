#version 330 core

layout(location = 0) in vec3 Position;
layout(location = 1) in vec4 Color;

layout(location = 2) in vec2 UV;

out vec4 color;
out vec2 uv;

void main(void)
{
    color = Color;
    uv = UV;

    gl_Position = vec4(Position, 1.0);
}