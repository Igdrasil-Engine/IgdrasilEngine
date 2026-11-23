#pragma once

#include "../Resources/DeviceResource.h"
#include "ShaderProperties.h"
#include "ShaderStageFlags.h"
#include <string>
namespace bifrost
{
    class Shader : public DeviceResource
    {
        ShaderProperties _properties;
    protected:
        Shader(LogicalDevice& device, const ShaderProperties& properties) : DeviceResource(device), _properties(properties) {}
    public:
        const ShaderProperties& getProperties() const { return _properties; }
        virtual bool HasEntryPoint(ShaderStageFlags stage, const std::string& name) const = 0;
    };
}
