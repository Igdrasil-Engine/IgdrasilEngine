
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for HVector3
/// </summary>
[TestFixture]
public class HVector3Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(HVector3.Zero == new HVector3((Half)0, (Half)0, (Half)0), Is.True, "Zero is not equal to zero.");
            Assert.That(HVector3.One == new HVector3((Half)1, (Half)1, (Half)1), Is.True, "One is not equal to one.");
            Assert.That(HVector3.Right == new HVector3((Half)1, (Half)0, (Half)0), Is.True, "Wrong Right.");
            Assert.That(HVector3.Left == new HVector3(-(Half)1, (Half)0, (Half)0), Is.True, "Wrong Left.");
            Assert.That(HVector3.Up == new HVector3((Half)0, (Half)1, (Half)0), Is.True, "Wrong Up.");
            Assert.That(HVector3.Down == new HVector3((Half)0, -(Half)1, (Half)0), Is.True, "Wrong Down.");
            Assert.That(HVector3.Forward == new HVector3((Half)0, (Half)0, (Half)1), Is.True, "Wrong Forward.");
            Assert.That(HVector3.Backward == new HVector3((Half)0, (Half)0, -(Half)1), Is.True, "Wrong Backward.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new HVector3((Half)0, (Half)1, (Half)2);
            Assert.That(v.X, Is.EqualTo((Half)0));
            Assert.That(v.R, Is.EqualTo((Half)0));
            Assert.That(v.Y, Is.EqualTo((Half)1));
            Assert.That(v.G, Is.EqualTo((Half)1));
            Assert.That(v.Z, Is.EqualTo((Half)2));
            Assert.That(v.B, Is.EqualTo((Half)2));
            Assert.That(v.LengthSquared, Is.EqualTo((Half)5));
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