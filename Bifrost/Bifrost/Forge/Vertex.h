#pragma once
namespace bifrost::forge
{
    /// Forge's initial mesh format: position, UV and normal, in that order.
    struct Vertex { float position[3]; float uv[2]; float normal[3]; };
    static_assert(sizeof(Vertex) == 32);
}
