#pragma once
#include <cstdint>
#include <cstddef>
namespace bifrost
{
    /// Separate compute contexts (such as OpenCL) do not share Vulkan command buffers or descriptor sets.
    class ExternalComputePipeline
    {
    public:
        virtual ~ExternalComputePipeline() = default;
        virtual bool IsAvailable() const = 0;
        virtual void Build() = 0;
        virtual void SetArgument(uint32_t index, const void* data, size_t size) = 0;
        virtual void Dispatch(uint32_t x, uint32_t y = 1, uint32_t z = 1) = 0;
    };
}
