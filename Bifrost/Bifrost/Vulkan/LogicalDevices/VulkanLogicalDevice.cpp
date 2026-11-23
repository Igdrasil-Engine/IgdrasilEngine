#include "VulkanLogicalDevice.h"

#include <cstring>
#include <stdexcept>
#include <vector>
#include "../../Utils/BifrostLogging.h"

#include "../../Core/RenderBackend.h"
#include "../Queues/VulkanQueue.h"
#include "../Commands/VulkanCommandPool.h"
#include "../Synchronization/VulkanFence.h"
#include "../Synchronization/VulkanSemaphore.h"
#include "../Buffers/VulkanBuffer.h"
#include "../Images/VulkanImage.h"

namespace bifrost::vulkan
{
    namespace
    {
        bool HasEnabledFeature(const std::set<const char*>& enabledFeatures, const char* featureName)
        {
            for (const auto* currentFeatureName : enabledFeatures)
            {
                if (strcmp(currentFeatureName, featureName) == 0)
                    return true;
            }

            return false;
        }

        void EnableFeatureIfRequested(
            const std::set<const char*>& enabledFeatures,
            const char* featureName,
            const vk::Bool32 isSupported,
            vk::Bool32& targetFeature)
        {
            if (!HasEnabledFeature(enabledFeatures, featureName))
                return;

            if (!isSupported)
                throw std::runtime_error("Requested Vulkan feature is not supported: " + std::string(featureName));

            targetFeature = VK_TRUE;
        }

        void EnableDefaultFeaturesIfRequested(
            const std::set<const char*>& enabledFeatures,
            const vk::PhysicalDeviceFeatures& supportedFeatures,
            vk::PhysicalDeviceFeatures& targetFeatures)
        {
            EnableFeatureIfRequested(enabledFeatures, "robustBufferAccess", supportedFeatures.robustBufferAccess, targetFeatures.robustBufferAccess);
            EnableFeatureIfRequested(enabledFeatures, "fullDrawIndexUint32", supportedFeatures.fullDrawIndexUint32, targetFeatures.fullDrawIndexUint32);
            EnableFeatureIfRequested(enabledFeatures, "imageCubeArray", supportedFeatures.imageCubeArray, targetFeatures.imageCubeArray);
            EnableFeatureIfRequested(enabledFeatures, "independentBlend", supportedFeatures.independentBlend, targetFeatures.independentBlend);
            EnableFeatureIfRequested(enabledFeatures, "geometryShader", supportedFeatures.geometryShader, targetFeatures.geometryShader);
            EnableFeatureIfRequested(enabledFeatures, "tessellationShader", supportedFeatures.tessellationShader, targetFeatures.tessellationShader);
            EnableFeatureIfRequested(enabledFeatures, "sampleRateShading", supportedFeatures.sampleRateShading, targetFeatures.sampleRateShading);
            EnableFeatureIfRequested(enabledFeatures, "dualSrcBlend", supportedFeatures.dualSrcBlend, targetFeatures.dualSrcBlend);
            EnableFeatureIfRequested(enabledFeatures, "logicOp", supportedFeatures.logicOp, targetFeatures.logicOp);
            EnableFeatureIfRequested(enabledFeatures, "multiDrawIndirect", supportedFeatures.multiDrawIndirect, targetFeatures.multiDrawIndirect);
            EnableFeatureIfRequested(enabledFeatures, "drawIndirectFirstInstance", supportedFeatures.drawIndirectFirstInstance, targetFeatures.drawIndirectFirstInstance);
            EnableFeatureIfRequested(enabledFeatures, "depthClamp", supportedFeatures.depthClamp, targetFeatures.depthClamp);
            EnableFeatureIfRequested(enabledFeatures, "depthBiasClamp", supportedFeatures.depthBiasClamp, targetFeatures.depthBiasClamp);
            EnableFeatureIfRequested(enabledFeatures, "fillModeNonSolid", supportedFeatures.fillModeNonSolid, targetFeatures.fillModeNonSolid);
            EnableFeatureIfRequested(enabledFeatures, "depthBounds", supportedFeatures.depthBounds, targetFeatures.depthBounds);
            EnableFeatureIfRequested(enabledFeatures, "wideLines", supportedFeatures.wideLines, targetFeatures.wideLines);
            EnableFeatureIfRequested(enabledFeatures, "largePoints", supportedFeatures.largePoints, targetFeatures.largePoints);
            EnableFeatureIfRequested(enabledFeatures, "alphaToOne", supportedFeatures.alphaToOne, targetFeatures.alphaToOne);
            EnableFeatureIfRequested(enabledFeatures, "multiViewport", supportedFeatures.multiViewport, targetFeatures.multiViewport);
            EnableFeatureIfRequested(enabledFeatures, "samplerAnisotropy", supportedFeatures.samplerAnisotropy, targetFeatures.samplerAnisotropy);
            EnableFeatureIfRequested(enabledFeatures, "textureCompressionETC2", supportedFeatures.textureCompressionETC2, targetFeatures.textureCompressionETC2);
            EnableFeatureIfRequested(enabledFeatures, "textureCompressionASTC_LDR", supportedFeatures.textureCompressionASTC_LDR, targetFeatures.textureCompressionASTC_LDR);
            EnableFeatureIfRequested(enabledFeatures, "textureCompressionBC", supportedFeatures.textureCompressionBC, targetFeatures.textureCompressionBC);
            EnableFeatureIfRequested(enabledFeatures, "occlusionQueryPrecise", supportedFeatures.occlusionQueryPrecise, targetFeatures.occlusionQueryPrecise);
            EnableFeatureIfRequested(enabledFeatures, "pipelineStatisticsQuery", supportedFeatures.pipelineStatisticsQuery, targetFeatures.pipelineStatisticsQuery);
            EnableFeatureIfRequested(enabledFeatures, "vertexPipelineStoresAndAtomics", supportedFeatures.vertexPipelineStoresAndAtomics, targetFeatures.vertexPipelineStoresAndAtomics);
            EnableFeatureIfRequested(enabledFeatures, "fragmentStoresAndAtomics", supportedFeatures.fragmentStoresAndAtomics, targetFeatures.fragmentStoresAndAtomics);
            EnableFeatureIfRequested(enabledFeatures, "shaderTessellationAndGeometryPointSize", supportedFeatures.shaderTessellationAndGeometryPointSize, targetFeatures.shaderTessellationAndGeometryPointSize);
            EnableFeatureIfRequested(enabledFeatures, "shaderImageGatherExtended", supportedFeatures.shaderImageGatherExtended, targetFeatures.shaderImageGatherExtended);
            EnableFeatureIfRequested(enabledFeatures, "shaderStorageImageExtendedFormats", supportedFeatures.shaderStorageImageExtendedFormats, targetFeatures.shaderStorageImageExtendedFormats);
            EnableFeatureIfRequested(enabledFeatures, "shaderStorageImageMultisample", supportedFeatures.shaderStorageImageMultisample, targetFeatures.shaderStorageImageMultisample);
            EnableFeatureIfRequested(enabledFeatures, "shaderStorageImageReadWithoutFormat", supportedFeatures.shaderStorageImageReadWithoutFormat, targetFeatures.shaderStorageImageReadWithoutFormat);
            EnableFeatureIfRequested(enabledFeatures, "shaderStorageImageWriteWithoutFormat", supportedFeatures.shaderStorageImageWriteWithoutFormat, targetFeatures.shaderStorageImageWriteWithoutFormat);
            EnableFeatureIfRequested(enabledFeatures, "shaderUniformBufferArrayDynamicIndexing", supportedFeatures.shaderUniformBufferArrayDynamicIndexing, targetFeatures.shaderUniformBufferArrayDynamicIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderSampledImageArrayDynamicIndexing", supportedFeatures.shaderSampledImageArrayDynamicIndexing, targetFeatures.shaderSampledImageArrayDynamicIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderStorageBufferArrayDynamicIndexing", supportedFeatures.shaderStorageBufferArrayDynamicIndexing, targetFeatures.shaderStorageBufferArrayDynamicIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderStorageImageArrayDynamicIndexing", supportedFeatures.shaderStorageImageArrayDynamicIndexing, targetFeatures.shaderStorageImageArrayDynamicIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderClipDistance", supportedFeatures.shaderClipDistance, targetFeatures.shaderClipDistance);
            EnableFeatureIfRequested(enabledFeatures, "shaderCullDistance", supportedFeatures.shaderCullDistance, targetFeatures.shaderCullDistance);
            EnableFeatureIfRequested(enabledFeatures, "shaderFloat64", supportedFeatures.shaderFloat64, targetFeatures.shaderFloat64);
            EnableFeatureIfRequested(enabledFeatures, "shaderInt64", supportedFeatures.shaderInt64, targetFeatures.shaderInt64);
            EnableFeatureIfRequested(enabledFeatures, "shaderInt16", supportedFeatures.shaderInt16, targetFeatures.shaderInt16);
            EnableFeatureIfRequested(enabledFeatures, "shaderResourceResidency", supportedFeatures.shaderResourceResidency, targetFeatures.shaderResourceResidency);
            EnableFeatureIfRequested(enabledFeatures, "shaderResourceMinLod", supportedFeatures.shaderResourceMinLod, targetFeatures.shaderResourceMinLod);
            EnableFeatureIfRequested(enabledFeatures, "sparseBinding", supportedFeatures.sparseBinding, targetFeatures.sparseBinding);
            EnableFeatureIfRequested(enabledFeatures, "sparseResidencyBuffer", supportedFeatures.sparseResidencyBuffer, targetFeatures.sparseResidencyBuffer);
            EnableFeatureIfRequested(enabledFeatures, "sparseResidencyImage2D", supportedFeatures.sparseResidencyImage2D, targetFeatures.sparseResidencyImage2D);
            EnableFeatureIfRequested(enabledFeatures, "sparseResidencyImage3D", supportedFeatures.sparseResidencyImage3D, targetFeatures.sparseResidencyImage3D);
            EnableFeatureIfRequested(enabledFeatures, "sparseResidency2Samples", supportedFeatures.sparseResidency2Samples, targetFeatures.sparseResidency2Samples);
            EnableFeatureIfRequested(enabledFeatures, "sparseResidency4Samples", supportedFeatures.sparseResidency4Samples, targetFeatures.sparseResidency4Samples);
            EnableFeatureIfRequested(enabledFeatures, "sparseResidency8Samples", supportedFeatures.sparseResidency8Samples, targetFeatures.sparseResidency8Samples);
            EnableFeatureIfRequested(enabledFeatures, "sparseResidency16Samples", supportedFeatures.sparseResidency16Samples, targetFeatures.sparseResidency16Samples);
            EnableFeatureIfRequested(enabledFeatures, "sparseResidencyAliased", supportedFeatures.sparseResidencyAliased, targetFeatures.sparseResidencyAliased);
            EnableFeatureIfRequested(enabledFeatures, "variableMultisampleRate", supportedFeatures.variableMultisampleRate, targetFeatures.variableMultisampleRate);
            EnableFeatureIfRequested(enabledFeatures, "inheritedQueries", supportedFeatures.inheritedQueries, targetFeatures.inheritedQueries);
        }

        void EnableVulkan11FeaturesIfRequested(
            const std::set<const char*>& enabledFeatures,
            const vk::PhysicalDeviceVulkan11Features& supportedFeatures,
            vk::PhysicalDeviceVulkan11Features& targetFeatures)
        {
            EnableFeatureIfRequested(enabledFeatures, "storageBuffer16BitAccess", supportedFeatures.storageBuffer16BitAccess, targetFeatures.storageBuffer16BitAccess);
            EnableFeatureIfRequested(enabledFeatures, "uniformAndStorageBuffer16BitAccess", supportedFeatures.uniformAndStorageBuffer16BitAccess, targetFeatures.uniformAndStorageBuffer16BitAccess);
            EnableFeatureIfRequested(enabledFeatures, "storagePushConstant16", supportedFeatures.storagePushConstant16, targetFeatures.storagePushConstant16);
            EnableFeatureIfRequested(enabledFeatures, "storageInputOutput16", supportedFeatures.storageInputOutput16, targetFeatures.storageInputOutput16);
            EnableFeatureIfRequested(enabledFeatures, "multiview", supportedFeatures.multiview, targetFeatures.multiview);
            EnableFeatureIfRequested(enabledFeatures, "multiviewGeometryShader", supportedFeatures.multiviewGeometryShader, targetFeatures.multiviewGeometryShader);
            EnableFeatureIfRequested(enabledFeatures, "multiviewTessellationShader", supportedFeatures.multiviewTessellationShader, targetFeatures.multiviewTessellationShader);
            EnableFeatureIfRequested(enabledFeatures, "variablePointersStorageBuffer", supportedFeatures.variablePointersStorageBuffer, targetFeatures.variablePointersStorageBuffer);
            EnableFeatureIfRequested(enabledFeatures, "variablePointers", supportedFeatures.variablePointers, targetFeatures.variablePointers);
            EnableFeatureIfRequested(enabledFeatures, "protectedMemory", supportedFeatures.protectedMemory, targetFeatures.protectedMemory);
            EnableFeatureIfRequested(enabledFeatures, "samplerYcbcrConversion", supportedFeatures.samplerYcbcrConversion, targetFeatures.samplerYcbcrConversion);
            EnableFeatureIfRequested(enabledFeatures, "shaderDrawParameters", supportedFeatures.shaderDrawParameters, targetFeatures.shaderDrawParameters);
        }

        void EnableVulkan12FeaturesIfRequested(
            const std::set<const char*>& enabledFeatures,
            const vk::PhysicalDeviceVulkan12Features& supportedFeatures,
            vk::PhysicalDeviceVulkan12Features& targetFeatures)
        {
            EnableFeatureIfRequested(enabledFeatures, "samplerMirrorClampToEdge", supportedFeatures.samplerMirrorClampToEdge, targetFeatures.samplerMirrorClampToEdge);
            EnableFeatureIfRequested(enabledFeatures, "drawIndirectCount", supportedFeatures.drawIndirectCount, targetFeatures.drawIndirectCount);
            EnableFeatureIfRequested(enabledFeatures, "storageBuffer8BitAccess", supportedFeatures.storageBuffer8BitAccess, targetFeatures.storageBuffer8BitAccess);
            EnableFeatureIfRequested(enabledFeatures, "uniformAndStorageBuffer8BitAccess", supportedFeatures.uniformAndStorageBuffer8BitAccess, targetFeatures.uniformAndStorageBuffer8BitAccess);
            EnableFeatureIfRequested(enabledFeatures, "storagePushConstant8", supportedFeatures.storagePushConstant8, targetFeatures.storagePushConstant8);
            EnableFeatureIfRequested(enabledFeatures, "shaderBufferInt64Atomics", supportedFeatures.shaderBufferInt64Atomics, targetFeatures.shaderBufferInt64Atomics);
            EnableFeatureIfRequested(enabledFeatures, "shaderSharedInt64Atomics", supportedFeatures.shaderSharedInt64Atomics, targetFeatures.shaderSharedInt64Atomics);
            EnableFeatureIfRequested(enabledFeatures, "shaderFloat16", supportedFeatures.shaderFloat16, targetFeatures.shaderFloat16);
            EnableFeatureIfRequested(enabledFeatures, "shaderInt8", supportedFeatures.shaderInt8, targetFeatures.shaderInt8);
            EnableFeatureIfRequested(enabledFeatures, "descriptorIndexing", supportedFeatures.descriptorIndexing, targetFeatures.descriptorIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderInputAttachmentArrayDynamicIndexing", supportedFeatures.shaderInputAttachmentArrayDynamicIndexing, targetFeatures.shaderInputAttachmentArrayDynamicIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderUniformTexelBufferArrayDynamicIndexing", supportedFeatures.shaderUniformTexelBufferArrayDynamicIndexing, targetFeatures.shaderUniformTexelBufferArrayDynamicIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderStorageTexelBufferArrayDynamicIndexing", supportedFeatures.shaderStorageTexelBufferArrayDynamicIndexing, targetFeatures.shaderStorageTexelBufferArrayDynamicIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderUniformBufferArrayNonUniformIndexing", supportedFeatures.shaderUniformBufferArrayNonUniformIndexing, targetFeatures.shaderUniformBufferArrayNonUniformIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderSampledImageArrayNonUniformIndexing", supportedFeatures.shaderSampledImageArrayNonUniformIndexing, targetFeatures.shaderSampledImageArrayNonUniformIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderStorageBufferArrayNonUniformIndexing", supportedFeatures.shaderStorageBufferArrayNonUniformIndexing, targetFeatures.shaderStorageBufferArrayNonUniformIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderStorageImageArrayNonUniformIndexing", supportedFeatures.shaderStorageImageArrayNonUniformIndexing, targetFeatures.shaderStorageImageArrayNonUniformIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderInputAttachmentArrayNonUniformIndexing", supportedFeatures.shaderInputAttachmentArrayNonUniformIndexing, targetFeatures.shaderInputAttachmentArrayNonUniformIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderUniformTexelBufferArrayNonUniformIndexing", supportedFeatures.shaderUniformTexelBufferArrayNonUniformIndexing, targetFeatures.shaderUniformTexelBufferArrayNonUniformIndexing);
            EnableFeatureIfRequested(enabledFeatures, "shaderStorageTexelBufferArrayNonUniformIndexing", supportedFeatures.shaderStorageTexelBufferArrayNonUniformIndexing, targetFeatures.shaderStorageTexelBufferArrayNonUniformIndexing);
            EnableFeatureIfRequested(enabledFeatures, "descriptorBindingUniformBufferUpdateAfterBind", supportedFeatures.descriptorBindingUniformBufferUpdateAfterBind, targetFeatures.descriptorBindingUniformBufferUpdateAfterBind);
            EnableFeatureIfRequested(enabledFeatures, "descriptorBindingSampledImageUpdateAfterBind", supportedFeatures.descriptorBindingSampledImageUpdateAfterBind, targetFeatures.descriptorBindingSampledImageUpdateAfterBind);
            EnableFeatureIfRequested(enabledFeatures, "descriptorBindingStorageImageUpdateAfterBind", supportedFeatures.descriptorBindingStorageImageUpdateAfterBind, targetFeatures.descriptorBindingStorageImageUpdateAfterBind);
            EnableFeatureIfRequested(enabledFeatures, "descriptorBindingStorageBufferUpdateAfterBind", supportedFeatures.descriptorBindingStorageBufferUpdateAfterBind, targetFeatures.descriptorBindingStorageBufferUpdateAfterBind);
            EnableFeatureIfRequested(enabledFeatures, "descriptorBindingUniformTexelBufferUpdateAfterBind", supportedFeatures.descriptorBindingUniformTexelBufferUpdateAfterBind, targetFeatures.descriptorBindingUniformTexelBufferUpdateAfterBind);
            EnableFeatureIfRequested(enabledFeatures, "descriptorBindingStorageTexelBufferUpdateAfterBind", supportedFeatures.descriptorBindingStorageTexelBufferUpdateAfterBind, targetFeatures.descriptorBindingStorageTexelBufferUpdateAfterBind);
            EnableFeatureIfRequested(enabledFeatures, "descriptorBindingUpdateUnusedWhilePending", supportedFeatures.descriptorBindingUpdateUnusedWhilePending, targetFeatures.descriptorBindingUpdateUnusedWhilePending);
            EnableFeatureIfRequested(enabledFeatures, "descriptorBindingPartiallyBound", supportedFeatures.descriptorBindingPartiallyBound, targetFeatures.descriptorBindingPartiallyBound);
            EnableFeatureIfRequested(enabledFeatures, "descriptorBindingVariableDescriptorCount", supportedFeatures.descriptorBindingVariableDescriptorCount, targetFeatures.descriptorBindingVariableDescriptorCount);
            EnableFeatureIfRequested(enabledFeatures, "runtimeDescriptorArray", supportedFeatures.runtimeDescriptorArray, targetFeatures.runtimeDescriptorArray);
            EnableFeatureIfRequested(enabledFeatures, "samplerFilterMinmax", supportedFeatures.samplerFilterMinmax, targetFeatures.samplerFilterMinmax);
            EnableFeatureIfRequested(enabledFeatures, "scalarBlockLayout", supportedFeatures.scalarBlockLayout, targetFeatures.scalarBlockLayout);
            EnableFeatureIfRequested(enabledFeatures, "imagelessFramebuffer", supportedFeatures.imagelessFramebuffer, targetFeatures.imagelessFramebuffer);
            EnableFeatureIfRequested(enabledFeatures, "uniformBufferStandardLayout", supportedFeatures.uniformBufferStandardLayout, targetFeatures.uniformBufferStandardLayout);
            EnableFeatureIfRequested(enabledFeatures, "shaderSubgroupExtendedTypes", supportedFeatures.shaderSubgroupExtendedTypes, targetFeatures.shaderSubgroupExtendedTypes);
            EnableFeatureIfRequested(enabledFeatures, "separateDepthStencilLayouts", supportedFeatures.separateDepthStencilLayouts, targetFeatures.separateDepthStencilLayouts);
            EnableFeatureIfRequested(enabledFeatures, "hostQueryReset", supportedFeatures.hostQueryReset, targetFeatures.hostQueryReset);
            EnableFeatureIfRequested(enabledFeatures, "timelineSemaphore", supportedFeatures.timelineSemaphore, targetFeatures.timelineSemaphore);
            EnableFeatureIfRequested(enabledFeatures, "bufferDeviceAddress", supportedFeatures.bufferDeviceAddress, targetFeatures.bufferDeviceAddress);
            EnableFeatureIfRequested(enabledFeatures, "bufferDeviceAddressCaptureReplay", supportedFeatures.bufferDeviceAddressCaptureReplay, targetFeatures.bufferDeviceAddressCaptureReplay);
            EnableFeatureIfRequested(enabledFeatures, "bufferDeviceAddressMultiDevice", supportedFeatures.bufferDeviceAddressMultiDevice, targetFeatures.bufferDeviceAddressMultiDevice);
            EnableFeatureIfRequested(enabledFeatures, "vulkanMemoryModel", supportedFeatures.vulkanMemoryModel, targetFeatures.vulkanMemoryModel);
            EnableFeatureIfRequested(enabledFeatures, "vulkanMemoryModelDeviceScope", supportedFeatures.vulkanMemoryModelDeviceScope, targetFeatures.vulkanMemoryModelDeviceScope);
            EnableFeatureIfRequested(enabledFeatures, "vulkanMemoryModelAvailabilityVisibilityChains", supportedFeatures.vulkanMemoryModelAvailabilityVisibilityChains, targetFeatures.vulkanMemoryModelAvailabilityVisibilityChains);
            EnableFeatureIfRequested(enabledFeatures, "shaderOutputViewportIndex", supportedFeatures.shaderOutputViewportIndex, targetFeatures.shaderOutputViewportIndex);
            EnableFeatureIfRequested(enabledFeatures, "shaderOutputLayer", supportedFeatures.shaderOutputLayer, targetFeatures.shaderOutputLayer);
            EnableFeatureIfRequested(enabledFeatures, "subgroupBroadcastDynamicId", supportedFeatures.subgroupBroadcastDynamicId, targetFeatures.subgroupBroadcastDynamicId);
        }

        void EnableVulkan13FeaturesIfRequested(
            const std::set<const char*>& enabledFeatures,
            const vk::PhysicalDeviceVulkan13Features& supportedFeatures,
            vk::PhysicalDeviceVulkan13Features& targetFeatures)
        {
            EnableFeatureIfRequested(enabledFeatures, "robustImageAccess", supportedFeatures.robustImageAccess, targetFeatures.robustImageAccess);
            EnableFeatureIfRequested(enabledFeatures, "inlineUniformBlock", supportedFeatures.inlineUniformBlock, targetFeatures.inlineUniformBlock);
            EnableFeatureIfRequested(enabledFeatures, "descriptorBindingInlineUniformBlockUpdateAfterBind", supportedFeatures.descriptorBindingInlineUniformBlockUpdateAfterBind, targetFeatures.descriptorBindingInlineUniformBlockUpdateAfterBind);
            EnableFeatureIfRequested(enabledFeatures, "pipelineCreationCacheControl", supportedFeatures.pipelineCreationCacheControl, targetFeatures.pipelineCreationCacheControl);
            EnableFeatureIfRequested(enabledFeatures, "privateData", supportedFeatures.privateData, targetFeatures.privateData);
            EnableFeatureIfRequested(enabledFeatures, "shaderDemoteToHelperInvocation", supportedFeatures.shaderDemoteToHelperInvocation, targetFeatures.shaderDemoteToHelperInvocation);
            EnableFeatureIfRequested(enabledFeatures, "shaderTerminateInvocation", supportedFeatures.shaderTerminateInvocation, targetFeatures.shaderTerminateInvocation);
            EnableFeatureIfRequested(enabledFeatures, "subgroupSizeControl", supportedFeatures.subgroupSizeControl, targetFeatures.subgroupSizeControl);
            EnableFeatureIfRequested(enabledFeatures, "computeFullSubgroups", supportedFeatures.computeFullSubgroups, targetFeatures.computeFullSubgroups);
            EnableFeatureIfRequested(enabledFeatures, "synchronization2", supportedFeatures.synchronization2, targetFeatures.synchronization2);
            EnableFeatureIfRequested(enabledFeatures, "textureCompressionASTC_HDR", supportedFeatures.textureCompressionASTC_HDR, targetFeatures.textureCompressionASTC_HDR);
            EnableFeatureIfRequested(enabledFeatures, "shaderZeroInitializeWorkgroupMemory", supportedFeatures.shaderZeroInitializeWorkgroupMemory, targetFeatures.shaderZeroInitializeWorkgroupMemory);
            EnableFeatureIfRequested(enabledFeatures, "dynamicRendering", supportedFeatures.dynamicRendering, targetFeatures.dynamicRendering);
            EnableFeatureIfRequested(enabledFeatures, "shaderIntegerDotProduct", supportedFeatures.shaderIntegerDotProduct, targetFeatures.shaderIntegerDotProduct);
            EnableFeatureIfRequested(enabledFeatures, "maintenance4", supportedFeatures.maintenance4, targetFeatures.maintenance4);
        }
    }

    VulkanLogicalDevice::VulkanLogicalDevice(
        const VulkanPhysicalDevice* parent,
        const LogicalDeviceProperties& properties) :
    LogicalDevice(parent, properties.name),
    Internal(this)
    {
        std::vector<vk::DeviceQueueCreateInfo> infos(properties.queueProperties.size());
        for (size_t i = 0; i < properties.queueProperties.size(); i++)
        {
            const auto& queueProperties = properties.queueProperties.at(i);
            vk::DeviceQueueCreateInfo info{};
            info.queueFamilyIndex = queueProperties.familyIndex;
            info.queueCount = static_cast<uint32_t>(queueProperties.queuePriorities.size());
            info.pQueuePriorities = queueProperties.queuePriorities.data();

            vk::DeviceQueueCreateFlags flags(0);
            if ((queueProperties.queueCreateFlags & QueueCreateFlags::Protected) == QueueCreateFlags::Protected)
                flags |= vk::DeviceQueueCreateFlagBits::eProtected;
            if ((queueProperties.queueCreateFlags & QueueCreateFlags::InternallySynchronized) ==
                QueueCreateFlags::InternallySynchronized)
                flags |= vk::DeviceQueueCreateFlagBits::eInternallySynchronizedKHR;

            info.flags = flags;
            infos[i] = info;
        }

        vk::DeviceCreateInfo deviceCreateInfo{};
        deviceCreateInfo.queueCreateInfoCount = static_cast<uint32_t>(properties.queueProperties.size());
        deviceCreateInfo.pQueueCreateInfos = infos.data();
        deviceCreateInfo.ppEnabledExtensionNames = properties.enabledExtensions.data();
        deviceCreateInfo.enabledExtensionCount = static_cast<uint32_t>(properties.enabledExtensions.size());

        auto supportedFeatureChain = parent->getInternal().getFeatures2<
            vk::PhysicalDeviceFeatures2,
            vk::PhysicalDeviceVulkan11Features,
            vk::PhysicalDeviceVulkan12Features,
            vk::PhysicalDeviceVulkan13Features,
            vk::PhysicalDeviceExtendedDynamicStateFeaturesEXT
        >();

        auto enabledFeatureChain = vk::StructureChain<
            vk::PhysicalDeviceFeatures2,
            vk::PhysicalDeviceVulkan11Features,
            vk::PhysicalDeviceVulkan12Features,
            vk::PhysicalDeviceVulkan13Features,
            vk::PhysicalDeviceExtendedDynamicStateFeaturesEXT
        >();

        auto& enabledFeatures2 = enabledFeatureChain.get<vk::PhysicalDeviceFeatures2>();
        auto& enabledFeatures11 = enabledFeatureChain.get<vk::PhysicalDeviceVulkan11Features>();
        auto& enabledFeatures12 = enabledFeatureChain.get<vk::PhysicalDeviceVulkan12Features>();
        auto& enabledFeatures13 = enabledFeatureChain.get<vk::PhysicalDeviceVulkan13Features>();
        auto& enabledExtendedDynamicStateFeatures = enabledFeatureChain.get<
            vk::PhysicalDeviceExtendedDynamicStateFeaturesEXT>();

        const auto& supportedFeatures2 = supportedFeatureChain.get<vk::PhysicalDeviceFeatures2>();
        const auto& supportedFeatures11 = supportedFeatureChain.get<vk::PhysicalDeviceVulkan11Features>();
        const auto& supportedFeatures12 = supportedFeatureChain.get<vk::PhysicalDeviceVulkan12Features>();
        const auto& supportedFeatures13 = supportedFeatureChain.get<vk::PhysicalDeviceVulkan13Features>();
        const auto& supportedExtendedDynamicStateFeatures = supportedFeatureChain.get<
            vk::PhysicalDeviceExtendedDynamicStateFeaturesEXT>();

        EnableDefaultFeaturesIfRequested(properties.enabledFeatures, supportedFeatures2.features,
                                         enabledFeatures2.features);
        EnableVulkan11FeaturesIfRequested(properties.enabledFeatures, supportedFeatures11, enabledFeatures11);
        EnableVulkan12FeaturesIfRequested(properties.enabledFeatures, supportedFeatures12, enabledFeatures12);
        EnableVulkan13FeaturesIfRequested(properties.enabledFeatures, supportedFeatures13, enabledFeatures13);
        EnableFeatureIfRequested(
            properties.enabledFeatures,
            "extendedDynamicState",
            supportedExtendedDynamicStateFeatures.extendedDynamicState,
            enabledExtendedDynamicStateFeatures.extendedDynamicState);

        deviceCreateInfo.pNext = &enabledFeatureChain.get<vk::PhysicalDeviceFeatures2>();
        vk::PhysicalDeviceSwapchainMaintenance1FeaturesEXT maintenance{};
        if (HasEnabledFeature(properties.enabledFeatures, "swapchainMaintenance1"))
        {
            bool enabled = false;
            for (const auto* extension : properties.enabledExtensions)
                if (extension && (std::strcmp(extension, VK_EXT_SWAPCHAIN_MAINTENANCE_1_EXTENSION_NAME) == 0 ||
                    std::strcmp(extension, VK_KHR_SWAPCHAIN_MAINTENANCE_1_EXTENSION_NAME) == 0)) enabled = true;
            if (!enabled) throw std::invalid_argument("swapchainMaintenance1 requires its device extension to be enabled.");
            const auto supported = parent->getInternal().getFeatures2<vk::PhysicalDeviceFeatures2, vk::PhysicalDeviceSwapchainMaintenance1FeaturesEXT>();
            if (!supported.get<vk::PhysicalDeviceSwapchainMaintenance1FeaturesEXT>().swapchainMaintenance1)
                throw std::logic_error("swapchainMaintenance1 is not supported by this device.");
            maintenance.swapchainMaintenance1 = true; maintenance.pNext = &enabledFeatureChain.get<vk::PhysicalDeviceFeatures2>(); deviceCreateInfo.pNext = &maintenance;
        }
        _device = vk::raii::Device(parent->getInternal(), deviceCreateInfo);
        _timelineSemaphoreEnabled = HasEnabledFeature(properties.enabledFeatures, "timelineSemaphore");
        for (const auto* feature : properties.enabledFeatures) if (feature) _enabledFeatures.insert(feature);
        for (const auto* extension : properties.enabledExtensions) if (extension) _enabledExtensions.insert(extension);
        for (size_t family = 0; family < properties.queueProperties.size(); ++family)
        {
            const auto& queueProperties = properties.queueProperties[family];
            for (uint32_t i = 0; i < queueProperties.queuePriorities.size(); i++)
            {
                vk::DeviceQueueInfo2 queueInfo{};
                queueInfo.flags = infos[family].flags;
                queueInfo.queueFamilyIndex = queueProperties.familyIndex;
                queueInfo.queueIndex = i;
                _queues.push_back(std::make_unique<VulkanQueue>(
                    this,
                    vk::raii::Queue(_device, queueInfo),
                    queueProperties.familyIndex,
                    i
                ));
            }
        }
    }

    void VulkanLogicalDevice::Release()
    {
        if (getIsReleased()) return;
        try { WaitIdle(); }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        LogicalDevice::Release();
        _device.clear();
    }

    VulkanLogicalDevice::~VulkanLogicalDevice()
    {
        Release();
    }

    void VulkanLogicalDevice::WaitIdle() const
    {
        if (getIsReleased())
            throw std::logic_error("Cannot wait for a released logical device.");
        _device.waitIdle();
    }

    std::unique_ptr<CommandPool> VulkanLogicalDevice::CreateCommandPoolInternal(const CommandPoolProperties& properties)
    { return std::make_unique<VulkanCommandPool>(*this, properties); }

    std::unique_ptr<Buffer> VulkanLogicalDevice::CreateBufferInternal(const BufferProperties& properties)
    { return std::make_unique<VulkanBuffer>(*this, properties); }
    std::unique_ptr<Image> VulkanLogicalDevice::CreateImageInternal(const ImageProperties& properties)
    { return std::make_unique<VulkanImage>(*this, properties); }

    std::unique_ptr<Fence> VulkanLogicalDevice::CreateFenceInternal(bool signaled)
    { return std::make_unique<VulkanFence>(*this, signaled); }

    std::unique_ptr<Semaphore> VulkanLogicalDevice::CreateSemaphoreInternal(const SemaphoreProperties& properties)
    {
        if (properties.type == SemaphoreType::Timeline && !_timelineSemaphoreEnabled)
            throw std::logic_error("Enable timelineSemaphore when creating the logical device.");
        return std::make_unique<VulkanSemaphore>(*this, properties);
    }
}
