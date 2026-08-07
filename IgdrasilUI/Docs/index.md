---
title: IgdrasilUI - Dynamic UI Documents
description: DOM-like UI tree, CSS-like styles, runtime caches, XML markup, events, and scripting integration.
category: Modules
tags: [UI, DOM, CSS, Scripting]
order: 0
---

**IgdrasilUI** is a retained-mode UI module built around a raw document tree and external runtime caches. The document stores semantic data only: tags, ids, classes, attributes, inline styles, children, and interaction state. Computed styles, layout boxes, render commands, and hit-test data are kept in `UiRuntime`.

## Quick Start

```csharp
using IgdrasilEngine.Engine.Render.UI;
using IgdrasilEngine.Engine.Render.UI.Components;
using IgdrasilEngine.Engine.Render.UI.Parsing;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;

var collection = new Collection();
UiSystem.Initialize(collection);

var ui = new UiDocumentComponent();
ui.LoadMarkup("""
<panel id="inventory" class="window">
    <text class="title">Inventory</text>
    <image src="icons/sword.png" alt="Sword" />
</panel>
""");
ui.LoadStyleSheet("""
.window {
    layout-direction: column;
    padding: 12px;
    gap: 8px;
}

.title:hover {
    color: #ffffff;
}
""");

var entity = new Entity { Name = "Inventory UI" };
entity.AddComponent(ui);
collection.Entities.Add(entity);
```

## Architecture

```
Document / Element
  raw tag, id, classes, attributes
  raw inline style
  children and UI state

UiRuntime
  UiStyleCache
  UiLayoutCache
  UiRenderCache
  UiInvalidationTracker
```

The important rule is separation of ownership:

- `Element` is raw UI structure.
- `StyleSheet` is raw styling intent.
- `ComputedStyle` is a derived cache value.
- `UiRuntime` owns derived data and invalidation.
- Render backends consume runtime caches instead of mutating the document.

In ECS, `UiDocumentComponent` owns the document and runtime, while `UiRuntimeSystem` updates the runtime each frame.

## Documents

Documents are built from `Element` nodes. Containers use ordered children, because layout order, draw order, and hit testing depend on order.

```csharp
var document = new Document { TagName = "document" };
var root = new ContainerElement { TagName = "panel", Id = "root" };
var title = new TextElement("Main Menu") { Class = "title" };

root.Add(title);
document.Add(root);
```

Query supports the first useful selector set:

```csharp
var root = document.Query("#root").FirstOrDefault();
var titleElements = document.Query(".title");
var textElements = document.Query("text");
```

## XML Markup

`UiHtmlParser` parses strict HTML-like markup as XML/XHTML. This keeps hot reload predictable and gives clear parser errors.

```xml
<panel id="hud" class="overlay">
    <text id="score">Score: 0</text>
    <image src="icons/heart.png" alt="Health" />
</panel>
```

The parser supports:

- `<document>` as explicit root.
- XML fragments without a root wrapper.
- text nodes and CDATA.
- `id`, `class`, and `style` attributes.
- `text`, `image`/`img`, `panel`, `div`, `container`, and custom tags.

Because markup is XML-backed, attributes must be quoted and void elements should be self-closing:

```xml
<image src="portrait.png" />
```

## Styles

`UiCssParser` parses CSS-like rules into `StyleSheet`.

```css
panel {
    layout-direction: column;
    gap: 8px;
}

.button:hover {
    background-color: #334155;
}
```

Supported selectors are intentionally small:

- `*`
- tag names, such as `text`
- `.class`
- `#id`
- pseudo states: `:hover`, `:active`, `:pressed`, `:focus`, `:focused`, `:disabled`, `:enabled`

## Events

Elements expose pointer events and a click event:

```csharp
button.OnClick += (element, e) =>
{
    Console.WriteLine($"Clicked {element.Id}");
};
```

State is stored on the raw element because it is semantic interaction data:

```csharp
button.IsHovered = true;
button.IsActive = false;
button.IsDisabled = false;
```

When state changes, `UiRuntime` invalidates style and paint caches, so selectors like `.button:hover` are recalculated.

## ECS Integration

UI is integrated through ECS, not a separate service container. Add `UiRuntimeSystem` to a collection and attach `UiDocumentComponent` to UI entities.

```csharp
var collection = new Collection();
UiSystem.Initialize(collection); // Adds UiRuntimeSystem once.

var entity = UiSystem.CreateEntity(markup, css);
collection.Entities.Add(entity);
```

The component can also be created manually:

```csharp
var component = new UiDocumentComponent();
component.LoadMarkup(markup);
component.LoadStyleSheet(css);

var entity = new Entity { Name = "HUD" };
entity.AddComponent(component);
```

`UiSystem.Initialize(collection)` adds both `UiRuntimeSystem` and `UiRenderSystem`.
`UiRuntimeSystem` calls `EnsureRuntime()` on start and `runtime.Update()` on update when `AutoUpdate` is enabled.
`UiRenderSystem` registers UI entities in the renderer-level `RenderPipeline`.

## Rendering

Rendering is connected to `IgdrasilRender`, not directly to `SceneSystem`.

```csharp
var entity = UiSystem.CreateEntity(markup, css);

var render = entity.GetComponent<UiRenderComponent>();
render.RenderOrder = 10_000;
render.PixelSnap = true;
render.CanvasSize = new IVector2(1920, 1080);
render.Renderer = UiCommandRenderer.Immediate;
render.RegisterFont(new Font("DefaultUI", "Assets/Fonts/Default.ttf", 32));
```

The render flow is:

```
UiDocumentComponent
  -> UiRuntime
  -> UiRenderTreeBuilder
  -> IUiRenderCommand[]
  -> IUiCommandRenderer
  -> current RenderPipeline target
```

`RenderPipeline.Render(viewport, delta)` renders all registered passes into the currently bound target. Projects using `IgdrasilSceneSystem` get this call after `scene.Render(...)`; projects without scenes can call it from their own render loop.

`UiRenderComponent.CanvasSize` controls the logical UI canvas. When it is not set, UI uses `viewport.ViewRect`. When it is set, layout and screen-space shader projection use the canvas size instead of the framebuffer size, so the same UI can scale across different targets.

The first backend, `UiCommandRenderer.Immediate`, draws rectangles, images, and text with a screen-space shader. Text uses the existing `Font` atlas/UV data from `IgdrasilRender`; register fonts on `UiRenderComponent` and refer to them through `font-family`.

## Scripting

The scripting integration is implemented as `UiScriptingModule<TResult, TInterface>`. It works with any `IScriptEngine<TResult, TInterface>`.

```csharp
using IgdrasilEngine.Engine.Render.UI;
using IgdrasilEngine.Engine.Render.UI.Scripting;
using IgdrasilEngine.Engine.Scripting.Lua;

var engine = new LuaEngine();
engine.RegisterModule(new UiScriptingModule<object[], LuaModuleInterface>(engine));
```

Script-side helpers include:

- `parseHtml(markup)`
- `parseCss(css)`
- `query(document, selector)`
- `queryFirst(document, selector)`
- `append(parent, child)`
- `setAttribute(element, name, value)`
- `addClass(element, className)`
- `removeClass(element, className)`
- `setText(textElement, value)`
- `on(element, eventName, script)`
- `onClick(element, script)`

When event scripts run, two globals are set:

- `self` - current target element.
- `event` - `UiScriptEvent` with `Name`, `Target`, `CurrentTarget`, `X`, `Y`, `Button`, and `Handled`.

## Current Scope

IgdrasilUI currently provides document parsing, CSS-like styling, ECS runtime updates, render-pass registration, simple vertical layout, and immediate rendering for rectangles/images/text. Rich text rendering, clipping, batching, and advanced layout are the next layers.

---

**Project:** Igdrasil Engine  
**Author:** Alexander Izmailov  
**Ownership:** Igdrasil Project  
**Version:** 0.5  
**License:** [Proprietary License](license)
