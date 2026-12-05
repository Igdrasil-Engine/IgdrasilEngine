#include "BackendController.h"

#include <algorithm>
#include <vector>

#include "../../../Utils/BifrostLogging.h"

using namespace bifrost;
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
        std::sort(
            devices.begin(),
            devices.end(),
            [this](const PhysicalDevice* leftDevice, const PhysicalDevice* rightDevice)
            {
                return _physicalDeviceOrderFunction(*leftDevice) < _physicalDeviceOrderFunction(*rightDevice);
            }
        );
    _backend->SetPreferredPhysicalDevice(devices[0]);
    InvokeLifecycleCallback(_changeBackendCompletedCallback, _changeBackendCompletedUserData);
}

BackendController::BackendController(RenderBackend* backend, RenderBackendInitProperties properties) :
_properties(std::move(properties)),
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
