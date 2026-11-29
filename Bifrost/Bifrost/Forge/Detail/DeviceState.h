#pragma once
#include "../../Core/RenderBackend.h"
#include <functional>
#include <map>
#include <vector>
#include "MaterialProgramKey.h"
namespace bifrost { class DescriptorSetLayout; class PipelineLayout; class Buffer; class CommandBuffer; }
namespace bifrost::forge::detail
{
    struct MaterialProgramState;
    struct DeviceState
    {
        std::unique_ptr<RenderBackend> backend;
        std::function<LogicalDevice&(RenderBackend&, BackendWindowData&)> createDevice;
        LogicalDevice* device = nullptr;
        Queue* graphics = nullptr;
        DescriptorSetLayout* bindings = nullptr;
        PipelineLayout* layout = nullptr;
        std::map<MaterialProgramKey, std::weak_ptr<MaterialProgramState>> programs;
        std::vector<Buffer*> meshBuffers;
        Buffer& AcquireMeshBuffer(size_t bytes);
        void RecycleMeshBuffer(Buffer& buffer);
        ~DeviceState();
        void RequireDevice() const;
        void EnsureLayouts();
        void Upload(const void* bytes, size_t size, const std::function<void(CommandBuffer&, Buffer&)>& record);
    };
}
