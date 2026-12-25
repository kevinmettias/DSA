using DSAExperimentation.Relations.Graphs.Acyclic.Circuits;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Tests.Architecture;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// No reading of a formula names another, and the formula names none of them.
public sealed class ReadingIndependenceTests
{
    private static readonly string[] Readings =
        [typeof(Evaluation<,>).Name.Split('`')[0], nameof(StackProgram), nameof(Differentiation), nameof(Pricing), nameof(HighLevelSynthesis)];

    [Fact]
    public void Readings_NameNeitherEachOtherNorAreNamedByTheFormula()
    {
        var declared = RepositoryCompilation.Framework.SyntaxTrees
            .Where(tree => Path.GetFileName(tree.FilePath) is { } file && file.EndsWith(".cs", StringComparison.Ordinal) && !file.EndsWith(".g.cs", StringComparison.Ordinal))
            .ToLookup(tree => Path.GetFileNameWithoutExtension(tree.FilePath));

        foreach (var file in Readings.Append(nameof(ArithmeticExpression)))
        {
            var words = Assert.Single(declared[file]).GetRoot().DescendantTokens().Select(token => token.ValueText).ToHashSet();
            Assert.Equal(Readings.Where(reading => reading == file), Readings.Where(words.Contains));
        }
    }
}
