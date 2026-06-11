
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for DVector3
/// </summary>
[TestFixture]
public class DVector3Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(DVector3.Zero == new DVector3((double)0, (double)0, (double)0), Is.True, "Zero is not equal to zero.");
            Assert.That(DVector3.One == new DVector3((double)1, (double)1, (double)1), Is.True, "One is not equal to one.");
            Assert.That(DVector3.Right == new DVector3((double)1, (double)0, (double)0), Is.True, "Wrong Right.");
            Assert.That(DVector3.Left == new DVector3(-(double)1, (double)0, (double)0), Is.True, "Wrong Left.");
            Assert.That(DVector3.Up == new DVector3((double)0, (double)1, (double)0), Is.True, "Wrong Up.");
            Assert.That(DVector3.Down == new DVector3((double)0, -(double)1, (double)0), Is.True, "Wrong Down.");
            Assert.That(DVector3.Forward == new DVector3((double)0, (double)0, (double)1), Is.True, "Wrong Forward.");
            Assert.That(DVector3.Backward == new DVector3((double)0, (double)0, -(double)1), Is.True, "Wrong Backward.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new DVector3((double)0, (double)1, (double)2);
            Assert.That(v.X, Is.EqualTo((double)0));
            Assert.That(v.R, Is.EqualTo((double)0));
            Assert.That(v.Y, Is.EqualTo((double)1));
            Assert.That(v.G, Is.EqualTo((double)1));
            Assert.That(v.Z, Is.EqualTo((double)2));
            Assert.That(v.B, Is.EqualTo((double)2));
            Assert.That(v.LengthSquared, Is.EqualTo((double)5));
            Assert.That(v.Length * v.Length, Is.EqualTo((double)5).Within(1e-10));
            Assert.That(v.Normalized * v.Length == new DVector3(v), Is.True);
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