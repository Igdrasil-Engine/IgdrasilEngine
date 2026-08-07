using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilEngine.Engine.Bifrost.Exceptions;
using Silk.NET.Core;
using Silk.NET.Vulkan;
using PhysicalDeviceProperties = IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice.PhysicalDeviceProperties;
using QueueFamilyDescription = IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice.QueueFamilyDescription;
using QueueFamilyProperties = IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice.QueueFamilyProperties;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

public class VulkanPhysicalDevice(VulkanInstance instance, PhysicalDevice pPhysicalDevice) : IPhysicalDevice
{
    private static readonly uint QueueGraphicsBit = (uint)QueueFlags.GraphicsBit;
    private static readonly uint QueueComputeBit = (uint)QueueFlags.ComputeBit;
    private static readonly uint QueueTransferBit = (uint)QueueFlags.TransferBit;
    private static readonly uint QueueSparseBindingBit = (uint)QueueFlags.SparseBindingBit;

    public PhysicalDeviceProperties DeviceProperties
    {
        get
        {
            unsafe
            {
                instance.Vulkan.GetPhysicalDeviceProperties(pPhysicalDevice, out var properties);
                return new PhysicalDeviceProperties(
                    (Version32)properties.ApiVersion,
                    new string((sbyte*)properties.DeviceName),
                    properties.DeviceType switch
                    {
                        PhysicalDeviceType.Other => DeviceType.Other,
                        PhysicalDeviceType.IntegratedGpu => DeviceType.IntegratedGpu,
                        PhysicalDeviceType.DiscreteGpu => DeviceType.DiscreteGpu,
                        PhysicalDeviceType.VirtualGpu => DeviceType.VirtualGpu,
                        PhysicalDeviceType.Cpu => DeviceType.Cpu,
                        _ => throw new ArgumentOutOfRangeException()
                    },
                    new Dictionary<string, ulong>
                    {
                        { "maxImageDimension2D", properties.Limits.MaxImageDimension2D },
                        { "maxImageDimension3D", properties.Limits.MaxImageDimension3D },
                        { "maxImageDimensionCube", properties.Limits.MaxImageDimensionCube },
                        { "maxImageArrayLayers", properties.Limits.MaxImageArrayLayers },
                        { "maxTexelBufferElements", properties.Limits.MaxTexelBufferElements },
                        { "maxUniformBufferRange", properties.Limits.MaxUniformBufferRange },
                        { "maxStorageBufferRange", properties.Limits.MaxStorageBufferRange },
                        { "maxPushConstantsSize", properties.Limits.MaxPushConstantsSize },
                        { "maxMemoryAllocationCount", properties.Limits.MaxMemoryAllocationCount },
                        { "maxSamplerAllocationCount", properties.Limits.MaxSamplerAllocationCount },
                        { "bufferImageGranularity", properties.Limits.BufferImageGranularity },
                        { "sparseAddressSpaceSize", properties.Limits.SparseAddressSpaceSize },
                        { "maxBoundDescriptorSets", properties.Limits.MaxBoundDescriptorSets },
                        { "maxPerStageDescriptorSamplers", properties.Limits.MaxPerStageDescriptorSamplers },
                        { "maxPerStageDescriptorUniformBuffers", properties.Limits.MaxPerStageDescriptorUniformBuffers },
                        { "maxPerStageDescriptorStorageBuffers", properties.Limits.MaxPerStageDescriptorStorageBuffers },
                        { "maxPerStageDescriptorSampledImages", properties.Limits.MaxPerStageDescriptorSampledImages },
                        { "maxPerStageDescriptorStorageImages", properties.Limits.MaxPerStageDescriptorStorageImages },
                        { "maxPerStageDescriptorInputAttachments", properties.Limits.MaxPerStageDescriptorInputAttachments },
                        { "maxPerStageResources", properties.Limits.MaxPerStageResources },
                        { "maxDescriptorSetSamplers", properties.Limits.MaxDescriptorSetSamplers },
                        { "maxDescriptorSetUniformBuffers", properties.Limits.MaxDescriptorSetUniformBuffers },
                        { "maxDescriptorSetUniformBuffersDynamic", properties.Limits.MaxDescriptorSetUniformBuffersDynamic },
                        { "maxDescriptorSetStorageBuffers", properties.Limits.MaxDescriptorSetStorageBuffers },
                        { "maxDescriptorSetStorageBuffersDynamic", properties.Limits.MaxDescriptorSetStorageBuffersDynamic },
                        { "maxDescriptorSetSampledImages", properties.Limits.MaxDescriptorSetSampledImages },
                        { "maxDescriptorSetStorageImages", properties.Limits.MaxDescriptorSetStorageImages },
                        { "maxDescriptorSetInputAttachments", properties.Limits.MaxDescriptorSetInputAttachments },
                        { "maxVertexInputAttributes", properties.Limits.MaxVertexInputAttributes },
                        { "maxVertexInputBindings", properties.Limits.MaxVertexInputBindings },
                        { "maxVertexInputAttributeOffset", properties.Limits.MaxVertexInputAttributeOffset },
                        { "maxVertexInputBindingStride", properties.Limits.MaxVertexInputBindingStride },
                        { "maxVertexOutputComponents", properties.Limits.MaxVertexOutputComponents },
                        { "maxTessellationGenerationLevel", properties.Limits.MaxTessellationGenerationLevel },
                        { "maxTessellationPatchSize", properties.Limits.MaxTessellationPatchSize },
                        { "maxTessellationControlPerVertexInputComponents", properties.Limits.MaxTessellationControlPerVertexInputComponents },
                        { "maxTessellationControlPerVertexOutputComponents", properties.Limits.MaxTessellationControlPerVertexOutputComponents },
                        { "maxTessellationControlPerPatchOutputComponents", properties.Limits.MaxTessellationControlPerPatchOutputComponents },
                        { "maxTessellationControlTotalOutputComponents", properties.Limits.MaxTessellationControlTotalOutputComponents },
                        { "maxTessellationEvaluationInputComponents", properties.Limits.MaxTessellationEvaluationInputComponents },
                        { "maxTessellationEvaluationOutputComponents", properties.Limits.MaxTessellationEvaluationOutputComponents },
                        { "maxGeometryShaderInvocations", properties.Limits.MaxGeometryShaderInvocations }
                    },
                    new Dictionary<string, object>()
                );
            }
        }
    }

    public IEnumerable<string> DeviceFeatures
    {
        get
        {
            instance.Vulkan.GetPhysicalDeviceFeatures(pPhysicalDevice, out var features);
            var featuresSet = new HashSet<string>();
            if (features.RobustBufferAccess) featuresSet.Add("robustBufferAccess");
            if (features.FullDrawIndexUint32) featuresSet.Add("fullDrawIndexUint32");
            if (features.ImageCubeArray) featuresSet.Add("imageCubeArray");
            if (features.IndependentBlend) featuresSet.Add("independentBlend");
            if (features.GeometryShader) featuresSet.Add("geometryShader");
            if (features.TessellationShader) featuresSet.Add("tessellationShader");
            if (features.SampleRateShading) featuresSet.Add("sampleRateShading");
            if (features.DualSrcBlend) featuresSet.Add("dualSrcBlend");
            if (features.LogicOp) featuresSet.Add("logicOp");
            if (features.MultiDrawIndirect) featuresSet.Add("multiDrawIndirect");
            if (features.DrawIndirectFirstInstance) featuresSet.Add("drawIndirectFirstInstance");
            if (features.DepthClamp) featuresSet.Add("depthClamp");
            if (features.DepthBiasClamp) featuresSet.Add("depthBiasClamp");
            if (features.FillModeNonSolid) featuresSet.Add("fillModeNonSolid");
            if (features.DepthBounds) featuresSet.Add("depthBounds");
            if (features.WideLines) featuresSet.Add("wideLines");
            if (features.LargePoints) featuresSet.Add("largePoints");
            if (features.AlphaToOne) featuresSet.Add("alphaToOne");
            if (features.MultiViewport) featuresSet.Add("multiViewport");
            if (features.SamplerAnisotropy) featuresSet.Add("samplerAnisotropy");
            if (features.TextureCompressionEtc2) featuresSet.Add("textureCompressionEtc2");
            if (features.TextureCompressionAstcLdr) featuresSet.Add("textureCompressionAstcLdr");
            if (features.TextureCompressionBC) featuresSet.Add("textureCompressionBC");
            if (features.OcclusionQueryPrecise) featuresSet.Add("occlusionQueryPrecise");
            if (features.PipelineStatisticsQuery) featuresSet.Add("pipelineStatisticsQuery");
            if (features.VertexPipelineStoresAndAtomics) featuresSet.Add("vertexPipelineStoresAndAtomics");
            if (features.FragmentStoresAndAtomics) featuresSet.Add("fragmentStoresAndAtomics");
            if (features.ShaderTessellationAndGeometryPointSize) featuresSet.Add("shaderTessellationAndGeometryPointSize");
            if (features.ShaderImageGatherExtended) featuresSet.Add("shaderImageGatherExtended");
            if (features.ShaderStorageImageExtendedFormats) featuresSet.Add("shaderStorageImageExtendedFormats");
            if (features.ShaderStorageImageMultisample) featuresSet.Add("shaderStorageImageMultisample");
            if (features.ShaderStorageImageReadWithoutFormat) featuresSet.Add("shaderStorageImageReadWithoutFormat");
            if (features.ShaderStorageImageWriteWithoutFormat) featuresSet.Add("shaderStorageImageWriteWithoutFormat");
            if (features.ShaderUniformBufferArrayDynamicIndexing) featuresSet.Add("shaderUniformBufferArrayDynamicIndexing");
            if (features.ShaderSampledImageArrayDynamicIndexing) featuresSet.Add("shaderSampledImageArrayDynamicIndexing");
            if (features.ShaderStorageBufferArrayDynamicIndexing) featuresSet.Add("shaderStorageBufferArrayDynamicIndexing");
            if (features.ShaderStorageImageArrayDynamicIndexing) featuresSet.Add("shaderStorageImageArrayDynamicIndexing");
            if (features.ShaderClipDistance) featuresSet.Add("shaderClipDistance");
            if (features.ShaderCullDistance) featuresSet.Add("shaderCullDistance");
            if (features.ShaderFloat64) featuresSet.Add("shaderFloat64");
            if (features.ShaderInt64) featuresSet.Add("shaderInt64");
            if (features.ShaderInt16) featuresSet.Add("shaderInt16");
            if (features.ShaderResourceResidency) featuresSet.Add("shaderResourceResidency");
            if (features.ShaderResourceMinLod) featuresSet.Add("shaderResourceMinLod");
            if (features.SparseBinding) featuresSet.Add("sparseBinding");
            if (features.SparseResidencyBuffer) featuresSet.Add("sparseResidencyBuffer");
            if (features.SparseResidencyImage2D) featuresSet.Add("sparseResidencyImage2D");
            if (features.SparseResidencyImage3D) featuresSet.Add("sparseResidencyImage3D");
            if (features.SparseResidency2Samples) featuresSet.Add("sparseResidency2Samples");
            if (features.SparseResidency4Samples) featuresSet.Add("sparseResidency4Samples");
            if (features.SparseResidency8Samples) featuresSet.Add("sparseResidency8Samples");
            if (features.SparseResidency16Samples) featuresSet.Add("sparseResidency16Samples");
            if (features.SparseResidencyAliased) featuresSet.Add("sparseResidencyAliased");
            if (features.VariableMultisampleRate) featuresSet.Add("variableMultisampleRate");
            if (features.InheritedQueries) featuresSet.Add("inheritedQueries");
            return featuresSet;
        }
    }

    public QueueFamilyProperties QueueFamilyProperties
    {
        get
        {
            unsafe
            {
                uint queueFamilyPropertiesCount = 0;
                instance.Vulkan.GetPhysicalDeviceQueueFamilyProperties(
                    pPhysicalDevice, ref queueFamilyPropertiesCount, null
                );
                if (queueFamilyPropertiesCount == 0) return new QueueFamilyProperties([]);

                var queueFamilies = new Silk.NET.Vulkan.QueueFamilyProperties[queueFamilyPropertiesCount];
                fixed (Silk.NET.Vulkan.QueueFamilyProperties* queueFamilyPropertiesPtr = queueFamilies) 
                    instance.Vulkan.GetPhysicalDeviceQueueFamilyProperties(
                        pPhysicalDevice, ref queueFamilyPropertiesCount, queueFamilyPropertiesPtr
                    );

                var descriptions = new QueueFamilyDescription[queueFamilyPropertiesCount];
                for (var i = 0; i < queueFamilyPropertiesCount; i++)
                {
                    var family = queueFamilies[i];
                    var flags = (uint)family.QueueFlags;
                    descriptions[i] = new QueueFamilyDescription(
                        index: (uint)i,
                        queueCount: family.QueueCount,
                        timestampValidBits: family.TimestampValidBits,
                        flags: flags,
                        supportsGraphics: (flags & QueueGraphicsBit) != 0,
                        supportsCompute: (flags & QueueComputeBit) != 0,
                        supportsTransfer: (flags & QueueTransferBit) != 0,
                        supportsSparseBinding: (flags & QueueSparseBindingBit) != 0,
                        supportsPresentation: ResolvePresentSupport((uint)i));
                }

                return new QueueFamilyProperties(descriptions);
            }
        }
    }

    public IEnumerable<VersionedData<string>> GetDeviceExtensionProperties(string? layerName = null)
    {
        unsafe
        {
            uint extensionCount = 0;
            var code = instance.Vulkan.EnumerateDeviceExtensionProperties(pPhysicalDevice, layerName, ref extensionCount, null);
            if (code != Result.Success)
                throw new BifrostBackendException(instance.Backend, "Failed to enumerate device extensions. Error code: " + code);
            if (extensionCount == 0)
                return [];

            var extensions = new ExtensionProperties[extensionCount];
            fixed (ExtensionProperties* extensionsPtr = extensions)
            {
                code = instance.Vulkan.EnumerateDeviceExtensionProperties(pPhysicalDevice, layerName, ref extensionCount, extensionsPtr);
                if (code != Result.Success)
                    throw new BifrostBackendException(instance.Backend, "Failed to read device extensions. Error code: " + code);
            }

            var extensionsSet = new HashSet<VersionedData<string>>();
            for (var i = 0; i < extensionCount; i++)
            {
                var extension = extensions[i];
                extensionsSet.Add(
                    new VersionedData<string>(
                        new string((sbyte*)extension.ExtensionName),
                        (Version32)extension.SpecVersion
                    )
                );
            }

            return extensionsSet;
        }
    }

    public IEnumerable<VersionedData<(string name, string description, Version implementationVersion)>> DeviceLayerProperties
    {
        get
        {
            unsafe
            {
                uint propertyCount = 0;
                var code = instance.Vulkan.EnumerateDeviceLayerProperties(pPhysicalDevice, ref propertyCount, null);
                if (code != Result.Success)
                    throw new BifrostBackendException(instance.Backend, "Failed to enumerate device layers. Error code: " + code);
                if (propertyCount == 0)
                    return [];

                var layerProperties = new LayerProperties[propertyCount];
                fixed (LayerProperties* layerPropertiesPtr = layerProperties)
                {
                    code = instance.Vulkan.EnumerateDeviceLayerProperties(pPhysicalDevice, ref propertyCount, layerPropertiesPtr);
                    if (code != Result.Success)
                        throw new BifrostBackendException(instance.Backend, "Failed to read device layers. Error code: " + code);
                }

                var extensionsSet = new HashSet<VersionedData<(string name, string description, Version implementationVersion)>>();
                for (var i = 0; i < propertyCount; i++)
                {
                    var property = layerProperties[i];
                    extensionsSet.Add(
                        new VersionedData<(string name, string description, Version implementationVersion)>(
                            (
                                new string((sbyte*)property.LayerName),
                                new string((sbyte*)property.Description),
                                (Version32)property.ImplementationVersion
                            ),
                            (Version32)property.SpecVersion
                        )
                    );
                }

                return extensionsSet;
            }
        }
    }

    private bool ResolvePresentSupport(uint queueFamilyIndex)
    {
        if (instance.KhrSurface == null || instance.Backend.Surface is not { } surface)
            return false;

        var result = instance.KhrSurface.GetPhysicalDeviceSurfaceSupport(pPhysicalDevice, queueFamilyIndex, surface, out var isSupported);
        return result == Result.Success && isSupported;
    }
}
