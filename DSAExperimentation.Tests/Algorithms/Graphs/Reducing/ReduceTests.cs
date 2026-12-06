using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing;

public sealed partial class ReduceTests
{
    private const string ExplicitSeed = "#";

    private struct ClosedBeforeMarker;

    [Fact]
    public void Tree_DepthFirst_CountsNodes()
    {
        var root = TestTrees.NArySample();

        var count = Reduce.Tree<
            TestNode,
            TestTopology,
            ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            CountNodesReduceAlgebra,
            int>(root);

        Assert.Equal(7, count);
    }

    [Fact]
    public void Tree_BreadthFirst_CountsNodes()
    {
        var root = TestTrees.NArySample();

        var count = Reduce.Tree<
            TestNode,
            TestTopology,
            ListChildren<TestNode>,
            BreadthFirstReduceOrder<TestNode>,
            CountNodesReduceAlgebra,
            int>(root);

        Assert.Equal(7, count);
    }

    // NArySample is A -> (B -> E, F), C, (D -> G): depth-first enters A, B, E and is done there,
    // before E, B or A is exited.
    [Fact]
    public void Tree_DepthFirstAlgebraDone_StopsBeforeAnyFurtherEnterOrExit()
        => Assert.Equal("ABE", Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>, FirstThreeNamesReduceAlgebra, string>(TestTrees.NArySample()));

    // Breadth-first enters A, then B and C of the next level, and stops mid-level before D.
    [Fact]
    public void Tree_BreadthFirstAlgebraDone_StopsMidLevel()
        => Assert.Equal("ABC", Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>,
            BreadthFirstReduceOrder<TestNode>, FirstThreeNamesReduceAlgebra, string>(TestTrees.NArySample()));

    [Fact]
    public void Graph_DepthFirstAlgebraDone_StopsBeforeAnyFurtherEnterOrExit()
        => Assert.Equal("ABE", Reduce.Graph<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>, FirstThreeNamesReduceAlgebra, string>(TestTrees.NArySample()));

    // An algebra that never says it is done walks the whole tree: every name, and every Exit.
    [Fact]
    public void Tree_AlgebraNeverDone_WalksEveryNode()
        => Assert.Equal("ABEFCDG", Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>, PathReduceAlgebra, string>(TestTrees.NArySample()));

    // Roots D then B of NArySample: breadth-first puts both at depth 0 and walks one frontier, D's
    // child G before B's E and F; depth-first finishes D's subtree before starting B.
    [Fact]
    public void GraphFromAll_BreadthFirst_WalksEveryRootAsOneFrontier()
    {
        var root = TestTrees.NArySample();
        var b = root.Children[0];
        var d = root.Children[2];

        Assert.Equal("DBGEF", Reduce.GraphFromAll<
            TestNode, TestTopology, ListChildren<TestNode>,
            BreadthFirstReduceOrder<TestNode>, PathReduceAlgebra, string>([d, b], ""));
    }

    [Fact]
    public void GraphFromAll_DepthFirst_WalksTheRootsInTurn()
    {
        var root = TestTrees.NArySample();
        var b = root.Children[0];
        var d = root.Children[2];

        Assert.Equal("DGBEF", Reduce.GraphFromAll<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>, PathReduceAlgebra, string>([d, b], ""));
    }

    // B's walk enters B and E, exits E, and enters F as the third name: done, so D is never started.
    [Fact]
    public void GraphFromAll_DepthFirstAlgebraDone_SkipsTheRemainingRoots()
    {
        var root = TestTrees.NArySample();

        Assert.Equal("BE)F", Reduce.GraphFromAll<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>, FirstThreeNamesReduceAlgebra, string>([root.Children[0], root.Children[2]], ""));
    }

    [Fact]
    public void Tree_NullRoot_ReturnsSeed()
    {
        var count = Reduce.Tree<
            TestNode,
            TestTopology,
            ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            CountNodesReduceAlgebra,
            int>(null);

        Assert.Equal(0, count);
    }

    [Fact]
    public void Tree_TraversalOrderChangesTheResult()
    {
        // Unlike fold, reduce threads a single accumulator through a linearization
        // of the tree, so a non-commutative accumulate (string concatenation) gives
        // a genuinely different answer for a different traversal order.
        var root = TestTrees.NArySample();
        var preOrderPath = PathVia<DepthFirstReduceOrder<TestNode>>(root);
        var breadthFirstPath = PathVia<BreadthFirstReduceOrder<TestNode>>(root);

        Assert.Equal("ABEFCDG", preOrderPath);
        Assert.Equal("ABCDEFG", breadthFirstPath);
        Assert.NotEqual(preOrderPath, breadthFirstPath);
    }

    private static string PathVia<TOrderStrategy>(TestNode root)
        where TOrderStrategy : struct, IReduceOrderStrategy<TestNode>
        => Reduce.Tree<
            TestNode,
            TestTopology,
            ListChildren<TestNode>,
            TOrderStrategy,
            PathReduceAlgebra,
            string>(root);

    [Fact]
    public void Tree_EnterAndExit_CanExpressCrossSubtreeSequentialState()
    {
        // Something a bottom-up fold structurally cannot see: how many OTHER nodes
        // elsewhere in the tree have already finished by the time this node opens.
        // That's a global sequential fact, not a function of this node's own
        // subtree, so it needs a single accumulator threaded across both Enter and
        // Exit - exactly the capability a single-event-per-node reduce would lack.
        var root = TestTrees.NArySample();

        Reduce.Tree<
            TestNode,
            TestTopology,
            ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            ClosedBeforeOpenReduceAlgebra<ClosedBeforeMarker>,
            int>(root);

        Assert.Equal(
            new[] { ("A", 0), ("B", 0), ("E", 0), ("F", 1), ("C", 3), ("D", 4), ("G", 4) },
            ClosedBeforeOpenReduceAlgebra<ClosedBeforeMarker>.Log);
    }

    [Fact]
    public void Graph_DepthFirst_VisitsEachNodeOnceDespiteCycle()
    {
        var root = TestGraphs.CycleWithLeaf();

        var count = Reduce.Graph<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            CountNodesReduceAlgebra, int>(root);

        Assert.Equal(4, count);
    }

    [Fact]
    public void Graph_BreadthFirst_VisitsEachNodeOnceDespiteCycle()
    {
        var root = TestGraphs.CycleWithLeaf();

        var count = Reduce.Graph<
            TestNode, TestTopology, ListChildren<TestNode>,
            BreadthFirstReduceOrder<TestNode>,
            CountNodesReduceAlgebra, int>(root);

        Assert.Equal(4, count);
    }

    [Fact]
    public void Graph_DepthFirst_SkipsTheEdgeBackToTheRootAndKeepsWalking()
    {
        // C's edge back to A is the only thing the guard drops: C still closes, and the
        // walk carries on into D, A's second child.
        var root = TestGraphs.CycleWithLeaf();

        var walk = Reduce.Graph<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            NestingReduceAlgebra, string>(root);

        Assert.Equal("*(A0(B1(C2))(D1))", walk);
    }

    [Fact]
    public void Graph_NullRoot_ReturnsSeed()
    {
        var walk = Reduce.Graph<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            NestingReduceAlgebra, string>(null);

        Assert.Equal(NestingReduceAlgebra.Seed, walk);
    }

    [Fact]
    public void Graph_RootAlreadyInTheVisitedSet_ReturnsSeedWithoutWalking()
    {
        var root = TestGraphs.CycleWithLeaf();
        HashSet<TestNode> visited = [root];

        var walk = Reduce.Graph<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            NestingReduceAlgebra, string, HashVertexSet<TestNode>>(root, NestingReduceAlgebra.Seed, new HashVertexSet<TestNode>(visited));

        Assert.Equal(NestingReduceAlgebra.Seed, walk);
        Assert.Single(visited);
    }

    [Fact]
    public void Graph_VisitedSet_CarriesAcrossCalls()
    {
        // X points into the cycle, which an earlier call has already walked: sharing
        // the set is what stops the second call re-walking it from X's edge.
        var cycle = TestGraphs.CycleWithLeaf();
        var x = new TestNode("X") { Children = { cycle } };
        HashSet<TestNode> visited = [];

        var first = Reduce.Graph<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            NestingReduceAlgebra, string, HashVertexSet<TestNode>>(cycle, NestingReduceAlgebra.Seed, new HashVertexSet<TestNode>(visited));
        var second = Reduce.Graph<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            NestingReduceAlgebra, string, HashVertexSet<TestNode>>(x, NestingReduceAlgebra.Seed, new HashVertexSet<TestNode>(visited));

        Assert.Equal("*(A0(B1(C2))(D1))", first);
        Assert.Equal("*(X0)", second);
        Assert.Equal(5, visited.Count);
    }

    // An explicit seed replaces the algebra's own, so the walk text starts from it.
    [Fact]
    public void Tree_ExplicitSeed_StartsTheWalkFromIt()
    {
        var walk = Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            NestingReduceAlgebra, string>(TestTrees.NArySample(), ExplicitSeed);

        Assert.StartsWith($"{ExplicitSeed}(A0", walk);
    }

    // An empty walk answers with the caller's seed, not the algebra's: a traversal threading its
    // own hook value through Reduce must get that value back from a null root.
    [Fact]
    public void Tree_NullRootWithExplicitSeed_ReturnsThatSeed()
    {
        var walk = Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            NestingReduceAlgebra, string>(null, ExplicitSeed);

        Assert.Equal(ExplicitSeed, walk);
    }

    [Fact]
    public void Graph_RootAlreadyVisitedWithExplicitSeed_ReturnsThatSeed()
    {
        var root = TestGraphs.CycleWithLeaf();

        var walk = Reduce.Graph<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            NestingReduceAlgebra, string, HashVertexSet<TestNode>>(root, ExplicitSeed, new HashVertexSet<TestNode>([root]));

        Assert.Equal(ExplicitSeed, walk);
    }

    // The universe walk answers exactly what the list walk answers, in the same order: one guard
    // stores a hash and the other an index, and neither changes which cells are reached.
    [Fact]
    public void Graph_UniverseWalk_VisitsTheSameCellsInTheSameOrderAsTheListForm()
    {
        var grid = new Grid(3, 3);
        var successors = new GridSuccessors(grid);
        var start = new GridCell(0, 0);

        var viaList = Reduce.Graph<
            GridSuccessors, GridCell, CellChildren,
            DepthFirstReduceOrder<GridCell>,
            CollectCellsAlgebra, List<GridCell>, HashVertexSet<GridCell>>(successors, start, [], new HashVertexSet<GridCell>());

        var viaUniverse = Reduce.Graph<
            GridSuccessors, GridVertices, GridCell, CellChildren,
            DepthFirstReduceOrder<GridCell>,
            CollectCellsAlgebra, List<GridCell>>(successors, new GridVertices(grid), start);

        Assert.Equal(viaList, viaUniverse);
    }

    // A dense visited set shared across calls: the second walk starts inside what the first reached,
    // so it enters nothing, exactly as a shared hash set behaves - only the storage differs.
    [Fact]
    public void Graph_DenseVisitedSet_CarriesAcrossCalls()
    {
        var grid = new Grid(3, 3);
        var successors = new GridSuccessors(grid);
        var visited = new DenseVertexSet<GridCell, GridVertices>(new GridVertices(grid));

        var first = Reduce.Graph<
            GridSuccessors, GridCell, CellChildren,
            DepthFirstReduceOrder<GridCell>,
            CollectCellsAlgebra, List<GridCell>, DenseVertexSet<GridCell, GridVertices>>(
            successors, new GridCell(0, 0), [], visited);
        var second = Reduce.Graph<
            GridSuccessors, GridCell, CellChildren,
            DepthFirstReduceOrder<GridCell>,
            CollectCellsAlgebra, List<GridCell>, DenseVertexSet<GridCell, GridVertices>>(
            successors, new GridCell(2, 2), [], visited);

        Assert.Equal(grid.Rows * grid.Cols, first.Count);
        Assert.Empty(second);
        Assert.True(visited.Contains(new GridCell(1, 1)));
    }

    // The visited set is a bool array keyed by the vertex's own index, so no vertex is ever hashed.
    [Fact]
    public void Graph_UniverseWalk_HashesNoVertex()
    {
        var vertices = new ArrayVertices<NoHashVertex>(NoHashTree());

        var count = Reduce.Graph<
            NoHashSuccessors, ArrayVertices<NoHashVertex>, NoHashVertex, NoHashChildren,
            DepthFirstReduceOrder<NoHashVertex>,
            CountNoHashAlgebra, int>(default, vertices, new NoHashVertex(0));

        Assert.Equal(NoHashVertexCount, count);
    }

    // One IndexOf per ShouldVisit and none elsewhere: seven vertices, each admitted once.
    [Fact]
    public void Graph_CountingUniverse_AsksIndexOfOncePerVertex()
    {
        var indexOfCalls = new int[1];
        var vertices = new CountingVertices<NoHashVertex>(
            new ArrayVertices<NoHashVertex>(NoHashTree()), indexOfCalls);

        var count = Reduce.Graph<
            NoHashSuccessors, CountingVertices<NoHashVertex>, NoHashVertex, NoHashChildren,
            DepthFirstReduceOrder<NoHashVertex>,
            CountNoHashAlgebra, int>(default, vertices, new NoHashVertex(0));

        Assert.Equal(NoHashVertexCount, count);
        Assert.Equal(NoHashVertexCount, indexOfCalls[0]);
    }

    private const int NoHashVertexCount = 7;

    private static NoHashVertex[] NoHashTree() =>
        [.. Enumerable.Range(0, NoHashVertexCount).Select(id => new NoHashVertex(id))];

    private readonly struct CollectCellsAlgebra : IReduceAlgebra<GridCell, List<GridCell>>
    {
        public static List<GridCell> Seed => [];

        public static List<GridCell> Enter(List<GridCell> state, GridCell node, int depth)
        {
            state.Add(node);
            return state;
        }
    }

    // A value vertex that refuses to be hashed, so a walk that reached for a HashSet would throw
    // rather than quietly pass. The tree is a perfect binary tree in heap layout.
    private readonly struct NoHashVertex(int id) : IEquatable<NoHashVertex>
    {
        public int Id { get; } = id;

        public bool Equals(NoHashVertex other) => Id == other.Id;

        public override bool Equals(object? obj) => obj is NoHashVertex other && Equals(other);

        public override int GetHashCode()
            => throw new InvalidOperationException("The dense walk must not hash a vertex.");
    }

    private readonly struct NoHashChildren(NoHashVertex vertex) : IChildren<NoHashVertex>
    {
        private readonly int _first = (2 * vertex.Id) + 1;

        public int Count => _first >= NoHashVertexCount ? 0 : Math.Min(2, NoHashVertexCount - _first);

        public NoHashVertex Get(int index) => new(_first + index);
    }

    private readonly struct NoHashSuccessors : ITreeSuccessors<NoHashVertex, NoHashChildren>
    {
        public NoHashChildren Successors(NoHashVertex vertex) => new(vertex);
    }

    private readonly struct CountNoHashAlgebra : IReduceAlgebra<NoHashVertex, int>
    {
        public static int Seed => 0;

        public static int Enter(int state, NoHashVertex node, int depth) => state + 1;
    }
}
