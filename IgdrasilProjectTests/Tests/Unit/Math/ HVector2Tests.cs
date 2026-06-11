
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for HVector2
/// </summary>
[TestFixture]
public class HVector2Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(HVector2.Zero == new HVector2((Half)0, (Half)0), Is.True, "Zero is not equal to zero.");
            Assert.That(HVector2.One == new HVector2((Half)1, (Half)1), Is.True, "One is not equal to one.");
            Assert.That(HVector2.Right == new HVector2((Half)1, (Half)0), Is.True, "Wrong Right.");
            Assert.That(HVector2.Left == new HVector2(-(Half)1, (Half)0), Is.True, "Wrong Left.");
            Assert.That(HVector2.Up == new HVector2((Half)0, (Half)1), Is.True, "Wrong Up.");
            Assert.That(HVector2.Down == new HVector2((Half)0, -(Half)1), Is.True, "Wrong Down.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new HVector2((Half)0, (Half)1);
            Assert.That(v.X, Is.EqualTo((Half)0));
            Assert.That(v.R, Is.EqualTo((Half)0));
            Assert.That(v.Y, Is.EqualTo((Half)1));
            Assert.That(v.G, Is.EqualTo((Half)1));
            Assert.That(v.LengthSquared, Is.EqualTo((Half)1));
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