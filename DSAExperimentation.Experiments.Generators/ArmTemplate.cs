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
internal sealed class ArmTemplate(MethodDeclarationSyntax method)
{
    private const string TemplateAttribute = "DSAExperimentation.Experiments.Declarations.ArmTemplateAttribute";
    private const string TemplateName = "ArmTemplate";
    private const string AttributeSuffix = "Attribute";

    /// <summary>Gets the template's name.</summary>
    public string Name { get; } = method.Identifier.Text;

    /// <summary>Gets the using directives of the template's file.</summary>
    public string Usings { get; } = method.SyntaxTree.GetRoot() is CompilationUnitSyntax unit
        ? string.Concat(unit.Usings.Select(directive => directive.ToFullString()))
        : string.Empty;

    /// <summary>Gets the template's attribute lists other than its ArmTemplate mark, each on a line of its own.</summary>
    public string Attributes { get; } = string.Concat(method.AttributeLists
        .Where(list => !list.Attributes.Any(IsTemplateMark))
        .Select(list => $"    {list}\n"));

    /// <summary>The marked class's template, if it declares one of the shape a generated arm can be written from.</summary>
    public static ArmTemplate? Find(INamedTypeSymbol holder)
    {
        var marked = holder.GetMembers().OfType<IMethodSymbol>().FirstOrDefault(
            member => member.GetAttributes().Any(data => data.AttributeClass?.ToDisplayString() == TemplateAttribute));
        var syntax = marked?.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() as MethodDeclarationSyntax;

        return syntax is { TypeParameterList.Parameters.Count: 1, ParameterList.Parameters.Count: 1, ExpressionBody: not null }
            ? new ArmTemplate(syntax)
            : null;
    }

    /// <summary>The arm's return type, the template's with the closed type for its type parameter.</summary>
    public string ReturnTypeFor(string closed) => Substituted(method.ReturnType, closed, closed).ToString();

    /// <summary>The arm's body: the template's expression with the closed type and the factory's call in place.</summary>
    public string BodyFor(string closed, string call) =>
        method.ExpressionBody is { } body ? Substituted(body.Expression, closed, call).ToString() : string.Empty;

    private static bool IsTemplateMark(AttributeSyntax attribute)
    {
        var name = attribute.Name.ToString();

        return name.EndsWith(TemplateName, System.StringComparison.Ordinal)
            || name.EndsWith(TemplateName + AttributeSuffix, System.StringComparison.Ordinal);
    }

    private SyntaxNode Substituted(SyntaxNode node, string closed, string call) =>
        new Substitution(
            method.TypeParameterList?.Parameters[0].Identifier.Text ?? string.Empty,
            SyntaxFactory.ParseTypeName(closed),
            method.ParameterList.Parameters[0].Identifier.Text,
            SyntaxFactory.ParseExpression(call)).Visit(node);

    // Replaces the template's type parameter and parameter wherever they are named.
    private sealed class Substitution(string typeParameter, TypeSyntax closed, string parameter, ExpressionSyntax call) : CSharpSyntaxRewriter
    {
        public override SyntaxNode? VisitIdentifierName(IdentifierNameSyntax node)
        {
            if (node.Identifier.Text == typeParameter)
            {
                return closed.WithTriviaFrom(node);
            }

            return node.Identifier.Text == parameter ? call.WithTriviaFrom(node) : node;
        }
    }
}
