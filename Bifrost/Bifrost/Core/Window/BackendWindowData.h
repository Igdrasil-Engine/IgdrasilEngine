#pragma once

namespace bifrost
{
    class BackendWindowData
    {
    public:
        virtual ~BackendWindowData();
    
        virtual void Close();
    };
}
