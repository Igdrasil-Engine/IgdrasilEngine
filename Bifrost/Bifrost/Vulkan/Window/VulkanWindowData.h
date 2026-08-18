#pragma once

#include "../../Core/Window/BackendWindowData.h"
#include "../../Core/Window/Window.h"

class VulkanWindowData : public BackendWindowData
{
public:
    VulkanWindowData(Window* window);
    void Close() override;
};
