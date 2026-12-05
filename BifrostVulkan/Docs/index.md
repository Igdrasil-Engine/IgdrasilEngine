---
title: Bifrost Vulkan Docs
order: 1
category: Architecture
tags: [bifrost, vulkan]
---

# Bifrost Vulkan

Управляемые инструменты компиляции шейдеров для Vulkan и каталог render-path metadata.
Исполнение Vulkan и presentation находятся в нативном адаптере Bifrost; C#-доступ
к рендеру предоставляет [Bifrost Forge](../../BifrostWrapper/Docs/forge/index.md).

## Разделы

- [Shader Compilation](./shaders/)

`VulkanRenderPathCatalog` сохраняет описания путей для выбора конфигурации.
Каталог не создаёт устройства и не исполняет GPU-команды.
