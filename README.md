<p align="center">
    <img src="./Content/Images/IgdrasilLogo.svg" width=250 alt="Igdrasil Engine Logo">
</p>
<h1 align="center">  Igdrasil Engine </h1>

[Documentation][docs]

---

## 📖 Overview / Обзор

<details open>
<summary><b>English</b></summary>

### General Concept

**Igdrasil Engine** is a highly modular, production-grade game engine built on the principles of **Layered Architecture** and **Plugin-based Design**. It provides a flexible foundation for game development with independent, interchangeable systems that can be combined according to project requirements.

The engine follows a strict hierarchical dependency structure, ensuring low coupling between modules and high reusability across different projects.

### Architecture Overview

The engine is organized into **6 main layers**:

#### 1. **Foundation Layer** (Core Dependencies)
Fundamental utilities and cross-cutting concerns:
- `IgdrasilMath` — Mathematical primitives and utilities
- `IgdrasilLogging` — Unified logging system
- `IgdrasilUtilities` — General-purpose utilities

#### 2. **Core Layer** (Engine Foundation)
The heart of the engine with minimal external dependencies:
- `IgdrasilCore` — Main engine systems and lifecycle management
- `IgdrasilECS` — Entity Component System (primary architecture pattern)

#### 3. **System Layer** (Independent Systems)
Modular subsystems that operate independently:
- `IgdrasilInput` — Input handling (keyboard, mouse, gamepad)
- `IgdrasilAudio` — Audio playback and management
- `IgdrasilUI` — User interface system
- `IgdrasilPhysics` — Physics simulation
- `IgdrasilCompute` — GPU/CPU compute operations
- `IgdrasilNetworking` — Network communication
- `IgdrasilProcedural` — Procedural generation tools
- `IgdrasilSceneSystem` — Scene management
- `IgdrasilDisco` — Module for distributed computing over network stack
- `IgdrasilAuto` — Automation utilities

#### 4. **Rendering Layer** (Pluggable Render Backends)
Abstraction and backend-specific renderers:
- `IgdrasilRender` — Rendering abstraction layer
- `IgdrasilOpenGL` — OpenGL
- `IgdrasilVulkan` — Vulkan (high-performance rendering)

#### 5. **Scripting Layer** (Runtime Script Engines)
Programmable behavior through multiple scripting languages:
- `IgdrasilScripting` — Base scripting framework
- `IgdrasilLuaScripting` — Lua support
- `IgdrasilJavaScriptScripting` — JavaScript support

#### 6. **Tools & Editor Layer** (Development Utilities)
Editor tools and utilities for development:
- `ProjectBuilder` — Project building
- `AstraBakery` — Asset processing and baking
- `SynLex` — Syntax and lexical analysis

#### 7. **Testing Layer** (Quality Assurance)
Comprehensive unit and integration testing:
- `EngineUnitTests` — Core engine tests
- `ModularEngineUnitTests` — Modular system tests
- `TestEnvironment` — Integration test environment

### Modularity Type: **Horizontal Modularity + Plugin Architecture**

| Aspect | Characteristic |
|--------|---|
| **Coupling** | **Low Coupling** — Independent systems (Audio, Physics, Input, Networking) operate with minimal or no dependencies on each other |
| **Architecture Pattern** | **Layered Architecture** — Clear hierarchical dependency flow: Foundation → Core → Systems → Specialized Engines |
| **Extensibility Model** | **Plugin-like** — New systems added as separate projects without modifying core |
| **Coupling** | **Low Coupling** — Each module (DLL) depends only on necessary lower layers |
| **Cohesion** | **High Cohesion** — Each module has a single, well-defined responsibility |

### Key Characteristics

✓ **Independent Development** — Teams can work on Audio, Physics, Rendering separately  
✓ **Interchangeable Components** — Swap OpenGL for Vulkan without rewriting game logic  
✓ **Reusable Modules** — Import any module into external projects  
✓ **Testable Architecture** — Dedicated test projects for each module  
✓ **Scalable Design** — Easily add new systems as independent modules  
✓ **Production-Ready** — Professional-grade architecture suitable for shipped titles  

### Used In Projects

Igdrasil Engine powers several advanced projects:

- **[SpaceExplorationProgram][sep]** — Realistic space agency simulator featuring near and far space exploration with relativistic physics (In Development)
- **[OpenOptics][oo]** — Optical systems simulation with precise light path tracing (Coming Soon)
- **Internal Projects** — Various proprietary applications leveraging the engine's modular architecture

</details>

<details>
<summary><b>Русский</b></summary>

### Общая концепция

**Igdrasil Engine** — это высокомодульный, production-grade движок, построенный на принципах **слоистой архитектуры** и **plugin-based design**. Он предоставляет гибкую основу для разработки игр с независимыми, взаимозаменяемыми системами, которые можно комбинировать в соответствии с требованиями проекта.

Движок следует строгой иерархической структуре зависимостей, обеспечивая слабую связанность между модулями и высокую переиспользуемость в различных проектах.

### Архитектурный обзор

Движок организован в **6 основных слоёв**:

#### 1. **Фундаментальный слой** (Базовые зависимости)
Фундаментальные утилиты и сквозные функции:
- `IgdrasilMath` — Математические примитивы и утилиты
- `IgdrasilLogging` — Единая система логирования
- `IgdrasilUtilities` — Универсальные утилиты

#### 2. **Слой ядра** (Основа движка)
Сердце движка с минимальными внешними зависимостями:
- `IgdrasilCore` — Главные системы движка и управление жизненным циклом
- `IgdrasilECS` — Entity Component System (основной паттерн архитектуры)

#### 3. **Системный слой** (Независимые системы)
Модульные подсистемы, работающие независимо:
- `IgdrasilInput` — Обработка ввода (клавиатура, мышь, геймпад)
- `IgdrasilAudio` — Воспроизведение и управление звуком
- `IgdrasilUI` — Система пользовательского интерфейса
- `IgdrasilPhysics` — Физическая симуляция
- `IgdrasilCompute` — GPU/CPU вычисления
- `IgdrasilNetworking` — Сетевая коммуникация
- `IgdrasilProcedural` — Инструменты процедурной генерации
- `IgdrasilSceneSystem` — Управление сценами
- `IgdrasilDisco` — Молдуль распределённых вычислений над сетевым стеком
- `IgdrasilAuto` — Утилиты автоматизации

#### 4. **Слой рендеринга** (Подключаемые серверные части)
Абстракция и специфичные для серверной части рендереры:
- `IgdrasilRender` — Слой абстракции рендеринга
- `IgdrasilOpenGL` — OpenGL 
- `IgdrasilVulkan` — Vulkan (высокопроизводительный рендеринг)

#### 5. **Слой скриптов** (Runtime скриптовые системы)
Программируемое поведение через несколько языков скриптов:
- `IgdrasilScripting` — Базовая framework для скриптов
- `IgdrasilLuaScripting` — Поддержка Lua
- `IgdrasilJavaScriptScripting` — Поддержка JavaScript

#### 6. **Слой инструментов и редактора** (Утилиты разработки)
Инструменты редактора и утилиты для разработки:
- `ProjectBuilder` — Сборка проектов
- `AstraBakery` — Обработка и запекание ассетов
- `SynLex` — Синтаксический и лексический анализ

#### 7. **Слой тестирования** (Обеспечение качества)
Комплексное модульное и интеграционное тестирование:
- `EngineUnitTests` — Тесты ядра движка
- `ModularEngineUnitTests` — Тесты модульных систем
- `TestEnvironment` — Среда интеграционного тестирования

### Тип модульности: **Горизонтальная модульность + Plugin архитектура**

| Аспект | Характеристика |
|--------|---|
| **Тип модульности** | **Горизонтальная** — Независимые системы (Audio, Physics, Input, Networking) работают без зависимостей или с минимальными зависимостями друг от друга |
| **Паттерн архитектуры** | **Слоистая архитектура** — Четкая иерархия потока зависимостей: Foundation → Core → Systems → Specialized Engines |
| **Модель расширяемости** | **Plugin-подобная** — Новые системы добавляются как отдельные проекты без изменения ядра |
| **Связанность** | **Слабая связанность** — Каждый модуль (DLL) зависит только от необходимых нижних слоёв |
| **Когезия** | **Высокая когезия** — Каждый модуль имеет одну, хорошо определённую цель |

### Ключевые характеристики

✓ **Независимая разработка** — Команды могут работать над Audio, Physics, Rendering отдельно  
✓ **Взаимозаменяемые компоненты** — Замена OpenGL на Vulkan без переписывания игровой логики  
✓ **Переиспользуемые модули** — Импортируйте любой модуль во внешние проекты  
✓ **Тестируемая архитектура** — Отдельные тестовые проекты для каждого модуля  
✓ **Масштабируемый дизайн** — Легко добавляйте новые системы как независимые модули  
✓ **Production-ready** — Профессиональная архитектура, подходящая для выпущенных игр  

### Используется в проектах

Igdrasil Engine питает несколько передовых проектов:

- **[SpaceExplorationProgram][sep]** — Реалистичный симулятор космического агенства с исследованием ближнего и дальнего космоса с релятивистской физикой (в разработке)
- **[OpenOptics][oo]** — Симуляция оптических систем с точным трассированием светового пути (скоро релиз)
- **Внутренние проекты** — Различные собственные приложения, использующие модульную архитектуру движка

</details>

---

## 🔗 References
[docs]: https://alexander1248.github.io/IgdrasilEngine
[sep]: https://github.com/placeholder/SpaceExplorationProgram
[oo]: https://github.com/placeholder/OpenOptics
