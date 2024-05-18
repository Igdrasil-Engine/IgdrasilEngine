using System.Diagnostics;
using IgdrasilEngine.Engine.IO.Containing;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;
using OpenTK.Mathematics;

var customCulture = (System.Globalization.CultureInfo)Thread.CurrentThread.CurrentCulture.Clone();
customCulture.NumberFormat.NumberDecimalSeparator = ".";
Thread.CurrentThread.CurrentCulture = customCulture;

// var csv = "Index;Count;Depth;Simple;BVH Fwd;BWH Fwd Eff;BVH Bwd;BVH Bwd Eff\n";
// const int roundCount = 100;
// for (var i = 3; i <= 20; i++)
// {
//     var count = 1 << i;
//     float avgDepth = 0;
//     float avgSimpleTime = 0;
//     float avgBvhFwdTime = 0;
//     float avgBvhBwdTime = 0;
//     for (var round = 0; round < roundCount; round++)
//     {
//         Console.WriteLine("Test {0} Round {1}: {2}", i, round, count);
//         var tree = new BVH<Element>();
//         var elements = new List<Element>();
//
//         for (var j = 0; j < count; j++)
//         {
//             var element = new Element(j)
//             {
//                 Position = new Vector2(
//                     (Random.Shared.NextSingle() * 2 - 1) * 100,
//                     (Random.Shared.NextSingle() * 2 - 1) * 100
//                 )
//             };
//
//             tree.Add(element);
//             elements.Add(element);
//         }
//
//         var center = new Vector2(
//             (Random.Shared.NextSingle() * 2 - 1) * 100,
//             (Random.Shared.NextSingle() * 2 - 1) * 100
//         );
//         var radius = Random.Shared.NextSingle() * 9 + 1;
//
//
//         var stopwatch = Stopwatch.StartNew();
//         var right = elements.Where(element => Vector2.Distance(center, element.Position) < radius).ToHashSet();
//         stopwatch.Stop();
//         var simpleTime = stopwatch.ElapsedTicks;
//         Console.WriteLine("Simple Search: {0}", stopwatch.ElapsedTicks);
//
//         stopwatch = Stopwatch.StartNew();
//         var nearest = tree.FindNearest(center, radius);
//         stopwatch.Stop();
//         var bvhFwdTime = stopwatch.ElapsedTicks;
//         var bvhFwdEff = ((float)simpleTime / bvhFwdTime - 1) * 100;
//         Console.WriteLine("BVH Fwd Search: {0}", stopwatch.ElapsedTicks);
//         Console.WriteLine("BVH Fwd Efficiency: {0} %", bvhFwdEff);
//
//
//         foreach (var element in right.Where(element => !nearest.Remove(element)))
//             nearest.Add(element);
//
//
//         foreach (var element in nearest)
//         {
//             var distance = Vector2.Distance(center, element.Position);
//             if (distance > radius)
//             {
//                 Console.WriteLine("Out of bounds!");
//                 return;
//             }
//
//             Console.WriteLine(element + " " + distance);
//         }
//
//         var r = Random.Shared.Next(elements.Count);
//         stopwatch = Stopwatch.StartNew();
//         nearest = elements[r].FindNearest(radius);
//         stopwatch.Stop();
//         var bvhBwdTime = stopwatch.ElapsedTicks;
//         var bvhBwdEff = ((float)simpleTime / bvhBwdTime - 1) * 100;
//         Console.WriteLine("BVH Bwd Search: {0}", stopwatch.ElapsedTicks);
//         Console.WriteLine("BVH Bwd Efficiency: {0} %", bvhBwdEff);
//         Console.WriteLine();
//         avgDepth += tree.Depth();
//         avgSimpleTime += simpleTime;
//         avgBvhFwdTime += bvhFwdTime;
//         avgBvhBwdTime += bvhBwdTime;
//     }
//
//     avgDepth /= roundCount;
//     avgSimpleTime /= roundCount;
//     avgBvhFwdTime /= roundCount;
//     avgBvhBwdTime /= roundCount;
//
//     csv += $"{i};{count};{avgDepth};{avgSimpleTime};{avgBvhFwdTime};{(avgSimpleTime / avgBvhFwdTime - 1) * 100};{avgBvhBwdTime};{(avgSimpleTime / avgBvhBwdTime - 1) * 100}\n";
// }
//
// File.WriteAllText(@"D:\Projects\C#Projects\Auximun\IgdrasilSandbox\test.csv", csv);

var tree = new BVH2D<Element>();
var elements = new List<Element>();
Element element;
for (var j = 0; j < 100000; j++)
{
    element = new Element(j)
    {
        Position = new Vector2(
            (Random.Shared.NextSingle() * 2 - 1) * 100,
            (Random.Shared.NextSingle() * 2 - 1) * 100
        )
    };

    tree.OptimizedAdd(element);
    elements.Add(element);
}
element = new Element(-1)
{
    Position = new Vector2(
        (Random.Shared.NextSingle() * 2 - 1) * 100,
        (Random.Shared.NextSingle() * 2 - 1) * 100
    )
};

var stopwatch = Stopwatch.StartNew();
tree.OptimizedAdd(element);
stopwatch.Stop();
Console.WriteLine(stopwatch.Elapsed);

elements.Add(element);

var r = Random.Shared.Next(elements.Count);

stopwatch = Stopwatch.StartNew();
elements[r].Position = new Vector2(
    (Random.Shared.NextSingle() * 2 - 1) * 100,
    (Random.Shared.NextSingle() * 2 - 1) * 100
);
stopwatch.Stop();
Console.WriteLine(stopwatch.Elapsed);

internal class Element : BVH2DTransform<Element>
{
    private readonly int _index;

    public Element(int index)
    {
        _index = index;
    }

    public override string ToString()
    {
        return _index + " " + TreePosition;
    }

    protected override Vector2 TreePosition { get; set; }
    public Vector2 Position
    {
        get => TreePosition;
        set
        {
            TreePosition = value;
            Location?.Relocate();
        }
    }

    public override Content Serialize(Container container)
    {
        throw new NotImplementedException();
    }

    public override object Deserialize(Content data, Container container)
    {
        throw new NotImplementedException();
    }
}




