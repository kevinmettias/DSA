using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Dags.TopologicalSort;

using Children = DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListChildren<
    DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.TestNode>;
using Natural = DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.NaturalChildOrder<
    DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.TestNode,
    DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListChildren<
        DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.TestNode>>;
using ArrayQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.TestNode>;
using ArrayStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.TestNode>;
using TopologicalSortOperations = DSAExperimentation.Algorithms.Graphs.Dags.TopologicalSort.TopologicalSort;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Dags.TopologicalSort;

// The release discipline is Kahn's one freedom, so every frontier must give a valid topological
// order, and the disciplines must be told apart by WHICH order: FIFO reproduces the frontier-free
// overload, a min-by-name priority frontier gives the lexicographically smallest order (checked against
// every topological order of small random DAGs), and LIFO and FIFO part ways on a diamond.
public sealed class TopologicalSortFrontierTests
{
    private const int GraphCount = 20;
    private const int LargeVertexCount = 40;
    private const int SmallVertexCount = 7;
    private const int EdgePercent = 30;
    private const int Percent = 100;
    private const int Seed = 2026;

    [Fact]
    public void TrySort_EveryFrontier_GivesAValidOrderOfEveryNode()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var nodes = RandomDag(random, LargeVertexCount);

            AssertValid(nodes, Sort(nodes, new QueueReadyFrontier<TestNode, ArrayQueue>(new())));
            AssertValid(nodes, Sort(nodes, new QueueReadyFrontier<TestNode, LinkedQueue<TestNode>>(new())));
            AssertValid(nodes, Sort(nodes, new StackReadyFrontier<TestNode, ArrayStack>(new())));
            AssertValid(nodes, Sort(nodes, new StackReadyFrontier<TestNode, LinkedStack<TestNode>>(new())));
            AssertValid(nodes, Sort(nodes, new PriorityReadyFrontier<TestNode, ByName, Heap<TestNode, ByName>>(new())));
        }
    }

    [Fact]
    public void TrySort_QueueFrontier_MatchesTheFrontierFreeOverload()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var nodes = RandomDag(random, LargeVertexCount);
            _ = TopologicalSortOperations.TrySort<TestNode, TestTopology, Children>(nodes, out var expected);

            Assert.Equal(expected, Sort(nodes, new QueueReadyFrontier<TestNode, LinkedQueue<TestNode>>(new())));
        }
    }

    [Fact]
    public void TrySort_MinByNamePriorityFrontier_GivesTheLexicographicallySmallestOrder()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var nodes = RandomDag(random, SmallVertexCount);
            var smallest = EveryTopologicalOrder(nodes)
                .Select(order => string.Join(",", order.Select(node => node.Name)))
                .Min(StringComparer.Ordinal);

            var ordering = Sort(nodes, new PriorityReadyFrontier<TestNode, ByName, Heap<TestNode, ByName>>(new()));

            Assert.Equal(smallest, string.Join(",", ordering.Select(node => node.Name)));
        }
    }

    [Fact]
    public void TrySort_StackAndQueueFrontiers_ReleaseTheDiamondsMiddleInOppositeOrders()
    {
        var (a, b, c, d) = Diamond();

        Assert.Equal([a, b, c, d], Sort([a, b, c, d], new QueueReadyFrontier<TestNode, ArrayQueue>(new())));
        Assert.Equal([a, c, b, d], Sort([a, b, c, d], new StackReadyFrontier<TestNode, ArrayStack>(new())));
    }

    [Fact]
    public void TrySort_CycleUnderAnyFrontier_ReturnsFalse()
    {
        var a = new TestNode("A");
        var b = new TestNode("B");
        a.Children.Add(b);
        b.Children.Add(a);

        Assert.False(TrySort([a, b], new StackReadyFrontier<TestNode, ArrayStack>(new()), out _));
        Assert.False(TrySort([a, b], new PriorityReadyFrontier<TestNode, ByName, Heap<TestNode, ByName>>(new()), out _));
    }

    [Fact]
    public void TrySort_FrontierAlreadyHoldingNodes_Throws()
    {
        var a = new TestNode("A");
        var frontier = new QueueReadyFrontier<TestNode, ArrayQueue>(new());
        frontier.Release(a);

        Assert.Throws<ArgumentException>(() => TrySort([a], frontier, out _));
    }

    private static List<TestNode> Sort<TFrontier>(List<TestNode> nodes, TFrontier frontier)
        where TFrontier : struct, IReadyFrontier<TestNode>
    {
        Assert.True(TrySort(nodes, frontier, out var ordering));
        Assert.Equal(0, frontier.Count);
        return ordering;
    }

    private static bool TrySort<TFrontier>(List<TestNode> nodes, TFrontier frontier, out List<TestNode> ordering)
        where TFrontier : struct, IReadyFrontier<TestNode>
        => TopologicalSortOperations.TrySort<TestNode, TestTopology, Children, Natural, Children, TFrontier>(
            nodes, frontier, out ordering);

    private static void AssertValid(List<TestNode> nodes, List<TestNode> ordering)
    {
        Assert.Equal(nodes.Count, ordering.Count);
        var position = ordering.Select((node, index) => (node, index)).ToDictionary(pair => pair.node, pair => pair.index);

        Assert.All(nodes, node => Assert.All(node.Children, child => Assert.True(position[node] < position[child])));
    }

    // Edges run only from an earlier node to a later one in a random permutation, so the graph is acyclic;
    // names are assigned independently of that permutation, so name order is not a topological order.
    private static List<TestNode> RandomDag(Random random, int vertexCount)
    {
        var nodes = Enumerable.Range(0, vertexCount).Select(index => new TestNode($"n{index:D2}")).ToList();
        var precedence = nodes.OrderBy(_ => random.Next()).ToArray();

        for (var from = 0; from < vertexCount; from++)
        {
            for (var to = from + 1; to < vertexCount; to++)
            {
                if (random.Next(Percent) < EdgePercent)
                {
                    precedence[from].Children.Add(precedence[to]);
                }
            }
        }

        return nodes;
    }

    private static IEnumerable<List<TestNode>> EveryTopologicalOrder(List<TestNode> nodes)
    {
        var inDegree = nodes.ToDictionary(node => node, _ => 0);
        foreach (var child in nodes.SelectMany(node => node.Children))
        {
            inDegree[child]++;
        }

        return Extend([], inDegree);
    }

    private static IEnumerable<List<TestNode>> Extend(List<TestNode> prefix, Dictionary<TestNode, int> inDegree)
    {
        if (prefix.Count == inDegree.Count)
        {
            yield return [.. prefix];
            yield break;
        }

        foreach (var ready in inDegree.Where(pair => pair.Value == 0 && !prefix.Contains(pair.Key)).Select(pair => pair.Key).ToList())
        {
            prefix.Add(ready);
            ready.Children.ForEach(child => inDegree[child]--);

            foreach (var order in Extend(prefix, inDegree))
            {
                yield return order;
            }

            ready.Children.ForEach(child => inDegree[child]++);
            prefix.RemoveAt(prefix.Count - 1);
        }
    }

    private static (TestNode A, TestNode B, TestNode C, TestNode D) Diamond()
    {
        var a = new TestNode("A");
        var b = new TestNode("B");
        var c = new TestNode("C");
        var d = new TestNode("D");
        a.Children.Add(b);
        a.Children.Add(c);
        b.Children.Add(d);
        c.Children.Add(d);
        return (a, b, c, d);
    }

    private readonly struct ByName : IHeapOrder<TestNode>
    {
        public static bool HasPriority(TestNode candidate, TestNode incumbent)
            => string.CompareOrdinal(candidate.Name, incumbent.Name) < 0;
    }
}
