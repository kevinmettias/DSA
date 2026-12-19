using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Experiments.Generators;

// The arm a benchmark class writes once over its configuration (ArmTemplateAttribute): a generic method of one type
// parameter taking the configuration as its one parameter, its body one expression - the family's consumer called with
// the configuration and the workload. A generated arm is that expression with the configuration's closed type in place
// of the type parameter and its factory's call in place of the parameter, substituted in the syntax, so the arm calls
// what the template calls with the concrete type, as a hand-written arm does. The template's other attributes, and the
// using directives of its file, go with it, so the arm's names resolve as the template's do.
internal sealed class ArmTemplate(IMethodSymbol symbol, MethodDeclarationSyntax method)
{
    private const string TemplateAttribute = "DSAExperimentation.Experiments.Declarations.ArmTemplateAttribute";
    private const string TemplateName = "ArmTemplate";
    private const string AttributeSuffix = "Attribute";

    /// <summary>Gets the template's name.</summary>
    public string Name { get; } = method.Identifier.Text;

    /// <summary>Gets whether the template is prepared: its configurations are built once in the generated preparation
    /// method and each arm reads the stored field instead of calling the factory.</summary>
    public bool Prepared { get; } = symbol.GetAttributes().Any(data =>
        data.AttributeClass?.ToDisplayString() == TemplateAttribute
        && data.NamedArguments.Any(named => named.Key == "Prepared" && named.Value.Value is true));

    /// <summary>Gets how many type parameters the template declares, the configuration's closed type filling the first
    /// when one is declared.</summary>
    public int TypeParameterCount => method.TypeParameterList?.Parameters.Count ?? 0;

    /// <summary>Gets how many type parameters the template declares beyond the configuration's own type.</summary>
    public int ExtraTypeParameterCount => System.Math.Max(0, TypeParameterCount - 1);

    /// <summary>Gets the using directives of the template's file.</summary>
    public string Usings { get; } = method.SyntaxTree.GetRoot() is CompilationUnitSyntax unit
        ? string.Concat(unit.Usings.Select(directive => directive.ToFullString()))
        : string.Empty;

    /// <summary>Gets the template's attribute lists other than its ArmTemplate mark, each on a line of its own.</summary>
    public string Attributes { get; } = string.Concat(method.AttributeLists
        .Where(list => !list.Attributes.Any(IsTemplateMark))
        .Select(list => $"    {list}\n"));

    /// <summary>The marked class's template of the given name, or its default template (the one named Arm when several
    /// exist), if it declares one of the shape a generated arm can be written from.</summary>
    public static ArmTemplate? Find(INamedTypeSymbol holder, string? name = null)
    {
        var candidates = holder.GetMembers().OfType<IMethodSymbol>()
            .Where(member => member.GetAttributes().Any(data => data.AttributeClass?.ToDisplayString() == TemplateAttribute))
            .Select(member => (Member: member, Syntax: member.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() as MethodDeclarationSyntax))
            .Where(candidate => candidate.Syntax is { ParameterList.Parameters.Count: 1, ExpressionBody: not null })
            .Select(candidate => (candidate.Member, Syntax: candidate.Syntax!))
            .ToList();

        if (name is not null)
        {
            var named = candidates.FirstOrDefault(candidate => candidate.Syntax.Identifier.Text == name);

            return named.Syntax is null ? null : new ArmTemplate(named.Member, named.Syntax);
        }

        if (candidates.Count == 1)
        {
            return new ArmTemplate(candidates[0].Member, candidates[0].Syntax);
        }

        var defaultTemplate = candidates.FirstOrDefault(candidate => candidate.Syntax.Identifier.Text == "Arm");

        return defaultTemplate.Syntax is null ? null : new ArmTemplate(defaultTemplate.Member, defaultTemplate.Syntax);
    }

    /// <summary>The arm's return type, the template's with the closed type and any extra type arguments in place.</summary>
    public string ReturnTypeFor(string closed, IReadOnlyList<ITypeSymbol>? extraArguments = null) =>
        Substituted(method.ReturnType, closed, extraArguments ?? [], null).ToString();

    /// <summary>The arm's body: the template's expression with the closed type, extra type arguments and factory call in place.</summary>
    public string BodyFor(string closed, string call, IReadOnlyList<ITypeSymbol>? extraArguments = null) =>
        method.ExpressionBody is { } body ? Substituted(body.Expression, closed, extraArguments ?? [], call).ToString() : string.Empty;

    private static bool IsTemplateMark(AttributeSyntax attribute)
    {
        var name = attribute.Name.ToString();

        return name.EndsWith(TemplateName, System.StringComparison.Ordinal)
            || name.EndsWith(TemplateName + AttributeSuffix, System.StringComparison.Ordinal);
    }

    private SyntaxNode Substituted(
        SyntaxNode node,
        string closed,
        IReadOnlyList<ITypeSymbol> extraArguments,
        string? call)
    {
        var typeParameters = method.TypeParameterList?.Parameters ?? [];
        var types = new Dictionary<string, TypeSyntax>();

        if (typeParameters.Count > 0)
        {
            types[typeParameters[0].Identifier.Text] = SyntaxFactory.ParseTypeName(closed);
        }

        for (var index = 1; index < typeParameters.Count && index - 1 < extraArguments.Count; index++)
        {
            types[typeParameters[index].Identifier.Text] = SyntaxFactory.ParseTypeName(
                extraArguments[index - 1].ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat));
        }

        return new Substitution(
            types,
            method.ParameterList.Parameters[0].Identifier.Text,
            call is null ? null : SyntaxFactory.ParseExpression(call)).Visit(node);
    }

    // Replaces the template's type parameters and parameter wherever they are named.
    private sealed class Substitution(
        IReadOnlyDictionary<string, TypeSyntax> typeParameters,
        string parameter,
        ExpressionSyntax? call) : CSharpSyntaxRewriter
    {
        public override SyntaxNode? VisitIdentifierName(IdentifierNameSyntax node)
        {
            if (typeParameters.TryGetValue(node.Identifier.Text, out var type))
            {
                return type.WithTriviaFrom(node);
            }

            return call is not null && node.Identifier.Text == parameter ? call.WithTriviaFrom(node) : node;
        }
    }
}
