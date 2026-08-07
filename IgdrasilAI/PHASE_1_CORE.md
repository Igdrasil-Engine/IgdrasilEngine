# IgdrasilAI — Phase 1: Core Abstractions

## Что реализовано в Phase 1

### Core Components (Neural/Core/)

#### 1. **INeuralComponent** (`INeuralComponent.cs`)
Базовый интерфейс для всех компонентов нейросетевой инфраструктуры.

**Состояния:**
- `Uninitialized` → `Initializing` → `Ready` → `Processing` / `Error` → `Shutdown`

```csharp
public interface INeuralComponent : IDisposable
{
    string ComponentId { get; }
    string ComponentType { get; }
    NeuralComponentState State { get; }
    INeuralComponentInfo ComponentInfo { get; }
    Task InitializeAsync(CancellationToken ct = default);
    Task ShutdownAsync();
}
```

#### 2. **INeuralBackend** (`INeuralBackend.cs`)
Интерфейс для бэкендов (TorchSharp, ONNX, PyTorch, llama.cpp).

**Поддерживаемые устройства:**
- CPU
- CUDA (NVIDIA GPU)
- HIP (AMD GPU)
- Metal (Apple)
- TPU

```csharp
public interface INeuralBackend : INeuralComponent
{
    IReadOnlyList<IComputeDevice> AvailableDevices { get; }
    IComputeDevice ActiveDevice { get; set; }
    Task<ILoadedModel> LoadModelAsync(string modelPath);
    bool SupportsAsyncInference { get; }
    string BackendVersion { get; }
}
```

#### 3. **INeuralTensor** (`INeuralTensor.cs`)
Унифицированный тензор для работы с любым бэкендом.

**Поддерживаемые типы данных:**
- Float32, Float64
- Int32, Int64
- BFloat16, Float16
- Bool, Complex64

**Операции:**
- `GetDataAsFloatAsync()` / `GetDataAsIntAsync()`
- `SetDataAsync()`
- `MoveToDeviceAsync()`
- `NormalizeAsync()`
- `ApplyActivationAsync()`

**SimpleTensor** - простая CPU реализация (готова к использованию)

```csharp
var tensor = new SimpleTensor(
    shape: new[] { 1, 3, 224, 224 },
    dataType: NeuralDataType.Float32,
    device: backend.ActiveDevice,
    data: imageData
);
```

#### 4. **INeuralBackendRegistry** (`INeuralBackendRegistry.cs`)
Реестр для регистрации и управления бэкендами.

```csharp
var registry = new NeuralBackendRegistry();
registry.RegisterBackend("TorchSharp", () => new TorchSharpBackend());
registry.SetDefaultBackend("TorchSharp");
var backend = registry.GetDefaultBackend();
```

#### 5. **ITokenizer** (`ITokenizer.cs`)
Интерфейс для текстовых токенизаторов.

```csharp
public interface ITokenizer : INeuralComponent
{
    int VocabularySize { get; }
    Task<int[]> EncodeAsync(string text);
    Task<string> DecodeAsync(int[] tokenIds);
    Task<int> CountTokensAsync(string text);
    Task<int[][]> EncodeBatchAsync(IEnumerable<string> texts);
}
```

**Специальные токены:**
- BOS (Begin of Sequence)
- EOS (End of Sequence)
- UNK (Unknown)
- PAD (Padding)
- MASK (для BERT-like моделей)

#### 6. **ILanguageModel** (`ILanguageModel.cs`)
Интерфейс для Language Models.

```csharp
public interface ILanguageModel : INeuralComponent
{
    Task LoadModelAsync(string modelPath);
    Task UnloadModelAsync();
    Task<int[]> PredictNextAsync(int[] tokenIds, int topK = 40, float topP = 0.95f);
    IAsyncEnumerable<int> GenerateAsync(string prompt, int maxTokens = 100);
}
```

**Конфигурация генерации:**
- `maxTokens` - максимум токенов
- `topK` - top-K sampling
- `topP` - nucleus (top-P) sampling
- `temperature` - контроль "творчества"
- `frequencyPenalty` / `presencePenalty` - контроль повторений
- `numBeams` - beam search

## Структура файлов

```
IgdrasilAI/
├── Neural/
│   └── Core/
│       ├── INeuralComponent.cs        ✅ Готов
│       ├── INeuralBackend.cs          ✅ Готов
│       ├── INeuralTensor.cs           ✅ Готов + SimpleTensor
│       ├── INeuralBackendRegistry.cs  ✅ Готов
│       ├── ITokenizer.cs              ✅ Готов
│       └── ILanguageModel.cs          ✅ Готов
├── Docs/
│   ├── index.md                       ✅ Готов
│   └── license.md                     ✅ Готов
├── GlobalUsings.cs                    ✅ Готов
└── IgdrasilAI.csproj                  ✅ Готов
```

## Следующие этапы

### Phase 2: Backends
- [ ] **TorchSharp Backend** - нативное выполнение PyTorch моделей
- [ ] **ONNX Backend** - ONNX Runtime обёртка
- [ ] **PyTorch Backend** - CPython subprocess обёртка
- [ ] **llama.cpp Backend** - оптимизированные LLM модели

### Phase 3: Text (LLM)
- [ ] **TiktokenTokenizer** - OpenAI tokenizer
- [ ] **HFTokenizer** - HuggingFace tokenizers wrapper
- [ ] **LLMBase** - базовая реализация ILanguageModel
- [ ] Примеры с GPT2, Llama, Mistral

### Phase 4: Speech
- [ ] **Audio Processing** - обработка аудио
- [ ] **STT Pipeline** - Speech-to-Text
- [ ] **TTS Pipeline** - Text-to-Speech

### Phase 5: Training
- [ ] **ITrainableModel** - интерфейс обучения
- [ ] **Optimizer / Loss** - компоненты обучения
- [ ] **Fine-tuning** примеры

## Как использовать Phase 1

```csharp
// 1. Инициализируем реестр
var registry = new NeuralBackendRegistry();

// 2. Регистрируем бэкенды (будут добавлены в Phase 2)
// registry.RegisterBackend("TorchSharp", () => new TorchSharpBackend());
// registry.SetDefaultBackend("TorchSharp");

// 3. Работаем с унифицированными типами
var device = new ComputeDevice { /* ... */ };
var tensor = new SimpleTensor(new[] { 1, 3, 224, 224 }, NeuralDataType.Float32, device);

// 4. В Phase 2 подменим реализации бэкендов без изменения кода выше
```

## Дизайн решения

### Почему унифицированный интерфейс?

1. **Портативность** - пишешь раз, работает везде
2. **Гибкость** - легко переключаться между бэкендами
3. **Расширяемость** - новые бэкенды добавляются без изменения кода
4. **Тестируемость** - можно использовать SimpleTensor для unit-тестов

### Слои архитектуры

```
Application Code (LLM, STT, Vision)
         ↓
Unified Interfaces (ILanguageModel, ITokenizer, etc)
         ↓
Backend Implementations (TorchSharp, ONNX, Python, llama.cpp)
         ↓
Compute Devices (CPU, GPU, TPU)
         ↓
Hardware
```

### Почему IAsyncEnumerable для streaming?

- Real-time генерация текста (токен за токеном)
- Streaming STT/TTS (чанк за чанком)
- Эффективное использование памяти
- Готовность к cancellation

## Документация

- **[Основная документация](Docs/index.md)** - вся информация о модуле
- **[Лицензия](Docs/license.md)** - лицензионное соглашение

---

**Status:** Phase 1 ✅ Complete  
**Next:** Phase 2 (Backend implementations)
