
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for FVector4
/// </summary>
[TestFixture]
public class FVector4Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FVector4.Zero == new FVector4((float)0, (float)0, (float)0, (float)0), Is.True, "Zero is not equal to zero.");
            Assert.That(FVector4.One == new FVector4((float)1, (float)1, (float)1, (float)1), Is.True, "One is not equal to one.");
            Assert.That(FVector4.Right == new FVector4((float)1, (float)0, (float)0, (float)0), Is.True, "Wrong Right.");
            Assert.That(FVector4.Left == new FVector4(-(float)1, (float)0, (float)0, (float)0), Is.True, "Wrong Left.");
            Assert.That(FVector4.Up == new FVector4((float)0, (float)1, (float)0, (float)0), Is.True, "Wrong Up.");
            Assert.That(FVector4.Down == new FVector4((float)0, -(float)1, (float)0, (float)0), Is.True, "Wrong Down.");
            Assert.That(FVector4.Forward == new FVector4((float)0, (float)0, (float)1, (float)0), Is.True, "Wrong Forward.");
            Assert.That(FVector4.Backward == new FVector4((float)0, (float)0, -(float)1, (float)0), Is.True, "Wrong Backward.");
            Assert.That(FVector4.Ana == new FVector4((float)0, (float)0, (float)0, (float)1), Is.True, "Wrong Ana.");
            Assert.That(FVector4.Kata == new FVector4((float)0, (float)0, (float)0, -(float)1), Is.True, "Wrong Kata.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new FVector4((float)0, (float)1, (float)2, (float)3);
            Assert.That(v.X, Is.EqualTo((float)0));
            Assert.That(v.R, Is.EqualTo((float)0));
            Assert.That(v.Y, Is.EqualTo((float)1));
            Assert.That(v.G, Is.EqualTo((float)1));
            Assert.That(v.Z, Is.EqualTo((float)2));
            Assert.That(v.B, Is.EqualTo((float)2));
            Assert.That(v.W, Is.EqualTo((float)3));
            Assert.That(v.A, Is.EqualTo((float)3));
            Assert.That(v.LengthSquared, Is.EqualTo((float)14));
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