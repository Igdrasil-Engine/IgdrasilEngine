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
// Requires an opened window. UUID outputs are 16 raw Khronos bytes each. Flags:
// 1 = exportable optimal-tiling RGBA8 UNORM sampled/storage image, 2 = exportable binary semaphore.
// OS opaque handles (Win32 NT handles / Linux FDs). Vulkan capability is not an OpenCL compatibility guarantee.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeGetDeviceInteropInfo(uint64_t context, uint8_t* deviceUuid, uint8_t* driverUuid, uint32_t* flags);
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
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeOpenWindowAppearance(uint64_t context, const char* title, uint32_t width, uint32_t height, uint32_t framesInFlight, int32_t resizable, int32_t vsync, int32_t presentMode, uint32_t preferredImageCount, int32_t mode, int32_t border, int32_t state, int32_t x, int32_t y, int32_t monitorIndex, int32_t refreshRate, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeUpdateWindow(uint64_t window, int32_t* open);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCloseWindow(uint64_t window);
// Additive ABI v1 entries: unlimited cursor motion, with position restored on release/focus loss.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetCursorCaptured(uint64_t window, int32_t captured);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeGetCursorCaptured(uint64_t window, int32_t* captured);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeResizeWindow(uint64_t window, uint32_t width, uint32_t height);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeMinimizeWindow(uint64_t window, int32_t minimized);
// Writes up to capacity events of { uint32 type; int32 code; int32 action; double x; double y; } and returns count.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDrainWindowInput(uint64_t window, void* events, uint32_t capacity, uint32_t* count);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeBeginFrame(uint64_t window, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateMesh(uint64_t context, const void* vertices, uint64_t vertexCount,
    const uint32_t* indices, uint64_t indexCount, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateInstanceBuffer(uint64_t context, const void* instances, uint64_t count, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateTexture(uint64_t context, uint32_t width, uint32_t height,
    int32_t srgb, const uint8_t* pixels, uint64_t length, uint64_t* result);
// Replaces all pixels while preserving the texture's original width, height and color-space.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeUpdateTexture(uint64_t texture, uint32_t width, uint32_t height,
    int32_t srgb, const uint8_t* pixels, uint64_t length);
// External textures are linear RGBA8, single publication, same creating-thread affinity.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateExternalTexture(uint64_t context, uint32_t width, uint32_t height, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeRetainTexture(uint64_t texture, uint64_t* result);
// Exported OS handles remain caller-owned. Linux CL import must consume duplicates, not these originals.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeExportExternalTexture(uint64_t texture, intptr_t* memory, intptr_t* toCompute,
    intptr_t* toGraphics, uint32_t* width, uint32_t* height);
// Caller must have submitted CL memory release and compute semaphore signal before publishing.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgePublishExternalTexture(uint64_t texture);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateMaterial(uint64_t context, const char* vertexFormat, const uint8_t* vertexCode,
    uint64_t vertexLength, const char* fragmentFormat, const uint8_t* fragmentCode, uint64_t fragmentLength, uint64_t* result);
// Additive ABI v1 entry. The final flags select depth testing, depth writes and premultiplied-alpha blending.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateMaterialConfigured(uint64_t context, const char* vertexFormat, const uint8_t* vertexCode,
    uint64_t vertexLength, const char* fragmentFormat, const uint8_t* fragmentCode, uint64_t fragmentLength,
    int32_t depthTest, int32_t depthWrite, int32_t premultipliedAlphaBlend, int32_t instanced, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetTexture(uint64_t material, uint64_t texture);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetDrawIdentity(uint64_t frame, uint32_t objectId, uint32_t materialId);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateInstanceBufferWithIds(uint64_t context, const void* instances, const uint32_t* ids, uint64_t count, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetIdTexture(uint64_t material, uint64_t texture);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDispatchWithIds(uint64_t frame, uint64_t program, uint64_t target, uint32_t x, uint32_t y, uint32_t z, uint32_t index, uint64_t color, uint64_t depth, uint64_t ids);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeTextureColorFormat(uint64_t texture, uint32_t* format);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeReadRenderTargetColorUint32(uint64_t target, uint32_t index, uint8_t* destination, uint64_t length);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetMaterialParameters(uint64_t owner, const uint8_t* data, uint32_t length);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetComputeParameters(uint64_t owner, const uint8_t* data, uint32_t length);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetMaterialTextureParameter(uint64_t owner, uint32_t index, uint64_t texture);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetComputeTextureParameter(uint64_t owner, uint32_t index, uint64_t texture);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetBaseColor(uint64_t material, const float* rgba);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetView(uint64_t frame, const float* matrix, float fov, float nearPlane, float farPlane, const float* clearColor);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDraw(uint64_t frame, uint64_t mesh, uint64_t material, const float* matrix);
// uvTransform is scale.x, scale.y, offset.x, offset.y and is applied by shaders that declare it.
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDrawWithUv(uint64_t frame, uint64_t mesh, uint64_t material, const float* matrix, const float* uvTransform);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDrawInstanced(uint64_t frame, uint64_t mesh, uint64_t material, uint64_t instances);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDrawInstancedTransformed(uint64_t frame, uint64_t mesh, uint64_t material, uint64_t instances, const float* matrix);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDrawInstancedPrefix(uint64_t frame, uint64_t mesh, uint64_t material, uint64_t instances, const float* matrix, uint32_t count);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgePresent(uint64_t frame);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCancel(uint64_t frame);
// Additive render-pass ABI. All enums are uint32 and all structures have natural 4-byte alignment.
typedef struct BFForgeStencilFace { uint32_t fail, pass, depthFail, compare, readMask, writeMask, reference; } BFForgeStencilFace;
typedef struct BFForgeDepthStencil {
    uint32_t depthTest, depthWrite, depthCompare, stencilTest;
    BFForgeStencilFace front, back;
    uint32_t depthBoundsTest; float minDepthBounds, maxDepthBounds; uint32_t usesDepthTexture;
} BFForgeDepthStencil;
typedef struct BFForgePassOptions {
    uint32_t colorLoad, depthLoad, stencilLoad, colorStore, depthStore, stencilStore;
    float clearDepth; uint32_t clearStencil;
} BFForgePassOptions;
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateRenderTarget(uint64_t context, uint32_t width, uint32_t height, uint32_t colorFormat, uint32_t depthFormat, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeRenderTargetTexture(uint64_t target, uint32_t depth, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeReadRenderTargetRgba8(uint64_t target, uint8_t* destination, uint64_t length);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeBeginPass(uint64_t frame, uint64_t target, const BFForgePassOptions* options);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeEndPass(uint64_t frame);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeSetDepthTexture(uint64_t material, uint64_t texture);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateStorageTarget(uint64_t context, uint32_t width, uint32_t height, const uint32_t* colors, uint32_t colorCount, uint32_t depthFormat, uint32_t samples, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateComputeProgram(uint64_t context, const char* format, const uint8_t* code, uint64_t length, uint32_t outputFormat, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeDispatch(uint64_t frame, uint64_t program, uint64_t target, uint32_t x, uint32_t y, uint32_t z, uint32_t colorIndex, uint64_t inputColor, uint64_t inputDepth);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateRenderTargetMulti(uint64_t context, uint32_t width, uint32_t height, const uint32_t* colors, uint32_t colorCount, uint32_t depthFormat, uint32_t samples, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeRenderTargetColorTexture(uint64_t target, uint32_t index, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeReadRenderTargetColorRgba8(uint64_t target, uint32_t index, uint8_t* destination, uint64_t length);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateMaterialForTargets(uint64_t context, const char* vf, const uint8_t* vc, uint64_t vl,
    const char* ff, const uint8_t* fc, uint64_t fl, const BFForgeDepthStencil* state, int32_t blend, int32_t instanced,
    uint32_t colorCount, uint32_t samples, uint64_t* result);
BF_FORGE_API int32_t BF_FORGE_CALL bfForgeCreateMaterialDepthStencil(uint64_t context, const char* vertexFormat, const uint8_t* vertexCode,
    uint64_t vertexLength, const char* fragmentFormat, const uint8_t* fragmentCode, uint64_t fragmentLength,
    const BFForgeDepthStencil* state, int32_t premultipliedAlphaBlend, int32_t instanced, uint64_t* result);
#ifdef __cplusplus
}
#endif
