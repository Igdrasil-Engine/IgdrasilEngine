
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for HVector4
/// </summary>
[TestFixture]
public class HVector4Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(HVector4.Zero == new HVector4((Half)0, (Half)0, (Half)0, (Half)0), Is.True, "Zero is not equal to zero.");
            Assert.That(HVector4.One == new HVector4((Half)1, (Half)1, (Half)1, (Half)1), Is.True, "One is not equal to one.");
            Assert.That(HVector4.Right == new HVector4((Half)1, (Half)0, (Half)0, (Half)0), Is.True, "Wrong Right.");
            Assert.That(HVector4.Left == new HVector4(-(Half)1, (Half)0, (Half)0, (Half)0), Is.True, "Wrong Left.");
            Assert.That(HVector4.Up == new HVector4((Half)0, (Half)1, (Half)0, (Half)0), Is.True, "Wrong Up.");
            Assert.That(HVector4.Down == new HVector4((Half)0, -(Half)1, (Half)0, (Half)0), Is.True, "Wrong Down.");
            Assert.That(HVector4.Forward == new HVector4((Half)0, (Half)0, (Half)1, (Half)0), Is.True, "Wrong Forward.");
            Assert.That(HVector4.Backward == new HVector4((Half)0, (Half)0, -(Half)1, (Half)0), Is.True, "Wrong Backward.");
            Assert.That(HVector4.Ana == new HVector4((Half)0, (Half)0, (Half)0, (Half)1), Is.True, "Wrong Ana.");
            Assert.That(HVector4.Kata == new HVector4((Half)0, (Half)0, (Half)0, -(Half)1), Is.True, "Wrong Kata.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new HVector4((Half)0, (Half)1, (Half)2, (Half)3);
            Assert.That(v.X, Is.EqualTo((Half)0));
            Assert.That(v.R, Is.EqualTo((Half)0));
            Assert.That(v.Y, Is.EqualTo((Half)1));
            Assert.That(v.G, Is.EqualTo((Half)1));
            Assert.That(v.Z, Is.EqualTo((Half)2));
            Assert.That(v.B, Is.EqualTo((Half)2));
            Assert.That(v.W, Is.EqualTo((Half)3));
            Assert.That(v.A, Is.EqualTo((Half)3));
            Assert.That(v.LengthSquared, Is.EqualTo((Half)14));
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