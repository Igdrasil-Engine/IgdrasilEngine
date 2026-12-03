#include "ComputeProgram.h"
#include "Detail/ColorFormats.h"
#include "Detail/TextureState.h"
#include "RenderContext.h"
#include "Detail/ComputeProgramState.h"
#include "../Core/Shaders/Shader.h"
#include "../Core/Pipelines/ComputePipeline.h"
#include "../Vulkan/PhysicalDevices/VulkanPhysicalDevice.h"
#include "../Utils/BifrostLogging.h"
namespace bifrost::forge::detail
{
    ComputeProgramState::~ComputeProgramState()
    {
        try
        {
            if (pipeline) owner->device->DestroyResource(*pipeline);
            if (shader) owner->device->DestroyResource(*shader);
        }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
    }
    void ComputeProgramState::ValidateDispatch(uint32_t x, uint32_t y, uint32_t z) const
    {
        if (!x || !y || !z) throw std::invalid_argument("Compute dispatch group counts must be positive.");
        if (const auto* physical = dynamic_cast<const vulkan::VulkanPhysicalDevice*>(owner->device->getParent()))
        {
            const auto families = physical->getInternal().getQueueFamilyProperties();
            if (!(families.at(owner->graphics->getFamilyIndex()).queueFlags & vk::QueueFlagBits::eCompute))
                throw std::logic_error("The Forge graphics queue does not support compute.");
            const auto limits = physical->getInternal().getProperties().limits;
            if (x > limits.maxComputeWorkGroupCount[0] || y > limits.maxComputeWorkGroupCount[1] || z > limits.maxComputeWorkGroupCount[2])
                throw std::invalid_argument("Compute dispatch group counts exceed device limits.");
        }
    }
}
namespace bifrost::forge
{
    ComputeProgram RenderContext::CreateComputeProgram(const ShaderProperties& shader, Format outputFormat)
    {
        _state->RequireDevice();
        auto state = std::make_shared<detail::ComputeProgramState>(); state->owner = _state;
        if (outputFormat != Format::R8G8B8A8Unorm && outputFormat != Format::R16G16B16A16Sfloat && outputFormat != Format::R32G32B32A32Sfloat && !detail::IsUnsignedColor(outputFormat))
            throw std::invalid_argument("Unsupported compute output format.");
        state->outputFormat = outputFormat;
        state->ValidateDispatch(1,1,1);
        _state->EnsureComputeLayouts();
        state->shader = &_state->device->CreateShader(shader);
        ComputePipelineProperties p{}; p.layout = _state->computeLayout; p.stage = {state->shader,ShaderStageFlags::Compute};
        state->pipeline = &_state->device->CreateComputePipeline(p);
        state->fallback = GetWhiteTexture();
        ComputeProgram result; result._state = std::move(state); return result;
    }
}
namespace bifrost::forge
{
    void ComputeProgram::SetParameters(const uint8_t* data, size_t length)
    {
        if (!_state) throw std::logic_error("Empty parameter owner.");
        if (length > 16384 || length % 16 || (length && !data)) throw std::invalid_argument("Invalid parameter memory.");
        _state->parameters = length ? std::make_shared<const std::vector<uint8_t>>(data,data+length) : nullptr;
        
    }
    void ComputeProgram::SetTextureParameter(uint32_t index, const Texture* texture)
    {
        if (!_state || index >= 8) throw std::invalid_argument("Invalid texture parameter index.");
        if (texture && (!texture->_state || texture->_state->owner != _state->owner || texture->_state->aspect != ImageAspect::Color))
            throw std::invalid_argument("Texture parameter requires a color texture from the same context.");
        if (texture && texture->_state->external && !texture->_state->externalPublished) throw std::logic_error("External texture is not published.");
        _state->textureParameters[index] = texture ? texture->_state : nullptr;
    }
}
