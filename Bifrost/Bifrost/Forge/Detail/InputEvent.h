#pragma once
#include <cstdint>
namespace bifrost::forge::detail { struct InputEvent { uint32_t type = 0; int32_t code = 0, action = 0; double x = 0, y = 0; }; }
