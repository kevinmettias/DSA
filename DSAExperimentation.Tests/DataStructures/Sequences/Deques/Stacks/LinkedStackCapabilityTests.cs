using LinkedStackWitness = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.LinkedStack<int>;
using StackCapability = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.IStack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Stacks;

// The second representation of the same capability (architecture review, sequences discussion):
// the laws are the ones the array-backed witness already answers, so the point is that IStack names
// the relation rather than the representation.
public sealed partial class LinkedStackCapabilityTests
{
    [Fact]
    public void Drain_ThroughTheContract_AnswersInLifoOrder()
    {
        StackCapability stack = new LinkedStackWitness();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        Assert.Equal([3, 2, 1], Drain(stack));
        Assert.Equal(0, stack.Count);
    }

    [Fact]
    public void Empty_ThroughTheContract_TryFormsAnswerFalse()
    {
        StackCapability stack = new LinkedStackWitness();

        Assert.False(stack.TryPeek(out var peeked));
        Assert.False(stack.TryPop(out var popped));
        Assert.Equal(0, peeked);
        Assert.Equal(0, popped);
    }

    [Fact]
    public void PushAndPop_Alternated_KeepsTheContractAcrossStates()
    {
        StackCapability stack = new LinkedStackWitness();
        stack.Push(1);
        stack.Push(2);

        Assert.True(stack.TryPop(out var first));
        Assert.Equal(2, first);
        stack.Push(3);

        Assert.Equal([3, 1], Drain(stack));
    }

    private static List<int> Drain(StackCapability stack)
    {
        var drained = new List<int>();
        while (stack.TryPop(out var item))
        {
            drained.Add(item);
        }

        return drained;
    }
}
