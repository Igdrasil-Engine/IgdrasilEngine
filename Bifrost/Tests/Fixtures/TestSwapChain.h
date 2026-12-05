#pragma once
#include "../../Bifrost/Core/Window/Backend/SwapChain.h"
#include <string>
#include <vector>

class TestSwapChain final : public bifrost::SwapChain
{
    std::vector<std::string>& _events;
public:
    TestSwapChain(bifrost::LogicalDevice& device, std::vector<std::string>& events)
        : SwapChain(device), _events(events) {}
    ~TestSwapChain() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return;
        _events.push_back("swap chain released");
        SwapChain::Release();
    }
};
