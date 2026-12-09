using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The bounded-deque configurations, each running BoundedDequeContractTests (program S): the fixed array, and every
// deque with a cap - the circular buffer, the two stacks, the blocks, the linked list and the shifting list.
public static partial class BoundedDequeContracts
{
    /// <summary>The fixed array of exactly the capacity.</summary>
    public sealed class FixedArray : BoundedDequeContractTests<BoundedDeque<int>>
    {
        protected override BoundedDeque<int> Create(int capacity) => new(capacity);
    }

    /// <summary>The growing circular buffer, capped.</summary>
    public sealed class CappedCircular : BoundedDequeContractTests<CappedDeque<int, Deque<int>>>
    {
        protected override CappedDeque<int, Deque<int>> Create(int capacity) => new(capacity, new());
    }

    /// <summary>The two stacks, capped.</summary>
    public sealed class CappedTwoStacks : BoundedDequeContractTests<CappedDeque<int, TwoStackDeque<int>>>
    {
        protected override CappedDeque<int, TwoStackDeque<int>> Create(int capacity) => new(capacity, new());
    }

    /// <summary>The blocks, capped.</summary>
    public sealed class CappedBlocks : BoundedDequeContractTests<CappedDeque<int, BlockDeque<int>>>
    {
        protected override CappedDeque<int, BlockDeque<int>> Create(int capacity) => new(capacity, new());
    }

    /// <summary>The linked list, capped.</summary>
    public sealed class CappedLinked : BoundedDequeContractTests<CappedDeque<int, LinkedDeque<int>>>
    {
        protected override CappedDeque<int, LinkedDeque<int>> Create(int capacity) => new(capacity, new());
    }

    /// <summary>The shifting list, capped.</summary>
    public sealed class CappedShifting : BoundedDequeContractTests<CappedDeque<int, ShiftingDeque<int>>>
    {
        protected override CappedDeque<int, ShiftingDeque<int>> Create(int capacity) => new(capacity, new());
    }
}
