#pragma once
#include "../Resources/DeviceResource.h"
#include "DescriptorWrite.h"
#include "DynamicBufferRange.h"
#include <map>
namespace bifrost
{
    class DescriptorPool;
    class DescriptorSetLayout;
    /// Pool-owned descriptor set. Updates require no pending GPU use of the set.
    class DescriptorSet : public DeviceResource
    {
        DescriptorPool& _pool;
        DescriptorSetLayout* _layout;
        std::map<std::pair<uint32_t, uint32_t>, DynamicBufferRange> _dynamicRanges;
    protected:
        DescriptorSet(DescriptorPool& pool, DescriptorSetLayout& layout);
        virtual void UpdateInternal(const std::vector<DescriptorWrite>& writes) = 0;
    public:
        DescriptorPool& getPool() const { return _pool; }
        DescriptorSetLayout* getLayout() const { return _layout; }
        void Update(const std::vector<DescriptorWrite>& writes);
        std::vector<DynamicBufferRange> GetDynamicBufferRanges() const;
        void Release() override { if (getIsReleased()) return; _layout = nullptr; DeviceResource::Release(); }
    };
}
