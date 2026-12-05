#include "BackendWindowData.h"


#include "../../RenderBackend.h"
#include <stdexcept>
#include <algorithm>

namespace bifrost
{
    BackendWindowData::BackendWindowData(const RenderBackend* backend) :
    _backend(backend),
    SwapChains(this)
    {
        if (_backend != nullptr) _backend->RegisterWindow(this);
    }

    SwapChain& BackendWindowData::CreateSwapChain(LogicalDevice& device, const SwapChainProperties&)
    {
        throw std::logic_error("This backend does not implement swap chains.");
    }

    BackendWindowData::~BackendWindowData()
    {
        BackendWindowData::Close();
    }
    void BackendWindowData::DestroySwapChain(SwapChain& swapChain)
    {
        const auto it = std::find_if(_swapChains.begin(), _swapChains.end(), [&swapChain](const auto& item) { return item.get() == &swapChain; });
        if (it == _swapChains.end()) throw std::invalid_argument("Swapchain is not owned by this window.");
        swapChain.Release(); _swapChains.erase(it);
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
