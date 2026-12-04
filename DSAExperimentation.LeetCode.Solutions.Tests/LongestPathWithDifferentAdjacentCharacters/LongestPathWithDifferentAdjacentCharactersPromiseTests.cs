using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.LongestPathWithDifferentAdjacentCharacters;

namespace DSAExperimentation.LeetCode.Solutions.Tests.LongestPathWithDifferentAdjacentCharacters;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class LongestPathWithDifferentAdjacentCharactersPromiseTests
{
    // Dataset case 5 (catalog index 7, after the two examples) breaks both halves: it has self-parent
    // entries and its labels are longer than its parent array. The other cases below keep the tree but
    // carry labels longer than parent, past "n == parent.length == s.length" (P2.8d).
    private static readonly int[] DroppedCaseIndexes =
    [
        5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 16, 17, 18, 19, 20, 23, 24, 25, 26, 28, 29, 30, 31, 32,
        34, 36, 37, 38, 40, 41, 42, 43, 44, 45, 46, 47, 48,
    ];

    // Two valid fixtures and one for each rule the promise checks, so each half stays pinned once
    // every catalog witness breaks both (dataset case 5 does). The second valid fixture keeps a
    // tree whose child ids are not all below their parents' ids, which the statement allows; the
    // other three pin the tree half's range, self-parent and cycle rules (P2.8e) and the length
    // half.
    public static TheoryData<int[], string, bool> Inputs =>
        new()
        {
            { [-1, 0, 0], "abc", true },
            { [-1, 2, 0], "abc", true },
            { [-1, 0, 2], "abc", false },
            { [-1, 2, 1], "abc", false },
            { [-1, 0, 3], "abc", false },
            { [-1, 0, 1], "abcd", false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenTheParentIsATreeOfTheLabelsLength(int[] parent, string labels, bool expected)
        => Assert.Equal(expected, LongestPathWithDifferentAdjacentCharactersPromise.IsKeptBy(parent, labels));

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
