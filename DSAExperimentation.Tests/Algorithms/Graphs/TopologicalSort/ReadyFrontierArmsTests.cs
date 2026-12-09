using DSAExperimentation.Algorithms.Graphs.TopologicalSort;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using TopologicalSortOperations = DSAExperimentation.Algorithms.Graphs.TopologicalSort.TopologicalSort;
using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.TopologicalSort;

// The topological sort is the queue and stack contracts' consumer (program S): its FIFO frontier takes any IQueue
// and its LIFO frontier any IStack, so every implementation of either runs it unchanged. Over a diamond beside an
// isolated vertex the FIFO order is 0 4 1 2 3 and the LIFO order 4 0 2 1 3, whatever implements the frontier.
public sealed partial class ReadyFrontierArmsTests
{
    private static readonly int[] FifoOrder = [0, 4, 1, 2, 3];
    private static readonly int[] LifoOrder = [4, 0, 2, 1, 3];

    [Fact]
    public void QueueReadyFrontier_OverEveryQueue_ReleasesInFifoOrder() =>
        Assert.All(
            [
                SortWith(new DsaQueue()),
                SortWith(new LinkedQueue<int>()),
                SortWith(new DequeAsQueue<int, Deque<int>>(new Deque<int>())),
                SortWith(new DequeAsQueue<int, LinkedDeque<int>>(new LinkedDeque<int>())),
                SortWith(new StackPairQueue<int, DsaStack>(new DsaStack(), new DsaStack())),
                SortWith(new StackPairQueue<int, LinkedStack<int>>(new LinkedStack<int>(), new LinkedStack<int>())),
            ],
            order => Assert.Equal(FifoOrder, order));

    [Fact]
    public void StackReadyFrontier_OverEveryStack_ReleasesInLifoOrder() =>
        Assert.All(
            [
                SortWithStack(new DsaStack()),
                SortWithStack(new LinkedStack<int>()),
                SortWithStack(new DequeAsStack<int, Deque<int>>(new Deque<int>())),
                SortWithStack(new DequeAsStack<int, LinkedDeque<int>>(new LinkedDeque<int>())),
            ],
            order => Assert.Equal(LifoOrder, order));

    // 0 holds 1 and 2, both of which hold 3; 4 stands alone.
    private static PositionalGraph Diamond() => new(5, [(0, 1, 0), (0, 2, 1), (1, 3, 0), (2, 3, 0)]);

    private static List<int> SortWith<TQueue>(TQueue queue)
        where TQueue : class, IQueue<int> =>
        Sorted<QueueReadyFrontier<int, TQueue>>(new(queue));

    private static List<int> SortWithStack<TStack>(TStack stack)
        where TStack : class, IStack<int> =>
        Sorted<StackReadyFrontier<int, TStack>>(new(stack));

    private static List<int> Sorted<TFrontier>(TFrontier frontier)
        where TFrontier : struct, IReadyFrontier<int>
    {
        var graph = Diamond();
        TopologicalSortOperations.TrySort<
            PositionalGraphSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>, PositionalGraphVertices, int, PositionalChildren,
            TFrontier, HashVertexMap<int, int>>(new(graph), new(graph), frontier, new HashVertexMap<int, int>(), out var ordering);

        return ordering;
    }
}
