#include "Window.h"
#include "../../Utils/BifrostLogging.h"

namespace bifrost
{
    namespace
    {
        int g_glfwWindowCount = 0;

        void OnGlfwWindowCloseRequested(GLFWwindow* glfwWindow)
        {
            auto window = static_cast<Window*>(glfwGetWindowUserPointer(glfwWindow));
            if (window == nullptr)
            {
                return;
            }

            window->NotifyCloseRequested();
        }

        bool EnsureGlfwInitialized()
        {
            if (g_glfwWindowCount > 0)
            {
                return true;
            }

            if (!glfwInit())
            {
                BF_LOG_ERROR("Failed to initialize GLFW.");
                return false;
            }

            return true;
        }

        GLFWmonitor* ResolveMonitor(const MonitorInfo& monitorInfo)
        {
            int monitorCount = 0;
            auto monitors = glfwGetMonitors(&monitorCount);
            if (monitors == nullptr || monitorCount <= 0)
            {
                return glfwGetPrimaryMonitor();
            }

            if (monitorInfo.MonitorIndex < 0 || monitorInfo.MonitorIndex >= monitorCount)
            {
                return glfwGetPrimaryMonitor();
            }

            return monitors[monitorInfo.MonitorIndex];
        }

        int ClampPositive(int value, int fallback)
        {
            return value > 0 ? value : fallback;
        }
    }

    void Window::InvokeLifecycleCallback(WindowLifecycleCallback callback, void* userData) const
    {
        if (callback != nullptr)
        {
            callback(const_cast<Window*>(this), userData);
        }
    }

    Extent2D Window::GetFramebufferSize() const
    {
        if (!_window || _isClosed) return {0, 0};
        int width, height;
        glfwGetFramebufferSize(_window, &width, &height);
        return Extent2D{
            static_cast<uint32_t>(width),
            static_cast<uint32_t>(height)
        };
    }

    Window::Window(const RenderBackend* backend, const WindowOptions& options) :
    _backend(backend),
    _options(options),
    Options(this),
    IsClosed(this),
    IsVisible(this),
    Handle(this),
    Backend(this),
    BackendWindowData(this),
    NativeHandle(this),
    FramebufferSize(this)
    {
        if (_backend == nullptr)
        {
            BF_LOG_ERROR("Cannot create a window without a render backend.");
            return;
        }

        if (!EnsureGlfwInitialized())
        {
            return;
        }

        auto monitor = ResolveMonitor(_options.Monitor);
        auto videoMode = monitor != nullptr ? glfwGetVideoMode(monitor) : nullptr;

        const auto fallbackWidth = videoMode != nullptr ? videoMode->width : 1280;
        const auto fallbackHeight = videoMode != nullptr ? videoMode->height : 720;
        const auto fallbackRefreshRate = videoMode != nullptr ? videoMode->refreshRate : GLFW_DONT_CARE;

        _options.Monitor.Width = ClampPositive(_options.Monitor.Width, fallbackWidth);
        _options.Monitor.Height = ClampPositive(_options.Monitor.Height, fallbackHeight);
        _options.Monitor.RefreshRate = ClampPositive(_options.Monitor.RefreshRate, fallbackRefreshRate);

        glfwDefaultWindowHints();

        if (videoMode != nullptr)
        {
            glfwWindowHint(GLFW_RED_BITS, videoMode->redBits);
            glfwWindowHint(GLFW_GREEN_BITS, videoMode->greenBits);
            glfwWindowHint(GLFW_BLUE_BITS, videoMode->blueBits);
        }

        glfwWindowHint(GLFW_REFRESH_RATE, _options.Monitor.RefreshRate);
        glfwWindowHint(GLFW_CLIENT_API, _backend->API);
        glfwWindowHint(GLFW_DOUBLEBUFFER, _backend->UseDefaultBufferSwapchain ? GLFW_TRUE : GLFW_FALSE);
        glfwWindowHint(GLFW_RESIZABLE, _options.Resizable ? GLFW_TRUE : GLFW_FALSE);
        glfwWindowHint(GLFW_VISIBLE, GLFW_FALSE);
        glfwWindowHint(GLFW_DECORATED, _options.Border == WindowBorder::Normal ? GLFW_TRUE : GLFW_FALSE);

        auto fullscreenMonitor = _options.Mode == WindowMode::Fullscreen ? monitor : nullptr;
        _window = glfwCreateWindow(
            _options.Monitor.Width,
            _options.Monitor.Height,
            _options.Title != nullptr ? _options.Title : "Bifrost",
            fullscreenMonitor,
            nullptr
        );

        if (_window == nullptr)
        {
            BF_LOG_ERROR("Failed to create a GLFW window.");
            glfwTerminate();
            return;
        }
        try { _backendWindowData = _backend->InitializeWindow(this); }
        catch (...)
        {
            glfwDestroyWindow(_window); _window = nullptr;
            if (g_glfwWindowCount == 0) glfwTerminate();
            throw;
        }

        ++g_glfwWindowCount;
        glfwSetWindowUserPointer(_window, this);
        glfwSetWindowCloseCallback(_window, OnGlfwWindowCloseRequested);

        if (_options.Mode == WindowMode::Windowed)
        {
            glfwSetWindowPos(_window, _options.Monitor.X, _options.Monitor.Y);
        }

        InvokeLifecycleCallback(_createdCallback, _createdCallbackUserData);
        SetBorder(_options.Border);
        SetState(_options.State);
        SetCursor(_options.CursorEnabled);
        SetVSync(_options.VSync);
        Show();
    }

    Window::~Window()
    {
        Close();
    }

    void Window::SetCreatedCallback(WindowLifecycleCallback callback, void* userData)
    {
        _createdCallback = callback;
        _createdCallbackUserData = userData;

        if (_window != nullptr && !_isClosed)
        {
            InvokeLifecycleCallback(_createdCallback, _createdCallbackUserData);
        }
    }

    void Window::SetShownCallback(WindowLifecycleCallback callback, void* userData)
    {
        _shownCallback = callback;
        _shownCallbackUserData = userData;
    }

    void Window::SetHiddenCallback(WindowLifecycleCallback callback, void* userData)
    {
        _hiddenCallback = callback;
        _hiddenCallbackUserData = userData;
    }

    void Window::SetUpdatingCallback(WindowLifecycleCallback callback, void* userData)
    {
        _updatingCallback = callback;
        _updatingCallbackUserData = userData;
    }

    void Window::SetUpdatedCallback(WindowLifecycleCallback callback, void* userData)
    {
        _updatedCallback = callback;
        _updatedCallbackUserData = userData;
    }

    void Window::SetCloseRequestedCallback(WindowLifecycleCallback callback, void* userData)
    {
        _closeRequestedCallback = callback;
        _closeRequestedCallbackUserData = userData;
    }

    void Window::SetClosedCallback(WindowLifecycleCallback callback, void* userData)
    {
        _closedCallback = callback;
        _closedCallbackUserData = userData;
    }

    void Window::ChangeMonitor(const MonitorInfo& monitorInfo)
    {
        if (_window == nullptr)
        {
            return;
        }

        auto resolvedInfo = monitorInfo;
        auto monitor = ResolveMonitor(resolvedInfo);
        auto videoMode = monitor != nullptr ? glfwGetVideoMode(monitor) : nullptr;

        const auto width = ClampPositive(resolvedInfo.Width, videoMode != nullptr ? videoMode->width : _options.Monitor.Width);
        const auto height = ClampPositive(resolvedInfo.Height, videoMode != nullptr ? videoMode->height : _options.Monitor.Height);
        const auto refreshRate = ClampPositive(
            resolvedInfo.RefreshRate,
            videoMode != nullptr ? videoMode->refreshRate : GLFW_DONT_CARE
        );

        resolvedInfo.Width = width;
        resolvedInfo.Height = height;
        resolvedInfo.RefreshRate = refreshRate;

        glfwSetWindowMonitor(
            _window,
            _options.Mode == WindowMode::Fullscreen ? monitor : nullptr,
            resolvedInfo.X,
            resolvedInfo.Y,
            width,
            height,
            refreshRate
        );

        _options.Monitor = resolvedInfo;
    }

    void Window::SetTitle(const char* title) const
    {
        if (_window == nullptr || title == nullptr)
        {
            return;
        }

        glfwSetWindowTitle(_window, title);
        _options.Title = title;
    }

    void Window::SetSize(int width, int height)
    {
        if (_window == nullptr)
        {
            return;
        }

        _options.Monitor.Width = ClampPositive(width, _options.Monitor.Width);
        _options.Monitor.Height = ClampPositive(height, _options.Monitor.Height);
        glfwSetWindowSize(_window, _options.Monitor.Width, _options.Monitor.Height);
    }

    void Window::SetPosition(int x, int y)
    {
        if (_window == nullptr)
        {
            return;
        }

        _options.Monitor.X = x;
        _options.Monitor.Y = y;
        glfwSetWindowPos(_window, x, y);
    }

    void Window::SetBorder(const WindowBorder border)
    {
        _options.Border = border;

        if (_window == nullptr)
        {
            return;
        }

        const auto decorated = border == WindowBorder::Normal ? GLFW_TRUE : GLFW_FALSE;
        const auto resizable = border == WindowBorder::Normal && _options.Resizable ? GLFW_TRUE : GLFW_FALSE;

        glfwSetWindowAttrib(_window, GLFW_DECORATED, decorated);
        glfwSetWindowAttrib(_window, GLFW_RESIZABLE, resizable);
    }

    void Window::SetState(WindowState state)
    {
        _options.State = state;

        if (_window == nullptr)
        {
            return;
        }

        switch (state)
        {
        case WindowState::Normal:
            glfwRestoreWindow(_window);
            break;
        case WindowState::Minimized:
            glfwIconifyWindow(_window);
            break;
        case WindowState::Maximized:
            glfwMaximizeWindow(_window);
            break;
        }
    }

    void Window::NotifyCloseRequested() const
    {
        if (_window == nullptr || _isClosed)
        {
            return;
        }

        glfwSetWindowShouldClose(_window, GLFW_TRUE);
        InvokeLifecycleCallback(_closeRequestedCallback, _closeRequestedCallbackUserData);

        if (_windowCloseCallback != nullptr)
        {
            _windowCloseCallback(_window);
        }
    }

    void Window::SetVSync(bool enabled) const
    {
        if (_window == nullptr || _backend == nullptr || !_backend->UseDefaultBufferSwapchain)
        {
            return;
        }

        glfwMakeContextCurrent(_window);
        glfwSwapInterval(enabled ? 1 : 0);
        glfwMakeContextCurrent(nullptr);
    }

    void Window::SetIcon(const unsigned char* data, int width, int height) const
    {
        if (_window == nullptr || data == nullptr || width <= 0 || height <= 0)
        {
            return;
        }

        GLFWimage image;
        image.width = width;
        image.height = height;
        image.pixels = const_cast<unsigned char*>(data);
        glfwSetWindowIcon(_window, 1, &image);
    }

    void Window::SetCursor(bool enabled) const
    {
        if (_window == nullptr)
        {
            return;
        }

        glfwSetInputMode(_window, GLFW_CURSOR, enabled ? GLFW_CURSOR_NORMAL : GLFW_CURSOR_DISABLED);
    }

    void Window::SetCursorPosition(int x, int y) const
    {
        if (_window == nullptr)
        {
            return;
        }

        glfwSetCursorPos(_window, static_cast<double>(x), static_cast<double>(y));
    }

    void Window::SetCursorMode(int mode) const
    {
        if (_window == nullptr)
        {
            return;
        }

        glfwSetInputMode(_window, GLFW_CURSOR, mode);
    }

    void Window::SetKeyCallback(GLFWkeyfun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetKeyCallback(_window, callback);
        }
    }

    void Window::SetMouseButtonCallback(GLFWmousebuttonfun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetMouseButtonCallback(_window, callback);
        }
    }

    void Window::SetScrollCallback(GLFWscrollfun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetScrollCallback(_window, callback);
        }
    }

    void Window::SetCharCallback(GLFWcharfun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetCharCallback(_window, callback);
        }
    }

    void Window::SetCursorEnterCallback(GLFWcursorenterfun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetCursorEnterCallback(_window, callback);
        }
    }

    void Window::SetCursorPosCallback(GLFWcursorposfun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetCursorPosCallback(_window, callback);
        }
    }

    void Window::SetDropCallback(GLFWdropfun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetDropCallback(_window, callback);
        }
    }

    void Window::SetFramebufferSizeCallback(GLFWframebuffersizefun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetFramebufferSizeCallback(_window, callback);
        }
    }

    void Window::SetWindowSizeCallback(GLFWwindowsizefun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetWindowSizeCallback(_window, callback);
        }
    }

    void Window::SetWindowCloseCallback(GLFWwindowclosefun callback) const
    {
        const_cast<Window*>(this)->_windowCloseCallback = callback;
    }

    void Window::SetWindowFocusCallback(GLFWwindowfocusfun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetWindowFocusCallback(_window, callback);
        }
    }

    void Window::SetWindowIconifyCallback(GLFWwindowiconifyfun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetWindowIconifyCallback(_window, callback);
        }
    }

    void Window::SetWindowMaximizeCallback(GLFWwindowmaximizefun callback) const
    {
        if (_window != nullptr)
        {
            glfwSetWindowMaximizeCallback(_window, callback);
        }
    }

    void Window::Show() const
    {
        if (_window != nullptr)
        {
            glfwShowWindow(_window);
            const_cast<Window*>(this)->_isVisible = true;
            InvokeLifecycleCallback(_shownCallback, _shownCallbackUserData);
        }
    }

    void Window::Hide() const
    {
        if (_window != nullptr)
        {
            glfwHideWindow(_window);
            const_cast<Window*>(this)->_isVisible = false;
            InvokeLifecycleCallback(_hiddenCallback, _hiddenCallbackUserData);
        }
    }

    void Window::Close() const
    {
        if (_window == nullptr || _isClosed)
        {
            return;
        }
        if (_backendWindowData != nullptr)
        {
            _backendWindowData->Close();
            delete _backendWindowData;
            const_cast<Window*>(this)->_backendWindowData = nullptr;
        }

        InvokeLifecycleCallback(_closedCallback, _closedCallbackUserData);
        glfwDestroyWindow(_window);
        const_cast<Window*>(this)->_window = nullptr;
        const_cast<Window*>(this)->_isClosed = true;
        const_cast<Window*>(this)->_isVisible = false;

        --g_glfwWindowCount;
        if (g_glfwWindowCount <= 0)
        {
            g_glfwWindowCount = 0;
            glfwTerminate();
        }
    }

    void Window::SwapBuffers() const
    {
        if (_window != nullptr && _backend != nullptr && _backend->UseDefaultBufferSwapchain)
        {
            glfwSwapBuffers(_window);
        }
    }

    void Window::Update() const
    {
        if (_window == nullptr)
        {
            return;
        }

        InvokeLifecycleCallback(_updatingCallback, _updatingCallbackUserData);
        glfwPollEvents();

        if (glfwWindowShouldClose(_window))
        {
            Close();
            return;
        }

        if (_options.AutoSwapBuffer)
        {
            SwapBuffers();
        }

        InvokeLifecycleCallback(_updatedCallback, _updatedCallbackUserData);
    }
}
