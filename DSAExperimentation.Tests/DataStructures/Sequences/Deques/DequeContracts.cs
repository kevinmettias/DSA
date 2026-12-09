using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The deque's configurations, each running DequeContractTests (program S): the circular and the linked deque.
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
}
