using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Stacks;

// The stack's configurations, each running StackContractTests (program S), from general to dedicated: a deque
// restricted to a stack over the circular and the linked deque, and the array, linked and bounded stacks written
// directly - the bounded one given room for a whole script.
public static partial class StackContracts
{
    private const int RoomForAScript = 256;

    /// <summary>The circular deque restricted to a stack.</summary>
    public sealed class DequeAsStackOverCircular : StackContractTests<DequeAsStack<int, Deque<int>>>
    {
        protected override DequeAsStack<int, Deque<int>> Create() => new(new Deque<int>());
    }

    /// <summary>The linked deque restricted to a stack.</summary>
    public sealed class DequeAsStackOverLinked : StackContractTests<DequeAsStack<int, LinkedDeque<int>>>
    {
        protected override DequeAsStack<int, LinkedDeque<int>> Create() => new(new LinkedDeque<int>());
    }

    /// <summary>The dynamic-array stack.</summary>
    public sealed class Array : StackContractTests<DsaStack>
    {
        protected override DsaStack Create() => new();
    }

    /// <summary>The linked stack.</summary>
    public sealed class Linked : StackContractTests<LinkedStack<int>>
    {
        protected override LinkedStack<int> Create() => new();
    }

    /// <summary>The bounded stack over a fixed buffer.</summary>
    public sealed class Bounded : StackContractTests<BoundedStack<int, FixedIndexedBuffer<int>>>
    {
        protected override BoundedStack<int, FixedIndexedBuffer<int>> Create() => new(new(new int[RoomForAScript]), RoomForAScript);
    }
}
