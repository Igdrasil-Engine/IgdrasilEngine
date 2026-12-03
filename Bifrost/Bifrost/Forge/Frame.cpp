#include "Frame.h"
#include "Detail/ColorFormats.h"
#include "Detail/WindowState.h"
#include "Detail/MeshState.h"
#include "Detail/MaterialState.h"
#include "Detail/MaterialProgramState.h"
#include "Detail/RenderTargetState.h"
#include "Detail/InstanceBufferState.h"
#include "Detail/ComputeProgramState.h"
#include "../Core/Frames/FrameLoop.h"
#include <cmath>
#include <stdexcept>
namespace bifrost::forge
{
    Frame::Frame() = default;
    Frame::~Frame() { Cancel(); }
    Frame::Frame(Frame&& other) noexcept : _window(std::move(other._window)), _serial(other._serial), _view(other._view), _identity(other._identity), _draws(std::move(other._draws)), _passes(std::move(other._passes)), _passActive(other._passActive) {}
    Frame& Frame::operator=(Frame&& other) noexcept
    {
        if (this != &other) { Cancel(); _window = std::move(other._window); _serial = other._serial; _view = other._view; _identity = other._identity; _draws = std::move(other._draws); _passes = std::move(other._passes); _passActive = other._passActive; }
        return *this;
    }
    void Frame::SetDrawIdentity(uint32_t objectId, uint32_t materialId) { CheckActive(); _identity = {objectId,materialId,0,0}; }
    Frame::operator bool() const noexcept
    { return _window && !_window->closed && _window->active && _window->current.serial == _serial; }
    void Frame::CheckActive() const { if (!bool(*this)) throw std::logic_error("Forge frame is empty, stale or already completed."); }
    void Frame::Cancel() noexcept
    {
        if (_window) _window->Cancel(_serial);
        _window.reset(); _draws.clear(); _passes.clear(); _passActive = false;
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
        if (_passActive) _passes.back().view = view;
    }
    void Frame::BeginPass(const RenderTarget* target, const RenderPassOptions& options)
    {
        CheckActive();
        if (_passActive) throw std::logic_error("End the current render pass before beginning another.");
        if (target && (!target->_state || target->_state->owner != _window->owner))
            throw std::invalid_argument("Render target belongs to a different Forge context.");
        if (!std::isfinite(options.clearDepth) || options.clearDepth < 0 || options.clearDepth > 1)
            throw std::invalid_argument("Depth clear value must be between zero and one.");
        for (auto load : {options.colorLoad,options.depthLoad,options.stencilLoad})
            if (static_cast<unsigned>(load) > 2) throw std::invalid_argument("Invalid attachment load operation.");
        for (auto store : {options.colorStore,options.depthStore,options.stencilStore})
            if (static_cast<unsigned>(store) > 1) throw std::invalid_argument("Invalid attachment store operation.");
        if (_passes.size() >= 1024) throw std::length_error("Forge render pass limit exceeded.");
        if (_passes.empty() && !_draws.empty()) _passes.push_back({nullptr,_view,{},0,_draws.size()});
        _passes.push_back({target ? target->_state : nullptr,_view,options,_draws.size(),0}); _passActive = true;
    }
    void Frame::EndPass()
    {
        CheckActive();
        if (!_passActive) throw std::logic_error("No explicit render pass is active.");
        _passes.back().count = _draws.size() - _passes.back().first; _passActive = false;
    }
    void Frame::Dispatch(const ComputeProgram& program, const RenderTarget& target, uint32_t x, uint32_t y, uint32_t z,
        uint32_t colorIndex, const Texture* inputColor, const Texture* inputDepth, const Texture* inputIds)
    {
        CheckActive();
        if (_passActive) throw std::logic_error("Compute dispatch must be outside a graphics pass.");
        if (!program._state || program._state->owner != _window->owner || !target._state || target._state->owner != _window->owner ||
            !target._state->description.storage || colorIndex >= target._state->colors.size())
            throw std::invalid_argument("Dispatch requires a same-context program and storage color target.");
        for (const auto* input : {inputColor,inputDepth,inputIds})
            if (input && (!input->_state || input->_state->owner != _window->owner)) throw std::invalid_argument("Compute inputs must belong to this context.");
        if (inputDepth && inputDepth->_state->aspect != ImageAspect::Depth) throw std::invalid_argument("InputDepth requires a depth texture.");
        if (inputColor && inputColor->_state->aspect != ImageAspect::Color) throw std::invalid_argument("InputColor requires a color texture.");
        if (inputColor && detail::IsUnsignedColor(inputColor->ColorFormat())) throw std::invalid_argument("Unsigned texture requires inputIds or a typed property.");
        if (inputIds && detail::UnsignedChannels(inputIds->ColorFormat()) < 2) throw std::invalid_argument("Input IDs require unsigned RG/RGBA.");
        program._state->ValidateDispatch(x,y,z);
        if (program._state->outputFormat != target._state->description.colorFormats[colorIndex])
            throw std::invalid_argument("Compute output format does not match the storage attachment.");
        if (_passes.size() >= 1024) throw std::length_error("Forge pass limit exceeded.");
        if (_passes.empty() && !_draws.empty()) _passes.push_back({nullptr,_view,{},0,_draws.size()});
        detail::PassRequest pass{}; pass.target = target._state; pass.compute = program._state; pass.parameters = program._state->parameters; pass.textureParameters = program._state->textureParameters; pass.view = _view;
        pass.outputIndex = colorIndex; pass.groupsX = x; pass.groupsY = y; pass.groupsZ = z;
        pass.inputColor = inputColor ? inputColor->_state : nullptr; pass.inputDepth = inputDepth ? inputDepth->_state : nullptr; pass.inputIds = inputIds ? inputIds->_state : nullptr;
        _passes.push_back(std::move(pass));
    }
    void Frame::Draw(const Mesh& mesh, const Material& material, const Matrix4& transform)
    {
        Draw(mesh, material, transform, {1,1,0,0});
    }
    void Frame::Draw(const Mesh& mesh, const Material& material, const Matrix4& transform, const std::array<float, 4>& uvTransform)
    {
        CheckActive();
        if (!_passes.empty() && !_passActive) throw std::logic_error("Begin a render pass before drawing.");
        if (!mesh._state || !material._state || !material._state->texture || material._state->instanced ||
            mesh._state->owner != _window->owner || material._state->owner != _window->owner)
            throw std::invalid_argument("Draw needs a mesh and textured material from this Forge context.");
        if (_draws.size() >= 65536) throw std::length_error("Forge frame draw limit exceeded.");
        for (auto v : transform.values) if (!std::isfinite(v)) throw std::invalid_argument("Transform matrix must be finite.");
        for (auto v : uvTransform) if (!std::isfinite(v)) throw std::invalid_argument("UV transform must be finite.");
        _draws.push_back({mesh._state, material._state, material._state->texture, transform, material._state->color, uvTransform, nullptr});
        _draws.back().depthTexture = material._state->depthTexture; _draws.back().identity = _identity; _draws.back().idTexture = material._state->idTexture;
        _draws.back().parameters = material._state->parameters; _draws.back().textureParameters = material._state->textureParameters;
        if (material._state->program->depthStencil.usesDepthTexture && !_draws.back().depthTexture)
        { _draws.pop_back(); throw std::logic_error("This material requires a depth texture."); }
    }
    void Frame::DrawInstanced(const Mesh& mesh, const Material& material, const InstanceBuffer& instances, const Matrix4& transform, uint32_t instanceCount)
    {
        CheckActive();
        if (!_passes.empty() && !_passActive) throw std::logic_error("Begin a render pass before drawing.");
        if (!mesh._state || !material._state || !instances._state || !material._state->texture || !material._state->instanced ||
            mesh._state->owner != _window->owner || material._state->owner != _window->owner || instances._state->owner != _window->owner)
            throw std::invalid_argument("Instanced draw needs same-context mesh, instanced textured material and instance buffer.");
        if (instanceCount > instances._state->count) throw std::out_of_range("Instance prefix exceeds buffer count.");
        if (_draws.size() >= 65536) throw std::length_error("Forge frame draw limit exceeded.");
        for (auto v : transform.values) if (!std::isfinite(v)) throw std::invalid_argument("Transform matrix must be finite.");
        _draws.push_back({mesh._state, material._state, material._state->texture, transform, material._state->color, {1,1,0,0}, instances._state, instanceCount});
        _draws.back().depthTexture = material._state->depthTexture; _draws.back().identity = _identity; _draws.back().idTexture = material._state->idTexture;
        _draws.back().parameters = material._state->parameters; _draws.back().textureParameters = material._state->textureParameters;
        if (material._state->program->depthStencil.usesDepthTexture && !_draws.back().depthTexture)
        { _draws.pop_back(); throw std::logic_error("This material requires a depth texture."); }
    }
    void Frame::Present()
    {
        CheckActive();
        if (_passActive) throw std::logic_error("End the render pass before presenting.");
        auto state = _window;
        try
        {
            state->Record(_view, _draws, _passes);
            state->slots.at(state->current.slot).retained = std::move(_draws);
            state->slots.at(state->current.slot).retainedPasses = _passes;
            const auto status = state->loop->EndFrame(state->current);
            state->CommitPasses(_passes);
            state->slots.at(state->current.slot).depthInitialized = true;
            state->active = false; _window.reset();
            if (status == FrameStatus::SurfaceLost) throw std::runtime_error("Forge presentation surface lost.");
        }
        catch (...) { Cancel(); throw; }
    }
}
