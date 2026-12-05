#pragma once
#include "DeviceState.h"
#include "SlotResources.h"
#include "InputEvent.h"
#include "../RenderView.h"
#include "../../Core/Window/Window.h"
#include "../../Core/Frames/FrameContext.h"
#include <deque>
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
        std::deque<InputEvent> input;
        bool cursorCaptured = false;
        double savedCursorX = 0, savedCursorY = 0;
        int savedCursorMode = GLFW_CURSOR_NORMAL, savedRawMotion = GLFW_FALSE;
        void SetCursorCaptured(bool captured);
        ~WindowState();
        void Close() noexcept;
        void Cancel(uint64_t serial) noexcept;
        void ClearDepth();
        void Record(const RenderView& view, const std::vector<DrawRequest>& draws, const std::vector<PassRequest>& passes);
        void CommitPasses(const std::vector<PassRequest>& passes);
        void PrepareComputeDescriptors(SlotResources& slot, size_t count);
        void RecordCompute(const PassRequest& pass, SlotResources& slot, size_t index, std::map<TextureState*,bool>& initialized);
        Buffer& WriteUniform(std::vector<Buffer*>& buffers, size_t index, const void* data, size_t size);
        void AttachInput();
        Buffer& PrepareParameters(std::vector<Buffer*>& buffers, size_t index, const std::shared_ptr<const std::vector<uint8_t>>& data);
        uint32_t DrainInput(InputEvent* destination, uint32_t capacity);
    };
}
