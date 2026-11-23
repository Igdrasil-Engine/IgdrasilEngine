#pragma once
#include "../../Bifrost/Core/Window/Backend/BackendWindowData.h"
#include "TestSwapChain.h"

class TestWindowData final : public bifrost::BackendWindowData
{
    std::vector<std::string>& _events;
public:
    TestWindowData(const bifrost::RenderBackend* backend, std::vector<std::string>& events)
        : BackendWindowData(backend), _events(events) {}
    ~TestWindowData() override { Close(); }
    bifrost::SwapChain& CreateSwapChain(bifrost::LogicalDevice& device, const bifrost::SwapChainProperties& = {}) override
    {
        auto chain = std::make_unique<TestSwapChain>(device, _events);
        auto& result = *chain;
        _swapChains.push_back(std::move(chain));
        return result;
    }
    void Close() override
    {
        if (_backend == nullptr) return;
        BackendWindowData::Close();
        _events.push_back("window closed");
    }
};
