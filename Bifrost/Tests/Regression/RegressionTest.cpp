#include "../../Bifrost/Forge/Forge.h"
#include "../../Bifrost/Forge/RenderContext.h"
#include "../../Bifrost/Forge/RenderTarget.h"
#include "../../Bifrost/Forge/MaterialDescription.h"
#include "../../Bifrost/Forge/Matrix4.h"
#include "../../Examples/Common/Bootstrap.h"
#include "../../Examples/Common/ShaderFile.h"
#include "../../Examples/ForgeCube/SampleData.h"
#include <iostream>
#include <vector>
#include <cassert>
#include <array>

namespace bifrost::tests
{
    void RunRegressionTest()
    {
        // 1. Initialize the real Vulkan backend with validation enabled.
        auto backend = examples::CreateBackend(true);
        
        // 2. Create a window (needed for device creation in the bootstrap).
        forge::WindowOptions options{};
        options.title = "Regression Test";
        options.monitorIndex = 0;
        options.mode = bifrost::WindowMode::Windowed;
        options.resizable = false;
        
        forge::RenderContext context(std::move(backend), examples::CreateDevice);
        forge::RenderWindow window = context.OpenWindow(options);

        // 3. Create an offscreen RGBA8 render target.
        auto renderTarget = context.CreateRenderTarget({256, 256});
        if (!renderTarget)
        {
            throw std::runtime_error("Failed to create render target.");
        }

        // 4. Create a drawable mesh and material with the regression shaders.
        auto mesh = context.CreateMesh(SampleMesh());
        
        auto vert = examples::LoadShader("regression.vert.spv");
        auto frag = examples::LoadShader("regression.frag.spv");
        
        forge::MaterialDescription desc;
        desc.vertexShader = vert;
        desc.fragmentShader = frag;
        
        auto material = context.CreateMaterial(desc);
        
        // 5. Assign a known non-trivial base color.
        // Test 1: Red
        material.SetBaseColor({1.0f, 0.0f, 0.0f, 1.0f});

        // 6. Render the mesh into the offscreen target using the public Forge frame api.
        forge::Frame frame = window.BeginFrame();
        if (!frame) throw std::runtime_error("Failed to begin frame.");
        
        frame.BeginPass(&renderTarget);
        frame.Draw(mesh, material, forge::Matrix4{});
        frame.EndPass();
        frame.Present();

        // 7. Read back the target pixels and verify.
        std::vector<uint8_t> pixels(256 * 256 * 4);
        renderTarget.ReadColorRgba8(pixels.data(), pixels.size());

        // Verify a covered pixel.
        // For UNORM8: R=255, G=0, B=0, A=255
        bool foundRed = false;
        for (size_t i = 0; i < pixels.size(); i += 4)
        {
            if (pixels[i] > 200 && pixels[i+1] < 50 && pixels[i+2] < 50 && pixels[i+3] > 200)
            {
                foundRed = true;
                break;
            }
        }

        if (!foundRed)
        {
            throw std::runtime_error("Failed to find expected red color in rendered output.");
        }

        // Test 2: Green
        material.SetBaseColor({0.0f, 1.0f, 0.0f, 1.0f});
        frame = window.BeginFrame();
        if (!frame) throw std::runtime_error("Failed to begin frame.");
        frame.BeginPass(&renderTarget);
        frame.Draw(mesh, material, forge::Matrix4{});
        frame.EndPass();
        frame.Present();

        renderTarget.ReadColorRgba8(pixels.data(), pixels.size());

        bool foundGreen = false;
        for (size_t i = 0; i < pixels.size(); i += 4)
        {
            if (pixels[i] < 50 && pixels[i+1] > 200 && pixels[i+2] < 50 && pixels[i+3] > 200)
            {
                foundGreen = true;
                break;
            }
        }

        if (!foundGreen)
        {
            throw std::runtime_error("Failed to find expected green color in rendered output.");
        }

        std::cout << "Regression test passed: Red and Green colors detected in offscreen buffer." << std::endl;
    }
}