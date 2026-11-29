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
            if (indices && indices != vertices) owner->device->DestroyResource(*indices);
            if (vertices)
            {
                if (recyclable) owner->RecycleMeshBuffer(*vertices);
                else owner->device->DestroyResource(*vertices);
            }
        }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
    }
}
