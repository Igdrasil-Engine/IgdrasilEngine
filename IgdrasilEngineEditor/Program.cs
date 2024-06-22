// using IgdrasilEngine.Engine.Math.Vectors;
//
//
// const int min = 2;
// const int max = 4;
//
// for (var sy = min; sy <= max; sy++)
// for (var sx = min; sx <= max; sx++)
// {
//     var size = new Vector2I(sx, sy);
//     var mtx = $"Matrix{size.X}x{size.Y}";
//
//     var str = $"public struct {mtx}\n{{\n";
//     for (var y = 1; y <= size.Y; y++)
//     for (var x = 1; x <= size.X; x++)
//         str += $"\tpublic readonly float M{y}{x};\n";
//
//     str += $"\n\tpublic {mtx}(\n\t";
//     for (var y = 1; y <= size.Y; y++)
//     {
//         str += "\t";
//         for (var x = 1; x <= size.X; x++)
//             str += $"float m{y}{x}, ";
//         str += "\n\t";
//     }
//
//     str = str[..^4] + ") {\n";
//     for (var y = 1; y <= size.Y; y++)
//     for (var x = 1; x <= size.X; x++)
//         str += $"\t\tM{y}{x} = m{y}{x};\n";
//     str += "\t}\n";
//
//     str += $"\n\tpublic {mtx}(float value) {{\n";
//     for (var y = 1; y <= size.Y; y++)
//     for (var x = 1; x <= size.X; x++)
//         str += $"\t\tM{y}{x} = value;\n";
//     str += "\t}\n";
//
//     str += $"\n\tpublic Matrix{size.Y}x{size.X} Transpose => new (\n\t\t";
//     for (var x = 1; x <= size.X; x++)
//     {
//         for (var y = 1; y <= size.Y; y++)
//             str += $"M{y}{x}, ";
//
//         str += "\n\t\t";
//     }
//
//     str = str[..^5] + "\n\t);\n";
//
//     str += $"\n\tpublic static {mtx} operator +({mtx} a, {mtx} b)";
//     str += $"\n\t{{\n\t\treturn new {mtx}(\n\t\t\t";
//     for (var y = 1; y <= size.Y; y++)
//     {
//         for (var x = 1; x <= size.X; x++)
//             str += $"a.M{y}{x} + b.M{y}{x}, ";
//
//         str += "\n\t\t\t";
//     }
//
//     str = str[..^6] + "\n\t\t);\n\t}\n";
//
//     str += $"\n\tpublic static {mtx} operator -({mtx} a, {mtx} b)";
//     str += $"\n\t{{\n\t\treturn new {mtx}(\n\t\t\t";
//     for (var y = 1; y <= size.Y; y++)
//     {
//         for (var x = 1; x <= size.X; x++)
//             str += $"a.M{y}{x} - b.M{y}{x}, ";
//
//         str += "\n\t\t\t";
//     }
//
//     str = str[..^6] + "\n\t\t);\n\t}\n";
//
//     for (var i = min; i <= max; i++)
//     {
//         str += $"\n\tpublic static Matrix{i}x{size.Y} operator *({mtx} a, Matrix{i}x{size.X} b)";
//         str += $"\n\t{{\n\t\treturn new Matrix{i}x{size.Y}(\n\t\t\t";
//
//         for (var y = 1; y <= size.Y; y++)
//         {
//             for (var x = 1; x <= i; x++)
//             {
//                 str += $"a.M{y}1 * b.M1{x}";
//                 for (var j = 2; j <= size.X; j++)
//                     str += $" + a.M{y}{j} * b.M{j}{x}";
//                 str += ",\n\t\t\t";
//             }
//         }
//
//         str = str[..^5] + "\n\t\t);\n\t}\n";
//     }
//
//     str += "}";
//     File.WriteAllText($"D:\\Projects\\C#Projects\\Auximun\\IgdrasilEngineEditor\\{mtx}.cs", str);
//     Console.WriteLine(mtx);
// }

// using Veldrid;
// using Veldrid.StartupUtilities;
// using static IgdrasilEngine.Engine.IgdrasilEngine;
//
//
// Initialize(new WindowCreateInfo
// {
//     WindowTitle = "Test",
//     WindowWidth = 1280,
//     WindowHeight = 720,
//     X = 100,
//     Y = 100,
//     WindowInitialState = WindowState.Normal
// }, GraphicsBackend.Vulkan, new GraphicsDeviceOptions
// {
//     Debug = true,
//     HasMainSwapchain = true,
//     PreferDepthRangeZeroToOne = true,
//     PreferStandardClipSpaceYDirection = true,
//     ResourceBindingModel = ResourceBindingModel.Default,
//     SwapchainDepthFormat = PixelFormat.R32_Float,
//     SwapchainSrgbFormat = false,
//     SyncToVerticalBlank = true
// });
//
//
// Start();

using System.IO.Compression;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Container;
using IgdrasilEngine.Engine.IO.Serializers;

var container = new UniversalObjectContainer();
container.Serialize(Guid.NewGuid(), new A("Object A1", 174, -17));

var a = new A("Object A2", 133, 24);
var b = new B("Object B", 13.774f, a);
a.val = b;
container.Serialize(Guid.NewGuid(), b);

var serializer = new JsonContainerSerializer();
ContainerIO.Save(@"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\test", serializer, container);
Console.WriteLine(container.ToString(new YamlContainerSerializer()));

container = ContainerIO.Load(@"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\test", serializer);
Console.WriteLine(container?.ToString(new YamlContainerSerializer()));

class A
{
    [SerializableField] public string text;
    [SerializableField] public uint number;
    [SerializableField] public int metrics;
    [SerializableField] public B val;

    public A(string text, uint number, int metrics)
    {
        this.text = text;
        this.number = number;
        this.metrics = metrics;
    }
}
class B
{
    [SerializableField] public string text;
    [SerializableField] public float module;
    [SerializableField] public A val;

    public B(string text, float module, A val)
    {
        this.text = text;
        this.module = module;
        this.val = val;
    }
}