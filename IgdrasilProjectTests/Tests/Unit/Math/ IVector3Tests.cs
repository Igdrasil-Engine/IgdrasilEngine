
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for IVector3
/// </summary>
[TestFixture]
public class IVector3Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(IVector3.Zero == new IVector3((int)0, (int)0, (int)0), Is.True, "Zero is not equal to zero.");
            Assert.That(IVector3.One == new IVector3((int)1, (int)1, (int)1), Is.True, "One is not equal to one.");
            Assert.That(IVector3.Right == new IVector3((int)1, (int)0, (int)0), Is.True, "Wrong Right.");
            Assert.That(IVector3.Left == new IVector3(-(int)1, (int)0, (int)0), Is.True, "Wrong Left.");
            Assert.That(IVector3.Up == new IVector3((int)0, (int)1, (int)0), Is.True, "Wrong Up.");
            Assert.That(IVector3.Down == new IVector3((int)0, -(int)1, (int)0), Is.True, "Wrong Down.");
            Assert.That(IVector3.Forward == new IVector3((int)0, (int)0, (int)1), Is.True, "Wrong Forward.");
            Assert.That(IVector3.Backward == new IVector3((int)0, (int)0, -(int)1), Is.True, "Wrong Backward.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new IVector3((int)0, (int)1, (int)2);
            Assert.That(v.X, Is.EqualTo((int)0));
            Assert.That(v.R, Is.EqualTo((int)0));
            Assert.That(v.Y, Is.EqualTo((int)1));
            Assert.That(v.G, Is.EqualTo((int)1));
            Assert.That(v.Z, Is.EqualTo((int)2));
            Assert.That(v.B, Is.EqualTo((int)2));
            Assert.That(v.LengthSquared, Is.EqualTo((int)5));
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