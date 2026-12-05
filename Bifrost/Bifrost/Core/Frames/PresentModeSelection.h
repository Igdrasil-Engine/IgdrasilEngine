#pragma once
#include "PresentMode.h"
#include <algorithm>
#include <optional>
#include <stdexcept>
#include <vector>
namespace bifrost
{
    /// A supported explicit preference wins. Otherwise follow the VSync fallback order.
    inline PresentMode SelectPresentMode(const std::vector<PresentMode>& supported, std::optional<PresentMode> preferred, bool verticalSync)
    {
        auto has = [&](PresentMode mode) { return std::find(supported.begin(), supported.end(), mode) != supported.end(); };
        if (preferred && has(*preferred)) return *preferred;
        if (verticalSync)
        {
            for (auto mode : {PresentMode::Fifo, PresentMode::Mailbox, PresentMode::FifoRelaxed, PresentMode::Immediate})
                if (has(mode)) return mode;
        }
        else
        {
            for (auto mode : {PresentMode::Mailbox, PresentMode::Immediate, PresentMode::FifoRelaxed, PresentMode::Fifo})
                if (has(mode)) return mode;
        }
        throw std::runtime_error("Surface has no compatible present mode.");
    }
}
