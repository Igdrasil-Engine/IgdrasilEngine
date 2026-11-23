#include "Texture.h"
#include "Detail/TextureState.h"
#include "../Core/Images/Image.h"
#include "../Core/Images/ImageView.h"
#include "../Core/Samplers/Sampler.h"
#include "../Utils/BifrostLogging.h"
namespace bifrost::forge::detail
{
    TextureState::~TextureState()
    {
        try
        {
            if (sampler) owner->device->DestroyResource(*sampler);
            if (view) owner->device->DestroyResource(*view);
            if (image) owner->device->DestroyResource(*image);
        }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
    }
}
