#pragma once
namespace cube
{
    struct CubeVertex
    {
        float position[3];
        float uv[2];
        float normal[3];
    };
    static_assert(sizeof(CubeVertex) == 32, "Vertex layout must match the pipeline attributes.");
}
