#pragma once
namespace bifrost
{
    enum class PresentMode
    {
        Immediate,
        Mailbox,
        Fifo,
        FifoRelaxed,
        SharedDemandRefresh,
        SharedContinuousRefresh,
        FifoLatestReady,
        Undefined
    };
}
