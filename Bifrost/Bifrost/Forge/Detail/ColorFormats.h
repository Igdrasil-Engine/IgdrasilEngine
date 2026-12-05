#pragma once
#include "../../Core/Resources/Format.h"
namespace bifrost::forge::detail
{
    inline bool IsUnsignedColor(Format format)
    { return format == Format::R32Uint || format == Format::R32G32Uint || format == Format::R32G32B32A32Uint; }
    inline uint32_t UnsignedChannels(Format format)
    { return format == Format::R32Uint ? 1u : format == Format::R32G32Uint ? 2u : format == Format::R32G32B32A32Uint ? 4u : 0u; }
}
