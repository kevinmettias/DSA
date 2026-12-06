using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;
using StackCapability = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.IStack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Stacks;

// The capability, not the facade, is what an algorithm is written against (architecture review
// 7.3): these laws are stated through IStack, so a second representation that satisfies the
// contract answers them unchanged.
public sealed partial class StackCapabilityTests
{
    [Fact]
    public void Drain_ThroughTheContract_AnswersInLifoOrder()
    {
        StackCapability stack = new DsaStack();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        Assert.Equal([3, 2, 1], Drain(stack));
        Assert.Equal(0, stack.Count);
    }

    [Fact]
    public void Empty_ThroughTheContract_TryFormsAnswerFalse()
    {
        StackCapability stack = new DsaStack();

        Assert.False(stack.TryPeek(out var peeked));
        Assert.False(stack.TryPop(out var popped));
        Assert.Equal(0, peeked);
        Assert.Equal(0, popped);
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
