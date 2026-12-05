#pragma once
#include "../../Forge/Forge.h"
#include <thread>
#include <variant>
namespace bifrost::interop
{
    struct ForgeHandleEntry
    {
        std::thread::id thread = std::this_thread::get_id();
        bool pendingRelease = false;
        std::variant<std::shared_ptr<forge::RenderContext>, std::shared_ptr<forge::RenderWindow>, std::shared_ptr<forge::Mesh>,
            std::shared_ptr<forge::Texture>, std::shared_ptr<forge::Material>, std::shared_ptr<forge::InstanceBuffer>, std::shared_ptr<forge::Frame>, std::shared_ptr<forge::RenderTarget>, std::shared_ptr<forge::ComputeProgram>> value;
    };
}
