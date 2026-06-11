
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for FVector3
/// </summary>
[TestFixture]
public class FVector3Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FVector3.Zero == new FVector3((float)0, (float)0, (float)0), Is.True, "Zero is not equal to zero.");
            Assert.That(FVector3.One == new FVector3((float)1, (float)1, (float)1), Is.True, "One is not equal to one.");
            Assert.That(FVector3.Right == new FVector3((float)1, (float)0, (float)0), Is.True, "Wrong Right.");
            Assert.That(FVector3.Left == new FVector3(-(float)1, (float)0, (float)0), Is.True, "Wrong Left.");
            Assert.That(FVector3.Up == new FVector3((float)0, (float)1, (float)0), Is.True, "Wrong Up.");
            Assert.That(FVector3.Down == new FVector3((float)0, -(float)1, (float)0), Is.True, "Wrong Down.");
            Assert.That(FVector3.Forward == new FVector3((float)0, (float)0, (float)1), Is.True, "Wrong Forward.");
            Assert.That(FVector3.Backward == new FVector3((float)0, (float)0, -(float)1), Is.True, "Wrong Backward.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new FVector3((float)0, (float)1, (float)2);
            Assert.That(v.X, Is.EqualTo((float)0));
            Assert.That(v.R, Is.EqualTo((float)0));
            Assert.That(v.Y, Is.EqualTo((float)1));
            Assert.That(v.G, Is.EqualTo((float)1));
            Assert.That(v.Z, Is.EqualTo((float)2));
            Assert.That(v.B, Is.EqualTo((float)2));
            Assert.That(v.LengthSquared, Is.EqualTo((float)5));
            Assert.That(v.Length * v.Length, Is.EqualTo((float)5).Within(1e-4f));
            Assert.That(v.Normalized * v.Length == new FVector3(v), Is.True);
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