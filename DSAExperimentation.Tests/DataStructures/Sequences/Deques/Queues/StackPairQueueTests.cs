using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The stack pair queue moves its inbox across only when the outbox is empty, so arrivals after a refill wait
// behind the elements already moved; it starts only from two empty stacks. The contract suite holds the rest.
public sealed partial class StackPairQueueTests
{
    [Fact]
    public void TryDequeue_AfterARefill_KeepsLaterArrivalsBehindTheMovedOnes()
    {
        var queue = new StackPairQueue<int, DsaStack>(new DsaStack(), new DsaStack());
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.TryDequeue(out _);
        queue.Enqueue(3);

        Assert.Equal([2, 3], Drain(queue));
    }

    [Fact]
    public void TryPeek_RefillsWithoutRemoving()
    {
        var queue = new StackPairQueue<int, DsaStack>(new DsaStack(), new DsaStack());
        queue.Enqueue(1);

        Assert.True(queue.TryPeek(out var front));
        Assert.Equal((1, 1), (front, queue.Count));
    }

    [Fact]
    public void Enqueue_CountsEveryElement()
    {
        var queue = new StackPairQueue<int, DsaStack>(new DsaStack(), new DsaStack());

        queue.Enqueue(1);

        Assert.Equal(1, queue.Count);
    }

    [Fact]
    public void StackPairQueue_ANonEmptyStack_IsRefused()
    {
        var inbox = new DsaStack();
        inbox.Push(1);

        Assert.Throws<ArgumentException>(() => new StackPairQueue<int, DsaStack>(inbox, new DsaStack()));
    }

    private static List<int> Drain(StackPairQueue<int, DsaStack> queue)
    {
        var drained = new List<int>();

        while (queue.TryDequeue(out var item))
        {
            drained.Add(item);
        }

        return drained;
    }
}
