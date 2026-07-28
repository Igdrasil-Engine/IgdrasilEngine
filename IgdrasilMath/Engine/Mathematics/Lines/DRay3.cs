
using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
  
namespace IgdrasilEngine.Engine.Mathematics.Lines;



  
/// <summary>
/// Represents a 3D ray defined by an origin point, direction, and length.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DRay3 
{
      /// <summary>
      /// The origin point of the ray.
      /// </summary>
      [SerializableField, ShowInInspector] public DVector3 Origin;

      /// <summary>
      /// The direction of the ray.
      /// </summary>
      [SerializableField, ShowInInspector] public DVector3 Direction;

      /// <summary>
      /// The length of the ray.
      /// </summary>
      [SerializableField, ShowInInspector] public double Length;

      /// <summary>
      /// Initializes a new instance of the <see cref="DRay3"/> struct.
      /// </summary>
      /// <param name="origin">The origin point of the ray.</param>
      /// <param name="direction">The direction of the ray.</param>
      /// <param name="length">The length of the ray.</param>
      public DRay3(DVector3 origin, DVector3 direction, double length = float.PositiveInfinity)
      {
          Origin = origin;
          Direction = direction;
          Length = length;
      }
}