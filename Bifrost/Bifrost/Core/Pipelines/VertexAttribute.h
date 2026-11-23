#pragma once
#include "../Resources/Format.h"
#include <cstdint>
namespace bifrost { struct VertexAttribute { uint32_t location = 0, binding = 0; Format format = Format::Undefined; uint32_t offset = 0; }; }
