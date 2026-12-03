---
title: Bifrost Docs
order: 1
category: Architecture
tags: [bifrost, rendering]
---

# Bifrost

Управляемая обёртка встроенного Bifrost Forge, подготовка шейдеров и CPU-утилиты
для ресурсов. Окна, устройства и GPU-команды исполняет нативный Bifrost.

## Разделы

- [Shader System](./shaders/)
- [Bifrost Forge из C#](./forge/)
- [Синтаксис Rune и свойства проходов](./rune/)
- [Параметры и текстуры материалов](./forge/material-properties/)
- [Object ID, Material ID и integer attachments](./forge/surface-ids/)

## Состав библиотеки

- `Forge` — контекст, окно, ресурсы и кадры через C ABI.
- `Shaders` и определения в `Primitives/Shaders` — компиляция, Rune, shader metadata.
- `Core/RenderPaths` — независимый выбор описания пути рендера и его требований.
- `Projections` — математические проекции на IgdrasilMath.
- `Primitives/Image/RawImage`, `Primitives/Font`, `Tools/AtlasGenerator` — CPU-подготовка изображений и атласов.

Устаревшие managed-окна, device sessions, presentation loop, GPU-интерфейсы и
заглушки удалены после переноса выполнения рендера в native Forge.
