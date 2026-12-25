using DSAExperimentation.DataStructures.Associative.Spatial;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Search;

namespace DSAExperimentation.Tests.DataStructures.Associative;

// W6 remaining structures: Fibonacci heap decreases and extracts in heap order with instrumented
// link/cut counts; B-tree lookups/range queries match a sorted baseline and node sizes stay bounded;
// BVH and R-tree queries match a dense box-overlap scan.
public sealed class W6RemainingTests
{
    [Fact]
    public void FibonacciHeap_DecreaseKeyAndExtractMinStayInOrder()
    {
        var heap = new FibonacciHeap<int, string>();
        var nodes = new List<FibonacciHeap<int, string>.Node>();

        for (var key = 20; key >= 1; key -= 2)
        {
            nodes.Add(heap.Add(key, $"v{key}"));
        }

        heap.DecreaseKey(nodes[^1], -5);
        heap.DecreaseKey(nodes[^2], 0);
        var extracted = new List<int>();

        while (heap.TryExtractMin(out var key, out _))
        {
            extracted.Add(key);
        }

        Assert.Equal(extracted.Order(), extracted);
        Assert.Equal(-5, extracted[0]);
        Assert.Equal(0, extracted[1]);
        Assert.True(heap.LinkCount + heap.CutCount <= 4 * (nodes.Count * 2));
    }

    [Fact]
    public void BTreeMap_MatchesSortedRangeAndBoundedNodes()
    {
        var map = new BTreeMap<int, int>(3);

        for (var value = 0; value < 40; value++)
        {
            map.Set((value * 17) % 41, value);
        }

        map.Set(10, 999);
        Assert.True(map.TryGetValue(10, out var updated));
        Assert.Equal(999, updated);
        Assert.True(map.MaximumKeysInNode <= 5);
        Assert.Equal(
            Enumerable.Range(10, 11).ToArray(),
            map.Range(10, 20).Select(pair => pair.Key).ToArray());
    }

    [Fact]
    public void BvhAndRTree_MatchDenseBoxOverlapBaseline()
    {
        (Aabb Box, int Item)[] entries =
        [
            (new Aabb(0, 0, 2, 2), 0),
            (new Aabb(1, 1, 3, 3), 1),
            (new Aabb(4, 4, 5, 5), 2),
            (new Aabb(-1, 2, 1, 4), 3),
        ];
        var bvh = new BoundingVolumeHierarchy<int>(entries);
        var rtree = new RTree<int>();

        foreach (var entry in entries)
        {
            rtree.Insert(entry.Box, entry.Item);
        }

        Aabb query = new(0.5, 0.5, 2.5, 2.5);
        var expected = entries.Where(entry => entry.Box.Intersects(query)).Select(entry => entry.Item).Order().ToArray();

        Assert.Equal(expected, bvh.Query(query).Order().ToArray());
        Assert.Equal(expected, rtree.Query(query).Order().ToArray());
    }

    // Guttman's quadratic split worked by hand on unit squares at x = 0, 10, 11, 1 and 12. The squares at 0 and 12
    // waste the most area together and start the groups. The square at 11 prefers its group most (10), then the one
    // at 10 (9 against 9 for the one at 1, which comes later); the last one goes to the group that is short.
    [Fact]
    public void RTree_SplitGroupsNeighboursWhateverTheirInsertionOrder()
    {
        var rtree = new RTree<int>();
        foreach (var x in new[] { 0, 10, 11, 1, 12 })
        {
            rtree.Insert(new Aabb(x, 0, x + 1, 1), x);
        }

        Assert.Equal([new Aabb(0, 0, 2, 1), new Aabb(10, 0, 13, 1)], rtree.LeafBounds);
    }

    [Fact]
    public void RTree_SplitsNodesAndRespectsFanoutBounds()
    {
        var rtree = new RTree<int>();
        var entries = new List<(Aabb Box, int Item)>();
        for (var row = 0; row < 6; row++)
        {
            for (var column = 0; column < 7; column++)
            {
                var box = new Aabb(column * 3, row * 3, (column * 3) + 1.5, (row * 3) + 1.5);
                entries.Add((box, (row * 7) + column));
                rtree.Insert(box, (row * 7) + column);
            }
        }

        Assert.Equal(42, rtree.Count);
        Assert.True(rtree.Height >= 2);
        Assert.True(rtree.LeafCount > 1);
        Assert.Equal(4, rtree.MaxEntries);
        Assert.Equal(2, rtree.MinEntries);

        Aabb[] queries =
        [
            new(0, 0, 2, 2),
            new(5, 4, 10, 9),
            new(12, 9, 18, 16),
            new(4, 7, 20, 10),
        ];
        foreach (var query in queries)
        {
            var expected = entries
                .Where(entry => entry.Box.Intersects(query))
                .Select(entry => entry.Item)
                .Order()
                .ToArray();
            Assert.Equal(expected, rtree.Query(query).Order().ToArray());
        }
    }
}
