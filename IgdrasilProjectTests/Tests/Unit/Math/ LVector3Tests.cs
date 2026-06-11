
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for LVector3
/// </summary>
[TestFixture]
public class LVector3Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(LVector3.Zero == new LVector3((long)0, (long)0, (long)0), Is.True, "Zero is not equal to zero.");
            Assert.That(LVector3.One == new LVector3((long)1, (long)1, (long)1), Is.True, "One is not equal to one.");
            Assert.That(LVector3.Right == new LVector3((long)1, (long)0, (long)0), Is.True, "Wrong Right.");
            Assert.That(LVector3.Left == new LVector3(-(long)1, (long)0, (long)0), Is.True, "Wrong Left.");
            Assert.That(LVector3.Up == new LVector3((long)0, (long)1, (long)0), Is.True, "Wrong Up.");
            Assert.That(LVector3.Down == new LVector3((long)0, -(long)1, (long)0), Is.True, "Wrong Down.");
            Assert.That(LVector3.Forward == new LVector3((long)0, (long)0, (long)1), Is.True, "Wrong Forward.");
            Assert.That(LVector3.Backward == new LVector3((long)0, (long)0, -(long)1), Is.True, "Wrong Backward.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new LVector3((long)0, (long)1, (long)2);
            Assert.That(v.X, Is.EqualTo((long)0));
            Assert.That(v.R, Is.EqualTo((long)0));
            Assert.That(v.Y, Is.EqualTo((long)1));
            Assert.That(v.G, Is.EqualTo((long)1));
            Assert.That(v.Z, Is.EqualTo((long)2));
            Assert.That(v.B, Is.EqualTo((long)2));
            Assert.That(v.LengthSquared, Is.EqualTo((long)5));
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