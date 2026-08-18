namespace IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;

/// <summary>
/// Strongly-typed Vulkan physical device limits.
/// </summary>
public struct PhysicalDeviceLimits(
    uint maxImageDimension2D,
    uint maxImageDimension3D,
    uint maxImageDimensionCube,
    uint maxImageArrayLayers,
    uint maxTexelBufferElements,
    uint maxUniformBufferRange,
    uint maxStorageBufferRange,
    uint maxPushConstantsSize,
    uint maxMemoryAllocationCount,
    uint maxSamplerAllocationCount,
    ulong bufferImageGranularity,
    ulong sparseAddressSpaceSize,
    uint maxBoundDescriptorSets,
    uint maxPerStageDescriptorSamplers,
    uint maxPerStageDescriptorUniformBuffers,
    uint maxPerStageDescriptorStorageBuffers,
    uint maxPerStageDescriptorSampledImages,
    uint maxPerStageDescriptorStorageImages,
    uint maxPerStageDescriptorInputAttachments,
    uint maxPerStageResources,
    uint maxDescriptorSetSamplers,
    uint maxDescriptorSetUniformBuffers,
    uint maxDescriptorSetUniformBuffersDynamic,
    uint maxDescriptorSetStorageBuffers,
    uint maxDescriptorSetStorageBuffersDynamic,
    uint maxDescriptorSetSampledImages,
    uint maxDescriptorSetStorageImages,
    uint maxDescriptorSetInputAttachments,
    uint maxVertexInputAttributes,
    uint maxVertexInputBindings,
    uint maxVertexInputAttributeOffset,
    uint maxVertexInputBindingStride,
    uint maxVertexOutputComponents,
    uint maxTessellationGenerationLevel,
    uint maxTessellationPatchSize,
    uint maxTessellationControlPerVertexInputComponents,
    uint maxTessellationControlPerVertexOutputComponents,
    uint maxTessellationControlPerPatchOutputComponents,
    uint maxTessellationControlTotalOutputComponents,
    uint maxTessellationEvaluationInputComponents,
    uint maxTessellationEvaluationOutputComponents,
    uint maxGeometryShaderInvocations)
{
    public uint MaxImageDimension2D => maxImageDimension2D;
    public uint MaxImageDimension3D => maxImageDimension3D;
    public uint MaxImageDimensionCube => maxImageDimensionCube;
    public uint MaxImageArrayLayers => maxImageArrayLayers;
    public uint MaxTexelBufferElements => maxTexelBufferElements;
    public uint MaxUniformBufferRange => maxUniformBufferRange;
    public uint MaxStorageBufferRange => maxStorageBufferRange;
    public uint MaxPushConstantsSize => maxPushConstantsSize;
    public uint MaxMemoryAllocationCount => maxMemoryAllocationCount;
    public uint MaxSamplerAllocationCount => maxSamplerAllocationCount;
    public ulong BufferImageGranularity => bufferImageGranularity;
    public ulong SparseAddressSpaceSize => sparseAddressSpaceSize;
    public uint MaxBoundDescriptorSets => maxBoundDescriptorSets;
    public uint MaxPerStageDescriptorSamplers => maxPerStageDescriptorSamplers;
    public uint MaxPerStageDescriptorUniformBuffers => maxPerStageDescriptorUniformBuffers;
    public uint MaxPerStageDescriptorStorageBuffers => maxPerStageDescriptorStorageBuffers;
    public uint MaxPerStageDescriptorSampledImages => maxPerStageDescriptorSampledImages;
    public uint MaxPerStageDescriptorStorageImages => maxPerStageDescriptorStorageImages;
    public uint MaxPerStageDescriptorInputAttachments => maxPerStageDescriptorInputAttachments;
    public uint MaxPerStageResources => maxPerStageResources;
    public uint MaxDescriptorSetSamplers => maxDescriptorSetSamplers;
    public uint MaxDescriptorSetUniformBuffers => maxDescriptorSetUniformBuffers;
    public uint MaxDescriptorSetUniformBuffersDynamic => maxDescriptorSetUniformBuffersDynamic;
    public uint MaxDescriptorSetStorageBuffers => maxDescriptorSetStorageBuffers;
    public uint MaxDescriptorSetStorageBuffersDynamic => maxDescriptorSetStorageBuffersDynamic;
    public uint MaxDescriptorSetSampledImages => maxDescriptorSetSampledImages;
    public uint MaxDescriptorSetStorageImages => maxDescriptorSetStorageImages;
    public uint MaxDescriptorSetInputAttachments => maxDescriptorSetInputAttachments;
    public uint MaxVertexInputAttributes => maxVertexInputAttributes;
    public uint MaxVertexInputBindings => maxVertexInputBindings;
    public uint MaxVertexInputAttributeOffset => maxVertexInputAttributeOffset;
    public uint MaxVertexInputBindingStride => maxVertexInputBindingStride;
    public uint MaxVertexOutputComponents => maxVertexOutputComponents;
    public uint MaxTessellationGenerationLevel => maxTessellationGenerationLevel;
    public uint MaxTessellationPatchSize => maxTessellationPatchSize;
    public uint MaxTessellationControlPerVertexInputComponents => maxTessellationControlPerVertexInputComponents;
    public uint MaxTessellationControlPerVertexOutputComponents => maxTessellationControlPerVertexOutputComponents;
    public uint MaxTessellationControlPerPatchOutputComponents => maxTessellationControlPerPatchOutputComponents;
    public uint MaxTessellationControlTotalOutputComponents => maxTessellationControlTotalOutputComponents;
    public uint MaxTessellationEvaluationInputComponents => maxTessellationEvaluationInputComponents;
    public uint MaxTessellationEvaluationOutputComponents => maxTessellationEvaluationOutputComponents;
    public uint MaxGeometryShaderInvocations => maxGeometryShaderInvocations;
}
