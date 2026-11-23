#include "BackendWindowData.h"


#include "../../RenderBackend.h"
#include <stdexcept>

namespace bifrost
{
    BackendWindowData::BackendWindowData(const RenderBackend* backend) :
    _backend(backend),
    SwapChains(this)
    {
        if (_backend != nullptr) _backend->RegisterWindow(this);
    }

    SwapChain& BackendWindowData::CreateSwapChain(LogicalDevice& device)
    {
        throw std::logic_error("This backend does not implement swap chains.");
    }

    BackendWindowData::~BackendWindowData()
    {
        BackendWindowData::Close();
    }

    void BackendWindowData::Close()
    {
        for (auto& swapChain : _swapChains)
            swapChain->Release();
        _swapChains.clear();
        if (_backend != nullptr)
            _backend->UnregisterWindow(this);
        _backend = nullptr;
    }
}
