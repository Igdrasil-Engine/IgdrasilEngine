#include "WindowManager.h"

#include <algorithm>
#include "../../Utils/BifrostLogging.h"
#include "Backend/BackendController.h"
#include <stdexcept>


namespace bifrost
{
    WindowManager::WindowManager(BackendController* backendController) : Windows(this)
    {
        if (backendController == nullptr)
        {
            BF_LOG_ERROR("BackendController cannot be null.");
            throw std::invalid_argument("BackendController cannot be null.");
        }
        _backendController = backendController;
        _backendController->SetBackendLoadingCallback([](BackendController*, void* userData)
        {
            static_cast<WindowManager*>(userData)->RecreateWindows();
        }, this);
    
        _windows.reserve(16);
    }

    WindowManager::~WindowManager()
    {
        for (const auto& window : _windows)
            delete window;
    }

    Window* WindowManager::AddWindow(const WindowOptions options)
    {
        if (_backendController->Backend == nullptr)
        {
            BF_LOG_ERROR("Cannot add window without a valid backend.");
            throw std::runtime_error("Cannot add window without a valid backend.");
        }
        options.Title = options.Title != nullptr ? options.Title : _backendController->getBackendProperties().applicationName;
        if (options.Title == nullptr) options.Title = "Bifrost";
    
        Window* window = new Window(_backendController->Backend, options);
        _windows.push_back(window);
        return window;
    }

    void WindowManager::RemoveWindow(Window* window)
    {
        window->Close();
        _windows.erase(std::remove(_windows.begin(), _windows.end(), window), _windows.end());
        delete window;
    }

    void WindowManager::RecreateWindows()
    {
        const auto oldWindows = _windows;
        _windows.clear();
        for (auto& window : oldWindows)
        {
            window->Close();
            AddWindow(window->Options);
            delete window;
        }
    }

    void WindowManager::Update() const
    {
        glfwPollEvents();
        for (auto& window : _windows)
            window->Update();
    }

    void WindowManager::CloseAllWindows()
    {
        for (const auto& window : _windows)
        {
            window->Close();
            delete window;
        }
        _windows.clear();
    }
}
