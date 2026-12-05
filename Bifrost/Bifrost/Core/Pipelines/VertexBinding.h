#pragma once
#include "VertexInputRate.h"
#include <cstdint>
namespace bifrost { struct VertexBinding { uint32_t binding = 0, stride = 0; VertexInputRate rate = VertexInputRate::Vertex; }; }
