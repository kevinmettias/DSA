using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;
using EntryStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<(int Position, int Key)>;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Windows;

// The monotonic deque's technique over bounded storage (program S), each configuration running
// WindowAggregateContractTests under maximum: the fixed array BoundedDeque, and the circular buffer, the linked list and
// the deque composed from three array stacks behind CappedDeque's cap. Every deque holds more entries than a script can
// push, so no push is refused here; BoundedMonotonicWindowTests holds the refusal.
public static partial class WindowAggregateContracts
{
    // A script pushes at most thirty keys; the deque holds all of them with room to spare.
    private const int ScriptCapacity = 64;

    /// <summary>Compare-and-evict over the fixed array of a bounded deque.</summary>
    public sealed class MonotonicOverBoundedDeque : WindowAggregateContractTests<BoundedMonotonicWindow<int, MaxWindowOrder<int>, BoundedDeque<(int Position, int Key)>>>
    {
        protected override BoundedMonotonicWindow<int, MaxWindowOrder<int>, BoundedDeque<(int Position, int Key)>> Create() => new(new(ScriptCapacity));
    }

    /// <summary>Compare-and-evict over the circular buffer behind a cap.</summary>
    public sealed class MonotonicOverCappedCircular
        : WindowAggregateContractTests<BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), Deque<(int Position, int Key)>>>>
    {
        protected override BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), Deque<(int Position, int Key)>>> Create() =>
            new(new(ScriptCapacity, new()));
    }

    /// <summary>Compare-and-evict over the linked list behind a cap.</summary>
    public sealed class MonotonicOverCappedLinked
        : WindowAggregateContractTests<BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), LinkedDeque<(int Position, int Key)>>>>
    {
        protected override BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), LinkedDeque<(int Position, int Key)>>> Create() =>
            new(new(ScriptCapacity, new()));
    }

    /// <summary>Compare-and-evict over the deque composed from three array stacks, behind a cap.</summary>
    public sealed class MonotonicOverCappedStackTriple
        : WindowAggregateContractTests<BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), StackTripleDeque<(int Position, int Key), EntryStack>>>>
    {
        protected override BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), StackTripleDeque<(int Position, int Key), EntryStack>>> Create() =>
            new(new(ScriptCapacity, new(new(), new(), new())));
    }
}
