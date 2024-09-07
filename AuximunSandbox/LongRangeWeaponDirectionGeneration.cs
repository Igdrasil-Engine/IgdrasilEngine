using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Components;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Systems;
using IgdrasilEngine.Engine.Math.Curves.Bezier;
using IgdrasilEngine.Engine.Math.Distributions;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Game.Components;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using static IgdrasilEngine.Engine.IgdrasilEngine;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace AuximunSandbox;

public class LongRangeWeaponDirectionGeneration
{
    public const float Angle = 10f;

    public static IDistribution Distribution = 
        new NormalDistribution(0, 0.2f); 

    public static void Main()
    {
        var random = new Random();
        const int width = 100;
        const int height = 100;
        var data = new byte[4 * width * height];
        for (var i = 0; i < 1000; i++)
        {
            var rot = random.NextNormalizedFloat() * MathF.Tau;
            var r = MathF.Sqrt(Distribution.RandomValue(random));
            if (r > 1) continue;
            
            var x = (int)(50 * (1 + r * MathF.Cos(rot)));
            var y = (int)(50 * (1 + r * MathF.Sin(rot)));
            var pos = 4 * (y * width + x);
            data[pos] = 255;
            data[pos + 1] = 255;
            data[pos + 2] = 255;
            data[pos + 3] = 255;
        }

        var scale = new Vector2(5, 5);

        Initialize(new WindowOptions
        {
            API = GraphicsAPI.None,
            Position = new Vector2D<int>(100, 100),
            Size = new Vector2D<int>(1280, 720),
            Title = "Game",
            WindowBorder = WindowBorder.Fixed,
            FramesPerSecond = 60,
            UpdatesPerSecond = 60,
            PreferredDepthBufferBits = 32,
            VideoMode = VideoMode.Default,
            VSync = true
        }, RenderEngine.OpenGL, 8);
        LoadTexture("sample", new RawImage(width, height, data));
//          LoadShader("Unlit", new[]
//          {
//              new ShaderScript(ShaderType.VertexShader, 
//                  """
//                  #version 330 core
//
//                  layout(location = 0) in vec2 Position;
//
//                  uniform mat4 transform;
//                  uniform float zIndex;
//
//                  void main(void)
//                  {
//                      vec4 pos = transform * vec4(Position, zIndex, 1.0);
//                      gl_Position = pos / pos.w;
//                  }                             
//                  """),
//                                                
//              new ShaderScript(ShaderType.FragmentShader, 
//                  """
//                  #version 330
//
//                  out vec4 outputColor;
//
//                  uniform vec4 color;
//
//                  void main()
//                  {
//                      outputColor = color;
//                  }
//                  """)
//          });
        LoadShader("Unlit", new[]
        {
            new ShaderScript(ShaderType.VertexShader,
                """
                #version 330 core

                layout(location = 0) in vec2 Position;
                layout(location = 1) in vec2 UV;

                uniform mat4 transform;
                uniform float zIndex;

                out vec2 uv;

                void main(void)
                {
                    uv = UV;
                
                    vec4 pos = transform * vec4(Position, zIndex, 1.0);
                    gl_Position = pos / pos.w;
                }                             
                """),

            new ShaderScript(ShaderType.FragmentShader,
                """
                #version 330

                out vec4 outputColor;

                uniform vec4 color;
                in vec2 uv;

                uniform sampler2D tex;

                void main()
                {
                    outputColor = texture(tex, uv) * color;
                }
                """)
        });
        var material = new Material("Unlit");
        var scene = new Scene();
        scene.Systems.Add(new Renderer());

        var cameraCollection = new Collection();
        var camera = new Entity();
        var t = new Transform(camera)
        {
            Position = new Vector2(0, -1)
        };
        camera.AddComponent(t);
        camera.AddComponent(new CameraState
        {
            Viewport = new Viewport(t, CameraProjections.Orthographic,
                new Vector2I(1280, 720), 5, -10, 10)
        });

        cameraCollection.Entities.Add(camera);
        cameraCollection.Systems.Add(new Camera());
        scene.Collections["camera"] = cameraCollection;


        Transform transform;
        Vector2[] line;
        var baseCurve = new Entity();
        transform = new Transform(baseCurve)
        {
            Scale = scale,
        };
        // transform.Position = -0.5f * transform.Scale;

        baseCurve.AddComponent(transform);
        line = new Vector2[100];
        for (var i = 0; i < line.Length; i++)
        {
            var x = (float)i / line.Length;
            line[i] = new Vector2(x, Distribution.Compute(x));
        }

        baseCurve.AddComponent(new SpriteRenderData
        {
            Material = material,
            ZIndex = 1,
            Sprite = new Sprite
            {
                TextureName = "sample"
            }
        });
        scene.Entities.Add(baseCurve);

        SceneManager.Add("test", scene);

        Start("");
    }

}