#include "VulkanShader.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Resources/WaitForResourceIdle.h"
#include <cstring>
namespace bifrost::vulkan
{
    VulkanShader::VulkanShader(VulkanLogicalDevice& device, const ShaderProperties& p) : Shader(device, p)
    {
        if ((!p.codeFormat.empty() && p.codeFormat != "spirv") || p.code.size() < 20 || p.code.size() % 4)
            throw std::invalid_argument("Vulkan shader adapter requires SPIR-V words (codeFormat=spirv or adapter-native).");
        _words.resize(p.code.size() / 4); std::memcpy(_words.data(), p.code.data(), p.code.size());
        if (_words[0] != 0x07230203u || _words[1] < 0x00010000u || _words[1] > 0x00010600u ||
            (_words[1] & 0xffu) || !_words[3] || _words[4])
            throw std::invalid_argument("Invalid SPIR-V header.");
        for (size_t i = 5; i < _words.size();)
        {
            const auto count = _words[i] >> 16;
            if (!count || count > _words.size() - i) throw std::invalid_argument("Invalid SPIR-V instruction bounds.");
            i += count;
        }
        vk::ShaderModuleCreateInfo info{}; info.codeSize = p.code.size(); info.pCode = _words.data();
        _module = vk::raii::ShaderModule(device.getInternal(), info);
    }
    bool VulkanShader::HasEntryPoint(ShaderStageFlags stage, const std::string& name) const
    {
        EnsureAlive();
        uint32_t model;
        switch(stage) {
        case ShaderStageFlags::Vertex: model = 0; break;
        case ShaderStageFlags::TessellationControl: model = 1; break;
        case ShaderStageFlags::TessellationEvaluation: model = 2; break;
        case ShaderStageFlags::Geometry: model = 3; break;
        case ShaderStageFlags::Fragment: model = 4; break;
        case ShaderStageFlags::Compute: model = 5; break;
        default: return false;
        }
        for (size_t i = 5; i < _words.size(); i += _words[i] >> 16)
        {
            const auto count = _words[i] >> 16;
            if ((_words[i] & 0xffffu) != 15 || count < 4 || _words[i + 1] != model) continue;
            std::string entry;
            for (size_t word = i + 3; word < i + count; ++word)
                for (uint32_t shift = 0; shift < 32; shift += 8)
                {
                    const char c = static_cast<char>((_words[word] >> shift) & 0xffu);
                    if (!c) { if (entry == name) return true; word = i + count; break; }
                    entry += c;
                }
        }
        return false;
    }
    VulkanShader::~VulkanShader() { Release(); }
    void VulkanShader::Release()
    {
        if (getIsReleased()) return;
        // Shader modules are no longer needed by already-created pipelines.
        ReleaseDependents(); _module.clear(); DeviceResource::Release();
    }
}
