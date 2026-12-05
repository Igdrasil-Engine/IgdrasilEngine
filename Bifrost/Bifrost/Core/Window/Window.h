#pragma once

#ifdef _WIN32
#define VK_USE_PLATFORM_WIN32_KHR
#endif
#define GLFW_INCLUDE_VULKAN
#include <GLFW/glfw3.h>
#ifdef _WIN32
#define GLFW_EXPOSE_NATIVE_WIN32
#include <GLFW/glfw3native.h>
#endif

#include "Backend/BackendWindowData.h"
#include "../../Core/RenderBackend.h"

namespace bifrost
{
    class BackendWindowData;

    enum class WindowMode
    {
        Windowed,
        Fullscreen
    };

    enum class WindowBorder
    {
        None,
        Normal,
        Hidden
    };

    enum class WindowState
    {
        Normal,
        Minimized,
        Maximized
    };

    struct MonitorInfo
    {
        int X, Y, Width, Height, RefreshRate, MonitorIndex;
    };

    struct WindowOptions
    {
        mutable const char* Title;
        bool AutoSwapBuffer, Resizable, VSync, CursorEnabled;
        MonitorInfo Monitor;
        WindowMode Mode;
        WindowBorder Border;
        WindowState State;
    };

    class Window;
    using WindowLifecycleCallback = void(*)(Window* window, void* userData);

    class Window
    {
    private:
        GLFWwindow* _window = nullptr;
        const RenderBackend* _backend = nullptr;
        WindowOptions _options;
        mutable bool _isClosed = false;
        bool _isVisible = false;
        WindowLifecycleCallback _createdCallback = nullptr;
        void* _createdCallbackUserData = nullptr;
        WindowLifecycleCallback _shownCallback = nullptr;
        void* _shownCallbackUserData = nullptr;
        WindowLifecycleCallback _hiddenCallback = nullptr;
        void* _hiddenCallbackUserData = nullptr;
        WindowLifecycleCallback _updatingCallback = nullptr;
        void* _updatingCallbackUserData = nullptr;
        WindowLifecycleCallback _updatedCallback = nullptr;
        void* _updatedCallbackUserData = nullptr;
        WindowLifecycleCallback _closeRequestedCallback = nullptr;
        void* _closeRequestedCallbackUserData = nullptr;
        WindowLifecycleCallback _closedCallback = nullptr;
        void* _closedCallbackUserData = nullptr;
        GLFWwindowclosefun _windowCloseCallback = nullptr;

        bifrost::BackendWindowData* _backendWindowData = nullptr;

        void InvokeLifecycleCallback(WindowLifecycleCallback callback, void* userData) const;

        Extent2D GetFramebufferSize() const;
    
    public:
        Window(const RenderBackend* backend, const WindowOptions& options);
        ~Window();
        Window(const Window&) = delete;
        Window& operator=(const Window&) = delete;
        Window(Window&&) = delete;
        Window& operator=(Window&&) = delete;
        void SetCreatedCallback(WindowLifecycleCallback callback, void* userData = nullptr);
        void SetShownCallback(WindowLifecycleCallback callback, void* userData = nullptr);
        void SetHiddenCallback(WindowLifecycleCallback callback, void* userData = nullptr);
        void SetUpdatingCallback(WindowLifecycleCallback callback, void* userData = nullptr);
        void SetUpdatedCallback(WindowLifecycleCallback callback, void* userData = nullptr);
        void SetCloseRequestedCallback(WindowLifecycleCallback callback, void* userData = nullptr);
        void SetClosedCallback(WindowLifecycleCallback callback, void* userData = nullptr);
        void ChangeMonitor(const MonitorInfo& monitor);
        void SetTitle(const char* title) const;
        void SetSize(int width, int height);
        void SetPosition(int x, int y);
        void SetBorder(WindowBorder border);
        void SetState(WindowState state);
        void NotifyCloseRequested() const;
        void SetVSync(bool enabled) const;
        void SetIcon(const unsigned char* data, int width, int height) const;
        void SetCursor(bool enabled) const;
        void SetCursorPosition(int x, int y) const;
        void SetCursorMode(int mode) const;
        void SetKeyCallback(GLFWkeyfun callback) const;
        void SetMouseButtonCallback(GLFWmousebuttonfun callback) const;
        void SetScrollCallback(GLFWscrollfun callback) const;
        void SetCharCallback(GLFWcharfun callback) const;
        void SetCursorEnterCallback(GLFWcursorenterfun callback) const;
        void SetCursorPosCallback(GLFWcursorposfun callback) const;
        void SetDropCallback(GLFWdropfun callback) const;
        void SetFramebufferSizeCallback(GLFWframebuffersizefun callback) const;
        void SetWindowSizeCallback(GLFWwindowsizefun callback) const;
        void SetWindowCloseCallback(GLFWwindowclosefun callback) const;
        void SetWindowFocusCallback(GLFWwindowfocusfun callback) const;
        void SetWindowIconifyCallback(GLFWwindowiconifyfun callback) const;
        void SetWindowMaximizeCallback(GLFWwindowmaximizefun callback) const;
        void Show() const;
        void Hide() const;
        void Close() const;

        void SwapBuffers() const;
    
        void Update() const;
    
        GET(Window, const WindowOptions&, Options, {
            return _options;
        })

        GET(Window, bool, IsClosed, {
            return _isClosed;
        })
        GET(Window, bool, IsVisible, {
            return _isVisible;
        })
        GET(Window, GLFWwindow*, Handle, {
            return _window;
        })
        GET(Window, const RenderBackend*, Backend, {
            return _backend;
        })
        GET(Window, bifrost::BackendWindowData*, BackendWindowData, {
            return _backendWindowData;
        })
#ifdef _WIN32
        GET(Window, HWND, NativeHandle, {
            return glfwGetWin32Window(_window);
        })
#else
        GET(Window, GLFWwindow*, NativeHandle, {
            return _window;
        })
#endif
        GET(Window, Extent2D, FramebufferSize, {
            return GetFramebufferSize();
        })
    };
}
