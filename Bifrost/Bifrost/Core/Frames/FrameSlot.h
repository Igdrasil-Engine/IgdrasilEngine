#pragma once
namespace bifrost
{
    class CommandPool; class CommandBuffer; class Fence; class Semaphore;
    struct FrameSlot
    {
        CommandPool* pool = nullptr;
        CommandBuffer* commands = nullptr;
        Fence* completed = nullptr;
        Fence* acquired = nullptr;
        Semaphore* available = nullptr;
        bool submitted = false, acquisitionPending = false;
    };
}
