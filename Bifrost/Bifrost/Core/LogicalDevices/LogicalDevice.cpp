#include "LogicalDevice.h"

LogicalDevice::LogicalDevice(const char* name) :
_name(name),
IsReleased(this),
Name(this)
{
}

LogicalDevice::~LogicalDevice()
{
    Release();   
}

void LogicalDevice::Release()
{
    _released = true;
}
