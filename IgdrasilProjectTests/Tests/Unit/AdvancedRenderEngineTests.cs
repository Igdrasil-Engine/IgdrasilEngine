using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics.Advanced;
using IgdrasilEngine.Engine.Graphics.Advanced.Engines;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render;
using IgdrasilEngine.Engine.Runtime.GPU;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class AdvancedRenderEngineTests
{
    private static readonly IVector2 RenderSize = new(256, 256);
    private const int PathTracingSamples = 1536;
    private const int RayTracingSamples = 1536;
    private const int MaxBounces = 12;
    private const float CameraFov = 50f;

    [Test]
    public void PathTracingEngineRendersInteriorSceneAndSavesImage()
    {
        var image = RenderOrIgnore((context, device, queue) =>
        {
            var engine = CreatePathTracingEngine(context, device, queue);
            var scene = CreateInteriorScene(queue, markLightForRayTracing: false);
            return engine.Render(scene);
        });

        var path = SaveRenderedImage("PathTracing", image);
        AssertRenderedImage(image, path, (uint)RenderSize.X, (uint)RenderSize.Y);
    }

    [Test]
    public void RayTracingEngineRendersInteriorSceneAndSavesImage()
    {
        var image = RenderOrIgnore((context, device, queue) =>
        {
            var engine = CreateRayTracingEngine(context, device, queue);
            var scene = CreateInteriorScene(queue, markLightForRayTracing: true);
            return engine.Render(scene);
        });

        var path = SaveRenderedImage("RayTracing", image);
        AssertRenderedImage(image, path, (uint)RenderSize.X, (uint)RenderSize.Y);
    }

    private static RawImage RenderOrIgnore(Func<ComputeContext, ComputeDevice, CommandQueue, RawImage> render)
    {
        try
        {
            using var context = new ComputeContext();
            using var device = new ComputeDevice(context);
            using var queue = new CommandQueue(device);
            return render(context, device, queue);
        }
        catch (ComputeException ex)
        {
            Assert.Ignore($"OpenCL is not available for this test run: {ex.Message}");
            return default;
        }
        catch (DllNotFoundException ex)
        {
            Assert.Ignore($"OpenCL native library is not available for this test run: {ex.Message}");
            return default;
        }
        catch (TypeInitializationException ex) when (ex.InnerException is DllNotFoundException inner)
        {
            Assert.Ignore($"OpenCL native library is not available for this test run: {inner.Message}");
            return default;
        }
    }

    private static PathTracingEngine CreatePathTracingEngine(
        ComputeContext context,
        ComputeDevice device,
        CommandQueue queue)
    {
        var engine = new PathTracingEngine(
            context,
            device,
            queue,
            CreateMaterialShaders(isRayTracing: false),
            [CreateEmptyPhaseShader()],
            maxBounces: MaxBounces)
        {
            ImageSize = RenderSize,
            Samples = PathTracingSamples,
            Exposure = 1.2f,
            Seed = 1,
            Fov = CameraFov,
            BackgroundColor = Colors.Black
        };

        FMatrix4x4.Translate(ref engine.CameraTransform, new FVector3(0f, -0.1f, 0.9f));
        return engine;
    }

    private static RayTracingEngine CreateRayTracingEngine(
        ComputeContext context,
        ComputeDevice device,
        CommandQueue queue)
    {
        var engine = new RayTracingEngine(
            context,
            device,
            queue,
            maxBounces: MaxBounces,
            CreateMaterialShaders(isRayTracing: true))
        {
            ImageSize = RenderSize,
            Samples = RayTracingSamples,
            Exposure = 1.2f,
            Seed = 1,
            Fov = CameraFov,
            BackgroundColor = Colors.Black
        };

        FMatrix4x4.Translate(ref engine.CameraTransform, new FVector3(0f, -0.1f, 0.9f));
        return engine;
    }

    private static RenderScene CreateInteriorScene(CommandQueue queue, bool markLightForRayTracing)
    {
        var scene = new RenderScene(queue);
        var roomTransform = FMatrix4x4.Identity;
        FMatrix4x4.Translate(ref roomTransform, new FVector3(0f, 2f, 7f));
        FMatrix4x4.Scale(ref roomTransform, new FVector3(7.5f, 5.5f, 8.5f));
        scene.AddGeometry(GeometryShape.Cube, 1, 0, 4, roomTransform, "Room");

        var lightTransform = FMatrix4x4.Identity;
        FMatrix4x4.Translate(ref lightTransform, new FVector3(0f, 4.1f, 7f));
        FMatrix4x4.Scale(ref lightTransform, new FVector3(0.8f, 0.8f, 0.8f));
        var lightId = scene.AddGeometry(GeometryShape.Sphere, 0, 0, 0, lightTransform, "Light");
        if (markLightForRayTracing)
            scene.MarkAsLight(lightId);

        var mirrorTransform = FMatrix4x4.Identity;
        FMatrix4x4.Translate(ref mirrorTransform, new FVector3(-1.35f, -2.05f, 8.55f));
        FMatrix4x4.Scale(ref mirrorTransform, new FVector3(0.75f, 0.75f, 0.75f));
        scene.AddGeometry(GeometryShape.Sphere, 2, 0, 8, mirrorTransform, "MirrorSphere");

        var glassTransform = FMatrix4x4.Identity;
        FMatrix4x4.Translate(ref glassTransform, new FVector3(1.4f, -1.65f, 8.05f));
        FMatrix4x4.Scale(ref glassTransform, new FVector3(0.95f, 0.95f, 0.95f));
        scene.AddGeometry(GeometryShape.Sphere, 3, 0, 12, glassTransform, "GlassCylinder");

        scene.AddProperties(18f, 15f, 12f, 1f);
        scene.AddProperties(0.82f, 0.84f, 0.9f, 1f);
        scene.AddProperties(0.9f, 0.43f, 1.0f, 1f);
        scene.AddProperties(1.45f, 0.32f, 0.18f, 0.05f, 1.1f, 1f);
        scene.UpdateBuffers();
        return scene;
    }

    private static SamplingShader[] CreateMaterialShaders(bool isRayTracing)
    {
        return [
            new SamplingShader(
            """
            struct Ray newRay;
            newRay.origin = hitPoint + ray.direction * 0.01f;
            newRay.direction = ray.direction;
            newRay.prev_phase_id = ray.prev_phase_id;
            newRay.phase_id = ray.phase_id;
            newRay.flags = 0;
            newRay.property_shift = ray.property_shift;
            newRay.payload = ray.payload;
            return newRay;
            """,
            """
            return (float4)(
                properties[geometry.property_shift],
                properties[geometry.property_shift + 1],
                properties[geometry.property_shift + 2],
                properties[geometry.property_shift + 3]
            );
            """),
            new SamplingShader(
            """
            float3 normal = computeNormal(hitPoint, geometry);
            if (dot(normal, ray.direction) > 0.0f)
                normal *= -1.0f;

            seed = rehash(seed, geometry.property_shift);
            float3 dir = normalize(normal + (float3)(
                (float)(seed & 0xFF) / 255.0f - 0.5f,
                (float)((seed >> 8) & 0xFF) / 255.0f - 0.5f,
                (float)((seed >> 16) & 0xFF) / 255.0f - 0.5f
            ) * 1.35f);

            if (dot(dir, normal) < 0.0f)
                dir = reflect(dir, normal);

            struct Ray newRay;
            newRay.origin = hitPoint + dir * 0.01f;
            newRay.direction = normalize(dir);
            newRay.prev_phase_id = ray.prev_phase_id;
            newRay.phase_id = ray.phase_id;
            newRay.flags = 0;
            newRay.property_shift = ray.property_shift;
            newRay.payload = ray.payload;
            return newRay;
            """,
            """
            float4 matColor = (float4)(
                properties[geometry.property_shift],
                properties[geometry.property_shift + 1],
                properties[geometry.property_shift + 2],
                properties[geometry.property_shift + 3]
            );
            return color * matColor * 0.92f;
            """),
            new SamplingShader(
            """
            float3 normal = computeNormal(hitPoint, geometry);
            if (dot(normal, ray.direction) > 0.0f)
                normal *= -1.0f;

            float3 dir = reflect(ray.direction, normal);
            struct Ray newRay;
            newRay.origin = hitPoint + dir * 0.01f;
            newRay.direction = normalize(dir);
            newRay.prev_phase_id = ray.prev_phase_id;
            newRay.phase_id = ray.phase_id;
            newRay.flags = 0;
            newRay.property_shift = ray.property_shift;
            newRay.payload = ray.payload;
            return newRay;
            """,
            """
            float4 matColor = (float4)(
                properties[geometry.property_shift],
                properties[geometry.property_shift + 1],
                properties[geometry.property_shift + 2],
                properties[geometry.property_shift + 3]
            );
            return color * matColor * 0.97f;
            """),
            new SamplingShader(
            """
            float3 normal = computeNormal(hitPoint, geometry);
            bool isInside = dot(normal, ray.direction) > 0.0f;
            float n1 = 1.0f;
            float n2 = properties[geometry.property_shift];
            struct Ray newRay;
            float accumulatedThickness = 0.0f;
            float pathDistance = distance(ray.origin, hitPoint);
            float reflectivityScale = REFLECTIVITY_SCALE;

            if (isInside) {
                normal *= -1.0f;
                n1 = properties[geometry.property_shift];
                n2 = 1.0f;
                accumulatedThickness = ray.payload.x + pathDistance;
            }

            float eta = n1 / n2;
            float cosI = clamp(-dot(normal, ray.direction), 0.0f, 1.0f);
            float sinT2 = eta * eta * (1.0f - cosI * cosI);

            float3 dir;
            float3 offsetNormal;
            bool isReflection;
            if (sinT2 > 1.0f) {
                dir = reflect(ray.direction, normal);
                offsetNormal = normal;
                isReflection = true;
            }
            else {
                float cosT = sqrt(1.0f - sinT2);
                float r0 = (n1 - n2) / (n1 + n2);
                r0 *= r0;
                float reflectProb = (r0 + (1.0f - r0) * pow(1.0f - cosI, 5.0f)) * reflectivityScale;
                reflectProb = clamp(reflectProb, 0.02f, 0.98f);

                dir = normalize(eta * ray.direction + (eta * cosI - cosT) * normal);
                offsetNormal = -normal;
                isReflection = false;
                if ((seed & 0xFFF) < reflectProb * 0xFFF) {
                    dir = reflect(ray.direction, normal);
                    offsetNormal = normal;
                    isReflection = true;
                }
            }

            if (isReflection) {
                if (isInside) {
                    newRay.phase_id = geometry.phase_id;
                    newRay.prev_phase_id = ray.prev_phase_id;
                }
                else {
                    newRay.phase_id = ray.phase_id;
                    newRay.prev_phase_id = ray.prev_phase_id;
                }
            }
            else {
                if (isInside) {
                    newRay.phase_id = ray.prev_phase_id;
                    newRay.prev_phase_id = ray.prev_phase_id;
                }
                else {
                    newRay.phase_id = geometry.phase_id;
                    newRay.prev_phase_id = ray.phase_id;
                }
            }

            newRay.origin = hitPoint + offsetNormal * 0.05f;
            newRay.direction = normalize(dir);
            newRay.flags = isReflection ? 0u : 1u;
            newRay.property_shift = ray.property_shift;
            newRay.payload = ray.payload;
            newRay.payload.x = isInside ? accumulatedThickness : 0.0f;
            return newRay;
            """.Replace("REFLECTIVITY_SCALE", isRayTracing ? "0.35f" : "1.0f"),
            """
            float thickness = max(hitRecord.ray.payload.x, 0.0f);
            float3 absorption = (float3)(
                properties[geometry.property_shift + 1],
                properties[geometry.property_shift + 2],
                properties[geometry.property_shift + 3]
            ) * properties[geometry.property_shift + 4];
            float3 transmittance = exp(-absorption * thickness);
            return color * (float4)(transmittance, properties[geometry.property_shift + 5]);
            """)
        ];
    }

    private static SamplingShader CreateEmptyPhaseShader() => new(
            """
            struct Ray newRay;
            newRay.origin = ray.origin;
            newRay.direction = ray.direction;
            newRay.prev_phase_id = ray.prev_phase_id;
            newRay.phase_id = ray.phase_id;
            newRay.flags = ray.flags;
            newRay.property_shift = ray.property_shift;
            newRay.payload = ray.payload;
            return newRay;
            """,
            "return color;");

    private static string SaveRenderedImage(string prefix, RawImage image)
    {
        var outputDirectory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "RenderedImages");
        Directory.CreateDirectory(outputDirectory);

        var fileName = $"{prefix}_{TestContext.CurrentContext.Test.Name}.png";
        var path = Path.Combine(outputDirectory, fileName);

        using var stream = File.Create(path);
        image.SavePng(stream);
        return path;
    }

    private static void AssertRenderedImage(RawImage image, string outputPath, uint width, uint height)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(image.Width, Is.EqualTo(width));
            Assert.That(image.Height, Is.EqualTo(height));
            Assert.That(image.Data, Has.Length.EqualTo(width * height * 4));
            Assert.That(image.Data.Any(static value => value > 0), Is.True, "Rendered image should contain non-zero pixels.");
            Assert.That(File.Exists(outputPath), Is.True, $"Rendered image should be saved to '{outputPath}'.");
            Assert.That(new FileInfo(outputPath).Length, Is.GreaterThan(0), "Saved PNG should not be empty.");
        }
    }
}
