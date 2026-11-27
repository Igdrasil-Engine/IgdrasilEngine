#include "Frame.h"
#include "Detail/WindowState.h"
#include "Detail/MeshState.h"
#include "Detail/MaterialState.h"
#include "Detail/InstanceBufferState.h"
#include "../Core/Frames/FrameLoop.h"
#include <cmath>
#include <stdexcept>
namespace bifrost::forge
{
    Frame::Frame() = default;
    Frame::~Frame() { Cancel(); }
    Frame::Frame(Frame&& other) noexcept : _window(std::move(other._window)), _serial(other._serial), _view(other._view), _draws(std::move(other._draws)) {}
    Frame& Frame::operator=(Frame&& other) noexcept
    {
        if (this != &other) { Cancel(); _window = std::move(other._window); _serial = other._serial; _view = other._view; _draws = std::move(other._draws); }
        return *this;
    }
    Frame::operator bool() const noexcept
    { return _window && !_window->closed && _window->active && _window->current.serial == _serial; }
    void Frame::CheckActive() const { if (!bool(*this)) throw std::logic_error("Forge frame is empty, stale or already completed."); }
    void Frame::Cancel() noexcept
    {
        if (_window) _window->Cancel(_serial);
        _window.reset(); _draws.clear();
    }
    void Frame::SetView(const RenderView& view)
    {
        CheckActive();
        if (!std::isfinite(view.verticalFovRadians) || view.verticalFovRadians <= 0 || view.verticalFovRadians >= 3.14159265f ||
            !std::isfinite(view.nearPlane) || !std::isfinite(view.farPlane) || view.nearPlane <= 0 || view.farPlane <= view.nearPlane)
            throw std::invalid_argument("Invalid Forge perspective camera.");
        for (auto v : view.view.values) if (!std::isfinite(v)) throw std::invalid_argument("View matrix must be finite.");
        for (auto v : view.clearColor) if (!std::isfinite(v)) throw std::invalid_argument("Clear color must be finite.");
        _view = view;
    }
    void Frame::Draw(const Mesh& mesh, const Material& material, const Matrix4& transform)
    {
        Draw(mesh, material, transform, {1,1,0,0});
    }
    void Frame::Draw(const Mesh& mesh, const Material& material, const Matrix4& transform, const std::array<float, 4>& uvTransform)
    {
        CheckActive();
        if (!mesh._state || !material._state || !material._state->texture || material._state->instanced ||
            mesh._state->owner != _window->owner || material._state->owner != _window->owner)
            throw std::invalid_argument("Draw needs a mesh and textured material from this Forge context.");
        if (_draws.size() >= 65536) throw std::length_error("Forge frame draw limit exceeded.");
        for (auto v : transform.values) if (!std::isfinite(v)) throw std::invalid_argument("Transform matrix must be finite.");
        for (auto v : uvTransform) if (!std::isfinite(v)) throw std::invalid_argument("UV transform must be finite.");
        _draws.push_back({mesh._state, material._state, material._state->texture, transform, material._state->color, uvTransform, nullptr});
    }
    void Frame::DrawInstanced(const Mesh& mesh, const Material& material, const InstanceBuffer& instances)
    {
        CheckActive();
        if (!mesh._state || !material._state || !instances._state || !material._state->texture || !material._state->instanced ||
            mesh._state->owner != _window->owner || material._state->owner != _window->owner || instances._state->owner != _window->owner)
            throw std::invalid_argument("Instanced draw needs same-context mesh, instanced textured material and instance buffer.");
        if (_draws.size() >= 65536) throw std::length_error("Forge frame draw limit exceeded.");
        _draws.push_back({mesh._state, material._state, material._state->texture, {}, material._state->color, {1,1,0,0}, instances._state});
    }
    void Frame::Present()
    {
        CheckActive();
        auto state = _window;
        try
        {
            state->Record(_view, _draws);
            state->slots.at(state->current.slot).retained = std::move(_draws);
            const auto status = state->loop->EndFrame(state->current);
            state->slots.at(state->current.slot).depthInitialized = true;
            state->active = false; _window.reset();
            if (status == FrameStatus::SurfaceLost) throw std::runtime_error("Forge presentation surface lost.");
        }
        catch (...) { Cancel(); throw; }
    }
}
