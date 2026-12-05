#pragma once
#include "MemoryProperty.h"
#include <cstdint>
#include <limits>

namespace bifrost
{
    /// Dedicated allocation owned by its buffer/image. Map and cache operations require external GPU synchronization.
    class DeviceMemory
    {
        uint64_t _size;
        MemoryProperty _properties;
        void* _mapped = nullptr;
    protected:
        DeviceMemory(uint64_t size, MemoryProperty properties) : _size(size), _properties(properties) {}
        virtual void* MapInternal() = 0;
        virtual void UnmapInternal() = 0;
        virtual void FlushInternal(uint64_t offset, uint64_t size) = 0;
        virtual void InvalidateInternal(uint64_t offset, uint64_t size) = 0;
        uint64_t ValidateMappedRange(uint64_t offset, uint64_t size) const;
    public:
        static constexpr uint64_t WholeSize = (std::numeric_limits<uint64_t>::max)();
        virtual ~DeviceMemory() = default;
        DeviceMemory(const DeviceMemory&) = delete;
        DeviceMemory& operator=(const DeviceMemory&) = delete;
        DeviceMemory(DeviceMemory&&) = delete;
        DeviceMemory& operator=(DeviceMemory&&) = delete;
        uint64_t getSize() const { return _size; }
        MemoryProperty getProperties() const { return _properties; }
        bool getIsMapped() const { return _mapped != nullptr; }
        /// Maps the whole allocation; repeated Map requires Unmap first.
        void* Map();
        void Unmap();
        /// Cache ranges are rounded to non-coherent atom boundaries by the backend.
        void Flush(uint64_t offset = 0, uint64_t size = WholeSize);
        void Invalidate(uint64_t offset = 0, uint64_t size = WholeSize);
    };
}
