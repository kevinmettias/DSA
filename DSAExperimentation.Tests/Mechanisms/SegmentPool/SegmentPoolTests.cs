using DSAExperimentation.Mechanisms.Allocation;
using DSAExperimentation.Mechanisms.SegmentPool;

namespace DSAExperimentation.Tests.Mechanisms.SegmentPool;

// The pool's law under either fit rule: rented segments never overlap. Each rented span is stamped with
// its own id, and after every random rent and return every live segment must still hold only its stamp
// - an overlap would let one renter's writes show through another's span - while the free count stays
// the capacity less the live lengths.
public sealed class SegmentPoolTests
{
    private const int Capacity = 64;
    private const int Operations = 4000;
    private const int MaxLength = 9;
    private const int Seed = 2026;

    [Fact]
    public void FirstFit_UnderRandomRentsAndReturns_KeepsSegmentsDisjoint()
        => AssertDisjoint(new SegmentPool<int, FirstFitContiguousAllocator>(new int[Capacity], new FirstFitContiguousAllocator(Capacity)));

    [Fact]
    public void BestFit_UnderRandomRentsAndReturns_KeepsSegmentsDisjoint()
        => AssertDisjoint(new SegmentPool<int, BestFitContiguousAllocator>(new int[Capacity], new BestFitContiguousAllocator(Capacity)));

    [Fact]
    public void Return_AStaleOrInventedSegment_IsRefused()
    {
        var pool = new SegmentPool<int, FirstFitContiguousAllocator>(new int[8], new FirstFitContiguousAllocator(8));
        Assert.True(pool.TryRent(3, out var segment));
        Assert.True(pool.Return(segment));

        Assert.False(pool.Return(segment));
        Assert.False(pool.Return(new PoolSegment(5, 2)));
        Assert.Throws<ArgumentException>(() => pool.SpanOf(segment));
    }

    [Fact]
    public void TryRent_LongerThanAnyFreeRun_IsRefused()
    {
        var pool = new SegmentPool<int, FirstFitContiguousAllocator>(new int[8], new FirstFitContiguousAllocator(8));
        Assert.True(pool.TryRent(8, out _));

        Assert.False(pool.TryRent(1, out var refused));
        Assert.Equal(default, refused);
    }

    [Fact]
    public void Construct_WithAMismatchedAllocator_Throws()
        => Assert.Throws<ArgumentException>(
            () => new SegmentPool<int, FirstFitContiguousAllocator>(new int[8], new FirstFitContiguousAllocator(4)));

    private static void AssertDisjoint<TAllocator>(SegmentPool<int, TAllocator> pool)
        where TAllocator : class, IContiguousAllocator
    {
        var random = new Random(Seed);
        var live = new Dictionary<PoolSegment, int>();

        for (var operation = 1; operation <= Operations; operation++)
        {
            if (live.Count > 0 && random.Next(2) == 0)
            {
                var returned = live.Keys.ElementAt(random.Next(live.Count));
                Assert.True(pool.Return(returned));
                live.Remove(returned);
            }
            else if (pool.TryRent(random.Next(1, MaxLength + 1), out var segment))
            {
                pool.SpanOf(segment).Fill(operation);
                live[segment] = operation;
            }

            Assert.Equal(live.Count, pool.RentedCount);
            Assert.Equal(Capacity - live.Keys.Sum(held => held.Length), pool.FreeCount);
            Assert.All(live, pair => Assert.All(pool.SpanOf(pair.Key).ToArray(), stamp => Assert.Equal(pair.Value, stamp)));
        }
    }
}
