#pragma once
#include "../Core/Compute/ExternalComputePipeline.h"
#include "../Core/Compute/ExternalComputePipelineProperties.h"
#include <utility>
namespace bifrost::opencl
{
    /// Explicit placeholder for a future IgdrasilCompute bridge or native OpenCL implementation.
    class OpenCLComputePipeline final : public ExternalComputePipeline
    {
        ExternalComputePipelineProperties _properties;
    public:
        explicit OpenCLComputePipeline(ExternalComputePipelineProperties properties) : _properties(std::move(properties)) {}
        const ExternalComputePipelineProperties& getProperties() const { return _properties; }
        bool IsAvailable() const override { return false; }
        void Build() override;
        void SetArgument(uint32_t index, const void* data, size_t size) override;
        void Dispatch(uint32_t x, uint32_t y = 1, uint32_t z = 1) override;
    };
}
