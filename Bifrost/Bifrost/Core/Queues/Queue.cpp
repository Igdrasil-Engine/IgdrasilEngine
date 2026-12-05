#include "Queue.h"

#include "../LogicalDevices/LogicalDevice.h"
#include "../Commands/CommandPool.h"
#include "../Synchronization/Fence.h"
#include "../Synchronization/Semaphore.h"
#include <set>
#include <stdexcept>

namespace bifrost
{
    Queue::Queue(const LogicalDevice* logicalDevice, uint32_t familyIndex, uint32_t queueIndex) :
    _familyIndex(familyIndex),
    _queueIndex(queueIndex),
    _logicalDevice(logicalDevice),
    IsReleased(this),
    FamilyIndex(this),
    QueueIndex(this),
    Parent(this)
    {
    }

    Queue::~Queue() = default;

    void Queue::Release()
    {
        _released = true;
    }

    void Queue::Submit(const QueueSubmitInfo& info, Fence* fence)
    {
        if (_released || _logicalDevice == nullptr || _logicalDevice->getIsReleased())
            throw std::logic_error("Queue or device has been released.");
        for (const auto* buffer : info.commandBuffers)
        {
            if (buffer == nullptr || buffer->getState() != CommandBufferState::Executable ||
                buffer->getLevel() != CommandBufferLevel::Primary ||
                &buffer->getPool().getDevice() != _logicalDevice ||
                buffer->getPool().getProperties().familyIndex != _familyIndex)
                throw std::invalid_argument("Submission requires executable primary buffers from this device/family.");
        }
        auto validateSemaphore = [this](const Semaphore* semaphore, uint64_t value)
        {
            if (semaphore == nullptr || semaphore->getIsReleased() || &semaphore->getDevice() != _logicalDevice)
                throw std::invalid_argument("Submission semaphore is not a live resource of this device.");
            if (semaphore->getType() == SemaphoreType::Binary && value != 0)
                throw std::invalid_argument("Binary semaphore submission value must be zero.");
        };
        std::set<const Semaphore*> waits, signals;
        for (const auto& wait : info.waitSemaphores)
        {
            validateSemaphore(wait.semaphore, wait.value);
            const auto stages = static_cast<uint32_t>(wait.stages);
            if (stages == 0 || (stages & ~0x1bfffu) != 0 || !waits.insert(wait.semaphore).second)
                throw std::invalid_argument("Submission waits require valid stages and unique semaphores.");
        }
        for (const auto& signal : info.signalSemaphores)
        {
            validateSemaphore(signal.semaphore, signal.value);
            if (!signals.insert(signal.semaphore).second)
                throw std::invalid_argument("A semaphore may only be signaled once per submission.");
            if (signal.semaphore->getType() == SemaphoreType::Timeline)
            {
                if (signal.value <= signal.semaphore->GetValue())
                    throw std::invalid_argument("Timeline signal value must increase.");
                for (const auto& wait : info.waitSemaphores)
                    if (wait.semaphore == signal.semaphore && signal.value <= wait.value)
                        throw std::invalid_argument("Timeline signal must exceed the value waited in the same submission.");
            }
            else if (waits.count(signal.semaphore) != 0)
                throw std::invalid_argument("A binary semaphore cannot be waited and signaled in the same submission.");
        }
        if (fence != nullptr && (fence->getIsReleased() || &fence->getDevice() != _logicalDevice || fence->IsSignaled()))
            throw std::invalid_argument("Submission fence must be live, unsignaled, and belong to this device.");
        SubmitInternal(info, fence);
    }

    void Queue::SubmitInternal(const QueueSubmitInfo&, Fence*)
    { throw std::logic_error("This backend does not implement queue submission."); }

    void Queue::WaitIdle() const
    { throw std::logic_error("This backend does not implement queue idle waits."); }
}
