using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// ARCHITECTURE 21.4, 21.10: binary arity is a mathematical refinement of a rooted tree, while the
// representation of its two slots is a separate decision; maximum path sum is a pure product fold.
public sealed class BinaryTreeFoldSemanticsTests
{
    [Fact]
    public void ConceptDocument_StatesRefinementAndPureProductFold()
    {
        var path = Path.Combine(
            TestRepository.Root(),
            "DSAExperimentation.Learning",
            "Concepts",
            "BinaryTreeFold.md");
        var text = File.ReadAllText(path);

        Assert.Contains("mathematical refinement", text, StringComparison.Ordinal);
        Assert.Contains("not merely a representation choice", text, StringComparison.Ordinal);
        Assert.Contains("BestDownwardGain", text, StringComparison.Ordinal);
        Assert.Contains("BestPathAnywhere", text, StringComparison.Ordinal);
        Assert.Contains("DownwardGain =", text, StringComparison.Ordinal);
        Assert.Contains("pure product fold", text, StringComparison.Ordinal);
        Assert.DoesNotContain("requires external mutable state", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Relations_RecordBinaryArityAsRefinementAndMaxPathSumAsProductFold()
    {
        var maxPathSum = ProblemSpecializations.All
            .Single(entry => entry.Solution.Name == "BinaryTreeMaximumPathSumSolution")
            .Solution;

        Assert.Contains(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.Refines
                && relationship.From.Type == typeof(BinaryTreeFold)
                && relationship.To.Type == typeof(TreeFold));

        Assert.Contains(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.ReducesTo
                && relationship.From.Kind == RelationshipEndKind.Strategy
                && relationship.From.Type == maxPathSum
                && relationship.From.Member == "MaxPathSumByProductFold"
                && relationship.To.Type == typeof(BinaryTreeFold)
                && relationship.Variation == BinaryTreeFold.BentPathExtremum);
    }
}
