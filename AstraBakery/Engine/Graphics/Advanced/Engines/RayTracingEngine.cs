using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render;
using IgdrasilEngine.Engine.Runtime.GPU;
using IgdrasilLogging.Engine.Logging;
using Silk.NET.OpenCL;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Graphics.Advanced.Engines;

/// <summary>
/// Monte Carlo ray tracer that performs material-driven bounce sampling with explicit light guidance.
/// Unlike <see cref="PathTracingEngine"/>, this variant does not support runtime phase shaders and instead
/// biases ray resampling toward registered light sources, making it better suited for direct-light-focused scenes.
/// </summary>
public class RayTracingEngine : IRenderEngine
{
    private readonly Kernel _renderKernel;
    private readonly Kernel _clearKernel;
    private readonly Kernel _drawKernel;
    
    private MemoryObject<float>? _imageData;
    private ComputeImage<byte>? _image;
    private byte[] _bytes;

    private IVector2 _imageSize;
    public IVector2 ImageSize
    {
        get => _imageSize;
        set
        {
            _imageData?.Dispose();
            _image?.Dispose();
            _imageSize = value;
            _imageData = new MemoryObject<float>(
                _context,
                (uint)_imageSize.X * (uint)_imageSize.Y * 4,
                MemFlags.ReadWrite
            );
            _image = new ComputeImage<byte>(
                _context,
                MemFlags.HostReadOnly | MemFlags.WriteOnly,
                new ImageFormat(ChannelOrder.Rgba, ChannelType.UnsignedInt8),
                new ImageDesc(
                    MemObjectType.Image2D,
                    (nuint)ImageSize.X,
                    (nuint)ImageSize.Y,
                    0,
                    1
                )
            );
            _bytes = new byte[ImageSize.X * ImageSize.Y * 4];
        }
    }


    public FMatrix4x4 CameraTransform = FMatrix4x4.Identity;
    public float Fov = 60;
    public int Samples = 256;
    public float Exposure = 1;
    public FVector4 BackgroundColor = Colors.Black;
    public ulong Seed = (ulong)DateTime.Now.Ticks;
    private readonly ILogger _logger;
    private readonly ComputeContext _context;
    private readonly CommandQueue _queue;

    public RayTracingEngine(
        ComputeContext context,
        ComputeDevice device,
        CommandQueue queue,
        int maxBounces = 8, params SamplingShader[] shaders)
    {
        _context = context;
        _queue = queue;
        _logger = Igdrasil.GetLogger("Path Tracing Engine");
        ImageSize = new IVector2(1280, 720);
        using var stream = typeof(PathTracingEngine).Assembly.GetManifestResourceStream(
            "IgdrasilEngine.Engine.Graphics.Advanced.Engines.CL.ray_tracing.cl"
        );
        using var reader = new StreamReader(stream);
        var code = reader.ReadToEnd();
        code = code.Replace("8/* MAX_BOUNCE*/", maxBounces.ToString());
        code = code.Replace("// SAMPLE_RAY",
            $"switch (geometry.material_id) {{\n{string.Join("\n",shaders.Select((shader, i) => $"case {i}: {{\n{shader.RaySamplingShader}\n}}"))}\n}}"
        );
        code = code.Replace("// SAMPLE_COLOR",
            $"switch (geometry.material_id) {{\n{string.Join("\n",shaders.Select((shader, i) => $"case {i}: {{\n{shader.ColorSamplingShader}\n}}"))}\n}}"
        );
        
        var program = new Program(device, code);
        _renderKernel = program.CreateKernel("render");
        _clearKernel = program.CreateKernel("clear");
        _drawKernel = program.CreateKernel("draw");
    }

    public RawImage Render(RenderScene scene)
    {
        if (_imageData == null || _image == null) 
            return new RawImage();
        
        var width = (nuint)ImageSize.X;
        var height = (nuint)ImageSize.Y;
        _clearKernel.SetArgument(0, _imageData);
        _clearKernel.Run(_queue, [width, height, 4], [1, 1, 1]);
        
        _logger.Info("Rendering...");
        _renderKernel.SetArgument(0, scene.Geometry);
        _renderKernel.SetArgument(1, scene.Geometry.Data.Count);
        _renderKernel.SetArgument(2, scene.Light);
        _renderKernel.SetArgument(3, scene.Light.Data.Count);
        _renderKernel.SetArgument(4, scene.Properties);
        _renderKernel.SetArgument(5, _imageData);
        _renderKernel.SetArgument(7, CameraTransform);
        _renderKernel.SetArgument(8, MathF.PI * Fov / 180);
        _renderKernel.SetArgument(9, Samples);
        _renderKernel.SetArgument(10, BackgroundColor);
        var random = new Random(Seed);
        for (var i = 0; i < Samples; i++)
        {
            _renderKernel.SetArgument(6, random.NextUInt());
            _renderKernel.Run(_queue, [width, height], [1, 1]);
        }
        _queue.Wait();
        _logger.Info("Rendering completed!");
        _logger.Info("Drawing image...");
        _drawKernel.SetArgument(0, _imageData);
        _drawKernel.SetArgument(1, _image);
        _drawKernel.SetArgument(2, Exposure);
        _drawKernel.Run(_queue, [width, height], [1, 1]);
        _queue.Wait();
        _logger.Info("Drawing completed!");
        
        _image.Read(_queue, _bytes, [0, 0, 0], [width, height, 1], width * 4, 0);
        return new RawImage(
            (uint)_imageSize.X,
            (uint)_imageSize.Y,
            _bytes
        );
    }

    private struct CameraSettings(FMatrix4x4 transform, float fov, int maxBounces, int samples, FVector4 backgroundColor)
    {
        public FMatrix4x4 Transform = transform;
        public float Fov = fov;
        public int MaxBounces = maxBounces;
        public int Samples = samples;
        public FVector4 BackgroundColor = backgroundColor;
    }
}
