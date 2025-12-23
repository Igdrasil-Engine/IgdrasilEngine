

  namespace IgdrasilEngine.Engine.Math.Curves.CatmullRom;

  /// <summary>
  /// Catmull-Rom spline curve implementation for float.
  /// </summary>
  public class FCatmullRom1 : Curve<float, float, float> {
      /// <summary>
      /// Initializes a new instance of the <see cref="FCatmullRom1"/> struct.
      /// </summary>
      public FCatmullRom1()
      {
      }
      /// <summary>
      /// Initializes a new instance of the <see cref="FCatmullRom1"/> struct with control points.
      /// </summary>
      public FCatmullRom1(IEnumerable<float> points) : base(points)
      {
      }
      /// <summary>
      /// Computes the point on the Catmull-Rom spline at parameter t.
      /// <param name="t">The parameter t in the range [0, 1].</param>
      /// <returns>The interpolated point on the spline.</returns>
      /// </summary>
      public override float Compute(float t)
      {
          var pos = t * (Count - 4);
          var i = (int)pos;
          t = pos - i;
          return CatmullRom(this[i], this[i + 1], this[i + 2], this[i + 3], t);
      } 
      /// <summary>
      /// Catmull-Rom spline interpolation formula.
      /// <param name="p0">The first control point.</param>
      /// <param name="p1">The second control point.</param>
      /// <param name="p2">The third control point.</param>
      /// <param name="p3">The fourth control point.</param>
      /// <param name="t">The parameter t in the range [0, 1].</param>
      /// <returns>The interpolated point.</returns>
      private static float CatmullRom(float p0, float p1, float p2, float p3, float t)
      {
          var t2 = t * t;
          var t3 = t2 * t;
          return 0.5f * (2 * p1 + (-p0 + p2) * t +
                         (2 * p0 - 5 * p1 + 4 * p2 - p3) * t2 +
                         (-p0 + 3 * p1 - 3 * p2 + p3) * t3);
      }
  }