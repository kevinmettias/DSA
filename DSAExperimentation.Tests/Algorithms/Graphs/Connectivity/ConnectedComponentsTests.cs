using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Connectivity;

public sealed partial class ConnectedComponentsTests
{
    [Fact]
    public void Count_IsOrderIndependent_AcrossSeveralDisjointComponents()
    {
        var scrambled = ScrambledDisjointComponents();
        // BreadthFirstReduceOrder here, DepthFirstReduceOrder in the test below -
        // deliberately different, since a component count can't depend on which
        // order it explores a component in.
        var count = ConnectedComponents.Count<
            TestNode, TestTopology, ListChildren<TestNode>,
            BreadthFirstReduceOrder<TestNode>>(scrambled);

        Assert.Equal(3, count);
    }

    // Undirected (symmetric Children edges), three components: a path A-B-C, an isolated
    // D, and a pair E-F. Deliberately scrambled, not root-first, to prove the shared guard
    // makes the count correct regardless of which member of a component is enumerated first.
    private static TestNode[] ScrambledDisjointComponents()
    {
        var a = new TestNode("A");
        var b = new TestNode("B");
        var c = new TestNode("C");
        var d = new TestNode("D");
        var e = new TestNode("E");
        var f = new TestNode("F");
        a.Children.Add(b);
        b.Children.Add(a);
        b.Children.Add(c);
        c.Children.Add(b);
        e.Children.Add(f);
        f.Children.Add(e);

        return [c, a, d, f, b, e];
    }

    [Fact]
    public void Count_EmptyUniverse_ReturnsZero()
    {
        var count = ConnectedComponents.Count<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>>([]);

        Assert.Equal(0, count);
    }

    // The scrambled universe lists C first, then D, then F, so the components come back in that
    // order: A-B-C's three nodes, D alone, E-F's two.
    [Fact]
    public void ReduceEach_NodeCount_ReturnsEachComponentsSizeInFirstAppearanceOrder()
    {
        var sizes = ConnectedComponents.ReduceEach<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>, NodeCountReduceAlgebra<TestNode>, int>(ScrambledDisjointComponents(), 0);

        Assert.Equal([3, 1, 2], sizes);
    }

    [Fact]
    public void ReduceEach_Seed_StartsEveryComponentFromIt()
    {
        var sizes = ConnectedComponents.ReduceEach<
            TestNode, TestTopology, ListChildren<TestNode>,
            BreadthFirstReduceOrder<TestNode>, NodeCountReduceAlgebra<TestNode>, int>(ScrambledDisjointComponents(), 10);

        Assert.Equal([13, 11, 12], sizes);
    }

    [Fact]
    public void ReduceEach_EmptyUniverse_ReturnsNoStates()
        => Assert.Empty(ConnectedComponents.ReduceEach<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>, NodeCountReduceAlgebra<TestNode>, int>([], 0));

    // NoOpReduceAlgebra is private to ConnectedComponents and computes nothing: its Seed
    // is the state Reduce.Graph starts each fresh root's walk from, and that walk - not
    // any value threaded through it - is what marks a whole component visited. So Seed
    // is driven through Count, the only caller.
    public sealed partial class NoOpReduceAlgebraTests
    {
        [Fact]
        public void Seed_StartsOneWalkPerFreshRoot_ThatMarksItsWholeComponentVisited()
        {
            // A -> B -> C -> A, listed root-first: the walk seeded at A reaches B and C,
            // so they are skipped as roots and the cycle counts once.
            var a = new TestNode("A");
            var b = new TestNode("B");
            var c = new TestNode("C");
            a.Children.Add(b);
            b.Children.Add(c);
            c.Children.Add(a);

            var count = ConnectedComponents.Count<
                TestNode, TestTopology, ListChildren<TestNode>,
                DepthFirstReduceOrder<TestNode>>([a, b, c]);

            Assert.Equal(1, count);
        }
    }

    [Fact]
    public void Count_ValueVertexUniverse_CountsWhatTheReferenceNodesCount()
    {
        var grid = GridBoards.Chain(5);

        var byNodes = ConnectedComponents.Count<
            GridNode, GridTopology<NodePerCell>, GridChildren<NodePerCell>, DepthFirstReduceOrder<GridNode>>(
            GridBoards.PassableNodes(grid));
        var byCells = ConnectedComponents.Count<
            GridSuccessors, GridVertices, GridCell, CellChildren, DepthFirstReduceOrder<GridCell>>(
            new GridSuccessors(grid), new GridVertices(grid));

        Assert.Equal(1, byNodes);
        Assert.Equal(byNodes, byCells);
    }

    [Fact]
    public void Count_ValueVertexUniverseWithTwoIslands_CountsTwo()
    {
        var grid = GridBoards.TwoIslands();

        var count = ConnectedComponents.Count<
            GridSuccessors, GridVertices, GridCell, CellChildren, DepthFirstReduceOrder<GridCell>>(
            new GridSuccessors(grid), new GridVertices(grid));

        Assert.Equal(2, count);
    }

    [Fact]
    public void ReduceEach_ValueVertexUniverse_ReducesEachIslandOnItsOwn()
    {
        var grid = GridBoards.TwoIslands();

        var states = ConnectedComponents.ReduceEach<
            GridSuccessors, GridVertices, GridCell, CellChildren, DepthFirstReduceOrder<GridCell>,
            CountCellsAlgebra, int>(new GridSuccessors(grid), new GridVertices(grid), 0);

        Assert.Equal([2, 2], states);
    }

    private readonly struct CountCellsAlgebra : IReduceAlgebra<GridCell, int>
    {
        public static int Seed => 0;

        public static int Enter(int state, GridCell node, int depth) => state + 1;
    }
}
