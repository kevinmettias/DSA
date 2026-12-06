using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// The bucket queue's own precondition laws, checked for the shipped keys: a key agrees with the order it
// stands for (priority exactly when the key is smaller), and a negative key is refused. The relation's
// laws themselves are the shared priority-queue contract suite's.
public sealed class BucketQueueTests
{
    private static readonly int[] Samples = [0, 1, 2, 5, 9, 40];

    [Fact]
    public void IdentityBucketKey_AgreesWithTheMinimumFirstOrder()
    {
        foreach (var a in Samples)
        {
            foreach (var b in Samples)
            {
                Assert.Equal(MinHeapOrder<int>.HasPriority(a, b), IdentityBucketKey.Key(a) < IdentityBucketKey.Key(b));
            }
        }
    }

    [Fact]
    public void PriorityBucketKey_AgreesWithTheByPriorityOrder()
    {
        foreach (var a in Samples)
        {
            foreach (var b in Samples)
            {
                var (left, right) = (("x", a), ("y", b));
                Assert.Equal(
                    ByPriorityOrder<string, int>.HasPriority(left, right),
                    PriorityBucketKey<string>.Key(left) < PriorityBucketKey<string>.Key(right));
            }
        }
    }

    [Fact]
    public void Push_ANegativeKey_IsRefused()
    {
        var queue = new BucketQueue<int, MinHeapOrder<int>, IdentityBucketKey>();

        Assert.Throws<ArgumentOutOfRangeException>(() => queue.Push(-1));
        Assert.Equal(0, queue.Count);
    }
}
