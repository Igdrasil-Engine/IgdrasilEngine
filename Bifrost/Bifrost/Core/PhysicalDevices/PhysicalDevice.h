#pragma once

#include "../LogicalDevices/LogicalDevice.h"
#include "../../Utils/properties.h"
#include <set>
#include <vector>

#include "PhysicalDeviceProperties.h"
#include "QueueFamilyProperties.h"


struct PhysicalDeviceExtensions {

    const char* extensionName;
    uint32_t specVersionMajor, specVersionMinor, specVersionPatch;
};


class PhysicalDevice
{
protected:
    virtual std::set<const char*> GetFeatures() const;
    virtual PhysicalDeviceProperties GetProperties() const;
    virtual std::vector<QueueFamiliyProperties> GetQueueFamilies() const;
    virtual std::vector<PhysicalDeviceExtensions> GetExtensions() const;
    
    
public:
    PhysicalDevice();
    virtual ~PhysicalDevice() = default;
    virtual LogicalDevice CreateLogicalDevice(const char* name) const;

    virtual bool HasExtension(const char* extensionName) const;
    virtual bool HasFeature(const char* featureName) const;

    GET(PhysicalDevice, std::set<const char*>, Features, {
        return GetFeatures();
    })
    GET(PhysicalDevice, PhysicalDeviceProperties, Properties, {
        return GetProperties();
    })
    GET(PhysicalDevice, std::vector<QueueFamiliyProperties>, QueueFamilies, {
        return GetQueueFamilies();
    })
    GET(PhysicalDevice, std::vector<PhysicalDeviceExtensions>, Extensions, {
        return GetExtensions();
    })
};
