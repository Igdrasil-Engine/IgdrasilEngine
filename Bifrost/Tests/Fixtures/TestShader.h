#pragma once
#include "../../Bifrost/Core/Shaders/Shader.h"
class TestShader final : public bifrost::Shader
{
public:
    TestShader(bifrost::LogicalDevice& device, const bifrost::ShaderProperties& p) : Shader(device, p) {}
    bool HasEntryPoint(bifrost::ShaderStageFlags stage, const std::string& entry) const override
    { EnsureAlive(); return entry == "main" && getProperties().code[0] == static_cast<uint8_t>(stage); }
};
