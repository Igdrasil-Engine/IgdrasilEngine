#include "WindowState.h"
#include "../../Core/Buffers/Buffer.h"
#include <cstring>
namespace bifrost::forge::detail
{
    Buffer& WindowState::PrepareParameters(std::vector<Buffer*>& buffers, size_t index, const std::shared_ptr<const std::vector<uint8_t>>& data)
    {
        if (!data || data->empty()) return *owner->defaultParameters;
        return WriteUniform(buffers,index,data->data(),data->size());
    }
    Buffer& WindowState::WriteUniform(std::vector<Buffer*>& buffers, size_t index, const void* data, size_t size)
    {
        if (buffers.size() <= index) buffers.resize(index+1,nullptr);
        auto*& buffer = buffers[index];
        if (!buffer || buffer->getProperties().size < size)
        {
            if (buffer) owner->device->DestroyResource(*buffer);
            buffer = nullptr;
            size_t capacity = 16; while (capacity < size) capacity *= 2;
            BufferProperties p{}; p.size = capacity; p.usage = BufferUsage::Uniform;
            p.requiredMemory = MemoryProperty::HostVisible; p.preferredMemory = MemoryProperty::HostCoherent;
            buffer = &owner->device->CreateBuffer(p);
        }
        auto& memory = buffer->getMemory(); std::memcpy(memory.Map(),data,size);
        memory.Flush(0,size); memory.Unmap(); return *buffer;
    }
}
