using System.Xml;
using System.Xml.Linq;
using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Documents.Elements;

namespace IgdrasilEngine.Engine.Render.UI.Parsing;

/// <summary>
/// Parses strict HTML-like markup as XML/XHTML. This keeps UI markup predictable and easy to hot-reload.
/// </summary>
public sealed class UiHtmlParser
{
    private const string FragmentRoot = "__igdrasil_ui_fragment";

    public static Document ParseDocument(string html) => new UiHtmlParser().Parse(html);

    public Document Parse(string html)
    {
        try
        {
            var root = XElement.Parse(WrapFragment(html), LoadOptions.PreserveWhitespace | LoadOptions.SetLineInfo);
            var document = new Document { TagName = "document" };

            if (root.Name.LocalName == FragmentRoot)
            {
                AppendChildren(document, root);
                return document;
            }

            if (root.Name.LocalName == "document")
            {
                ApplyAttributes(document, root);
                AppendChildren(document, root);
                return document;
            }

            document.Add(CreateElement(root));
            return document;
        }
        catch (XmlException ex)
        {
            throw new UiParseException(ex.Message, ex.LinePosition);
        }
    }

    private static string WrapFragment(string html) => $"<{FragmentRoot}>{html}</{FragmentRoot}>";

    private static void AppendChildren(ContainerElement parent, XElement source)
    {
        foreach (var node in source.Nodes())
        {
            switch (node)
            {
                case XElement element:
                    parent.Add(CreateElement(element));
                    break;

                case XCData cdata:
                    AddTextIfMeaningful(parent, cdata.Value);
                    break;

                case XText text:
                    AddTextIfMeaningful(parent, text.Value);
                    break;
            }
        }
    }

    private static Element CreateElement(XElement source)
    {
        var tag = source.Name.LocalName;
        var element = tag.ToLowerInvariant() switch
        {
            "text" => CreateTextElement(source),
            "img" or "image" => CreateImageElement(source),
            "div" or "panel" or "container" or "document" => new ContainerElement { TagName = tag },
            _ when HasMeaningfulChildren(source) => new ContainerElement { TagName = tag },
            _ => new Element { TagName = tag }
        };

        ApplyAttributes(element, source);

        if (element is ContainerElement container)
            AppendChildren(container, source);

        return element;
    }

    private static TextElement CreateTextElement(XElement source)
    {
        var text = AttributeValue(source, "value") ?? AttributeValue(source, "text") ?? source.Value;
        return new TextElement(text);
    }

    private static ImageElement CreateImageElement(XElement source)
    {
        var image = new ImageElement(AttributeValue(source, "src") ?? AttributeValue(source, "source") ?? string.Empty)
        {
            Alt = AttributeValue(source, "alt")
        };
        return image;
    }

    private static void ApplyAttributes(Element element, XElement source)
    {
        foreach (var attribute in source.Attributes())
        {
            var name = attribute.Name.LocalName;
            var value = attribute.Value;

            switch (element)
            {
                case TextElement text when name is "value" or "text":
                    text.Text = value;
                    continue;
                case ImageElement image when name is "src" or "source":
                    image.Source = value;
                    continue;
                case ImageElement image when name == "alt":
                    image.Alt = value;
                    continue;
            }

            element.SetAttribute(name, value);
        }
    }

    private static string? AttributeValue(XElement element, string name) =>
        element.Attribute(name)?.Value;

    private static bool HasMeaningfulChildren(XElement element) =>
        element.Nodes().Any(node =>
            node is XElement ||
            node is XCData cdata && !string.IsNullOrWhiteSpace(cdata.Value) ||
            node is XText text && !string.IsNullOrWhiteSpace(text.Value));

    private static void AddTextIfMeaningful(ContainerElement parent, string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return;
        parent.Add(new TextElement(value));
    }
}
