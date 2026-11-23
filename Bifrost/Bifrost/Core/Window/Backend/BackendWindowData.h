#pragma once
#include <cstdint>
#include <memory>
#include <Windows.h>
#include "../../LogicalDevices/LogicalDevice.h"
#include "SwapChain.h"
#include "../../Resources/Format.h"
#include "../../Images/ImageUsageFlags.h"

namespace bifrost
{
    class RenderBackend;
    struct Extent2D
    {
        uint32_t width;
        uint32_t height;
    };
    enum class SurfaceTransformFlag : uint32_t
    {
        Identity = 1 << 0,
        Rotate90 = 1 << 1,
        Rotate180 = 1 << 2,
        Rotate270 = 1 << 3,
        HorizontalMirror = 1 << 4,
        HorizontalMirrorRotate90 = 1 << 5,
        HorizontalMirrorRotate180 = 1 << 6,
        HorizontalMirrorRotate270 = 1 << 7,
        Inherit = 1 << 8,
    };
    enum class CompositeAlphaFlag : uint32_t
    {
        Opaque = 1 << 0,
        PreMultiplied = 1 << 1,
        PostMultiplied = 1 << 2,
        Inherit = 1 << 3,
    };
    struct SurfaceCapabilities
    {
        uint32_t minImageCount;
        uint32_t maxImageCount;
        uint32_t maxImageArrayLayers;
        Extent2D currentExtent;
        Extent2D minImageExtent;
        Extent2D maxImageExtent;
        SurfaceTransformFlag supportedTransforms;
        SurfaceTransformFlag currentTransform;
        CompositeAlphaFlag supportedCompositeAlpha;
        ImageUsageFlags supportedUsageFlags;
    };
    enum class ColorSpace
    {
        SrgbNonlinear,
        DisplayP3NonlinearEXT,
        ExtendedSrgbLinearEXT,
        // DisplayP3LinearEXT,
        DciP3LinearEXT,
        DciP3NonlinearEXT,
        Bt709LinearEXT,
        Bt709NonlinearEXT,
        Bt2020LinearEXT,
        Hdr10St2084EXT,
        Hdr10HlgEXT,
        AdobergbLinearEXT,
        AdobergbNonlinearEXT,
        PassThroughEXT,
        ExtendedSrgbNonlinearEXT,
        DisplayNativeAMD,
        // DolbyvisionEXT,
        Unknown,
    };
    struct SurfaceFormat
    {
        ColorSpace colorSpace;
        Format format;
    };
    enum class PresentMode
    {
        Immediate,
        Mailbox,
        Fifo,
        FifoRelaxed,
        SharedDemandRefresh,
        SharedContinuousRefresh,
        FifoLatestReady,
        // FifoLatestReadyEXT,
        Undefined
      };

#if defined(_WIN32) || defined(_WIN64)
    DEFINE_ENUM_FLAG_OPERATORS(SurfaceTransformFlag)
    DEFINE_ENUM_FLAG_OPERATORS(CompositeAlphaFlag)
#endif
    
    class BackendWindowData
    {
    protected:
        const RenderBackend* _backend;
        std::vector<std::unique_ptr<SwapChain>> _swapChains;
    public:
        explicit BackendWindowData(const RenderBackend* backend = nullptr);
        BackendWindowData(const BackendWindowData&) = delete;
        BackendWindowData& operator=(const BackendWindowData&) = delete;
        BackendWindowData(BackendWindowData&&) = delete;
        BackendWindowData& operator=(BackendWindowData&&) = delete;
        // Borrowed reference, valid until Close().
        virtual SwapChain& CreateSwapChain(LogicalDevice& device, const SwapChainProperties& properties = {});
        void DestroySwapChain(SwapChain& swapChain);
        virtual ~BackendWindowData();
        
        virtual void Close();
        GET(BackendWindowData, std::vector<SwapChain*>, SwapChains, {
            std::vector<SwapChain*> swapChains;
            for (const auto& swapChain : _swapChains)
                swapChains.push_back(swapChain.get());
            return swapChains;
        })
    };
}
