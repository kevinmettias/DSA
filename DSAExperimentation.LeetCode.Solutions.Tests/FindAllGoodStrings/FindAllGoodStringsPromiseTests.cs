using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.FindAllGoodStrings;

namespace DSAExperimentation.LeetCode.Solutions.Tests.FindAllGoodStrings;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class FindAllGoodStringsPromiseTests
{
    // Case 14 has n 25 and bounds of 26 and 26; case 15 n 45 with 36 and 48; case 17 n 20 with 18 and 20;
    // case 18 n 35 with 32 and 44; case 22 n 15 with 16 and 26; case 23 n 30 with 31 and 52; case 24 n 50
    // with 40 and 40; and case 25 n 40 with 79 and 96. In each, a bound's length is not n.
    private static readonly int[] DroppedCaseIndexes = [14, 15, 17, 18, 22, 23, 24, 25];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheBoundsOfAnotherLength()
    {
        var cases = LeetCodeCatalog.Cases("find-all-good-strings");
        var outcomes = cases
            .Select((testCase, index) => (Index: index, Kept: FindAllGoodStringsPromise.IsKeptBy(
                testCase.Input<int>(0),
                new FindAllGoodStringsSolution.LowerBound(testCase.Input<string>(1)),
                new FindAllGoodStringsSolution.UpperBound(testCase.Input<string>(2)),
                new FindAllGoodStringsSolution.ForbiddenSubstring(testCase.Input<string>(3)))))
            .ToList();

        Assert.Equal(DroppedCaseIndexes, outcomes.Where(outcome => !outcome.Kept).Select(outcome => outcome.Index));
        Assert.Contains(outcomes, outcome => outcome.Kept);
    }
}
