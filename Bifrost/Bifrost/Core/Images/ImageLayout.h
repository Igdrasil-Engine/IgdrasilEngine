#pragma once
namespace bifrost
{
    enum class ImageLayout
    {
        Undefined, General, TransferSourceOptimal, TransferDestinationOptimal, ShaderReadOnlyOptimal,
        ColorAttachmentOptimal, DepthStencilAttachmentOptimal, DepthStencilReadOnlyOptimal,
        PresentSource, Preinitialized
    };
}
