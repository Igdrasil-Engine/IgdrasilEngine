#pragma once

#include "../../Utils/properties.h"

class LogicalDevice
{
private:
    const char* _name;
    bool _released = false;

protected:

    GET(LogicalDevice, bool, IsReleased, {
        return _released;
    })
public:
    LogicalDevice(const char* name);
    
    GET(LogicalDevice, const char*, Name, {
        return _name;
    })

    virtual ~LogicalDevice();
    virtual void Release();
};
