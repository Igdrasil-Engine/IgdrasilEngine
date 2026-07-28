using System.Text;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Runtime.GPU;
using IgdrasilEngine.Engine.Utils.Structures;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Graphics.Advanced;

public class RenderScene
{
    private readonly ScalableArray<Geometry> _geometry = new(4);
    private readonly ScalableArray<uint> _lightId = new(4);
    private readonly ScalableArray<float> _properties = new(4);

    public ScalableMemoryObject<Geometry> Geometry { get; }
    public ScalableMemoryObject<uint> Light { get; }
    public ScalableMemoryObject<float> Properties { get; }

    public RenderScene(CommandQueue queue)
    {
        Geometry = new ScalableMemoryObject<Geometry>(queue, _geometry, MemFlags.ReadOnly);
        Light = new ScalableMemoryObject<uint>(queue, _lightId, MemFlags.ReadOnly);
        Properties = new ScalableMemoryObject<float>(queue, _properties, MemFlags.ReadOnly);
    }

    /// <summary>
    /// Adds geometry to scene
    /// </summary>
    /// <param name="type"> Geometry type:
    /// 0 - Sphere
    /// 1 - Cube
    /// 2 - Plane
    /// 3 - Triangle
    /// 4 - Cylinder
    /// </param>
    /// <param name="materialId">ID of material</param>
    /// <param name="transform"> transformation matrix</param>
    /// <param name="name">Name of geometry</param>
    /// <returns>ID of geometry</returns>
    public uint AddGeometry(GeometryShape shape, uint materialId, uint phaseMaterialId, uint propertyStartIndex, FMatrix4x4 transform, string name = "Unnamed")
    {
        var geometry = new Geometry
        {
            Transform = transform,
            MaterialId = materialId,
            Type = (uint)shape,
            PropertyStartIndex = propertyStartIndex,
            PhaseId = phaseMaterialId
        };
        
        unsafe
        {
            var bytes = Encoding.ASCII.GetBytes(name);
            var min = int.Min(bytes.Length, 47);
            for (var i = 0; i < min; i++)
                geometry.Name[i] = bytes[i];
            for (var i = min; i < 48; i++)
                geometry.Name[i] = 0;
        }
        _geometry.Add(geometry);
        return (uint)(_geometry.Count - 1);
    }

    /// <summary>
    /// Marks geometry as a light emitter. Used in several algorithms as data for optimization and simulation.
    /// </summary>
    /// <param name="id">Index of geometry</param>
    public void MarkAsLight(uint id) => _lightId.Add(id);
    
    public void AddProperties(params float[] data)
    {
        foreach (var value in data) 
            _properties.Add(value);
    }

    public void UpdateBuffers()
    {
        if (_geometry.Count > 0) Geometry.Write(0, (uint)_geometry.Count);
        if (_lightId.Count > 0) Light.Write(0, (uint)_lightId.Count);
        if (_properties.Count > 0) Properties.Write(0, (uint)_properties.Count);
    }
}