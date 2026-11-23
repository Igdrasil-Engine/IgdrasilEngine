#pragma once
#include "ShaderPreparationRequest.h"
namespace bifrost
{
    /// Device/pipeline-independent hook for custom shader formats, preprocessing or translation.
    class ShaderPreparer
    {
    public:
        virtual ~ShaderPreparer() = default;
        virtual ShaderProperties Prepare(const ShaderPreparationRequest& request) = 0;
    };
}
