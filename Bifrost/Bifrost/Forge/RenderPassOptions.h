#pragma once
#include "../Core/Rendering/AttachmentLoadOperation.h"
#include "../Core/Rendering/AttachmentStoreOperation.h"
namespace bifrost::forge
{
    struct RenderPassOptions
    {
        AttachmentLoadOperation colorLoad = AttachmentLoadOperation::Clear, depthLoad = AttachmentLoadOperation::Clear, stencilLoad = AttachmentLoadOperation::Clear;
        AttachmentStoreOperation colorStore = AttachmentStoreOperation::Store, depthStore = AttachmentStoreOperation::Store, stencilStore = AttachmentStoreOperation::Store;
        float clearDepth = 1;
        uint32_t clearStencil = 0;
    };
}
