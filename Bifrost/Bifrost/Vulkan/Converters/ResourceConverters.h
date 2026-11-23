#pragma once
#include "../../Core/Resources/EnumFlags.h"
#include "../../Core/Buffers/BufferUsage.h"
#include "../../Core/Memory/MemoryProperty.h"
#include "../../Core/Images/ImageLayout.h"
#include "../../Core/Images/ImageAspect.h"
#include "../../Core/Synchronization/AccessFlags.h"
#include "../../Core/Synchronization/PipelineStage.h"
#include <vulkan/vulkan.hpp>
#include <stdexcept>
namespace bifrost::vulkan
{
    inline vk::MemoryPropertyFlags ToVulkan(MemoryProperty flags)
    {
        vk::MemoryPropertyFlags result{};
        if (HasFlags(flags, MemoryProperty::DeviceLocal)) result |= vk::MemoryPropertyFlagBits::eDeviceLocal;
        if (HasFlags(flags, MemoryProperty::HostVisible)) result |= vk::MemoryPropertyFlagBits::eHostVisible;
        if (HasFlags(flags, MemoryProperty::HostCoherent)) result |= vk::MemoryPropertyFlagBits::eHostCoherent;
        if (HasFlags(flags, MemoryProperty::HostCached)) result |= vk::MemoryPropertyFlagBits::eHostCached;
        if (HasFlags(flags, MemoryProperty::LazilyAllocated)) result |= vk::MemoryPropertyFlagBits::eLazilyAllocated;
        return result;
    }

    inline MemoryProperty FromVulkan(vk::MemoryPropertyFlags flags)
    {
        MemoryProperty result{};
        if (flags & vk::MemoryPropertyFlagBits::eDeviceLocal) result |= MemoryProperty::DeviceLocal;
        if (flags & vk::MemoryPropertyFlagBits::eHostVisible) result |= MemoryProperty::HostVisible;
        if (flags & vk::MemoryPropertyFlagBits::eHostCoherent) result |= MemoryProperty::HostCoherent;
        if (flags & vk::MemoryPropertyFlagBits::eHostCached) result |= MemoryProperty::HostCached;
        if (flags & vk::MemoryPropertyFlagBits::eLazilyAllocated) result |= MemoryProperty::LazilyAllocated;
        return result;
    }
    inline vk::BufferUsageFlags ToVulkan(BufferUsage flags)
    {
        vk::BufferUsageFlags result{};
        if (HasFlags(flags, BufferUsage::TransferSource)) result |= vk::BufferUsageFlagBits::eTransferSrc;
        if (HasFlags(flags, BufferUsage::TransferDestination)) result |= vk::BufferUsageFlagBits::eTransferDst;
        if (HasFlags(flags, BufferUsage::UniformTexel)) result |= vk::BufferUsageFlagBits::eUniformTexelBuffer;
        if (HasFlags(flags, BufferUsage::StorageTexel)) result |= vk::BufferUsageFlagBits::eStorageTexelBuffer;
        if (HasFlags(flags, BufferUsage::Uniform)) result |= vk::BufferUsageFlagBits::eUniformBuffer;
        if (HasFlags(flags, BufferUsage::Storage)) result |= vk::BufferUsageFlagBits::eStorageBuffer;
        if (HasFlags(flags, BufferUsage::Index)) result |= vk::BufferUsageFlagBits::eIndexBuffer;
        if (HasFlags(flags, BufferUsage::Vertex)) result |= vk::BufferUsageFlagBits::eVertexBuffer;
        if (HasFlags(flags, BufferUsage::Indirect)) result |= vk::BufferUsageFlagBits::eIndirectBuffer;
        return result;
    }

    inline vk::PipelineStageFlags ToVulkan(PipelineStage flags)
    {
        vk::PipelineStageFlags result{};
        if (HasFlags(flags, PipelineStage::TopOfPipe)) result |= vk::PipelineStageFlagBits::eTopOfPipe;
        if (HasFlags(flags, PipelineStage::DrawIndirect)) result |= vk::PipelineStageFlagBits::eDrawIndirect;
        if (HasFlags(flags, PipelineStage::VertexInput)) result |= vk::PipelineStageFlagBits::eVertexInput;
        if (HasFlags(flags, PipelineStage::VertexShader)) result |= vk::PipelineStageFlagBits::eVertexShader;
        if (HasFlags(flags, PipelineStage::TessellationControlShader)) result |= vk::PipelineStageFlagBits::eTessellationControlShader;
        if (HasFlags(flags, PipelineStage::TessellationEvaluationShader)) result |= vk::PipelineStageFlagBits::eTessellationEvaluationShader;
        if (HasFlags(flags, PipelineStage::GeometryShader)) result |= vk::PipelineStageFlagBits::eGeometryShader;
        if (HasFlags(flags, PipelineStage::FragmentShader)) result |= vk::PipelineStageFlagBits::eFragmentShader;
        if (HasFlags(flags, PipelineStage::EarlyFragmentTests)) result |= vk::PipelineStageFlagBits::eEarlyFragmentTests;
        if (HasFlags(flags, PipelineStage::LateFragmentTests)) result |= vk::PipelineStageFlagBits::eLateFragmentTests;
        if (HasFlags(flags, PipelineStage::ColorAttachmentOutput)) result |= vk::PipelineStageFlagBits::eColorAttachmentOutput;
        if (HasFlags(flags, PipelineStage::ComputeShader)) result |= vk::PipelineStageFlagBits::eComputeShader;
        if (HasFlags(flags, PipelineStage::Transfer)) result |= vk::PipelineStageFlagBits::eTransfer;
        if (HasFlags(flags, PipelineStage::BottomOfPipe)) result |= vk::PipelineStageFlagBits::eBottomOfPipe;
        if (HasFlags(flags, PipelineStage::Host)) result |= vk::PipelineStageFlagBits::eHost;
        if (HasFlags(flags, PipelineStage::AllGraphics)) result |= vk::PipelineStageFlagBits::eAllGraphics;
        if (HasFlags(flags, PipelineStage::AllCommands)) result |= vk::PipelineStageFlagBits::eAllCommands;
        return result;
    }

    inline vk::AccessFlags ToVulkan(AccessFlags flags)
    {
        vk::AccessFlags result{};
        if (HasFlags(flags, AccessFlags::IndirectCommandRead)) result |= vk::AccessFlagBits::eIndirectCommandRead;
        if (HasFlags(flags, AccessFlags::IndexRead)) result |= vk::AccessFlagBits::eIndexRead;
        if (HasFlags(flags, AccessFlags::VertexAttributeRead)) result |= vk::AccessFlagBits::eVertexAttributeRead;
        if (HasFlags(flags, AccessFlags::UniformRead)) result |= vk::AccessFlagBits::eUniformRead;
        if (HasFlags(flags, AccessFlags::InputAttachmentRead)) result |= vk::AccessFlagBits::eInputAttachmentRead;
        if (HasFlags(flags, AccessFlags::ShaderRead)) result |= vk::AccessFlagBits::eShaderRead;
        if (HasFlags(flags, AccessFlags::ShaderWrite)) result |= vk::AccessFlagBits::eShaderWrite;
        if (HasFlags(flags, AccessFlags::ColorAttachmentRead)) result |= vk::AccessFlagBits::eColorAttachmentRead;
        if (HasFlags(flags, AccessFlags::ColorAttachmentWrite)) result |= vk::AccessFlagBits::eColorAttachmentWrite;
        if (HasFlags(flags, AccessFlags::DepthStencilAttachmentRead)) result |= vk::AccessFlagBits::eDepthStencilAttachmentRead;
        if (HasFlags(flags, AccessFlags::DepthStencilAttachmentWrite)) result |= vk::AccessFlagBits::eDepthStencilAttachmentWrite;
        if (HasFlags(flags, AccessFlags::TransferRead)) result |= vk::AccessFlagBits::eTransferRead;
        if (HasFlags(flags, AccessFlags::TransferWrite)) result |= vk::AccessFlagBits::eTransferWrite;
        if (HasFlags(flags, AccessFlags::HostRead)) result |= vk::AccessFlagBits::eHostRead;
        if (HasFlags(flags, AccessFlags::HostWrite)) result |= vk::AccessFlagBits::eHostWrite;
        if (HasFlags(flags, AccessFlags::MemoryRead)) result |= vk::AccessFlagBits::eMemoryRead;
        if (HasFlags(flags, AccessFlags::MemoryWrite)) result |= vk::AccessFlagBits::eMemoryWrite;
        return result;
    }

    inline vk::ImageAspectFlags ToVulkan(ImageAspect flags)
    {
        vk::ImageAspectFlags result{};
        if (HasFlags(flags, ImageAspect::Color)) result |= vk::ImageAspectFlagBits::eColor;
        if (HasFlags(flags, ImageAspect::Depth)) result |= vk::ImageAspectFlagBits::eDepth;
        if (HasFlags(flags, ImageAspect::Stencil)) result |= vk::ImageAspectFlagBits::eStencil;
        return result;
    }

    inline vk::ImageLayout ToVulkan(ImageLayout layout)
    {
        switch(layout)
        {
        case ImageLayout::Undefined: return vk::ImageLayout::eUndefined;
        case ImageLayout::General: return vk::ImageLayout::eGeneral;
        case ImageLayout::TransferSourceOptimal: return vk::ImageLayout::eTransferSrcOptimal;
        case ImageLayout::TransferDestinationOptimal: return vk::ImageLayout::eTransferDstOptimal;
        case ImageLayout::ShaderReadOnlyOptimal: return vk::ImageLayout::eShaderReadOnlyOptimal;
        case ImageLayout::ColorAttachmentOptimal: return vk::ImageLayout::eColorAttachmentOptimal;
        case ImageLayout::DepthStencilAttachmentOptimal: return vk::ImageLayout::eDepthStencilAttachmentOptimal;
        case ImageLayout::DepthStencilReadOnlyOptimal: return vk::ImageLayout::eDepthStencilReadOnlyOptimal;
        case ImageLayout::PresentSource: return vk::ImageLayout::ePresentSrcKHR;
        case ImageLayout::Preinitialized: return vk::ImageLayout::ePreinitialized;
        default: throw std::invalid_argument("Unknown image layout.");
        }
    }
}
