#pragma once
#include "../Images/ImageLayout.h"
#include "AttachmentLoadOperation.h"
#include "AttachmentStoreOperation.h"
#include "ClearColorValue.h"
namespace bifrost
{
    class ImageView;
    struct RenderingAttachment
    {
        ImageView* view = nullptr; // Null denotes an unused attachment slot.
        ImageLayout layout = ImageLayout::ColorAttachmentOptimal;
        AttachmentLoadOperation load = AttachmentLoadOperation::Clear;
        AttachmentStoreOperation store = AttachmentStoreOperation::Store;
        ClearColorValue clearColor;
        float clearDepth = 1;
        uint32_t clearStencil = 0;
        // 0: none, 1: sample zero, 2: average (Vulkan resolve flag values).
        uint32_t resolveMode = 0;
        ImageView* resolveView = nullptr;
    };
}
