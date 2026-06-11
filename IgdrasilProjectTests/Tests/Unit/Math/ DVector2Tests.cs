
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for DVector2
/// </summary>
[TestFixture]
public class DVector2Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(DVector2.Zero == new DVector2((double)0, (double)0), Is.True, "Zero is not equal to zero.");
            Assert.That(DVector2.One == new DVector2((double)1, (double)1), Is.True, "One is not equal to one.");
            Assert.That(DVector2.Right == new DVector2((double)1, (double)0), Is.True, "Wrong Right.");
            Assert.That(DVector2.Left == new DVector2(-(double)1, (double)0), Is.True, "Wrong Left.");
            Assert.That(DVector2.Up == new DVector2((double)0, (double)1), Is.True, "Wrong Up.");
            Assert.That(DVector2.Down == new DVector2((double)0, -(double)1), Is.True, "Wrong Down.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new DVector2((double)0, (double)1);
            Assert.That(v.X, Is.EqualTo((double)0));
            Assert.That(v.R, Is.EqualTo((double)0));
            Assert.That(v.Y, Is.EqualTo((double)1));
            Assert.That(v.G, Is.EqualTo((double)1));
            Assert.That(v.LengthSquared, Is.EqualTo((double)1));
            Assert.That(v.Length * v.Length, Is.EqualTo((double)1).Within(1e-10));
            Assert.That(v.Normalized * v.Length == new DVector2(v), Is.True);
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