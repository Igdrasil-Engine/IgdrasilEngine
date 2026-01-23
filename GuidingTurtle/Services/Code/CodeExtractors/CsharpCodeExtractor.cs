using System.Text;
using System.Xml.Linq;
using GuidingTurtle.Models.Code;
using GuidingTurtle.Utils;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GuidingTurtle.Services.Code.CodeExtractors;

public class CsharpCodeExtractor : ICodeExtractor
{
    private readonly SyntaxTree _syntaxTree;
    private readonly SemanticModel? _semanticModel;
    private readonly Dictionary<string, MemberDeclarationSyntax> _memberCache = new();

    public string? FilePath { get; }

    public CsharpCodeExtractor(string filePath, SemanticModel? semanticModel = null)
    {
        FilePath = filePath;
        var sourceCode = File.ReadAllText(filePath);
        _syntaxTree = CSharpSyntaxTree.ParseText(sourceCode, path: filePath);
        _semanticModel = semanticModel;
        CacheMembers();
    }

    public CsharpCodeExtractor(string sourceCode, string fileName, SemanticModel? semanticModel = null)
    {
        FilePath = fileName;
        _syntaxTree = CSharpSyntaxTree.ParseText(sourceCode, path: fileName);
        _semanticModel = semanticModel;
        CacheMembers();
    }

    private void CacheMembers()
    {
        var root = _syntaxTree.GetRoot();
        var members = root.DescendantNodes()
            .OfType<MemberDeclarationSyntax>()
            .Where(m => m is TypeDeclarationSyntax or MethodDeclarationSyntax or PropertyDeclarationSyntax or FieldDeclarationSyntax or EventDeclarationSyntax);

        foreach (var member in members)
        {
            var name = GetMemberName(member);
            if (!string.IsNullOrEmpty(name))
            {
                _memberCache[name] = member;
            }
        }
    }

    public IEnumerable<CodeItem> ExtractCodeItems()
    {
        var root = _syntaxTree.GetRoot();
        var namespaceDecl = root.DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>().FirstOrDefault();
        var namespaceName = namespaceDecl?.Name.ToString() ?? string.Empty;

        var types = root.DescendantNodes().OfType<TypeDeclarationSyntax>();

        foreach (var type in types)
        {
            // Skip nested types - they'll be handled by parent's NestedExtractor
            if (type.Parent is TypeDeclarationSyntax)
                continue;

            var typeName = type.Identifier.Text;
            var fullName = string.IsNullOrEmpty(namespaceName) ? typeName : $"{namespaceName}.{typeName}";

            yield return new CodeItem
            {
                Name = typeName,
                Type = MapTypeDeclaration(type),
                Namespace = namespaceName,
                Signature = GetCodeItemSignature(fullName),
                AccessModifiers = GetAccessModifiers(fullName).ToList(),
                BaseTypes = GetBaseTypes(fullName).ToList(),
                Location = GetCodeLocation(fullName),
                NestedExtractor = new CsharpTypeExtractor(type, _semanticModel, FilePath ?? string.Empty)
            };
        }
    }

    public Summary? TryGetCodeItemSummary(string codeItemName)
    {
        var xmlDoc = GetRawDocumentation(codeItemName);
        if (string.IsNullOrEmpty(xmlDoc))
            return null;

        try
        {
            var doc = XDocument.Parse($"<root>{xmlDoc}</root>");
            var summary = doc.Root?.Element("summary")?.Value.Trim() ?? string.Empty;
            var parameters = doc.Root?.Elements("param")
                .ToDictionary(
                    p => p.Attribute("name")?.Value ?? string.Empty,
                    p => p.Value.Trim()
                ) ?? [];
            var typeParameters = doc.Root?.Elements("typeparam")
                .ToDictionary(
                    p => p.Attribute("name")?.Value ?? string.Empty,
                    p => p.Value.Trim()
                ) ?? [];
            var returns = doc.Root?.Element("returns")?.Value.Trim();

            return new Summary
            {
                Description = summary,
                Parameters = parameters,
                TypeParameters = typeParameters,
                Returns = returns
            };
        }
        catch
        {
            return new Summary { Description = xmlDoc };
        }
    }

    public string GetCodeItemSignature(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return string.Empty;

        var signature = member switch
        {
            TypeDeclarationSyntax type => BuildTypeSignature(type),
            MethodDeclarationSyntax method => BuildMethodSignature(method),
            PropertyDeclarationSyntax property => BuildPropertySignature(property),
            FieldDeclarationSyntax field => BuildFieldSignature(field),
            EventDeclarationSyntax @event => BuildEventSignature(@event),
            _ => string.Empty
        };

        return ScriBanEscaper.Escape(signature);
    }

    public string GetCodeItemDeclaration(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return string.Empty;

        return member.ToString();
    }

    public IEnumerable<string> GetAccessModifiers(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        return member.Modifiers.Select(m => m.Text);
    }

    public IEnumerable<string> GetBaseTypes(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        if (member is TypeDeclarationSyntax type && type.BaseList != null)
        {
            return type.BaseList.Types.Select(t => t.Type.ToString());
        }

        return [];
    }

    public IEnumerable<string> GetAttributes(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        return member.AttributeLists
            .SelectMany(al => al.Attributes)
            .Select(a => a.ToString());
    }

    public string? GetRawDocumentation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        var trivia = member.GetLeadingTrivia()
            .Where(t => t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
                       t.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia));

        var docComments = trivia
            .Select(t => t.GetStructure())
            .OfType<DocumentationCommentTriviaSyntax>()
            .SelectMany(d => d.Content.OfType<XmlElementSyntax>())
            .Select(x => x.ToString());

        return string.Join("\n", docComments);
    }

    public IEnumerable<CodeItem> GetNestedItems(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        if (member is TypeDeclarationSyntax type)
        {
            var extractor = new CsharpTypeExtractor(type, _semanticModel, FilePath ?? string.Empty);
            return extractor.ExtractCodeItems();
        }

        return [];
    }

    public CodeLocation? GetCodeLocation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        var location = member.GetLocation();
        var lineSpan = location.GetLineSpan();

        return new CodeLocation
        {
            FilePath = FilePath ?? string.Empty,
            StartLine = lineSpan.StartLinePosition.Line + 1,
            EndLine = lineSpan.EndLinePosition.Line + 1,
            StartColumn = lineSpan.StartLinePosition.Character,
            EndColumn = lineSpan.EndLinePosition.Character
        };
    }

    private string GetMemberName(MemberDeclarationSyntax member)
    {
        var namespaceDecl = member.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().FirstOrDefault();
        var namespaceName = namespaceDecl?.Name.ToString() ?? string.Empty;

        return member switch
        {
            TypeDeclarationSyntax type => string.IsNullOrEmpty(namespaceName) ? type.Identifier.Text : $"{namespaceName}.{type.Identifier.Text}",
            MethodDeclarationSyntax method => method.Identifier.Text,
            PropertyDeclarationSyntax property => property.Identifier.Text,
            FieldDeclarationSyntax field => string.Join(", ", field.Declaration.Variables.Select(v => v.Identifier.Text)),
            EventDeclarationSyntax @event => @event.Identifier.Text,
            _ => string.Empty
        };
    }

    private static CodeItemType MapTypeDeclaration(BaseTypeDeclarationSyntax type) => type switch
    {
        ClassDeclarationSyntax => CodeItemType.Class,
        InterfaceDeclarationSyntax => CodeItemType.Interface,
        StructDeclarationSyntax => CodeItemType.Struct,
        EnumDeclarationSyntax => CodeItemType.Enum,
        _ => CodeItemType.Class
    };

    private string BuildTypeSignature(TypeDeclarationSyntax type)
    {
        var sb = new StringBuilder();
        
        // Modifiers
        if (type.Modifiers.Any())
            sb.Append(string.Join(" ", type.Modifiers.Select(m => m.Text))).Append(' ');

        // Type keyword
        sb.Append(type.Keyword.Text).Append(' ');
        sb.Append(type.Identifier.Text);

        // Type parameters
        if (type.TypeParameterList != null)
            sb.Append(type.TypeParameterList);

        // Base types
        if (type.BaseList != null)
            sb.Append(" : ").Append(string.Join(", ", type.BaseList.Types.Select(t => t.Type)));

        // Constraints
        if (type.ConstraintClauses.Any())
        {
            foreach (var constraint in type.ConstraintClauses)
                sb.Append(" ").Append(constraint);
        }

        return sb.ToString();
    }

    private string BuildMethodSignature(MethodDeclarationSyntax method)
    {
        var sb = new StringBuilder();
        
        if (method.Modifiers.Any())
            sb.Append(string.Join(" ", method.Modifiers.Select(m => m.Text))).Append(' ');

        sb.Append(method.ReturnType).Append(' ');
        sb.Append(method.Identifier.Text);

        if (method.TypeParameterList != null)
            sb.Append(method.TypeParameterList);

        // Строим параметры без значений по умолчанию
        var parameters = method.ParameterList.Parameters
            .Select(p => $"{p.Type} {p.Identifier.Text}")
            .ToList();
        sb.Append('(').Append(string.Join(", ", parameters)).Append(')');

        if (method.ConstraintClauses.Any())
        {
            foreach (var constraint in method.ConstraintClauses)
                sb.Append(" ").Append(constraint);
        }

        return sb.ToString();
    }

    private string BuildPropertySignature(PropertyDeclarationSyntax property)
    {
        var sb = new StringBuilder();
        
        if (property.Modifiers.Any())
            sb.Append(string.Join(" ", property.Modifiers.Select(m => m.Text))).Append(' ');

        sb.Append(property.Type).Append(' ');
        sb.Append(property.Identifier.Text);
        sb.Append(" { ");

        if (property.AccessorList != null)
        {
            var accessors = property.AccessorList.Accessors.Select(a =>
            {
                var mods = a.Modifiers.Any() ? string.Join(" ", a.Modifiers.Select(m => m.Text)) + " " : "";
                return mods + a.Keyword.Text + ";";
            });
            sb.Append(string.Join(" ", accessors));
        }

        sb.Append(" }");
        return sb.ToString();
    }

    private string BuildFieldSignature(FieldDeclarationSyntax field)
    {
        var sb = new StringBuilder();
        
        if (field.Modifiers.Any())
            sb.Append(string.Join(" ", field.Modifiers.Select(m => m.Text))).Append(' ');

        sb.Append(field.Declaration);
        return sb.ToString();
    }

    private string BuildEventSignature(EventDeclarationSyntax @event)
    {
        var sb = new StringBuilder();
        
        if (@event.Modifiers.Any())
            sb.Append(string.Join(" ", @event.Modifiers.Select(m => m.Text))).Append(' ');

        sb.Append("event ");
        sb.Append(@event.Type).Append(' ');
        sb.Append(@event.Identifier.Text);
        return sb.ToString();
    }
}

/// <summary>
/// Экстрактор для членов типа (методы, свойства и т.д. внутри класса)
/// </summary>
internal class CsharpTypeExtractor : ICodeExtractor
{
    private readonly TypeDeclarationSyntax _typeDeclaration;
    private readonly SemanticModel? _semanticModel;
    private readonly Dictionary<string, MemberDeclarationSyntax> _memberCache = new();

    public string? FilePath { get; }

    public CsharpTypeExtractor(TypeDeclarationSyntax typeDeclaration, SemanticModel? semanticModel, string filePath)
    {
        _typeDeclaration = typeDeclaration;
        _semanticModel = semanticModel;
        FilePath = filePath;
        CacheMembers();
    }

    private void CacheMembers()
    {
        foreach (var member in _typeDeclaration.Members)
        {
            var name = GetMemberName(member);
            if (!string.IsNullOrEmpty(name))
            {
                _memberCache[name] = member;
            }
        }
    }

    public IEnumerable<CodeItem> ExtractCodeItems()
    {
        var parentNamespace = _typeDeclaration.Ancestors()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .FirstOrDefault()?.Name.ToString() ?? string.Empty;

        foreach (var member in _typeDeclaration.Members)
        {
            var itemType = MapMemberType(member);
            var name = GetMemberName(member);

            if (string.IsNullOrEmpty(name))
                continue;

            yield return new CodeItem
            {
                Name = name,
                Type = itemType,
                Namespace = parentNamespace,
                Signature = GetCodeItemSignature(name),
                AccessModifiers = GetAccessModifiers(name).ToList(),
                BaseTypes = GetBaseTypes(name).ToList(),
                Location = GetCodeLocation(name)
            };
        }
    }

    public Summary? TryGetCodeItemSummary(string codeItemName)
    {
        var xmlDoc = GetRawDocumentation(codeItemName);
        if (string.IsNullOrEmpty(xmlDoc))
            return null;

        try
        {
            var doc = XDocument.Parse($"<root>{xmlDoc}</root>");
            var summary = doc.Root?.Element("summary")?.Value.Trim() ?? string.Empty;
            var parameters = doc.Root?.Elements("param")
                .ToDictionary(
                    p => p.Attribute("name")?.Value ?? string.Empty,
                    p => p.Value.Trim()
                ) ?? new Dictionary<string, string>();
            var returns = doc.Root?.Element("returns")?.Value.Trim();

            return new Summary
            {
                Description = summary,
                Parameters = parameters,
                Returns = returns
            };
        }
        catch
        {
            return new Summary { Description = xmlDoc };
        }
    }

    public string GetCodeItemSignature(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return string.Empty;

        return member switch
        {
            MethodDeclarationSyntax method => BuildMethodSignature(method),
            PropertyDeclarationSyntax property => BuildPropertySignature(property),
            FieldDeclarationSyntax field => BuildFieldSignature(field),
            ConstructorDeclarationSyntax ctor => BuildConstructorSignature(ctor),
            _ => string.Empty
        };
    }

    public string GetCodeItemDeclaration(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return string.Empty;

        return member.ToString();
    }

    public IEnumerable<string> GetAccessModifiers(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        return member.Modifiers.Select(m => m.Text);
    }

    public IEnumerable<string> GetBaseTypes(string codeItemName) => [];

    public IEnumerable<string> GetAttributes(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        return member.AttributeLists
            .SelectMany(al => al.Attributes)
            .Select(a => a.ToString());
    }

    public string? GetRawDocumentation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        var trivia = member.GetLeadingTrivia()
            .Where(t => t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
                       t.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia));

        var docComments = trivia
            .Select(t => t.GetStructure())
            .OfType<DocumentationCommentTriviaSyntax>()
            .SelectMany(d => d.Content.OfType<XmlElementSyntax>())
            .Select(x => x.ToString());

        return string.Join("\n", docComments);
    }

    public IEnumerable<CodeItem> GetNestedItems(string codeItemName) => [];

    public CodeLocation? GetCodeLocation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        var location = member.GetLocation();
        var lineSpan = location.GetLineSpan();

        return new CodeLocation
        {
            FilePath = FilePath ?? string.Empty,
            StartLine = lineSpan.StartLinePosition.Line + 1,
            EndLine = lineSpan.EndLinePosition.Line + 1,
            StartColumn = lineSpan.StartLinePosition.Character,
            EndColumn = lineSpan.EndLinePosition.Character
        };
    }

    private string GetMemberName(MemberDeclarationSyntax member) => member switch
    {
        MethodDeclarationSyntax method => method.Identifier.Text,
        PropertyDeclarationSyntax property => property.Identifier.Text,
        FieldDeclarationSyntax field => string.Join(", ", field.Declaration.Variables.Select(v => v.Identifier.Text)),
        EventDeclarationSyntax @event => @event.Identifier.Text,
        ConstructorDeclarationSyntax ctor => ctor.Identifier.Text,
        _ => string.Empty
    };

    private static CodeItemType MapMemberType(MemberDeclarationSyntax member) => member switch
    {
        MethodDeclarationSyntax => CodeItemType.Method,
        PropertyDeclarationSyntax => CodeItemType.Property,
        FieldDeclarationSyntax => CodeItemType.Field,
        EventDeclarationSyntax => CodeItemType.Event,
        ConstructorDeclarationSyntax => CodeItemType.Constructor,
        _ => CodeItemType.Method
    };

    private string BuildMethodSignature(MethodDeclarationSyntax method)
    {
        var sb = new StringBuilder();
        
        if (method.Modifiers.Any())
            sb.Append(string.Join(" ", method.Modifiers.Select(m => m.Text))).Append(' ');

        sb.Append(method.ReturnType).Append(' ');
        sb.Append(method.Identifier.Text);

        if (method.TypeParameterList != null)
            sb.Append(method.TypeParameterList);

        // Строим параметры без значений по умолчанию
        var parameters = method.ParameterList.Parameters
            .Select(p => $"{p.Type} {p.Identifier.Text}")
            .ToList();
        sb.Append("(").Append(string.Join(", ", parameters)).Append(")");

        return sb.ToString();
    }

    private string BuildPropertySignature(PropertyDeclarationSyntax property)
    {
        var sb = new StringBuilder();
        
        if (property.Modifiers.Any())
            sb.Append(string.Join(" ", property.Modifiers.Select(m => m.Text))).Append(' ');

        sb.Append(property.Type).Append(' ');
        sb.Append(property.Identifier.Text);

        if (property.AccessorList != null)
        {
            sb.Append(" { ");
            var accessors = property.AccessorList.Accessors.Select(a =>
            {
                var mods = a.Modifiers.Any() ? string.Join(" ", a.Modifiers.Select(m => m.Text)) + " " : "";
                return mods + a.Keyword.Text + ";";
            });
            sb.Append(string.Join(" ", accessors));
            sb.Append(" }");
        }

        return sb.ToString();
    }

    private string BuildFieldSignature(FieldDeclarationSyntax field)
    {
        var sb = new StringBuilder();
        
        if (field.Modifiers.Any())
            sb.Append(string.Join(" ", field.Modifiers.Select(m => m.Text))).Append(' ');

        sb.Append(field.Declaration);
        return sb.ToString();
    }

    private string BuildConstructorSignature(ConstructorDeclarationSyntax ctor)
    {
        var sb = new StringBuilder();
        
        if (ctor.Modifiers.Any())
            sb.Append(string.Join(" ", ctor.Modifiers.Select(m => m.Text))).Append(' ');

        sb.Append(ctor.Identifier.Text);
        sb.Append(ctor.ParameterList);

        return sb.ToString();
    }
}