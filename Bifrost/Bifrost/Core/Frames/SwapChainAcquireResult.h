#pragma once
#include "SwapChainStatus.h"
#include <cstdint>
namespace bifrost { struct SwapChainAcquireResult { SwapChainStatus status = SwapChainStatus::NotReady; uint32_t imageIndex = UINT32_MAX; }; }
