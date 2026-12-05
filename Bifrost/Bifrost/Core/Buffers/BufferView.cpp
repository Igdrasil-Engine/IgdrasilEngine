#include "BufferView.h"
#include "Buffer.h"
namespace bifrost
{
    BufferView::BufferView(LogicalDevice& device, const BufferViewProperties& properties)
        : DeviceResource(device), _properties(properties)
    { AddDependency(*properties.buffer); }
}
