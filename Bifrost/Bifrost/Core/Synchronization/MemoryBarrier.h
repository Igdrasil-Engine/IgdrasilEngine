#pragma once
#include "AccessFlags.h"
namespace bifrost { struct MemoryBarrier { AccessFlags sourceAccess = AccessFlags::None, destinationAccess = AccessFlags::None; }; }
