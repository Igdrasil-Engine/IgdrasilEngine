#pragma once

#include "../../../Core/RenderBackend.h"
#include "../../../Utils/properties.h"

namespace bifrost
{
    class BackendController;

    using BackendControllerLifecycleCallback = void(*)(BackendController* window, void* userData);
    using PhysicalDeviceOrderFunction = long(*)(const PhysicalDevice& device);

    class BackendController
    {
    private:
        const RenderBackendInitProperties _properties;
        RenderBackend* _backend = nullptr;
        BackendControllerLifecycleCallback _changeBackendCallback = nullptr;
        void* _changeBackendUserData = nullptr;
        BackendControllerLifecycleCallback _backendLoadingCallback = nullptr;
        void* _backendLoadingUserData = nullptr;
        BackendControllerLifecycleCallback _changeBackendCompletedCallback = nullptr;
        void* _changeBackendCompletedUserData = nullptr;

        bifrost::PhysicalDeviceOrderFunction _physicalDeviceOrderFunction = nullptr;

        void InvokeLifecycleCallback(BackendControllerLifecycleCallback callback, void* userData) const;
        void SetBackend(RenderBackend* backend);
    public:
        BackendController(RenderBackend* backend, RenderBackendInitProperties properties);
        
        GETSET(BackendController, RenderBackend*, Backend, {
            return _backend;
        }, {
            SetBackend(value);
        })
        GETSET(BackendController, const bifrost::PhysicalDeviceOrderFunction&, PhysicalDeviceOrderFunction, {
            return _physicalDeviceOrderFunction;
        }, {
            _physicalDeviceOrderFunction = value;
        })

        void SetChangeBackendCallback(BackendControllerLifecycleCallback callback, void* userData);
        void SetBackendLoadingCallback(BackendControllerLifecycleCallback callback, void* userData);
        void SetChangeBackendCompletedCallback(BackendControllerLifecycleCallback callback, void* userData);

        GET(BackendController, const RenderBackendInitProperties&, BackendProperties, {
            return _properties;
        })
    };
}
