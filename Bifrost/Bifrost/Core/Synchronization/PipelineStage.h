#pragma once
#include <cstdint>

namespace bifrost
{
    // Backend-independent stages used by queue submission waits.
    enum class PipelineStage : uint32_t
    {
        None = 0,
        TopOfPipe = 1u << 0,
        DrawIndirect = 1u << 1,
        VertexInput = 1u << 2,
        VertexShader = 1u << 3,
        TessellationControlShader = 1u << 4,
        TessellationEvaluationShader = 1u << 5,
        GeometryShader = 1u << 6,
        FragmentShader = 1u << 7,
        EarlyFragmentTests = 1u << 8,
        LateFragmentTests = 1u << 9,
        ColorAttachmentOutput = 1u << 10,
        ComputeShader = 1u << 11,
        Transfer = 1u << 12,
        BottomOfPipe = 1u << 13,
        Host = 1u << 14,
        AllGraphics = 1u << 15,
        AllCommands = 1u << 16
    };
    constexpr PipelineStage operator|(PipelineStage left, PipelineStage right)
    { return static_cast<PipelineStage>(static_cast<uint32_t>(left) | static_cast<uint32_t>(right)); }
}
