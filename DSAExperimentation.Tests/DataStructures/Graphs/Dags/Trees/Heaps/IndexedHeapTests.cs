using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Heaps;

// The indexed heap against a dictionary model: under random pushes, in-place updates (up and down) and
// pops, each pop yields a key carrying the minimum priority the model holds, every key is held at most
// once, and Contains and PriorityOf agree with the model throughout.
public sealed class IndexedHeapTests
{
    private const int Capacity = 32;
    private const int Operations = 5000;
    private const int PriorityRange = 50;
    private const int OperationKinds = 3;
    private const int Seed = 2026;

    [Fact]
    public void IndexedHeap_UnderRandomPushesUpdatesAndPops_AnswersAsADictionaryModel()
    {
        var heap = new IndexedHeap<int, MinHeapOrder<int>>(Capacity);
        var model = new Dictionary<int, int>();
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var key = random.Next(Capacity);
            var priority = random.Next(PriorityRange);

            switch (random.Next(OperationKinds))
            {
                case 0 when !model.ContainsKey(key):
                    heap.Push(key, priority);
                    model[key] = priority;
                    break;
                case 1 when model.ContainsKey(key):
                    heap.Update(key, priority);
                    model[key] = priority;
                    break;
                default:
                    var popped = heap.TryPop(out var poppedKey, out var poppedPriority);
                    Assert.Equal(model.Count > 0, popped);
                    if (popped)
                    {
                        Assert.Equal(model.Values.Min(), poppedPriority);
                        Assert.Equal(model[poppedKey], poppedPriority);
                        model.Remove(poppedKey);
                    }

                    break;
            }

            Assert.Equal(model.Count, heap.Count);
            Assert.All(Enumerable.Range(0, Capacity), probe =>
            {
                Assert.Equal(model.ContainsKey(probe), heap.Contains(probe));
                if (model.TryGetValue(probe, out var expected))
                {
                    Assert.Equal(expected, heap.PriorityOf(probe));
                }
            });
        }
    }

    [Fact]
    public void IndexedHeap_Misuse_IsRefused()
    {
        var heap = new IndexedHeap<int, MinHeapOrder<int>>(2);
        heap.Push(0, 5);

        Assert.Throws<ArgumentException>(() => heap.Push(0, 1));
        Assert.Throws<ArgumentException>(() => heap.Update(1, 1));
        Assert.Throws<ArgumentException>(() => heap.PriorityOf(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new IndexedHeap<int, MinHeapOrder<int>>(-1));
    }
}
