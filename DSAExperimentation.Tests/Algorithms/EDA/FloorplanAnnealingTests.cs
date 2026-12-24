using DSAExperimentation.Algorithms.EDA;

namespace DSAExperimentation.Tests.Algorithms.EDA;

public sealed class FloorplanAnnealingTests
{
    // Every pair of orders of five blocks, 14,400 in all, gives the smallest area there is.
    [Fact]
    public void FiveBlocks_ReachTheSmallestArea()
    {
        var random = new Random(5);
        var orders = Orders([0, 1, 2, 3, 4]).ToArray();
        for (var round = 0; round < 6; round++)
        {
            double[] widths = [.. orders[0].Select(_ => (double)random.Next(1, 9))];
            double[] heights = [.. orders[0].Select(_ => (double)random.Next(1, 9))];
            var smallest = orders.Min(first => orders.Min(second => Area(widths, heights, first, second)));

            var found = FloorplanAnnealing.Search(widths, heights, 20_000, seed: (ulong)round);

            Assert.Equal(smallest, found.Area);
            Assert.Equal(found.Area, Area(widths, heights, found.First, found.Second));
        }
    }

    [Fact]
    public void OneBlock_IsItsOwnFloorplan() =>
        Assert.Equal(12.0, FloorplanAnnealing.Search([3.0], [4.0], 10, seed: 1).Area);

    private static double Area(double[] widths, double[] heights, int[] first, int[] second)
    {
        var (width, height) = SequencePair.Dimensions(widths, heights, first, second);
        return width * height;
    }

    private static IEnumerable<int[]> Orders(int[] blocks) => blocks.Length == 0
        ? [[]]
        : blocks.SelectMany(block => Orders([.. blocks.Where(other => other != block)]), (block, rest) => (int[])[block, .. rest]);
}
