using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Mechanisms.Timed;

namespace DSAExperimentation.Tests.Mechanisms.Timed;

// The deadline-schedule configurations, each running DeadlineQueueLawTests (program S), from general to dedicated to
// minimal: the entries in the library's binary heap, a pairing heap, a skew heap and a binomial heap, the binary heap
// fixed (DeadlineQueue), the ring of buckets over the horizon, and the scanned list.
public static partial class DeadlineQueueLaws
{
    /// <summary>The entries in the library's binary heap, behind the general queue.</summary>
    public sealed class BinaryHeapEntries : DeadlineQueueLawTests<PriorityDeadlineQueue<int, Heap<DeadlineEntry<int>, DeadlineOrder<int>>>>
    {
        protected override PriorityDeadlineQueue<int, Heap<DeadlineEntry<int>, DeadlineOrder<int>>> Create(int horizon) => new(new());
    }

    /// <summary>The entries in a pairing heap.</summary>
    public sealed class PairingHeapEntries : DeadlineQueueLawTests<PriorityDeadlineQueue<int, PairingHeap<DeadlineEntry<int>, DeadlineOrder<int>>>>
    {
        protected override PriorityDeadlineQueue<int, PairingHeap<DeadlineEntry<int>, DeadlineOrder<int>>> Create(int horizon) => new(new());
    }

    /// <summary>The entries in a skew heap.</summary>
    public sealed class SkewHeapEntries : DeadlineQueueLawTests<PriorityDeadlineQueue<int, SkewHeap<DeadlineEntry<int>, DeadlineOrder<int>>>>
    {
        protected override PriorityDeadlineQueue<int, SkewHeap<DeadlineEntry<int>, DeadlineOrder<int>>> Create(int horizon) => new(new());
    }

    /// <summary>The entries in a binomial heap.</summary>
    public sealed class BinomialHeapEntries : DeadlineQueueLawTests<PriorityDeadlineQueue<int, BinomialHeap<DeadlineEntry<int>, DeadlineOrder<int>>>>
    {
        protected override PriorityDeadlineQueue<int, BinomialHeap<DeadlineEntry<int>, DeadlineOrder<int>>> Create(int horizon) => new(new());
    }

    /// <summary>The library's binary heap, fixed.</summary>
    public sealed class BinaryHeapFixed : DeadlineQueueLawTests<DeadlineQueue<int>>
    {
        protected override DeadlineQueue<int> Create(int horizon) => new();
    }

    /// <summary>The ring of one bucket per moment in the horizon.</summary>
    public sealed class Buckets : DeadlineQueueLawTests<BucketedDeadlineQueue<int>>
    {
        protected override BucketedDeadlineQueue<int> Create(int horizon) => new(horizon);
    }

    /// <summary>The scanned list.</summary>
    public sealed class ScannedList : DeadlineQueueLawTests<ScanDeadlineQueue<int>>
    {
        protected override ScanDeadlineQueue<int> Create(int horizon) => new();
    }
}
