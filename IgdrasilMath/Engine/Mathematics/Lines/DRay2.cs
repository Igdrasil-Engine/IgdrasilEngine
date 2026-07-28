
using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
  
namespace IgdrasilEngine.Engine.Mathematics.Lines;



  
/// <summary>
/// Represents a 2D ray defined by an origin point, direction, and length.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DRay2 
{
      /// <summary>
      /// The origin point of the ray.
      /// </summary>
      [SerializableField, ShowInInspector] public DVector2 Origin;

      /// <summary>
      /// The direction of the ray.
      /// </summary>
      [SerializableField, ShowInInspector] public DVector2 Direction;

      /// <summary>
      /// The length of the ray.
      /// </summary>
      [SerializableField, ShowInInspector] public double Length;

      /// <summary>
      /// Initializes a new instance of the <see cref="DRay2"/> struct.
      /// </summary>
      /// <param name="origin">The origin point of the ray.</param>
      /// <param name="direction">The direction of the ray.</param>
      /// <param name="length">The length of the ray.</param>
      public DRay2(DVector2 origin, DVector2 direction, double length = float.PositiveInfinity)
      {
          Origin = origin;
          Direction = direction;
          Length = length;
      }
}