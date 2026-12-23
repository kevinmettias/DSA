using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Tests.Architecture;

// The empirical register's scope, enforced here rather than in nomos because it is this repository's
// own policy: Domain/Science holds facts and witnesses — functional, stateless, and either closed-form
// or a witness of a structure this repository already describes — never a self-contained new algorithm
// or a stateful model. These tests enforce the mechanical necessary conditions; the judgment half of
// the criterion (does it teach something real, is it a *thin* witness) stays human. The portable half
// of the same design (N122, N124, N129-N133) lives in nomos.
//
// The two stay-cases, made mechanical: a Science file with NO loop is a closed-form fact; a Science
// file that references one of the repository's structure namespaces is a witness, and may compute
// itself — its loop is the application, not a new algorithm. A Science file that loops WITHOUT
// referencing those structures is a self-contained algorithm, which belongs in Algorithms/ or nowhere.
public sealed class ScienceRegisterTests
{
    private static readonly string[] RepoStructureNamespaces =
    [
        "DSAExperimentation.Domain.Mathematics",
        "DSAExperimentation.DataStructures",
        "DSAExperimentation.Algorithms",
        "DSAExperimentation.Mechanisms",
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

    private static bool ReferencesAStructure(string path) =>
        RepoStructureNamespaces.Any(ns =>
            RepositoryFiles.CodeOf(File.ReadAllText(path)).Contains(ns, StringComparison.Ordinal));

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
        var offences = new List<string>();

        foreach (var tree in ScienceTrees())
        {
            var file = RelativeTo(tree.FilePath);

            // A witness of the repository's structures may compute itself: its loop is the application,
            // not a new algorithm, so only a file that references no structure is judged for its loops.
            if (ReferencesAStructure(tree.FilePath))
            {
                continue;
            }

            foreach (var node in tree.GetRoot().DescendantNodes())
            {
                if (node is not (ForStatementSyntax or ForEachStatementSyntax
                    or WhileStatementSyntax or DoStatementSyntax))
                {
                    continue;
                }

                var line = node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                var kind = node switch
                {
                    ForStatementSyntax => "for",
                    ForEachStatementSyntax => "foreach",
                    WhileStatementSyntax => "while",
                    _ => "do",
                };
                offences.Add($"{file}:{line}: {kind} loop — a self-contained algorithm, not a fact or a witness of the repository's structures");
            }
        }

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }
}
