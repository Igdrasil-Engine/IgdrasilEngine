#include "RenderContext.h"
#include "Detail/DeviceState.h"
#include "Detail/TextureState.h"
#include "../Vulkan/Forge/VulkanExternalImage.h"
#include "../Vulkan/LogicalDevices/VulkanLogicalDevice.h"
#include "../Vulkan/Queues/VulkanQueue.h"
namespace bifrost::forge
{
    Texture RenderContext::CreateExternalTexture(uint32_t width, uint32_t height)
    {
        _state->RequireDevice();
        auto state = std::make_shared<detail::TextureState>(); state->owner = _state;
        state->width = width; state->height = height; state->srgb = false;
        state->external = std::make_shared<vulkan::VulkanExternalImage>(dynamic_cast<vulkan::VulkanLogicalDevice&>(*_state->device),
            dynamic_cast<vulkan::VulkanQueue&>(*_state->graphics), width, height);
        state->image = &state->external->GetImage();
        ImageViewProperties view{}; view.image = state->image;
        state->view = &_state->device->CreateImageView(view);
        SamplerProperties sampler{}; sampler.maxLod = 0;
        state->sampler = &_state->device->CreateSampler(sampler);
        Texture result; result._state = std::move(state); return result;
    }
    void Texture::ExportExternalHandles(void*& memory, void*& toCompute, void*& toGraphics, uint32_t& width, uint32_t& height)
    {
        if (!_state || !_state->external) throw std::logic_error("Texture has no external allocation.");
        _state->external->Export(memory, toCompute, toGraphics);
        width = _state->width; height = _state->height;
    }
    void Texture::PublishExternalWrite()
    {
        if (!_state || !_state->external) throw std::logic_error("Texture has no external allocation.");
        _state->external->Publish();
        _state->externalPublished = true;
    }
}
