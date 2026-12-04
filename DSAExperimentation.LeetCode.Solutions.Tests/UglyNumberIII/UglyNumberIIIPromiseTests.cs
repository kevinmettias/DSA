using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.UglyNumberIII;

namespace DSAExperimentation.LeetCode.Solutions.Tests.UglyNumberIII;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class UglyNumberIIIPromiseTests
{
    // Cases 3, 79 and 111 multiply to 10^27, case 31 to 999999797000013718999691363, case 57 to
    // 6000000000000000000, case 67 to 999999787000015038999647893, case 97 to
    // 999999997000000002000000000 and case 118 to 1000003000002000000. Each is past "1 <= a * b * c <=
    // 10^18". Cases 12 and 124 keep the product bound but break "It is guaranteed that the result will
    // be in range [1, 2 * 10^9]": their ranks are reached at 2,207,652,973 (rank 100,000,000 over 41,
    // 89 and 97) and 4,125,000,000 (rank 1,000,000,000 over 10, 11 and 12).
    // P2.8a's re-import kept the out-of-bounds dataset rows, so catalog positions after the first few shifts.
    private static readonly int[] DroppedCaseIndexes = [3, 12, 31, 47, 58, 68, 80, 81, 99, 113, 120, 126];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheCasesPastTheProductOrResultBounds()
    {
        var cases = LeetCodeCatalog.Cases("ugly-number-iii");
        var outcomes = cases
            .Select((testCase, index) => (Index: index, Kept: UglyNumberIIIPromise.IsKeptBy(
                testCase.Input<int>(0), testCase.Input<int>(1), testCase.Input<int>(2), testCase.Input<int>(3))))
            .ToList();

        Assert.Equal(DroppedCaseIndexes, outcomes.Where(outcome => !outcome.Kept).Select(outcome => outcome.Index));
        Assert.Contains(outcomes, outcome => outcome.Kept);
    }
}
