
using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
  
namespace IgdrasilEngine.Engine.Mathematics.Lines;



  
/// <summary>
/// Represents a 3D ray defined by an origin point, direction, and length.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FRay3 
{
      /// <summary>
      /// The origin point of the ray.
      /// </summary>
      [SerializableField, ShowInInspector] public FVector3 Origin;

      /// <summary>
      /// The direction of the ray.
      /// </summary>
      [SerializableField, ShowInInspector] public FVector3 Direction;

      /// <summary>
      /// The length of the ray.
      /// </summary>
      [SerializableField, ShowInInspector] public float Length;

      /// <summary>
      /// Initializes a new instance of the <see cref="FRay3"/> struct.
      /// </summary>
      /// <param name="origin">The origin point of the ray.</param>
      /// <param name="direction">The direction of the ray.</param>
      /// <param name="length">The length of the ray.</param>
      public FRay3(FVector3 origin, FVector3 direction, float length = float.PositiveInfinity)
      {
          Origin = origin;
          Direction = direction;
          Length = length;
      }
}