#include "CommandPool.h"
#include <algorithm>
#include <stdexcept>

namespace bifrost
{
    CommandPool::~CommandPool() { CommandPool::Release(); }

    CommandBuffer& CommandPool::Allocate(CommandBufferLevel level)
    {
        EnsureAlive();
        if (level != CommandBufferLevel::Primary && level != CommandBufferLevel::Secondary)
            throw std::invalid_argument("Unknown command buffer level.");
        auto buffer = AllocateInternal(level);
        if (!buffer) throw std::runtime_error("Backend returned an empty command buffer.");
        auto& result = *buffer;
        _buffers.push_back(std::move(buffer));
        return result;
    }

    void CommandPool::Free(CommandBuffer& buffer)
    {
        EnsureAlive();
        const auto it = std::find_if(_buffers.begin(), _buffers.end(),
            [&buffer](const auto& item) { return item.get() == &buffer; });
        if (it == _buffers.end()) throw std::invalid_argument("Command buffer does not belong to this pool.");
        buffer.Release();
        _buffers.erase(it);
    }

    void CommandPool::Reset(bool releaseResources)
    {
        EnsureAlive();
        ResetInternal(releaseResources);
        for (auto& buffer : _buffers)
            if (!buffer->getIsReleased()) buffer->MarkPoolReset();
    }

    void CommandPool::Release()
    {
        if (getIsReleased()) return;
        for (auto& buffer : _buffers) buffer->Release();
        _buffers.clear();
        DeviceResource::Release();
    }
}
