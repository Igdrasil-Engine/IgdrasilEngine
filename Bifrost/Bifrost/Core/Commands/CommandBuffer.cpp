#include "CommandBuffer.h"
#include "CommandPool.h"
#include <stdexcept>

namespace bifrost
{
    void CommandBuffer::EnsureAlive() const
    {
        if (getIsReleased() || _pool.getIsReleased())
            throw std::logic_error("Command buffer or pool has been released.");
    }

    void CommandBuffer::Begin(const CommandBufferBeginInfo& info)
    {
        EnsureAlive();
        if (_state != CommandBufferState::Initial)
            throw std::logic_error("Reset the command buffer before recording again.");
        if (info.oneTimeSubmit && info.simultaneousUse)
            throw std::invalid_argument("One-time and simultaneous use cannot be combined.");
        BeginInternal(info);
        ResetRecordingState();
        _state = CommandBufferState::Recording;
    }

    void CommandBuffer::End()
    {
        EnsureAlive();
        if (_rendering) throw std::logic_error("EndRendering is required before ending command recording.");
        if (_state != CommandBufferState::Recording)
            throw std::logic_error("Command buffer is not recording.");
        EndInternal();
        _state = CommandBufferState::Executable;
    }

    void CommandBuffer::Reset(bool releaseResources)
    {
        EnsureAlive();
        if (!_pool.getProperties().resetCommandBuffer)
            throw std::logic_error("This pool does not allow individual command buffer reset.");
        ResetInternal(releaseResources);
        ResetRecordingState();
        _state = CommandBufferState::Initial;
    }

    void CommandBuffer::Execute(const std::vector<CommandBuffer*>& buffers)
    {
        EnsureAlive();
        if (_rendering) throw std::logic_error("Secondary rendering inheritance is not implemented.");
        if (_state != CommandBufferState::Recording || _level != CommandBufferLevel::Primary)
            throw std::logic_error("Only a recording primary buffer can execute secondary buffers.");
        if (buffers.empty()) throw std::invalid_argument("Secondary buffer list must not be empty.");
        for (const auto* buffer : buffers)
        {
            if (buffer == nullptr || buffer->getState() != CommandBufferState::Executable ||
                buffer->getLevel() != CommandBufferLevel::Secondary ||
                &buffer->getPool().getDevice() != &_pool.getDevice() ||
                buffer->getPool().getProperties().familyIndex != _pool.getProperties().familyIndex)
                throw std::invalid_argument("Secondary buffer must be executable and belong to the same device/family.");
        }
        ExecuteInternal(buffers);
        ClearBindings();
    }
}
