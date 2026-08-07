# SynLex v2.0 - Вариативный анализ с графом состояний

## Новая функциональность: Граф вариантов

SynLex теперь поддерживает **вариативный анализ** - как в продвинутых движках регулярных выражений (NFA).

### Как это работает

#### 1. **Граф вариантов в парсинге**

Вместо выбора первого совпадающего правила, парсер:
- Создает граф всех возможных путей разбора
- Параллельно исследует все варианты
- Автоматически **схлопывает** неуспешные ветки
- Возвращает все валидные варианты

```csharp
var parser = new Parser()
    .AddRule(rule1)
    .AddRule(rule2);

// Включаем вариативный режим
parser.EnableVariants = true;

// Получаем ВСЕ возможные варианты разбора
var result = parser.AnalyzeWithVariants(tokens);

if (result.IsAmbiguous)
{
    Console.WriteLine($"Найдено {result.Results.Count} вариантов разбора!");
    foreach (var ast in result.Results)
    {
        // Обработка каждого варианта
    }
}
```

#### 2. **Схлопывание веток**

Если путь разбора не может быть завершен успешно, ветка автоматически схлопывается:

```
Входные токены: [2, +, +, 3]

Граф вариантов:
├─ Правило 1: "число" → ✓ совпало (токен 2)
│   └─ Далее: [+, +, 3]
│       ├─ Правило 2: "бинарная операция" → ✗ требует 3 токена подряд
│       └─ ✗ Ветка схлопнулась
└─ Правило 2: "бинарная операция" → ✗ не начинается с числа

Результат: 0 вариантов (все ветки схлопнулись)
```

#### 3. **Вариативная компиляция**

Компилятор также поддерживает вариативный режим:

```csharp
var compiler = new Compiler<int>();
compiler.EnableVariants = true;

var result = compiler.CompileWithVariants(ast);

if (result.Results.Count > 1)
{
    Console.WriteLine("Множественные варианты компиляции:");
    foreach (var value in result.Results)
        Console.WriteLine($"  - {value}");
}
```

Каждая комбинация скомпилированных подузлов создает отдельный вариант.

---

## Исправленные проблемы

### ✅ Проблема #1: Результаты компиляции веток не использовались

**Было:**
```csharp
private T CompileNode(AbstractSyntaxTree node, Dictionary<string, object> context)
{
    var compiledBranches = new List<T>();
    foreach (var branch in node.Branches)
    {
        compiledBranches.Add(CompileNode(branch, context));
    }
    // ← compiledBranches НЕ ПЕРЕДАВАЛИСЬ в правила!
    
    foreach (var rule in _rules)
    {
        var result = rule.Apply(node, context);  // context не содержит веток
        if (result != null) return result;
    }
}
```

**Стало:**
```csharp
private List<T> CompileNodeWithVariants(AbstractSyntaxTree node, CompilerContext context)
{
    // Компилируем все подузлы
    var branchVariants = new List<List<object>>();
    foreach (var branch in node.Branches)
    {
        var compiled = CompileNodeWithVariants(branch, context);
        branchVariants.Add(compiled.Cast<object>().ToList());
    }
    
    // Генерируем все комбинации
    var combinations = GenerateCombinations(branchVariants);
    
    foreach (var combination in combinations)
    {
        context.CompiledBranches = combination;  // ✓ Передаем в контекст!
        
        foreach (var rule in _rules)
        {
            var result = rule.Apply(node, context);
            if (result != null) results.Add(result);
        }
    }
}
```

Теперь правила компиляции получают доступ к скомпилированным подузлам через `context.CompiledBranches`:

```csharp
public class BinaryOpCompilerRule : ICompilerRule<int>
{
    public int? Apply(AbstractSyntaxTree ast, CompilerContext context)
    {
        if (ast.Token.Type != TOKEN_BINOP) return null;
        
        // ✓ Получаем скомпилированные подузлы
        var left = (int)context.CompiledBranches[0];
        var right = (int)context.CompiledBranches[1];
        
        return left + right;
    }
}
```

---

## Примеры вариативного анализа

### Пример 1: Неоднозначный парсинг

```csharp
// Выражение может быть разобрано двумя способами
var input = "2 + 3 - 4";

var parser = new Parser();
parser.EnableVariants = true;

var result = parser.AnalyzeWithVariants(tokens);

// result.Results.Count == 2:
//   Вариант 1: ((2 + 3) - 4)
//   Вариант 2: (2 + (3 - 4))
```

### Пример 2: Схлопывание веток

```csharp
var input = "2 + + 3";  // Невалидный синтаксис

var parser = new Parser();
parser.EnableVariants = true;

var result = parser.AnalyzeWithVariants(tokens);

// result.Results.Count == 0
// Все ветки схлопнулись - нет валидных разборов
```

### Пример 3: Декартово произведение компиляций

```csharp
// AST с двумя подузлами, каждый имеет 2 варианта компиляции
// Компилятор создаст 2 × 2 = 4 комбинации

var compiler = new Compiler<string>();
compiler.EnableVariants = true;

var result = compiler.CompileWithVariants(ast);
// result.Results.Count == 4
```

---

## API

### Parser

```csharp
public class Parser
{
    // Включить вариативный режим (по умолчанию: false)
    public bool EnableVariants { get; set; }
    
    // Стандартный парсинг (первый вариант)
    public ParserResult Analyze(IReadOnlyList<Token> tokens);
    
    // Вариативный парсинг (все варианты)
    public ParserVariantsResult AnalyzeWithVariants(IReadOnlyList<Token> tokens);
}

public record ParserVariantsResult(List<AbstractSyntaxTree> Results, List<string> Errors)
{
    public bool IsSuccess => Results.Count > 0;
    public bool IsAmbiguous => Results.Count > 1;
}
```

### Compiler

```csharp
public class Compiler<T>
{
    // Включить вариативный режим (по умолчанию: false)
    public bool EnableVariants { get; set; }
    
    // Стандартная компиляция (первый вариант)
    public CompilerResult<T> Compile(AbstractSyntaxTree ast);
    
    // Вариативная компиляция (все варианты)
    public CompilerVariantsResult<T> CompileWithVariants(AbstractSyntaxTree ast);
}

public record CompilerVariantsResult<T>(List<T> Results, List<string> Errors)
{
    public bool IsSuccess => Results.Count > 0;
    public bool IsAmbiguous => Results.Count > 1;
}
```

### CompilerContext

```csharp
public class CompilerContext
{
    // Пользовательский контекст
    public Dictionary<string, object> UserContext { get; }
    
    // Скомпилированные подузлы (доступны в правилах)
    public List<object> CompiledBranches { get; set; }
}
```

### ICompilerRule<T>

```csharp
public interface ICompilerRule<T>
{
    // context.CompiledBranches содержит результаты компиляции подузлов
    T? Apply(AbstractSyntaxTree ast, CompilerContext context);
}
```

---

## Обработка неоднозначности

### Вариант 1: Запретить неоднозначность (по умолчанию)

```csharp
parser.EnableVariants = false;  // По умолчанию

var result = parser.Analyze(tokens);
if (result.Errors.Contains("Ambiguous parse"))
{
    Console.WriteLine("Ошибка: неоднозначный разбор!");
}
```

### Вариант 2: Разрешить и обработать все варианты

```csharp
parser.EnableVariants = true;

var result = parser.AnalyzeWithVariants(tokens);
foreach (var ast in result.Results)
{
    // Обработка каждого варианта
    ProcessAST(ast);
}
```

### Вариант 3: Выбрать лучший вариант

```csharp
parser.EnableVariants = true;

var result = parser.AnalyzeWithVariants(tokens);
var bestAST = result.Results
    .OrderBy(ast => CalculateComplexity(ast))
    .First();
```

---

## Сравнение с регулярными выражениями

| Regex (NFA) | SynLex (Variant Analysis) |
|-------------|---------------------------|
| Граф состояний автомата | Граф вариантов парсинга |
| Переходы по символам | Применение правил |
| Недетерминированные переходы | Множественные совпадения |
| Backtracking при неудаче | Схлопывание веток |
| Возврат всех совпадений | Возврат всех AST |

---

## Производительность

### Оптимизация через раннее завершение

Если `EnableVariants = false` (по умолчанию), парсер/компилятор останавливается после первого успешного варианта:

```csharp
if (!EnableVariants && variants.Count > 0)
    return variants;  // ✓ Ранний выход
```

### Декартово произведение

При вариативном режиме количество вариантов может расти экспоненциально:
- N подузлов, каждый с M вариантами = M^N комбинаций
- Используйте `EnableVariants = false` для больших AST

---

## Полный пример

```csharp
using SynLex.LexicalAnalysis;
using SynLex.SyntacticAnalysis;
using SynLex.Compilation;

// 1. Лексер (без изменений)
var lexer = new Lexer()
    .AddRule(new SimpleSublineLexerRule(new[] { "1", "2", "3" }, TOKEN_NUMBER))
    .AddRule(new SimpleSublineLexerRule(new[] { "+" }, TOKEN_PLUS));

var lexResult = lexer.Analyze("2 + 3");

// 2. Парсер с вариативным анализом
var parser = new Parser()
    .AddRule(new SimpleParserRule(TOKEN_NUMBER))
    .AddRule(new BinaryOpParserRule());

parser.EnableVariants = true;
var parseResult = parser.AnalyzeWithVariants(lexResult.Tokens!);

Console.WriteLine($"Найдено вариантов: {parseResult.Results.Count}");
if (parseResult.IsAmbiguous)
    Console.WriteLine("⚠ Неоднозначность!");

// 3. Компилятор с вариативным анализом
var compiler = new Compiler<int>()
    .AddRule(new SimpleCompilerRule<int>(TOKEN_NUMBER, ast => int.Parse(ast.Token.Content)))
    .AddRule(new CompositeCompilerRule<int>(NODE_BINOP, (ast, branches) => branches[0] + branches[1]));

compiler.EnableVariants = true;

foreach (var ast in parseResult.Results)
{
    var compileResult = compiler.CompileWithVariants(ast);
    Console.WriteLine($"Результаты компиляции: {string.Join(", ", compileResult.Results)}");
}
```

---

## Резюме изменений

### ✅ Исправлено
1. **Результаты компиляции веток теперь используются** через `CompilerContext.CompiledBranches`
2. **Добавлен вариативный анализ** для Parser и Compiler
3. **Граф вариантов** отслеживает все возможные пути
4. **Автоматическое схлопывание** неуспешных веток
5. **Декартово произведение** комбинаций подузлов

### 🆕 Новые API
- `Parser.EnableVariants`
- `Parser.AnalyzeWithVariants()`
- `ParserVariantsResult`
- `Compiler.EnableVariants`
- `Compiler.CompileWithVariants()`
- `CompilerVariantsResult<T>`
- `CompilerContext` (заменяет Dictionary)
- `ParserContext.Clone()`

### 📊 Режимы работы

| Режим | EnableVariants | Поведение |
|-------|----------------|-----------|
| Детерминированный | `false` | Первый вариант, ошибка при неоднозначности |
| Вариативный | `true` | Все варианты, неоднозначность разрешена |
