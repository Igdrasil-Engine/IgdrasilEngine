#include "RenderContext.h"
#include "Detail/WindowState.h"
#include "Detail/MeshState.h"
#include "Detail/TextureState.h"
#include "Detail/MaterialState.h"
#include "Detail/InstanceBufferState.h"
#include "InstanceBuffer.h"
#include "../Core/Frames/FrameLoop.h"
#include "../Core/Buffers/Buffer.h"
#include "../Core/Images/Image.h"
#include "../Core/Commands/CommandBuffer.h"
#include "../Core/Shaders/Shader.h"
#include <climits>
#include <cstring>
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
        BufferProperties p{}; p.size = vertexBytes; p.usage = BufferUsage::Vertex | BufferUsage::TransferDestination;
        state->vertices = &_state->device->CreateBuffer(p);
        p.size = indexBytes; p.usage = BufferUsage::Index | BufferUsage::TransferDestination; state->indices = &_state->device->CreateBuffer(p);
        std::vector<uint8_t> bytes(vertexBytes + indexBytes);
        std::memcpy(bytes.data(), data.vertices.data(), vertexBytes); std::memcpy(bytes.data() + vertexBytes, data.indices.data(), indexBytes);
        _state->Upload(bytes.data(), bytes.size(), [&](CommandBuffer& commands, Buffer& staging)
        {
            commands.CopyBuffer(staging, *state->vertices, {{0,0,vertexBytes}});
            commands.CopyBuffer(staging, *state->indices, {{vertexBytes,0,indexBytes}});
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
            PipelineBarrierInfo ready{}; ready.sourceStages = PipelineStage::Transfer; ready.destinationStages = PipelineStage::FragmentShader;
            ready.imageBarriers = {image}; commands.PipelineBarrier(ready);
        });
        ImageViewProperties view{}; view.image = state->image; state->view = &_state->device->CreateImageView(view);
        SamplerProperties sampler{}; sampler.maxLod = 0; state->sampler = &_state->device->CreateSampler(sampler);
        Texture result; result._state = std::move(state); return result;
    }
    Material RenderContext::CreateMaterial(const MaterialDescription& description)
    {
        _state->RequireDevice();
        auto state = std::make_shared<detail::MaterialState>(); state->owner = _state;
        state->depthTest = description.depthTest;
        state->depthWrite = description.depthWrite;
        state->premultipliedAlphaBlend = description.premultipliedAlphaBlend;
        state->instanced = description.instanced;
        state->vertex = &_state->device->CreateShader(description.vertexShader);
        state->fragment = &_state->device->CreateShader(description.fragmentShader);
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
