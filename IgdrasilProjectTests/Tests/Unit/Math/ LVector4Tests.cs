
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for LVector4
/// </summary>
[TestFixture]
public class LVector4Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(LVector4.Zero == new LVector4((long)0, (long)0, (long)0, (long)0), Is.True, "Zero is not equal to zero.");
            Assert.That(LVector4.One == new LVector4((long)1, (long)1, (long)1, (long)1), Is.True, "One is not equal to one.");
            Assert.That(LVector4.Right == new LVector4((long)1, (long)0, (long)0, (long)0), Is.True, "Wrong Right.");
            Assert.That(LVector4.Left == new LVector4(-(long)1, (long)0, (long)0, (long)0), Is.True, "Wrong Left.");
            Assert.That(LVector4.Up == new LVector4((long)0, (long)1, (long)0, (long)0), Is.True, "Wrong Up.");
            Assert.That(LVector4.Down == new LVector4((long)0, -(long)1, (long)0, (long)0), Is.True, "Wrong Down.");
            Assert.That(LVector4.Forward == new LVector4((long)0, (long)0, (long)1, (long)0), Is.True, "Wrong Forward.");
            Assert.That(LVector4.Backward == new LVector4((long)0, (long)0, -(long)1, (long)0), Is.True, "Wrong Backward.");
            Assert.That(LVector4.Ana == new LVector4((long)0, (long)0, (long)0, (long)1), Is.True, "Wrong Ana.");
            Assert.That(LVector4.Kata == new LVector4((long)0, (long)0, (long)0, -(long)1), Is.True, "Wrong Kata.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new LVector4((long)0, (long)1, (long)2, (long)3);
            Assert.That(v.X, Is.EqualTo((long)0));
            Assert.That(v.R, Is.EqualTo((long)0));
            Assert.That(v.Y, Is.EqualTo((long)1));
            Assert.That(v.G, Is.EqualTo((long)1));
            Assert.That(v.Z, Is.EqualTo((long)2));
            Assert.That(v.B, Is.EqualTo((long)2));
            Assert.That(v.W, Is.EqualTo((long)3));
            Assert.That(v.A, Is.EqualTo((long)3));
            Assert.That(v.LengthSquared, Is.EqualTo((long)14));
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