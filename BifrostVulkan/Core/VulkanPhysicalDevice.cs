using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilEngine.Engine.Bifrost.Exceptions;
using Silk.NET.Core;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Bifrost.Core.GraphicsQueue;
using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using PhysicalDeviceProperties = IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice.PhysicalDeviceProperties;
using QueueFamilyDescription = IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice.QueueFamilyDescription;
using QueueFamilyProperties = IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice.QueueFamilyProperties;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

public class VulkanPhysicalDevice : IPhysicalDevice
{
    private readonly VulkanInstance _instance;
    private readonly PhysicalDevice _pPhysicalDevice;
    internal PhysicalDevice PhysicalDeviceHandle => _pPhysicalDevice;

    internal VulkanPhysicalDevice(VulkanInstance instance, PhysicalDevice pPhysicalDevice)
    {
        _instance = instance;
        _pPhysicalDevice = pPhysicalDevice;
    }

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
                _instance.Vulkan.GetPhysicalDeviceProperties(_pPhysicalDevice, out var properties);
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
            _instance.Vulkan.GetPhysicalDeviceFeatures(_pPhysicalDevice, out var features);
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
                _instance.Vulkan.GetPhysicalDeviceQueueFamilyProperties(
                    _pPhysicalDevice, ref queueFamilyPropertiesCount, null
                );
                if (queueFamilyPropertiesCount == 0) return new QueueFamilyProperties([]);

                var queueFamilies = new Silk.NET.Vulkan.QueueFamilyProperties[queueFamilyPropertiesCount];
                fixed (Silk.NET.Vulkan.QueueFamilyProperties* queueFamilyPropertiesPtr = queueFamilies) 
                    _instance.Vulkan.GetPhysicalDeviceQueueFamilyProperties(
                        _pPhysicalDevice, ref queueFamilyPropertiesCount, queueFamilyPropertiesPtr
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
            var code = _instance.Vulkan.EnumerateDeviceExtensionProperties(_pPhysicalDevice, layerName, ref extensionCount, null);
            if (code != Result.Success)
                throw new BifrostBackendException(_instance.Backend, "Failed to enumerate device extensions. Error code: " + code);
            if (extensionCount == 0)
                return [];

            var extensions = new ExtensionProperties[extensionCount];
            fixed (ExtensionProperties* extensionsPtr = extensions)
            {
                code = _instance.Vulkan.EnumerateDeviceExtensionProperties(_pPhysicalDevice, layerName, ref extensionCount, extensionsPtr);
                if (code != Result.Success)
                    throw new BifrostBackendException(_instance.Backend, "Failed to read device extensions. Error code: " + code);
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
                var code = _instance.Vulkan.EnumerateDeviceLayerProperties(_pPhysicalDevice, ref propertyCount, null);
                if (code != Result.Success)
                    throw new BifrostBackendException(_instance.Backend, "Failed to enumerate device layers. Error code: " + code);
                if (propertyCount == 0)
                    return [];

                var layerProperties = new LayerProperties[propertyCount];
                fixed (LayerProperties* layerPropertiesPtr = layerProperties)
                {
                    code = _instance.Vulkan.EnumerateDeviceLayerProperties(_pPhysicalDevice, ref propertyCount, layerPropertiesPtr);
                    if (code != Result.Success)
                        throw new BifrostBackendException(_instance.Backend, "Failed to read device layers. Error code: " + code);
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

    /// <summary>
    /// Creates a logical device using backend-agnostic create options.
    /// </summary>
    /// <param name="options">Logical device creation options.</param>
    /// <returns>A created logical device wrapper.</returns>
    public unsafe ILogicalDevice CreateLogicalDevice(LogicalDeviceCreateOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var queueRequests = NormalizeQueueRequests(options);
        var queueCreateInfos = new DeviceQueueCreateInfo[queueRequests.Count];
        var pinnedPriorityHandles = new List<GCHandle>(queueRequests.Count);
        byte** extensionNamesPtr = null;
        var allocatedExtensionStrings = new nint[options.Extensions.Count];

        try
        {
            for (var i = 0; i < queueRequests.Count; i++)
            {
                var queueRequest = queueRequests[i];
                if (queueRequest.Priorities.Count == 0)
                    throw new BifrostBackendException(_instance.Backend, $"Queue family {queueRequest.FamilyIndex} requires at least one priority.");

                var priorities = queueRequest.Priorities.ToArray();
                for (var priorityIndex = 0; priorityIndex < priorities.Length; priorityIndex++)
                {
                    if (priorities[priorityIndex] < 0f || priorities[priorityIndex] > 1f)
                    {
                        throw new BifrostBackendException(
                            _instance.Backend,
                            $"Queue priority must be in range [0, 1]. Family: {queueRequest.FamilyIndex}, index: {priorityIndex}.");
                    }
                }

                var priorityHandle = GCHandle.Alloc(priorities, GCHandleType.Pinned);
                pinnedPriorityHandles.Add(priorityHandle);
                queueCreateInfos[i] = new DeviceQueueCreateInfo
                {
                    SType = StructureType.DeviceQueueCreateInfo,
                    QueueFamilyIndex = queueRequest.FamilyIndex,
                    QueueCount = (uint)priorities.Length,
                    PQueuePriorities = (float*)priorityHandle.AddrOfPinnedObject()
                };
            }

            if (options.Extensions.Count > 0)
            {
                extensionNamesPtr = (byte**)SilkMarshal.Allocate(sizeof(byte*) * options.Extensions.Count);
                for (var i = 0; i < options.Extensions.Count; i++)
                {
                    var extensionName = options.Extensions[i];
                    if (string.IsNullOrWhiteSpace(extensionName))
                        throw new BifrostBackendException(_instance.Backend, "Device extension name cannot be empty.");

                    allocatedExtensionStrings[i] = SilkMarshal.StringToMemory(extensionName);
                    extensionNamesPtr[i] = (byte*)allocatedExtensionStrings[i];
                }
            }

            DeviceCreateInfo
                .Chain(out var createInfo)
                .AddNext(out PhysicalDeviceFeatures2 features2)
                .AddNext(out PhysicalDeviceVulkan12Features features12)
                .AddNext(out PhysicalDeviceVulkan13Features features13);

            ApplyFeatureRequirements(options.Features, ref features2, ref features12, ref features13);

            fixed (DeviceQueueCreateInfo* queueCreateInfosPtr = queueCreateInfos)
            {
                createInfo.QueueCreateInfoCount = (uint)queueCreateInfos.Length;
                createInfo.PQueueCreateInfos = queueCreateInfosPtr;
                createInfo.EnabledExtensionCount = (uint)options.Extensions.Count;
                createInfo.PpEnabledExtensionNames = extensionNamesPtr;

                var result = _instance.Vulkan.CreateDevice(_pPhysicalDevice, &createInfo, null, out var device);
                return result != Result.Success
                    ? throw new BifrostBackendException(_instance.Backend, "Failed to create logical device. Error code: " + result)
                    : new VulkanLogicalDevice(_instance, device, queueRequests);
            }
        }
        finally
        {
            foreach (var handle in pinnedPriorityHandles.Where(handle => handle.IsAllocated))
                handle.Free();

            foreach (var t in allocatedExtensionStrings)
                if (t != 0) SilkMarshal.Free(t);
            

            if (extensionNamesPtr != null)
                SilkMarshal.Free((nint)extensionNamesPtr);
        }
    }

    private static void ApplyFeatureRequirements(
        LogicalDeviceFeatureRequirements requirements,
        ref PhysicalDeviceFeatures2 features2,
        ref PhysicalDeviceVulkan12Features features12,
        ref PhysicalDeviceVulkan13Features features13)
    {
        ArgumentNullException.ThrowIfNull(requirements);

        features2.Features.SamplerAnisotropy = requirements.SamplerAnisotropy;
        features2.Features.FillModeNonSolid = requirements.FillModeNonSolid;
        features2.Features.WideLines = requirements.WideLines;

        features12.BufferDeviceAddress = requirements.BufferDeviceAddress;

        features13.Synchronization2 = requirements.Synchronization2;
        features13.DynamicRendering = requirements.DynamicRendering;
    }

    private bool ResolvePresentSupport(uint queueFamilyIndex)
    {
        if (_instance.KhrSurface == null || _instance.Backend.Surface is not { } surface)
            return false;

        var result = _instance.KhrSurface.GetPhysicalDeviceSurfaceSupport(_pPhysicalDevice, queueFamilyIndex, surface, out var isSupported);
        return result == Result.Success && isSupported;
    }

    private IReadOnlyList<LogicalDeviceQueueRequest> NormalizeQueueRequests(LogicalDeviceCreateOptions options)
    {
        if (options.Queues.Count == 0)
        {
            var defaultFamily = ResolveDefaultQueueFamily();
            if (defaultFamily == null)
                throw new BifrostBackendException(_instance.Backend, "No queue families are available for logical device creation.");

            return
            [
                new LogicalDeviceQueueRequest
                {
                    FamilyIndex = defaultFamily.Index,
                    Priorities = [1.0f],
                    Roles = BuildQueueRoles(defaultFamily)
                }
            ];
        }

        var duplicateFamilies = options.Queues
            .GroupBy(static queue => queue.FamilyIndex)
            .Where(static group => group.Count() > 1)
            .Select(static group => group.Key)
            .ToArray();
        if (duplicateFamilies.Length > 0)
        {
            throw new BifrostBackendException(
                _instance.Backend,
                $"Duplicate queue family requests are not supported: {string.Join(", ", duplicateFamilies)}.");
        }

        foreach (var queue in options.Queues)
        {
            var family = QueueFamilyProperties.Families.FirstOrDefault(x => x.Index == queue.FamilyIndex);
            if (family == null)
                throw new BifrostBackendException(_instance.Backend, $"Queue family {queue.FamilyIndex} does not exist on the selected physical device.");

            if (queue.Priorities.Count > family.QueueCount)
            {
                throw new BifrostBackendException(
                    _instance.Backend,
                    $"Queue family {queue.FamilyIndex} exposes only {family.QueueCount} queues, but {queue.Priorities.Count} priorities were requested.");
            }
        }

        return options.Queues
            .Select(queue =>
            {
                var family = QueueFamilyProperties.Families.First(x => x.Index == queue.FamilyIndex);
                return new LogicalDeviceQueueRequest
                {
                    FamilyIndex = queue.FamilyIndex,
                    Priorities = queue.Priorities,
                    Roles = queue.Roles == GraphicsQueueRoles.None ? BuildQueueRoles(family) : queue.Roles
                };
            })
            .ToArray();
    }

    private QueueFamilyDescription? ResolveDefaultQueueFamily()
    {
        if (_instance.Backend.Surface != null)
        {
            var graphicsPresentFamily = QueueFamilyProperties.FirstGraphicsPresentFamily;
            if (graphicsPresentFamily != null)
                return graphicsPresentFamily;

            throw new BifrostBackendException(
                _instance.Backend,
                "No queue family supports both graphics and presentation for the current Vulkan surface.");
        }

        return QueueFamilyProperties.FirstGraphicsFamily ?? QueueFamilyProperties.Families.FirstOrDefault();
    }

    private static GraphicsQueueRoles BuildQueueRoles(QueueFamilyDescription family)
    {
        var roles = GraphicsQueueRoles.None;
        if (family.SupportsGraphics)
            roles |= GraphicsQueueRoles.Graphics;
        if (family.SupportsCompute)
            roles |= GraphicsQueueRoles.Compute;
        if (family.SupportsTransfer)
            roles |= GraphicsQueueRoles.Transfer;
        if (family.SupportsPresentation)
            roles |= GraphicsQueueRoles.Present;
        if (family.SupportsSparseBinding)
            roles |= GraphicsQueueRoles.SparseBinding;

        return roles;
    }
}
