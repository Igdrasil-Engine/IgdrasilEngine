#pragma once
#include <array>
#include <vector>
#include "DeviceState.h"
namespace bifrost { class Shader; class ComputePipeline; }
namespace bifrost::forge::detail
{
    struct TextureState;
    struct ComputeProgramState
    {
        std::shared_ptr<DeviceState> owner;
        std::shared_ptr<const std::vector<uint8_t>> parameters;
        std::array<std::shared_ptr<TextureState>,8> textureParameters{};
        Shader* shader = nullptr;
        ComputePipeline* pipeline = nullptr;
        Format outputFormat = Format::R8G8B8A8Unorm;
        std::shared_ptr<TextureState> fallback;
        ~ComputeProgramState();
        void ValidateDispatch(uint32_t x, uint32_t y, uint32_t z) const;
    };
}
