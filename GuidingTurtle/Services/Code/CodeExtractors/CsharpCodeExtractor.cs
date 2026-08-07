using GuidingTurtle.Models.Code;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GuidingTurtle.Services.Code.CodeExtractors
{
    /// <summary>
    /// Экстрактор кода для C#
    /// </summary>
    public class CSharpCodeExtractor : ICodeExtractor
    {
        /// <summary>
        /// Язык, который обрабатывает экстрактор
        /// </summary>
        public string Language => "C#";
    
        /// <summary>
        /// Кэш членов кода по их идентификаторам
        /// </summary>
        private readonly Dictionary<Guid, MemberDeclarationSyntax> _memberCacheById = [];
        /// <summary>
        /// Кэш идентификаторов членов кода
        /// </summary>
        private readonly Dictionary<MemberDeclarationSyntax, Guid> _ids = new(ReferenceEqualityComparer.Instance);

        /// <summary>
        /// Путь к файлу исходного кода (если применимо)
        /// </summary>
        public string? FilePath { get; }

        /// <summary>
        /// Инициализирует новый экземпляр <see cref="CSharpCodeExtractor"/>
        /// </summary>
        /// <param name="filePath">Путь к файлу исходного кода</param>
        public CSharpCodeExtractor(string filePath)
        {
            FilePath = filePath;
            var sourceCode = File.ReadAllText(filePath);
            CacheMembers(CSharpSyntaxTree.ParseText(sourceCode, path: filePath));
        }
        /// <summary>
        /// Инициализирует новый экземпляр <see cref="CSharpCodeExtractor"/>
        /// </summary>
        /// <param name="members">Члены синтаксического дерева для экстракции</param>
        /// <param name="fileName">Имя файла исходного кода</param>
        public CSharpCodeExtractor(IReadOnlyList<MemberDeclarationSyntax> members, string fileName)
        {
            FilePath = fileName;
            foreach (var member in members)
                _memberCacheById[GetOrCreateId(member)] = member;
        }
        /// <summary>
        /// Кэширует члены кода из синтаксического дерева
        /// </summary>
        private void CacheMembers(SyntaxTree syntaxTree)
        {
            var root = syntaxTree.GetRoot();
            List<MemberDeclarationSyntax> members = [];
            Queue<SyntaxNode> toVisit = new();
            toVisit.Enqueue(root);
            while (toVisit.Count > 0)
            {
                var node = toVisit.Dequeue();
                foreach (var child in node.ChildNodes())
                    if (child is NamespaceDeclarationSyntax
                        or FileScopedNamespaceDeclarationSyntax)
                        toVisit.Enqueue(child);
                    else if (child is MemberDeclarationSyntax member)
                        members.Add(member);
            }
            foreach (var member in members)
                _memberCacheById[GetOrCreateId(member)] = member;
        
        }
        /// <summary>
        /// Получает или создает стабильный идентификатор для члена кода
        /// </summary>
        /// <param name="member">Член кода</param>
        /// <returns>Уникальный идентификатор</returns>
        private Guid GetOrCreateId(MemberDeclarationSyntax member)
        {
            if (_ids.TryGetValue(member, out var existingId))
                return existingId;

            var id = Guid.NewGuid();
            _ids[member] = id;
            return id;
        }
        /// <summary>
        /// Извлекает элементы кода из синтаксического дерева
        /// </summary>
        /// <returns>Коллекция элементов кода</returns>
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
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Документация элемента кода или null, если документация отсутствует</returns>
        public CodeDocumentation? TryGetCodeItemDocumentation(Guid id)
        {
            if (!_memberCacheById.TryGetValue(id, out var member))
                return null;
            var trivia = member.GetLeadingTrivia();
            var xmlTrivia = trivia
                .Select(t => t.GetStructure())
                .OfType<DocumentationCommentTriviaSyntax>()
                .FirstOrDefault();

            if (xmlTrivia == null) return null;

            string? summary = null;
            string? remarks = null;
            var parameters = new Dictionary<string, string>();
            var typeParameters = new Dictionary<string, string>();
            string? returns = null;
            string? example = null;
        
            foreach (var xmlNode in xmlTrivia.Content)
                if (xmlNode is XmlElementSyntax element)
                {
                    var contentText = string.Concat(element.Content.Select(c => c.ToString())).Trim();

                    switch (element.StartTag.Name.LocalName.Text)
                    {
                        case "summary":
                            summary = ConvertXmlContent(contentText);
                            break;
                        case "remarks":
                            remarks = ConvertXmlContent(contentText);
                            break;
                        case "param":
                            var paramNameAttr = element.StartTag.Attributes
                                .OfType<XmlNameAttributeSyntax>()
                                .FirstOrDefault(a => a.Name.LocalName.Text == "name");
                            if (paramNameAttr != null)
                            {
                                var paramName = paramNameAttr.Identifier.Identifier.Text;
                                parameters[paramName] = ConvertXmlContent(contentText);
                            }
                            break;
                        case "typeparam":
                            var typeParamNameAttr = element.StartTag.Attributes
                                .OfType<XmlNameAttributeSyntax>()
                                .FirstOrDefault(a => a.Name.LocalName.Text == "name");
                            if (typeParamNameAttr != null)
                            {
                                var typeParamName = typeParamNameAttr.Identifier.Identifier.Text;
                                typeParameters[typeParamName] = ConvertXmlContent(contentText);
                            }
                            break;
                        case "returns":
                            returns = ConvertXmlContent(contentText);
                            break;
                        case "example":
                            example = ConvertXmlContent(contentText);
                            break;
                    }
                }
            return new CodeDocumentation
            {
                Summary = summary,
                Remarks = remarks,
                Parameters = parameters,
                TypeParameters = typeParameters,
                Returns = returns,
                Example = example
            };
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
            _memberCacheById.TryGetValue(id, out var member) ? member.ToFullString() : null;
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
                ? member.AttributeLists.SelectMany(al => al.Attributes).Select(a => a.ToString())
                : null;
        /// <summary>
        /// Получает сырую документацию элемента кода по его идентификатору
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Сырая документация элемента кода или null, если элемент не найден</returns>
        public string? GetRawDocumentation(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member) ? 
                string.Concat(
                    member.GetLeadingTrivia()
                        .Where(t => t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) || t.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                        .Select(t => t.ToFullString())
                ) 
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
        private string GetName(MemberDeclarationSyntax member) => member switch
        {
            ClassDeclarationSyntax cls => TypeName(cls),
            StructDeclarationSyntax str => TypeName(str),
            InterfaceDeclarationSyntax iface => TypeName(iface),
            EnumDeclarationSyntax en => en.Identifier.Text,
            MethodDeclarationSyntax method => method.Identifier.Text,
            PropertyDeclarationSyntax prop => prop.Identifier.Text,
            FieldDeclarationSyntax field => string.Join(", ", field.Declaration.Variables.Select(v => v.Identifier.Text)),
            EventDeclarationSyntax ev => ev.Identifier.Text,
            ConstructorDeclarationSyntax ctor => ctor.Identifier.Text,
            DestructorDeclarationSyntax dtor => dtor.Identifier.Text,
            OperatorDeclarationSyntax op => op.OperatorToken.Text,
            EnumMemberDeclarationSyntax enumMember => enumMember.Identifier.Text,
            _ => string.Empty
        };

        /// <summary>
        /// Получает значение возвращаемого элемента кода по его идентификатору
        /// </summary>
        /// <param name="id">Идентификатор элемента кода</param>
        /// <returns>Значение возвращаемого элемента кода или null, если элемент не найден или не имеет возвращаемого значения</returns>
        public string? GetReturnValue(Guid id) =>
            _memberCacheById.TryGetValue(id, out var member) ? member switch
            {
                EnumMemberDeclarationSyntax enumMember => enumMember.EqualsValue?.Value.ToString(),
                PropertyDeclarationSyntax prop => prop.Initializer?.Value.ToString(),
                FieldDeclarationSyntax field => string.Join(", ", field.Declaration.Variables.SelectMany(
                    v => v.Initializer != null ? [v.Initializer.Value.ToString()] : Array.Empty<string>())),
                _ => null
            } : null;

        private static string TypeName(TypeDeclarationSyntax type) {
            // {name}<{type parameters}>
            var typeParams = type.TypeParameterList != null
                ? "<" + string.Join(", ", type.TypeParameterList.Parameters.Select(p => p.Identifier.Text)) + ">"
                : string.Empty;
            return $"{type.Identifier.Text}{typeParams}";
        }

        /// <summary>
        /// Получает тип элемента кода
        /// </summary>
        /// <param name="member">Элемент синтаксического дерева, представляющий элемент кода</param>
        /// <returns>Тип элемента кода</returns>
        private static CodeItemType GetCodeItemType(MemberDeclarationSyntax member) => member switch
        {
            ClassDeclarationSyntax => CodeItemType.Class,
            StructDeclarationSyntax => CodeItemType.Struct,
            InterfaceDeclarationSyntax => CodeItemType.Interface,
            EnumDeclarationSyntax => CodeItemType.Enum,
            MethodDeclarationSyntax => CodeItemType.Method,
            PropertyDeclarationSyntax => CodeItemType.Property,
            FieldDeclarationSyntax => CodeItemType.Field,
            EventDeclarationSyntax => CodeItemType.Event,
            ConstructorDeclarationSyntax => CodeItemType.Constructor,
            DestructorDeclarationSyntax => CodeItemType.Destructor,
            OperatorDeclarationSyntax => CodeItemType.Operator,
            EnumMemberDeclarationSyntax => CodeItemType.EnumMember,
            _ => CodeItemType.Unknown
        };
        /// <summary>
        /// Получает namespace элемента кода
        /// </summary>
        /// <param name="member">Элемент синтаксического дерева, представляющий элемент кода</param>
        /// <returns>Namespace элемента кода</returns>
        private static string GetNamespace(MemberDeclarationSyntax member)
        {
            var namespaceDecl = member.Parent;
            while (namespaceDecl != null && namespaceDecl is not NamespaceDeclarationSyntax and not FileScopedNamespaceDeclarationSyntax)
            {
                namespaceDecl = namespaceDecl.Parent;
            }

            return namespaceDecl switch
            {
                NamespaceDeclarationSyntax ns => ns.Name.ToString(),
                FileScopedNamespaceDeclarationSyntax fns => fns.Name.ToString(),
                _ => string.Empty
            };
        }
        /// <summary>
        /// Получает сигнатуру элемента кода
        /// </summary>
        /// <param name="member">Элемент синтаксического дерева, представляющий элемент кода</param>
        /// <returns>Сигнатура элемента кода</returns>
        private static string GetSignature(MemberDeclarationSyntax member) => member switch
        {
            ClassDeclarationSyntax cls => GetTypeSignature(cls, "class"),
            StructDeclarationSyntax str => GetTypeSignature(str, "struct"),
            InterfaceDeclarationSyntax iface => GetTypeSignature(iface, "interface"),
            EnumDeclarationSyntax en => GetTypeSignature(en, "enum"),
            MethodDeclarationSyntax method => GetMethodSignature(method),
            PropertyDeclarationSyntax prop => GetPropertySignature(prop),
            FieldDeclarationSyntax field => GetFieldSignature(field),
            EventDeclarationSyntax ev => GetEventSignature(ev),
            ConstructorDeclarationSyntax ctor => GetConstructorSignature(ctor),
            DestructorDeclarationSyntax dtor => GetDestructorSignature(dtor),
            OperatorDeclarationSyntax op => GetOperatorSignature(op),
            EnumMemberDeclarationSyntax enumMember => GetEnumMemberSignature(enumMember),
            _ => member.ToString()
        };


        /// <summary>
        /// Получает сигнатуру класса
        /// </summary>
        /// <param name="type">Синтаксический узел, представляющий класс</param>
        /// <param name="typeKind">Тип элемента (class, struct и т.д.)</param>
        /// <returns>Сигнатура класса</returns>
        private static string GetTypeSignature(BaseTypeDeclarationSyntax type, string typeKind)
        {
            // Struct: {modifiers} class {name}<{type parameters}> : {base types}
            var modifiers = string.Join(" ", type.Modifiers.Select(m => m.Text));
            var baseTypes = type.BaseList != null
                ? " : " + string.Join(", ", type.BaseList.Types.Select(t => t.ToString()))
                : string.Empty;
            var typeParameters = (type is TypeDeclarationSyntax typeDecl && typeDecl.TypeParameterList != null)
                ? "<" + string.Join(", ", typeDecl.TypeParameterList.Parameters.Select(p => p.Identifier.Text)) + ">"
                : string.Empty;
            return $"{modifiers} {typeKind} {type.Identifier.Text}{typeParameters}{baseTypes}";
        }
        /// <summary>
        /// Получает сигнатуру метода
        /// </summary>
        /// <param name="method">Синтаксический узел, представляющий метод</param>
        /// <returns>Сигнатура метода</returns>
        private static string GetMethodSignature(MethodDeclarationSyntax method)
        {
            // Method: {modifiers} {return type} {name}({parameters})
            var modifiers = string.Join(" ", method.Modifiers.Select(m => m.Text));
            var returnType = method.ReturnType.ToString();
            var parameters = string.Join(", ", method.ParameterList.Parameters.Select(p => p.ToString()));
            return $"{modifiers} {returnType} {method.Identifier.Text}({parameters})";
        }
        /// <summary>
        /// Получает сигнатуру свойства
        /// </summary>
        /// <param name="prop">Синтаксический узел, представляющий свойство</param>
        /// <returns>Сигнатура свойства</returns>
        private static string GetPropertySignature(PropertyDeclarationSyntax prop)
        {
            // Property: {modifiers} {type} {name} {{ get;(if exists) set;(if exists) init;(if exists) }}
            var modifiers = string.Join(" ", prop.Modifiers.Select(m => m.Text));
            var type = prop.Type.ToString();
            var accessors = prop.AccessorList != null
                ? " { " + string.Join(" ", prop.AccessorList.Accessors.Select(a => a.Keyword.Text + ";")) + " }"
                : string.Empty;
            return $"{modifiers} {type} {prop.Identifier.Text}{accessors}";
        }
        /// <summary>
        /// Получает сигнатуру поля
        /// </summary>
        /// <param name="field">Синтаксический узел, представляющий поле</param>
        /// <returns>Сигнатура поля</returns>
        private static string GetFieldSignature(FieldDeclarationSyntax field)
        {
            // Field: {modifiers} {type} {variable declarations}
            var modifiers = string.Join(" ", field.Modifiers.Select(m => m.Text));
            var type = field.Declaration.Type.ToString();
            var variables = string.Join(", ", field.Declaration.Variables.Select(v => v.ToString()));
            return $"{modifiers} {type} {variables}";
        }
        /// <summary>
        /// Получает сигнатуру события
        /// </summary>
        /// <param name="ev">Синтаксический узел, представляющий событие</param>
        /// <returns>Сигнатура события</returns>
        private static string GetEventSignature(EventDeclarationSyntax ev)
        {
            // Event: {modifiers} event {type} {name}
            var modifiers = string.Join(" ", ev.Modifiers.Select(m => m.Text));
            var type = ev.Type.ToString();
            return $"{modifiers} event {type} {ev.Identifier.Text}";
        }
        /// <summary>
        /// Получает сигнатуру конструктора
        /// </summary>
        /// <param name="ctor">Синтаксический узел, представляющий конструктор</param>
        /// <returns>Сигнатура конструктора</returns>
        private static string GetConstructorSignature(ConstructorDeclarationSyntax ctor)
        {
            // Constructor: {modifiers} {name}({parameters})
            var modifiers = string.Join(" ", ctor.Modifiers.Select(m => m.Text));
            var parameters = string.Join(", ", ctor.ParameterList.Parameters.Select(p => p.ToString()));
            return $"{modifiers} {ctor.Identifier.Text}({parameters})";
        }
        /// <summary>
        /// Получает сигнатуру деструктора
        /// </summary>
        /// <param name="dtor">Синтаксический узел, представляющий деструктор</param>
        /// <returns>Сигнатура деструктора</returns>
        private static string GetDestructorSignature(DestructorDeclarationSyntax dtor)
        {
            // Destructor: {modifiers} ~{name}()
            var modifiers = string.Join(" ", dtor.Modifiers.Select(m => m.Text));
            return $"{modifiers} ~{dtor.Identifier.Text}()";
        }
        /// <summary>
        /// Получает сигнатуру оператора
        /// </summary>
        /// <param name="op">Синтаксический узел, представляющий оператор</param>
        /// <returns>Сигнатура оператора</returns>
        private static string GetOperatorSignature(OperatorDeclarationSyntax op)
        {
            // Operator: {modifiers} operator {return type} {operator token}({parameters})
            var modifiers = string.Join(" ", op.Modifiers.Select(m => m.Text));
            var returnType = op.ReturnType.ToString();
            var parameters = string.Join(", ", op.ParameterList.Parameters.Select(p => p.ToString()));
            return $"{modifiers} operator {returnType} {op.OperatorToken.Text}({parameters})";
        }
        /// <summary>
        /// Получает сигнатуру элемента перечисления
        /// </summary>
        /// <param name="enumMember">Синтаксический узел, представляющий элемент перечисления</param>
        /// <returns>Сигнатура элемента перечисления</returns>
        private static string GetEnumMemberSignature(EnumMemberDeclarationSyntax enumMember) => 
            enumMember.Identifier.Text;

        /// <summary>
        /// Получает модификаторы доступа элемента кода
        /// </summary>
        /// <param name="member">Синтаксический узел, представляющий элемент кода</param>
        /// <returns>Коллекция модификаторов доступа</returns>
        private static IEnumerable<string> GetAccessModifiers(MemberDeclarationSyntax member)
        {
            var modifiers = new List<string>();
            foreach (var mod in member.Modifiers)
                modifiers.Add(mod.Text);
        
            return modifiers;
        }

        /// <summary>
        /// Преобразует XML содержимое документации в текстовый формат
        /// Конвертирует see, seealso и другие теги в синтаксис экранированных ссылок([&lt;&gt;]) GuidingTurtle
        /// </summary>
        /// <param name="content">XML содержимое документации</param>
        /// <returns>Текстовое представление документации с экранированными тегами</returns>
        private static string ConvertXmlContent(string content) => content
            .Replace("<see cref=\"", "[<")
            .Replace("<seealso cref=\"", "[<")
            .Replace("\"/>", ">]")
            .Replace("<see>", "[<")
            .Replace("</see>", ">]")
            .Replace("<seealso>", "[<")
            .Replace("</seealso>", ">]")
            .Replace("<c>", "`")
            .Replace("</c>", "`")
            .Replace("<code>", "```")
            .Replace("</code>", "```");
        /// <summary>
        /// Получает базовые типы элемента кода
        /// </summary>
        /// <param name="member">Синтаксический узел, представляющий элемент кода</param>
        /// <returns>Коллекция базовых типов</returns>
        private static IEnumerable<string> GetBaseTypes(MemberDeclarationSyntax member)
        {
            if (member is TypeDeclarationSyntax typeDecl && typeDecl.BaseList != null)
                return typeDecl.BaseList.Types.Select(t => t.ToString());
            return [];
        }
        /// <summary>
        /// Получает местоположение элемента кода
        /// </summary>
        /// <param name="member">Синтаксический узел, представляющий элемент кода</param>
        /// <returns>Местоположение элемента кода</returns>
        private static CodeLocation? GetCodeLocation(MemberDeclarationSyntax member)
        {
            var syntaxTree = member.SyntaxTree;
            var span = member.Span;
            var lineSpan = syntaxTree.GetLineSpan(span);
            return new CodeLocation
            {
                FilePath = syntaxTree.FilePath ?? string.Empty,
                StartLine = lineSpan.StartLinePosition.Line + 1,
                StartColumn = lineSpan.StartLinePosition.Character + 1,
                EndLine = lineSpan.EndLinePosition.Line + 1,
                EndColumn = lineSpan.EndLinePosition.Character + 1
            };
        }
        /// <summary>
        /// Получает вложенный экстрактор кода для элемента
        /// </summary>
        /// <param name="member">Синтаксический узел, представляющий элемент кода</param>
        /// <returns>Вложенный экстрактор кода или null</returns>
        private ICodeExtractor? GetNestedExtractor(MemberDeclarationSyntax member) => member switch {
            TypeDeclarationSyntax typeDecl => new CSharpCodeExtractor(
                typeDecl.Members, 
                FilePath ?? string.Empty
            ),
            EnumDeclarationSyntax enumDecl => new CSharpCodeExtractor(
                enumDecl.Members, 
                FilePath ?? string.Empty
            ),
            _ => null
        };
    }
}
