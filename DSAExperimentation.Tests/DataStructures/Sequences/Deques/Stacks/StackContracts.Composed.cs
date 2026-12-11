using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Stacks;

// The deque composed over any stacks (program S, R8), restricted to a stack: every push and pop at one end, so the
// composition never splits - the stack's laws hold of its fast path.
public static partial class StackContracts
{
    /// <summary>The deque over three linked stacks, restricted to a stack.</summary>
    public sealed class DequeAsStackOverStackTriple : StackContractTests<DequeAsStack<int, StackTripleDeque<int, LinkedStack<int>>>>
    {
        protected override DequeAsStack<int, StackTripleDeque<int, LinkedStack<int>>> Create() => new(new(new(), new(), new()));
    }
}
