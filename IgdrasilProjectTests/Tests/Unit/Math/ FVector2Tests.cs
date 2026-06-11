
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for FVector2
/// </summary>
[TestFixture]
public class FVector2Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FVector2.Zero == new FVector2((float)0, (float)0), Is.True, "Zero is not equal to zero.");
            Assert.That(FVector2.One == new FVector2((float)1, (float)1), Is.True, "One is not equal to one.");
            Assert.That(FVector2.Right == new FVector2((float)1, (float)0), Is.True, "Wrong Right.");
            Assert.That(FVector2.Left == new FVector2(-(float)1, (float)0), Is.True, "Wrong Left.");
            Assert.That(FVector2.Up == new FVector2((float)0, (float)1), Is.True, "Wrong Up.");
            Assert.That(FVector2.Down == new FVector2((float)0, -(float)1), Is.True, "Wrong Down.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new FVector2((float)0, (float)1);
            Assert.That(v.X, Is.EqualTo((float)0));
            Assert.That(v.R, Is.EqualTo((float)0));
            Assert.That(v.Y, Is.EqualTo((float)1));
            Assert.That(v.G, Is.EqualTo((float)1));
            Assert.That(v.LengthSquared, Is.EqualTo((float)1));
            Assert.That(v.Length * v.Length, Is.EqualTo((float)1).Within(1e-4f));
            Assert.That(v.Normalized * v.Length == new FVector2(v), Is.True);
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