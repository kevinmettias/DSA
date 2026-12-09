using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The deque's configurations, each running DequeContractTests (program S): the circular and the linked deque, the
// two-stack deque, the block deque and the shifting list.
public static partial class DequeContracts
{
    /// <summary>The circular deque.</summary>
    public sealed class Circular : DequeContractTests<Deque<int>>
    {
        protected override Deque<int> Create() => new();
    }

    /// <summary>The linked deque.</summary>
    public sealed class Linked : DequeContractTests<LinkedDeque<int>>
    {
        protected override LinkedDeque<int> Create() => new();
    }

    /// <summary>The deque as two stacks.</summary>
    public sealed class TwoStacks : DequeContractTests<TwoStackDeque<int>>
    {
        protected override TwoStackDeque<int> Create() => new();
    }

    /// <summary>The block deque.</summary>
    public sealed class Blocks : DequeContractTests<BlockDeque<int>>
    {
        protected override BlockDeque<int> Create() => new();
    }

    /// <summary>The shifting list.</summary>
    public sealed class Shifting : DequeContractTests<ShiftingDeque<int>>
    {
        protected override ShiftingDeque<int> Create() => new();
    }
}
