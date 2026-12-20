using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The specialization-matrix page (ARCHITECTURE 21.10): the generated view of the declared
// representation-by-algorithm matrices, their typed relations, their experiment cells and the
// legal combinations the model records as not yet configured.
public sealed class SpecializationMatrixPageTests
{
    [Fact]
    public void Render_ListsEveryMatrixItsTypedRelationsAndItsExperiments()
    {
        var content = SpecializationMatrixPage.Render().Replace("\r\n", "\n", StringComparison.Ordinal);

        foreach (var matrix in SpecializationMatrixDeclarations.Matrices)
        {
            Assert.Contains($"## {matrix.Title}", content, StringComparison.Ordinal);
        }

        Assert.Contains("Queue to Stack — alternative implementation", content, StringComparison.Ordinal);
        Assert.Contains("Trie to Radix trie — representation", content, StringComparison.Ordinal);
        Assert.Contains("Segment tree to Lazy segment tree — composition", content, StringComparison.Ordinal);
        Assert.Contains("`BinaryTreeRepresentationConfigurations.GraphTierOverGraphForm`", content, StringComparison.Ordinal);
        Assert.Contains("`OrderedSetConfigurations.UnbalancedTree`", content, StringComparison.Ordinal);
        Assert.Contains("`PrefixMapConfigurations.RadixTrie`", content, StringComparison.Ordinal);
        Assert.Contains("`PrefixAccumulationConfigurations.PrefixSums`", content, StringComparison.Ordinal);
        Assert.Contains("`RangeAddRangeQueryConfigurations.LazySegment`", content, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_ShowsTheUnconfiguredCellsAsNextExperiments()
    {
        var content = SpecializationMatrixPage.Render();

        Assert.Equal(3, content.Split("| not yet configured |", StringSplitOptions.None).Length - 1);
    }
}
