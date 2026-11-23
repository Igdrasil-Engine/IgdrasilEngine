#pragma once

#include "../../Utils/properties.h"
#include "../Queues/Queue.h"
#include "../Commands/CommandPoolProperties.h"
#include "../Synchronization/SemaphoreProperties.h"
#include "../Buffers/BufferProperties.h"
#include "../Images/ImageProperties.h"
#include "../Images/ImageViewProperties.h"
#include "../Buffers/BufferViewProperties.h"
#include "../Samplers/SamplerProperties.h"
#include "../Descriptors/DescriptorSetLayoutProperties.h"
#include "../Descriptors/DescriptorPoolProperties.h"
#include "../Shaders/ShaderProperties.h"
#include "../Pipelines/PipelineLayoutProperties.h"
#include "../Pipelines/ComputePipelineProperties.h"
#include "../Pipelines/GraphicsPipelineProperties.h"
#include <vector>
#include <set>
#include <memory>
#include <string>


namespace bifrost
{
    class PhysicalDevice;
    class SwapChain;
    class DeviceResource;
    class CommandPool;
    class Fence;
    class Semaphore;
    class Buffer;
    class Image;
    class ImageView;
    class BufferView;
    class Sampler;
    class DescriptorSetLayout;
    class DescriptorPool;
    class Shader;
    class ShaderPreparer;
    struct ShaderPreparationRequest;
    class PipelineLayout;
    class ComputePipeline;
    class GraphicsPipeline;

    struct LogicalDeviceProperties
    {
        const char* name;
        std::vector<QueueProperties> queueProperties;
        std::set<const char*> enabledFeatures;
        std::vector<const char*> enabledExtensions;
    };
    
    class LogicalDevice
    {
        friend class SwapChain;
    private:
        std::string _name;
        bool _released = false;
        const PhysicalDevice* _parent;
        std::vector<SwapChain*> _swapChains;
        std::vector<std::unique_ptr<DeviceResource>> _resources;
        void RegisterSwapChain(SwapChain* swapChain);
        void UnregisterSwapChain(SwapChain* swapChain);
    protected:
        std::vector<std::unique_ptr<Queue>> _queues;
        virtual std::unique_ptr<CommandPool> CreateCommandPoolInternal(const CommandPoolProperties& properties);
        virtual std::unique_ptr<Fence> CreateFenceInternal(bool signaled);
        virtual std::unique_ptr<Semaphore> CreateSemaphoreInternal(const SemaphoreProperties& properties);
        virtual std::unique_ptr<Buffer> CreateBufferInternal(const BufferProperties& properties);
        virtual std::unique_ptr<Image> CreateImageInternal(const ImageProperties& properties);
        virtual std::unique_ptr<ImageView> CreateImageViewInternal(const ImageViewProperties& properties);
        virtual std::unique_ptr<BufferView> CreateBufferViewInternal(const BufferViewProperties& properties);
        virtual std::unique_ptr<Sampler> CreateSamplerInternal(const SamplerProperties& properties);
        virtual std::unique_ptr<DescriptorSetLayout> CreateDescriptorSetLayoutInternal(const DescriptorSetLayoutProperties& properties);
        virtual std::unique_ptr<DescriptorPool> CreateDescriptorPoolInternal(const DescriptorPoolProperties& properties);
        virtual std::unique_ptr<Shader> CreateShaderInternal(const ShaderProperties& properties);
        virtual std::unique_ptr<PipelineLayout> CreatePipelineLayoutInternal(const PipelineLayoutProperties& properties);
        virtual std::unique_ptr<ComputePipeline> CreateComputePipelineInternal(const ComputePipelineProperties& properties);
        virtual std::unique_ptr<GraphicsPipeline> CreateGraphicsPipelineInternal(const GraphicsPipelineProperties& properties);
    public:
        GET(LogicalDevice, bool, IsReleased, {
            return _released;
        })
        LogicalDevice(const PhysicalDevice* parent, const char* name);
        LogicalDevice(const LogicalDevice&) = delete;
        LogicalDevice& operator=(const LogicalDevice&) = delete;
        LogicalDevice(LogicalDevice&&) = delete;
        LogicalDevice& operator=(LogicalDevice&&) = delete;
    
        GET(LogicalDevice, const char*, Name, {
            return _name.c_str();
        })

        // Borrowed queue handles remain valid until Release().
        GET(LogicalDevice, std::vector<Queue*>, Queues, {
            std::vector<Queue*> queues;
            for (const auto& queue : _queues)
                queues.push_back(queue.get());
            return queues;
        })

        GET(LogicalDevice, const PhysicalDevice*, Parent, {
            return _parent;
        })
        
        virtual ~LogicalDevice();
        virtual void Release();

        virtual void WaitIdle() const;

        /// Device-owned resources; handles survive resource Release(), but not device Release()/DestroyResource().
        CommandPool& CreateCommandPool(const CommandPoolProperties& properties);
        Fence& CreateFence(bool signaled = false);
        Semaphore& CreateSemaphore(const SemaphoreProperties& properties = {});
        /// Creates a device-owned buffer/image with its own dedicated memory allocation.
        Buffer& CreateBuffer(const BufferProperties& properties);
        Image& CreateImage(const ImageProperties& properties);
        /// Device-owned views depend on their buffer/image and are released with it.
        ImageView& CreateImageView(const ImageViewProperties& properties);
        BufferView& CreateBufferView(const BufferViewProperties& properties);
        Sampler& CreateSampler(const SamplerProperties& properties = {});
        DescriptorSetLayout& CreateDescriptorSetLayout(const DescriptorSetLayoutProperties& properties);
        DescriptorPool& CreateDescriptorPool(const DescriptorPoolProperties& properties);
        Shader& CreateShader(const ShaderProperties& properties);
        /// Adapter-supported shader representations; the core treats these identifiers as opaque.
        virtual std::vector<std::string> GetShaderCodeFormats() const { return {}; }
        Shader& CreateShader(ShaderPreparer& preparer, const ShaderPreparationRequest& request);
        PipelineLayout& CreatePipelineLayout(const PipelineLayoutProperties& properties);
        ComputePipeline& CreateComputePipeline(const ComputePipelineProperties& properties);
        GraphicsPipeline& CreateGraphicsPipeline(const GraphicsPipelineProperties& properties);
        /// Destroys a device-owned resource and invalidates its borrowed handle; pool-owned sets use Free().
        void DestroyResource(DeviceResource& resource);
    };
}
