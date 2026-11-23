#include "ImageView.h"
#include "Image.h"
namespace bifrost
{
    ImageView::ImageView(LogicalDevice& device, const ImageViewProperties& properties)
        : DeviceResource(device), _properties(properties)
    { AddDependency(*properties.image); }
}
