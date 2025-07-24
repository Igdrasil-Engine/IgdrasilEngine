using System.Globalization;
using System.Text.RegularExpressions;
using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing.Commands;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing;

public static partial class TextProcessor
{
    private static readonly IDictionary<string, ICommand> Commands;
    private static readonly Dictionary<string, TokenType> Tokens;
    private static readonly Dictionary<string, int> OperationPriority;
    
    static TextProcessor()
    {
        Commands = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => typeof(ICommand).IsAssignableFrom(type) && type is { IsInterface: false, IsAbstract: false } )
            .Select(type => (ICommand)type.CreateInstance(true))
            .ToDictionary(command => command.Name);
        
        Tokens = new Dictionary<string, TokenType>
        {
            { @"(^\()", TokenType.OpeningBracket },
            { @"(^[+\-*\/%]+)", TokenType.Operator },
            { @"(^[A-z]+[\w]+(?=\())", TokenType.Function },
            { @"(^\$[A-z]+[\w]*)", TokenType.Variable },
            { "(^,)", TokenType.Divider },
            { @"(^\))", TokenType.ClosingBracket },
            { @"(^[\d.\d]+)", TokenType.Value },
            { """^(?!\\+)(?:"((?:\\\\"|[^"])*)"?)""", TokenType.Value },
            { @"(^[\w!@#$^&{}[\]';:?.>,<""]+)", TokenType.Value }
        };
        OperationPriority = new Dictionary<string, int>
        {
            { "+", 1 },
            { "-", 1 },
            { "*", 2 },
            { "/", 2 },
            { "%", 2 }
        };
    }
    public static string Execute(string text, IDictionary<string, string> variables)
    {
        var tokens = Tokenize(text, variables);
        tokens = SortingStation(tokens);
        var engine = new Engine(variables);
        
        foreach (var token in tokens)
            switch (token.Type)
            {
                case TokenType.Variable:
                case TokenType.Value:
                    engine.Push(token);
                    break;
                case TokenType.Function:
                    Commands[token.Value].Execute(engine);
                    break;
                case TokenType.Operator:
                {
                    var b = engine.Pop();
                    var a = engine.Pop();
                    switch (token.Value)
                    {
                        case "+":
                        {
                            if (double.TryParse(a, CultureInfo.InvariantCulture, out var aDouble))
                                engine.Push(double.TryParse(b, CultureInfo.InvariantCulture, out var bDouble)
                                    ? (aDouble + bDouble).ToString(CultureInfo.InvariantCulture)
                                    : aDouble + b);
                            else
                                engine.Push(double.TryParse(b, CultureInfo.InvariantCulture, out var bDouble) 
                                    ? a + bDouble 
                                    : a + b);
                            break;
                        }
                        case "-":
                        {
                            if (double.TryParse(a, CultureInfo.InvariantCulture, out var aDouble))
                                engine.Push(double.TryParse(b, CultureInfo.InvariantCulture, out var bDouble)
                                    ? (aDouble - bDouble).ToString(CultureInfo.InvariantCulture)
                                    : a.Replace(b, ""));
                            else
                                engine.Push(a.Replace(b, ""));
                            break;
                        }
                        case "*":
                        {
                            if (double.TryParse(a, CultureInfo.InvariantCulture, out var aDouble))
                                engine.Push(double.TryParse(b, CultureInfo.InvariantCulture, out var bDouble)
                                    ? (aDouble * bDouble).ToString(CultureInfo.InvariantCulture)
                                    : throw new ArithmeticException("Number on string multiplication is not allowed"));
                            else  
                                engine.Push(double.TryParse(b, CultureInfo.InvariantCulture, out var bDouble)
                                ? string.Join("", Enumerable.Repeat(a, (int) bDouble))
                                : throw new ArithmeticException("String on string multiplication is not allowed"));
                            break;
                        }
                        case "/":
                        {
                            if (double.TryParse(a, CultureInfo.InvariantCulture, out var aDouble))
                                engine.Push(double.TryParse(b, CultureInfo.InvariantCulture, out var bDouble)
                                    ? (aDouble / bDouble).ToString(CultureInfo.InvariantCulture)
                                    : throw new ArithmeticException("String division is not allowed"));
                            else throw new ArithmeticException("String division is not allowed");
                            break;
                        }
                        case "%":
                        {
                            if (double.TryParse(a, CultureInfo.InvariantCulture, out var aDouble))
                                engine.Push(double.TryParse(b, CultureInfo.InvariantCulture, out var bDouble)
                                    ? (aDouble % bDouble).ToString(CultureInfo.InvariantCulture)
                                    : throw new ArithmeticException("String remainder is not allowed"));
                            else throw new ArithmeticException("String remainder is not allowed");
                            break;
                        }
                    }
                    break;
                }
                case TokenType.Divider:
                case TokenType.OpeningBracket:
                case TokenType.ClosingBracket:
                default:
                    throw new ArgumentOutOfRangeException();
            }

        var output = "";
        while (engine.TryPop(out var value)) output = $"{value} " + output;
        return output[..^1];
    }

    private static List<Token> Tokenize(string text, IDictionary<string, string> variables) {
        List<Token> tokens = [];
        while (0 != text.Length)
        {
            var foundMatch = false;
            text = SpaceRegex().Replace(text, "");
            
            foreach (var (token, type) in Tokens) {
                var match = Regex.Match(text, token);
                if (!match.Success) continue;

                var name = match.Groups[1].Value;
                if (type == TokenType.Variable)
                {
                    name = name[1..];
                    if (!variables.ContainsKey(name))
                        throw new ArgumentException("Variable is not defined");
                }

                tokens.Add(new Token(type, name));
                text = Regex.Replace(text, token, "");
                foundMatch = true;
                text = SpaceRegex().Replace(text, "");
                break;
            }

            if (!foundMatch)
                throw new FormatException($"Code is invalid! Parsing error on line:\n{text}");
        }
        return tokens;
    }

    private static List<Token> SortingStation(List<Token> tokens)
    {
        List<Token> output = [];
        var stack = new Stack<Token>();
        
        foreach (var token in tokens) 
            switch (token.Type)
            {
                case TokenType.Variable:
                case TokenType.Value:
                {
                    output.Add(token);
                    break;
                }
                case TokenType.Function:
                {
                    stack.Push(token);
                    break;
                }
                case TokenType.Operator:
                {
                    while (stack.TryPeek(out var result) 
                           && result.Type == TokenType.Operator
                           && OperationPriority[result.Value] >= OperationPriority[token.Value])
                        output.Add(stack.Pop());
                    stack.Push(token);
                    break;
                }
                case TokenType.Divider:
                {
                    while (true)
                    {
                        if (!stack.TryPeek(out var result))
                            throw new Exception("Code parsing error!");
                        if (result.Type == TokenType.OpeningBracket) break;
                        output.Add(stack.Pop());
                    }

                    break;
                }
                case TokenType.OpeningBracket:
                {
                    stack.Push(token);
                    break;
                }
                case TokenType.ClosingBracket:
                {
                    Token result;
                    while (true)
                    {
                        if (!stack.TryPeek(out result))
                            throw new Exception("Code parsing error!");
                        if (result.Type == TokenType.OpeningBracket) break;
                        output.Add(stack.Pop());
                    }
                    stack.Pop();
                    if (stack.TryPeek(out result) && result.Type == TokenType.Function) 
                        output.Add(stack.Pop());
                    break;
                }
                default:
                    throw new ArgumentOutOfRangeException();
            }
        
        while (stack.TryPop(out var result))
            if (result.Type == TokenType.OpeningBracket) 
                throw new FormatException("Code parsing error!");
            else output.Add(result);
        return output;
    }
    
    internal readonly struct Token(TokenType type, string value)
    {
        public TokenType Type { get; } = type;
        public string Value { get; } = value;
    }
    internal enum TokenType
    {
        Variable,
        Value,
        Function,
        Operator,
        Divider,
        OpeningBracket,
        ClosingBracket
    }

    public class Engine
    {
        private readonly Stack<Token> _stack;
        private readonly IDictionary<string, string> _variables;

        internal Engine(IDictionary<string, string> variables)
        {
            _variables = variables;
            _stack = new Stack<Token>();
        }

        internal void Push(Token token) => _stack.Push(token);
        public void Push(string value) => _stack.Push(new Token(TokenType.Value, value));
        public string Pop()
        {
            var token = _stack.Pop();
            return token.Type == TokenType.Variable ? _variables[token.Value] : token.Value;
        }
        public bool TryPop(out string? value)
        {
            if (!_stack.TryPop(out var token))
            {
                value = null;
                return false;
            }
            value = token.Type == TokenType.Variable ? _variables[token.Value] : token.Value; 
            return true;
        }
    }

    [GeneratedRegex("^\\s*")]
    private static partial Regex SpaceRegex();
}