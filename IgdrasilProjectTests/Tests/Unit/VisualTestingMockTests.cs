using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Testing.Visual;
using IgdrasilEngine.Testing.Visual.Mocks;
using Silk.NET.OpenGL;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class VisualTestingMockTests
{
    [TearDown]
    public void TearDown()
    {
        if (Igdrasil.Window is not null)
            Igdrasil.Exit();
    }

    [Test]
    public void EngineVisualFrameCountsApproxPixelsWithToleranceAndAlpha()
    {
        var frame = new EngineVisualFrame(new IVector2(2, 2), [
            0x10, 0x20, 0x30, 0xff,
            0x11, 0x21, 0x31, 0xff,
            0x10, 0x20, 0x30, 0x00,
            0xff, 0x00, 0xff, 0xff
        ]);

        Assert.That(frame.CountApproxPixels(0x10, 0x20, 0x30), Is.EqualTo(2));
        Assert.That(frame.CountApproxPixels(0x10, 0x20, 0x30, tolerance: 0), Is.EqualTo(1));
        Assert.That(frame.CountApproxPixels(0x10, 0x20, 0x30, minAlpha: 0), Is.EqualTo(3));
    }

    [Test]
    public void EngineVisualAssertDetectsPresentAndMissingColors()
    {
        var frame = new EngineVisualFrame(new IVector2(1, 1), [
            0xff, 0x00, 0xff, 0xff
        ]);

        Assert.DoesNotThrow((Action)(() => EngineVisualAssert.ContainsApproxColor(frame, 0xff00ff)));
        Assert.Throws<AssertionException>((Action)(() => EngineVisualAssert.ContainsApproxColor(frame, 0x00ffff)));
    }

    [Test]
    public void TestImagesCreatesCheckerboardPixels()
    {
        var image = TestImages.Checkerboard(
            2,
            2,
            1,
            new FVector4(1, 0, 0, 1),
            new FVector4(0, 1, 0, 1));

        Assert.That(image.Width, Is.EqualTo(2));
        Assert.That(image.Height, Is.EqualTo(2));
        AssertPixel(image, 0, 0, 0xff, 0x00, 0x00, 0xff);
        AssertPixel(image, 1, 0, 0x00, 0xff, 0x00, 0xff);
        AssertPixel(image, 0, 1, 0x00, 0xff, 0x00, 0xff);
        AssertPixel(image, 1, 1, 0xff, 0x00, 0x00, 0xff);
    }

    [Test]
    public void MockGraphicsPipelineExposesRecordingRenderContext()
    {
        var pipeline = new MockGraphicsPipeline();
        var context = pipeline.MockContext;

        context.ClearColor(new FVector4(1, 0, 0, 1));
        context.SetDepthTest(false);
        context.DrawArrays(PrimitiveType.Triangles, 0, 6);
        context.CreateTexture(new RawImage(4, 8));

        Assert.That(pipeline.Context, Is.SameAs(context));
        Assert.That(context.DepthTestEnabled, Is.False);
        MockRenderAssert.ContextCalled(context, nameof(context.ClearColor));
        MockRenderAssert.ContextCalled(context, nameof(context.SetDepthTest));
        MockRenderAssert.ContextCalled(context, nameof(context.DrawArrays));
        MockRenderAssert.ContextCalled(context, nameof(context.CreateTexture));
    }

    [Test]
    [Apartment(ApartmentState.STA)]
    public void EngineVisualRunnerCanDriveMockGraphicsPipeline()
    {
        var pipeline = new MockGraphicsPipeline();
        var loaded = false;
        var rendered = false;

        MockRenderEngine.Register(factory: () => pipeline);

        var frame = EngineVisualTestRunner.RenderSingleFrame(new EngineVisualTestOptions
        {
            Engine = MockRenderEngine.Name,
            WindowSize = new IVector2(8, 4),
            OnlyLatestLog = false,
            ClearBeforeRender = true,
            ClearColor = new FVector4(0.25f, 0.5f, 0.75f, 1),
            FrameReader = size => new EngineVisualFrame(size, CreateSolidFrame(size, 0x33, 0x66, 0x99))
        }, () =>
        {
            loaded = true;
        }, (viewport, _) =>
        {
            rendered = true;
            using (Assert.EnterMultipleScope())
            {
                Assert.That(viewport.ViewRect.X, Is.EqualTo(8));
                Assert.That(viewport.ViewRect.Y, Is.EqualTo(4));
            }
            pipeline.MockContext.DrawArrays(PrimitiveType.Triangles, 0, 3);
        });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(loaded, Is.True);
            Assert.That(rendered, Is.True);
            Assert.That(MockRenderEngine.LastPipeline, Is.SameAs(pipeline));
        }
        MockRenderAssert.PipelineWasLoaded(pipeline);
        MockRenderAssert.ContextCalled(pipeline.MockContext, nameof(pipeline.MockContext.ClearColor));
        MockRenderAssert.ContextCalled(pipeline.MockContext, nameof(pipeline.MockContext.DrawArrays));
        EngineVisualAssert.ContainsApproxColor(frame, 0x336699, minimumCount: 32);
    }

    private static byte[] CreateSolidFrame(IVector2 size, byte red, byte green, byte blue, byte alpha = 0xff)
    {
        var pixels = new byte[size.X * size.Y * 4];

        for (var i = 0; i < pixels.Length; i += 4)
        {
            pixels[i] = red;
            pixels[i + 1] = green;
            pixels[i + 2] = blue;
            pixels[i + 3] = alpha;
        }

        return pixels;
    }

    private static void AssertPixel(RawImage image, int x, int y, byte red, byte green, byte blue, byte alpha)
    {
        var position = (x + y * (int)image.Width) * 4;

        Assert.That(image.Data[position], Is.EqualTo(red));
        Assert.That(image.Data[position + 1], Is.EqualTo(green));
        Assert.That(image.Data[position + 2], Is.EqualTo(blue));
        Assert.That(image.Data[position + 3], Is.EqualTo(alpha));
    }
}
