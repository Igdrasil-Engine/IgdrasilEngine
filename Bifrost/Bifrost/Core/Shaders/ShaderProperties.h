#pragma once
#include <vector>
#include <cstdint>
#include <string>
namespace bifrost
{
    /// Opaque shader representation. Only the selected adapter interprets its format and contents.
    struct ShaderProperties { std::vector<uint8_t> code; std::string codeFormat; };
}
