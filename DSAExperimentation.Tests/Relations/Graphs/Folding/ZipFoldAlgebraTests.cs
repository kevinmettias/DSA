using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Folding;

public sealed partial class ZipFoldAlgebraTests
{
    private static readonly TestNode Node = new("A");

    private static (int A, int B) Combine(ReadOnlySpan<(int A, int B)> children) =>
        default(ZipFoldAlgebra<TestNode, int, int, SizeAlgebra<TestNode>, HeightAlgebra<TestNode>>).Combine(Node, children);

    [Fact]
    public void Empty_PairsTheTwoAlgebrasOwnEmptyValues() =>
        Assert.Equal(
            (default(SizeAlgebra<TestNode>).Empty, default(HeightAlgebra<TestNode>).Empty),
            default(ZipFoldAlgebra<TestNode, int, int, SizeAlgebra<TestNode>, HeightAlgebra<TestNode>>).Empty);

    [Fact]
    public void Combine_Leaf_RunsBothAlgebrasIndependently() => Assert.Equal((1, 1), Combine([]));

    [Fact]
    public void Combine_SplitsTheChildPairsBackIntoTwoIndependentLists()
    {
        // Size sums (1+2+3), height maxes (1+max(2,3)) - proving neither algebra
        // sees the other's results.
        Assert.Equal((6, 4), Combine([(2, 2), (3, 3)]));
    }

    [Fact]
    public void Combine_MatchesRunningEachAlgebraSeparately()
    {
        var children = new (int, int)[] { (4, 2), (2, 3) };

        var zipped = Combine(children);

        var expectedSize = default(SizeAlgebra<TestNode>).Combine(Node, [4, 2]);
        var expectedHeight = default(HeightAlgebra<TestNode>).Combine(Node, [2, 3]);

        Assert.Equal(expectedSize, zipped.A);
        Assert.Equal(expectedHeight, zipped.B);
    }

    // The unzip buffers are pooled, so a buffer handed back after a wide node is the one a narrower
    // node gets next: each Combine must see exactly its own children, never a previous node's tail.
    [Fact]
    public void Combine_NarrowAfterWide_SeesOnlyItsOwnChildren()
    {
        _ = Combine([(5, 5), (7, 7), (9, 9)]);

        Assert.Equal((3, 3), Combine([(2, 2)]));
    }

    // The old shape allocated two arrays per Combine (about 72 bytes for two int children here), so
    // ten thousand calls cost hundreds of kilobytes; renting from the pool costs nothing once warm.
    [Fact]
    public void Combine_Repeated_AllocatesNothingOnceWarm()
    {
        (int, int)[] children = [(2, 2), (3, 3)];
        _ = Combine(children);

        // The least of three warmed batches: the best observed steady state, not a proof of none (ARCHITECTURE
        // 21.5). An allocation in every run fails it; one that recurs only now and then can hide in the least
        // batch. Batching absorbs one-off noise seen in the parallel suite, plausibly a tiered-JIT recompilation.
        var least = long.MaxValue;

        for (var batch = 0; batch < MeasuredBatches; batch++)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();

            for (var call = 0; call < RepeatedCalls; call++)
            {
                _ = Combine(children);
            }

            least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
        }

        Assert.True(least < AllocationAllowanceBytes);
    }

    private const int RepeatedCalls = 10_000;
    private const int AllocationAllowanceBytes = 1024;
    private const int MeasuredBatches = 3;
}
