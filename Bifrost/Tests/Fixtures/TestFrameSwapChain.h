#pragma once
#include "../../Bifrost/Core/Window/Backend/SwapChain.h"
#include "../../Bifrost/Core/LogicalDevices/LogicalDevice.h"
#include "TestImage.h"
#include "TestImageView.h"
#include "TestFence.h"
#include <deque>
class TestFrameSwapChain final : public bifrost::SwapChain
{
    std::vector<std::string>& _events;
    uint32_t _next = 0;
protected:
    void RecreateInternal() override
    {
        _views.clear(); _images.clear();
        bifrost::ImageProperties p{}; p.extent = {64,64,1}; p.usage = bifrost::ImageUsageFlags::ColorAttachment;
        for (uint32_t i = 0; i < 3; ++i)
        {
            auto image = std::make_unique<TestImage>(*getDevice(), p, _events);
            bifrost::ImageViewProperties v{}; v.image = image.get(); v.format = p.format;
            _views.push_back(std::make_unique<TestImageView>(*getDevice(), v, _events)); _images.push_back(std::move(image));
        }
        _info.width = _info.height = 64; _info.imageCount = 3; _info.format = p.format; ++recreations;
    }
    bifrost::SwapChainAcquireResult AcquireInternal(bifrost::Semaphore&, bifrost::Fence* fence, uint64_t) override
    {
        auto result = acquisitions.empty() ? bifrost::SwapChainAcquireResult{bifrost::SwapChainStatus::Success, _next++ % 3} : acquisitions.front();
        if (!acquisitions.empty()) acquisitions.pop_front();
        if (fence && (result.status == bifrost::SwapChainStatus::Success || result.status == bifrost::SwapChainStatus::Suboptimal))
            dynamic_cast<TestFence&>(*fence).Complete();
        return result;
    }
    bifrost::SwapChainStatus PresentInternal(bifrost::Queue&, uint32_t, bifrost::Semaphore&) override
    {
        ++presentations;
        auto result = presentResults.empty() ? bifrost::SwapChainStatus::Success : presentResults.front();
        if (!presentResults.empty()) presentResults.pop_front(); return result;
    }
public:
    std::deque<bifrost::SwapChainAcquireResult> acquisitions;
    std::deque<bifrost::SwapChainStatus> presentResults;
    uint32_t recreations = 0, presentations = 0;
    bool suspended = false;
    bool presentCompletion = true;
    TestFrameSwapChain(bifrost::LogicalDevice& device, std::vector<std::string>& events)
        : SwapChain(device, {device.getQueues().at(0), device.getQueues().at(0), 3, true}), _events(events) { RecreateInternal(); }
    ~TestFrameSwapChain() override { Release(); }
    bool IsSuspended() const override { return suspended; }
    bool SupportsPresentCompletion() const override { return presentCompletion; }
    void Release() override
    {
        if (getIsReleased()) return;
        ReleaseFrameLoop(); _views.clear(); _images.clear(); SwapChain::Release();
    }
};
