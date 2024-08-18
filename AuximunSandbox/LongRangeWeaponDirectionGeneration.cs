using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Curves.Bezier;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Game.Components;
using IgdrasilEngine.Game.Render.Components;
using IgdrasilEngine.Game.Render.Systems;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using static IgdrasilEngine.Engine.IgdrasilEngine;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace AuximunSandbox;

public class LongRangeWeaponDirectionGeneration
{
    public const int bucketCount = 10;
    public const int testCount = 100000;
    public const float Angle = 10f;
    public static AnimationCurve Curve = new(new []
    {
        new AnimationCurve.Point(Vector2.Up, 0, 0.5f, 0), 
        new AnimationCurve.Point(Vector2.One * 0.4f,  -0.4f * MathF.PI, 0.5f, 0.5f),
        new AnimationCurve.Point(Vector2.Right, 0, 0, 0.5f)
    });

    public static void Main()
    {
        Initialize(new WindowOptions {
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
        LoadShader("Unlit", new[]
        {
            new ShaderScript(ShaderType.VertexShader, 
                """
                #version 330 core

                layout(location = 0) in vec2 Position;

                uniform mat4 transform;
                uniform float zIndex;

                void main(void)
                {
                    vec4 pos = transform * vec4(Position, zIndex, 1.0);
                    gl_Position = pos / pos.w;
                }                             
                """),
                                              
            new ShaderScript(ShaderType.FragmentShader, 
                """
                #version 330

                out vec4 outputColor;

                uniform vec4 color;

                void main()
                {
                    outputColor = color;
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
            Scale = new Vector2(5, 5),
        };
        transform.Position = -0.5f * transform.Scale;
        baseCurve.AddComponent(transform);
        line = new Vector2[100];
        for (var i = 0; i < line.Length; i++)
        {
            var x = (float) i / line.Length;
            line[i] = new Vector2(x, Curve.Compute(x));
        }
        baseCurve.AddComponent(new LineRenderData
        {
            Material = material,
            ZIndex = 1,
            Drawable = new LineDrawable
            {
                Line = line,
                Thickness = 0.0025f
            }
        });
        scene.Entities.Add(baseCurve);
        
        
        var testCurve1 = new Entity();
        transform = new Transform(testCurve1)
        {
            Scale = new Vector2(5, 5),
        };
        transform.Position = -0.5f * transform.Scale;
        testCurve1.AddComponent(transform);
        
        var random = new Random();
        var count = new float[bucketCount];
        for (var i = 0; i < testCount; i++)
        {
            var x = Curve.NextDistributedFloat(random);
            count[(int)(x * bucketCount)]++;
        }

        line = new Vector2[bucketCount * 5];
        for (var i = 0; i < line.Length; i++)
        {
            var x = (float) i / line.Length;
            var pos = x * (bucketCount - 1);
            var c = (int) pos;
            var f = pos - c;
            var y = (count[c] + (count[c + 1] - count[c]) * f) * bucketCount / (3 * testCount);
            Console.WriteLine($"X: {x:f} Yc: {y:f} Yr: {Curve.Compute(x):f}");
            line[i] = new Vector2(x, y);
        }
        testCurve1.AddComponent(new LineRenderData
        {
            Material = material,
            ZIndex = 0,
            Drawable = new LineDrawable
            {
                Line = line,
                Thickness = 0.0025f,
                Color = new Vector4(1, 0, 0, 1)
            }
        });
        scene.Entities.Add(testCurve1);
        SceneManager.Add("test", scene);
        
        Start("");
    }

}