#include "SwapChain.h"

namespace bifrost
{
    SwapChain::SwapChain() :
    IsReleased(this)
    {
    }

    SwapChain::~SwapChain()
    {
        SwapChain::Release();
    }

    void SwapChain::Recreate()
    {
        
    }

    void SwapChain::Release()
    {
        _released = true;
    }
}
