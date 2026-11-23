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
        ImageView* view = nullptr;
        ImageLayout layout = ImageLayout::ColorAttachmentOptimal;
        AttachmentLoadOperation load = AttachmentLoadOperation::Clear;
        AttachmentStoreOperation store = AttachmentStoreOperation::Store;
        ClearColorValue clearColor;
        float clearDepth = 1;
        uint32_t clearStencil = 0;
    };
}
