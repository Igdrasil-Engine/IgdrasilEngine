using IronPython.Compiler;
using IronPython.Compiler.Ast;
using Microsoft.Scripting;
using Microsoft.Scripting.Runtime;
using IronPython.Runtime;
using System.Reflection;
using GuidingTurtle.Models.Code;
using GuidingTurtle.Utils;

namespace GuidingTurtle.Services.Code.CodeExtractors.Python
{
    /// <summary>
    /// Экстрактор кода для Python
    /// </summary>
    public partial class PythonCodeExtractor : ICodeExtractor
    {
        /// <summary>
        /// Язык, который обрабатывает экстрактор
        /// </summary>
        public string Language => "Python";
        /// <summary>
        /// Кэш членов кода по их идентификаторам
        /// </summary>
        private readonly Dictionary<Guid, Node> _memberCacheById = [];
        /// <summary>
        /// Кэш идентификаторов членов кода
        /// </summary>
        private readonly Dictionary<Node, Guid> _ids = new(ReferenceEqualityComparer.Instance);
        private readonly string projectPath;

        public string? FilePath { get; }
        public PythonCodeExtractor(string filePath, string projectPath)
        {
            FilePath = filePath;
            this.projectPath = projectPath;
            var engine = IronPython.Hosting.Python.CreateEngine();

            var languageContext = engine.GetType().GetProperty("LanguageContext", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.GetValue(engine) as LanguageContext;
            var sourceUnit = new SourceUnit(
                languageContext,
                new FileTextContentProvider(filePath),
                filePath,
                SourceCodeKind.File
            );

            // Пробуем парсить с ModuleOptions.Verbatim (для docstring)
            // Если не получается (современный Python 3 синтаксис), пробуем без него
            PythonAst? syntaxTree = null;
        
            try
            {
                // Попытка 1: с Verbatim для сохранения docstring
                // ModuleOptions.Verbatim - сохраняет docstrings
                // ModuleOptions.GeneratorStop - Python 3.5+ совместимость (StopIteration в генераторах)
                // ModuleOptions.ModuleBuiltins - более мягкий режим для встроенных функций
                var contextVerbatim = new CompilerContext(
                    sourceUnit,
                    new PythonCompilerOptions(
                        ModuleOptions.Verbatim | 
                        ModuleOptions.GeneratorStop | 
                        ModuleOptions.ModuleBuiltins
                    ){

                    },
                    ErrorSink.Default
                );
                var parserVerbatim = Parser.CreateParser(contextVerbatim, new PythonOptions
                {

                });
                syntaxTree = parserVerbatim.ParseFile(makeModule: true);
            }
            catch (SyntaxErrorException)
            {
                // Попытка 2: без Verbatim (не будет docstring, но структура кода будет)
                var contextRegular = new CompilerContext(
                    sourceUnit,
                    new PythonCompilerOptions(ModuleOptions.GeneratorStop){

                    },
                    ErrorSink.Default
                );
                var parserRegular = Parser.CreateParser(contextRegular, new PythonOptions{

                });
                syntaxTree = parserRegular.ParseFile(makeModule: true);
            }

            if (syntaxTree != null)
                CacheMembers(syntaxTree);
        }

        public PythonCodeExtractor(ClassDefinition cls, string filePath, string projectPath)
        {
            FilePath = filePath;
            this.projectPath = projectPath;
            CacheMembers(cls);
        }

        /// <summary>
        /// Кэширует члены кода из синтаксического дерева
        /// </summary>
        private void CacheMembers(Node root)
        {
            Queue<Node> toVisit = new();
            toVisit.Enqueue(root);

            while (toVisit.Count > 0)
            {
                var member = toVisit.Dequeue();
                switch (member)
                {
                    case PythonAst ast:
                        toVisit.Enqueue(ast.Body);
                        break;
                    case SuiteStatement suite:
                        foreach (var stmt in suite.Statements)
                            toVisit.Enqueue(stmt);
                        break;
                    default:
                        _memberCacheById[GetOrCreateId(member)] = member;
                        break;
                }
            }
        }
        /// <summary>
        /// Получает или создает стабильный идентификатор для члена кода
        /// </summary>
        /// <param name="member">Член кода</param>
        /// <returns>Уникальный идентификатор</returns>
        private Guid GetOrCreateId(Node member)
        {
            if (_ids.TryGetValue(member, out var existingId))
                return existingId;

            var id = Guid.NewGuid();
            _ids[member] = id;
            return id;
        }

        public IEnumerable<CodeItem> ExtractCodeItems() =>
            _memberCacheById.Select(kvp =>
            {
                var member = kvp.Value;
                var id = kvp.Key;
                var type = GetCodeItemType(member);
                if (type == CodeItemType.Unknown) return null;
                return new CodeItem
                {
                    Id = id,
                    Name = GetName(member),
                    Type = type,
                    Namespace = GetNamespace(member),
                    Signature = GetSignature(member),
                    AccessModifiers = GetAccessModifiers(member),
                    BaseTypes = GetBaseTypes(member),
                    Location = GetCodeLocation(member),
                    NestedExtractor = GetNestedExtractor(member)
                };
            }).OfType<CodeItem>();

        /// <summary>
        /// Пытается получить документацию элемента кода по его идентификатору
        /// Использует несколько стратегий:
        /// 1. Сначала пробует получить из AST (если парсилось с Verbatim)
        /// 2. Затем пробует извлечь из исходного файла по позиции (работает с любым синтаксисом)
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Документация элемента кода или null, если документация отсутствует</returns>
        public CodeDocumentation? TryGetCodeItemDocumentation(Guid id)
        {
            if (!_memberCacheById.TryGetValue(id, out var member))
                return null;

            // Попытка 1: получить из AST (если парсилось с Verbatim)
            if (member is ScopeStatement scope && !string.IsNullOrEmpty(scope.Documentation))
            {
                return ParseDocstring(scope.Documentation);
            }

            // Попытка 2: извлечь из исходного файла по позиции
            if (FilePath != null && File.Exists(FilePath))
            {
                var location = GetCodeLocation(member);
                if (location != null)
                {
                    var docString = ExtractDocstringFromSource(FilePath, location.StartLine);
                    if (!string.IsNullOrEmpty(docString))
                    {
                        return ParseDocstring(docString);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Извлекает docstring из исходного файла Python по стартовой позиции
        /// 
        /// Работает независимо от AST парсера:
        /// - Ищет первую строку, содержащую def/class
        /// - Затем находит первую строку с кавычками (""", ''', ", ')
        /// - Извлекает весь docstring до закрывающих кавычек
        /// </summary>
        /// <param name="filePath">Путь к Python файлу</param>
        /// <param name="startLine">Номер строки определения (class/def)</param>
        /// <returns>Содержимое docstring или null</returns>
        private string? ExtractDocstringFromSource(string filePath, int startLine)
        {
            try
            {
                var lines = File.ReadAllLines(filePath);
                if (startLine < 1 || startLine > lines.Length)
                    return null;

                // Ищем начало docstring после определения class/def
                int i = int.Max(startLine - 3, 0); // Переводим на 0-based индекс и начинаем на строку выше
            
                // Пропускаем строку def/class и ищем первый docstring
                while (i < lines.Length)
                {
                    var line = lines[i].Trim();
                
                    // Ищем открывающие кавычки
                    if (line.StartsWith("\"\"\"") || line.StartsWith("'''"))
                    {
                        return ExtractQuotedString(lines, i, line.Substring(0, 3));
                    }
                    else if (line.StartsWith('#')) {
                        // Комментарий
                        return line[1..].Trim();
                    }
                    else if (!string.IsNullOrEmpty(line) && i > startLine - 1)
                    {
                        // Встретили другой код - нет docstring
                        break;
                    }
                
                    i++;
                }

                return null;
            }
            catch
            {
                // Если не удалось прочитать файл, просто возвращаем null
                return null;
            }
        }

        /// <summary>
        /// Извлекает строку в кавычках из массива строк, начиная с позиции
        /// </summary>
        /// <param name="lines">Все строки файла</param>
        /// <param name="startIndex">Индекс строки с открывающими кавычками</param>
        /// <param name="quoteType">Тип кавычек (""", ''', ", ')</param>
        /// <returns>Содержимое между кавычками</returns>
        private string ExtractQuotedString(string[] lines, int startIndex, string quoteType)
        {
            var result = new List<string>();
            var firstLine = lines[startIndex].Trim();

            // Если тройные кавычки
            if (quoteType.Length == 3)
            {
                // Убираем открывающие кавычки
                var content = firstLine[3..];
            
                // Ищем закрывающие кавычки
                if (content.Contains(quoteType))
                {
                    // Однострочный docstring
                    return content[..content.IndexOf(quoteType)];
                }
            
                // Многострочный
                result.Add(content);
            
                for (int i = startIndex + 1; i < lines.Length; i++)
                {
                    var line = lines[i];
                    if (line.Contains(quoteType))
                    {
                        // Нашли закрывающие кавычки
                        var endIndex = line.IndexOf(quoteType);
                        result.Add(line[..endIndex]);
                        break;
                    }
                    result.Add(line);
                }
            }
            else
            {
                // Одинарные кавычки
                var content = firstLine[1..];
            
                if (content.Contains(quoteType) && !content.StartsWith("\\"))
                {
                    // Однострочный docstring
                    return content[..content.IndexOf(quoteType)];
                }
            
                // Многострочный
                result.Add(content);
            
                for (int i = startIndex + 1; i < lines.Length; i++)
                {
                    var line = lines[i];
                    if (line.Contains(quoteType))
                    {
                        var endIndex = line.IndexOf(quoteType);
                        result.Add(line[..endIndex]);
                        break;
                    }
                    result.Add(line);
                }
            }

            return string.Join(Environment.NewLine, result).Trim();
        }

        /// <summary>
        /// Парсит Python docstring в структурированную документацию
        /// Поддерживает форматы: Google style, Sphinx/reStructuredText, NumPy style
        /// </summary>
        /// <param name="docstring">Сырой docstring из Python кода</param>
        /// <returns>Структурированная документация или null</returns>
        private CodeDocumentation? ParseDocstring(string docstring)
        {
            if (string.IsNullOrWhiteSpace(docstring))
                return null;

            var lines = docstring.Split(Environment.NewLine, StringSplitOptions.None);
            var summary = "";
            var parameters = new Dictionary<string, string>();
            var typeParameters = new Dictionary<string, string>();
            string? returns = null;
            var example = "";

            var i = 0;

            // Собираем extended description до первого раздела
            var descriptionStart = i;
            while (i < lines.Length)
            {
                var line = lines[i].Trim();
                if (line.StartsWith("Args:") || line.StartsWith("Parameters:") || line.StartsWith("Parameters") ||
                    line.StartsWith(":param") || line.StartsWith("Returns:") || line.StartsWith("Returns") ||
                    line.StartsWith(":return") || line.StartsWith("Raises:") || line.StartsWith("Example:") ||
                    line.StartsWith("Examples:") || line.StartsWith(":type"))
                    break;
                i++;
            }

            summary = string.Join(Environment.NewLine, lines.Skip(descriptionStart).Take(i - descriptionStart))
                .Trim();

            // Парсим параметры и другие разделы
            while (i < lines.Length)
            {
                var line = lines[i].Trim();

                // Google style: Args: / Parameters:
                if (line.StartsWith("Args:") || line.StartsWith("Parameters:"))
                {
                    i++;
                    ParseGoogleStyleParameters(lines, ref i, parameters);
                }
                // Sphinx style: :param name: description
                else if (line.StartsWith(":param "))
                {
                    ParseSphinxStyleParameter(line, parameters);
                    i++;
                }
                // Sphinx style: :type name: type_description
                else if (line.StartsWith(":type "))
                {
                    ParseSphinxStyleType(line, typeParameters);
                    i++;
                }
                // Google style: Returns: / Sphinx style: :return: / :returns:
                else if (line.StartsWith("Returns:") || line.StartsWith("Returns") ||
                         line.StartsWith(":return") || line.StartsWith(":returns"))
                {
                    i++;
                    returns = ParseReturnsSection(lines, ref i);
                }
                // Example
                else if (line.StartsWith("Example:") || line.StartsWith("Examples:"))
                {
                    i++;
                    example = string.Join(Environment.NewLine, GetIndentedLines(lines, ref i)).Trim();
                }
                else
                {
                    i++;
                }
            }

            return new CodeDocumentation
            {
                Summary = string.IsNullOrEmpty(summary) ? null : Escapers.EscapeMarkdown(summary),
                Remarks = null,
                Parameters = parameters.ToDictionary(
                    kvp => Escapers.EscapeMarkdown(kvp.Key),
                    kvp => Escapers.EscapeMarkdown(kvp.Value)
                ),
                TypeParameters = typeParameters.ToDictionary(
                    kvp => Escapers.EscapeMarkdown(kvp.Key),
                    kvp => Escapers.EscapeMarkdown(kvp.Value)
                ),
                Returns = string.IsNullOrEmpty(returns) ? null : Escapers.EscapeMarkdown(returns),
                Example = string.IsNullOrEmpty(example) ? null : Escapers.EscapeMarkdown(example)
            };
        }

        /// <summary>
        /// Парсит параметры в Google style формате
        /// Args:
        ///     param1: Description
        ///     param2: Description
        /// </summary>
        private void ParseGoogleStyleParameters(string[] lines, ref int i, Dictionary<string, string> parameters)
        {
            while (i < lines.Length)
            {
                var line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                {
                    i++;
                    continue;
                }

                // Проверяем, не начинается ли новый раздел
                if (!line.StartsWith(" ") && !line.StartsWith("\t"))
                    break;

                var trimmed = line.Trim();
                if (trimmed.Contains(":"))
                {
                    var parts = trimmed.Split(new[] { ':' }, 2);
                    var paramName = parts[0].Trim();
                    var paramDesc = parts.Length > 1 ? parts[1].Trim() : "";

                    // Собираем многострочное описание
                    i++;
                    while (i < lines.Length)
                    {
                        var nextLine = lines[i];
                        if (string.IsNullOrWhiteSpace(nextLine))
                        {
                            i++;
                            break;
                        }
                        if (!nextLine.StartsWith(" ") && !nextLine.StartsWith("\t"))
                            break;

                        var nextTrimmed = nextLine.Trim();
                        if (nextTrimmed.Contains(":") && nextLine.StartsWith(" ") && !nextLine.StartsWith("  "))
                            break;

                        paramDesc += " " + nextTrimmed;
                        i++;
                    }

                    parameters[paramName] = paramDesc.Trim();
                }
                else
                {
                    i++;
                }
            }
        }

        /// <summary>
        /// Парсит параметр в Sphinx style формате: :param name: description
        /// </summary>
        private void ParseSphinxStyleParameter(string line, Dictionary<string, string> parameters)
        {
            // :param name: description
            var match = System.Text.RegularExpressions.Regex.Match(line, @":param\s+(\w+)\s*:\s*(.*)");
            if (match.Success)
            {
                var paramName = match.Groups[1].Value;
                var paramDesc = match.Groups[2].Value;
                parameters[paramName] = paramDesc;
            }
        }

        /// <summary>
        /// Парсит тип параметра в Sphinx style формате: :type name: type_description
        /// </summary>
        private void ParseSphinxStyleType(string line, Dictionary<string, string> typeParameters)
        {
            // :type name: type_description
            var match = System.Text.RegularExpressions.Regex.Match(line, @":type\s+(\w+)\s*:\s*(.*)");
            if (match.Success)
            {
                var paramName = match.Groups[1].Value;
                var paramType = match.Groups[2].Value;
                typeParameters[paramName] = paramType;
            }
        }

        /// <summary>
        /// Парсит раздел Returns
        /// </summary>
        private string? ParseReturnsSection(string[] lines, ref int i)
        {
            var returnLines = GetIndentedLines(lines, ref i);
            return returnLines.Any() ? string.Join(" ", returnLines.Select(l => l.Trim())).Trim() : null;
        }

        /// <summary>
        /// Получает все строки с отступом до конца или начала новой секции
        /// </summary>
        private List<string> GetIndentedLines(string[] lines, ref int i)
        {
            var result = new List<string>();
            while (i < lines.Length)
            {
                var line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                {
                    i++;
                    continue;
                }

                if (!line.StartsWith(" ") && !line.StartsWith("\t"))
                    break;

                result.Add(line.Trim());
                i++;
            }
            return result;
        }
        /// <summary>
        /// Получает сигнатуру элемента кода по его идентификатору
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Сигнатура элемента кода или null, если элемент не найден</returns>
        public string? GetCodeItemSignature(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member) ? GetSignature(member) : null;

        /// <summary>
        /// Получает полное объявление элемента кода по его идентификатору
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Полное объявление элемента кода или null, если элемент не найден</returns>
        public string? GetCodeItemDeclaration(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member) ? StringifyNode(member) : null;
        /// <summary>
        /// Получает модификаторы доступа элемента кода по его идентификатору
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Модификаторы доступа элемента кода или null, если элемент не найден</returns>
        public IEnumerable<string>? GetAccessModifiers(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member) ? GetAccessModifiers(member) : null;
        /// <summary>
        /// Получает базовые типы элемента кода по его идентификатору
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Базовые типы элемента кода или null, если элемент не найден</returns>
        public IEnumerable<string>? GetBaseTypes(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member) ? GetBaseTypes(member) : null;
        /// <summary>
        /// Получает атрибуты элемента кода по его идентификатору
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Атрибуты элемента кода или null, если элемент не найден</returns>
        public IEnumerable<string>? GetAttributes(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member)
            && member is SuiteStatement suite
                ? null // TODO: extract attributes from suite
                : null;
        /// <summary>
        /// Получает сырую документацию элемента кода по его идентификатору
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Сырая документация элемента кода или null, если элемент не найден</returns>
        public string? GetRawDocumentation(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member)
            && member is SuiteStatement suite
                ? suite.Documentation
                : null;
        /// <summary>
        /// Получает вложенные элементы кода по идентификатору элемента
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Вложенные элементы кода или null, если элемент не найден</returns>
        public IEnumerable<CodeItem>? GetNestedItems(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member)
                ? GetNestedExtractor(member)?.ExtractCodeItems()
                : null;
        /// <summary>
        /// Получает местоположение элемента кода по его идентификатору
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Местоположение элемента кода или null, если элемент не найден</returns>
        public CodeLocation? GetCodeLocation(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member) ? GetCodeLocation(member) : null;


        /// <summary>
        /// Получает имя элемента кода
        /// </summary>
        /// <param name="member">Элемент синтаксического дерева, представляющий элемент кода</param>
        /// <returns>Имя элемента кода</returns>
        private string GetName(Node member) => member switch
        {
            ClassDefinition cls => TypeName(cls),
            FunctionDefinition fn => fn.Name,
            AssignmentStatement asig => asig.Left switch
            {
                NameExpression nameExpr => nameExpr.Name,
                MemberExpression memExpr => memExpr.Name,
                _ => string.Empty
            },
            Parameter par => par.Name,
            _ => string.Empty
        };

        /// <summary>
        /// Получает значение возвращаемого элемента кода по его идентификатору
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Значение возвращаемого элемента кода или null, если элемент не найден или не имеет возвращаемого значения</returns>
        public string? GetReturnValue(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member)
            && member is AssignmentStatement asig
                ? StringifyNode(asig.Right) : null;


        /// <summary>
        /// Получает имя типа элемента кода
        /// </summary>
        /// <param name="type">Элемент синтаксического дерева, представляющий тип элемента кода</param>
        /// <returns>Имя типа элемента кода</returns>
        private static string TypeName(ScopeStatement type)
        {
            // {name}<{type parameters}>
            var typeParams = type is ClassDefinition cls && cls.Bases != null
                ? "(" + string.Join(", ", cls.Bases.Select(p => StringifyNode(p))) + ")"
                : string.Empty;
            return $"{type.Name}{typeParams}";
        }

        /// <summary>
        /// Получает тип элемента кода
        /// </summary>
        /// <param name="member">Элемент синтаксического дерева, представляющий элемент кода</param>
        /// <returns>Тип элемента кода</returns>
        private static CodeItemType GetCodeItemType(Node member) => member switch
        {
            ClassDefinition => CodeItemType.Class,
            FunctionDefinition => CodeItemType.Method,
            AssignmentStatement => CodeItemType.Field,
            Parameter => CodeItemType.Field,
            _ => CodeItemType.Unknown
        };
        /// <summary>
        /// Получает namespace элемента кода на основе иерархии класса и пути файла
        /// 
        /// Логика:
        /// 1. Если элемент находится в классе, использует иерархию ClassDefinition
        /// 2. Если это модуль верхнего уровня, генерирует namespace из пути файла
        /// 3. Исключает служебные папки (tests, examples, __pycache__)
        /// 4. Преобразует путь в валидный C# namespace (заглавные буквы для каждой части)
        /// </summary>
        /// <param name="member">Элемент синтаксического дерева, представляющий элемент кода</param>
        /// <returns>Namespace элемента кода</returns>
        private string GetNamespace(Node member)
        {
            if (FilePath == null)
                return "Global";

            // Генерируем namespace из пути файла
            return GenerateNamespaceFromPath(FilePath, projectPath);
        }

        /// <summary>
        /// Генерирует namespace из пути файла
        /// 
        /// Преобразует: /path/to/myproject/mymodule/submodule/file.py
        /// В: MyProject.MyModule.SubModule.File
        /// 
        /// Исключает служебные папки: tests, test, examples, __pycache__, .git и т.д.
        /// </summary>
        private string GenerateNamespaceFromPath(string filePath, string projectPath)
        {
            var fullPath = Path.GetFullPath(filePath);
            var projectFullPath = Path.GetFullPath(projectPath);
            var relativePath = Path.GetRelativePath(projectFullPath, fullPath);
            var relativeDirectory = Path.GetDirectoryName(relativePath) ?? "";
            var fileName = Path.GetFileNameWithoutExtension(fullPath);

            // Разбиваем путь на части
            var parts = relativeDirectory
                .Replace('\\', '/')
                .Split('/', StringSplitOptions.RemoveEmptyEntries)
                .ToList();

            // Исключаем распространенные корневые папки
            var rootPatterns = new[] { "src", "source", "lib", "library" };
            if (parts.Count > 0 && rootPatterns.Contains(parts[0].ToLower()))
                parts.RemoveAt(0);

            // Добавляем имя файла
            parts.Add(fileName);

            // Преобразуем в PascalCase для каждой части (C# соглашение)
            var namespaceParts = parts
                .Select(NormalizeIdentifier)
                .Where(p => !string.IsNullOrEmpty(p))
                .ToList();

            return namespaceParts.Count != 0
                ? string.Join(".", namespaceParts)
                : "Global";
        }

        /// <summary>
        /// Нормализует идентификатор на основе Python к C# соглашению
        /// 
        /// Преобразует:
        /// - snake_case -> SnakeCase (PascalCase)
        /// - kebab-case -> KebabCase (PascalCase)
        /// - 123start -> Start (убирает числовые префиксы)
        /// - __private -> Private (убирает подчеркивания)
        /// </summary>
        private string NormalizeIdentifier(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier))
                return "";

            // Убираем подчеркивания и дефисы в начале
            identifier = identifier.TrimStart('_', '-');

            // Заменяем дефисы и подчеркивания на пробелы для разделения слов
            identifier = WhitespaceAndSeparatorRegex().Replace(identifier, " ");

            // Убираем числовые префиксы (если строка начинается с цифр)
            identifier = RemoveNumericPrefixRegex().Replace(identifier, "");

            // Преобразуем в PascalCase (первая буква каждого слова большая)
            var words = identifier.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var pascalCase = string.Concat(
                words.Select(word =>
                    char.ToUpperInvariant(word[0]) + (word.Length > 1 ? word[1..].ToLowerInvariant() : "")
                )
            );

            // Убираем недопустимые символы для C# идентификаторов
            pascalCase = InvalidCharacterRegex().Replace(pascalCase, "");

            // Если результат пустой или начинается с цифры, добавляем префикс
            if (string.IsNullOrEmpty(pascalCase) || char.IsDigit(pascalCase[0]))
                pascalCase = "Module" + pascalCase;

            return pascalCase;
        }
        /// <summary>
        /// Получает сигнатуру элемента кода
        /// </summary>
        /// <param name="member">Элемент синтаксического дерева, представляющий элемент кода</param>
        /// <returns>Сигнатура элемента кода</returns>
        private static string GetSignature(Node member) => member switch
        {
            ClassDefinition cls => GetTypeSignature(cls, "class"),
            FunctionDefinition fn => GetTypeSignature(fn, "def"),
            AssignmentStatement asig => GetAssignmentSignature(asig),
            Parameter par => GetParameterSignature(par),
            _ => StringifyNode(member) ?? string.Empty
        };


        /// <summary>
        /// Получает сигнатуру класса
        /// </summary>
        /// <param name="type">Синтаксический узел, представляющий класс</param>
        /// <param name="typeKind">Тип элемента (class, struct и т.д.)</param>
        /// <returns>Сигнатура класса</returns>
        private static string GetTypeSignature(ScopeStatement type, string typeKind)
        {
            // Struct: class {name}<{type parameters}>({base types})
            var baseTypes = type is ClassDefinition classDef && classDef.Bases != null && classDef.Bases.Count > 0
                ? $"({string.Join(", ", classDef.Bases.Select(StringifyNode))})"
                : string.Empty;
            return $"{typeKind} {type.Name}{baseTypes}";
        }

        /// <summary>
        /// Получает сигнатуру присваивания (поля)
        /// </summary>
        /// <param name="field">Синтаксический узел, представляющий поле</param>
        /// <returns>Сигнатура поля</returns>
        private static string GetAssignmentSignature(AssignmentStatement field)
        {
            // Field: {variable declarations}
            return $"{string.Join(", ", field.Left.Select(StringifyNode).OfType<string>())}";
        }
        private static string GetParameterSignature(Parameter parameter)
        {
            // Parameter: {type} {name}
            var type = parameter.Annotation != null
                ? StringifyNode(parameter.Annotation) ?? "var"
                : "var";
            var name = parameter.Name;
            return $"{type} {name}";
        }

        /// <summary>
        /// Получает модификаторы доступа элемента кода
        /// </summary>
        /// <param name="member">Синтаксический узел, представляющий элемент кода</param>
        /// <returns>Коллекция модификаторов доступа</returns>
        private static IEnumerable<string> GetAccessModifiers(Node member) => ["public"];

        /// <summary>
        /// Получает базовые типы элемента кода
        /// </summary>
        /// <param name="member">Синтаксический узел, представляющий элемент кода</param>
        /// <returns>Коллекция базовых типов</returns>
        private static IEnumerable<string> GetBaseTypes(Node member)
        {
            if (member is ClassDefinition typeDecl && typeDecl.Bases != null)
                return typeDecl.Bases.Select(StringifyNode).OfType<string>();
            return [];
        }
        /// <summary>
        /// Получает местоположение элемента кода
        /// </summary>
        /// <param name="member">Синтаксический узел, представляющий элемент кода</param>
        /// <returns>Местоположение элемента кода</returns>
        private CodeLocation? GetCodeLocation(Node member) => new()
        {
            FilePath = FilePath ?? string.Empty,
            StartLine = member.Start.Line + 1,
            StartColumn = member.Start.Column + 1,
            EndLine = member.End.Line + 1,
            EndColumn = member.End.Column + 1
        };
        /// <summary>
        /// Получает вложенный экстрактор кода для элемента
        /// </summary>
        /// <param name="member">Синтаксический узел, представляющий элемент кода</param>
        /// <returns>Вложенный экстрактор кода или null</returns>
        private ICodeExtractor? GetNestedExtractor(Node member) => member switch
        {
            ClassDefinition cls => new PythonCodeExtractor(cls, FilePath ?? string.Empty, projectPath),
            _ => null,
        };

        /// <summary>
        /// Преобразует узел синтаксического дерева в строковое представление, если возможно
        /// </summary>
        /// <param name="node">Синтаксический узел</param>
        /// <returns>Строковое представление узла или null</returns>
        private static string? StringifyNode(Node node) => node switch
        {
            ConstantExpression constExpr => constExpr.Value?.ToString(),
            DictionaryExpression dictExpr => "{" + string.Join(", ", dictExpr.Items.Select(kv => $"{StringifyNode(kv)}")) + "}",
            ListExpression listExpr => "[" + string.Join(", ", listExpr.Items.Select(StringifyNode)) + "]",
            TupleExpression tupleExpr => "(" + string.Join(", ", tupleExpr.Items.Select(StringifyNode)) + ")",
            NameExpression nameExpr => nameExpr.Name,
            SliceExpression sliceExpr => sliceExpr.SliceStart != null
                ? (
                    sliceExpr.SliceStop != null
                        ? (
                            sliceExpr.SliceStep != null
                                ? $"{StringifyNode(sliceExpr.SliceStart)}: {StringifyNode(sliceExpr.SliceStop)}: {StringifyNode(sliceExpr.SliceStep)}"
                                : $"{StringifyNode(sliceExpr.SliceStart)}: {StringifyNode(sliceExpr.SliceStop)}"
                        )
                        : (
                            sliceExpr.SliceStep != null
                                ? $"{StringifyNode(sliceExpr.SliceStart)}::{StringifyNode(sliceExpr.SliceStep)}"
                                : $"{StringifyNode(sliceExpr.SliceStart)}:"
                        )
                )
                : (
                    sliceExpr.SliceStop != null
                        ? (
                            sliceExpr.SliceStep != null
                                ? $":{StringifyNode(sliceExpr.SliceStop)}: {StringifyNode(sliceExpr.SliceStep)}"
                                : $":{StringifyNode(sliceExpr.SliceStop)}"
                        )
                        : (
                            sliceExpr.SliceStep != null
                                ? $"::{StringifyNode(sliceExpr.SliceStep)}"
                                : $":"
                        )
                ),
            CallExpression callExpr => "call",
            BinaryExpression binExpr => $"{StringifyNode(binExpr.Left)} {binExpr.Operator} {StringifyNode(binExpr.Right)}",
            UnaryExpression unExpr => $"{unExpr.Operator}{StringifyNode(unExpr.Expression)}",
            Parameter par => par.Name,
            MemberExpression memExpr => $"{StringifyNode(memExpr.Target)}.{memExpr.Name}",
            _ => null
        };

        [System.Text.RegularExpressions.GeneratedRegex("[-_]+")]
        private static partial System.Text.RegularExpressions.Regex WhitespaceAndSeparatorRegex();
        [System.Text.RegularExpressions.GeneratedRegex(@"^\d+\s*")]
        private static partial System.Text.RegularExpressions.Regex RemoveNumericPrefixRegex();
        [System.Text.RegularExpressions.GeneratedRegex(@"[^\w]")]
        private static partial System.Text.RegularExpressions.Regex InvalidCharacterRegex();
    }
}