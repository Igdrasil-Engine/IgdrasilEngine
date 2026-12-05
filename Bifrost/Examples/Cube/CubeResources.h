#pragma once
#include "CubeFrame.h"
#include "../../Bifrost/Core/LogicalDevices/LogicalDevice.h"
#include "../../Bifrost/Core/Frames/FrameContext.h"
#include <array>
namespace cube
{
    class CubeResources
    {
        bifrost::LogicalDevice& _device;
        std::vector<bifrost::DeviceResource*> _owned;
        std::array<CubeFrame, 2> _frames{};
        bifrost::Buffer* _vertices = nullptr;
        bifrost::Buffer* _indices = nullptr;
        bifrost::Image* _texture = nullptr;
        bifrost::Shader* _vertex = nullptr;
        bifrost::Shader* _fragment = nullptr;
        bifrost::PipelineLayout* _layout = nullptr;
        bifrost::GraphicsPipeline* _pipeline = nullptr;
        bifrost::Format _format = bifrost::Format::Undefined;
        uint64_t _generation = UINT64_MAX;
        uint32_t _width = 0, _height = 0;
        template<class T> T& Own(T& resource) { _owned.push_back(&resource); return resource; }
        void UploadGeometryAndTexture();
        void ClearDepth();
        void PrepareTargets(const bifrost::FrameContext& frame);
    public:
        static constexpr uint32_t FramesInFlight = 2;
        explicit CubeResources(bifrost::LogicalDevice& device);
        ~CubeResources();
        CubeResources(const CubeResources&) = delete;
        CubeResources& operator=(const CubeResources&) = delete;
        // BeginFrame has already waited for this slot before its uniform buffer is overwritten.
        void Record(const bifrost::FrameContext& frame, float seconds);
    };
}
