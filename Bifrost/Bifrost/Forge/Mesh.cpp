#include "Mesh.h"
#include "Detail/MeshState.h"
#include "../Core/Buffers/Buffer.h"
#include "../Utils/BifrostLogging.h"
namespace bifrost::forge::detail
{
    MeshState::~MeshState()
    {
        try
        {
            if (indices) owner->device->DestroyResource(*indices);
            if (vertices) owner->device->DestroyResource(*vertices);
        }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
    }
}
