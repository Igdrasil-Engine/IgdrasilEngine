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
/// Path tracer that builds its OpenCL kernel dynamically from the provided material and phase shaders.
/// Unlike <see cref="StaticPathTracingEngine"/>, this variant supports runtime-configurable shading logic
/// and volumetric phase transitions by injecting shader code into the kernel before compilation.
/// </summary>
public class PathTracingEngine : IRenderEngine
{
    private readonly ComputeContext _context;
    private readonly Kernel _renderKernel;
    private readonly Kernel _renderLateKernel;
    private readonly Kernel _composeLateKernel;
    private const uint OutsideRayBytes = 80;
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
    public bool UseLateBackground = false;
    public float MaxTransitDistance = 1e5f;
    public FVector4 BackgroundColor = Colors.Black;
    public ulong Seed = (ulong)DateTime.Now.Ticks;
    private readonly ILogger _logger;
    private readonly CommandQueue _queue;

    public PathTracingEngine(
        ComputeContext context,
        ComputeDevice device,
        CommandQueue queue,
        SamplingShader[] shaders, 
        SamplingShader[] phaseShaders,
        int maxBounces = 8,
        string backgroundImmediateShader = "",
        string backgroundLateShader = ""
    )
    {
        _context = context;
        _queue = queue;
        _logger = Igdrasil.GetLogger("Path Tracing Engine");
        ImageSize = new IVector2(1280, 720);
        using var stream = typeof(PathTracingEngine).Assembly.GetManifestResourceStream(
            "IgdrasilEngine.Engine.Graphics.Advanced.Engines.CL.path_tracing.cl"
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
        code = code.Replace("// SAMPLE_PHASE_RAY",
            $"switch (ray.phase_id) {{\n{string.Join("\n",phaseShaders.Select((shader, i) => $"case {i}: {{\n{shader.RaySamplingShader}\n}}"))}\n}}"
        );
        code = code.Replace("// SAMPLE_PHASE_COLOR",
            $"switch (hitRecord.ray.phase_id) {{\n{string.Join("\n",phaseShaders.Select((shader, i) => $"case {i}: {{\n{shader.ColorSamplingShader}\n}}"))}\n}}"
        );
        
        code = code.Replace("// SAMPLE_BACKGROUND_IMMEDIATE", backgroundImmediateShader);
        code = code.Replace("// SAMPLE_BACKGROUND_LATE", backgroundLateShader);
        var program = new Program(device, code);
        _renderKernel = program.CreateKernel("render");
        _renderLateKernel = program.CreateKernel("renderLate");
        _composeLateKernel = program.CreateKernel("composeLate");
        _clearKernel = program.CreateKernel("clear");
        _drawKernel = program.CreateKernel("draw");
    }

    public RawImage Render(RenderScene scene)
    {
        if (_imageData == null || _image == null) 
            return new RawImage();
        
        if (Samples <= 0) throw new ArgumentOutOfRangeException(nameof(Samples));
        if (!float.IsFinite(MaxTransitDistance) || MaxTransitDistance <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaxTransitDistance));
        var width = (nuint)ImageSize.X;
        var height = (nuint)ImageSize.Y;
        _clearKernel.SetArgument(0, _imageData);
        _clearKernel.Run(_queue, [width, height, 4], [1, 1, 1]);
        
        _logger.Info("Rendering...");
        if (UseLateBackground)
        {
            using var outside = new MemoryObject<byte>(_context,
                checked((uint)width * (uint)height * OutsideRayBytes), MemFlags.ReadWrite);
            _renderLateKernel.SetArgument(0, scene.Geometry);
            _renderLateKernel.SetArgument(1, scene.Geometry.Data.Count);
            _renderLateKernel.SetArgument(2, scene.Properties);
            _renderLateKernel.SetArgument(3, outside);
            _renderLateKernel.SetArgument(5, CameraTransform);
            _renderLateKernel.SetArgument(6, MathF.PI * Fov / 180);
            _renderLateKernel.SetArgument(7, MaxTransitDistance);
            _renderLateKernel.SetArgument(8, 0u);
            _composeLateKernel.SetArgument(0, outside);
            _composeLateKernel.SetArgument(1, scene.Properties);
            _composeLateKernel.SetArgument(2, _imageData);
            _composeLateKernel.SetArgument(3, 0u);
            _composeLateKernel.SetArgument(4, Samples);
            _composeLateKernel.SetArgument(5, BackgroundColor);
            var random = new Random(Seed);
            for (var i = 0; i < Samples; i++)
            {
                _renderLateKernel.SetArgument(4, random.NextUInt());
                _renderLateKernel.Run(_queue, [width, height], [1, 1]);
                _composeLateKernel.Run(_queue, [width, height], [1, 1]);
            }
            _queue.Wait();
        }
        else
        {
            _renderKernel.SetArgument(0, scene.Geometry);
            _renderKernel.SetArgument(1, scene.Geometry.Data.Count);
            _renderKernel.SetArgument(2, scene.Properties);
            _renderKernel.SetArgument(3, _imageData);
            _renderKernel.SetArgument(5, CameraTransform);
            _renderKernel.SetArgument(6, MathF.PI * Fov / 180);
            _renderKernel.SetArgument(7, Samples);
            _renderKernel.SetArgument(8, BackgroundColor);
            _renderKernel.SetArgument(9, MaxTransitDistance);
            var random = new Random(Seed);
            for (var i = 0; i < Samples; i++)
            {
                _renderKernel.SetArgument(4, random.NextUInt());
                _renderKernel.Run(_queue, [width, height], [1, 1]);
            }
            _queue.Wait();
        }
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
