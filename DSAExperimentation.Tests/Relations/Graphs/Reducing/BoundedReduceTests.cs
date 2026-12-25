using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Cursors;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Reducing;
using Node = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNode<DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedChildren<int>, int>;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing;

// Bounded execution's first consumer and resumable access's (C2 and C1): the depth-first reduce over a
// caller's bounded stack of frames. Over random hashed tries every frame cursor - indexed, resumed,
// carried, materialized - enters and exits exactly the nodes, depths and order the recursive walk does;
// over random graphs the graph walk enters what Reduce.Graph enters. A path deeper than the capacity
// stops with FramesExhausted, the nodes entered being those with frames and the open path left on the
// stack; a capacity of zero enters nothing; a completed or early-stopped run leaves the stack empty. Over
// a fixed buffer the resumed and carried cursors allocate nothing per node, and the materialized one does.
public sealed class BoundedReduceTests
{
    private const int Seed = 2026;
    private const int Tries = 40;
    private const int MostWords = 60;
    private const int LongestWord = 6;
    private const int Graphs = 200;
    private const int MostVertices = 12;
    private const int LargeTrieWords = 3000;
    private const int AllocationAllowance = 1024;

    private static readonly HashedTrieSuccessors<int> Trie = default;

    [Fact]
    public void RandomHashedTries_EveryFrameCursor_EntersAndExitsAsTheRecursiveWalk()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Tries; trial++)
        {
            var root = RandomTrie(random, random.Next(1, MostWords));
            var recursive = Reduce.Tree<HashedTrieSuccessors<int>, Node, HashedTrieChildren<int>, DepthFirstReduceOrder<Node>, Events, List<(bool, Node, int)>>(
                default, root, []);

            AssertSameEvents(recursive, WalkTrie<IndexedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>>>(root));
            AssertSameEvents(recursive, WalkTrie<ResumedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>, HashMapPosition>>(root));
            AssertSameEvents(recursive, WalkTrie<CarriedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>, HashMapPosition>>(root));
            AssertSameEvents(recursive, WalkTrie<MaterializedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>>>(root));
        }
    }

    [Fact]
    public void RandomGraphs_TheGraphWalk_EntersAsReduceGraph()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Graphs; trial++)
        {
            var successors = RandomGraph(random);
            var recursive = Reduce.Graph<IntSuccessors, int, ListChildren<int>, DepthFirstReduceOrder<int>, Events, List<(bool, int, int)>, HashVertexSet<int>>(
                successors, 0, [], new HashVertexSet<int>());

            Assert.Equal(recursive, WalkGraph<IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>(successors));
            Assert.Equal(recursive, WalkGraph<MaterializedFrameCursor<int, IntSuccessors, ListChildren<int>>>(successors));
        }
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(4, 4)]
    public void APathDeeperThanTheCapacity_StopsWithTheOpenPathOnTheStack(int capacity, int entered)
    {
        var root = Chain("abcdef");
        var frames = Frames<ResumedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>, HashMapPosition>>(capacity);

        var run = BoundedReduce.DepthFirstTree<HashedTrieSuccessors<int>, Node, HashedTrieChildren<int>,
            ResumedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>, HashMapPosition>, Events, List<(bool, Node, int)>,
            GrowableIndexedBuffer<WalkFrame<Node, ResumedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>, HashMapPosition>>>>(
            default, root, [], frames);

        Assert.Equal(RunOutcome.FramesExhausted, run.Outcome);
        Assert.Equal(entered, run.State.Count);
        Assert.All(run.State, step => Assert.True(step.Item1));
        Assert.Equal(entered, frames.Count);
        Assert.All(Enumerable.Range(0, entered), depth =>
        {
            Assert.Equal(depth, frames.ElementAt(depth).Depth);
            Assert.Same(run.State[depth].Item2, frames.ElementAt(depth).Node);
        });
    }

    [Fact]
    public void APathWithinTheCapacity_CompletesAndLeavesTheStackEmpty()
    {
        var frames = Frames<IndexedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>>>(7);

        var run = BoundedReduce.DepthFirstTree<HashedTrieSuccessors<int>, Node, HashedTrieChildren<int>,
            IndexedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>>, Events, List<(bool, Node, int)>,
            GrowableIndexedBuffer<WalkFrame<Node, IndexedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>>>>>(
            default, Chain("abcdef"), [], frames);

        Assert.Equal(RunOutcome.Completed, run.Outcome);
        Assert.Equal(14, run.State.Count);
        Assert.Equal(0, frames.Count);
    }

    [Fact]
    public void AnEarlyStop_CompletesAndLeavesTheStackEmpty()
    {
        var frames = Frames<CarriedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>, HashMapPosition>>(LongestWord + 1);

        var run = BoundedReduce.DepthFirstTree<HashedTrieSuccessors<int>, Node, HashedTrieChildren<int>,
            CarriedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>, HashMapPosition>, FirstThree, List<Node>,
            GrowableIndexedBuffer<WalkFrame<Node, CarriedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>, HashMapPosition>>>>(
            default, RandomTrie(new Random(Seed), MostWords), [], frames);

        Assert.Equal((RunOutcome.Completed, 3, 0), (run.Outcome, run.State.Count, frames.Count));
    }

    [Fact]
    public void OverAFixedBuffer_TheResumedAndCarriedCursorsAllocateNothingPerNode_TheMaterializedOneDoes()
    {
        var root = RandomTrie(new Random(Seed), LargeTrieWords);

        Assert.InRange(CountingAllocation<ResumedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>, HashMapPosition>>(root), 0, AllocationAllowance);
        Assert.InRange(CountingAllocation<CarriedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>, HashMapPosition>>(root), 0, AllocationAllowance);
        Assert.True(CountingAllocation<MaterializedFrameCursor<Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>>>(root) > AllocationAllowance);
    }

    private static List<(bool, Node, int)> WalkTrie<TCursor>(Node root)
        where TCursor : struct, IFrameCursor<TCursor, Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>>
    {
        var frames = new BoundedStack<WalkFrame<Node, TCursor>, FixedIndexedBuffer<WalkFrame<Node, TCursor>>>(
            new FixedIndexedBuffer<WalkFrame<Node, TCursor>>(new WalkFrame<Node, TCursor>[LongestWord + 1]), LongestWord + 1);

        var run = BoundedReduce.DepthFirstTree<HashedTrieSuccessors<int>, Node, HashedTrieChildren<int>, TCursor, Events, List<(bool, Node, int)>,
            FixedIndexedBuffer<WalkFrame<Node, TCursor>>>(Trie, root, [], frames);

        Assert.Equal(RunOutcome.Completed, run.Outcome);
        Assert.Equal(0, frames.Count);
        return run.State;
    }

    private static List<(bool, int, int)> WalkGraph<TCursor>(IntSuccessors successors)
        where TCursor : struct, IFrameCursor<TCursor, int, IntSuccessors, ListChildren<int>>
    {
        var frames = new BoundedStack<WalkFrame<int, TCursor>, GrowableIndexedBuffer<WalkFrame<int, TCursor>>>(new(), MostVertices);

        var run = BoundedReduce.DepthFirstGraph<IntSuccessors, int, ListChildren<int>, TCursor, Events, List<(bool, int, int)>, HashVertexSet<int>,
            GrowableIndexedBuffer<WalkFrame<int, TCursor>>>(successors, 0, [], new HashVertexSet<int>(), frames);

        Assert.Equal(RunOutcome.Completed, run.Outcome);
        return run.State;
    }

    // Bytes allocated by a counting walk over a fixed buffer, after a warm-up run: the least of three
    // measured runs, the best observed steady state and not a proof of none (ARCHITECTURE 21.5). An
    // allocation per node shows in every run and fails it; one that recurs only now and then can hide in the
    // least run. Taking the least absorbs one-off noise seen in the parallel suite, plausibly a tiered-JIT
    // recompilation.
    private const int MeasuredRuns = 3;

    private static long CountingAllocation<TCursor>(Node root)
        where TCursor : struct, IFrameCursor<TCursor, Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>>
    {
        var frames = new BoundedStack<WalkFrame<Node, TCursor>, FixedIndexedBuffer<WalkFrame<Node, TCursor>>>(
            new FixedIndexedBuffer<WalkFrame<Node, TCursor>>(new WalkFrame<Node, TCursor>[LongestWord + 1]), LongestWord + 1);

        _ = Count<TCursor>(root, frames);
        var least = long.MaxValue;

        for (var measured = 0; measured < MeasuredRuns; measured++)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();
            var run = Count<TCursor>(root, frames);
            least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
            Assert.Equal(RunOutcome.Completed, run.Outcome);
        }

        return least;
    }

    private static BoundedRun<int> Count<TCursor>(Node root, BoundedStack<WalkFrame<Node, TCursor>, FixedIndexedBuffer<WalkFrame<Node, TCursor>>> frames)
        where TCursor : struct, IFrameCursor<TCursor, Node, HashedTrieSuccessors<int>, HashedTrieChildren<int>> =>
        BoundedReduce.DepthFirstTree<HashedTrieSuccessors<int>, Node, HashedTrieChildren<int>, TCursor, CountNodes, int, FixedIndexedBuffer<WalkFrame<Node, TCursor>>>(
            Trie, root, 0, frames);

    private static BoundedStack<WalkFrame<Node, TCursor>, GrowableIndexedBuffer<WalkFrame<Node, TCursor>>> Frames<TCursor>(int capacity)
        where TCursor : struct =>
        new(new GrowableIndexedBuffer<WalkFrame<Node, TCursor>>(), capacity);

    private static void AssertSameEvents(List<(bool, Node, int)> expected, List<(bool, Node, int)> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        Assert.True(expected.Zip(actual).All(pair =>
            pair.First.Item1 == pair.Second.Item1 && ReferenceEquals(pair.First.Item2, pair.Second.Item2) && pair.First.Item3 == pair.Second.Item3));
    }

    private static Node RandomTrie(Random random, int words)
    {
        var root = new Node();

        for (var word = words; word > 0; word--)
        {
            var node = root;

            for (var length = random.Next(1, LongestWord + 1); length > 0; length--)
            {
                node = node.Children.GetOrAddChildFor((char)('a' + random.Next(26)));
            }
        }

        return root;
    }

    private static Node Chain(string word)
    {
        var root = new Node();
        var node = root;

        foreach (var letter in word)
        {
            node = node.Children.GetOrAddChildFor(letter);
        }

        return root;
    }

    // A random directed graph on up to MostVertices vertices, vertex 0 the root, edges repeated and
    // self-loops allowed, so the visited set matters.
    private static IntSuccessors RandomGraph(Random random)
    {
        var vertices = random.Next(1, MostVertices + 1);
        var adjacency = Enumerable.Range(0, vertices).Select(_ => new List<int>()).ToArray();

        for (var edge = random.Next(vertices * 3); edge > 0; edge--)
        {
            adjacency[random.Next(vertices)].Add(random.Next(vertices));
        }

        return new IntSuccessors(adjacency);
    }

    private readonly struct IntSuccessors(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }

    // Every Enter (true) and Exit (false), with its node and depth.
    private readonly struct Events : IReduceAlgebra<Node, List<(bool, Node, int)>>, IReduceAlgebra<int, List<(bool, int, int)>>
    {
        static List<(bool, Node, int)> IReduceAlgebra<Node, List<(bool, Node, int)>>.Seed => [];

        static List<(bool, int, int)> IReduceAlgebra<int, List<(bool, int, int)>>.Seed => [];

        public static bool NeedsExit => true;

        static List<(bool, Node, int)> IReduceAlgebra<Node, List<(bool, Node, int)>>.Enter(List<(bool, Node, int)> state, Node node, int depth)
        {
            state.Add((true, node, depth));
            return state;
        }

        static List<(bool, Node, int)> IReduceAlgebra<Node, List<(bool, Node, int)>>.Exit(List<(bool, Node, int)> state, Node node, int depth)
        {
            state.Add((false, node, depth));
            return state;
        }

        static List<(bool, int, int)> IReduceAlgebra<int, List<(bool, int, int)>>.Enter(List<(bool, int, int)> state, int node, int depth)
        {
            state.Add((true, node, depth));
            return state;
        }

        static List<(bool, int, int)> IReduceAlgebra<int, List<(bool, int, int)>>.Exit(List<(bool, int, int)> state, int node, int depth)
        {
            state.Add((false, node, depth));
            return state;
        }
    }

    private readonly struct FirstThree : IReduceAlgebra<Node, List<Node>>
    {
        public static List<Node> Seed => [];

        public static bool StopsEarly => true;

        public static List<Node> Enter(List<Node> state, Node node, int depth)
        {
            state.Add(node);
            return state;
        }

        public static bool IsDone(List<Node> state) => state.Count == 3;
    }

    private readonly struct CountNodes : IReduceAlgebra<Node, int>
    {
        public static int Seed => 0;

        public static int Enter(int state, Node node, int depth) => state + 1;
    }
}
