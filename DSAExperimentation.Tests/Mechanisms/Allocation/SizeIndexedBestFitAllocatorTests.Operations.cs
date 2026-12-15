using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Mechanisms.Allocation;
using Ordered = DSAExperimentation.DataStructures.Capabilities.OrderedSets.IOrderedSet<long>;
using Ranked = DSAExperimentation.DataStructures.Capabilities.OrderedSets.IOrderStatisticSet<long>;
using Removable = DSAExperimentation.DataStructures.Capabilities.OrderedSets.IRemovableOrderedSet<long>;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// The bound the arm states in its injected set's operations (the review of 2026-12-09, its §6E), counted: over a seeded
// script of requests and releases that fills the capacity and so refuses requests too, a request costs one RankOf, one
// Select, one delete and at most one insert, and a release at most two deletes and one insert; neither makes any other
// call. Each bound is reached: somewhere a release merges with both of its neighbours.
public sealed partial class SizeIndexedBestFitAllocatorTests
{
    private const int ScriptSeed = 8;
    private const int ScriptCapacity = 4_096;
    private const int LongestRequest = 16;
    private const int MergedNeighbours = 2;

    [Fact]
    public void TryAllocate_OverAScript_RanksSelectsDeletesAndInsertsAtMostOnce() =>
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(Ranked.RankOf)] = 1, [nameof(Ranked.Select)] = 1, [nameof(Removable.TryDelete)] = 1, [nameof(Ordered.Insert)] = 1,
            },
            MostCallsPerStep().Allocation);

    [Fact]
    public void TryRelease_OverAScript_DeletesAtMostTwiceAndInsertsOnce() =>
        Assert.Equal(
            new Dictionary<string, int> { [nameof(Removable.TryDelete)] = MergedNeighbours, [nameof(Ordered.Insert)] = 1 },
            MostCallsPerStep().Release);

    private static StepMaxima MostCallsPerStep()
    {
        var set = new CountingSet();

        return ContiguousSteps.MostCalls(new SizeIndexedBestFitAllocator<CountingSet>(ScriptCapacity, set), set.Counter, ScriptSeed, LongestRequest);
    }

    // A sorted array set that counts the calls made on it.
    private sealed class CountingSet : Ranked
    {
        private readonly SortedArraySet<long> _set = new();

        public CallCounter Counter { get; } = new();

        int Ordered.Count => _set.Count;

        void Ordered.Insert(long value)
        {
            Counter.Count(nameof(Ordered.Insert));
            _set.Insert(value);
        }

        bool Ordered.Has(long value)
        {
            Counter.Count(nameof(Ordered.Has));

            return _set.Has(value);
        }

        bool Ordered.TryGetMinimum(out long value)
        {
            Counter.Count(nameof(Ordered.TryGetMinimum));

            return _set.TryGetMinimum(out value);
        }

        bool Ordered.TryGetMaximum(out long value)
        {
            Counter.Count(nameof(Ordered.TryGetMaximum));

            return _set.TryGetMaximum(out value);
        }

        bool Removable.TryDelete(long value)
        {
            Counter.Count(nameof(Removable.TryDelete));

            return _set.TryDelete(value);
        }

        long Ranked.Select(int rank)
        {
            Counter.Count(nameof(Ranked.Select));

            return _set.Select(rank);
        }

        int Ranked.RankOf(long value)
        {
            Counter.Count(nameof(Ranked.RankOf));

            return _set.RankOf(value);
        }
    }
}
