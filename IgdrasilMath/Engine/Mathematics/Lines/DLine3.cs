
using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
  
namespace IgdrasilEngine.Engine.Mathematics.Lines;



  
/// <summary>
/// Represents a D line defined by start and end points.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DLine3  
{
      /// <summary>
      /// The start point of the line.
      /// </summary>
      [SerializableField, ShowInInspector] public DVector3  Start;
       
      /// <summary>
      /// The end point of the line.
      /// </summary>
      [SerializableField, ShowInInspector] public DVector3  End;
  
      /// <summary>
      /// Initializes a new instance of the <see cref="DLine3 "/> struct.
      /// </summary>
      /// <param name="start">The start point of the line.</param>
      /// <param name="end">The end point of the line.</param>
      public DLine3 (DVector3  start, DVector3  end)
      {
          Start = start;
          End = end;
      }
}