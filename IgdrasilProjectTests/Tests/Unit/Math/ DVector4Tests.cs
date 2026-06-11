
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for DVector4
/// </summary>
[TestFixture]
public class DVector4Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(DVector4.Zero == new DVector4((double)0, (double)0, (double)0, (double)0), Is.True, "Zero is not equal to zero.");
            Assert.That(DVector4.One == new DVector4((double)1, (double)1, (double)1, (double)1), Is.True, "One is not equal to one.");
            Assert.That(DVector4.Right == new DVector4((double)1, (double)0, (double)0, (double)0), Is.True, "Wrong Right.");
            Assert.That(DVector4.Left == new DVector4(-(double)1, (double)0, (double)0, (double)0), Is.True, "Wrong Left.");
            Assert.That(DVector4.Up == new DVector4((double)0, (double)1, (double)0, (double)0), Is.True, "Wrong Up.");
            Assert.That(DVector4.Down == new DVector4((double)0, -(double)1, (double)0, (double)0), Is.True, "Wrong Down.");
            Assert.That(DVector4.Forward == new DVector4((double)0, (double)0, (double)1, (double)0), Is.True, "Wrong Forward.");
            Assert.That(DVector4.Backward == new DVector4((double)0, (double)0, -(double)1, (double)0), Is.True, "Wrong Backward.");
            Assert.That(DVector4.Ana == new DVector4((double)0, (double)0, (double)0, (double)1), Is.True, "Wrong Ana.");
            Assert.That(DVector4.Kata == new DVector4((double)0, (double)0, (double)0, -(double)1), Is.True, "Wrong Kata.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new DVector4((double)0, (double)1, (double)2, (double)3);
            Assert.That(v.X, Is.EqualTo((double)0));
            Assert.That(v.R, Is.EqualTo((double)0));
            Assert.That(v.Y, Is.EqualTo((double)1));
            Assert.That(v.G, Is.EqualTo((double)1));
            Assert.That(v.Z, Is.EqualTo((double)2));
            Assert.That(v.B, Is.EqualTo((double)2));
            Assert.That(v.W, Is.EqualTo((double)3));
            Assert.That(v.A, Is.EqualTo((double)3));
            Assert.That(v.LengthSquared, Is.EqualTo((double)14));
            Assert.That(v.Length * v.Length, Is.EqualTo((double)14).Within(1e-10));
            Assert.That(v.Normalized * v.Length == new DVector4(v), Is.True);
        }
    }
    
    [Test]
    public void OperationsTest()
    {
        using (Assert.EnterMultipleScope())
        {
        
        }
    }
    
    [Test]
    public void ConstructorsTest()
    {
        using (Assert.EnterMultipleScope())
        {
        
        }
    }
}