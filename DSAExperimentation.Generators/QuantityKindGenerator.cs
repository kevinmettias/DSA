using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Generators;

// Adding metres to seconds is refused by the type of a quantity alone. That a mass times an acceleration is a force is a
// fact about those three kinds, and each fact gives four operators. The kinds state the facts as marks. This checks the
// units of every one, and writes the operators, so a formula is refused when its units do not come out.
/// <summary>Writes the units of the kinds of quantity, and the products and quotients that their marks state.</summary>
[Generator(LanguageNames.CSharp)]
public sealed class QuantityKindGenerator : IIncrementalGenerator
{
    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var marked = Marked(context, QuantityMarks.Base).Combine(Marked(context, QuantityMarks.Product))
            .Combine(Marked(context, QuantityMarks.Quotient).Combine(Marked(context, QuantityMarks.Reciprocal)));

        context.RegisterSourceOutput(marked, static (output, found) =>
            Write(output, [.. found.Left.Left, .. found.Left.Right, .. found.Right.Left, .. found.Right.Right]));
    }

    private static IncrementalValueProvider<ImmutableArray<INamedTypeSymbol>> Marked(IncrementalGeneratorInitializationContext context, string mark) =>
        context.SyntaxProvider.ForAttributeWithMetadataName(
            mark,
            static (node, _) => node is TypeDeclarationSyntax,
            static (attributed, _) => (INamedTypeSymbol)attributed.TargetSymbol).Collect();

    private static void Write(SourceProductionContext output, ImmutableArray<INamedTypeSymbol> marked)
    {
        var symbols = marked.Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default)
            .OrderBy(symbol => symbol.Locations[0].SourceTree?.FilePath, System.StringComparer.Ordinal)
            .ThenBy(symbol => symbol.Locations[0].SourceSpan.Start).ToList();
        var reader = new QuantityKindReader();
        var kinds = reader.Read(symbols);
        foreach (var problem in reader.Problems)
        {
            output.ReportDiagnostic(problem);
        }

        if (reader.Problems.Count > 0)
        {
            return;
        }

        foreach (var space in kinds.GroupBy(kind => kind.Symbol.ContainingNamespace.ToDisplayString()))
        {
            output.AddSource($"{space.Key}.QuantityRelations.g.cs", QuantityKindText.Of(space.Key, [.. space]));
        }
    }
}
