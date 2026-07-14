// using IgdrasilEngine.Engine;
// using IgdrasilEngine.Engine.ECS;
// using IgdrasilEngine.Engine.Graphics;
// using IgdrasilEngine.Engine.Graphics.Drawables;
// using IgdrasilEngine.Engine.Graphics.Projections;
// using IgdrasilEngine.Engine.Graphics.Structures;
// using IgdrasilEngine.Engine.Math.Vectors;
// using IgdrasilEngine.Engine.Render.Components;
// using IgdrasilEngine.Engine.Render.Systems;
// using IgdrasilEngine.Engine.SceneManagement;
// using IgdrasilLogging.Engine.Logging;
// using Silk.NET.OpenGL;
//
// OpenGL.Initialize();
// Igdrasil.LogLevel = LoggingLevel.Default;
// var windowOptions = WindowOptions.Default;
// windowOptions.VSync = false;
// Igdrasil.InitializeWindow(windowOptions, onlyLatestLog: false);
// Igdrasil.LoadShader("Unlit", [
//     new ShaderScript(
//         ShaderType.VertexShader, 
//         """
//         #version 330 core
//         
//         layout(location = 0) in vec3 Position;
//         layout(location = 1) in vec2 UV;
//         
//         uniform mat4 world_to_view;
//         uniform mat4 object_to_world;
//         
//         out vec2 uv;
//         
//         void main(void)
//         {
//             uv = UV;
//             mat4 object_to_view = transpose(object_to_world * world_to_view);
//             vec4 pos = object_to_view * vec4(Position, 1.0);
//             gl_Position = pos / pos.w;
//         }                                                      
//         """),
//     new ShaderScript(
//         ShaderType.FragmentShader, 
//         """
//         #version 330
//         
//         out vec4 outputColor;
//         
//         in vec2 uv;
//         
//         uniform vec4 color;
//         uniform sampler2D tex;
//         
//         void main()
//         {
//             outputColor = texture(tex, uv) * color;
//         }                                      
//         """),
// ]);
// Igdrasil.LoadTexture("coin", new RawImage(File.OpenRead("Tiles/tile_0093.png")));
// Igdrasil.LoadTexture("hive", new RawImage(File.OpenRead("Tiles/tile_0094.png")));
// SceneManager.Initialize();
// var scene = new Scene();
// var cameraCollection = new Collection(false);
// cameraCollection.Systems.Add(new CameraProcessor());
// var camera = new Entity();
// camera.AddComponent(new Transform());
// camera.AddComponent(new Camera
// {
//     Viewport = new Viewport(CameraProjections.Perspective, new IVector2(1280, 720), 1, 0.1f, 100)
// });
// cameraCollection.Entities.Add(camera);
//
// scene.Collections.Add("camera", cameraCollection);
// scene.Systems.Add(new Renderer());
// // scene.Systems.Add(new Rotor());
//
// var entity = new Entity();
// entity.AddComponent(new Transform
// {
//     Position = new FVector3(0.1f, 0.1f, 1f)
// });
// entity.AddComponent(new SingleMaterialRenderData
// {
//     Layer = RenderLayer.Transparent,
//     Drawable = new Sprite
//     {
//         TextureName = "coin"
//     },
//     Material = new Material("Unlit")
// });
// scene.Entities.Add(entity);
// entity = new Entity();
// entity.AddComponent(new Transform
// {
//     Position = new FVector3(2f, 2f, 2f)
// });
// entity.AddComponent(new SingleMaterialRenderData
// {
//     Layer = RenderLayer.Transparent,
//     Drawable = new Sprite
//     {
//         TextureName = "hive"
//     },
//     Material = new Material("Unlit")
// });
// scene.Entities.Add(entity);
//
// SceneManager.Add("test", scene);
// Igdrasil.OnLoad += () => SceneManager.Load("test");
// Igdrasil.Start(false, false);
// //
// // var engine = new PathTracingEngine([
// //     new SamplingShader( // Emit
// //         "", 
// //         """
// //         return (float4)(
// //             properties[geometry.property_shift],
// //             properties[geometry.property_shift + 1],
// //             properties[geometry.property_shift + 2],
// //             properties[geometry.property_shift + 3]
// //         );
// //         """),
// //     new SamplingShader( // Diffuse
// //         """
// //         float3 normal = computeNormal(hitPoint, geometry);
// //         float3 dir = (float3)(
// //             (float)(seed & 0xFF) / 0xFF - 0.5f,
// //             (float)((seed >> 8) & 0xFF) / 0xFF - 0.5f,
// //             (float)((seed >> 16) & 0xFF) / 0xFF - 0.5f
// //         );
// //         dir *= -dot(normal, dir) * dot(normal, ray.direction);
// //         dir = normalize(dir);
// //         //printf("dir(%f %f %f)\n", dir.x, dir.y, dir.z);
// //         struct Ray newRay;
// //         newRay.origin = hitPoint + dir * 1e-5f;
// //         newRay.direction = dir;
// //         newRay.phase_id = ray.phase_id;
// //         return newRay;
// //         """,
// //         """
// //         float4 matColor = (float4)(
// //             properties[geometry.property_shift],
// //             properties[geometry.property_shift + 1],
// //             properties[geometry.property_shift + 2],
// //             properties[geometry.property_shift + 3]
// //         );
// //         return color * matColor * 0.97f;
// //         """
// //     ),
// //     new SamplingShader( // Refraction
// //         """
// //         float3 normal = computeNormal(hitPoint, geometry);
// //         float n1 = 1, n2 = 1;
// //         struct Ray newRay;
// //         if (dot(normal, ray.direction) > 0) {
// //             n2 = properties[geometry.property_shift];
// //             newRay.phase_id = newRay.prev_phase_id;
// //         }
// //         else {
// //             n1 = properties[geometry.property_shift];
// //             newRay.phase_id = geometry.phase_id;
// //             newRay.prev_phase_id = ray.phase_id;
// //         }
// //             
// //         float3 refracted = refract(ray.direction, normal, n1, n2);
// //         float3 dir = refracted;
// //         float coef = reflectionCoefficientCombined(
// //             ray.direction,
// //             normal,
// //             refracted,
// //             n1, n2
// //         );
// //         if ((seed & 0xFFF) < coef * 0xFFF)
// //             dir = reflect(ray.direction, normal);
// //         
// //         newRay.origin = hitPoint + dir * 1e-5f;
// //         newRay.direction = dir;
// //         return newRay;
// //         """,
// //         """
// //         float4 matColor = (float4)(
// //             properties[geometry.property_shift + 1],
// //             properties[geometry.property_shift + 2],
// //             properties[geometry.property_shift + 3],
// //             properties[geometry.property_shift + 4]
// //         );
// //         return color * matColor * 0.97f;
// //         """
// //     )
// // ], [
// //     new SamplingShader("", ""),
// //     new SamplingShader(
// //         """
// //         float dst = distance(ray.origin, hitPoint);
// //         float force = 0.1f;
// //         float scatteringProb = 1 - pow(1 - force, dst);
// //         
// //         struct Ray newRay;
// //         newRay.direction = ray.direction;
// //         newRay.origin = ray.origin;
// //         newRay.phase_id = ray.phase_id;
// //         if ((seed & 0xFF) < scatteringProb * 0xFF) {
// //             float t = (float)((seed >> 8) & 0xFF) / 0xFF;
// //             if (scatteringProb == 1) t = 0;
// //             else t = log(1 - t) / log(1 - scatteringProb);
// //             newRay.origin = ray.origin + (hitPoint -  ray.origin) * t;
// //             seed = rehash(seed, (uint)dst);
// //             newRay.direction = (float3)(
// //                 (float)((seed >> 8) & 0xFF) / 0xFF - 0.5f,
// //                 (float)((seed >> 16) & 0xFF) / 0xFF - 0.5f,
// //                 (float)((seed >> 24) & 0xFF) / 0xFF - 0.5f
// //             );
// //         }
// //         return newRay;
// //         """,
// //         ""
// //     ) 
// // ], 16)
// // {
// //     Samples = 1024 * 4,
// //     Exposure = 3 * 5
// // };
// // FMatrix4x4.Translate(ref engine.CameraTransform, FVector3.Backward * 5);
// // var scene = new RenderScene();
// // scene.MarkAsLight(scene.AddGeometry(GeometryShape.Sphere, 0,  0,0, new FMatrix4x4(
// //     1,  0,  0,  1,
// //     0,  1,  0,  3,
// //     0,  0,  1, -2,
// //     0,  0,  0,  1
// // ), "Light"));
// // scene.AddGeometry(GeometryShape.Sphere, 1, 0,4, new FMatrix4x4(
// //     1f,     0,      0,     .5f,
// //     0,      1f,     0,     .5f,
// //     0,      0,      1f,    0,
// //     0,      0,      0,     1
// // ), "Diffuse");
// // // scene.AddGeometry(GeometryShape.Sphere, 2,  0,8, new Matrix4x4(
// // //     .5f,    0,      0,      0,
// // //     0,      .5f,    0,      0,
// // //     0,      0,      .1f,    -2f,
// // //     0,      0,      0,      1
// // // ), "Refract");
// // // scene.AddGeometry(GeometryShape.Cube, 1,  0,0, new Matrix4x4(
// // //     4,  0,  0,   0,
// // //     0,  4,  0,   2,
// // //     0,  0,  4,  -2,
// // //     0,  0,  0,   1
// // // ), "Box");
// // scene.AddProperties(1, 1, 1, 1);
// // scene.AddProperties(1, 0.7f, 0, 1);
// // scene.AddProperties(1.4f, 0.7f, 1, 0.7f, 1);
// // scene.UpdateBuffers();
// // var stream = File.OpenWrite("test.png");
// // engine.Render(scene).SavePng(stream);


using System.Globalization;
using System.Text;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.Codecs.Image;

const string path = @"D:\Projects\CSharpProjects\IgdrasilEngine\IgdrasilProjectTests";
    
var Imgs = Directory.GetFiles($@"{path}\TestData\Tiles", "*.png")
    .Concat(Directory.GetFiles($@"{path}\TestData\Images", "*.png"))
    .ToArray();

Directory.CreateDirectory($@"{path}\TestData\Mlc");
var patterns = MoonlightImageCodec.BuildPatternTable(
    Imgs.Select(s =>
    {
        var stream = File.OpenRead(s);
        return new RawImage(stream);
    }).ToArray(),
    patternCount: 16384,
    epochs: 48,
    maxBlocks: 140_000,
    learningRate: 0.008f,
    ridge: 7.5e-5f,
    spatialRegularization: 0.0002f,
    beta1: 0.9f,
    beta2: 0.999f,
    adamEpsilon: 1e-8f,
    weightDecay: 7.5e-6f,
    gradientClip: 0.75f);
using var stream = new MemoryStream();
using var writer = new BinaryWriter(stream);
var count = patterns.GetLength(0);
writer.Write(count);
for (var i = 0; i < count; i++)
for (var j = 0; j < 4; j++)
for (var k = 0; k < 4; k++)
for (var l = 0; l < 4; l++)
    writer.Write(patterns[i, j, k, l]);
File.WriteAllBytes(
    @"D:\Projects\CSharpProjects\IgdrasilEngine\IgdrasilRender\Engine\IO\Codecs\Image\mlc_table.bin", 
    stream.ToArray()
);
