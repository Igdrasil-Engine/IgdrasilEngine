#pragma once
#include "StencilOperation.h"
#include "../Samplers/CompareOperation.h"
#include <tuple>
namespace bifrost
{
    struct StencilFaceState
    {
        StencilOperation fail = StencilOperation::Keep, pass = StencilOperation::Keep, depthFail = StencilOperation::Keep;
        CompareOperation compare = CompareOperation::Always;
        uint32_t readMask = UINT32_MAX, writeMask = UINT32_MAX, reference = 0;
        bool operator<(const StencilFaceState& other) const
        { return std::tie(fail,pass,depthFail,compare,readMask,writeMask,reference) < std::tie(other.fail,other.pass,other.depthFail,other.compare,other.readMask,other.writeMask,other.reference); }
    };
}
