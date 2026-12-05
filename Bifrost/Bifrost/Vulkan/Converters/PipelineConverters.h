#pragma once
#include "../../Core/Pipelines/GraphicsPipelineState.h"
#include <vulkan/vulkan.hpp>
#include <stdexcept>
namespace bifrost::vulkan
{
    inline vk::BlendFactor PipelineNative(BlendFactor value)
    { switch(value) {
    case BlendFactor::Zero: return vk::BlendFactor::eZero;
    case BlendFactor::One: return vk::BlendFactor::eOne;
    case BlendFactor::SourceColor: return vk::BlendFactor::eSrcColor;
    case BlendFactor::OneMinusSourceColor: return vk::BlendFactor::eOneMinusSrcColor;
    case BlendFactor::DestinationColor: return vk::BlendFactor::eDstColor;
    case BlendFactor::OneMinusDestinationColor: return vk::BlendFactor::eOneMinusDstColor;
    case BlendFactor::SourceAlpha: return vk::BlendFactor::eSrcAlpha;
    case BlendFactor::OneMinusSourceAlpha: return vk::BlendFactor::eOneMinusSrcAlpha;
    case BlendFactor::DestinationAlpha: return vk::BlendFactor::eDstAlpha;
    case BlendFactor::OneMinusDestinationAlpha: return vk::BlendFactor::eOneMinusDstAlpha;
    case BlendFactor::ConstantColor: return vk::BlendFactor::eConstantColor;
    case BlendFactor::OneMinusConstantColor: return vk::BlendFactor::eOneMinusConstantColor;
    case BlendFactor::ConstantAlpha: return vk::BlendFactor::eConstantAlpha;
    case BlendFactor::OneMinusConstantAlpha: return vk::BlendFactor::eOneMinusConstantAlpha;
    case BlendFactor::SourceAlphaSaturate: return vk::BlendFactor::eSrcAlphaSaturate;
    default: throw std::invalid_argument("Unknown blend factor."); } }
    inline vk::BlendOp PipelineNative(BlendOperation value)
    { switch(value) {
    case BlendOperation::Add: return vk::BlendOp::eAdd;
    case BlendOperation::Subtract: return vk::BlendOp::eSubtract;
    case BlendOperation::ReverseSubtract: return vk::BlendOp::eReverseSubtract;
    case BlendOperation::Min: return vk::BlendOp::eMin;
    case BlendOperation::Max: return vk::BlendOp::eMax;
    default: throw std::invalid_argument("Unknown blend operation."); } }
    inline vk::PrimitiveTopology PipelineNative(PrimitiveTopology value)
    { switch(value) {
    case PrimitiveTopology::PointList: return vk::PrimitiveTopology::ePointList;
    case PrimitiveTopology::LineList: return vk::PrimitiveTopology::eLineList;
    case PrimitiveTopology::LineStrip: return vk::PrimitiveTopology::eLineStrip;
    case PrimitiveTopology::TriangleList: return vk::PrimitiveTopology::eTriangleList;
    case PrimitiveTopology::TriangleStrip: return vk::PrimitiveTopology::eTriangleStrip;
    case PrimitiveTopology::TriangleFan: return vk::PrimitiveTopology::eTriangleFan;
    default: throw std::invalid_argument("Unknown primitive topology."); } }
}
