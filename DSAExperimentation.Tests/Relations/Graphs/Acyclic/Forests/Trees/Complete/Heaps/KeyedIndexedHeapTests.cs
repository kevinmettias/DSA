using DSAExperimentation.DataStructures.Capabilities.Properties;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The keyed indexed heap (B4): IndexedHeap's law with its per-key state in property maps. Under random
// pushes, updates, pops and lookups it answers exactly as IndexedHeap does - over hashed maps and over
// dense ones - including which key pops among equal priorities. Its keys need no dense numbering: a
// decrease-key Dijkstra over string vertices, its heap on hashed maps, finds the distances repeated
// relaxation finds. A key present is refused by Push and an absent one by Update, and Clear empties the
// heap for reuse.
public sealed class KeyedIndexedHeapTests
{
    private const int Seed = 2026;
    private const int Keys = 40;
    private const int Operations = 4000;
    private const int Graphs = 100;
    private const int MostVertices = 15;

    [Fact]
    public void RandomOperations_AnswerAsIndexedHeap_OverHashedAndDenseMaps()
    {
        AssertAgrees(new KeyedIndexedHeap<int, int, MinHeapOrder<int>, GrowableIndexedBuffer<int>, HashVertexMap<int, int>, HashVertexMap<int, int>>(
            new(), new(), new()));

        var universe = new IndexVertices(Keys);
        AssertAgrees(new KeyedIndexedHeap<int, int, MinHeapOrder<int>, FixedIndexedBuffer<int>,
            DenseVertexMap<int, int, IndexVertices>, DenseVertexMap<int, int, IndexVertices>>(
            new(new int[Keys]), new(universe), new(universe)));
    }

    [Fact]
    public void ADecreaseKeyDijkstra_OverStringVertices_FindsWhatRelaxationFinds()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Graphs; trial++)
        {
            var vertices = random.Next(1, MostVertices + 1);
            var edges = Enumerable.Range(0, random.Next(vertices * 3))
                .Select(_ => ($"v{random.Next(vertices)}", $"v{random.Next(vertices)}", random.Next(10)))
                .ToList();

            Assert.Equal(Relaxed(vertices, edges), Dijkstra(edges));
        }
    }

    [Fact]
    public void PushAndUpdate_RefuseAKeyPresentOrAbsent_AndClearEmptiesForReuse()
    {
        var heap = new KeyedIndexedHeap<string, int, MinHeapOrder<int>, GrowableIndexedBuffer<string>, HashVertexMap<string, int>, HashVertexMap<string, int>>(
            new(), new(), new());
        heap.Push("a", 3);
        heap.Push("b", 1);

        Assert.Throws<ArgumentException>(() => heap.Push("a", 0));
        Assert.Throws<ArgumentException>(() => heap.Update("c", 0));
        Assert.Throws<ArgumentException>(() => heap.PriorityOf("c"));

        heap.Clear();

        Assert.Equal(0, heap.Count);
        Assert.False(heap.Contains("a"));
        heap.Push("a", 7);
        Assert.True(heap.TryPop(out var key, out var priority));
        Assert.Equal(("a", 7), (key, priority));
    }

    [Fact]
    public void AKeyBufferThatIsNotEmpty_IsRefused()
    {
        var keys = new GrowableIndexedBuffer<int>();
        keys.Add(1);

        Assert.Throws<ArgumentException>(() => new KeyedIndexedHeap<int, int, MinHeapOrder<int>, GrowableIndexedBuffer<int>, HashVertexMap<int, int>, HashVertexMap<int, int>>(
            keys, new(), new()));
    }

    private static void AssertAgrees<TKeys, TPositions, TPriorities>(KeyedIndexedHeap<int, int, MinHeapOrder<int>, TKeys, TPositions, TPriorities> keyed)
        where TKeys : struct, IIndexedBuffer<int>
        where TPositions : struct, IPropertyMap<int, int>
        where TPriorities : struct, IPropertyMap<int, int>
    {
        var random = new Random(Seed);
        var model = new IndexedHeap<int, MinHeapOrder<int>>(Keys);

        for (var operation = 0; operation < Operations; operation++)
        {
            var key = random.Next(Keys);
            var priority = random.Next(20);

            switch (random.Next(4))
            {
                case 0 when !model.Contains(key):
                    model.Push(key, priority);
                    keyed.Push(key, priority);
                    break;
                case 1 when model.Contains(key):
                    model.Update(key, priority);
                    keyed.Update(key, priority);
                    break;
                case 2:
                    Assert.Equal(model.TryPop(out var modelKey, out var modelPriority), keyed.TryPop(out var keyedKey, out var keyedPriority));
                    Assert.Equal((modelKey, modelPriority), (keyedKey, keyedPriority));
                    break;
                default:
                    Assert.Equal(model.Contains(key), keyed.Contains(key));
                    break;
            }

            Assert.Equal(model.Count, keyed.Count);

            if (model.Contains(key))
            {
                Assert.Equal(model.PriorityOf(key), keyed.PriorityOf(key));
            }
        }
    }

    private static Dictionary<string, int> Dijkstra(List<(string From, string To, int Weight)> edges)
    {
        var heap = new KeyedIndexedHeap<string, int, MinHeapOrder<int>, GrowableIndexedBuffer<string>, HashVertexMap<string, int>, HashVertexMap<string, int>>(
            new(), new(), new());
        var settled = new Dictionary<string, int>();
        heap.Push("v0", 0);

        while (heap.TryPop(out var vertex, out var distance))
        {
            settled[vertex] = distance;

            foreach (var (_, to, weight) in edges.Where(edge => edge.From == vertex))
            {
                if (settled.ContainsKey(to))
                {
                    continue;
                }

                if (!heap.Contains(to))
                {
                    heap.Push(to, distance + weight);
                }
                else if (distance + weight < heap.PriorityOf(to))
                {
                    heap.Update(to, distance + weight);
                }
            }
        }

        return settled;
    }

    // Distances from v0 by relaxing every edge until nothing changes: the reference.
    private static Dictionary<string, int> Relaxed(int vertices, List<(string From, string To, int Weight)> edges)
    {
        var distances = new Dictionary<string, int> { ["v0"] = 0 };

        for (var round = 0; round < vertices; round++)
        {
            foreach (var (from, to, weight) in edges)
            {
                if (distances.TryGetValue(from, out var distance) && (!distances.TryGetValue(to, out var known) || distance + weight < known))
                {
                    distances[to] = distance + weight;
                }
            }
        }

        return distances;
    }

    private readonly struct IndexVertices(int count) : IDenseVertices<int>
    {
        public int Count => count;

        public int VertexAt(int index) => index;

        public int IndexOf(int vertex) => vertex;
    }
}
