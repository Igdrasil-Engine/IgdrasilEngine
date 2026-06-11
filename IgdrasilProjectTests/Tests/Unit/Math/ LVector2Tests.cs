
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilProjectTests.Tests.Unit.Math;
    




/// <summary>
/// Tests for LVector2
/// </summary>
[TestFixture]
public class LVector2Tests
{
    [Test]
    public void ConstantsTest()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(LVector2.Zero == new LVector2((long)0, (long)0), Is.True, "Zero is not equal to zero.");
            Assert.That(LVector2.One == new LVector2((long)1, (long)1), Is.True, "One is not equal to one.");
            Assert.That(LVector2.Right == new LVector2((long)1, (long)0), Is.True, "Wrong Right.");
            Assert.That(LVector2.Left == new LVector2(-(long)1, (long)0), Is.True, "Wrong Left.");
            Assert.That(LVector2.Up == new LVector2((long)0, (long)1), Is.True, "Wrong Up.");
            Assert.That(LVector2.Down == new LVector2((long)0, -(long)1), Is.True, "Wrong Down.");
        }
    }
    
    [Test]
    public void PropertiesTest()
    {
        using (Assert.EnterMultipleScope())
        {
            
            var v = new LVector2((long)0, (long)1);
            Assert.That(v.X, Is.EqualTo((long)0));
            Assert.That(v.R, Is.EqualTo((long)0));
            Assert.That(v.Y, Is.EqualTo((long)1));
            Assert.That(v.G, Is.EqualTo((long)1));
            Assert.That(v.LengthSquared, Is.EqualTo((long)1));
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