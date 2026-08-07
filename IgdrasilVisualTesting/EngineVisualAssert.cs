using NUnit.Framework;

namespace IgdrasilEngine.Testing.Visual;

public static class EngineVisualAssert
{
    public static void FrameWasRendered(EngineVisualFrame? frame)
    {
        Assert.That(frame, Is.Not.Null, "The engine did not produce a visual frame.");
        Assert.That(frame!.Pixels, Has.Length.EqualTo(frame.Width * frame.Height * 4));
    }

    public static void ContainsApproxColor(
        EngineVisualFrame frame,
        byte red,
        byte green,
        byte blue,
        int minimumCount = 1,
        byte tolerance = 4,
        byte minAlpha = 1)
    {
        var count = frame.CountApproxPixels(red, green, blue, tolerance, minAlpha);
        Assert.That(
            count,
            Is.GreaterThanOrEqualTo(minimumCount),
            $"Expected at least {minimumCount} pixels near #{red:x2}{green:x2}{blue:x2}, but found {count}.");
    }

    public static void ContainsApproxColor(
        EngineVisualFrame frame,
        uint rgb,
        int minimumCount = 1,
        byte tolerance = 4,
        byte minAlpha = 1)
    {
        ContainsApproxColor(
            frame,
            (byte)((rgb >> 16) & 0xff),
            (byte)((rgb >> 8) & 0xff),
            (byte)(rgb & 0xff),
            minimumCount,
            tolerance,
            minAlpha);
    }
}
