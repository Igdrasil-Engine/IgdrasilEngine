#include "PhysicalDevice.h"

std::set<const char*> PhysicalDevice::GetFeatures() const
{
    return {};
}

PhysicalDeviceProperties PhysicalDevice::GetProperties() const
{
    return {};   
}

std::vector<QueueFamiliyProperties> PhysicalDevice::GetQueueFamilies() const
{
    return {};  
}

std::vector<PhysicalDeviceExtensions> PhysicalDevice::GetExtensions() const
{
    return {}; 
}

PhysicalDevice::PhysicalDevice() :
Features(this),
Properties(this),
QueueFamilies(this),
Extensions(this)
{
}

LogicalDevice PhysicalDevice::CreateLogicalDevice(const char* name) const
{
    return {name};
}

bool PhysicalDevice::HasExtension(const char* extensionName) const
{
    return false;
}

bool PhysicalDevice::HasFeature(const char* featureName) const
{
    return false;
}
