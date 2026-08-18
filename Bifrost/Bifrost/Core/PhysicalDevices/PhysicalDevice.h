#pragma once

#include "../../Utils/properties.h"
#include <set>
#include <vector>

#include "PhysicalDeviceProperties.h"
#include "PhysicalDeviceFeatureQuery.h"
#include "QueueFamilyProperties.h"
#include "../LogicalDevices/LogicalDevice.h"


namespace bifrost
{

    struct PhysicalDeviceExtensions {

        const char* extensionName;
        uint32_t specVersionMajor, specVersionMinor, specVersionPatch;
    };

    class RenderBackend;

    class PhysicalDevice
    {
    private:
        const RenderBackend* _backend;
    protected:
        virtual std::set<const char*> GetFeatures() const;
        virtual std::set<const char*> QueryFeaturesInternal(const PhysicalDeviceFeatureQuery& query) const;
        virtual PhysicalDeviceProperties GetProperties() const;
        virtual std::vector<QueueFamiliyProperties> GetQueueFamilies() const;
        virtual std::vector<PhysicalDeviceExtensions> GetExtensions() const;
    
    public:
        PhysicalDevice();
        PhysicalDevice(const RenderBackend* backend);
        virtual ~PhysicalDevice() = default;
        virtual LogicalDevice CreateLogicalDevice(const LogicalDeviceProperties& properties) const;
        virtual std::set<const char*> QueryFeatures(const PhysicalDeviceFeatureQuery& query) const;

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
        GET(PhysicalDevice, const RenderBackend*, Backend, {
            return _backend;
        })
    };
}
