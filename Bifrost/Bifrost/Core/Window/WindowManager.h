#pragma once

#include "Window.h"
#include "../../Utils/properties.h"
#include <vector>
#include "Backend/BackendController.h"


namespace bifrost
{
    class WindowManager;

    using WindowManagerLifecycleCallback = void(*)(WindowManager* window, void* userData);

    class WindowManager
    {
    private:
        BackendController* _backendController = nullptr;
        std::vector<Window*> _windows;
    public:
        WindowManager(BackendController* backendController);
        ~WindowManager();
        WindowManager(const WindowManager&) = delete;
        WindowManager& operator=(const WindowManager&) = delete;
        WindowManager(WindowManager&&) = delete;
        WindowManager& operator=(WindowManager&&) = delete;

        Window* AddWindow(WindowOptions options);
        void RemoveWindow(Window* window);

        void RecreateWindows();

        void Update() const;

        void CloseAllWindows();

        GET(WindowManager, const std::vector<Window*>, Windows, {
            return _windows;
        })
    };
}
