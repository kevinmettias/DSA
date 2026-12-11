using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using ArrayStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The deque composed over any stacks (program S, R8), running DequeContractTests in three configurations: over array
// stacks, linked stacks and a circular deque restricted to a stack - the same stacks StackPairQueue composes the queue
// from.
public static partial class DequeContracts
{
    /// <summary>The deque over three array stacks.</summary>
    public sealed class StackTripleOverArrayStacks : DequeContractTests<StackTripleDeque<int, ArrayStack>>
    {
        protected override StackTripleDeque<int, ArrayStack> Create() => new(new(), new(), new());
    }

    /// <summary>The deque over three linked stacks.</summary>
    public sealed class StackTripleOverLinkedStacks : DequeContractTests<StackTripleDeque<int, LinkedStack<int>>>
    {
        protected override StackTripleDeque<int, LinkedStack<int>> Create() => new(new(), new(), new());
    }

    /// <summary>The deque over three circular deques restricted to stacks.</summary>
    public sealed class StackTripleOverDequeStacks : DequeContractTests<StackTripleDeque<int, DequeAsStack<int, Deque<int>>>>
    {
        protected override StackTripleDeque<int, DequeAsStack<int, Deque<int>>> Create() =>
            new(new(new Deque<int>()), new(new Deque<int>()), new(new Deque<int>()));
    }
}
