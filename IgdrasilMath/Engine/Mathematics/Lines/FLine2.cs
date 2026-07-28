
using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
  
namespace IgdrasilEngine.Engine.Mathematics.Lines;



  
/// <summary>
/// Represents a D line defined by start and end points.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FLine2  
{
      /// <summary>
      /// The start point of the line.
      /// </summary>
      [SerializableField, ShowInInspector] public FVector2  Start;
       
      /// <summary>
      /// The end point of the line.
      /// </summary>
      [SerializableField, ShowInInspector] public FVector2  End;
  
      /// <summary>
      /// Initializes a new instance of the <see cref="FLine2 "/> struct.
      /// </summary>
      /// <param name="start">The start point of the line.</param>
      /// <param name="end">The end point of the line.</param>
      public FLine2 (FVector2  start, FVector2  end)
      {
          Start = start;
          End = end;
      }
}