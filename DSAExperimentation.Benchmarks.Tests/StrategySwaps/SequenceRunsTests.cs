using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The experiments' loops remove first in first out from a queue and last in first out from a stack, through the
// contract and directly alike.
public sealed partial class SequenceRunsTests
{
    private static readonly int[] Script = [0, 1, InsertRemoveScript.Removal, 3, InsertRemoveScript.Removal];
    private static readonly int[] Fifo = [0, 1];
    private static readonly int[] Lifo = [1, 3];

    [Fact]
    public void OfQueue_RemovesFirstInFirstOut() => Assert.Equal(Fifo, SequenceRuns.OfQueue(new DsaQueue(), Script));

    [Fact]
    public void DirectOverQueue_RemovesFirstInFirstOut() => Assert.Equal(Fifo, SequenceRuns.DirectOverQueue(new DsaQueue(), Script));

    [Fact]
    public void OfStack_RemovesLastInFirstOut() => Assert.Equal(Lifo, SequenceRuns.OfStack(new DsaStack(), Script));

    [Fact]
    public void DirectOverStack_RemovesLastInFirstOut() => Assert.Equal(Lifo, SequenceRuns.DirectOverStack(new DsaStack(), Script));
}
