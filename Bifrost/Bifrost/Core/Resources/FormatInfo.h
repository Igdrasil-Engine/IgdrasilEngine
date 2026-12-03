#pragma once
#include "Format.h"
namespace bifrost
{
    /// Integer color attachments resolve a selected sample, never an average.
    inline bool IsIntegerColorFormat(Format format)
    {
        switch (format)
        {
        case Format::R8Uint: case Format::R8Sint: case Format::R8G8Uint: case Format::R8G8Sint:
        case Format::R8G8B8Uint: case Format::R8G8B8Sint: case Format::B8G8R8Uint: case Format::B8G8R8Sint:
        case Format::R8G8B8A8Uint: case Format::R8G8B8A8Sint: case Format::B8G8R8A8Uint: case Format::B8G8R8A8Sint:
        case Format::A8B8G8R8UintPack32: case Format::A8B8G8R8SintPack32:
        case Format::A2R10G10B10UintPack32: case Format::A2R10G10B10SintPack32:
        case Format::A2B10G10R10UintPack32: case Format::A2B10G10R10SintPack32:
        case Format::R16Uint: case Format::R16Sint: case Format::R16G16Uint: case Format::R16G16Sint:
        case Format::R16G16B16Uint: case Format::R16G16B16Sint: case Format::R16G16B16A16Uint: case Format::R16G16B16A16Sint:
        case Format::R32Uint: case Format::R32Sint: case Format::R32G32Uint: case Format::R32G32Sint:
        case Format::R32G32B32Uint: case Format::R32G32B32Sint: case Format::R32G32B32A32Uint: case Format::R32G32B32A32Sint:
        case Format::R64Uint: case Format::R64Sint: case Format::R64G64Uint: case Format::R64G64Sint:
        case Format::R64G64B64Uint: case Format::R64G64B64Sint: case Format::R64G64B64A64Uint: case Format::R64G64B64A64Sint:
            return true;
        default: return false;
        }
    }
}
