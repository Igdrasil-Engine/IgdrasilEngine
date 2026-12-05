#include "VulkanPhysicalDevice.h"

#include <algorithm>
#include <cstring>

#include "../Converters/ColorSpaceConverter.h"
#include "../Converters/Converters.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Window/VulkanWindowData.h"


namespace bifrost::vulkan
{
    namespace
    {
        bool HasFeatureSet(const std::set<const char*>& featureSets, const char* featureSetName)
        {
            for (const auto* currentFeatureSetName : featureSets)
            {
                if (strcmp(currentFeatureSetName, featureSetName) == 0)
                    return true;
            }

            return false;
        }

        bool MatchesRequestedFeatureName(const std::set<const char*>& requestedFeatureNames, const char* featureName)
        {
            if (requestedFeatureNames.empty())
                return true;

            for (const auto* requestedFeatureName : requestedFeatureNames)
            {
                if (strcmp(requestedFeatureName, featureName) == 0)
                    return true;
            }

            return false;
        }

        void TryAddFeature(
            std::set<const char*>& features,
            const PhysicalDeviceFeatureQuery& query,
            const bool isSupported,
            const char* featureName)
        {
            if (isSupported && MatchesRequestedFeatureName(query.requestedFeatureNames, featureName))
                features.insert(featureName);
        }
    }
    
    VulkanPhysicalDevice::VulkanPhysicalDevice(const RenderBackend* backend, const vk::raii::PhysicalDevice& physicalDevice) :
    PhysicalDevice(backend),
    _physicalDevice(physicalDevice),
    Internal(this)
    {
    }

    VulkanPhysicalDevice::~VulkanPhysicalDevice() = default;

    std::unique_ptr<LogicalDevice> VulkanPhysicalDevice::CreateLogicalDevice(const LogicalDeviceProperties& properties) const
    {
        return std::make_unique<VulkanLogicalDevice>(this, properties);
    }

    bool VulkanPhysicalDevice::HasExtension(const char* extensionName) const
    {
        const auto extensions = _physicalDevice.enumerateDeviceExtensionProperties();

        return std::any_of(
            extensions.begin(),
            extensions.end(),
            [extensionName](const auto& extension)
            {
                return strcmp(extension.extensionName, extensionName) == 0;
            });
    }

    bool VulkanPhysicalDevice::HasFeature(const char* featureName) const
    {
        return PhysicalDevice::HasFeature(featureName);
    }

    bool VulkanPhysicalDevice::IsWindowSupported(uint32_t queueFamilyIndex, const BackendWindowData* data) const
    {
        if (data == nullptr) return false;
        const auto vkWindowData = dynamic_cast<const VulkanWindowData*>(data);
        return _physicalDevice.getSurfaceSupportKHR(queueFamilyIndex, vkWindowData->getSurface());
    }


    SurfaceCapabilities VulkanPhysicalDevice::GetSurfaceCapabilities(const BackendWindowData* data) const
    {
        const auto vkWindowData = dynamic_cast<const VulkanWindowData*>(data);
        auto surfaceCapabilities = _physicalDevice.getSurfaceCapabilitiesKHR(vkWindowData->getSurface());
        SurfaceCapabilities surfaceCapabilitiesResult;
        surfaceCapabilitiesResult.currentExtent = Extent2D{
            surfaceCapabilities.currentExtent.width,
            surfaceCapabilities.currentExtent.height
        };
        surfaceCapabilitiesResult.maxImageArrayLayers = surfaceCapabilities.maxImageArrayLayers;
        surfaceCapabilitiesResult.maxImageCount = surfaceCapabilities.maxImageCount;
        surfaceCapabilitiesResult.maxImageExtent = Extent2D{
            surfaceCapabilities.maxImageExtent.width,
            surfaceCapabilities.maxImageExtent.height
        };
        surfaceCapabilitiesResult.minImageCount = surfaceCapabilities.minImageCount;
        surfaceCapabilitiesResult.minImageExtent = Extent2D{
            surfaceCapabilities.minImageExtent.width,
            surfaceCapabilities.minImageExtent.height
        };
        surfaceCapabilitiesResult.currentTransform = Converters::SurfaceTransformConverter.Convert(surfaceCapabilities.currentTransform);
        surfaceCapabilitiesResult.supportedCompositeAlpha = Converters::CompositeAlphaConverter.ConvertMultiple(surfaceCapabilities.supportedCompositeAlpha);
        surfaceCapabilitiesResult.supportedTransforms = Converters::SurfaceTransformConverter.ConvertMultiple(surfaceCapabilities.supportedTransforms);
        surfaceCapabilitiesResult.supportedUsageFlags = Converters::ImageUsageConverter.ConvertMultiple(surfaceCapabilities.supportedUsageFlags);
        return surfaceCapabilitiesResult;
    }

    std::vector<SurfaceFormat> VulkanPhysicalDevice::GetSurfaceFormats(const BackendWindowData* data) const
    {
        const auto vkWindowData = dynamic_cast<const VulkanWindowData*>(data);
        std::vector<vk::SurfaceFormatKHR> availableFormats = _physicalDevice.getSurfaceFormatsKHR(vkWindowData->getSurface());
        std::vector<SurfaceFormat> surfaceFormats;
        surfaceFormats.reserve(availableFormats.size());
        for (const auto format : availableFormats)
            surfaceFormats.push_back(SurfaceFormat{
                Converters::ColorSpaceConverter.Convert(format.colorSpace),
                Converters::FormatConverter.Convert(format.format)
            });
        return surfaceFormats;
    }

    std::vector<PresentMode> VulkanPhysicalDevice::GetSurfacePresentModes(const BackendWindowData* data) const
    {
        const auto vkWindowData = dynamic_cast<const VulkanWindowData*>(data);
        std::vector<vk::PresentModeKHR> availablePresentModes = _physicalDevice.getSurfacePresentModesKHR(vkWindowData->getSurface());
        std::vector<PresentMode> presentModes;
        presentModes.reserve(availablePresentModes.size());
        for (const auto presentMode : availablePresentModes)
            presentModes.push_back(Converters::PresentModeConverter.Convert(presentMode));
        return presentModes;
    }

    void VulkanPhysicalDevice::ExtractDefaultFeatures(std::set<const char*>& features, const PhysicalDeviceFeatureQuery& query) const
    {
        const auto vkFeatures = _physicalDevice.getFeatures();
        TryAddFeature(features, query, vkFeatures.robustBufferAccess, "robustBufferAccess");
        TryAddFeature(features, query, vkFeatures.fullDrawIndexUint32, "fullDrawIndexUint32");
        TryAddFeature(features, query, vkFeatures.imageCubeArray, "imageCubeArray");
        TryAddFeature(features, query, vkFeatures.independentBlend, "independentBlend");
        TryAddFeature(features, query, vkFeatures.geometryShader, "geometryShader");
        TryAddFeature(features, query, vkFeatures.tessellationShader, "tessellationShader");
        TryAddFeature(features, query, vkFeatures.sampleRateShading, "sampleRateShading");
        TryAddFeature(features, query, vkFeatures.dualSrcBlend, "dualSrcBlend");
        TryAddFeature(features, query, vkFeatures.logicOp, "logicOp");
        TryAddFeature(features, query, vkFeatures.multiDrawIndirect, "multiDrawIndirect");
        TryAddFeature(features, query, vkFeatures.drawIndirectFirstInstance, "drawIndirectFirstInstance");
        TryAddFeature(features, query, vkFeatures.depthClamp, "depthClamp");
        TryAddFeature(features, query, vkFeatures.depthBiasClamp, "depthBiasClamp");
        TryAddFeature(features, query, vkFeatures.fillModeNonSolid, "fillModeNonSolid");
        TryAddFeature(features, query, vkFeatures.depthBounds, "depthBounds");
        TryAddFeature(features, query, vkFeatures.wideLines, "wideLines");
        TryAddFeature(features, query, vkFeatures.largePoints, "largePoints");
        TryAddFeature(features, query, vkFeatures.alphaToOne, "alphaToOne");
        TryAddFeature(features, query, vkFeatures.multiViewport, "multiViewport");
        TryAddFeature(features, query, vkFeatures.samplerAnisotropy, "samplerAnisotropy");
        TryAddFeature(features, query, vkFeatures.textureCompressionETC2, "textureCompressionETC2");
        TryAddFeature(features, query, vkFeatures.textureCompressionASTC_LDR, "textureCompressionASTC_LDR");
        TryAddFeature(features, query, vkFeatures.textureCompressionBC, "textureCompressionBC");
        TryAddFeature(features, query, vkFeatures.occlusionQueryPrecise, "occlusionQueryPrecise");
        TryAddFeature(features, query, vkFeatures.pipelineStatisticsQuery, "pipelineStatisticsQuery");
        TryAddFeature(features, query, vkFeatures.vertexPipelineStoresAndAtomics, "vertexPipelineStoresAndAtomics");
        TryAddFeature(features, query, vkFeatures.fragmentStoresAndAtomics, "fragmentStoresAndAtomics");
        TryAddFeature(features, query, vkFeatures.shaderTessellationAndGeometryPointSize, "shaderTessellationAndGeometryPointSize");
        TryAddFeature(features, query, vkFeatures.shaderImageGatherExtended, "shaderImageGatherExtended");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageExtendedFormats, "shaderStorageImageExtendedFormats");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageMultisample, "shaderStorageImageMultisample");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageReadWithoutFormat, "shaderStorageImageReadWithoutFormat");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageWriteWithoutFormat, "shaderStorageImageWriteWithoutFormat");
        TryAddFeature(features, query, vkFeatures.shaderUniformBufferArrayDynamicIndexing, "shaderUniformBufferArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderSampledImageArrayDynamicIndexing, "shaderSampledImageArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageBufferArrayDynamicIndexing, "shaderStorageBufferArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageArrayDynamicIndexing, "shaderStorageImageArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderClipDistance, "shaderClipDistance");
        TryAddFeature(features, query, vkFeatures.shaderCullDistance, "shaderCullDistance");
        TryAddFeature(features, query, vkFeatures.shaderFloat64, "shaderFloat64");
        TryAddFeature(features, query, vkFeatures.shaderInt64, "shaderInt64");
        TryAddFeature(features, query, vkFeatures.shaderInt16, "shaderInt16");
        TryAddFeature(features, query, vkFeatures.shaderResourceResidency, "shaderResourceResidency");
        TryAddFeature(features, query, vkFeatures.shaderResourceMinLod, "shaderResourceMinLod");
        TryAddFeature(features, query, vkFeatures.sparseBinding, "sparseBinding");
        TryAddFeature(features, query, vkFeatures.sparseResidencyBuffer, "sparseResidencyBuffer");
        TryAddFeature(features, query, vkFeatures.sparseResidencyImage2D, "sparseResidencyImage2D");
        TryAddFeature(features, query, vkFeatures.sparseResidencyImage3D, "sparseResidencyImage3D");
        TryAddFeature(features, query, vkFeatures.sparseResidency2Samples, "sparseResidency2Samples");
        TryAddFeature(features, query, vkFeatures.sparseResidency4Samples, "sparseResidency4Samples");
        TryAddFeature(features, query, vkFeatures.sparseResidency8Samples, "sparseResidency8Samples");
        TryAddFeature(features, query, vkFeatures.sparseResidency16Samples, "sparseResidency16Samples");
        TryAddFeature(features, query, vkFeatures.sparseResidencyAliased, "sparseResidencyAliased");
        TryAddFeature(features, query, vkFeatures.variableMultisampleRate, "variableMultisampleRate");
        TryAddFeature(features, query, vkFeatures.inheritedQueries, "inheritedQueries");
    }

    static void AddVulkan12Features(
        const PhysicalDeviceFeatureQuery& query,
        std::set<const char*>& features,
        const vk::PhysicalDeviceVulkan12Features& vkFeatures)
    {
        TryAddFeature(features, query, vkFeatures.samplerMirrorClampToEdge, "samplerMirrorClampToEdge");
        TryAddFeature(features, query, vkFeatures.drawIndirectCount, "drawIndirectCount");
        TryAddFeature(features, query, vkFeatures.storageBuffer8BitAccess, "storageBuffer8BitAccess");
        TryAddFeature(features, query, vkFeatures.uniformAndStorageBuffer8BitAccess, "uniformAndStorageBuffer8BitAccess");
        TryAddFeature(features, query, vkFeatures.storagePushConstant8, "storagePushConstant8");
        TryAddFeature(features, query, vkFeatures.shaderBufferInt64Atomics, "shaderBufferInt64Atomics");
        TryAddFeature(features, query, vkFeatures.shaderSharedInt64Atomics, "shaderSharedInt64Atomics");
        TryAddFeature(features, query, vkFeatures.shaderFloat16, "shaderFloat16");
        TryAddFeature(features, query, vkFeatures.shaderInt8, "shaderInt8");
        TryAddFeature(features, query, vkFeatures.descriptorIndexing, "descriptorIndexing");
        TryAddFeature(features, query, vkFeatures.shaderInputAttachmentArrayDynamicIndexing, "shaderInputAttachmentArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderUniformTexelBufferArrayDynamicIndexing, "shaderUniformTexelBufferArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageTexelBufferArrayDynamicIndexing, "shaderStorageTexelBufferArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderUniformBufferArrayNonUniformIndexing, "shaderUniformBufferArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderSampledImageArrayNonUniformIndexing, "shaderSampledImageArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageBufferArrayNonUniformIndexing, "shaderStorageBufferArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageArrayNonUniformIndexing, "shaderStorageImageArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderInputAttachmentArrayNonUniformIndexing, "shaderInputAttachmentArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderUniformTexelBufferArrayNonUniformIndexing, "shaderUniformTexelBufferArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageTexelBufferArrayNonUniformIndexing, "shaderStorageTexelBufferArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.descriptorBindingUniformBufferUpdateAfterBind, "descriptorBindingUniformBufferUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingSampledImageUpdateAfterBind, "descriptorBindingSampledImageUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingStorageImageUpdateAfterBind, "descriptorBindingStorageImageUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingStorageBufferUpdateAfterBind, "descriptorBindingStorageBufferUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingUniformTexelBufferUpdateAfterBind, "descriptorBindingUniformTexelBufferUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingStorageTexelBufferUpdateAfterBind, "descriptorBindingStorageTexelBufferUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingUpdateUnusedWhilePending, "descriptorBindingUpdateUnusedWhilePending");
        TryAddFeature(features, query, vkFeatures.descriptorBindingPartiallyBound, "descriptorBindingPartiallyBound");
        TryAddFeature(features, query, vkFeatures.descriptorBindingVariableDescriptorCount, "descriptorBindingVariableDescriptorCount");
        TryAddFeature(features, query, vkFeatures.runtimeDescriptorArray, "runtimeDescriptorArray");
        TryAddFeature(features, query, vkFeatures.samplerFilterMinmax, "samplerFilterMinmax");
        TryAddFeature(features, query, vkFeatures.scalarBlockLayout, "scalarBlockLayout");
        TryAddFeature(features, query, vkFeatures.imagelessFramebuffer, "imagelessFramebuffer");
        TryAddFeature(features, query, vkFeatures.uniformBufferStandardLayout, "uniformBufferStandardLayout");
        TryAddFeature(features, query, vkFeatures.shaderSubgroupExtendedTypes, "shaderSubgroupExtendedTypes");
        TryAddFeature(features, query, vkFeatures.separateDepthStencilLayouts, "separateDepthStencilLayouts");
        TryAddFeature(features, query, vkFeatures.hostQueryReset, "hostQueryReset");
        TryAddFeature(features, query, vkFeatures.timelineSemaphore, "timelineSemaphore");
        TryAddFeature(features, query, vkFeatures.bufferDeviceAddress, "bufferDeviceAddress");
        TryAddFeature(features, query, vkFeatures.bufferDeviceAddressCaptureReplay, "bufferDeviceAddressCaptureReplay");
        TryAddFeature(features, query, vkFeatures.bufferDeviceAddressMultiDevice, "bufferDeviceAddressMultiDevice");
        TryAddFeature(features, query, vkFeatures.vulkanMemoryModel, "vulkanMemoryModel");
        TryAddFeature(features, query, vkFeatures.vulkanMemoryModelDeviceScope, "vulkanMemoryModelDeviceScope");
        TryAddFeature(features, query, vkFeatures.vulkanMemoryModelAvailabilityVisibilityChains, "vulkanMemoryModelAvailabilityVisibilityChains");
        TryAddFeature(features, query, vkFeatures.shaderOutputViewportIndex, "shaderOutputViewportIndex");
        TryAddFeature(features, query, vkFeatures.shaderOutputLayer, "shaderOutputLayer");
        TryAddFeature(features, query, vkFeatures.subgroupBroadcastDynamicId, "subgroupBroadcastDynamicId");
    }
    
    static void AddVulkan13Features(
        const PhysicalDeviceFeatureQuery& query,
        std::set<const char*>& features,
        const vk::PhysicalDeviceVulkan13Features& vkFeatures)
    {
        TryAddFeature(features, query, vkFeatures.robustImageAccess, "robustImageAccess");
        TryAddFeature(features, query, vkFeatures.inlineUniformBlock, "inlineUniformBlock");
        TryAddFeature(features, query, vkFeatures.descriptorBindingInlineUniformBlockUpdateAfterBind, "descriptorBindingInlineUniformBlockUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.pipelineCreationCacheControl, "pipelineCreationCacheControl");
        TryAddFeature(features, query, vkFeatures.privateData, "privateData");
        TryAddFeature(features, query, vkFeatures.shaderDemoteToHelperInvocation, "shaderDemoteToHelperInvocation");
        TryAddFeature(features, query, vkFeatures.shaderTerminateInvocation, "shaderTerminateInvocation");
        TryAddFeature(features, query, vkFeatures.subgroupSizeControl, "subgroupSizeControl");
        TryAddFeature(features, query, vkFeatures.computeFullSubgroups, "computeFullSubgroups");
        TryAddFeature(features, query, vkFeatures.synchronization2, "synchronization2");
        TryAddFeature(features, query, vkFeatures.textureCompressionASTC_HDR, "textureCompressionASTC_HDR");
        TryAddFeature(features, query, vkFeatures.shaderZeroInitializeWorkgroupMemory, "shaderZeroInitializeWorkgroupMemory");
        TryAddFeature(features, query, vkFeatures.dynamicRendering, "dynamicRendering");
        TryAddFeature(features, query, vkFeatures.shaderIntegerDotProduct, "shaderIntegerDotProduct");
        TryAddFeature(features, query, vkFeatures.maintenance4, "maintenance4");
    }

    std::set<const char*> VulkanPhysicalDevice::QueryFeaturesInternal(const PhysicalDeviceFeatureQuery& query) const
    {
        std::set<const char*> features;
        const bool includeFeatures12 = HasFeatureSet(query.featureSets, "Vulkan12");
        const bool includeFeatures13 = HasFeatureSet(query.featureSets, "Vulkan13");
        const bool includeFeaturesExtendedDynamicState = HasFeatureSet(query.featureSets, "ExtendedDynamicState");

        if (query.includeDefaultFeatures)
            ExtractDefaultFeatures(features, query);

        if (!includeFeatures12 && !includeFeatures13 && !includeFeaturesExtendedDynamicState)
            return features;

        auto featureChain = _physicalDevice.getFeatures2<
            vk::PhysicalDeviceFeatures2,
            vk::PhysicalDeviceVulkan12Features,
            vk::PhysicalDeviceVulkan13Features,
            vk::PhysicalDeviceExtendedDynamicStateFeaturesEXT
        >();

        const auto& features12 = featureChain.get<vk::PhysicalDeviceVulkan12Features>();
        const auto& features13 = featureChain.get<vk::PhysicalDeviceVulkan13Features>();
        const auto& featuresExtendedDynamicState = featureChain.get<vk::PhysicalDeviceExtendedDynamicStateFeaturesEXT>();

        if (includeFeatures12) AddVulkan12Features(query, features, features12);
        if (includeFeatures13) AddVulkan13Features(query, features, features13);
        if (includeFeaturesExtendedDynamicState) TryAddFeature(features, query, featuresExtendedDynamicState.extendedDynamicState, "extendedDynamicState");
    
        // Bool32        (.+?)\s*?\= \{\}\;     -->     TryAddFeature(features, query, features13.$1, "$1");

        return features;
    }

    std::set<const char*> VulkanPhysicalDevice::GetFeatures() const
    {
        return QueryFeatures({});
    }

    PhysicalDeviceProperties VulkanPhysicalDevice::GetProperties() const
    {
        const auto vkProperties = _physicalDevice.getProperties();
        auto properties = PhysicalDeviceProperties();
        properties.deviceName = vkProperties.deviceName;
        properties.deviceId = vkProperties.deviceID;
        properties.vendorId = vkProperties.vendorID;
        switch (vkProperties.deviceType) {
        case vk::PhysicalDeviceType::eOther:
            properties.deviceType = Other;
            break;
        case vk::PhysicalDeviceType::eIntegratedGpu:
            properties.deviceType = IntegratedGPU;
            break;
        case vk::PhysicalDeviceType::eDiscreteGpu:
            properties.deviceType = DiscreteGPU;
            break;
        case vk::PhysicalDeviceType::eVirtualGpu:
            properties.deviceType = VirtualGPU;
            break;
        case vk::PhysicalDeviceType::eCpu:
            properties.deviceType = CPU;
            break;
        }

        properties.apiVersionMajor = VK_VERSION_MAJOR(vkProperties.apiVersion);
        properties.apiVersionMinor = VK_VERSION_MINOR(vkProperties.apiVersion);
        properties.apiVersionPatch = VK_VERSION_PATCH(vkProperties.apiVersion);

        properties.driverVersionMajor = VK_VERSION_MAJOR(vkProperties.driverVersion);
        properties.driverVersionMinor = VK_VERSION_MINOR(vkProperties.driverVersion);
        properties.driverVersionPatch = VK_VERSION_PATCH(vkProperties.driverVersion);

        properties.limits.maxImageDimension2D = vkProperties.limits.maxImageDimension2D;
        properties.limits.maxImageDimension3D = vkProperties.limits.maxImageDimension3D;
        properties.limits.maxImageDimensionCube = vkProperties.limits.maxImageDimensionCube;
        properties.limits.maxImageArrayLayers = vkProperties.limits.maxImageArrayLayers;
        properties.limits.maxTexelBufferElements = vkProperties.limits.maxTexelBufferElements;
        properties.limits.maxUniformBufferRange = vkProperties.limits.maxUniformBufferRange;
        properties.limits.maxStorageBufferRange = vkProperties.limits.maxStorageBufferRange;
        properties.limits.maxPushConstantsSize = vkProperties.limits.maxPushConstantsSize;
        properties.limits.maxMemoryAllocationCount = vkProperties.limits.maxMemoryAllocationCount;
        properties.limits.maxSamplerAllocationCount = vkProperties.limits.maxSamplerAllocationCount;
        properties.limits.bufferImageGranularity = vkProperties.limits.bufferImageGranularity;
        properties.limits.sparseAddressSpaceSize = vkProperties.limits.sparseAddressSpaceSize;
        properties.limits.maxBoundDescriptorSets = vkProperties.limits.maxBoundDescriptorSets;
        properties.limits.maxPerStageDescriptorSamplers = vkProperties.limits.maxPerStageDescriptorSamplers;
        properties.limits.maxPerStageDescriptorUniformBuffers = vkProperties.limits.maxPerStageDescriptorUniformBuffers;
        properties.limits.maxPerStageDescriptorStorageBuffers = vkProperties.limits.maxPerStageDescriptorStorageBuffers;
        properties.limits.maxPerStageDescriptorSampledImages = vkProperties.limits.maxPerStageDescriptorSampledImages;
        properties.limits.maxPerStageDescriptorStorageImages = vkProperties.limits.maxPerStageDescriptorStorageImages;
        properties.limits.maxPerStageDescriptorInputAttachments = vkProperties.limits.maxPerStageDescriptorInputAttachments;
        properties.limits.maxPerStageResources = vkProperties.limits.maxPerStageResources;
        properties.limits.maxDescriptorSetSamplers = vkProperties.limits.maxDescriptorSetSamplers;
        properties.limits.maxDescriptorSetUniformBuffers = vkProperties.limits.maxDescriptorSetUniformBuffers;
        properties.limits.maxDescriptorSetUniformBuffersDynamic = vkProperties.limits.maxDescriptorSetUniformBuffersDynamic;
        properties.limits.maxDescriptorSetStorageBuffers = vkProperties.limits.maxDescriptorSetStorageBuffers;
        properties.limits.maxDescriptorSetStorageBuffersDynamic = vkProperties.limits.maxDescriptorSetStorageBuffersDynamic;
        properties.limits.maxDescriptorSetSampledImages = vkProperties.limits.maxDescriptorSetSampledImages;
        properties.limits.maxDescriptorSetStorageImages = vkProperties.limits.maxDescriptorSetStorageImages;
        properties.limits.maxDescriptorSetInputAttachments = vkProperties.limits.maxDescriptorSetInputAttachments;
        properties.limits.maxVertexInputAttributes = vkProperties.limits.maxVertexInputAttributes;
        properties.limits.maxVertexInputBindings = vkProperties.limits.maxVertexInputBindings;
        properties.limits.maxVertexInputAttributeOffset = vkProperties.limits.maxVertexInputAttributeOffset;
        properties.limits.maxVertexInputBindingStride = vkProperties.limits.maxVertexInputBindingStride;
        properties.limits.maxVertexOutputComponents = vkProperties.limits.maxVertexOutputComponents;
        properties.limits.maxTessellationGenerationLevel = vkProperties.limits.maxTessellationGenerationLevel;
        properties.limits.maxTessellationPatchSize = vkProperties.limits.maxTessellationPatchSize;
        properties.limits.maxTessellationControlPerVertexInputComponents = vkProperties.limits.maxTessellationControlPerVertexInputComponents;
        properties.limits.maxTessellationControlPerVertexOutputComponents = vkProperties.limits.maxTessellationControlPerVertexOutputComponents;
        properties.limits.maxTessellationControlPerPatchOutputComponents = vkProperties.limits.maxTessellationControlPerPatchOutputComponents;
        properties.limits.maxTessellationControlTotalOutputComponents = vkProperties.limits.maxTessellationControlTotalOutputComponents;
        properties.limits.maxTessellationEvaluationInputComponents = vkProperties.limits.maxTessellationEvaluationInputComponents;
        properties.limits.maxTessellationEvaluationOutputComponents = vkProperties.limits.maxTessellationEvaluationOutputComponents;
        properties.limits.maxGeometryShaderInvocations = vkProperties.limits.maxGeometryShaderInvocations;

        if (vkProperties.sparseProperties.residencyAlignedMipSize) properties.sparseProperties.insert("residencyAlignedMipSize");
        if (vkProperties.sparseProperties.residencyNonResidentStrict) properties.sparseProperties.insert("residencyNonResidentStrict");
        if (vkProperties.sparseProperties.residencyStandard2DBlockShape) properties.sparseProperties.insert("residencyStandard2DBlockShape");
        if (vkProperties.sparseProperties.residencyStandard2DMultisampleBlockShape) properties.sparseProperties.insert("residencyStandard2DMultisampleBlockShape");
        if (vkProperties.sparseProperties.residencyStandard3DBlockShape) properties.sparseProperties.insert("residencyStandard3DBlockShape");
        return properties;
    }

    std::vector<QueueFamiliyProperties> VulkanPhysicalDevice::GetQueueFamilies() const
    {
        const auto queueFamilyProperties = _physicalDevice.getQueueFamilyProperties();
        std::vector<QueueFamiliyProperties> queueFamilies(queueFamilyProperties.size());
        for (auto i = 0; i < queueFamilyProperties.size(); i++)
        {
            const auto& properties = queueFamilyProperties[i];
            QueueFamiliyProperties queueFamily;
            queueFamily.familyIndex = i;
            queueFamily.queueCount = properties.queueCount;
            queueFamily.queueFlags = Converters::QueueFamilyFlagsConverter.ConvertMultiple(properties.queueFlags);
            queueFamilies[i] = queueFamily;
        }
        return queueFamilies;
    }

    std::vector<PhysicalDeviceExtensions> VulkanPhysicalDevice::GetExtensions() const
    {
        const auto vkExtensions = _physicalDevice.enumerateDeviceExtensionProperties();
        std::vector<PhysicalDeviceExtensions> extensions(vkExtensions.size());
        for (auto i = 0; i < vkExtensions.size(); i++)
        {
            const auto& extension = vkExtensions[i];
            PhysicalDeviceExtensions physicalDeviceExtension;
            physicalDeviceExtension.extensionName = extension.extensionName;
            physicalDeviceExtension.specVersionMajor = VK_VERSION_MAJOR(extension.specVersion);
            physicalDeviceExtension.specVersionMinor = VK_VERSION_MINOR(extension.specVersion);
            physicalDeviceExtension.specVersionPatch = VK_VERSION_PATCH(extension.specVersion);
            extensions[i] = physicalDeviceExtension;
        }
        return extensions;
    }
}
