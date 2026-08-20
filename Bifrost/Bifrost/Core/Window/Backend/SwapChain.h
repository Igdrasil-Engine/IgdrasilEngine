#pragma once
#include "../../../Utils/properties.h"

namespace bifrost
{
    class SwapChain
    {
    private:
        bool _released = false;
    public:
        SwapChain();
        virtual ~SwapChain();
        virtual void Recreate();
        virtual void Release();
        GET(SwapChain, bool, IsReleased, {
            return _released;
        })
    };
}
