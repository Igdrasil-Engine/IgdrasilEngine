#pragma once
#include "DeviceState.h"
#include "SlotResources.h"
#include "../RenderView.h"
#include "../../Core/Window/Window.h"
#include "../../Core/Frames/FrameContext.h"
namespace bifrost { class FrameLoop; }
namespace bifrost::forge::detail
{
    struct WindowState
    {
        std::shared_ptr<DeviceState> owner;
        std::unique_ptr<Window> window;
        std::string title;
        SwapChain* swapchain = nullptr;
        FrameLoop* loop = nullptr;
        FrameContext current;
        bool active = false, closed = false;
        uint64_t generation = UINT64_MAX;
        uint32_t width = 0, height = 0;
        std::vector<SlotResources> slots;
        ~WindowState();
        void Close() noexcept;
        void Cancel(uint64_t serial) noexcept;
        void ClearDepth();
        void Record(const RenderView& view, const std::vector<DrawRequest>& draws);
    };
}
