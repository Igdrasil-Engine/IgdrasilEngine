#pragma once
#include "../../Bifrost/Core/Images/ImageView.h"
#include <string>
class TestImageView final : public bifrost::ImageView
{
    std::vector<std::string>& _events;
public:
    TestImageView(bifrost::LogicalDevice& device, const bifrost::ImageViewProperties& p, std::vector<std::string>& events)
        : ImageView(device, p), _events(events) {}
    ~TestImageView() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return;
        ReleaseDependents(); _events.push_back("image view released"); DeviceResource::Release();
    }
};
