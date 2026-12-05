#pragma once
#include <string>
#include <cstdint>
#include <optional>
#include "../Core/Frames/PresentMode.h"
#include "../Core/Window/Window.h"
namespace bifrost::forge
{
    struct WindowOptions
    {
        std::string title = "Bifrost Forge";
        uint32_t width = 960, height = 640, framesInFlight = 2;
        uint32_t preferredImageCount = 3;
        bool resizable = true, verticalSync = true;
        WindowMode mode = WindowMode::Windowed;
        WindowBorder border = WindowBorder::Normal;
        WindowState state = WindowState::Normal;
        int32_t x = 100, y = 100, monitorIndex = 0, refreshRate = 60;
        std::optional<PresentMode> presentMode;
    };
}
