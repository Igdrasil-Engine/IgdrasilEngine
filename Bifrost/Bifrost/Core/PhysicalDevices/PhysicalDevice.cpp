#include "PhysicalDevice.h"

#include <cstring>

using namespace bifrost;
namespace
{
    bool ContainsFeatureName(const std::set<const char*>& features, const char* featureName)
    {
        for (const auto* currentFeatureName : features)
        {
            if (strcmp(currentFeatureName, featureName) == 0)
                return true;
        }

        return false;
    }
}

std::set<const char*> PhysicalDevice::GetFeatures() const
{
    return QueryFeatures({});
}

std::set<const char*> PhysicalDevice::QueryFeaturesInternal(const PhysicalDeviceFeatureQuery& query) const
{
    (void)query;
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

bool PhysicalDevice::IsWindowSupported(uint32_t queueFamilyIndex, const BackendWindowData* data) const
{
    return false;
}

SurfaceCapabilities PhysicalDevice::GetSurfaceCapabilities(const BackendWindowData* data) const
{
    return {};
}

std::vector<SurfaceFormat> PhysicalDevice::GetSurfaceFormats(const BackendWindowData* data) const
{
    return {};
}

std::vector<PresentMode> PhysicalDevice::GetSurfacePresentModes(const BackendWindowData* data) const
{
    (void)data;
    return {};
}

PhysicalDevice::PhysicalDevice() :
Features(this),
Properties(this),
QueueFamilies(this),
Extensions(this),
Backend(this),
_backend(nullptr)
{
}

PhysicalDevice::PhysicalDevice(const RenderBackend* backend) :
Features(this),
Properties(this),
QueueFamilies(this),
Extensions(this),
Backend(this),
_backend(backend)
{
}

std::unique_ptr<LogicalDevice> PhysicalDevice::CreateLogicalDevice(const LogicalDeviceProperties& properties) const
{
    return std::make_unique<LogicalDevice>(this, properties.name);
}

std::set<const char*> PhysicalDevice::QueryFeatures(const PhysicalDeviceFeatureQuery& query) const
{
    return QueryFeaturesInternal(query);
}

bool PhysicalDevice::HasExtension(const char* extensionName) const
{
    (void)extensionName;
    return false;
}

bool PhysicalDevice::HasFeature(const char* featureName) const
{
    PhysicalDeviceFeatureQuery query;
    query.featureSets.insert("features12");
    query.featureSets.insert("features13");

    return ContainsFeatureName(QueryFeatures(query), featureName);
}
