#pragma once

#include "../../Utils/properties.h"
#include <set>
#include <vector>
#include <memory>

#include "PhysicalDeviceProperties.h"
#include "PhysicalDeviceFeatureQuery.h"
#include "QueueFamilyProperties.h"
#include "../Window/Backend//BackendWindowData.h"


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
        PhysicalDevice(const PhysicalDevice&) = delete;
        PhysicalDevice& operator=(const PhysicalDevice&) = delete;
        PhysicalDevice(PhysicalDevice&&) = delete;
        PhysicalDevice& operator=(PhysicalDevice&&) = delete;
        // Transfers ownership to the caller; the physical device must outlive the result.
        virtual std::unique_ptr<LogicalDevice> CreateLogicalDevice(const LogicalDeviceProperties& properties) const;
        virtual std::set<const char*> QueryFeatures(const PhysicalDeviceFeatureQuery& query) const;

        virtual bool HasExtension(const char* extensionName) const;
        virtual bool HasFeature(const char* featureName) const;
        
        virtual bool IsWindowSupported(uint32_t queueFamilyIndex, const BackendWindowData* data) const;
        virtual SurfaceCapabilities GetSurfaceCapabilities(const BackendWindowData* data) const;
        virtual std::vector<SurfaceFormat> GetSurfaceFormats(const BackendWindowData* data) const;
        virtual std::vector<PresentMode> GetSurfacePresentModes(const BackendWindowData* data) const;

        GET(PhysicalDevice, const std::set<const char*>, Features, {
            return GetFeatures();
        })
        GET(PhysicalDevice, const PhysicalDeviceProperties, Properties, {
            return GetProperties();
        })
        GET(PhysicalDevice, const std::vector<QueueFamiliyProperties>, QueueFamilies, {
            return GetQueueFamilies();
        })
        GET(PhysicalDevice, const std::vector<PhysicalDeviceExtensions>, Extensions, {
            return GetExtensions();
        })
        GET(PhysicalDevice, const RenderBackend*, Backend, {
            return _backend;
        })
    };
}
