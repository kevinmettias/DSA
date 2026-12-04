using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.LongestPathWithDifferentAdjacentCharacters;

namespace DSAExperimentation.LeetCode.Solutions.Tests.LongestPathWithDifferentAdjacentCharacters;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class LongestPathWithDifferentAdjacentCharactersPromiseTests
{
    // Dataset case 5 (catalog index 7, after the two examples) has self-parent entries, so its nodes
    // are unreachable from 0 - past "0 <= parent[i] < i". The length-breaking cases are P2.8's.
    private static readonly int[] DroppedCaseIndexes = [7];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheCasesPastTheTreeAndLengthConstraints()
    {
        var cases = LeetCodeCatalog.Cases("longest-path-with-different-adjacent-characters");
        var outcomes = cases
            .Select((testCase, index) => (Index: index, Kept: LongestPathWithDifferentAdjacentCharactersPromise.IsKeptBy(
                testCase.Input<int[]>(0), testCase.Input<string>(1))))
            .ToList();

        Assert.Equal(DroppedCaseIndexes, outcomes.Where(outcome => !outcome.Kept).Select(outcome => outcome.Index));
        Assert.Contains(outcomes, outcome => outcome.Kept);
    }
}
