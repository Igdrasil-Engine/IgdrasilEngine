#include "OpenCLComputePipeline.h"
#include <stdexcept>
namespace bifrost::opencl
{
    void OpenCLComputePipeline::Build() { throw std::logic_error("OpenCL is not connected. Implement an IgdrasilCompute bridge or a native OpenCL backend."); }
    void OpenCLComputePipeline::SetArgument(uint32_t, const void*, size_t) { throw std::logic_error("OpenCL pipeline is unavailable."); }
    void OpenCLComputePipeline::Dispatch(uint32_t, uint32_t, uint32_t) { throw std::logic_error("OpenCL pipeline is unavailable."); }
}
