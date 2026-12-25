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
        Assert.Contains("Deque to Queue — restriction", content, StringComparison.Ordinal);
        Assert.Contains("Shown by a diamond, whose last vertex has two parents: Validated DAG takes it and Validated tree does not.", content, StringComparison.Ordinal);
        Assert.Contains("Trie to Radix trie — representation", content, StringComparison.Ordinal);
        Assert.Contains("Segment tree to Lazy segment tree — composition", content, StringComparison.Ordinal);
        Assert.Contains("`BinaryTreeRepresentationConfigurations.GraphTierOverGraphForm`", content, StringComparison.Ordinal);
        Assert.Contains("`OrderedSetConfigurations.UnbalancedTree`", content, StringComparison.Ordinal);
        Assert.Contains("`OrderedSetConfigurations.ComposedUnbalancedTree`", content, StringComparison.Ordinal);
        Assert.Contains("`PrefixMapConfigurations.RadixTrie`", content, StringComparison.Ordinal);
        Assert.Contains("`PrefixAccumulationConfigurations.PrefixSums`", content, StringComparison.Ordinal);
        Assert.Contains("`RangeAddRangeQueryConfigurations.LazySegment`", content, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_NamesTheSevenMatrixFamiliesAndKeepsNonRefinementRelationsTyped()
    {
        var content = SpecializationMatrixPage.Render().Replace("\r\n", "\n", StringComparison.Ordinal);
        var expectedHeadings = new[]
        {
            "Binary tree",
            "Sequences and endpoint facades",
            "Rooted trees, complete trees and binary heaps",
            "Search trees and balanced variants",
            "Labeled transition trees, tries, radix tries and suffix trees",
            "Hierarchical aggregation, segment trees and lazy segment trees",
            "Prefix accumulation, Fenwick trees and dedicated sum Fenwick trees",
        };
        var actualHeadings = content
            .Split('\n')
            .Where(line => line.StartsWith("## ", StringComparison.Ordinal))
            .Select(line => line[3..])
            .ToArray();

        Assert.Equal(expectedHeadings, actualHeadings);

        foreach (var matrix in SpecializationMatrixDeclarations.Matrices)
        {
            foreach (var relation in matrix.Relations)
            {
                var expectedKind = relation.Kind switch
                {
                    SpecializationRelationKind.Refinement => "refinement",
                    SpecializationRelationKind.Restriction => "restriction",
                    SpecializationRelationKind.Representation => "representation",
                    SpecializationRelationKind.Composition => "composition",
                    SpecializationRelationKind.Reduction => "reduction",
                    SpecializationRelationKind.AlternativeImplementation => "alternative implementation",
                    _ => throw new InvalidOperationException($"Unknown relation kind {relation.Kind}."),
                };

                Assert.Contains(
                    $"- {relation.From} to {relation.To} — {expectedKind}: {relation.Reason}",
                    content,
                    StringComparison.Ordinal);

                if (relation.Kind != SpecializationRelationKind.Refinement)
                {
                    Assert.DoesNotContain(
                        $"- {relation.From} to {relation.To} — refinement:",
                        content,
                        StringComparison.Ordinal);
                }
            }
        }
    }

    [Fact]
    public void Render_ShowsEveryCellAsConfigured()
    {
        var content = SpecializationMatrixPage.Render();

        Assert.DoesNotContain("| not yet configured |", content, StringComparison.Ordinal);
    }
}
