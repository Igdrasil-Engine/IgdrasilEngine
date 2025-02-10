using IgdrasilEngine.Engine.Render.UI.DocmentSystem;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Elements;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Style;
using Silk.NET.Vulkan;
using Image = IgdrasilEngine.Engine.Render.UI.DocmentSystem.Elements.Image;
using Viewport = IgdrasilEngine.Engine.Graphics.Structures.Viewport;

namespace EngineUnitTests;

[TestFixture]
public class UITests
{
    [Test]
    public void TestTextProcessor()
    {
        Console.WriteLine(TextProcessor.Execute("# + $seq * $count", new Dictionary<string, string>
        {
            {"count", "8"},
            {"seq", "F"}
        }));
    }
    [Test]
    public void TestDocument()
    {
        var document = new UIDocument();
        document.Children.Add(new Button());
        var div = new Division();
        div.Children.Add(new Image{Source = "Tilemap"});
        div.Children.Add(new Text{Content = "Hello World"});
        document.Children.Add(div);
        var doc = UIDocument.Serialize(document);
        Console.WriteLine(doc);
        var restored = UIDocument.Serialize(UIDocument.Deserialize(doc)!);
        Assert.That(doc, Is.EqualTo(restored));
    }

    [Test]
    public void TestStyleSheet()
    {
        const string css =
            """
            @import url("universal.css");


            h2 {
                text-align: center;
            }

            .container {
                display: flex;
                flex-wrap: wrap;
                flex-direction: row;
                justify-content: space-around;
                margin: 30 30;
            }



            .card-container {
                list-style: none;
                display: flex;
                flex-direction: row;
                justify-content: space-around;
                align-items: center;
                flex-wrap: wrap;
            }



            main {
                border-style: solid;
                border-radius: 1;
                border-width: 1;
                margin: 1;
            }
            """;
        var restored = StyleSheet.Serialize(StyleSheet.Deserialize(css));
        Console.WriteLine(restored);
        Assert.That(restored.Replace(" ", "").Replace("\t", "").Replace("\n", "").Replace("\r", ""),
            Is.EqualTo(css.Replace(" ", "").Replace("\t", "").Replace("\n", "").Replace("\r", "")));
    }

    [Test]
    public void TestStyleApply()
    {
        const string css =
            """
            @var a 5;
            @var sh 8 + $a;
            document {
                margin: (5 + $sh) (14 - $sh) 3 8;
                background: rgba(173 - $sh, 43 + $sh, 117, 195);
            }
            """;
        var sheet = StyleSheet.Deserialize(css);
        var document = new UIDocument();
        
        Console.WriteLine(document.Margin + " " + document.Background);
        sheet.Apply(document);
        Console.WriteLine(document.Margin + " " + document.Background);
    }
}