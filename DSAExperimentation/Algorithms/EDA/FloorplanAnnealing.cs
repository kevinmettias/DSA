using DSAExperimentation.Algorithms.Search.LocalSearch;

namespace DSAExperimentation.Algorithms.EDA;

// Every pair of orders of the blocks is a floorplan without overlaps, and some pair is a smallest one, so the search is
// over pairs of orders. A step swaps two blocks in the first order or in both, which leads from any pair to any other.
/// <summary>A small floorplan for hard blocks, by annealing over sequence pairs.</summary>
public static class FloorplanAnnealing
{
    /// <summary>Looks for a sequence pair whose floorplan has a small area.</summary>
    /// <param name="widths">The block widths.</param>
    /// <param name="heights">The block heights.</param>
    /// <param name="steps">The number of steps.</param>
    /// <param name="seed">The seed of the random choices.</param>
    /// <returns>The two orders and the area of their floorplan.</returns>
    public static (int[] First, int[] Second, double Area) Search(
        IReadOnlyList<double> widths, IReadOnlyList<double> heights, int steps, ulong seed)
    {
        ArgumentNullException.ThrowIfNull(widths);
        ArgumentNullException.ThrowIfNull(heights);
        var count = widths.Count;
        ArgumentOutOfRangeException.ThrowIfZero(count, nameof(widths));
        int[] order = [.. Enumerable.Range(0, count)];
        var start = (First: order, Second: order);
        var hot = widths.Sum() * heights.Sum() / count;

        // From about the area of all the blocks down to a thousandth of it.
        var (pair, area) = SimulatedAnnealing.Minimize(
            start, Swapped, Area, step => hot * Math.Pow(1e-3, (double)step / steps), steps, seed);
        return (pair.First, pair.Second, area);

        double Area((int[] First, int[] Second) orders)
        {
            var (width, height) = SequencePair.Dimensions(widths, heights, orders.First, orders.Second);
            return width * height;
        }

        (int[] First, int[] Second) Swapped((int[] First, int[] Second) orders, Func<int, int> below)
        {
            var (one, other) = (below(count), below(count));
            var first = Swap(orders.First, one, other);
            return (first, below(2) == 0 ? orders.Second : Swap(orders.Second, orders.First[one], orders.First[other], byBlock: true));
        }
    }

    private static int[] Swap(int[] order, int one, int other, bool byBlock = false)
    {
        var (first, second) = byBlock ? (Array.IndexOf(order, one), Array.IndexOf(order, other)) : (one, other);
        var swapped = (int[])order.Clone();
        (swapped[first], swapped[second]) = (swapped[second], swapped[first]);
        return swapped;
    }
}
