using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Windows;

// The sliding windows' configurations under maximum, each running WindowAggregateContractTests (program S): the
// monotonic deque, two stacks under the maximum monoid, the heap with lazy deletion, and the scan.
public static partial class WindowAggregateContracts
{
    /// <summary>The monotonic deque under the maximum order.</summary>
    public sealed class Monotonic : WindowAggregateContractTests<MonotonicDeque<int, MaxWindowOrder<int>>>
    {
        protected override MonotonicDeque<int, MaxWindowOrder<int>> Create() => new();
    }

    /// <summary>Two stacks of running maxima.</summary>
    public sealed class TwoStacks : WindowAggregateContractTests<TwoStackWindow<int, Maximum<int>>>
    {
        protected override TwoStackWindow<int, Maximum<int>> Create() => new();
    }

    /// <summary>The max-heap with lazy deletion.</summary>
    public sealed class HeapLazy : WindowAggregateContractTests<HeapWindow<int, MaxHeapOrder<int>>>
    {
        protected override HeapWindow<int, MaxHeapOrder<int>> Create() => new();
    }

    /// <summary>The scan of every key.</summary>
    public sealed class Scanned : WindowAggregateContractTests<ScanWindow<int, Maximum<int>>>
    {
        protected override ScanWindow<int, Maximum<int>> Create() => new();
    }
}
