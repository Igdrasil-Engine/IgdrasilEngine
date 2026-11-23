#include "VulkanShaderStage.h"
namespace bifrost::vulkan
{
    VulkanShaderStage::VulkanShaderStage(const ShaderStage& stage) : _entry(stage.entryPoint)
    {
        for (const auto& constant : stage.specialization)
        {
            vk::SpecializationMapEntry entry{}; entry.constantID = constant.id; entry.offset = static_cast<uint32_t>(_data.size()); entry.size = constant.data.size();
            _entries.push_back(entry); _data.insert(_data.end(), constant.data.begin(), constant.data.end());
        }
        _specialization.mapEntryCount = static_cast<uint32_t>(_entries.size()); _specialization.pMapEntries = _entries.data();
        _specialization.dataSize = _data.size(); _specialization.pData = _data.data();
        _info.stage = static_cast<vk::ShaderStageFlagBits>(static_cast<uint32_t>(DescriptorNative(stage.stage)));
        _info.module = *dynamic_cast<const VulkanShader&>(*stage.shader).getInternal(); _info.pName = _entry.c_str();
        if (!_entries.empty()) _info.pSpecializationInfo = &_specialization;
    }
}
