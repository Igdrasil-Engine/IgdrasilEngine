#include "PresentModeConverter.h"

PresentMode vulkan::converters::PresentModeConverter::Convert(const vk::PresentModeKHR& from)
{
    switch (from) {
    case vk::PresentModeKHR::eImmediate:
        return PresentMode::Immediate;
    case vk::PresentModeKHR::eMailbox:
        return PresentMode::Mailbox;
    case vk::PresentModeKHR::eFifo:
        return PresentMode::Fifo;
    case vk::PresentModeKHR::eFifoRelaxed:
        return PresentMode::FifoRelaxed;
    case vk::PresentModeKHR::eSharedDemandRefresh:
        return PresentMode::SharedDemandRefresh;
    case vk::PresentModeKHR::eSharedContinuousRefresh:
        return PresentMode::SharedContinuousRefresh;
    case vk::PresentModeKHR::eFifoLatestReady:
        return PresentMode::FifoLatestReady;
        // case vk::PresentModeKHR::eFifoLatestReadyEXT:
        //     break;
    }

    return PresentMode::Fifo;
}

vk::PresentModeKHR vulkan::converters::PresentModeConverter::Convert(const PresentMode& to)
{
    switch (to) {
    case PresentMode::Immediate:
        return vk::PresentModeKHR::eImmediate;
    case PresentMode::Mailbox:
        return vk::PresentModeKHR::eMailbox;
    case PresentMode::Fifo:
        return vk::PresentModeKHR::eFifo;
    case PresentMode::FifoRelaxed:
        return vk::PresentModeKHR::eFifoRelaxed;
    case PresentMode::SharedDemandRefresh:
        return vk::PresentModeKHR::eSharedDemandRefresh;
    case PresentMode::SharedContinuousRefresh:
        return vk::PresentModeKHR::eSharedContinuousRefresh;
    case PresentMode::FifoLatestReady:
        return vk::PresentModeKHR::eFifoLatestReady;
    case PresentMode::Undefined:
        break;
        // case vk::PresentModeKHR::eFifoLatestReadyEXT:
        //     break;
    }
    return vk::PresentModeKHR::eFifo;
}
