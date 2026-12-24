using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Heaps;

public sealed class FibonacciHeapTests
{
    // Extracting 0 leaves the tree 1 { 2, 3 { 4 }, 5 { 6, 7 { 8 } } }. Lowering 8 marks 7, lowering 6 marks 5, and lowering 7
    // takes a second child from 5, so 5 is cut off as well: four cuts.
    [Fact]
    public void DecreaseKey_ThatTakesASecondChild_CutsTheParentToo()
    {
        var heap = new FibonacciHeap<int, int>();
        var nodes = Enumerable.Range(0, 9).Select(key => heap.Add(key, key)).ToArray();
        Assert.True(heap.TryExtractMin(out _, out _));

        heap.DecreaseKey(nodes[8], -1);
        heap.DecreaseKey(nodes[6], -2);
        heap.DecreaseKey(nodes[7], -3);

        Assert.Equal(4, heap.CutCount);
        Assert.Equal([-3, -2, -1, 1, 2, 3, 4, 5], Drained(heap));
    }

    // Against a plain list of the keys still in the heap.
    [Fact]
    public void Operations_InAnyOrder_AgreeWithAList()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 200; round++)
        {
            var heap = new FibonacciHeap<int, int>();
            var held = new List<FibonacciHeap<int, int>.Node>();

            for (var step = 0; step < 200; step++)
            {
                switch (random.Next(5))
                {
                    case 0 or 1:
                        held.Add(heap.Add(random.Next(1000), step));
                        break;
                    case 2 or 3 when held.Count > 0:
                        var lowered = held[random.Next(held.Count)];
                        heap.DecreaseKey(lowered, lowered.Key - random.Next(500));
                        break;
                    default:
                        var least = held.Count == 0 ? (int?)null : held.Min(node => node.Key);
                        Assert.Equal(least, heap.TryExtractMin(out var key, out var value) ? key : null);
                        held.RemoveAll(node => least is not null && node.Value == value);
                        break;
                }

                Assert.Equal(held.Count, heap.Count);
            }

            Assert.Equal(held.Select(node => node.Key).Order(), Drained(heap));
        }
    }

    [Fact]
    public void DecreaseKey_OfANodeThatIsNotInTheHeap_Throws()
    {
        var heap = new FibonacciHeap<int, int>();
        var extracted = heap.Add(1, 1);
        heap.Add(2, 2);
        Assert.True(heap.TryExtractMin(out _, out _));

        Assert.Throws<ArgumentException>(() => heap.DecreaseKey(extracted, 0));
        Assert.Throws<ArgumentException>(() => heap.DecreaseKey(new FibonacciHeap<int, int>().Add(1, 1), 0));
        Assert.Equal([2], Drained(heap));
    }

    private static List<int> Drained(FibonacciHeap<int, int> heap)
    {
        var keys = new List<int>();

        while (heap.TryExtractMin(out var key, out _))
        {
            keys.Add(key);
        }

        return keys;
    }
}
