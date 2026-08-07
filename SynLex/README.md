# SynLex - Переработанная библиотека для синтаксического анализа

## Что это?

SynLex - это полнофункциональная библиотека для создания лексеров (lexer), парсеров (parser) и компиляторов для произвольных языков.

**Архитектура:**
```
Исходный текст
    ↓ [Lexer]
Поток токенов (Token[])
    ↓ [Parser]
Абстрактное синтаксическое дерево (AST)
    ↓ [Compiler<T>]
Результат типа T
```

## Концептуальные исправления (v2.0)

### Проблема #1: Парсер не поддерживал backtracking
**Было:**
```csharp
foreach (var rule in _rules)
{
    var (token, subsets) = rule.Apply(tokens, context);
    if (!token.HasValue) continue;
    break;  // ← Первое совпадение = конец!
}
```

**Стало:**
- Парсер сохраняет позицию перед применением правила
- При неудаче восстанавливает позицию
- Пробует следующее правило

### Проблема #2: Контекст позиции отсутствовал
**Было:** `IParserRule.Apply(tokens, Dictionary<string,object> context)`
- Контекст позиции отсутствовал полностью
- Правила работали с индексами в полном массиве
- Неудобно для рекурсии

**Стало:** `IParserRule.Apply(tokens, ParserContext context)`
```csharp
public class ParserContext
{
    public int Position { get; set; }
    public List<string> Errors { get; }
    public Token? CurrentToken(IReadOnlyList<Token> tokens);
    public void Advance();
}
```

### Проблема #3: Обработка ошибок была примитивной
**Было:** `throw new Exception("...")`
**Стало:** Использование `Result` паттерна

```csharp
var lexResult = lexer.Analyze(text);
if (!lexResult.IsSuccess)
{
    foreach (var error in lexResult.Errors)
        Console.WriteLine(error);
}

var parseResult = parser.Analyze(lexResult.Tokens!);
if (!parseResult.IsSuccess)
{
    foreach (var error in parseResult.Errors)
        Console.WriteLine(error);
}
```

### Проблема #4: Позиция как int[]
**Было:** `Token.Position` как `int[]` - непонятно, что это значит
**Стало:** 
```csharp
public readonly struct TextPosition(int line, int column)
{
    public int Line { get; }
    public int Column { get; }
}
```

### Проблема #5: Компилятор не реализован
**Было:** `throw new NotImplementedException()`
**Стало:** Полная реализация с рекурсивным обходом AST и применением правил

---

## Примеры использования

### Пример 1: Простой лексер для математических выражений

```csharp
// Константы для типов токенов
const int TOKEN_WHITESPACE = 0;
const int TOKEN_NUMBER = 1;
const int TOKEN_OPERATOR = 2;
const int TOKEN_LPAREN = 3;
const int TOKEN_RPAREN = 4;

// Создаем лексер
var lexer = new Lexer()
    .AddRule(new SimpleSublineLexerRule(
        new[] { " ", "\t", "\n" },
        TOKEN_WHITESPACE
    ))
    .AddRule(new SimpleSublineLexerRule(
        new[] { "+", "-", "*", "/" },
        TOKEN_OPERATOR
    ))
    .AddRule(new SimpleSublineLexerRule(
        new[] { "(", ")" },
        TOKEN_LPAREN
    ))
    .AddRule(new RegexLexerRule("[0-9]+", TOKEN_NUMBER));

// Лексический анализ
var lexResult = lexer.Analyze("2 + 3 * 4");
if (lexResult.IsSuccess)
{
    foreach (var token in lexResult.Tokens!)
    {
        Console.WriteLine(token);
    }
}
```

### Пример 2: Парсер с правильным backtracking

```csharp
const int TOKEN_IF = 10;
const int TOKEN_WHILE = 11;
const int TOKEN_IDENTIFIER = 12;

var parser = new Parser()
    // Правило: простой идентификатор
    .AddRule(new SimpleParserRule(TOKEN_IDENTIFIER))
    
    // Правило: ключевое слово (if или while)
    .AddRule(new AlternativeParserRule(TOKEN_IF, TOKEN_WHILE))
    
    // Правило: последовательность "if" + идентификатор
    .AddRule(new SequenceParserRule(
        new[] { TOKEN_IF, TOKEN_IDENTIFIER },
        tokens => new Token("if-stmt", 20, tokens[0].Position)
    ));

var parseResult = parser.Analyze(tokenStream);
if (parseResult.IsSuccess)
{
    Console.WriteLine("AST построено успешно!");
    PrintAST(parseResult.Ast!);
}
else
{
    foreach (var error in parseResult.Errors)
        Console.WriteLine($"Ошибка парсинга: {error}");
}
```

### Пример 3: Компилятор для вычисления выражений

```csharp
var compiler = new Compiler<int>()
    .AddRule(new SimpleCompilerRule<int>(
        TOKEN_NUMBER,
        ast => int.Parse(ast.Token.Content)
    ))
    .AddRule(new SimpleCompilerRule<int>(
        TOKEN_IDENTIFIER,
        ast => variables[ast.Token.Content]
    ))
    .SetDefaultValue(() => 0);

var compileResult = compiler.Compile(ast);
if (compileResult.IsSuccess)
{
    Console.WriteLine($"Результат: {compileResult.Result}");
}
```

---

## Классы и интерфейсы

### Лексический анализ

#### `Lexer`
```csharp
var lexer = new Lexer()
    .AddRule(rule1)
    .AddRule(rule2)
    .AddRule(rule3);

LexerResult result = lexer.Analyze(text);
// result.IsSuccess: bool
// result.Tokens: List<Token>? 
// result.Errors: List<string>
```

#### `ILexerRule`
Реализуйте этот интерфейс для создания собственного правила лексического анализа:
```csharp
public interface ILexerRule
{
    (int shift, Token? token) Apply(
        string content, 
        int position, 
        Dictionary<string, object> context
    );
}
```

#### `SimpleSublineLexerRule`
Встроенное правило для совпадения с одной из вариантов строк:
```csharp
var rule = new SimpleSublineLexerRule(
    variants: new[] { "if", "else", "while" },
    type: TOKEN_KEYWORD
);
```

### Синтаксический анализ

#### `Parser`
```csharp
var parser = new Parser()
    .AddRule(rule1)
    .AddRule(rule2);

ParserResult result = parser.Analyze(tokens);
// result.IsSuccess: bool
// result.Ast: AbstractSyntaxTree?
// result.Errors: List<string>
```

#### `ParserContext`
Отслеживает состояние парсинга:
```csharp
var context = new ParserContext();
context.Position = 5;
var token = context.CurrentToken(tokens);
context.Advance();
context.AddError("Unexpected token");
```

#### `IParserRule`
Реализуйте для создания собственного правила парсера:
```csharp
public interface IParserRule
{
    (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens,
        ParserContext context
    );
}
```

#### Встроенные правила парсера

**SimpleParserRule** - совпадение с одним токеном типа:
```csharp
var rule = new SimpleParserRule(
    targetTokenType: TOKEN_IDENTIFIER,
    validator: token => !token.Content.StartsWith("_")
);
```

**SequenceParserRule** - совпадение с последовательностью:
```csharp
var rule = new SequenceParserRule(
    tokenTypes: new[] { TOKEN_IF, TOKEN_LPAREN, TOKEN_CONDITION, TOKEN_RPAREN },
    resultProvider: tokens => new Token("if-expr", TOKEN_STMT, tokens[0].Position)
);
```

**AlternativeParserRule** - совпадение с одной из альтернатив:
```csharp
var rule = new AlternativeParserRule(
    TOKEN_KEYWORD_IF, TOKEN_KEYWORD_WHILE, TOKEN_KEYWORD_FOR
);
```

### Компиляция

#### `Compiler<T>`
```csharp
var compiler = new Compiler<T>()
    .AddRule(rule1)
    .AddRule(rule2)
    .SetDefaultValue(() => defaultValue);

CompilerResult<T> result = compiler.Compile(ast);
// result.IsSuccess: bool
// result.Result: T?
// result.Errors: List<string>
```

#### `ICompilerRule<T>`
Реализуйте для создания собственного правила компиляции:
```csharp
public interface ICompilerRule<T>
{
    T? Apply(AbstractSyntaxTree ast, Dictionary<string, object> context);
}
```

#### Встроенные правила компилятора

**SimpleCompilerRule<T>** - преобразование простых токенов:
```csharp
var rule = new SimpleCompilerRule<int>(
    targetTokenType: TOKEN_NUMBER,
    transformer: ast => int.Parse(ast.Token.Content)
);
```

**CompositeCompilerRule<T>** - преобразование составных выражений:
```csharp
var rule = new CompositeCompilerRule<string>(
    targetTokenType: TOKEN_CONCAT,
    composer: (ast, children) => string.Concat(children)
);
```

---

## Структуры данных

#### `TextPosition`
```csharp
public readonly struct TextPosition(int line, int column)
{
    public int Line { get; }
    public int Column { get; }
}
```

#### `Token`
```csharp
public readonly struct Token(string content, int type, TextPosition position)
{
    public string Content { get; }      // Текст токена
    public int Type { get; }            // Тип (константа)
    public TextPosition Position { get; } // Позиция в файле
}
```

#### `AbstractSyntaxTree`
```csharp
public class AbstractSyntaxTree(Token token, params AbstractSyntaxTree[] branches)
{
    public Token Token { get; }
    public IEnumerable<AbstractSyntaxTree> Branches { get; }
}
```

---

## Утилиты

#### `Trie`
Префиксное дерево для эффективного поиска:
```csharp
var trie = new Trie()
    .Add("hello")
    .Add("world");

int depth = trie.ContainStartMaxDepth("hello");  // 5
bool contains = trie.ContainStartOf("hel");      // true
```

---

## Миграция с v1.0 на v2.0

Основные изменения для существующего кода:

### Token.Position
```csharp
// Было
var position = token.Position;  // int[]
var line = position[0];

// Стало
var position = token.Position;  // TextPosition
var line = position.Line;
```

### Lexer.Analyze()
```csharp
// Было
var tokens = lexer.Analyze(text).ToList();

// Стало
var result = lexer.Analyze(text);
if (!result.IsSuccess) { /* ошибка */ }
var tokens = result.Tokens!;
```

### Parser.Analyze()
```csharp
// Было
var ast = parser.Analyze(tokens);

// Стало
var result = parser.Analyze(tokens);
if (!result.IsSuccess) { /* ошибка */ }
var ast = result.Ast!;
```

### IParserRule.Apply()
```csharp
// Было
public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
    IReadOnlyList<Token> tokens, 
    Dictionary<string, object> context
)

// Стало
public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
    IReadOnlyList<Token> tokens, 
    ParserContext context
)
{
    var currentToken = context.CurrentToken(tokens);
    context.Advance();
}
```

### Compiler.Compile()
```csharp
// Было
var result = compiler.Compile(ast);  // T или исключение

// Стало
var result = compiler.Compile(ast);  // CompilerResult<T>
if (!result.IsSuccess) { /* ошибка */ }
var value = result.Result!;
```

---

## Лучшие практики

### 1. Всегда проверяйте результаты
```csharp
var result = lexer.Analyze(text);
if (!result.IsSuccess)
{
    foreach (var error in result.Errors)
        Log.Error(error);
    return;
}
```

### 2. Используйте подходящие правила
- Используйте `SimpleParserRule` для простых совпадений
- Используйте `SequenceParserRule` для фиксированных последовательностей
- Используйте `AlternativeParserRule` для выбора

### 3. Порядок правил важен
Правила применяются в порядке добавления. Поставьте более специфичные правила первыми.

### 4. Используйте Trie для ключевых слов
Вместо создания много простых правил, используйте одно `SimpleSublineLexerRule` с Trie.

---

## Лицензия

Часть проекта IgdrasilEngine
