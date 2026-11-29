#include "RenderWindow.h"
#include "Detail/WindowState.h"
#include "../Core/Frames/FrameLoop.h"
#include "../Core/Descriptors/DescriptorPool.h"
#include <climits>
namespace bifrost::forge
{
    RenderWindow::~RenderWindow() { Close(); }
    RenderWindow::RenderWindow(RenderWindow&& other) noexcept : _state(std::move(other._state)) {}
    RenderWindow& RenderWindow::operator=(RenderWindow&& other) noexcept
    { if (this != &other) { Close(); _state = std::move(other._state); } return *this; }
    void RenderWindow::Close() noexcept { if (_state) _state->Close(); }
    bool RenderWindow::Update()
    {
        if (!_state || _state->closed) return false;
        if (_state->active) throw std::logic_error("Present or cancel the Forge frame before updating its window.");
        _state->window->Update();
        if (_state->window->getIsClosed()) { _state->Close(); return false; }
        return true;
    }
    void RenderWindow::SetCursorCaptured(bool captured)
    {
        if (!_state || _state->closed)
        {
            if (!captured) return;
            throw std::logic_error("Forge window is closed.");
        }
        _state->SetCursorCaptured(captured);
    }
    bool RenderWindow::IsCursorCaptured() const { return _state && !_state->closed && _state->cursorCaptured; }
    Frame RenderWindow::BeginFrame()
    {
        Frame result;
        if (!_state || _state->closed) return result;
        if (_state->active) throw std::logic_error("Forge window already has an active frame.");
        const auto next = _state->loop->BeginFrame();
        if (next.status == FrameStatus::SurfaceLost) throw std::runtime_error("Forge window surface was lost.");
        if (next.status != FrameStatus::Ready) return result;
        _state->current = next.frame; _state->active = true;
        try
        {
            auto& slot = _state->slots.at(next.frame.slot);
            // The slot fence has completed. Reuse descriptor sets instead of freeing
            // them: Vulkan descriptor destruction conservatively waits the whole device.
            slot.retained.clear();
            slot.retainedPasses.clear();
        }
        catch (...) { _state->Cancel(next.frame.serial); throw; }
        result._window = _state; result._serial = next.frame.serial; return result;
    }
    void RenderWindow::SetSize(uint32_t width, uint32_t height)
    {
        if (!_state || _state->closed) throw std::logic_error("Forge window is closed.");
        if (!width || !height || width > INT_MAX || height > INT_MAX) throw std::invalid_argument("Invalid window dimensions.");
        _state->window->SetSize(int(width), int(height));
    }
    void RenderWindow::SetMinimized(bool minimized)
    {
        if (!_state || _state->closed) throw std::logic_error("Forge window is closed.");
        _state->window->SetState(minimized ? bifrost::WindowState::Minimized : bifrost::WindowState::Normal);
    }
    uint32_t RenderWindow::DrainInput(detail::InputEvent* destination, uint32_t capacity)
    {
        if (!_state || _state->closed) return 0;
        return _state->DrainInput(destination, capacity);
    }
}
