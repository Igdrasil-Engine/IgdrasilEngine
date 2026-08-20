#include "BackendWindowData.h"


namespace bifrost
{
    BackendWindowData::BackendWindowData() :
    SwapChains(this)
    {
    }

    SwapChain BackendWindowData::CreateSwapChain(const LogicalDevice& device)
    {
        return SwapChain();
    }

    BackendWindowData::~BackendWindowData()
    {
        BackendWindowData::Close();
    }

    void BackendWindowData::Close()
    {
    }
}
