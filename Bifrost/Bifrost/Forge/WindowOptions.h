#pragma once
#include <string>
#include <cstdint>
#include <optional>
#include "../Core/Frames/PresentMode.h"
namespace bifrost::forge
{
    struct WindowOptions
    {
        std::string title = "Bifrost Forge";
        uint32_t width = 960, height = 640, framesInFlight = 2;
        uint32_t preferredImageCount = 3;
        bool resizable = true, verticalSync = true;
        std::optional<PresentMode> presentMode;
    };
}
