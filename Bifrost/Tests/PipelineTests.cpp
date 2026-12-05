#include "Fixtures/TestLogicalDevice.h"
#include "Fixtures/TestShaderPreparer.h"
#include "../Bifrost/OpenCL/OpenCLComputePipeline.h"
#include <algorithm>
#include <type_traits>

using namespace bifrost;
void Check(bool condition, const char* message);
template<typename Exception, typename Action> void RejectPipeline(Action action, const char* message)
{ try { action(); } catch (const Exception&) { return; } throw std::runtime_error(message); }
static_assert(!std::is_copy_constructible_v<PipelineLayout> && !std::is_move_constructible_v<ComputePipeline>);

void ShaderPreparationDoesNotRequireDeviceOrPipeline()
{
    TestShaderPreparer preparer; ShaderPreparationRequest request{};
    request.input = {{1}, "custom"}; request.outputFormat = "hlsl";
    const auto prepared = preparer.Prepare(request);
    Check(prepared.codeFormat == "hlsl" && !prepared.code.empty(), "Independent shader preparation failed.");
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "test", events);
    request.outputFormat = "test-bytecode"; auto& shader = device.CreateShader(preparer, request);
    Check(shader.HasEntryPoint(ShaderStageFlags::Compute, "main"), "Prepared shader was not interpreted by the test adapter.");
    request.outputFormat.clear(); device.CreateShader(preparer, request);
    Check(preparer.lastFormat == "test-bytecode", "Core did not request the adapter's preferred shader representation.");
    auto& layout = device.CreatePipelineLayout({}); ComputePipelineProperties p{};
    p.layout = &layout; p.stage.shader = &shader; device.CreateComputePipeline(p);
    p.stage.entryPoint = "missing";
    RejectPipeline<std::invalid_argument>([&] { device.CreateComputePipeline(p); }, "Missing shader entry point accepted.");
    p.stage.entryPoint = "main"; p.stage.specialization = {{7, {1}}, {7, {2}}};
    RejectPipeline<std::invalid_argument>([&] { device.CreateComputePipeline(p); }, "Duplicate specialization ids accepted.");
}

void PipelineLayoutDependenciesAndPushRangesAreValidated()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "test", events);
    auto& descriptor = device.CreateDescriptorSetLayout({}); PipelineLayoutProperties lp{}; lp.setLayouts = {&descriptor};
    lp.pushConstants = {{ShaderStageFlags::Compute, 0, 4}}; auto& layout = device.CreatePipelineLayout(lp);
    auto& shader = device.CreateShader({{static_cast<uint8_t>(ShaderStageFlags::Compute)}, "test"});
    ComputePipelineProperties cp{}; cp.layout = &layout; cp.stage.shader = &shader;
    auto& pipeline = device.CreateComputePipeline(cp); device.DestroyResource(shader);
    Check(!pipeline.getIsReleased(), "Destroying a compiled shader incorrectly released the pipeline.");
    lp.pushConstants = {{ShaderStageFlags::Compute, 1, 4}};
    RejectPipeline<std::invalid_argument>([&] { device.CreatePipelineLayout(lp); }, "Misaligned push range accepted.");
    device.DestroyResource(descriptor);
    Check(layout.getIsReleased() && pipeline.getIsReleased(), "Descriptor layout release did not release dependent pipeline layout/pipeline.");
    Check(std::find(events.begin(), events.end(), "compute pipeline released") < std::find(events.begin(), events.end(), "pipeline layout released"),
        "Pipeline layout was released before its pipeline.");
}

void ComputeCommandsValidateDescriptorsAndOffsets()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "test", events);
    DescriptorSetLayoutProperties dp{}; dp.bindings = {{0, DescriptorType::StorageBufferDynamic, 1, ShaderStageFlags::Compute}};
    auto& descriptors = device.CreateDescriptorSetLayout(dp); PipelineLayoutProperties lp{}; lp.setLayouts = {&descriptors};
    lp.pushConstants = {{ShaderStageFlags::Compute, 0, 4}}; auto& layout = device.CreatePipelineLayout(lp);
    auto& shader = device.CreateShader({{static_cast<uint8_t>(ShaderStageFlags::Compute)}, "test"});
    ComputePipelineProperties cp{}; cp.layout = &layout; cp.stage.shader = &shader; auto& pipeline = device.CreateComputePipeline(cp);
    DescriptorPoolProperties poolp{}; poolp.sizes = {{DescriptorType::StorageBufferDynamic, 1}};
    auto& pool = device.CreateDescriptorPool(poolp); auto& set = pool.Allocate(descriptors);
    auto& commands = device.CreateCommandPool({}).Allocate(); commands.Begin();
    RejectPipeline<std::logic_error>([&] { commands.Dispatch(1); }, "Dispatch accepted an unbound pipeline.");
    commands.BindPipeline(pipeline);
    RejectPipeline<std::logic_error>([&] { commands.Dispatch(1); }, "Dispatch accepted missing descriptors.");
    RejectPipeline<std::invalid_argument>([&] { commands.BindDescriptorSets(PipelineBindPoint::Compute, layout, 0, {&set}, {0}); }, "Uninitialized dynamic descriptor accepted.");
    BufferProperties bp{}; bp.size = 128; bp.usage = BufferUsage::Storage; auto& buffer = device.CreateBuffer(bp);
    DescriptorWrite write{}; write.buffers = {{&buffer, 0, 16}}; set.Update({write});
    RejectPipeline<std::invalid_argument>([&] { commands.BindDescriptorSets(PipelineBindPoint::Compute, layout, 0, {&set}, {128}); }, "Out-of-range dynamic offset accepted.");
    commands.BindDescriptorSets(PipelineBindPoint::Compute, layout, 0, {&set}, {16});
    RejectPipeline<std::out_of_range>([&] { commands.PushConstants(layout, ShaderStageFlags::Compute, 4, {0,0,0,0}); }, "Push constant overrun accepted.");
    commands.PushConstants(layout, ShaderStageFlags::Compute, 0, {3,0,0,0}); commands.Dispatch(1); commands.End(); commands.Reset(); commands.Begin();
    RejectPipeline<std::logic_error>([&] { commands.Dispatch(1); }, "Reset retained stale bound pipeline.");
    DescriptorSetLayoutProperties tailProperties{}; tailProperties.bindings = {{0, DescriptorType::UniformBuffer, 1, ShaderStageFlags::Compute}};
    auto& tail = device.CreateDescriptorSetLayout(tailProperties);
    PipelineLayoutProperties twoSets{}; twoSets.setLayouts = {&descriptors, &tail}; twoSets.pushConstants = lp.pushConstants;
    auto& twoSetLayout = device.CreatePipelineLayout(twoSets); cp.layout = &twoSetLayout;
    auto& twoSetPipeline = device.CreateComputePipeline(cp);
    DescriptorPoolProperties tailPoolProperties{}; tailPoolProperties.sizes = {{DescriptorType::UniformBuffer, 1}};
    auto& tailPool = device.CreateDescriptorPool(tailPoolProperties); auto& tailSet = tailPool.Allocate(tail);
    commands.BindPipeline(twoSetPipeline);
    commands.BindDescriptorSets(PipelineBindPoint::Compute, twoSetLayout, 0, {&set}, {0});
    commands.BindDescriptorSets(PipelineBindPoint::Compute, twoSetLayout, 1, {&tailSet});
    // The shorter supplied layout is compatible for set 0, but disturbs the previously bound set 1.
    commands.BindDescriptorSets(PipelineBindPoint::Compute, layout, 0, {&set}, {0});
    RejectPipeline<std::logic_error>([&] { commands.Dispatch(1); }, "Incompatible higher descriptor set was not invalidated.");
    commands.End();
}

void GraphicsRenderingRequiresCompatibleState()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "test", events);
    auto& vs = device.CreateShader({{static_cast<uint8_t>(ShaderStageFlags::Vertex)}, "test"});
    auto& fs = device.CreateShader({{static_cast<uint8_t>(ShaderStageFlags::Fragment)}, "test"});
    auto& layout = device.CreatePipelineLayout({}); GraphicsPipelineProperties gp{}; gp.layout = &layout;
    gp.stages = {{&vs, ShaderStageFlags::Vertex}, {&fs, ShaderStageFlags::Fragment}}; gp.state.colorFormats = {Format::R8G8B8A8Unorm};
    auto& pipeline = device.CreateGraphicsPipeline(gp);
    ImageProperties ip{}; ip.extent = {4,4,1}; ip.usage = ImageUsageFlags::ColorAttachment; auto& image = device.CreateImage(ip);
    ImageViewProperties vp{}; vp.image = &image; auto& view = device.CreateImageView(vp);
    RenderingAttachment attachment{}; attachment.view = &view;
    RenderingInfo render{}; render.area = {0,0,4,4}; render.colors = {attachment};
    auto& c = device.CreateCommandPool({}).Allocate(); c.Begin(); c.BindPipeline(pipeline);
    RejectPipeline<std::logic_error>([&] { c.Draw(3); }, "Draw outside rendering accepted.");
    c.BeginRendering(render);
    RejectPipeline<std::logic_error>([&] { c.End(); }, "End accepted active rendering.");
    RejectPipeline<std::logic_error>([&] { c.Draw(3); }, "Draw accepted missing dynamic viewport/scissor.");
    c.SetViewport({0,0,4,4,0,1}); c.SetScissor({0,0,4,4}); c.Draw(3);
    RejectPipeline<std::logic_error>([&] { c.DrawIndexed(3); }, "Indexed draw accepted no index buffer.");
    c.EndRendering(); c.End();
}

void OpenCLPlaceholderNeverPretendsToExecute()
{
    bifrost::opencl::OpenCLComputePipeline pipeline({"kernel source", "main"});
    Check(!pipeline.IsAvailable(), "OpenCL stub reported availability.");
    RejectPipeline<std::logic_error>([&] { pipeline.Build(); }, "OpenCL stub pretended to build.");
    RejectPipeline<std::logic_error>([&] { pipeline.Dispatch(1); }, "OpenCL stub pretended to dispatch.");
}

void RunPipelineTests()
{
    ShaderPreparationDoesNotRequireDeviceOrPipeline(); PipelineLayoutDependenciesAndPushRangesAreValidated();
    ComputeCommandsValidateDescriptorsAndOffsets(); GraphicsRenderingRequiresCompatibleState(); OpenCLPlaceholderNeverPretendsToExecute();
}
