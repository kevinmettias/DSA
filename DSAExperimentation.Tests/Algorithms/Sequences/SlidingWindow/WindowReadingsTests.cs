using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Algorithms.Sequences.SlidingWindow;

// LC 239's example answered alike by four windows under maximum, the same reading giving window sums over two stacks
// under addition, and a sequence shorter than the window giving no window.
public sealed partial class WindowReadingsTests
{
    private const int Width = 3;

    private static readonly int[] Values = [1, 3, -1, -3, 5, 3, 6, 7];
    private static readonly int[] Maxima = [3, 3, 5, 5, 6, 7];
    private static readonly int[] Sums = [3, -1, 1, 5, 14, 16];

    [Fact]
    public void AggregatesOf_TheExampleUnderMaximum_IsEachWindowsMaximum() => Assert.All(MaximaUnderEveryArm(), maxima => Assert.Equal(Maxima, maxima));

    [Fact]
    public void AggregatesOf_TwoStacksUnderAddition_IsEachWindowsSum() =>
        Assert.Equal(Sums, WindowReadings.AggregatesOf<TwoStackWindow<int, Addition<int>>, int>(new(), Values, Width));

    [Fact]
    public void AggregatesOf_FewerKeysThanTheWidth_IsNoWindow() =>
        Assert.Empty(WindowReadings.AggregatesOf<ScanWindow<int, Maximum<int>>, int>(new(), Values[..2], Width));

    private static int[][] MaximaUnderEveryArm() =>
    [
        WindowReadings.AggregatesOf<MonotonicDeque<int, MaxWindowOrder<int>>, int>(new(), Values, Width),
        WindowReadings.AggregatesOf<TwoStackWindow<int, Maximum<int>>, int>(new(), Values, Width),
        WindowReadings.AggregatesOf<HeapWindow<int, MaxHeapOrder<int>>, int>(new(), Values, Width),
        WindowReadings.AggregatesOf<ScanWindow<int, Maximum<int>>, int>(new(), Values, Width),
    ];
}
