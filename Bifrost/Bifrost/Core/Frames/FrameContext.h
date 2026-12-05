#pragma once
#include "../Resources/Format.h"
#include "../Images/ImageLayout.h"
#include <cstdint>
namespace bifrost
{
    class CommandBuffer; class Image; class ImageView;
    /// Borrowed handles valid only for the current BeginFrame/EndFrame or CancelFrame pair.
    struct FrameContext
    {
        uint32_t slot = 0, imageIndex = UINT32_MAX, width = 0, height = 0;
        uint64_t generation = 0, serial = 0;
        Format format = Format::Undefined;
        CommandBuffer* commands = nullptr;
        Image* image = nullptr;
        ImageView* view = nullptr;
        ImageLayout previousLayout = ImageLayout::Undefined;
    };
}
