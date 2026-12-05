#pragma once
#include "../../Core/Descriptors/DescriptorType.h"
#include "../../Core/Shaders/ShaderStageFlags.h"
#include "../../Core/Images/ImageViewProperties.h"
#include "../../Core/Samplers/SamplerProperties.h"
#include "../../Core/Resources/EnumFlags.h"
#include <vulkan/vulkan.hpp>
#include <stdexcept>
namespace bifrost::vulkan
{
    inline vk::DescriptorType DescriptorNative(DescriptorType value)
    {
        switch(value) {
        case DescriptorType::Sampler: return vk::DescriptorType::eSampler;
        case DescriptorType::CombinedImageSampler: return vk::DescriptorType::eCombinedImageSampler;
        case DescriptorType::SampledImage: return vk::DescriptorType::eSampledImage;
        case DescriptorType::StorageImage: return vk::DescriptorType::eStorageImage;
        case DescriptorType::UniformTexelBuffer: return vk::DescriptorType::eUniformTexelBuffer;
        case DescriptorType::StorageTexelBuffer: return vk::DescriptorType::eStorageTexelBuffer;
        case DescriptorType::UniformBuffer: return vk::DescriptorType::eUniformBuffer;
        case DescriptorType::StorageBuffer: return vk::DescriptorType::eStorageBuffer;
        case DescriptorType::UniformBufferDynamic: return vk::DescriptorType::eUniformBufferDynamic;
        case DescriptorType::StorageBufferDynamic: return vk::DescriptorType::eStorageBufferDynamic;
        case DescriptorType::InputAttachment: return vk::DescriptorType::eInputAttachment;
        default: throw std::invalid_argument("Unknown DescriptorType.");
        }
    }

    inline vk::ImageViewType DescriptorNative(ImageViewType value)
    {
        switch(value) {
        case ImageViewType::Image1D: return vk::ImageViewType::e1D;
        case ImageViewType::Image2D: return vk::ImageViewType::e2D;
        case ImageViewType::Image3D: return vk::ImageViewType::e3D;
        case ImageViewType::Cube: return vk::ImageViewType::eCube;
        case ImageViewType::Image1DArray: return vk::ImageViewType::e1DArray;
        case ImageViewType::Image2DArray: return vk::ImageViewType::e2DArray;
        case ImageViewType::CubeArray: return vk::ImageViewType::eCubeArray;
        default: throw std::invalid_argument("Unknown ImageViewType.");
        }
    }

    inline vk::ComponentSwizzle DescriptorNative(ComponentSwizzle value)
    {
        switch(value) {
        case ComponentSwizzle::Identity: return vk::ComponentSwizzle::eIdentity;
        case ComponentSwizzle::Zero: return vk::ComponentSwizzle::eZero;
        case ComponentSwizzle::One: return vk::ComponentSwizzle::eOne;
        case ComponentSwizzle::R: return vk::ComponentSwizzle::eR;
        case ComponentSwizzle::G: return vk::ComponentSwizzle::eG;
        case ComponentSwizzle::B: return vk::ComponentSwizzle::eB;
        case ComponentSwizzle::A: return vk::ComponentSwizzle::eA;
        default: throw std::invalid_argument("Unknown ComponentSwizzle.");
        }
    }

    inline vk::Filter DescriptorNative(Filter value)
    {
        switch(value) {
        case Filter::Nearest: return vk::Filter::eNearest;
        case Filter::Linear: return vk::Filter::eLinear;
        default: throw std::invalid_argument("Unknown Filter.");
        }
    }

    inline vk::SamplerAddressMode DescriptorNative(SamplerAddressMode value)
    {
        switch(value) {
        case SamplerAddressMode::Repeat: return vk::SamplerAddressMode::eRepeat;
        case SamplerAddressMode::MirroredRepeat: return vk::SamplerAddressMode::eMirroredRepeat;
        case SamplerAddressMode::ClampToEdge: return vk::SamplerAddressMode::eClampToEdge;
        case SamplerAddressMode::ClampToBorder: return vk::SamplerAddressMode::eClampToBorder;
        case SamplerAddressMode::MirrorClampToEdge: return vk::SamplerAddressMode::eMirrorClampToEdge;
        default: throw std::invalid_argument("Unknown SamplerAddressMode.");
        }
    }

    inline vk::CompareOp DescriptorNative(CompareOperation value)
    {
        switch(value) {
        case CompareOperation::Never: return vk::CompareOp::eNever;
        case CompareOperation::Less: return vk::CompareOp::eLess;
        case CompareOperation::Equal: return vk::CompareOp::eEqual;
        case CompareOperation::LessOrEqual: return vk::CompareOp::eLessOrEqual;
        case CompareOperation::Greater: return vk::CompareOp::eGreater;
        case CompareOperation::NotEqual: return vk::CompareOp::eNotEqual;
        case CompareOperation::GreaterOrEqual: return vk::CompareOp::eGreaterOrEqual;
        case CompareOperation::Always: return vk::CompareOp::eAlways;
        default: throw std::invalid_argument("Unknown CompareOperation.");
        }
    }

    inline vk::BorderColor DescriptorNative(BorderColor value)
    {
        switch(value) {
        case BorderColor::FloatTransparentBlack: return vk::BorderColor::eFloatTransparentBlack;
        case BorderColor::IntTransparentBlack: return vk::BorderColor::eIntTransparentBlack;
        case BorderColor::FloatOpaqueBlack: return vk::BorderColor::eFloatOpaqueBlack;
        case BorderColor::IntOpaqueBlack: return vk::BorderColor::eIntOpaqueBlack;
        case BorderColor::FloatOpaqueWhite: return vk::BorderColor::eFloatOpaqueWhite;
        case BorderColor::IntOpaqueWhite: return vk::BorderColor::eIntOpaqueWhite;
        default: throw std::invalid_argument("Unknown BorderColor.");
        }
    }

    inline vk::ShaderStageFlags DescriptorNative(ShaderStageFlags stages)
    {
        vk::ShaderStageFlags result{};
        if (HasFlags(stages, ShaderStageFlags::Vertex)) result |= vk::ShaderStageFlagBits::eVertex;
        if (HasFlags(stages, ShaderStageFlags::TessellationControl)) result |= vk::ShaderStageFlagBits::eTessellationControl;
        if (HasFlags(stages, ShaderStageFlags::TessellationEvaluation)) result |= vk::ShaderStageFlagBits::eTessellationEvaluation;
        if (HasFlags(stages, ShaderStageFlags::Geometry)) result |= vk::ShaderStageFlagBits::eGeometry;
        if (HasFlags(stages, ShaderStageFlags::Fragment)) result |= vk::ShaderStageFlagBits::eFragment;
        if (HasFlags(stages, ShaderStageFlags::Compute)) result |= vk::ShaderStageFlagBits::eCompute;
        return result;
    }
}
