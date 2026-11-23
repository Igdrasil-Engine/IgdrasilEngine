#pragma once
namespace bifrost
{
    struct CommandBufferBeginInfo
    {
        bool oneTimeSubmit = false;
        bool simultaneousUse = false;
    };
}
