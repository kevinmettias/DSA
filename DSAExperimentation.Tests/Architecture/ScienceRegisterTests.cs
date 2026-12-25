using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Tests.Architecture;

// The empirical register's scope, enforced here rather than in nomos because it is this repository's
// own policy: Domain/Science holds facts and witnesses — functional, stateless, and either closed-form
// or a witness of a structure this repository already describes — never a self-contained new algorithm
// or a stateful model. These tests enforce the mechanical necessary conditions; the judgment half of
// the criterion (does it teach something real, is it a *thin* witness) stays human. The portable half
// of the same design (N122, N124, N129-N133) lives in nomos.
//
// The two stay-cases, made mechanical, member by member: a member with NO loop is a closed-form fact; a
// member that names a type or member of the repository's structure namespaces is a witness, and may compute
// itself — its loop is the application, not a new algorithm. A member that loops WITHOUT naming one is a
// self-contained algorithm, which belongs in Algorithms/ or nowhere, whatever the rest of its file uses.
public sealed class ScienceRegisterTests
{
    // Every family but Domain, of which only the mathematics describes structures.
    private static readonly string[] RepoStructureNamespaces =
    [
        "DSAExperimentation.Domain.Mathematics",
        .. RepositoryTiers.Families.Where(family => family != "Domain").Select(RepositoryTiers.NamespaceOfFamily),
    ];

    private static IEnumerable<SyntaxTree> ScienceTrees()
    {
        var framework = Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject);

        return RepositoryCompilation.Framework.SyntaxTrees
            .Where(tree => Path.GetRelativePath(framework, tree.FilePath)
                .Replace(Path.DirectorySeparatorChar, '/')
                .StartsWith("Domain/Science/", StringComparison.Ordinal));
    }

    private static string RelativeTo(string path)
    {
        var framework = Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject);
        return Path.GetRelativePath(framework, path).Replace(Path.DirectorySeparatorChar, '/');
    }

    private static bool IsLoop(SyntaxNode node) =>
        node is ForStatementSyntax or CommonForEachStatementSyntax or WhileStatementSyntax or DoStatementSyntax;

    // Whether anything the member's signature or body names binds to a symbol of a structure namespace.
    private static bool NamesAStructure(MemberDeclarationSyntax member, SemanticModel model) =>
        member.DescendantNodes().OfType<SimpleNameSyntax>()
            .Select(name => model.GetSymbolInfo(name).Symbol)
            .Any(symbol => symbol is not null and not INamespaceSymbol && IsInAStructureNamespace(symbol));

    private static bool IsInAStructureNamespace(ISymbol symbol)
    {
        var space = symbol.ContainingNamespace?.ToDisplayString() ?? string.Empty;

        return RepoStructureNamespaces.Any(structure =>
            space.Equals(structure, StringComparison.Ordinal) || space.StartsWith(structure + ".", StringComparison.Ordinal));
    }

    // The members that hold a loop of their own and name no structure, each once.
    private static IEnumerable<MemberDeclarationSyntax> SelfContainedAlgorithms(SyntaxTree tree, SemanticModel model) =>
        tree.GetRoot().DescendantNodes()
            .Where(IsLoop)
            .Select(loop => loop.Ancestors().OfType<MemberDeclarationSyntax>().First())
            .Distinct()
            .Where(member => !NamesAStructure(member, model));

    private static string NameOf(MemberDeclarationSyntax member) => member switch
    {
        MethodDeclarationSyntax method => method.Identifier.Text,
        PropertyDeclarationSyntax property => property.Identifier.Text,
        ConstructorDeclarationSyntax constructor => constructor.Identifier.Text,
        _ => member.Kind().ToString(),
    };

    [Fact]
    public void ScienceRegister_HoldsNoMutableState()
    {
        var offences = new List<string>();

        foreach (var tree in ScienceTrees())
        {
            var root = tree.GetRoot();
            var file = RelativeTo(tree.FilePath);

            foreach (var field in root.DescendantNodes().OfType<FieldDeclarationSyntax>())
            {
                var modifiers = field.Modifiers.Select(modifier => modifier.Text).ToHashSet();
                if (!modifiers.Contains("const") && !modifiers.Contains("readonly"))
                {
                    offences.Add($"{file}: mutable field '{field.Declaration.Variables.First().Identifier}'");
                }
            }

            foreach (var property in root.DescendantNodes().OfType<PropertyDeclarationSyntax>())
            {
                if (property.AccessorList?.Accessors.Any(accessor => accessor.Keyword.Text == "set") == true)
                {
                    offences.Add($"{file}: mutable property '{property.Identifier}'");
                }
            }
        }

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }

    [Fact]
    public void ScienceRegister_ComputesNoAlgorithm()
    {
        var offences =
            from tree in ScienceTrees()
            from member in SelfContainedAlgorithms(tree, RepositoryCompilation.Framework.GetSemanticModel(tree))
            let line = member.GetLocation().GetLineSpan().StartLinePosition.Line + 1
            select $"{RelativeTo(tree.FilePath)}:{line}: {NameOf(member)} loops and names no structure of the repository — a self-contained algorithm, not a fact or a witness";

        Assert.True(!offences.Any(), string.Join(Environment.NewLine, offences));
    }

    // The rule judges a member by what it names itself: neither a neighbour's structure nor a using covers it.
    [Fact]
    public void SelfContainedAlgorithms_JudgesEachMemberByItsOwnNames()
    {
        var probe = CSharpSyntaxTree.ParseText(
            """
            using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

            namespace DSAExperimentation.Domain.Science.Probe;

            public static class ScienceProbe
            {
                public static int Fact(int value) => value * value;

                public static int Witness(int[] values)
                {
                    var stack = new DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>();
                    foreach (var value in values)
                    {
                        stack.Push(value);
                    }

                    return stack.Count;
                }

                public static int Algorithm(int[] values)
                {
                    var total = 0;
                    for (var index = 0; index < values.Length; index++)
                    {
                        total += values[index];
                    }

                    return total;
                }

                public static int Pairs((int Left, int Right)[] pairs)
                {
                    var total = 0;
                    foreach (var (left, right) in pairs)
                    {
                        total += left * right;
                    }

                    return total;
                }
            }
            """,
            (CSharpParseOptions)RepositoryCompilation.Framework.SyntaxTrees.First().Options);
        var model = RepositoryCompilation.Framework.AddSyntaxTrees(probe).GetSemanticModel(probe);

        Assert.Equal(["Algorithm", "Pairs"], SelfContainedAlgorithms(probe, model).Select(NameOf));
    }
}
