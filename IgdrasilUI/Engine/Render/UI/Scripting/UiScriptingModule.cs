using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Documents.Elements;
using IgdrasilEngine.Engine.Render.UI.Events;
using IgdrasilEngine.Engine.Render.UI.Parsing;
using IgdrasilEngine.Engine.Render.UI.Runtime;
using IgdrasilEngine.Engine.Render.UI.Styles;
using IgdrasilEngine.Engine.Scripting;

namespace IgdrasilEngine.Engine.Render.UI.Scripting;

public class UiScriptingModule<TResult, TScript, TInterface> : Module<TInterface>
    where TInterface : IModuleInterface
{
    private readonly IScriptEngine<TResult, TScript, TInterface> _engine;
    private readonly UiScriptEventBridge<TResult, TScript, TInterface> _events;

    public UiScriptingModule(IScriptEngine<TResult, TScript, TInterface> engine)
    {
        _engine = engine;
        _events = new UiScriptEventBridge<TResult, TScript, TInterface>(engine);
    }

    public override string Name => "ui";
    public override string Version => "0.1.0";
    public override string? Description => "Igdrasil UI document, style, runtime, and event scripting bridge.";

    public override void Initialize(TInterface moduleInterface)
    {
        RegisterTypes(moduleInterface);
        RegisterParsing(moduleInterface);
        RegisterDocumentHelpers(moduleInterface);
        RegisterStyleHelpers(moduleInterface);
        RegisterRuntimeHelpers(moduleInterface);
        RegisterEvents(moduleInterface);
    }

    private static void RegisterTypes(TInterface moduleInterface)
    {
        moduleInterface.RegisterClass("Document", typeof(Document));
        moduleInterface.RegisterClass("Element", typeof(Element));
        moduleInterface.RegisterClass("ContainerElement", typeof(ContainerElement));
        moduleInterface.RegisterClass("TextElement", typeof(TextElement));
        moduleInterface.RegisterClass("ImageElement", typeof(ImageElement));
        moduleInterface.RegisterClass("Style", typeof(Style));
        moduleInterface.RegisterClass("StyleSheet", typeof(StyleSheet));
        moduleInterface.RegisterClass("UiRuntime", typeof(UiRuntime));
        moduleInterface.RegisterClass("UiScriptEvent", typeof(UiScriptEvent));
        moduleInterface.RegisterEnum("UiElementState", typeof(UiElementState));
    }

    private static void RegisterParsing(TInterface moduleInterface)
    {
        moduleInterface.RegisterFunction("parseHtml", (Func<string, Document>)UiHtmlParser.ParseDocument);
        moduleInterface.RegisterFunction("parseCss", (Func<string, StyleSheet>)UiCssParser.ParseStyleSheet);
        moduleInterface.RegisterFunction("parseStyle", (Func<string, Style>)(style => Style.Parse(style)));
    }

    private static void RegisterDocumentHelpers(TInterface moduleInterface)
    {
        moduleInterface.RegisterFunction("createDocument", (Func<Document>)(() => new Document { TagName = "document" }));
        moduleInterface.RegisterFunction("createElement", (Func<string, Element>)(tag => new Element { TagName = tag }));
        moduleInterface.RegisterFunction("createContainer", (Func<string, ContainerElement>)(tag => new ContainerElement { TagName = tag }));
        moduleInterface.RegisterFunction("createText", (Func<string, TextElement>)(text => new TextElement(text)));
        moduleInterface.RegisterFunction("createImage", (Func<string, ImageElement>)(source => new ImageElement(source)));

        moduleInterface.RegisterFunction("append", (Action<ContainerElement, Element>)((parent, child) => parent.Add(child)));
        moduleInterface.RegisterFunction("remove", (Func<ContainerElement, Element, bool>)((parent, child) => parent.Remove(child)));
        moduleInterface.RegisterFunction("query", (Func<Document, string, Element[]>)((document, selector) => document.Query(selector).ToArray()));
        moduleInterface.RegisterFunction("queryFirst", (Func<Document, string, Element?>)((document, selector) => document.Query(selector).FirstOrDefault()));

        moduleInterface.RegisterFunction("setAttribute", (Action<Element, string, string?>)((element, name, value) => element.SetAttribute(name, value)));
        moduleInterface.RegisterFunction("getAttribute", (Func<Element, string, string?>)((element, name) => element.GetAttribute(name)));
        moduleInterface.RegisterFunction("removeAttribute", (Func<Element, string, bool>)((element, name) => element.RemoveAttribute(name)));
        moduleInterface.RegisterFunction("addClass", (Action<Element, string>)AddClass);
        moduleInterface.RegisterFunction("removeClass", (Action<Element, string>)RemoveClass);
        moduleInterface.RegisterFunction("hasClass", (Func<Element, string, bool>)((element, className) => element.ClassList.Contains(className)));

        moduleInterface.RegisterFunction("setText", (Action<TextElement, string>)((element, text) => element.Text = text));
        moduleInterface.RegisterFunction("getText", (Func<TextElement, string>)(element => element.Text));
        moduleInterface.RegisterFunction("setImageSource", (Action<ImageElement, string?>)((element, source) => element.Source = source));
        moduleInterface.RegisterFunction("getImageSource", (Func<ImageElement, string?>)(element => element.Source));
    }

    private static void RegisterStyleHelpers(TInterface moduleInterface)
    {
        moduleInterface.RegisterFunction("setInlineStyle", (Action<Element, string>)((element, style) => element.Style = style));
        moduleInterface.RegisterFunction("getInlineStyle", (Func<Element, string>)(element => element.Style));
        moduleInterface.RegisterFunction("addStyleRule", (Action<StyleSheet, string, string>)((sheet, selector, style) => sheet.AddRule(selector, Style.Parse(style))));
        moduleInterface.RegisterFunction("clearStyleSheet", (Action<StyleSheet>)(sheet => sheet.Clear()));
    }

    private static void RegisterRuntimeHelpers(TInterface moduleInterface)
    {
        moduleInterface.RegisterFunction("createRuntime", (Func<Document, UiRuntime>)(document => new UiRuntime(document)));
        moduleInterface.RegisterFunction("updateRuntime", (Action<UiRuntime>)(runtime => runtime.Update()));
        moduleInterface.RegisterFunction("invalidateStyleSheet", (Action<UiRuntime>)(runtime => runtime.InvalidateStyleSheet()));
    }

    private void RegisterEvents(TInterface moduleInterface)
    {
        moduleInterface.RegisterValue("events", _events);
        moduleInterface.RegisterFunction("on", (Action<Element, string, TScript>)((element, eventName, script) => _events.Bind(element, eventName, script)));
        moduleInterface.RegisterFunction("onClick", (Action<Element, TScript>)((element, script) => _events.BindClick(element, script)));
        moduleInterface.RegisterValue("engine", _engine);
    }

    private static void AddClass(Element element, string className)
    {
        if (element.ClassList.Contains(className)) return;
        element.ClassList = [..element.ClassList, className];
    }

    private static void RemoveClass(Element element, string className)
    {
        element.ClassList = element.ClassList.Where(c => c != className).ToArray();
    }
}
