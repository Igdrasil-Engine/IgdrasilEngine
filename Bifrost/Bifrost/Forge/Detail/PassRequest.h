#pragma once
#include "../RenderView.h"
#include "../RenderPassOptions.h"
#include <memory>
namespace bifrost::forge::detail
{
    struct RenderTargetState;
    struct PassRequest
    {
        std::shared_ptr<RenderTargetState> target;
        RenderView view;
        RenderPassOptions options;
        size_t first = 0, count = 0;
    };
}
