#pragma once
#include "FrameContext.h"
#include "FrameStatus.h"
namespace bifrost { struct FrameBeginResult { FrameStatus status = FrameStatus::Retry; FrameContext frame; bool recreated = false; }; }
