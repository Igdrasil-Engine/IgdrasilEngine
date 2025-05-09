using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Audio.Codecs.Flac;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Advanced;
using IgdrasilEngine.Engine.Graphics.Advanced.Engines;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.OpenGL;
using TestEnvironment;

// using var stream = File.OpenRead(@"D:\Projects\C#Projects\IgdrasilEngine\EngineUnitTests\TestData\Audio\vine-boom.flac");
// using var reader = new FlacReader(stream, false);

// OpenGL.Initialize();
// Igdrasil.InitializeWindow(WindowOptions.Default);
// Igdrasil.LoadShader("Unlit", [
//     new ShaderScript(
//         ShaderType.VertexShader, 
//         """
//         #version 330 core
//         
//         layout(location = 0) in vec3 Position;
//         layout(location = 1) in vec2 UV;
//         
//         uniform mat4 transform;
//         
//         out vec2 uv;
//         
//         void main(void)
//         {
//             uv = UV;
//         
//             vec4 pos = transform * vec4(Position, 1.0);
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
//         uniform vec4 color;
//         in vec2 uv;
//         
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
//     Viewport = new Viewport(CameraProjections.Perspective, new Vector2I(1280, 720), 1, 0.1f, 100)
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
//     Position = new Vector3(0.1f, 0.1f, 1f)
// });
// entity.AddComponent(new SingleMaterialRenderData
// {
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
//     Position = new Vector3(2f, 2f, 2f)
// });
// entity.AddComponent(new SingleMaterialRenderData
// {
//     Drawable = new Sprite
//     {
//         TextureName = "hive"
//     },
//     Material = new Material("Unlit")
// });
// scene.Entities.Add(entity);
//
// SceneManager.Add("test", scene);
// SceneManager.Load("test");
// Igdrasil.Start(false, false);

var engine = new PathTracingEngine(4, 
    new SamplingShader("", "return 10;"),
    new SamplingShader(
        """
        float3 normal = computeNormal(hitPoint, geometry);
        float3 dir = (float3)(
            (float)(seed & 0xFF) / 0xFF - 0.5f,
            (float)((seed >> 8) & 0xFF) / 0xFF - 0.5f,
            (float)((seed >> 16) & 0xFF) / 0xFF - 0.5f
        );
        dir *= -dot(normal, dir) * dot(normal, ray.direction);
        dir = normalize(dir);
        //printf("dir(%f %f %f)\n", dir.x, dir.y, dir.z);
        struct Ray newRay;
        newRay.origin = hitPoint + dir * 0.01f;
        newRay.direction = dir;
        return newRay;
        """,
        "return color * (float4)(1.0f, 0.7f, 0.0f, 1.0f);"
    ),
    new SamplingShader(
        """
        float3 normal = computeNormal(hitPoint, geometry);
        float3 dir = (float3)(
            (float)(seed & 0xFF) / 0xFF - 0.5f,
            (float)((seed >> 8) & 0xFF) / 0xFF - 0.5f,
            (float)((seed >> 16) & 0xFF) / 0xFF - 0.5f
        );
        dir *= -dot(normal, dir) * dot(normal, ray.direction);
        dir = normalize(dir);
        //printf("dir(%f %f %f)\n", dir.x, dir.y, dir.z);
        struct Ray newRay;
        newRay.origin = hitPoint + dir * 0.01f;
        newRay.direction = dir;
        return newRay;
        """,
        "return color;"
    )
)
{
    Samples = 4096,
    Exposure = 1
};
Matrix4x4.Translate(ref engine.CameraTransform, Vector3.Back * 5);
var scene = new RenderScene();
scene.AddGeometry(0, 0, new Matrix4x4(
    1,  0,  0,  1,
    0,  1,  0,  3,
    0,  0,  1, -2,
    0,  0,  0,  1
), "Light");
scene.AddGeometry(0, 1, new Matrix4x4(
    0,  1,  0,  0,
    1,  0,  0,  0,
    0,  0,  1,  0,
    0,  0,  0,  1
), "Item");
scene.AddGeometry(0, 2, new Matrix4x4(
    4,  0,  0,   0,
    0,  4,  0,   2,
    0,  0,  4,  -2,
    0,  0,  0,   1
), "Box");
scene.UpdateBuffers();
var stream = File.OpenWrite("test.png");
engine.Render(scene).SavePng(stream);