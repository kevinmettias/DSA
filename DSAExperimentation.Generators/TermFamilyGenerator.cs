using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Generators;

// A family of terms is an abstract record and its sealed cases. Each case is declared once, and everything that follows
// from the declaration alone is written here: the parts in order, the same node with other parts, the name a node stands
// for or binds, and one fold with a method for each case. The cases are looked for in the whole assembly, and one that
// cannot be read is an error of the build, so a fold never meets a node it does not know.
/// <summary>Writes the parts, the names and the folds of each family marked TermFamily.</summary>
[Generator(LanguageNames.CSharp)]
public sealed class TermFamilyGenerator : IIncrementalGenerator
{
    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var marked = context.SyntaxProvider.ForAttributeWithMetadataName(
            TermFamilyMarks.Family,
            static (node, _) => node is TypeDeclarationSyntax,
            static (attributed, _) => (INamedTypeSymbol)attributed.TargetSymbol).Collect();

        context.RegisterSourceOutput(marked.Combine(context.CompilationProvider), static (output, found) =>
            Write(output, found.Left, found.Right.Assembly));
    }

    private static void Write(SourceProductionContext output, ImmutableArray<INamedTypeSymbol> families, IAssemblySymbol assembly)
    {
        if (families.IsEmpty)
        {
            return;
        }

        var cases = CasesOf(families, assembly, output.CancellationToken);
        foreach (var family in families)
        {
            var reader = new TermFamilyReader(family);
            var read = reader.Read(cases[family]);
            foreach (var problem in reader.Problems)
            {
                output.ReportDiagnostic(problem);
            }

            if (reader.Problems.Count == 0)
            {
                output.AddSource($"{family.ToDisplayString().Replace('<', '_').Replace('>', '_')}.g.cs", TermFamilyText.Of(read));
            }
        }
    }

    // Every type that can be a node, with the family it belongs to, in the order of the source: first by file, then by place.
    private static Dictionary<INamedTypeSymbol, List<INamedTypeSymbol>> CasesOf(
        ImmutableArray<INamedTypeSymbol> families, IAssemblySymbol assembly, CancellationToken cancelled)
    {
        var cases = new Dictionary<INamedTypeSymbol, List<INamedTypeSymbol>>(SymbolEqualityComparer.Default);
        foreach (var family in families)
        {
            cases[family] = [];
        }

        var pending = new Stack<INamespaceOrTypeSymbol>([assembly.GlobalNamespace]);
        while (pending.Count > 0)
        {
            cancelled.ThrowIfCancellationRequested();
            foreach (var member in pending.Pop().GetMembers().OfType<INamespaceOrTypeSymbol>())
            {
                pending.Push(member);
                if (member is not INamedTypeSymbol { TypeKind: TypeKind.Class, IsAbstract: false } type)
                {
                    continue;
                }

                for (var ancestor = type.BaseType; ancestor is not null; ancestor = ancestor.BaseType)
                {
                    if (cases.TryGetValue(ancestor.OriginalDefinition, out var own))
                    {
                        own.Add(type);
                    }
                }
            }
        }

        foreach (var family in families)
        {
            cases[family] = [.. cases[family]
                .OrderBy(type => type.Locations[0].SourceTree?.FilePath, System.StringComparer.Ordinal)
                .ThenBy(type => type.Locations[0].SourceSpan.Start)];
        }

        return cases;
    }
}
