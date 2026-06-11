
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for IVector4
/// </summary>
[TestFixture]
public class IVector4Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(IVector4.Zero == new IVector4((int)0, (int)0, (int)0, (int)0), Is.True, "Zero is not equal to zero.");
            Assert.That(IVector4.One == new IVector4((int)1, (int)1, (int)1, (int)1), Is.True, "One is not equal to one.");
            Assert.That(IVector4.Right == new IVector4((int)1, (int)0, (int)0, (int)0), Is.True, "Wrong Right.");
            Assert.That(IVector4.Left == new IVector4(-(int)1, (int)0, (int)0, (int)0), Is.True, "Wrong Left.");
            Assert.That(IVector4.Up == new IVector4((int)0, (int)1, (int)0, (int)0), Is.True, "Wrong Up.");
            Assert.That(IVector4.Down == new IVector4((int)0, -(int)1, (int)0, (int)0), Is.True, "Wrong Down.");
            Assert.That(IVector4.Forward == new IVector4((int)0, (int)0, (int)1, (int)0), Is.True, "Wrong Forward.");
            Assert.That(IVector4.Backward == new IVector4((int)0, (int)0, -(int)1, (int)0), Is.True, "Wrong Backward.");
            Assert.That(IVector4.Ana == new IVector4((int)0, (int)0, (int)0, (int)1), Is.True, "Wrong Ana.");
            Assert.That(IVector4.Kata == new IVector4((int)0, (int)0, (int)0, -(int)1), Is.True, "Wrong Kata.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new IVector4((int)0, (int)1, (int)2, (int)3);
            Assert.That(v.X, Is.EqualTo((int)0));
            Assert.That(v.R, Is.EqualTo((int)0));
            Assert.That(v.Y, Is.EqualTo((int)1));
            Assert.That(v.G, Is.EqualTo((int)1));
            Assert.That(v.Z, Is.EqualTo((int)2));
            Assert.That(v.B, Is.EqualTo((int)2));
            Assert.That(v.W, Is.EqualTo((int)3));
            Assert.That(v.A, Is.EqualTo((int)3));
            Assert.That(v.LengthSquared, Is.EqualTo((int)14));
            Assert.That(v.Length * v.Length, Is.EqualTo((float)14).Within(1e-4f));
            Assert.That(v.Normalized * v.Length == new FVector4(v), Is.True);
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