using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ForgeViewTests
{
    [TestCase(1920u,1080u,1f,.1f,100f)]
    [TestCase(1080u,1920u,.4f,.05f,250f)]
    [TestCase(512u,512u,1.3f,1f,10f)]
    [TestCase(37u,19u,2f,.01f,1000f)]
    public void ProjectionMapsFrustumEdgesAndNearFarToVulkanCoordinates(uint width, uint height, float fov, float near, float far)
    {
        var view = new ForgeView { VerticalFieldOfView = fov, NearPlane = near, FarPlane = far };
        var pair = view.GetProjectionMatrices(width,height);
        var nearClip = pair.Projection * new FVector4(0,0,-near,1);
        var farClip = pair.Projection * new FVector4(0,0,-far,1);
        Assert.That(nearClip.Z / nearClip.W,Is.EqualTo(0).Within(.00001f));
        Assert.That(farClip.Z / farClip.W,Is.EqualTo(1).Within(.00001f));
        var halfHeight = MathF.Tan(fov / 2f) * 2f;
        var top = pair.Projection * new FVector4(0,halfHeight,-2,1);
        var right = pair.Projection * new FVector4(halfHeight * width / height,0,-2,1);
        Assert.That(top.Y / top.W,Is.EqualTo(-1).Within(.00001f),"Forge flips camera Y for its Vulkan viewport.");
        Assert.That(right.X / right.W,Is.EqualTo(1).Within(.00001f));
        Assert.That(pair.Projection,Is.EqualTo(view.GetProjection(width,height)));
        Assert.That(pair.InverseProjection,Is.EqualTo(view.GetInverseProjection(width,height)));

        foreach (var point in new[] { new FVector4(.03f,-.02f,-near,1), new FVector4(.3f,.6f,-2,1), new FVector4(-1,.4f,-7,1) })
        {
            var clip = pair.Projection * point;
            var ndc = new FVector4(clip.X/clip.W,clip.Y/clip.W,clip.Z/clip.W,1);
            var reconstructed = pair.InverseProjection * ndc;
            Assert.That(reconstructed.X/reconstructed.W,Is.EqualTo(point.X).Within(.001f));
            Assert.That(reconstructed.Y/reconstructed.W,Is.EqualTo(point.Y).Within(.001f));
            Assert.That(reconstructed.Z/reconstructed.W,Is.EqualTo(point.Z).Within(.001f));
        }
        CheckIdentity(pair.Projection * pair.InverseProjection);
        CheckIdentity(pair.InverseProjection * pair.Projection);
    }

    [Test]
    public void ProjectionDependsOnActualTargetAndCameraButNotViewTransform()
    {
        var view = new ForgeView();
        var wide = view.GetProjection(200,100); var tall = view.GetProjection(100,200);
        Assert.That(wide.M00,Is.Not.EqualTo(tall.M00));
        Assert.That(wide.M11,Is.EqualTo(tall.M11));
        var transformed = view with { View = new FMatrix4x4(1,0,0,3,0,1,0,4,0,0,1,5,0,0,0,1) };
        Assert.That(transformed.GetProjection(200,100),Is.EqualTo(wide));
        Assert.That((view with { VerticalFieldOfView = 1.4f }).GetProjection(200,100),Is.Not.EqualTo(wide));
        Assert.That((view with { NearPlane = .3f }).GetProjection(200,100),Is.Not.EqualTo(wide));
        Assert.That((view with { FarPlane = 200 }).GetProjection(200,100),Is.Not.EqualTo(wide));
    }

    [TestCase(0u,1u)]
    [TestCase(1u,0u)]
    public void RejectsZeroTargetDimensions(uint width, uint height) =>
        Assert.Throws<ArgumentOutOfRangeException>((Action)(() => new ForgeView().GetProjectionMatrices(width,height)));

    [Test]
    public void RejectsInvalidCameraParametersAndUnrepresentableMatrices()
    {
        var invalid = new[]
        {
            new ForgeView { VerticalFieldOfView = 0 }, new ForgeView { VerticalFieldOfView = MathF.PI },
            new ForgeView { VerticalFieldOfView = float.NaN }, new ForgeView { VerticalFieldOfView = float.PositiveInfinity },
            new ForgeView { NearPlane = 0 }, new ForgeView { NearPlane = float.NaN },
            new ForgeView { FarPlane = .1f }, new ForgeView { FarPlane = float.PositiveInfinity },
            new ForgeView { VerticalFieldOfView = float.Epsilon },
            new ForgeView { NearPlane = 1e20f, FarPlane = 1e30f },
            new ForgeView { NearPlane = float.Epsilon }
        };
        foreach (var view in invalid)
            Assert.Throws<ArgumentOutOfRangeException>((Action)(() => view.GetProjectionMatrices(32,32)));
    }

    private static void CheckIdentity(FMatrix4x4 matrix)
    {
        var basis = new[] { new FVector4(1,0,0,0), new FVector4(0,1,0,0), new FVector4(0,0,1,0), new FVector4(0,0,0,1) };
        foreach (var axis in basis)
        {
            var result = matrix * axis;
            Assert.That(result.X,Is.EqualTo(axis.X).Within(.0001f)); Assert.That(result.Y,Is.EqualTo(axis.Y).Within(.0001f));
            Assert.That(result.Z,Is.EqualTo(axis.Z).Within(.0001f)); Assert.That(result.W,Is.EqualTo(axis.W).Within(.0001f));
        }
    }
}
