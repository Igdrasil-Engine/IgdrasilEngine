#pragma once

#include "../../Core/Window/BackendWindowData.h"
#include "../../Core/Window/Window.h"

namespace bifrost::vulkan
{
    class VulkanWindowData : public BackendWindowData
    {
    public:
        VulkanWindowData(Window* window);
        void Close() override;
    };
}
