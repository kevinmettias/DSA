using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.Mechanisms.Allocation;
using Ordered = DSAExperimentation.DataStructures.Capabilities.OrderedSets.IOrderedSet<int>;
using Removable = DSAExperimentation.DataStructures.Capabilities.OrderedSets.IRemovableOrderedSet<int>;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// The bound the arm states in its injected set's operations (the review of 2026-12-09, its §6E), counted: over a seeded
// script of allocations and releases, an allocation asks the set for its minimum and deletes it, at most once each, and
// a release tests membership and inserts, at most once each; neither makes any other call. Each bound is reached.
public sealed partial class OrderedSmallestFreeAllocatorTests
{
    private const int ScriptSeed = 7;

    [Fact]
    public void TryAllocate_OverAScript_TakesTheMinimumAndDeletesItAtMostOnce() =>
        Assert.Equal(
            new Dictionary<string, int> { [nameof(Ordered.TryGetMinimum)] = 1, [nameof(Removable.TryDelete)] = 1 },
            MostCallsPerStep().Allocation);

    [Fact]
    public void TryRelease_OverAScript_TestsMembershipAndInsertsAtMostOnce() =>
        Assert.Equal(new Dictionary<string, int> { [nameof(Ordered.Has)] = 1, [nameof(Ordered.Insert)] = 1 }, MostCallsPerStep().Release);

    private static StepMaxima MostCallsPerStep()
    {
        var set = new CountingSet();

        return SmallestFreeSteps.MostCalls(new OrderedSmallestFreeAllocator<CountingSet>(0, set), set.Counter, ScriptSeed);
    }

    // An AVL tree that counts the calls made on it.
    private sealed class CountingSet : Removable
    {
        private readonly AvlTree<int> _set = new();

        public CallCounter Counter { get; } = new();

        int Ordered.Count => _set.Count;

        void Ordered.Insert(int value)
        {
            Counter.Count(nameof(Ordered.Insert));
            _set.Insert(value);
        }

        bool Ordered.Has(int value)
        {
            Counter.Count(nameof(Ordered.Has));

            return _set.Has(value);
        }

        bool Ordered.TryGetMinimum(out int value)
        {
            Counter.Count(nameof(Ordered.TryGetMinimum));

            return _set.TryGetMinimum(out value);
        }

        bool Ordered.TryGetMaximum(out int value)
        {
            Counter.Count(nameof(Ordered.TryGetMaximum));

            return _set.TryGetMaximum(out value);
        }

        bool Removable.TryDelete(int value)
        {
            Counter.Count(nameof(Removable.TryDelete));

            return _set.TryDelete(value);
        }
    }
}
