#pragma once
#include <string>
#include <cstdint>
namespace bifrost::forge
{
    struct WindowOptions
    {
        std::string title = "Bifrost Forge";
        uint32_t width = 960, height = 640, framesInFlight = 2;
        bool resizable = true, verticalSync = true;
    };
}
