#pragma once
#include "../../Bifrost/Core/LogicalDevices/LogicalDevice.h"
#include "TestQueue.h"
#include "TestCommandPool.h"
#include "TestFence.h"
#include "TestSemaphore.h"
#include "TestBuffer.h"
#include "TestImage.h"
#include "TestImageView.h"
#include "TestBufferView.h"
#include "TestSampler.h"
#include "TestDescriptorSetLayout.h"
#include "TestDescriptorPool.h"
#include "TestShader.h"
#include "TestPipelineLayout.h"
#include "TestComputePipeline.h"
#include "TestGraphicsPipeline.h"

class TestLogicalDevice final : public bifrost::LogicalDevice
{
    std::vector<std::string>& _events;
protected:
    std::unique_ptr<bifrost::Shader> CreateShaderInternal(const bifrost::ShaderProperties& p) override { return std::make_unique<TestShader>(*this, p); }
    std::unique_ptr<bifrost::PipelineLayout> CreatePipelineLayoutInternal(const bifrost::PipelineLayoutProperties& p) override { return std::make_unique<TestPipelineLayout>(*this, p, _events); }
    std::unique_ptr<bifrost::ComputePipeline> CreateComputePipelineInternal(const bifrost::ComputePipelineProperties& p) override { return std::make_unique<TestComputePipeline>(*this, p, _events); }
    std::unique_ptr<bifrost::GraphicsPipeline> CreateGraphicsPipelineInternal(const bifrost::GraphicsPipelineProperties& p) override { return std::make_unique<TestGraphicsPipeline>(*this, p, _events); }
    std::unique_ptr<bifrost::ImageView> CreateImageViewInternal(const bifrost::ImageViewProperties& p) override
    { return std::make_unique<TestImageView>(*this, p, _events); }
    std::unique_ptr<bifrost::BufferView> CreateBufferViewInternal(const bifrost::BufferViewProperties& p) override
    { return std::make_unique<TestBufferView>(*this, p, _events); }
    std::unique_ptr<bifrost::Sampler> CreateSamplerInternal(const bifrost::SamplerProperties& p) override
    { return std::make_unique<TestSampler>(*this, p); }
    std::unique_ptr<bifrost::DescriptorSetLayout> CreateDescriptorSetLayoutInternal(const bifrost::DescriptorSetLayoutProperties& p) override
    { return std::make_unique<TestDescriptorSetLayout>(*this, p, _events); }
    std::unique_ptr<bifrost::DescriptorPool> CreateDescriptorPoolInternal(const bifrost::DescriptorPoolProperties& p) override
    { return std::make_unique<TestDescriptorPool>(*this, p, _events); }
    std::unique_ptr<bifrost::Buffer> CreateBufferInternal(const bifrost::BufferProperties& properties) override
    { return std::make_unique<TestBuffer>(*this, properties, _events); }
    std::unique_ptr<bifrost::Image> CreateImageInternal(const bifrost::ImageProperties& properties) override
    { return std::make_unique<TestImage>(*this, properties, _events); }
    std::unique_ptr<bifrost::CommandPool> CreateCommandPoolInternal(const bifrost::CommandPoolProperties& properties) override
    { return std::make_unique<TestCommandPool>(*this, properties, _events); }
    std::unique_ptr<bifrost::Fence> CreateFenceInternal(bool signaled) override
    { return std::make_unique<TestFence>(*this, signaled, _events); }
    std::unique_ptr<bifrost::Semaphore> CreateSemaphoreInternal(const bifrost::SemaphoreProperties& properties) override
    { return std::make_unique<TestSemaphore>(*this, properties, _events); }
public:
    std::vector<std::string> GetShaderCodeFormats() const override { return {"test-bytecode"}; }
    TestLogicalDevice(const bifrost::PhysicalDevice* parent, const char* name,
        std::vector<std::string>& events) : LogicalDevice(parent, name), _events(events)
    {
        _queues.push_back(std::make_unique<TestQueue>(this, events));
    }
    ~TestLogicalDevice() override { Release(); _events.push_back("device destroyed"); }
    void Release() override
    {
        if (getIsReleased()) return;
        LogicalDevice::Release();
        _events.push_back("device released");
    }
};
