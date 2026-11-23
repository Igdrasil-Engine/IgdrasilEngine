#include "Fixtures/TestBackend.h"
#include "Fixtures/TestWindowData.h"
#include <iostream>
#include <stdexcept>
#include <type_traits>

using namespace bifrost;
void RunCommandTests();
void RunMemoryTests();
void RunDescriptorTests();
void RunPipelineTests();
void RunFrameTests();
#ifdef BIFROST_VULKAN_TESTS
void RunVulkanCommandTests();
void RunVulkanFrameTests();
#endif

static_assert(!std::is_copy_constructible_v<PhysicalDevice>);
static_assert(!std::is_move_constructible_v<LogicalDevice>);
static_assert(!std::is_copy_constructible_v<Queue>);
static_assert(!std::is_move_constructible_v<SwapChain>);
static_assert(!std::is_copy_constructible_v<BackendWindowData>);

void Check(bool condition, const char* message)
{
    if (!condition) throw std::runtime_error(message);
}

template<typename Exception, typename Action>
void ExpectThrow(Action action, const char* message)
{
    try { action(); }
    catch (const Exception&) { return; }
    throw std::runtime_error(message);
}

void DeviceDestructionPreservesTypesAndReleasesDependents()
{
    std::vector<std::string> events;
    TestBackend backend(events);
    const auto devices = backend.getPhysicalDevices();
    Check(dynamic_cast<TestPhysicalDevice*>(devices.front()) != nullptr, "Physical device was sliced.");
    Check(devices.front() == backend.getPhysicalDevices().front(), "Enumeration changed device identity.");
    std::string name = "render";
    LogicalDeviceProperties properties{};
    properties.name = name.c_str();
    auto& device = backend.CreateLogicalDevice(properties);
    name = "changed";
    Check(std::string(device.getName()) == "render", "Device name was not owned.");
    Check(dynamic_cast<TestLogicalDevice*>(&device) != nullptr, "Logical device was sliced.");
    Check(dynamic_cast<TestQueue*>(device.getQueues().front()) != nullptr, "Queue was sliced.");
    std::string lookup = "render";
    Check(&backend.GetLogicalDevice(lookup.c_str()) == &device, "Names must compare by content.");
    properties.name = lookup.c_str();
    ExpectThrow<std::invalid_argument>([&] { backend.CreateLogicalDevice(properties); }, "Duplicate names accepted.");
    TestWindowData window(&backend, events);
    auto& chain = window.CreateSwapChain(device);
    Check(dynamic_cast<TestSwapChain*>(&chain) != nullptr, "Swap chain was sliced.");
    backend.DestroyLogicalDevice(lookup.c_str());
    Check(chain.getIsReleased() && chain.getDevice() == nullptr, "Swap chain retained destroyed device.");
    Check(events == std::vector<std::string>{"swap chain released", "queue released", "device released", "device destroyed"},
        "Device dependents were released in the wrong order.");
    chain.Release();
    window.Close();
    window.Close();
    Check(events.size() == 5, "Repeated cleanup was not idempotent.");
    ExpectThrow<std::out_of_range>([&] { backend.GetLogicalDevice("render"); }, "Destroyed device remained registered.");
}

void ShutdownClosesWindowsBeforeDestroyingDevices()
{
    std::vector<std::string> events;
    TestBackend backend(events);
    TestWindowData window(&backend, events);
    LogicalDeviceProperties properties{};
    properties.name = "render";
    auto& device = backend.CreateLogicalDevice(properties);
    window.CreateSwapChain(device);
    backend.Shutdown();
    Check(events == std::vector<std::string>{"swap chain released", "window closed", "queue released", "device released", "device destroyed"},
        "Backend shutdown violated resource dependency order.");
    Check(window.getSwapChains().empty() && backend.getPhysicalDevices().empty(), "Shutdown retained resources.");
    backend.Shutdown();
    window.Close();
    Check(events.size() == 5, "Repeated shutdown released resources twice.");
}

void ReleasedDevicesRejectNewDependentsAndForeignHandles()
{
    std::vector<std::string> events;
    TestBackend first(events), second(events);
    ExpectThrow<std::invalid_argument>([&] { first.SetPreferredPhysicalDevice(second.getPhysicalDevices().front()); },
        "Foreign physical device accepted.");
    LogicalDeviceProperties properties{};
    properties.name = "render";
    auto& device = first.CreateLogicalDevice(properties);
    ExpectThrow<std::invalid_argument>([&] { second.DestroyLogicalDevice(device); }, "Foreign logical device accepted.");
    device.Release();
    ExpectThrow<std::logic_error>([&] { TestSwapChain chain(device, events); }, "Released device accepted a swap chain.");
    const auto count = events.size();
    device.Release();
    Check(events.size() == count, "Repeated device release was not idempotent.");
}

void BackendDestructionDetachesSurvivingWindowData()
{
    std::vector<std::string> events;
    auto backend = std::make_unique<TestBackend>(events);
    TestWindowData window(backend.get(), events);
    LogicalDeviceProperties properties{};
    properties.name = "render";
    window.CreateSwapChain(backend->CreateLogicalDevice(properties));
    backend.reset();
    Check(events == std::vector<std::string>{"swap chain released", "window closed", "queue released", "device released", "device destroyed"},
        "Backend destruction did not release dependent resources.");
    window.Close();
    Check(events.size() == 5, "Surviving window accessed its destroyed backend.");
}

int main(int argc, char** argv)
{
    try
    {
#ifdef BIFROST_VULKAN_TESTS
        if (argc == 2 && std::string(argv[1]) == "--vulkan-frames-only")
        {
            RunVulkanFrameTests();
            return 0;
        }
#endif
        DeviceDestructionPreservesTypesAndReleasesDependents();
        ShutdownClosesWindowsBeforeDestroyingDevices();
        ReleasedDevicesRejectNewDependentsAndForeignHandles();
        BackendDestructionDetachesSurvivingWindowData();
        RunCommandTests();
        RunMemoryTests();
        RunDescriptorTests();
        RunPipelineTests();
        RunFrameTests();
#ifdef BIFROST_VULKAN_TESTS
        RunVulkanCommandTests();
        RunVulkanFrameTests();
#endif
        std::cout << "27 Bifrost native test scenarios passed.\n";
        return 0;
    }
    catch (const std::exception& e)
    {
        std::cerr << e.what() << '\n';
        return 1;
    }
}
