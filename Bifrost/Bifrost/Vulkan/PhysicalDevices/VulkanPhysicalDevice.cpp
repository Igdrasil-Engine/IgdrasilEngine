#include "VulkanPhysicalDevice.h"

VulkanPhysicalDevice::VulkanPhysicalDevice(const vk::raii::PhysicalDevice& physicalDevice) : 
_physicalDevice(physicalDevice)
{
}

VulkanPhysicalDevice::~VulkanPhysicalDevice() = default;

LogicalDevice VulkanPhysicalDevice::CreateLogicalDevice(const char* name) const
{
    return PhysicalDevice::CreateLogicalDevice(name);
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
    const auto features = GetFeatures();

    return features.find(featureName) != features.end();
}

void VulkanPhysicalDevice::ExtractDefaultFeatures(std::set<const char*> features) const
{
    const auto vkFeatures = _physicalDevice.getFeatures();
    if (vkFeatures.robustBufferAccess) features.insert("robustBufferAccess");
    if (vkFeatures.fullDrawIndexUint32) features.insert("fullDrawIndexUint32");
    if (vkFeatures.imageCubeArray) features.insert("imageCubeArray");
    if (vkFeatures.independentBlend) features.insert("independentBlend");
    if (vkFeatures.geometryShader) features.insert("geometryShader");
    if (vkFeatures.tessellationShader) features.insert("tessellationShader");
    if (vkFeatures.sampleRateShading) features.insert("sampleRateShading");
    if (vkFeatures.dualSrcBlend) features.insert("dualSrcBlend");
    if (vkFeatures.logicOp) features.insert("logicOp");
    if (vkFeatures.multiDrawIndirect) features.insert("multiDrawIndirect");
    if (vkFeatures.drawIndirectFirstInstance) features.insert("drawIndirectFirstInstance");
    if (vkFeatures.depthClamp) features.insert("depthClamp");
    if (vkFeatures.depthBiasClamp) features.insert("depthBiasClamp");
    if (vkFeatures.fillModeNonSolid) features.insert("fillModeNonSolid");
    if (vkFeatures.depthBounds) features.insert("depthBounds");
    if (vkFeatures.wideLines) features.insert("wideLines");
    if (vkFeatures.largePoints) features.insert("largePoints");
    if (vkFeatures.alphaToOne) features.insert("alphaToOne");
    if (vkFeatures.multiViewport) features.insert("multiViewport");
    if (vkFeatures.samplerAnisotropy) features.insert("samplerAnisotropy");
    if (vkFeatures.textureCompressionETC2) features.insert("textureCompressionETC2");
    if (vkFeatures.textureCompressionASTC_LDR) features.insert("textureCompressionASTC_LDR");
    if (vkFeatures.textureCompressionBC) features.insert("textureCompressionBC");
    if (vkFeatures.occlusionQueryPrecise) features.insert("occlusionQueryPrecise");
    if (vkFeatures.pipelineStatisticsQuery) features.insert("pipelineStatisticsQuery");
    if (vkFeatures.vertexPipelineStoresAndAtomics) features.insert("vertexPipelineStoresAndAtomics");
    if (vkFeatures.fragmentStoresAndAtomics) features.insert("fragmentStoresAndAtomics");
    if (vkFeatures.shaderTessellationAndGeometryPointSize) features.insert("shaderTessellationAndGeometryPointSize");
    if (vkFeatures.shaderImageGatherExtended) features.insert("shaderImageGatherExtended");
    if (vkFeatures.shaderStorageImageExtendedFormats) features.insert("shaderStorageImageExtendedFormats");
    if (vkFeatures.shaderStorageImageMultisample) features.insert("shaderStorageImageMultisample");
    if (vkFeatures.shaderStorageImageReadWithoutFormat) features.insert("shaderStorageImageReadWithoutFormat");
    if (vkFeatures.shaderStorageImageWriteWithoutFormat) features.insert("shaderStorageImageWriteWithoutFormat");
    if (vkFeatures.shaderUniformBufferArrayDynamicIndexing) features.insert("shaderUniformBufferArrayDynamicIndexing");
    if (vkFeatures.shaderSampledImageArrayDynamicIndexing) features.insert("shaderSampledImageArrayDynamicIndexing");
    if (vkFeatures.shaderStorageBufferArrayDynamicIndexing) features.insert("shaderStorageBufferArrayDynamicIndexing");
    if (vkFeatures.shaderStorageImageArrayDynamicIndexing) features.insert("shaderStorageImageArrayDynamicIndexing");
    if (vkFeatures.shaderClipDistance) features.insert("shaderClipDistance");
    if (vkFeatures.shaderCullDistance) features.insert("shaderCullDistance");
    if (vkFeatures.shaderFloat64) features.insert("shaderFloat64");
    if (vkFeatures.shaderInt64) features.insert("shaderInt64");
    if (vkFeatures.shaderInt16) features.insert("shaderInt16");
    if (vkFeatures.shaderResourceResidency) features.insert("shaderResourceResidency");
    if (vkFeatures.shaderResourceMinLod) features.insert("shaderResourceMinLod");
    if (vkFeatures.sparseBinding) features.insert("sparseBinding");
    if (vkFeatures.sparseResidencyBuffer) features.insert("sparseResidencyBuffer");
    if (vkFeatures.sparseResidencyImage2D) features.insert("sparseResidencyImage2D");
    if (vkFeatures.sparseResidencyImage3D) features.insert("sparseResidencyImage3D");
    if (vkFeatures.sparseResidency2Samples) features.insert("sparseResidency2Samples");
    if (vkFeatures.sparseResidency4Samples) features.insert("sparseResidency4Samples");
    if (vkFeatures.sparseResidency8Samples) features.insert("sparseResidency8Samples");
    if (vkFeatures.sparseResidency16Samples) features.insert("sparseResidency16Samples");
    if (vkFeatures.sparseResidencyAliased) features.insert("sparseResidencyAliased");
    if (vkFeatures.variableMultisampleRate) features.insert("variableMultisampleRate");
    if (vkFeatures.inheritedQueries) features.insert("inheritedQueries");
}

std::set<const char*> VulkanPhysicalDevice::GetFeatures() const
{
    std::set<const char*> features;
    ExtractDefaultFeatures(features);
    return features;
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
    for (int i = 0; i < queueFamilyProperties.size(); i++)
    {
        const auto& properties = queueFamilyProperties[i];
        QueueFamiliyProperties queueFamily;
        queueFamily.queueCount = properties.queueCount;
        queueFamily.queueFlags = static_cast<QueueFamilyFlags>(0);
        
         if ((properties.queueFlags & vk::QueueFlagBits::eGraphics) == vk::QueueFlagBits::eGraphics)queueFamily.queueFlags |= Graphics;
         if ((properties.queueFlags & vk::QueueFlagBits::eCompute) == vk::QueueFlagBits::eCompute)queueFamily.queueFlags |= Compute;
         if ((properties.queueFlags & vk::QueueFlagBits::eTransfer) == vk::QueueFlagBits::eTransfer)queueFamily.queueFlags |= Transfer;
         if ((properties.queueFlags & vk::QueueFlagBits::eSparseBinding) == vk::QueueFlagBits::eSparseBinding)queueFamily.queueFlags |= SparseBinding;
         if ((properties.queueFlags & vk::QueueFlagBits::eProtected) == vk::QueueFlagBits::eProtected)queueFamily.queueFlags |= Protected;
         if ((properties.queueFlags & vk::QueueFlagBits::eVideoDecodeKHR) == vk::QueueFlagBits::eVideoDecodeKHR)queueFamily.queueFlags |= VideoDecode;
         if ((properties.queueFlags & vk::QueueFlagBits::eVideoDecodeKHR) == vk::QueueFlagBits::eVideoDecodeKHR)queueFamily.queueFlags |= VideoEncode;
         if ((properties.queueFlags & vk::QueueFlagBits::eOpticalFlowNV) == vk::QueueFlagBits::eOpticalFlowNV)queueFamily.queueFlags |= OpticalFlow;
         if ((properties.queueFlags & vk::QueueFlagBits::eDataGraphARM) == vk::QueueFlagBits::eDataGraphARM)queueFamily.queueFlags |= DataGraph;

        queueFamilies[i] = queueFamily;
    }
    return queueFamilies;
}

std::vector<PhysicalDeviceExtensions> VulkanPhysicalDevice::GetExtensions() const
{
    const auto vkExtensions = _physicalDevice.enumerateDeviceExtensionProperties();
    std::vector<PhysicalDeviceExtensions> extensions(vkExtensions.size());
    for (int i = 0; i < vkExtensions.size(); i++)
    {
        const auto& extension = vkExtensions[i];
        PhysicalDeviceExtensions physicalDeviceExtension;
        physicalDeviceExtension.extensionName = extension.extensionName;
        physicalDeviceExtension.specVersionMajor = VK_VERSION_MAJOR(extension.specVersion);
        physicalDeviceExtension.specVersionMinor = VK_VERSION_MINOR(extension.specVersion);
        physicalDeviceExtension.specVersionPatch = VK_VERSION_PATCH(extension.specVersion);
        extensions[i] = physicalDeviceExtension;
    }
    return PhysicalDevice::GetExtensions();
}

