#include "DeviceMemory.h"
#include "../Resources/EnumFlags.h"
#include <stdexcept>
namespace bifrost
{
    void* DeviceMemory::Map()
    {
        if (!HasFlags(_properties, MemoryProperty::HostVisible)) throw std::logic_error("Memory is not host visible.");
        if (_mapped) throw std::logic_error("Memory is already mapped.");
        _mapped = MapInternal();
        if (!_mapped) throw std::runtime_error("Backend returned a null mapping.");
        return _mapped;
    }
    void DeviceMemory::Unmap()
    {
        if (!_mapped) return;
        UnmapInternal();
        _mapped = nullptr;
    }
    uint64_t DeviceMemory::ValidateMappedRange(uint64_t offset, uint64_t size) const
    {
        if (!_mapped) throw std::logic_error("Memory is not mapped.");
        if (offset >= _size) throw std::out_of_range("Memory range offset is outside the allocation.");
        if (size == WholeSize) size = _size - offset;
        if (size == 0 || size > _size - offset) throw std::out_of_range("Memory range exceeds the allocation.");
        return size;
    }
    void DeviceMemory::Flush(uint64_t offset, uint64_t size)
    { size = ValidateMappedRange(offset, size); FlushInternal(offset, size); }
    void DeviceMemory::Invalidate(uint64_t offset, uint64_t size)
    { size = ValidateMappedRange(offset, size); InvalidateInternal(offset, size); }
}
