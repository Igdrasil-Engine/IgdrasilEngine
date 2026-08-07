using System.Text.RegularExpressions;
using SynLex;
using SynLex.Compilation;
using SynLex.Compilation.Rules;
using SynLex.LexicalAnalysis;
using SynLex.LexicalAnalysis.Rules;
using SynLex.SyntacticAnalysis;
using SynLex.SyntacticAnalysis.Rules;
using SynLex.VirtualMachine;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class SynLexTests
{
    private const int TOKEN_WHITESPACE = 0;
    private const int TOKEN_NUMBER = 1;
    private const int TOKEN_PLUS = 2;
    private const int TOKEN_IDENTIFIER = 3;
    private const int TOKEN_MULTIPLY = 4;
    private const int TOKEN_MINUS = 5;

    #region Lexer Tests

    [Test]
    public void Lexer_ShouldTokenizeSimpleNumber()
    {
        var lexer = new Lexer()
            .AddRule(new RegexLexerRule(@"\d+", TOKEN_NUMBER));

        var result = lexer.Analyze("42");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Tokens, Has.Count.EqualTo(1));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Tokens![0].Content, Is.EqualTo("42"));
            Assert.That(result.Tokens[0].Type, Is.EqualTo(TOKEN_NUMBER));
        }
    }

    [Test]
    public void Lexer_ShouldHandleWhitespace()
    {
        var lexer = new Lexer()
            .AddRule(new SimpleSublineLexerRule(new[] { " ", "\t" }, TOKEN_WHITESPACE))
            .AddRule(new RegexLexerRule(@"\d+", TOKEN_NUMBER));

        var result = lexer.Analyze("42  99");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            // 42, space, space, 99 = 4 токена
            Assert.That(result.Tokens, Has.Count.EqualTo(4));
        }

        // Проверяем, что можем отфильтровать whitespace
        var filtered = result.Tokens!.Where(t => t.Type != TOKEN_WHITESPACE).ToList();
        Assert.That(filtered, Has.Count.EqualTo(2)); // Только числа
    }

    [Test]
    public void Lexer_ShouldTrackLineAndColumn()
    {
        var lexer = new Lexer()
            .AddRule(new RegexLexerRule(@"\d+", TOKEN_NUMBER));

        var result = lexer.Analyze("42");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Tokens![0].Position.Line, Is.EqualTo(1));
            Assert.That(result.Tokens[0].Position.Column, Is.EqualTo(1));
        }
    }

    [Test]
    public void Lexer_ShouldFailOnUnrecognizedInput()
    {
        var lexer = new Lexer()
            .AddRule(new RegexLexerRule(@"\d+", TOKEN_NUMBER));

        var result = lexer.Analyze("hello");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Errors, Has.Count.GreaterThan(0));
        }
        Assert.That(result.Errors[0], Does.Contain("No rule matched"));
    }

    #endregion

    #region Parser Tests

    [Test]
    public void Parser_ShouldParseSimpleToken()
    {
        var tokens = new List<Token>
        {
            new Token("42", TOKEN_NUMBER, new TextPosition(1, 1))
        };

        var parser = new Parser()
            .AddRule(new SimpleParserRule(TOKEN_NUMBER));

        var result = parser.Analyze(tokens);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Ast, Is.Not.Null);
        }
        Assert.That(result.Ast!.Token.Content, Is.EqualTo("42"));
    }

    [Test]
    public void Parser_ShouldHandleEmptyTokenList()
    {
        var tokens = new List<Token>();

        var parser = new Parser()
            .AddRule(new SimpleParserRule(TOKEN_NUMBER));

        var result = parser.Analyze(tokens);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Errors, Has.Count.GreaterThan(0));
        }
    }

    [Test]
    public void Parser_ShouldDetectUnexpectedTokens()
    {
        var tokens = new List<Token>
        {
            new Token("42", TOKEN_NUMBER, new TextPosition(1, 1)),
            new Token("+", TOKEN_PLUS, new TextPosition(1, 3))
        };

        var parser = new Parser()
            .AddRule(new SimpleParserRule(TOKEN_NUMBER));

        var result = parser.Analyze(tokens);

        using (Assert.EnterMultipleScope())
        {
            // Парсер должен обнаружить неожиданные токены и вернуть ошибку
            Assert.That(result.IsSuccess, Is.False, "Parser should fail due to unexpected tokens");
            Assert.That(result.Errors, Has.Count.GreaterThan(0), "Should have errors");
        }
        Assert.That(result.Errors.Any(e => e.Contains("Incomplete parse")), Is.True,
            "Error should mention incomplete parse");
    }

    [Test]
    public void Parser_WithBranches_ReturnsSubtrees()
    {
        // Парсер с правилом, которое создает поддеревья
        var tokens = new List<Token>
        {
            new Token("1", TOKEN_NUMBER, new TextPosition(1, 1)),
            new Token("+", TOKEN_PLUS, new TextPosition(1, 3)),
            new Token("2", TOKEN_NUMBER, new TextPosition(1, 5))
        };

        var parser = new Parser()
            .AddRule(new MultiTokenParserRule(TOKEN_NUMBER, TOKEN_PLUS, TOKEN_NUMBER))
            .AddRule(new SimpleParserRule(TOKEN_NUMBER));

        var result = parser.Analyze(tokens);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Ast, Is.Not.Null);
        }
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Ast!.Token.Type, Is.EqualTo(TOKEN_PLUS));
            Assert.That(result.Ast.Branches.Count, Is.GreaterThan(0), "Should have parsed branches");
        }
    }

    [Test]
    public void Parser_WithVariants_ReturnsMultipleResults()
    {
        // Тест вариативного парсинга - несколько правил применимы к одному и тому же входу
        var tokens = new List<Token>
        {
            new Token("42", TOKEN_NUMBER, new TextPosition(1, 1))
        };

        var parser = new Parser()
            // Первое правило: любое число
            .AddRule(new SimpleParserRule(TOKEN_NUMBER))
            // Второе правило: число, проходящее дополнительный валидатор
            .AddRule(new SimpleParserRule(TOKEN_NUMBER, t => t.Content == "42"));

        parser.EnableVariants = true;
        var result = parser.AnalyzeWithVariants(tokens);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Results.Count, Is.EqualTo(2), "Both rules should produce variants");
            Assert.That(result.IsAmbiguous, Is.True, "Parser should report ambiguity when multiple variants exist");
        }
    }

    #endregion

    #region Compiler Tests

    [Test]
    public void Compiler_ShouldCompileSimpleNumber()
    {
        var ast = new AbstractSyntaxTree(
            new Token("42", TOKEN_NUMBER, new TextPosition(1, 1))
        );

        var compiler = new Evaluator<int>()
            .AddRule(new SimpleEvaluatorRule<int>(
                TOKEN_NUMBER,
                node => int.Parse(node.Token.Content)
            ));

        var result = compiler.Compile(ast);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Result, Is.EqualTo(42));
        }
    }

    [Test]
    public void Compiler_ShouldUseDefaultValue()
    {
        var ast = new AbstractSyntaxTree(
            new Token("unknown", 999, new TextPosition(1, 1))
        );

        var compiler = new Evaluator<string>()
            .AddRule(new SimpleEvaluatorRule<string>(TOKEN_NUMBER, node => "number"))
            .SetDefaultValue(() => "default");

        var result = compiler.Compile(ast);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Result, Is.EqualTo("default"));
        }
    }

    [Test]
    public void Compiler_WithVariants_ReturnsDifferentResults()
    {
        // Создаем простое AST для числа
        var ast = new AbstractSyntaxTree(new Token("5", TOKEN_NUMBER, new TextPosition(1, 1)));

        // Компилятор с несколькими правилами для одного типа токена (неоднозначность)
        var compiler = new Evaluator<int>()
            .AddRule(new SimpleEvaluatorRule<int>(TOKEN_NUMBER, node => int.Parse(node.Token.Content)))
            .AddRule(new SimpleEvaluatorRule<int>(TOKEN_NUMBER, node => int.Parse(node.Token.Content) * 2));

        compiler.EnableVariants = true;
        var result = compiler.CompileWithVariants(ast);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            // Два правила дают разные результаты: 5 и 10
            Assert.That(result.Results.Count, Is.EqualTo(2));
        }
        Assert.That(result.Results, Does.Contain(5));
        Assert.That(result.Results, Does.Contain(10));
    }

    [Test]
    public void Compiler_UsesCompiledBranches()
    {
        // Тест использования CompiledBranches - проверяем, что правила компилятора
        // получают уже скомпилированные дочерние узлы

        var leftAst = new AbstractSyntaxTree(new Token("5", TOKEN_NUMBER, new TextPosition(1, 1)));
        var rightAst = new AbstractSyntaxTree(new Token("3", TOKEN_NUMBER, new TextPosition(1, 5)));

        // Создаём AST с ветками - используем конструктор с params
        var plusAst = new AbstractSyntaxTree(new Token("+", TOKEN_PLUS, new TextPosition(1, 3)), leftAst, rightAst);

        var compiler = new Evaluator<int>()
            .AddRule(new SimpleEvaluatorRule<int>(TOKEN_NUMBER, node => int.Parse(node.Token.Content)))
            .AddRule(new ContextAwareEvaluatorRule());

        var result = compiler.Compile(plusAst);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Result, Is.EqualTo(8));
        }
    }

    #endregion

    #region Integration Tests

    [Test]
    public void Integration_LexerToParserToCompiler()
    {
        // Lexer
        var lexer = new Lexer()
            .AddRule(new SimpleSublineLexerRule(new[] { " " }, TOKEN_WHITESPACE))
            .AddRule(new RegexLexerRule(@"\d+", TOKEN_NUMBER));

        var lexResult = lexer.Analyze("42");
        Assert.That(lexResult.IsSuccess, Is.True);

        // Filter whitespace
        var tokens = lexResult.Tokens!.Where(t => t.Type != TOKEN_WHITESPACE).ToList();

        // Parser
        var parser = new Parser()
            .AddRule(new SimpleParserRule(TOKEN_NUMBER));

        var parseResult = parser.Analyze(tokens);
        Assert.That(parseResult.IsSuccess, Is.True);

        // Compiler
        var compiler = new Evaluator<int>()
            .AddRule(new SimpleEvaluatorRule<int>(
                TOKEN_NUMBER,
                ast => int.Parse(ast.Token.Content)
            ));

        var compileResult = compiler.Compile(parseResult.Ast!);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(compileResult.IsSuccess, Is.True);
            Assert.That(compileResult.Result, Is.EqualTo(42));
        }
    }

    [Test]
    public void Integration_ComplexExpression_FullWorkflow()
    {
        // Полный пример: лексер → парсер → компилятор для выражения
        // Пример: "10 + 20"

        var lexer = new Lexer()
            .AddRule(new SimpleSublineLexerRule(new[] { " " }, TOKEN_WHITESPACE))
            .AddRule(new RegexLexerRule(@"\d+", TOKEN_NUMBER))
            .AddRule(new SimpleSublineLexerRule(new[] { "+" }, TOKEN_PLUS));

        var lexResult = lexer.Analyze("10 + 20");
        Assert.That(lexResult.IsSuccess, Is.True);

        var tokens = lexResult.Tokens!.Where(t => t.Type != TOKEN_WHITESPACE).ToList();
        Assert.That(tokens.Count, Is.EqualTo(3)); // 10, +, 20

        // Парсер с правилом для 3 токенов (число, +, число)
        var parser = new Parser()
            .AddRule(new MultiTokenParserRule(TOKEN_NUMBER, TOKEN_PLUS, TOKEN_NUMBER))
            .AddRule(new SimpleParserRule(TOKEN_NUMBER));

        var parseResult = parser.Analyze(tokens);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parseResult.IsSuccess, Is.True);
            Assert.That(parseResult.Ast!.Branches.Count, Is.EqualTo(2)); // left и right операнды
        }

        // Компилятор  
        var compiler = new Evaluator<int>()
            .AddRule(new SimpleEvaluatorRule<int>(TOKEN_NUMBER, node => int.Parse(node.Token.Content)))
            .AddRule(new ContextAwareEvaluatorRule());

        var compileResult = compiler.Compile(parseResult.Ast);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(compileResult.IsSuccess, Is.True);
            Assert.That(compileResult.Result, Is.EqualTo(30));
        }
    }

    [Test]
    public void Integration_VariantAssociative_SumThreeNumbers()
    {
        // Проверяем, что парсер отдаёт два варианта AST для 1+2+3 (левая и правая ассоциативность)
        // и что компилятор выдаёт одно и то же значение для обоих вариантов

        var lexer = new Lexer()
            .AddRule(new SimpleSublineLexerRule(new[] { " " }, TOKEN_WHITESPACE))
            .AddRule(new RegexLexerRule(@"\d+", TOKEN_NUMBER))
            .AddRule(new SimpleSublineLexerRule(new[] { "+" }, TOKEN_PLUS));

        var lexResult = lexer.Analyze("1 + 2 + 3");
        Assert.That(lexResult.IsSuccess, Is.True);

        var tokens = lexResult.Tokens!.Where(t => t.Type != TOKEN_WHITESPACE).ToList();
        Assert.That(tokens.Count, Is.EqualTo(5)); // 1, +, 2, +, 3

        var parser = new Parser()
            .AddRule(new LeftAssociativeThreeSumRule(TOKEN_NUMBER, TOKEN_PLUS))
            .AddRule(new RightAssociativeThreeSumRule(TOKEN_NUMBER, TOKEN_PLUS))
            .AddRule(new MultiTokenParserRule(TOKEN_NUMBER, TOKEN_PLUS, TOKEN_NUMBER))
            .AddRule(new SimpleParserRule(TOKEN_NUMBER));

        parser.EnableVariants = true;
        var parseResult = parser.AnalyzeWithVariants(tokens);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parseResult.IsSuccess, Is.True);
            Assert.That(parseResult.Results.Count, Is.GreaterThanOrEqualTo(2));
            Assert.That(parseResult.IsAmbiguous, Is.True);
        }

        var compiler = new Evaluator<int>()
            .AddRule(new SimpleEvaluatorRule<int>(TOKEN_NUMBER, node => int.Parse(node.Token.Content)))
            .AddRule(new ContextAwareEvaluatorRule());

        var compiled = parseResult.Results
            .Select(ast => compiler.Compile(ast))
            .ToList();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(compiled.All(r => r.IsSuccess), Is.True);
            Assert.That(compiled.All(r => r.Result == 6), Is.True);
        }
    }

    [Test]
    public void Integration_VariantCompilation_MultipleResults()
    {
        // Тест компиляции с вариантами - один AST → несколько результатов
        var ast = new AbstractSyntaxTree(new Token("7", TOKEN_NUMBER, new TextPosition(1, 1)));

        var compiler = new Evaluator<string>()
            .AddRule(new SimpleEvaluatorRule<string>(TOKEN_NUMBER, node => node.Token.Content))
            .AddRule(new SimpleEvaluatorRule<string>(TOKEN_NUMBER, node => $"#{node.Token.Content}#"))
            .AddRule(new SimpleEvaluatorRule<string>(TOKEN_NUMBER, node => node.Token.Content.ToUpper()));

        compiler.EnableVariants = true;
        var result = compiler.CompileWithVariants(ast);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Results.Count, Is.EqualTo(3), "Three different compiler rules");
        }
        Assert.That(result.Results, Does.Contain("7"));
        Assert.That(result.Results, Does.Contain("#7#"));
        Assert.That(result.Results, Does.Contain("7")); // ToUpper doesn't change numbers
    }

    [Test]
    public void Integration_NestedStructures()
    {
        // Тест вложенных структур с использованием веток
        // Пример: ((1 + 2) + 3)

        var innerLeft = new AbstractSyntaxTree(new Token("1", TOKEN_NUMBER, new TextPosition(1, 1)));
        var innerRight = new AbstractSyntaxTree(new Token("2", TOKEN_NUMBER, new TextPosition(1, 5)));
        var innerExpr =
            new AbstractSyntaxTree(new Token("+", TOKEN_PLUS, new TextPosition(1, 3)), innerLeft, innerRight);

        var outerRight = new AbstractSyntaxTree(new Token("3", TOKEN_NUMBER, new TextPosition(1, 10)));
        var outerExpr =
            new AbstractSyntaxTree(new Token("+", TOKEN_PLUS, new TextPosition(1, 8)), innerExpr, outerRight);

        var compiler = new Evaluator<int>()
            .AddRule(new SimpleEvaluatorRule<int>(TOKEN_NUMBER, node => int.Parse(node.Token.Content)))
            .AddRule(new ContextAwareEvaluatorRule());

        var result = compiler.Compile(outerExpr);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Result, Is.EqualTo(6), "Should correctly evaluate nested expressions");
        }
    }

    [Test]
    public void Parser_StopOnMatch_BlocksVariants()
    {
        // Тест блокировки вариативности с помощью StopOnMatch
        // Блокирующее правило должно остановить перебор других правил

        var tokens = new List<Token>
        {
            new Token("42", TOKEN_NUMBER, new TextPosition(1, 1))
        };

        var parser = new Parser()
            .AddRule(new BlockingParserRule(TOKEN_NUMBER)) // Блокирующее правило
            .AddRule(new SimpleParserRule(TOKEN_NUMBER)); // Это правило не должно применяться

        parser.EnableVariants = true;
        var result = parser.AnalyzeWithVariants(tokens);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Results.Count, Is.EqualTo(1), "Blocking rule should stop enumeration");
            Assert.That(result.IsAmbiguous, Is.False, "Should have only one result due to blocking");
        }
    }

    [Test]
    public void Parser_StopOnMatch_MultipleTokens()
    {
        // Тест блокировки на более сложном примере с несколькими правилами

        var lexer = new Lexer()
            .AddRule(new SimpleSublineLexerRule(new[] { " " }, TOKEN_WHITESPACE))
            .AddRule(new RegexLexerRule(@"\d+", TOKEN_NUMBER))
            .AddRule(new SimpleSublineLexerRule(new[] { "+" }, TOKEN_PLUS));

        var lexResult = lexer.Analyze("10 + 20");
        var tokens = lexResult.Tokens!.Where(t => t.Type != TOKEN_WHITESPACE).ToList();

        var parser = new Parser()
            .AddRule(new MultiTokenParserRule(TOKEN_NUMBER, TOKEN_PLUS, TOKEN_NUMBER) { StopOnMatch = true })
            .AddRule(new LeftAssociativeThreeSumRule(TOKEN_NUMBER, TOKEN_PLUS)) // Не должно применяться
            .AddRule(new SimpleParserRule(TOKEN_NUMBER));

        parser.EnableVariants = true;
        var result = parser.AnalyzeWithVariants(tokens);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Results.Count, Is.EqualTo(1), "First blocking rule should stop processing");
        }
    }

    [Test]
    public void CommonRules_BinaryOperator_ParsesCorrectly()
    {
        // Тест базового правила бинарного оператора
        var tokens = new List<Token>
        {
            new Token("5", TOKEN_NUMBER, new TextPosition(1, 1)),
            new Token("*", TOKEN_MULTIPLY, new TextPosition(1, 3)),
            new Token("3", TOKEN_NUMBER, new TextPosition(1, 5))
        };

        var parser = new Parser()
            .AddRule(CommonParserRules.BinaryOperator(TOKEN_NUMBER, TOKEN_MULTIPLY, stopOnMatch: true))
            .AddRule(new SimpleParserRule(TOKEN_NUMBER));

        var result = parser.Analyze(tokens);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Ast!.Token.Type, Is.EqualTo(TOKEN_MULTIPLY));
            Assert.That(result.Ast.Branches.Count, Is.EqualTo(2));
        }
    }

    [Test]
    public void Evaluator_InterpretsExpression()
    {
        // Тест Evaluator как интерпретатора
        var leftAst = new AbstractSyntaxTree(new Token("10", TOKEN_NUMBER, new TextPosition(1, 1)));
        var rightAst = new AbstractSyntaxTree(new Token("5", TOKEN_NUMBER, new TextPosition(1, 6)));
        var plusAst = new AbstractSyntaxTree(new Token("+", TOKEN_PLUS, new TextPosition(1, 4)), leftAst, rightAst);

        var evaluator = new Evaluator<int>()
            .AddRule(new SimpleEvaluatorRule<int>(TOKEN_NUMBER, node => int.Parse(node.Token.Content)))
            .AddRule(new ContextAwareEvaluatorRule());

        var result = evaluator.Compile(plusAst);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Result, Is.EqualTo(15));
        }
    }

    [Test]
    public void VirtualMachine_ExecutesBytecode()
    {
        // Компиляция выражения 5 + 3 в байткод и выполнение на VM
        var leftAst = new AbstractSyntaxTree(new Token("5", TOKEN_NUMBER, new TextPosition(1, 1)));
        var rightAst = new AbstractSyntaxTree(new Token("3", TOKEN_NUMBER, new TextPosition(1, 5)));
        var plusAst = new AbstractSyntaxTree(new Token("+", TOKEN_PLUS, new TextPosition(1, 3)), leftAst, rightAst);

        var bytecodeCompiler = new BytecodeCompiler()
            .AddRule(TOKEN_NUMBER, BytecodeRules.PushNumber())
            .AddRule(TOKEN_PLUS, BytecodeRules.BinaryOp(OpCode.Add));

        var bytecode = bytecodeCompiler.Compile(plusAst);

        Assert.That(bytecode.Count, Is.EqualTo(3), "Should be: PUSH 5, PUSH 3, ADD");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(bytecode[0].OpCode, Is.EqualTo(OpCode.Push));
            Assert.That(bytecode[1].OpCode, Is.EqualTo(OpCode.Push));
            Assert.That(bytecode[2].OpCode, Is.EqualTo(OpCode.Add));
        }

        var vm = new StackVM(bytecode);
        var result = vm.Execute();

        Assert.That(result, Is.EqualTo(8.0));
    }

    [Test]
    public void VirtualMachine_ComplexExpression()
    {
        // (10 + 5) * 2
        var left1 = new AbstractSyntaxTree(new Token("10", TOKEN_NUMBER, new TextPosition(1, 1)));
        var right1 = new AbstractSyntaxTree(new Token("5", TOKEN_NUMBER, new TextPosition(1, 6)));
        var plusAst = new AbstractSyntaxTree(new Token("+", TOKEN_PLUS, new TextPosition(1, 4)), left1, right1);

        var right2 = new AbstractSyntaxTree(new Token("2", TOKEN_NUMBER, new TextPosition(1, 11)));
        var mulAst = new AbstractSyntaxTree(new Token("*", TOKEN_MULTIPLY, new TextPosition(1, 9)), plusAst, right2);

        var bytecodeCompiler = new BytecodeCompiler()
            .AddRule(TOKEN_NUMBER, BytecodeRules.PushNumber())
            .AddRule(TOKEN_PLUS, BytecodeRules.BinaryOp(OpCode.Add))
            .AddRule(TOKEN_MULTIPLY, BytecodeRules.BinaryOp(OpCode.Mul));

        var bytecode = bytecodeCompiler.Compile(mulAst);
        var vm = new StackVM(bytecode);
        var result = vm.Execute();

        Assert.That(result, Is.EqualTo(30.0)); // (10 + 5) * 2 = 30
    }

    [Test]
    public void CommonLexerRules_ParsesIdentifiers()
    {
        var lexer = new Lexer()
            .AddRule(CommonLexerRules.Identifier(TOKEN_IDENTIFIER))
            .AddRule(CommonLexerRules.Whitespace(TOKEN_WHITESPACE))
            .AddRule(CommonLexerRules.Integer(TOKEN_NUMBER));

        var result = lexer.Analyze("myVariable 123");

        Assert.That(result.IsSuccess, Is.True);
        var tokens = result.Tokens!.Where(t => t.Type != TOKEN_WHITESPACE).ToList();
        Assert.That(tokens.Count, Is.EqualTo(2));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(tokens[0].Type, Is.EqualTo(TOKEN_IDENTIFIER));
            Assert.That(tokens[0].Content, Is.EqualTo("myVariable"));
            Assert.That(tokens[1].Type, Is.EqualTo(TOKEN_NUMBER));
        }
    }

    [Test]
    public void CommonLexerRules_ParsesFloats()
    {
        var lexer = new Lexer()
            .AddRule(CommonLexerRules.Float(TOKEN_NUMBER))
            .AddRule(CommonLexerRules.Whitespace(TOKEN_WHITESPACE));

        var result = lexer.Analyze("3.14 2.5e-3 .5");

        Assert.That(result.IsSuccess, Is.True);
        var tokens = result.Tokens!.Where(t => t.Type != TOKEN_WHITESPACE).ToList();
        Assert.That(tokens.Count, Is.EqualTo(3));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(tokens[0].Content, Is.EqualTo("3.14"));
            Assert.That(tokens[1].Content, Is.EqualTo("2.5e-3"));
            Assert.That(tokens[2].Content, Is.EqualTo(".5"));
        }
    }

    #endregion

    #region Helper Classes

    /// <summary>
    /// Простое правило лексера для регулярных выражений
    /// </summary>
    private class RegexLexerRule(string pattern, int tokenType) : ILexerRule
    {
        private readonly Regex _regex = new("^(" + pattern + ")", RegexOptions.Compiled);

        public (int shift, Token? token) Apply(string content, int position, Dictionary<string, object> context)
        {
            if (position >= content.Length)
                return (0, null);

            var match = _regex.Match(content[position..]);
            if (!match.Success)
                return (0, null);

            var matchedText = match.Groups[1].Value;
            var token = new Token(matchedText, tokenType, new TextPosition(1, position + 1));
            return (matchedText.Length, token);
        }
    }

    /// <summary>
    /// Правило парсера для трех последовательных токенов (number + number)
    /// </summary>
    private class MultiTokenParserRule(int leftType, int middleType, int rightType) : IParserRule
    {
        public bool StopOnMatch { get; init; } = false;

        public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
            IReadOnlyList<Token> tokens,
            ParserContext context)
        {
            var pos = context.Position;

            // Проверяем, что у нас есть хотя бы 3 токена начиная с текущей позиции
            if (pos + 3 <= tokens.Count &&
                tokens[pos].Type == leftType &&
                tokens[pos + 1].Type == middleType &&
                tokens[pos + 2].Type == rightType)
            {
                // Сдвигаем позицию на конец совпавшего участка
                context.Position = pos + 3;

                // Возвращаем средний токен (оператор) и подмножества для левого и правого
                var subsets = new List<(int minIndex, int maxIndex)>
                {
                    (pos, pos + 1), // Левый операнд [pos, pos+1)
                    (pos + 2, pos + 3) // Правый операнд [pos+2, pos+3)
                };

                return (tokens[pos + 1], subsets);
            }

            return (null, new List<(int minIndex, int maxIndex)>());
        }
    }

    /// <summary>
    /// Левая ассоциативность для выражения из трех чисел: (a + b) + c
    /// </summary>
    private class LeftAssociativeThreeSumRule : IParserRule
    {
        private readonly int numberType;
        private readonly int plusType;

        public LeftAssociativeThreeSumRule(int numberType, int plusType)
        {
            this.numberType = numberType;
            this.plusType = plusType;
        }

        public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
            IReadOnlyList<Token> tokens,
            ParserContext context)
        {
            var pos = context.Position;

            // Совпадение: number + number + number
            if (pos + 5 <= tokens.Count &&
                tokens[pos].Type == numberType &&
                tokens[pos + 1].Type == plusType &&
                tokens[pos + 2].Type == numberType &&
                tokens[pos + 3].Type == plusType &&
                tokens[pos + 4].Type == numberType)
            {
                // Потребляем все пять токенов
                context.Position = pos + 5;

                // Левый операнд: первый токен, правый операнд: оставшиеся два через поддерево
                var subsets = new List<(int minIndex, int maxIndex)>
                {
                    (pos, pos + 1), // a
                    (pos + 2, pos + 5) // (b + c)
                };

                return (tokens[pos + 1], subsets); // корень: первый '+'
            }

            return (null, []);
        }
    }

    /// <summary>
    /// Правая ассоциативность для выражения из трех чисел: a + (b + c)
    /// </summary>
    private class RightAssociativeThreeSumRule : IParserRule
    {
        private readonly int numberType;
        private readonly int plusType;

        public RightAssociativeThreeSumRule(int numberType, int plusType)
        {
            this.numberType = numberType;
            this.plusType = plusType;
        }

        public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
            IReadOnlyList<Token> tokens,
            ParserContext context)
        {
            var pos = context.Position;

            // Совпадение: number + number + number
            if (pos + 5 <= tokens.Count &&
                tokens[pos].Type == numberType &&
                tokens[pos + 1].Type == plusType &&
                tokens[pos + 2].Type == numberType &&
                tokens[pos + 3].Type == plusType &&
                tokens[pos + 4].Type == numberType)
            {
                // Потребляем все пять токенов
                context.Position = pos + 5;

                // Левый операнд: первые два через поддерево, правый: последний токен
                var subsets = new List<(int minIndex, int maxIndex)>
                {
                    (pos, pos + 3), // (a + b)
                    (pos + 4, pos + 5) // c
                };

                return (tokens[pos + 3], subsets); // корень: второй '+'
            }

            return (null, []);
        }
    }

    /// <summary>
    /// Правило компилятора, которое использует CompilerContext для доступа к compiled branches
    /// </summary>
    private class ContextAwareEvaluatorRule : IEvaluatorRule<int>
    {
        public CompilerRuleResult<int> Apply(AbstractSyntaxTree ast, EvaluatorContext context)
        {
            if (ast.Token.Type != TOKEN_PLUS)
                return CompilerRuleResult<int>.Fail;

            // Используем CompiledBranches - они должны быть уже вычислены
            Assert.That(context.CompiledBranches, Is.Not.Null);
            Assert.That(context.CompiledBranches, Has.Count.EqualTo(2));

            var left = (int)context.CompiledBranches[0];
            var right = (int)context.CompiledBranches[1];
            return new CompilerRuleResult<int>(true, left + right);
        }
    }

    /// <summary>
    /// Блокирующее правило парсера - при совпадении прерывает дальнейший перебор правил
    /// </summary>
    private class BlockingParserRule : IParserRule
    {
        private readonly int _targetType;

        public bool StopOnMatch => true;

        public BlockingParserRule(int targetType)
        {
            _targetType = targetType;
        }

        public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
            IReadOnlyList<Token> tokens,
            ParserContext context)
        {
            var currentToken = context.CurrentToken(tokens);

            if (currentToken == null || currentToken.Value.Type != _targetType)
                return (null, []);

            var token = currentToken.Value;
            context.Advance();
            return (token, []);
        }
    }

    #endregion

    #region VirtualMachine Integration Examples

    [Test]
    public void UnifiedVM_Example_SimpleArithmetic()
    {
        // Пример: (10 + 5) * 2 = 30
        var code = new List<Instruction>
        {
            new(OpCode.Push, 10),
            new(OpCode.Push, 5),
            new(OpCode.Add),
            new(OpCode.Push, 2),
            new(OpCode.Mul)
        };

        var vm = new VirtualMachine()
            .AddRule(VMBuiltinRules.PushRule())
            .AddRule(VMBuiltinRules.AddRule())
            .AddRule(VMBuiltinRules.MulRule());

        var result = vm.Execute(code);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Success, Is.True);
            Assert.That(result.Value, Is.EqualTo(30));
        }
    }

    [Test]
    public void UnifiedVM_Example_VariableStorage()
    {
        // Пример: x = 10; y = 20; result = x + y
        var code = new List<Instruction>
        {
            new(OpCode.Push, 10),
            new(OpCode.Store, "x"),
            new(OpCode.Push, 20),
            new(OpCode.Store, "y"),
            new(OpCode.Load, "x"),
            new(OpCode.Load, "y"),
            new(OpCode.Add)
        };

        var vm = new VirtualMachine()
            .AddRule(VMBuiltinRules.PushRule())
            .AddRule(VMBuiltinRules.StoreRule())
            .AddRule(VMBuiltinRules.LoadRule())
            .AddRule(VMBuiltinRules.AddRule());

        var result = vm.Execute(code);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Success, Is.True);
            Assert.That(result.Value, Is.EqualTo(30));
        }
    }

    [Test]
    public void UnifiedVM_Example_TypedResult()
    {
        // Пример типизированной VM с конвертером строк
        var code = new List<Instruction>
        {
            new(OpCode.Push, 42),
            new(OpCode.Push, 8),
            new(OpCode.Add)
        };

        var vm = new VirtualMachine<string>()
            .AddRule(VMBuiltinRules.PushRule())
            .AddRule(VMBuiltinRules.AddRule())
            .SetResultConverter(val => $"Result: {val}");

        var result = vm.Execute(code);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Success, Is.True);
            Assert.That(result.Value, Is.EqualTo("Result: 50"));
        }
    }

    [Test]
    public void UnifiedVM_Example_AllArithmeticOps()
    {
        // Пример: 10 + 5 - 3 = 12; 12 * 2 = 24; 24 / 2 = 12
        var code = new List<Instruction>
        {
            new(OpCode.Push, 10),
            new(OpCode.Push, 5),
            new(OpCode.Add),      // 15
            new(OpCode.Push, 3),
            new(OpCode.Sub),      // 12
            new(OpCode.Push, 2),
            new(OpCode.Mul),      // 24
            new(OpCode.Push, 2),
            new(OpCode.Div)       // 12
        };

        var vm = new VirtualMachine()
            .AddRule(VMBuiltinRules.PushRule())
            .AddRule(VMBuiltinRules.AddRule())
            .AddRule(VMBuiltinRules.SubRule())
            .AddRule(VMBuiltinRules.MulRule())
            .AddRule(VMBuiltinRules.DivRule());

        var result = vm.Execute(code);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Success, Is.True);
            Assert.That(result.Value, Is.EqualTo(12));
        }
    }

    #endregion
}