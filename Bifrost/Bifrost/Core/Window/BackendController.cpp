#include "BackendController.h"

#include <algorithm>
#include <vector>

#include "../../Utils/BifrostLogging.h"

void BackendController::InvokeLifecycleCallback(BackendControllerLifecycleCallback callback, void* userData) const
{
    if (callback != nullptr)
    {
        callback(const_cast<BackendController*>(this), userData);
    }
}

void BackendController::SetBackend(RenderBackend* backend)
{
    InvokeLifecycleCallback(_changeBackendCallback, _changeBackendUserData);
    if (_backend == backend) return;
    if (_backend != nullptr) _backend->Shutdown();
    _backend = backend;
    _backend->Initialize(_properties);
    InvokeLifecycleCallback(_backendLoadingCallback, _backendLoadingUserData);
    auto devices = _backend->getPhysicalDevices();
    if (devices.empty())
    {
        BF_LOG_ERROR("No physical devices found for the new backend.");
        return;
    }
    if (_physicalDeviceOrderFunction != nullptr)
    {
        std::vector<PhysicalDevice*> deviceVector;
        for (auto device_vector : devices)
            deviceVector.push_back(device_vector);
        
        std::sort(
            deviceVector.begin(),
            deviceVector.end(),
            [this](PhysicalDevice* leftDevice, PhysicalDevice* rightDevice)
            {
                return _physicalDeviceOrderFunction(leftDevice) < _physicalDeviceOrderFunction(rightDevice);
            }
        );
        devices = deviceVector;
    }
    auto preferredDevice = devices[0];
    if (preferredDevice == nullptr)
    {
        BF_LOG_ERROR("No physical devices found for the new backend.");
        return;
    }
    _backend->SetPreferredPhysicalDevice(preferredDevice);
    InvokeLifecycleCallback(_changeBackendCompletedCallback, _changeBackendCompletedUserData);
}

BackendController::BackendController(RenderBackend* backend, const RenderBackendInitProperties& properties) :
_properties(properties),
Backend(this),
PhysicalDeviceOrderFunction(this),
BackendProperties(this)
{
    SetBackend(backend);
}

void BackendController::SetChangeBackendCallback(BackendControllerLifecycleCallback callback, void* userData)
{
    _changeBackendCallback = callback;
    _changeBackendUserData = userData;
}

void BackendController::SetBackendLoadingCallback(BackendControllerLifecycleCallback callback, void* userData)
{
    _backendLoadingCallback = callback;
    _backendLoadingUserData = userData;
}

void BackendController::SetChangeBackendCompletedCallback(BackendControllerLifecycleCallback callback, void* userData)
{
    _changeBackendCompletedCallback = callback;
    _changeBackendCompletedUserData = userData;
}
