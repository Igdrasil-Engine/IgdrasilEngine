#pragma once
#include <stdint.h>
#ifdef _WIN32
#ifdef BIFROST_FORGE_EXPORTS
#define BF_FORGE_API __declspec(dllexport)
#else
#define BF_FORGE_API __declspec(dllimport)
#endif
#define BF_FORGE_CALL __cdecl
#else
#define BF_FORGE_API __attribute__((visibility("default")))
#define BF_FORGE_CALL
#endif
#ifdef __cplusplus
extern "C" {
#endif
// ABI v1: opaque uint64 handles, NUL-terminated UTF-8 strings, fixed-width integers, float arrays.
// Status 0 = success. No C++ exception crosses this interface. Inputs are copied.
BF_FORGE_API uint32_t BF_FORGE_CALL bfForgeAbiVersion(void);
BF_FORGE_API const char* BF_FORGE_CALL bfForgeLastError(void);
BF_FORGE_API void BF_FORGE_CALL bfForgeRelease(uint64_t handle);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDrainReleases(void);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateContext(uint32_t backend, int32_t validation, uint64_t* result);
// Additive ABI v1 entry: copied, case-sensitive GPU-name substring, selected when opening the first window.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateContextWithDevice(uint32_t backend, int32_t validation, const char* deviceName, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeOpenWindow(uint64_t context, const char* title, uint32_t width, uint32_t height,
    uint32_t framesInFlight, int32_t resizable, int32_t vsync, uint64_t* result);
// presentMode: -1 automatic; 0 Immediate; 1 Mailbox; 2 FIFO; 3 FIFO relaxed. Explicit modes never fall back.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeOpenWindowWithPresentMode(uint64_t context, const char* title, uint32_t width, uint32_t height,
    uint32_t framesInFlight, int32_t resizable, int32_t vsync, int32_t presentMode, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeOpenWindowConfigured(uint64_t context, const char* title, uint32_t width, uint32_t height,
    uint32_t framesInFlight, int32_t resizable, int32_t vsync, int32_t presentMode, uint32_t preferredImageCount, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeUpdateWindow(uint64_t window, int32_t* open);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCloseWindow(uint64_t window);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeResizeWindow(uint64_t window, uint32_t width, uint32_t height);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeMinimizeWindow(uint64_t window, int32_t minimized);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeBeginFrame(uint64_t window, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateMesh(uint64_t context, const void* vertices, uint64_t vertexCount,
    const uint32_t* indices, uint64_t indexCount, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateTexture(uint64_t context, uint32_t width, uint32_t height,
    int32_t srgb, const uint8_t* pixels, uint64_t length, uint64_t* result);
// Replaces all pixels while preserving the texture's original width, height and color-space.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeUpdateTexture(uint64_t texture, uint32_t width, uint32_t height,
    int32_t srgb, const uint8_t* pixels, uint64_t length);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateMaterial(uint64_t context, const char* vertexFormat, const uint8_t* vertexCode,
    uint64_t vertexLength, const char* fragmentFormat, const uint8_t* fragmentCode, uint64_t fragmentLength, uint64_t* result);
// Additive ABI v1 entry. The final flags select depth testing, depth writes and premultiplied-alpha blending.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateMaterialConfigured(uint64_t context, const char* vertexFormat, const uint8_t* vertexCode,
    uint64_t vertexLength, const char* fragmentFormat, const uint8_t* fragmentCode, uint64_t fragmentLength,
    int32_t depthTest, int32_t depthWrite, int32_t premultipliedAlphaBlend, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetTexture(uint64_t material, uint64_t texture);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetBaseColor(uint64_t material, const float* rgba);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetView(uint64_t frame, const float* matrix, float fov, float nearPlane, float farPlane, const float* clearColor);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDraw(uint64_t frame, uint64_t mesh, uint64_t material, const float* matrix);
// uvTransform is scale.x, scale.y, offset.x, offset.y and is applied by shaders that declare it.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDrawWithUv(uint64_t frame, uint64_t mesh, uint64_t material, const float* matrix, const float* uvTransform);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgePresent(uint64_t frame);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCancel(uint64_t frame);
#ifdef __cplusplus
}
#endif
