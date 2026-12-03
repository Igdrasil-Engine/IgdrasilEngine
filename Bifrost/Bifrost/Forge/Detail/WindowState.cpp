#include "WindowState.h"
#include "FrameUniforms.h"
#include "MeshState.h"
#include "MaterialState.h"
#include "InstanceBufferState.h"
#include "../../Core/Frames/FrameLoop.h"
#include "../../Core/Buffers/Buffer.h"
#include "../../Core/Images/Image.h"
#include "../../Core/Images/ImageView.h"
#include "../../Core/Descriptors/DescriptorPool.h"
#include "../../Core/Commands/CommandBuffer.h"
#include "../../Core/Pipelines/GraphicsPipeline.h"
#include "../../Utils/BifrostLogging.h"
#include <algorithm>
#include <cmath>
#include <cstring>
#include <unordered_map>
namespace bifrost::forge::detail
{
    namespace
    {
        std::unordered_map<GLFWwindow*, WindowState*> inputWindows;
        WindowState* InputState(GLFWwindow* handle) { auto found = inputWindows.find(handle); return found == inputWindows.end() ? nullptr : found->second; }
        void Push(GLFWwindow* handle, InputEvent event) { if (auto* state = InputState(handle)) { if (state->input.size() == 4096) state->input.pop_front(); state->input.push_back(event); } }
        void Key(GLFWwindow* h, int key, int, int action, int) { Push(h, {1,key,action}); }
        void MouseButton(GLFWwindow* h, int button, int action, int) { Push(h, {2,button,action}); }
        void Cursor(GLFWwindow* h, double x, double y) { Push(h, {3,0,0,x,y}); }
        void Scroll(GLFWwindow* h, double x, double y) { Push(h, {4,0,0,x,y}); }
        void Character(GLFWwindow* h, unsigned int codepoint) { Push(h, {5,int32_t(codepoint)}); }
        void Focus(GLFWwindow* h, int focused)
        {
            if (!focused) if (auto* state = InputState(h)) state->SetCursorCaptured(false);
            Push(h, {6,0,focused});
        }
    }
    WindowState::~WindowState() { Close(); }
    void WindowState::Cancel(uint64_t serial) noexcept
    {
        if (!active || closed || current.serial != serial) return;
        try { if (loop && loop->getHasActiveFrame()) loop->CancelFrame(current); }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        active = false;
    }
    void WindowState::ClearDepth()
    {
        for (auto& slot : slots)
        {
            if (slot.depthView) owner->device->DestroyResource(*slot.depthView);
            slot.depthView = nullptr;
            if (slot.depth) owner->device->DestroyResource(*slot.depth);
            slot.depth = nullptr; slot.depthInitialized = false;
            slot.depthContentValid = slot.stencilContentValid = false;
        }
    }
    void WindowState::Close() noexcept
    {
        if (closed) return;
        SetCursorCaptured(false);
        Cancel(current.serial);
        closed = true;
        try
        {
            if (owner && owner->device)
            {
                owner->device->WaitIdle();
                if (window && !window->getIsClosed() && loop) loop->WaitIdle();
                for (auto& slot : slots)
                {
                    if (slot.pool) owner->device->DestroyResource(*slot.pool);
                    slot.pool = nullptr;
                    if (slot.computePool) owner->device->DestroyResource(*slot.computePool);
                    slot.computePool = nullptr; slot.computeSets.clear();
                    slot.sets.clear();
                    slot.descriptorTextures.clear();
                    slot.descriptorDepthTextures.clear(); slot.descriptorIdTextures.clear();
                    slot.retained.clear();
                    slot.retainedPasses.clear();
                    for (auto* uniform : slot.uniforms) owner->device->DestroyResource(*uniform);
                    slot.uniforms.clear();
                    slot.mappedUniforms.clear();
                    for (auto* buffer : slot.parameters) if (buffer) owner->device->DestroyResource(*buffer);
                    for (auto* buffer : slot.computeParameters) if (buffer) owner->device->DestroyResource(*buffer);
                    for (auto* buffer : slot.computeCameras) if (buffer) owner->device->DestroyResource(*buffer);
                    slot.computeCameras.clear(); slot.parameters.clear(); slot.computeParameters.clear();
                }
                ClearDepth();
            }
        }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        try { if (window) { inputWindows.erase(window->getHandle()); window->Close(); } } catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        loop = nullptr; swapchain = nullptr;
    }
    void WindowState::AttachInput()
    {
        auto* handle = window->getHandle(); inputWindows[handle] = this;
        window->SetKeyCallback(Key); window->SetMouseButtonCallback(MouseButton); window->SetCursorPosCallback(Cursor);
        window->SetScrollCallback(Scroll); window->SetCharCallback(Character); window->SetWindowFocusCallback(Focus);
    }
    void WindowState::SetCursorCaptured(bool captured)
    {
        if (captured == cursorCaptured || !window || window->getIsClosed()) return;
        auto* handle = window->getHandle();
        if (captured)
        {
            if (!glfwGetWindowAttrib(handle, GLFW_FOCUSED)) return;
            glfwGetCursorPos(handle, &savedCursorX, &savedCursorY);
            savedCursorMode = glfwGetInputMode(handle, GLFW_CURSOR);
            if (glfwRawMouseMotionSupported()) savedRawMotion = glfwGetInputMode(handle, GLFW_RAW_MOUSE_MOTION);
            cursorCaptured = true;
            glfwSetInputMode(handle, GLFW_CURSOR, GLFW_CURSOR_DISABLED);
            if (glfwRawMouseMotionSupported()) glfwSetInputMode(handle, GLFW_RAW_MOUSE_MOTION, GLFW_TRUE);
        }
        else
        {
            cursorCaptured = false;
            if (glfwRawMouseMotionSupported()) glfwSetInputMode(handle, GLFW_RAW_MOUSE_MOTION, savedRawMotion);
            glfwSetInputMode(handle, GLFW_CURSOR, savedCursorMode);
            glfwSetCursorPos(handle, savedCursorX, savedCursorY);
        }
    }
    uint32_t WindowState::DrainInput(InputEvent* destination, uint32_t capacity)
    {
        if (!destination || !capacity) return 0;
        const auto count = (std::min)(capacity, uint32_t(input.size()));
        for (uint32_t i = 0; i < count; ++i) { destination[i] = input.front(); input.pop_front(); }
        return count;
    }
}
