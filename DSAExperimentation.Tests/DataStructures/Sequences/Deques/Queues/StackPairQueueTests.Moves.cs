using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using ArrayStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The queue's amortized O(1), counted through stacks that count their pushes: each element is pushed once onto the
// inbox and at most once onto the outbox, however the operations interleave. Filled deep and then worked from both
// sides in turn - an enqueue, a dequeue - and drained, a queue that moved its outbox back onto the inbox to enqueue
// would carry every element across at every step and keep its order, so only the count tells the two apart.
public sealed partial class StackPairQueueTests
{
    private const int Depth = 10_000;
    private const int PushesPerElement = 2;

    [Fact]
    public void StackPairQueue_FilledThenWorkedFromBothSidesInTurn_PushesEachElementAtMostTwice()
    {
        var (inbox, outbox) = (new CountingStack(), new CountingStack());
        var queue = new StackPairQueue<int, CountingStack>(inbox, outbox);
        var enqueued = 0;

        for (; enqueued < Depth; enqueued++)
        {
            queue.Enqueue(enqueued);
        }

        for (var step = 0; step < Depth; step++, enqueued++)
        {
            queue.Enqueue(enqueued);
            queue.TryDequeue(out _);
        }

        while (queue.TryDequeue(out _))
        {
        }

        var pushes = inbox.Pushes + outbox.Pushes;
        Assert.True(pushes <= PushesPerElement * enqueued, $"{pushes} pushes for {enqueued} elements");
    }

    // An array stack that counts the pushes it receives - the queue's own and every refill's.
    private sealed class CountingStack : IStack<int>
    {
        private readonly ArrayStack _stack = new();

        public int Pushes { get; private set; }

        public int Count => _stack.Count;

        public void Push(int item)
        {
            Pushes++;
            _stack.Push(item);
        }

        public bool TryPeek(out int item) => _stack.TryPeek(out item);

        public bool TryPop(out int item) => _stack.TryPop(out item);
    }
}
