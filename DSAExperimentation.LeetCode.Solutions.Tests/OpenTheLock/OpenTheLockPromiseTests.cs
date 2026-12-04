using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.OpenTheLock;

namespace DSAExperimentation.LeetCode.Solutions.Tests.OpenTheLock;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class OpenTheLockPromiseTests
{
    // Cases 35, 36, 51, 88, 97, 98 and 99 have targets "0123", "9999", "4567", "5678", "8888", "9090" and
    // "0000" in their deadends. In each, the target is in the list, which the statement rules out.
    // P2.8a's re-import kept the out-of-bounds dataset rows, so catalog positions shift.
    private static readonly int[] DroppedCaseIndexes = [37, 38, 53, 90, 99, 100, 101];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheDeadendsThatContainTheTarget()
    {
        var cases = LeetCodeCatalog.Cases("open-the-lock");
        var dropped = new List<int>();

        for (var index = 0; index < cases.Count; index++)
        {
            var deadends = cases[index].Input<string[]>(0);
            var target = cases[index].Input<string>(1);

            if (!OpenTheLockPromise.IsKeptBy(deadends, target))
            {
                dropped.Add(index);
            }
        }

        Assert.Equal(DroppedCaseIndexes, dropped);
        Assert.Contains(cases, testCase => OpenTheLockPromise.IsKeptBy(testCase.Input<string[]>(0), testCase.Input<string>(1)));
    }
}
