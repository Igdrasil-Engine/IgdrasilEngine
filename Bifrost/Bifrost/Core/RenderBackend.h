#pragma once

#include <cstdint>
#include <vector>
#include <memory>
#include <map>
#include <string>
#include <Windows.h>

#include "../Utils/properties.h"
#include "LogicalDevices/LogicalDevice.h"
#include "PhysicalDevices/PhysicalDevice.h"
#include "Window/Backend/BackendWindowData.h"



#define BIFROST_ENGINE_NAME "Bifrost Engine"
#define BIFROST_ENGINE_VERSION_MAJOR 0
#define BIFROST_ENGINE_VERSION_MINOR 1
#define BIFROST_ENGINE_VERSION_PATCH 0

namespace bifrost
{
    class Window;
    enum class DebugMessengerSeverity : uint32_t {
        Debug = 1,
        Info = 2,
        Warning = 4,
        Error = 8,
        Critical = 16
    };
#if defined(_WIN32) || defined(_WIN64)
    DEFINE_ENUM_FLAG_OPERATORS(DebugMessengerSeverity)
    #endif

    enum class DebugMessengerMessageType : uint32_t {
        General = 1,
        Validation = 2,
        Performance = 4,
        DeviceAddressBinding = 8
    };
#if defined(_WIN32) || defined(_WIN64)
    DEFINE_ENUM_FLAG_OPERATORS(DebugMessengerMessageType)
    #endif


    struct RenderBackendInitProperties
    {
        const char* applicationName;
        uint32_t appVersionMajor, appVersionMinor, appVersionPatch;
        std::vector<char const*> validationLayers;
        bool enableValidationLayers = false;
        DebugMessengerSeverity validationSeverity = DebugMessengerSeverity::Warning | DebugMessengerSeverity::Error;
        DebugMessengerMessageType validationMessageType = DebugMessengerMessageType::General | DebugMessengerMessageType::Performance | DebugMessengerMessageType::Validation;
        bool enableSynchronizationValidation = false;
    };

    class RenderBackend
    {
        friend class BackendWindowData;
    private:
        bool _useDefaultBufferSwapchain;
        int _api;
        mutable std::vector<BackendWindowData*> _windows;
        void RegisterWindow(BackendWindowData* window) const;
        void UnregisterWindow(BackendWindowData* window) const;

    protected:
        PhysicalDevice* _preferredPhysicalDevice = nullptr;
        std::vector<std::unique_ptr<PhysicalDevice>> _physicalDevices;
        std::map<std::string, std::unique_ptr<LogicalDevice>> _logicalDevices;
        std::vector<char const*> _layers;
        std::vector<char const*> _extensions;
        explicit RenderBackend(bool useDefaultBufferSwapchain, int api = 0);

        virtual std::vector<PhysicalDevice*> GetPhysicalDevices() const;
    
    
    public:
        virtual ~RenderBackend();
        RenderBackend(const RenderBackend&) = delete;
        RenderBackend& operator=(const RenderBackend&) = delete;
        RenderBackend(RenderBackend&&) = delete;
        RenderBackend& operator=(RenderBackend&&) = delete;
        GET(RenderBackend, bool, UseDefaultBufferSwapchain, {
            return _useDefaultBufferSwapchain;
        })
        GET(RenderBackend, int, API, {
            return _api;
        })
        GET(RenderBackend, const std::vector<char const*>&, Layers, {
            return _layers;
        })
        GET(RenderBackend, const std::vector<char const*>&, Extensions, {
            return _extensions;
        })

        virtual void Initialize(const RenderBackendInitProperties& properties);
        virtual void Shutdown();

        // Borrowed handles remain valid until Shutdown().
        GET(RenderBackend, std::vector<PhysicalDevice*>, PhysicalDevices, {
            return GetPhysicalDevices();
        })

        virtual void SetPreferredPhysicalDevice(PhysicalDevice* device);

        // The backend owns the returned device until DestroyLogicalDevice() or Shutdown().
        virtual LogicalDevice& CreateLogicalDevice(const LogicalDeviceProperties& properties);
        virtual LogicalDevice& GetLogicalDevice(const char* name);
        virtual void DestroyLogicalDevice(const char* name);
        virtual void DestroyLogicalDevice(LogicalDevice& device);
    

        virtual BackendWindowData* InitializeWindow(Window* window) const;
    };
}
