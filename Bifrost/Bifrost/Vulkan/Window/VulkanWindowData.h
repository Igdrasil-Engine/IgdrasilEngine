#pragma once

#include "../../Core/Window/BackendWindowData.h"

class VulkanWindowData : public BackendWindowData
{
public:
    VulkanWindowData();
    void Close() override;
};
