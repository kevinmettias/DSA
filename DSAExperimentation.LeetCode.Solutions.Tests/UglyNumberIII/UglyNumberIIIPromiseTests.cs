using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.UglyNumberIII;

namespace DSAExperimentation.LeetCode.Solutions.Tests.UglyNumberIII;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class UglyNumberIIIPromiseTests
{
    // Cases 3, 79 and 111 multiply to 10^27, case 31 to 999999797000013718999691363, case 57 to
    // 6000000000000000000, case 67 to 999999787000015038999647893, case 97 to
    // 999999997000000002000000000 and case 118 to 1000003000002000000. Each is past "1 <= a * b * c <=
    // 10^18".
    private static readonly int[] DroppedCaseIndexes = [3, 31, 57, 67, 79, 97, 111, 118];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheFactorTriplesPastTheProductBound()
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
