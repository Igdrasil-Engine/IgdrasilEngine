#version 330 core

layout(location = 0) in vec2 Position;
layout(location = 1) in vec2 UV;

uniform mat4 transform;
uniform float zIndex;

out vec2 uv;

void main(void)
{
    uv = UV;

    gl_Position = transform * vec4(Position, zIndex, 1.0);
}