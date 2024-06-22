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

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO.Container;
using IgdrasilEngine.Engine.IO.Container.Serializers;


var container = new UniversalObjectContainer();
var guid1 = Guid.NewGuid();
var a1 = new A("Object A1", 174, new []{ -17, 32, 44 });
container.Serialize(guid1, a1);

var a2 = new A("Object A2", 133, new []{ 24, 15, -22 });
var b = new B("Object B", 13.774f, a2);
a2.Val = b;
var guid2 = Guid.NewGuid();
container.Serialize(guid2, b);

// var dec = container.Deserialize<A>(guid1);
//
// if (Equals(a1, dec)) Console.WriteLine("Equals!");


var serializer = new YamlContainerSerializer();
ContainerIO.Save(@"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\test.txt", serializer, container);
Console.WriteLine(container.ToString(new XmlContainerSerializer()));

container = ContainerIO.Load(@"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\test.txt", serializer);
Console.WriteLine(container?.ToString(new XmlContainerSerializer()));


class A
{
    [SerializableField] public string Text;
    [SerializableField] public uint Number;
    [SerializableField] public int[] Metrics;
    [SerializableField] public B Val;

    public A(string text, uint number, int[] metrics)
    {
        Text = text;
        Number = number;
        Metrics = metrics;
    }

    protected bool Equals(A other)
    {
        return Text == other.Text && Number == other.Number && Metrics == other.Metrics && Val.Equals(other.Val);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != this.GetType()) return false;
        return Equals((A)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Text, Number, Metrics);
    }
}
class B
{
    [SerializableField] public string Text;
    [SerializableField] public float Module;
    [SerializableField] public A Val;

    public B(string text, float module, A val)
    {
        Text = text;
        Module = module;
        Val = val;
    }

    protected bool Equals(B other)
    {
        return Text == other.Text && Module.Equals(other.Module) && Val.Equals(other.Val);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != this.GetType()) return false;
        return Equals((B)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Text, Module);
    }
}