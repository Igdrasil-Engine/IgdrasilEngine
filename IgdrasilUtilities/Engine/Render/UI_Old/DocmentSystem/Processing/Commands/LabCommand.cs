using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing.Commands;

public class LabCommand : ICommand
{
    public string Name => "lab";

    public void Execute(TextProcessor.Engine engine)
    {
        var alpha = float.Parse(engine.Pop());
        var b = float.Parse(engine.Pop());
        var a = float.Parse(engine.Pop());
        var l = float.Parse(engine.Pop());
        var rgba = XYZToRGB(LabToXYZ(new FVector4(l, a, b, alpha)));
        engine.Push($"#{Convert.ToHexString([(byte)rgba.X, (byte)rgba.Y, (byte)rgba.Z, (byte)rgba.W])}");
    }

    public static FVector4 LabToXYZ(FVector4 color)
    {
        var xyz = new float[3];

        xyz[1] = (color.X + 16.0f) / 116.0f;
        xyz[0] = color.Y / 500.0f + xyz[1];
        xyz[2] = xyz[1] - color.Z / 200.0f;

        for (var i = 0; i < 3; i++)
        {
            var pow = xyz[i] * xyz[i] * xyz[i];
            const float ratio = 6.0f / 29.0f;
            if (xyz[i] > ratio)
                xyz[i] = pow;
            else
                xyz[i] = 3.0f * (6.0f / 29.0f) * (6.0f / 29.0f) * (xyz[i] - 4.0f / 29.0f);
        }
        xyz[0] *= 95.047f;
        xyz[1] *= 100.0f;
        xyz[2] *= 108.883f;

        return new FVector4(xyz[0], xyz[1], xyz[2], color.W);
    }

    public static FVector4 XYZToRGB(FVector4 color)
    {
        var rgb = new float[3];
        var xyz = new float[3];
        var col = new[] { color.X, color.Y, color.Z };

        for (var i = 0; i < 3; i++) xyz[i] = col[i] / 100.0f;

        rgb[0] = xyz[0] * 3.240479f + xyz[1] * -1.537150f + xyz[2] * -.498535f;
        rgb[1] = xyz[0] * -.969256f + xyz[1] *  1.875992f + xyz[2] * .041556f;
        rgb[2] = xyz[0] * .055648f +  xyz[1] * -.204043f + xyz[2] * 1.057311f;

        for (var i = 0; i < 3; i++)
            if (rgb[i] > .0031308f)
                rgb[i] = 1.055f * (float)System.Math.Pow(rgb[i], 1.0f / 2.4f) - .055f;
            else
                rgb[i] *= 12.92f;

        rgb[0] *= 255.0f;
        rgb[1] *= 255.0f;
        rgb[2] *= 255.0f;



        return new FVector4(rgb[0], rgb[1], rgb[2], color.W);
    }
}