#pragma once

#include "BackendController.h"
#include "Window.h"
#include "../../Utils/properties.h"
#include <vector>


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

        Window* AddWindow(WindowOptions options);
        void RemoveWindow(Window* window);

        void RecreateWindows();

        void Update() const;

        void CloseAllWindows();

        GET(WindowManager, std::vector<Window*>, Windows, {
            return _windows;
        })
    };
}
