#include "RenderContext.h"
#include "Detail/WindowState.h"
#include "Detail/MeshState.h"
#include "Detail/TextureState.h"
#include "Detail/MaterialState.h"
#include "Detail/MaterialProgramState.h"
#include "Detail/InstanceBufferState.h"
#include "InstanceBuffer.h"
#include "../Core/Frames/FrameLoop.h"
#include "../Core/Buffers/Buffer.h"
#include "../Core/Images/Image.h"
#include "../Core/Commands/CommandBuffer.h"
#include "../Core/Shaders/Shader.h"
#include <climits>
#include <cstring>
#include <cmath>
namespace bifrost::forge
{
    RenderContext::RenderContext(std::unique_ptr<RenderBackend> backend,
        std::function<LogicalDevice&(RenderBackend&, BackendWindowData&)> createDevice) : _state(std::make_shared<detail::DeviceState>())
    {
        if (!backend || !createDevice) throw std::invalid_argument("Forge requires an initialized backend and device factory.");
        _state->backend = std::move(backend); _state->createDevice = std::move(createDevice);
    }
    RenderContext::~RenderContext() { for (auto& weak : _windows) if (auto window = weak.lock()) window->Close(); }
    RenderWindow RenderContext::OpenWindow(const WindowOptions& p)
    {
        if (!p.width || !p.height || p.width > INT_MAX || p.height > INT_MAX || !p.framesInFlight || p.framesInFlight > 8 ||
            !p.preferredImageCount || p.preferredImageCount > 8)
            throw std::invalid_argument("Forge window needs positive dimensions, 1..8 frame slots and 1..8 swapchain images.");
        auto state = std::make_shared<detail::WindowState>(); state->owner = _state;
        state->title = p.title;
        bifrost::WindowOptions options{}; options.Title = state->title.c_str(); options.Monitor = {p.x,p.y,int(p.width),int(p.height),p.refreshRate,p.monitorIndex};
        options.Resizable = p.resizable; options.CursorEnabled = true; options.Border = p.border;
        options.Mode = p.mode; options.State = p.state;
        state->window = std::make_unique<Window>(_state->backend.get(), options);
        state->AttachInput();
        auto* surface = state->window->getBackendWindowData();
        if (!surface) throw std::runtime_error("Adapter did not create window presentation data.");
        if (!_state->device)
        {
            auto& selected = _state->createDevice(*_state->backend, *surface);
            if (selected.getIsReleased() || !selected.getParent() || selected.getParent()->getBackend() != _state->backend.get())
                throw std::invalid_argument("Device factory must return a live device from the transferred backend.");
            _state->device = &selected;
        }
        SwapChainProperties chain{}; chain.verticalSync = p.verticalSync;
        chain.presentMode = p.presentMode;
        chain.preferredImageCount = p.preferredImageCount;
        state->swapchain = &surface->CreateSwapChain(*_state->device, chain);
        if (!_state->graphics) _state->graphics = state->swapchain->getProperties().graphicsQueue;
        if (_state->graphics != state->swapchain->getProperties().graphicsQueue)
            throw std::logic_error("Forge windows must share a graphics queue.");
        _state->EnsureLayouts();
        FrameLoopProperties loop{}; loop.framesInFlight = p.framesInFlight;
        state->loop = &state->swapchain->CreateFrameLoop(loop); state->slots.resize(p.framesInFlight);
        _windows.push_back(state);
        RenderWindow result; result._state = std::move(state); return result;
    }
    Mesh RenderContext::CreateMesh(const MeshData& data)
    {
        _state->RequireDevice();
        if (data.vertices.empty() || data.indices.empty() || data.vertices.size() > UINT32_MAX || data.indices.size() > UINT32_MAX ||
            data.vertices.size() > SIZE_MAX / sizeof(Vertex) || data.indices.size() > SIZE_MAX / sizeof(uint32_t) || data.indices.size() % 3)
            throw std::invalid_argument("Forge mesh needs vertices and a 32-bit-sized triangle index list.");
        for (auto index : data.indices) if (index >= data.vertices.size()) throw std::invalid_argument("Mesh index exceeds vertex count.");
        auto state = std::make_shared<detail::MeshState>(); state->owner = _state; state->indexCount = static_cast<uint32_t>(data.indices.size());
        const auto vertexBytes = data.vertices.size() * sizeof(Vertex), indexBytes = data.indices.size() * sizeof(uint32_t);
        if (indexBytes > SIZE_MAX - vertexBytes) throw std::length_error("Mesh staging allocation is too large.");
        // One immutable allocation for vertices and indices. Small streamed meshes
        // avoid staging commands/fence waits; prefer BAR/device-local host-visible memory.
        BufferProperties p{}; p.size = vertexBytes + indexBytes;
        p.usage = BufferUsage::Vertex | BufferUsage::Index | BufferUsage::TransferDestination;
        const bool direct = p.size <= 64 * 1024;
        if (direct) { p.requiredMemory = MemoryProperty::HostVisible; p.preferredMemory = MemoryProperty::DeviceLocal | MemoryProperty::HostCoherent; }
        state->vertices = direct ? &_state->AcquireMeshBuffer(size_t(p.size)) : &_state->device->CreateBuffer(p);
        state->indices = state->vertices; state->recyclable = direct;
        state->indexOffset = vertexBytes;
        std::vector<uint8_t> bytes(vertexBytes + indexBytes);
        std::memcpy(bytes.data(), data.vertices.data(), vertexBytes); std::memcpy(bytes.data() + vertexBytes, data.indices.data(), indexBytes);
        if (direct)
        {
            auto& memory = state->vertices->getMemory();
            std::memcpy(memory.Map(), bytes.data(), bytes.size()); memory.Flush(0, bytes.size()); memory.Unmap();
        }
        else _state->Upload(bytes.data(), bytes.size(), [&](CommandBuffer& commands, Buffer& staging)
        {
            commands.CopyBuffer(staging, *state->vertices, {{0,0,bytes.size()}});
            PipelineBarrierInfo ready{}; ready.sourceStages = PipelineStage::Transfer; ready.destinationStages = PipelineStage::VertexInput;
            ready.memoryBarriers = {{AccessFlags::TransferWrite, AccessFlags::VertexAttributeRead | AccessFlags::IndexRead}};
            commands.PipelineBarrier(ready);
        });
        Mesh result; result._state = std::move(state); return result;
    }
    const PhysicalDevice& RenderContext::GetPhysicalDevice() const
    {
        _state->RequireDevice();
        return *_state->device->getParent();
    }
    std::shared_ptr<detail::TextureState> RenderContext::GetWhiteTexture()
    {
        if (auto existing = _state->whiteTexture.lock()) return existing;
        TextureData white{}; white.width = white.height = 1; white.srgb = false; white.rgba = {255,255,255,255};
        auto result = CreateTexture(white)._state; _state->whiteTexture = result; return result;
    }
    Texture RenderContext::CreateTexture(const TextureData& data)
    {
        _state->RequireDevice();
        if (!data.width || !data.height || uint64_t(data.width) * data.height > SIZE_MAX / 4 ||
            uint64_t(data.width) * data.height * 4 != data.rgba.size()) throw std::invalid_argument("Texture needs tightly packed width*height RGBA8 pixels.");
        auto state = std::make_shared<detail::TextureState>(); state->owner = _state;
        state->width = data.width; state->height = data.height; state->srgb = data.srgb;
        ImageProperties p{}; p.extent = {data.width,data.height,1}; p.format = data.srgb ? Format::R8G8B8A8Srgb : Format::R8G8B8A8Unorm;
        p.usage = ImageUsageFlags::TransferDst | ImageUsageFlags::Sampled; state->image = &_state->device->CreateImage(p);
        _state->Upload(data.rgba.data(), data.rgba.size(), [&](CommandBuffer& commands, Buffer& staging)
        {
            ImageMemoryBarrier image{}; image.image = state->image; image.newLayout = ImageLayout::TransferDestinationOptimal;
            image.destinationAccess = AccessFlags::TransferWrite;
            PipelineBarrierInfo begin{}; begin.sourceStages = PipelineStage::TopOfPipe; begin.destinationStages = PipelineStage::Transfer;
            begin.imageBarriers = {image}; commands.PipelineBarrier(begin);
            BufferImageCopyRegion copy{}; copy.imageExtent = p.extent; commands.CopyBufferToImage(staging, *state->image, image.newLayout, {copy});
            image.oldLayout = image.newLayout; image.newLayout = ImageLayout::ShaderReadOnlyOptimal;
            image.sourceAccess = AccessFlags::TransferWrite; image.destinationAccess = AccessFlags::ShaderRead;
            PipelineBarrierInfo ready{}; ready.sourceStages = PipelineStage::Transfer; ready.destinationStages = PipelineStage::AllCommands;
            ready.imageBarriers = {image}; commands.PipelineBarrier(ready);
        });
        ImageViewProperties view{}; view.image = state->image; state->view = &_state->device->CreateImageView(view);
        SamplerProperties sampler{}; sampler.maxLod = 0; state->sampler = &_state->device->CreateSampler(sampler);
        Texture result; result._state = std::move(state); return result;
    }
    Material RenderContext::CreateMaterial(const MaterialDescription& description)
    {
        _state->RequireDevice();
        const auto& s = description.depthStencil;
        if (s.colorAttachmentCount > 8 || s.samples > 64 || (s.samples && (s.samples & (s.samples - 1))))
            throw std::invalid_argument("Invalid material color count or sample count.");
        if (static_cast<unsigned>(s.depthCompare) > 7 || !std::isfinite(s.minDepthBounds) || !std::isfinite(s.maxDepthBounds) ||
            s.minDepthBounds < 0 || s.maxDepthBounds > 1 || s.minDepthBounds > s.maxDepthBounds)
            throw std::invalid_argument("Invalid Forge depth comparison or bounds.");
        for (const auto& face : {s.front,s.back})
            if (static_cast<unsigned>(face.compare) > 7 || static_cast<unsigned>(face.fail) > 7 || static_cast<unsigned>(face.pass) > 7 || static_cast<unsigned>(face.depthFail) > 7)
                throw std::invalid_argument("Invalid Forge stencil face state.");
        auto state = std::make_shared<detail::MaterialState>(); state->owner = _state; state->fallback = GetWhiteTexture();
        state->instanced = description.instanced;
        for (auto it = _state->programs.begin(); it != _state->programs.end();)
            if (it->second.expired()) it = _state->programs.erase(it); else ++it;
        detail::MaterialProgramKey key{description.vertexShader, description.fragmentShader,
            description.depthTest, description.depthWrite, description.premultipliedAlphaBlend, description.instanced, description.depthStencil};
        state->program = _state->programs[key].lock();
        if (!state->program)
        {
            auto program = std::make_shared<detail::MaterialProgramState>(); program->owner = _state;
            program->depthTest = description.depthTest; program->depthWrite = description.depthWrite;
            program->depthStencil = description.depthStencil;
            program->premultipliedAlphaBlend = description.premultipliedAlphaBlend; program->instanced = description.instanced;
            program->vertex = &_state->device->CreateShader(description.vertexShader);
            program->fragment = &_state->device->CreateShader(description.fragmentShader);
            _state->programs[key] = program; state->program = std::move(program);
        }
        // The first actual target selects pipeline formats. A one-color shader may
        // output uints to an offscreen attachment and cannot be warmed for the window's float format.
        Material result; result._state = std::move(state); return result;
    }
    InstanceBuffer RenderContext::CreateInstanceBuffer(const std::vector<InstanceData>& instances)
    {
        _state->RequireDevice();
        if (instances.empty() || instances.size() > UINT32_MAX || instances.size() > SIZE_MAX / sizeof(InstanceData))
            throw std::invalid_argument("Forge instance buffer needs 1..UINT32_MAX instances.");
        auto state = std::make_shared<detail::InstanceBufferState>(); state->owner = _state; state->count = uint32_t(instances.size());
        BufferProperties p{}; p.size = instances.size() * sizeof(InstanceData); p.usage = BufferUsage::Vertex | BufferUsage::TransferDestination;
        state->buffer = &_state->device->CreateBuffer(p);
        _state->Upload(instances.data(), size_t(p.size), [&](CommandBuffer& commands, Buffer& staging)
        {
            commands.CopyBuffer(staging, *state->buffer, {{0,0,p.size}});
            PipelineBarrierInfo ready{}; ready.sourceStages = PipelineStage::Transfer; ready.destinationStages = PipelineStage::VertexInput;
            ready.memoryBarriers = {{AccessFlags::TransferWrite, AccessFlags::VertexAttributeRead}}; commands.PipelineBarrier(ready);
        });
        InstanceBuffer result; result._state = std::move(state); return result;
    }
}
