
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for IVector2
/// </summary>
[TestFixture]
public class IVector2Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(IVector2.Zero == new IVector2((int)0, (int)0), Is.True, "Zero is not equal to zero.");
            Assert.That(IVector2.One == new IVector2((int)1, (int)1), Is.True, "One is not equal to one.");
            Assert.That(IVector2.Right == new IVector2((int)1, (int)0), Is.True, "Wrong Right.");
            Assert.That(IVector2.Left == new IVector2(-(int)1, (int)0), Is.True, "Wrong Left.");
            Assert.That(IVector2.Up == new IVector2((int)0, (int)1), Is.True, "Wrong Up.");
            Assert.That(IVector2.Down == new IVector2((int)0, -(int)1), Is.True, "Wrong Down.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new IVector2((int)0, (int)1);
            Assert.That(v.X, Is.EqualTo((int)0));
            Assert.That(v.R, Is.EqualTo((int)0));
            Assert.That(v.Y, Is.EqualTo((int)1));
            Assert.That(v.G, Is.EqualTo((int)1));
            Assert.That(v.LengthSquared, Is.EqualTo((int)1));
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