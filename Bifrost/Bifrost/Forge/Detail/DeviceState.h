#pragma once
#include "../../Core/RenderBackend.h"
#include <functional>
#include <map>
#include <vector>
#include "MaterialProgramKey.h"
namespace bifrost { class DescriptorSetLayout; class PipelineLayout; class Buffer; class CommandBuffer; }
namespace bifrost::forge::detail
{
    struct MaterialProgramState; struct TextureState;
    struct DeviceState
    {
        std::unique_ptr<RenderBackend> backend;
        std::function<LogicalDevice&(RenderBackend&, BackendWindowData&)> createDevice;
        LogicalDevice* device = nullptr;
        Queue* graphics = nullptr;
        DescriptorSetLayout* bindings = nullptr;
        PipelineLayout* layout = nullptr;
        DescriptorSetLayout* computeBindings = nullptr;
        PipelineLayout* computeLayout = nullptr;
        std::map<MaterialProgramKey, std::weak_ptr<MaterialProgramState>> programs;
        std::vector<Buffer*> meshBuffers;
        std::weak_ptr<TextureState> whiteTexture;
        Buffer* defaultParameters = nullptr;
        void EnsureParameterDefaults();
        Buffer& AcquireMeshBuffer(size_t bytes);
        void RecycleMeshBuffer(Buffer& buffer);
        ~DeviceState();
        void RequireDevice() const;
        void EnsureLayouts();
        void EnsureComputeLayouts();
        void Upload(const void* bytes, size_t size, const std::function<void(CommandBuffer&, Buffer&)>& record);
    };
}
