#pragma once
#include "../Resources/DeviceResource.h"
#include "CommandPoolProperties.h"
#include "CommandBuffer.h"
#include <memory>

namespace bifrost
{
    /// Device-owned allocator of command buffers for one queue family.
    class CommandPool : public DeviceResource
    {
        CommandPoolProperties _properties;
        std::vector<std::unique_ptr<CommandBuffer>> _buffers;
    protected:
        CommandPool(LogicalDevice& device, const CommandPoolProperties& properties)
            : DeviceResource(device), _properties(properties) {}
        virtual std::unique_ptr<CommandBuffer> AllocateInternal(CommandBufferLevel level) = 0;
        virtual void ResetInternal(bool releaseResources) = 0;
    public:
        ~CommandPool() override;
        const CommandPoolProperties& getProperties() const { return _properties; }
        /// Borrowed buffer, valid until Free(), pool/device Release(), or destruction.
        CommandBuffer& Allocate(CommandBufferLevel level = CommandBufferLevel::Primary);
        /// Frees a buffer from this pool after its backend has synchronized GPU access.
        void Free(CommandBuffer& buffer);
        /// Resets all live buffers; the caller must first complete pending submissions.
        void Reset(bool releaseResources = false);
        void Release() override;
    };
}
