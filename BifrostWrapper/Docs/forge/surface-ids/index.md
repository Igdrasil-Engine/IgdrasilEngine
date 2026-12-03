---
title: Object ID, Material ID и integer attachments
order: 7
category: Rendering
tags: [forge, rune, ids, integer, mrt, msaa, picking]
related-api:
  - ForgeObjectIdRegistry
  - ForgeObjectIdentity
  - ForgeObjectIdMode
  - ForgeMaterial
  - ForgeFrame
  - ForgeRenderTarget
  - MeshRenderer
---

# Object ID, Material ID и integer attachments

Object ID определяет видимый объект или отдельный меш entity. Material ID
определяет экземпляр `ForgeMaterial`. Их можно записывать в G-buffer, читать
для поиска границ, SSR-фильтрации и picking. Фон очищается парой `(0, 0)`.

## Стабильные индексы

`context.ObjectIds` хранит полный CPU-ключ и выдаёт компактный ненулевой `uint`:

- `ForgeObjectIdMode.Entity` — ключ GUID entity, все её меши имеют один ID.
- `ForgeObjectIdMode.EntityMesh` — ключ `(GUID entity, meshIndex)`, каждый меш
  получает отдельный ID. Индекс должен быть неотрицательным и стабильным.

Это реестр полного ключа, а не усечение хеша GUID до 32 бит. Коллизии внутренних
хешей Dictionary не объединяют разные ключи. ID не освобождаются и не
переиспользуются до уничтожения контекста; исчерпание `uint` вызывает исключение.
`Guid.Empty` не допускается. GUID entity должны оставаться уникальными и неизменными.

Числовые GPU ID стабильны **в пределах контекста**, включая несколько проходов,
resize и повторную загрузку тех же ключей. Между запусками игры порядок выдачи
может отличаться: сохраняйте исходные GUID/индексы, а не GPU ID.

```csharp
frame.SetObjectIdentity(entity.GUID, meshIndex: 2,
    mode: ForgeObjectIdMode.EntityMesh);
frame.Draw(mesh, material, transform);

// Для всех мешей entity один объект:
frame.SetObjectIdentity(entity.GUID, mode: ForgeObjectIdMode.Entity);
```

Идентичность применяется к последующим Draw/DrawInstanced. `SetObjectId(0)`
сбрасывает её; другие ненулевые значения должны уже принадлежать реестру контекста.
Каждая команда сохраняет собственную копию Object ID и Material ID.

`material.MaterialId` назначается автоматически. Два материала с одинаковыми
shader stages и параметрами всё равно получают разные ID. Изменение параметров,
текстур или tint не меняет ID существующего экземпляра. Удалённый ID не выдаётся
новому материалу.

В ECS `SceneRenderer` назначает ID автоматически. Настройки `MeshRenderer`:

```csharp
renderer.ObjectIdMode = ForgeObjectIdMode.EntityMesh; // default
renderer.MeshIndex = -1; // default: назначить один раз при Capture
```

Назначенный MeshIndex сохраняется в компоненте, в том числе для невидимых мешей.
Пока entity живёт, удалённые индексы не переиспользуются даже при замене SceneRenderer. Явные индексы должны
быть уникальными внутри entity; дубликаты отвергаются. Не перенумеровывайте меши
после начала рендера. `SceneRenderer.Draw` восстанавливает прежний Object ID
кадра после своих draw-команд.

Автоматический Forge pipeline начинает каждый Pass с Object ID 0 и восстанавливает
предыдущее значение после Execute. В Scene callback задавайте идентичность
перед каждым объектом или вызывайте SceneRenderer.

## Integer render targets

Поддерживаются:

| Формат | Содержимое одного пикселя |
| --- | --- |
| `R32Uint` | Один точный `uint` |
| `Rg32Uint` | Два точных `uint`, удобно для Object/Material ID |
| `Rgba32Uint` | Четыре точных `uint` |

```csharp
using var scene = context.CreateRenderTarget(new ForgeRenderTargetOptions(width, height)
{
    ColorFormats = [ForgeRenderTargetColorFormat.Rgba16Float,
                    ForgeRenderTargetColorFormat.Rg32Uint],
    DepthFormat = ForgeRenderTargetDepthFormat.Depth32Float,
    Samples = 4
});
```

Rune описывает тот же layout:

```text
RenderTarget "Scene"
{
    Size Viewport
    ColorFormats Rgba16Float Rg32Uint
    DepthFormat Depth32Float
    Samples 4
}
```

Наличие integer attachment не добавляет shader outputs автоматически. Geometry
Pass должен записать соответствующий `SV_TargetN`. Объявления выходов, например:

```hlsl
struct GeometryOutput
{
    float4 color : SV_Target0;
    uint2 identities : SV_Target1;
};
// В существующем Fragment присвойте identities пару
// uint2(RuneObjectId(), RuneMaterialId()).
```

`RuneObjectId()` и `RuneMaterialId()` доступны в Rune Vertex и Fragment, которые
компилируются через Forge. Они читают данные текущего draw. Для сырых Slang/SPIR-V
объявите эквивалентный binding-контракт самостоятельно.

Целочисленные attachments очищаются нулями независимо от float `ClearColor`.
Blending для проходов с integer attachments должен быть выключен;
`PremultipliedAlphaBlend = true` отвергается. Load/Store работают как для остальных
attachments. Форматы и Samples проверяются по возможностям устройства.

## MSAA resolve без повреждения ID

При Samples > 1 Forge выбирает resolve по типу каждого attachment:

- нормализованные/float цвета — average;
- integer attachments — sample zero, без усреднения;
- depth/stencil — sample zero, как раньше.

На границе пиксель получает ID конкретного sample, а не смесь нескольких ID.
Это не голосование по покрытию и не выбор ближайшего sample. Из-за различия
с average resolve цвет на границе может содержать смесь поверхностей, тогда как
ID/depth относятся к sample zero. Если алгоритму нужна вся информация о покрытии,
одного resolved ID недостаточно.

Integer-текстуры создаются с nearest sampler. Для точных значений используйте
texel `Load`, а не линейную фильтрацию или цветовую упаковку.

## Передача ID следующему Rune Pass

`InputIds "Scene" 1` выбирает attachment с парой ID. Допустимы `Rg32Uint` и
`Rgba32Uint`, первые два канала означают Object ID и Material ID:

```text
Pass "Edges"
{
    Target "Edges"
    Draw Fullscreen
    InputIds "Scene" 1
    DepthTest Off
    DepthWrite Off
    Fragment = """
    // Доступны Sampler2D<uint4> RuneIds и
    // uint2 RuneLoadIds(uint2 pixel).
    // Здесь остаётся написать собственный код обработки границ.
    """
}
```

Это каркас Pass, не законченный shader. `RuneLoadIds` принимает целочисленные
координаты пикселя входной текстуры, не UV. При разных размерах целей пересчитайте
координаты. Чтение доступно и в Compute. InputIds должен быть сохранён более ранним
проходом; запрещено читать собственный output attachment.

Ручные аналоги: `material.SetIdTexture(texture)` и
`frame.Dispatch(program, target, ..., inputIds: texture)`.
Обычный `InputColor` предназначен для float/normalized входа; unsigned данные
передавайте через InputIds или типизированное Property.

## Произвольные unsigned-текстуры

Для отдельных карт Object ID, Material ID или другой integer-информации:

```text
Properties
{
    UIntTexture2D ObjectMap = ""
}
```

`material.SetTexture("ObjectMap", unsignedTexture)` сохраняет привязку. В Rune
объявляется `Sampler2D<uint4> ObjectMap`; для чтения используйте
`ObjectMap.Load(int3(pixel, 0))`. Выбирайте нужные `.x`, `.xy` или все четыре
компонента в соответствии с форматом.

`UIntTexture2D` принимает только unsigned color textures; обычный `Texture2D`
принимает float/normalized color textures. Типы проверяются при назначении.
Unsigned Property необходимо явно назначить перед Draw/Dispatch: `null` не
подменяется белой float-текстурой. `LoadTextures` также работает с этими свойствами,
если resolver возвращает текстуру нужного формата.

Storage targets поддерживают integer форматы при Samples 1. Для compute Rune
создаёт `RWTexture2D<uint>`, `RWTexture2D<uint2>` или `RWTexture2D<uint4>` и
соответствующую сигнатуру `RuneStore`. Поэтому compute может читать и записывать
ID без промежуточного преобразования во float.

## Instancing

`ForgeInstance.ObjectId` задаёт ID каждого экземпляра. Получайте его через
`context.ObjectIds.GetOrCreate(...)`; ноль означает использовать ID draw.
Material ID общий для batch, поскольку DrawInstanced использует один материал.

В пользовательский instanced Vertex добавьте вход
`[[vk::location(9)]] uint instanceObjectId`. Вызов
`RuneObjectId(instanceObjectId)` выбирает ID экземпляра или ID draw при нуле.
Передавайте результат во Fragment как `nointerpolation uint`. Без такого входа
`RuneObjectId()` продолжает возвращать ID всего draw.

## Readback и обратный поиск

```csharp
uint[] ids = scene.ReadColorUint32(index: 1);
uint objectId = ids[pixelIndex * 2];
uint materialId = ids[pixelIndex * 2 + 1];

if (context.ObjectIds.TryResolve(objectId, out var identity))
{
    // identity.EntityGuid и identity.MeshIndex; -1 означает всю entity.
}
if (context.TryGetMaterial(materialId, out var material))
{
    // Живой экземпляр ForgeMaterial. Реестр не удерживает его от освобождения.
}
```

ReadColorUint32 возвращает чередующиеся каналы без конвертации, ждёт GPU и
поддерживает все три unsigned-формата. Для автоматических целей используйте
`pipeline.ReadColorUint32(name, index)`. Для постобработки оставляйте данные на GPU;
CPU readback предназначен для picking, экспорта и проверок.

Targets, integer formats, InputIds и UIntTexture2D сохраняются при SPIR-V
прекомпиляции и в asset bundle. Runtime Slang для готовых shader assets не нужен.

Новые зарезервированные graphics bindings set 0: binding 12 — draw identity UBO,
binding 13 — ID sampler. Compute использует binding 13 для InputIds; собственного
Object/Material ID у compute dispatch нет, он читает ID из изображения.

См. также: [render targets](../render-targets/), [параметры материалов](../material-properties/),
[синтаксис Rune](../../rune/).
