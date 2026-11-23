#pragma once
#include "Vertex.h"
#include <vector>
#include <cstdint>
namespace bifrost::forge
{
    struct MeshData { std::vector<Vertex> vertices; std::vector<uint32_t> indices; };
}
