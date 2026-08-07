# SynLex v2.0 - Полная переработка с вариативным анализом

## Проблемы в исходной реализации

### 1. Parser - Серьезная логическая ошибка ❌
**Проблема**: 
```csharp
foreach (var rule in _rules)
{
    var (token, subsets) = rule.Apply(tokens, context);
    if (!token.HasValue) continue;
    // ← Применяет первое совпадающее правило и сразу выходит
    break;
}
```
- Нет backtracking - невозможно отступить, если подвыражение не парсится
- Недетерминированный парсер - результат зависит только от порядка правил
- Нет приоритета и управления конфликтами

**Решение**: Правильный PEG парсер с явным контекстом позиции и backtracking

### 2. Незавершенная реализация ❌
- `SimpleParserRule` - выбрасывал `NotImplementedException`
- `Compiler<T>.Compile()` - выбрасывал `NotImplementedException`

**Решение**: Полные реализации всех компонентов

### 3. Странная архитектура Parser Rules ❌
`IParserRule.Apply()` получал весь массив токенов и работал с индексами - неудобно для рекурсии
```csharp
public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
    IReadOnlyList<Token> tokens, 
    Dictionary<string, object> context  // ← контекст позиции отсутствовал!
);
```

**Решение**: `ParserContext` отслеживает позицию, правила работают с текущей позицией

### 4. Плохая обработка ошибок ❌
- `Token.Position` как `int[]` - неудобно и странно
- Нет информации о строке и столбце в исходном коде
- Плохие сообщения об ошибках при парсинге

**Решение**: `TextPosition` с line/column, `LexerResult` и `ParserResult` с ошибками

---

## Новая архитектура ✅

### Структура данных
```
Input String
    ↓
[Lexer] → LexerResult (Token[], errors)
    ↓
[Parser] → ParserResult (AbstractSyntaxTree, errors)
    ↓
[Compiler<T>] → CompilerResult<T> (T, errors)
```

### Ключевые компоненты

#### 1. **TextPosition** - улучшенная позиция
```csharp
public readonly struct TextPosition(int line, int column)
{
    public int Line { get; }
    public int Column { get; }
}
```
Вместо `int[]` - явные line и column

#### 2. **ParserContext** - контекст парсинга
```csharp
public class ParserContext
{
    public int Position { get; set; }  // Текущая позиция в потоке токенов
    public List<string> Errors { get; }
    public Dictionary<string, object> UserContext { get; }
    
    public Token? CurrentToken(IReadOnlyList<Token> tokens);
    public void Advance();
}
```

#### 3. **Parser** - правильный парсер
- ✅ Backtracking при неудаче правила
- ✅ Восстановление позиции при неудаче
- ✅ Проверка, что все токены обработаны
- ✅ Информативные ошибки

#### 4. **Lexer** - улучшенный лексер
- ✅ Отслеживание строк и столбцов
- ✅ Информативные ошибки
- ✅ `LexerResult` с ошибками вместо исключений

#### 5. **Compiler<T>** - полная реализация
```csharp
public T Compile(AbstractSyntaxTree ast)
{
    var result = CompileNode(ast, context);
    // Рекурсивный обход дерева с применением правил
}
```
- ✅ Полностью реализован рекурсивный обход дерева
- ✅ Применение правил к каждому узлу
- ✅ Значение по умолчанию для немапленных узлов
- ✅ `CompilerResult<T>` с ошибками

### Parser Rules - новые реализации

#### SimpleParserRule
Совпадает с одним токеном определенного типа
```csharp
var rule = new SimpleParserRule(TOKEN_TYPE_IDENTIFIER, token => 
    token.Content.StartsWith("_") // Валидатор
);
```

#### SequenceParserRule
Совпадает с последовательностью токенов
```csharp
var rule = new SequenceParserRule(
    new[] { TOKEN_IF, TOKEN_LPAREN, TOKEN_IDENTIFIER },
    tokens => new Token("if-condition", TOKEN_CUSTOM, tokens[0].Position)
);
```

#### AlternativeParserRule
Совпадает с одной из альтернатив
```csharp
var rule = new AlternativeParserRule(
    TOKEN_KEYWORD_IF, TOKEN_KEYWORD_WHILE, TOKEN_KEYWORD_FOR
);
```

### Compiler Rules - новые реализации

#### SimpleCompilerRule<T>
Преобразует простые токены в значения типа T
```csharp
var rule = new SimpleCompilerRule<int>(
    TOKEN_NUMBER,
    ast => int.Parse(ast.Token.Content)
);
```

#### CompositeCompilerRule<T>
Преобразует составные выражения (с подвыражениями)
```csharp
var rule = new CompositeCompilerRule<int>(
    TOKEN_BINARY_OP,
    (ast, children) => children[0] + children[1]
);
```

---

## Примеры использования

### Простой калькулятор

```csharp
// Лексер
var lexer = new Lexer()
    .AddRule(new SimpleSublineLexerRule(new[] { " ", "\t" }, TOKEN_WHITESPACE))
    .AddRule(new SimpleSublineLexerRule(new[] { "+", "-", "*", "/" }, TOKEN_OPERATOR))
    .AddRule(new SimpleSublineLexerRule(new[] { "(", ")" }, TOKEN_BRACKET))
    .AddRule(new RegexLexerRule("[0-9]+", TOKEN_NUMBER));

var lexResult = lexer.Analyze("2 + 3 * 4");
if (!lexResult.IsSuccess)
{
    Console.WriteLine("Lexer errors: " + string.Join(", ", lexResult.Errors));
    return;
}

// Парсер
var parser = new Parser()
    .AddRule(new SimpleParserRule(TOKEN_NUMBER))
    .AddRule(new SequenceParserRule(
        new[] { TOKEN_NUMBER, TOKEN_OPERATOR, TOKEN_NUMBER },
        tokens => new Token("expr", TOKEN_EXPRESSION, tokens[0].Position)
    ));

var parseResult = parser.Analyze(lexResult.Tokens!);
if (!parseResult.IsSuccess)
{
    Console.WriteLine("Parser errors: " + string.Join(", ", parseResult.Errors));
    return;
}

// Компилятор
var compiler = new Compiler<int>()
    .AddRule(new SimpleCompilerRule<int>(TOKEN_NUMBER, 
        ast => int.Parse(ast.Token.Content)))
    .AddRule(new SimpleCompilerRule<int>(TOKEN_EXPRESSION,
        ast => 42)); // Упрощенно

var compileResult = compiler.Compile(parseResult.Ast!);
Console.WriteLine($"Result: {compileResult.Result}");
```

---

## Список изменений

### Измененные файлы
1. ✅ **Token.cs** - `TextPosition` вместо `int[]`
2. ✅ **Parser.cs** - Правильная логика с backtracking и `ParserContext`
3. ✅ **Lexer.cs** - Отслеживание позиций, `LexerResult`
4. ✅ **Compiler.cs** - Полная реализация
5. ✅ **IParserRule.cs** - Использует `ParserContext`
6. ✅ **ICompilerRule.cs** - Возвращает nullable `T?`
7. ✅ **SimpleSublineLexerRule.cs** (LexicalAnalysis) - Обновлена для `TextPosition`
8. ✅ **SimpleParserRule.cs** - Полная реализация + доп. правила

### Новые файлы
1. ✅ **SimpleCompilerRule.cs** - Примеры правил компиляции
2. ✅ **VARIANT_ANALYSIS.md** - Документация вариативного анализа
3. ✅ **VariantAnalysisExample.cs** - Пример использования графа вариантов

---

## 🆕 Вариативный анализ (v2.0)

### Критическая проблема #6: Результаты компиляции веток не использовались ❌

**Проблема:**
```csharp
private T CompileNode(AbstractSyntaxTree node, Dictionary<string, object> context)
{
    var compiledBranches = new List<T>();  // Компилируем
    foreach (var branch in node.Branches)
        compiledBranches.Add(CompileNode(branch, context));
    
    // ← compiledBranches НЕ ПЕРЕДАЕТСЯ в правила!
    foreach (var rule in _rules)
    {
        var result = rule.Apply(node, context);  // context не содержит веток
        if (result != null) return result;
    }
}
```

**Решение:** `CompilerContext` с доступом к скомпилированным подузлам
```csharp
public class CompilerContext
{
    public List<object> CompiledBranches { get; set; }
}

public interface ICompilerRule<T>
{
    T? Apply(AbstractSyntaxTree ast, CompilerContext context);
    // context.CompiledBranches - доступ к результатам!
}
```

### Новая возможность: Граф вариантов

Как в продвинутых движках регулярных выражений (NFA):

**Парсинг:**
```csharp
var parser = new Parser();
parser.EnableVariants = true;

// Возвращает ВСЕ возможные варианты разбора
var result = parser.AnalyzeWithVariants(tokens);

if (result.IsAmbiguous)
    Console.WriteLine($"Найдено {result.Results.Count} вариантов!");
```

**Компиляция:**
```csharp
var compiler = new Compiler<int>();
compiler.EnableVariants = true;

// Декартово произведение всех комбинаций подузлов
var result = compiler.CompileWithVariants(ast);
```

**Схлопывание веток:**
Если путь разбора не может быть завершен, ветка автоматически удаляется из графа.

См. **VARIANT_ANALYSIS.md** для подробностей.

