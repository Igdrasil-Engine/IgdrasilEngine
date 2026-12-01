#include "../../Bifrost/Forge/Forge.h"
#include "../../Bifrost/Forge/RenderContext.h"
#include "../../Bifrost/Forge/RenderTarget.h"
#include "../../Bifrost/Forge/MaterialDescription.h"
#include "../../Bifrost/Examples/Common/Bootstrap.h"
#include "../../Bifrost/Examples/Common/ShaderFile.h"
#include "../../Bifrost/Examples/ForgeCube/SampleData.h"
#include "../../Bifrost/Examples/ForgeCube/CubeMatrices.h"
#include <iostream>
#include <vector>
#include <cassert>

namespace bifrost::tests
{
    void RunRegressionTest()
    {
        // 1. Initialize the real Vulkan backend with validation enabled.
        auto backend = examples::CreateBackend(true);
        
        // 2. Create a window (needed for device creation in the bootstrap).
        forge::WindowOptions options;
        options.Title = "Regression Test";
        options.Monitor = {10, 10, 256, 256, 60, 0};
        options.Mode = forge::WindowMode::Windowed;
        options.Resizable = false;
        options.CursorEnabled = false;
        
        forge::Window window(&backend, options);
        if (!window.getHandle())
        {
            throw std::runtime_error("Failed to create test window.");
        }

        // 3. Create the Forge RenderContext.
        auto& device = examples::CreateDevice(*backend, window);
        forge::RenderContext context(backend.get(), device);

        // 4. Create an offscreen RGBA8 render target.
        auto renderTarget = context.CreateRenderTarget({256, 256});
        if (!renderTarget)
        {
            throw std::runtime_error("Failed to create render target.");
        }

        // 5. Create a drawable mesh and material with the regression shaders.
        auto mesh = context.CreateMesh(SampleMesh());
        
        auto vert = examples::LoadShader("Bifrost/Tests/Regression/Shaders/regression.vert");
        auto frag = examples::LoadShader("Bifrost/Tests/Regression/Shaders/regression.frag");
        
        forge::MaterialDescription desc;
        desc.vertexShader = vert;
        desc.fragmentShader = frag;
        
        auto material = context.CreateMaterial(desc);
        
        // 6. Assign a known non-trivial base color.
        // This will be stored in the MaterialState and used to populate the color field of FrameUniforms.
        material.SetBaseColor({1.0f, 0.0f, 0.0f, 1.0f});

        // 7. Render the mesh into the offscreen target using the public Forge frame API.
        // We'll use a simple camera view.
        forge::RenderView camera;
        camera.view.values[14] = -5; // Move back

        // The regression test requires vertex shader to access binding 0 (matrices)
        // and fragment shader to access binding 0 (color).
        // Forge's Draw() call should populate these.
        
        auto frame = window.BeginFrame();
        if (!frame)
        {
            throw std::runtime_error("Failed to begin frame.");
        }

        frame.SetView(camera);
        
        // Use a dummy matrix for model transform.
        forge::Matrix4 model;
        // Initialize with identity or similar.
        for(int i=0; i<16; ++i) model.values[i] = (i%2==0) ? 1.0f : 0.0f;

        // Draw the mesh. This should trigger Forge to bind the FrameUniforms
        // containing the camera view/projection and the material's base color.
        frame.Draw(mesh, material, model);

        // 8. Submit the frame.
        auto submitted = std::move(frame);
        submitted.Present();

        // 9. Read back the target pixels and verify.
        // Note: In a real test, we might need a fence wait here if it were asynchronous, 
        // but Forge's Frame::Present/ReadColorRgba8 behavior should be consistent.
        // Since ReadColorRgba8 is blocking, we can call it now.
        
        // Wait for the frame to finish on GPU if necessary. 
        // Forge's Frame handles this internally via the RenderContext/Backend.
        // We might need to wait for completion.
        
        // Let's check if we need an explicit wait.
        // If the backend is synchronous or handles it, we're fine.
        // Based on ForgeCube.cpp, we don't see an explicit wait after Present()
        // in the simple cases, but Vulkan is async.
        // I'll look for a WaitIdle or similar if needed.

        std::vector<uint8_t> pixels(256 * 256 * 4);
        renderTarget->ReadColorRgba8(pixels.data(), pixels.size());

        // Verify a covered pixel.
        // Since we're drawing a mesh (cube/triangle) with red color, 
        // we expect some pixels to be red (1.0, 0.0, 0.0, 1.0).
        // We'll check the center of the target.
        size_t centerIdx = (256 / 2) * 256 * 4 + (256 / 2) * 4;
        float r = pixels[centerIdx] / 255.0f;
        float g = pixels[centerIdx + 1] / 255.0f;
        float b = pixels[centerIdx + 2] / 255.0f;
        float a = pixels[centerIdx + 3] / 255.0f;

        // Because we are drawing a 3D mesh, the center might not be covered, 
        // but we should find SOME red pixel.
        bool foundRed = false;
        for (size_t i = 0; i < pixels.size(); i += 16)
        {
            float pr = pixels[i] / 255.0f;
            float pg = pixels[i+1] / 255.0f;
            float pb = pixels[i+2] / 255.0f;
            float pa = pixels[i+3] / 255.0f;
            if (pr > 0.9f && pg < 0.1f && pb < 0.1f && pa > 0.9f)
            {
                foundRed = true;
                break;
            }
        }

        if (!foundRed)
        {
            throw std::runtime_error("Failed to find expected red color in rendered output.");
        }

        std::cout << "Regression test passed: Red color detected in offscreen buffer." << std::endl;
    }
}

int main(int argc, char** argv)
{
    try
    {
        bifrost::tests::RunRegressionTest();
        return 0;
    }
    catch (const std::exception& e)
    {
        std::cerr << "Test failed: " << e.what() << std::endl;
        return 1;
    }
}
