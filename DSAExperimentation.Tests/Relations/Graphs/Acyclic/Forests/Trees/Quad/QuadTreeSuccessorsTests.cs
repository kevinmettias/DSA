using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Quad;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Quad;

// AR2.4: the quad tree read by the general engines through its successor witness. Random grids built
// into quad trees here, TreeFold and both reduces walking them: size, height and leaf count match the
// construction, every node is entered exactly once (by reference - equal subtrees are distinct nodes),
// and the painted area two ways - a fold of each leaf's share, a reduce of each leaf's cells at its depth -
// equals the grid's own count of ones and QuadTreeGrid.Materialize's, an independent consumer. The
// quadrants come in reading order, and full-or-none is refused where it is read, not before.
public sealed class QuadTreeSuccessorsTests
{
    private const int Seed = 2026;
    private const int Trials = 300;
    private const int LargestSideExponent = 5;

    [Fact]
    public void RandomQuadTrees_MatchTheirConstructionAndTheirGrid()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trials; trial++)
        {
            var side = 1 << random.Next(LargestSideExponent + 1);
            var grid = RandomBlockGrid(random, side);
            var built = Build(grid, 0, 0, side);
            var successors = default(QuadTreeSuccessors);

            Assert.Equal(built.Size, TreeFold.Fold<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, SizeAlgebra<QuadTreeNode>, int>(successors, built.Node, default));
            Assert.Equal(built.Height, TreeFold.Fold<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, HeightAlgebra<QuadTreeNode>, int>(successors, built.Node, default));
            Assert.Equal(built.Leaves, TreeFold.Fold<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, LeafCount, int>(successors, built.Node, default));

            var ones = grid.Sum(row => row.Count(cell => cell == 1));
            var share = TreeFold.Fold<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, PaintedShare, double>(successors, built.Node, default);

            Assert.Equal(ones, (int)(share * side * side));
            Assert.Equal(ones, QuadTreeGrid.Materialize(built.Node, side).Sum(row => row.Count(cell => cell == 1)));
            Assert.Equal(ones, Reduce.Tree<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, DepthFirstReduceOrder<QuadTreeNode>, PaintedCells, PaintedArea>(
                successors, built.Node, new PaintedArea(side)).Cells);

            AssertEachNodeEnteredOnce(Reduce.Tree<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, DepthFirstReduceOrder<QuadTreeNode>, Recording, List<QuadTreeNode>>(
                successors, built.Node, []), built.Size);
            AssertEachNodeEnteredOnce(Reduce.Tree<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, BreadthFirstReduceOrder<QuadTreeNode>, Recording, List<QuadTreeNode>>(
                successors, built.Node, []), built.Size);
        }
    }

    [Fact]
    public void InternalNode_ChildrenAreItsQuadrantsInReadingOrder()
    {
        var node = Internal(Leaf(true), Leaf(false), Leaf(false), Leaf(true));
        var children = default(QuadTreeSuccessors).Successors(node);

        Assert.Equal(4, children.Count);
        Assert.Same(node.TopLeft, children.Get(0));
        Assert.Same(node.TopRight, children.Get(1));
        Assert.Same(node.BottomLeft, children.Get(2));
        Assert.Same(node.BottomRight, children.Get(3));
    }

    [Fact]
    public void Leaf_HasNoChildren()
    {
        Assert.Equal(0, default(QuadTreeSuccessors).Successors(Leaf(true)).Count);
        Assert.Equal(0, default(QuadTreeChildren).Count);
    }

    [Fact]
    public void SingleLeafTree_IsOneNodeOfHeightOne()
    {
        var successors = default(QuadTreeSuccessors);

        Assert.Equal(1, TreeFold.Fold<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, SizeAlgebra<QuadTreeNode>, int>(successors, Leaf(true), default));
        Assert.Equal(1, TreeFold.Fold<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, HeightAlgebra<QuadTreeNode>, int>(successors, Leaf(true), default));
        Assert.Equal(1.0, TreeFold.Fold<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, PaintedShare, double>(successors, Leaf(true), default));
    }

    [Fact]
    public void ChildOutsideTheFour_IsRefused()
    {
        var children = default(QuadTreeSuccessors).Successors(Internal(Leaf(true), Leaf(false), Leaf(false), Leaf(true)));

        Assert.Throws<ArgumentOutOfRangeException>(() => children.Get(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => children.Get(4));
        Assert.Throws<ArgumentOutOfRangeException>(() => default(QuadTreeSuccessors).Successors(Leaf(true)).Get(0));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void InternalNodeMissingAQuadrant_IsRefused(int missing)
    {
        QuadTreeNode?[] quadrants = [Leaf(true), Leaf(false), Leaf(true), Leaf(false)];
        quadrants[missing] = null;
        var node = new QuadTreeNode(false, false)
        {
            TopLeft = quadrants[0], TopRight = quadrants[1], BottomLeft = quadrants[2], BottomRight = quadrants[3],
        };

        Assert.Throws<ArgumentException>(() => default(QuadTreeSuccessors).Successors(node));
    }

    [Fact]
    public void LeafHoldingAQuadrant_IsRefused() =>
        Assert.Throws<ArgumentException>(() => default(QuadTreeSuccessors).Successors(new QuadTreeNode(true, true) { BottomRight = Leaf(true) }));

    // Refused where it is read: a malformed node two levels down stops a fold of the whole tree, while a
    // fold of a sibling subtree that does not reach it finishes.
    [Fact]
    public void MalformedNode_IsRefusedOnlyWhenAWalkReachesIt()
    {
        var malformed = new QuadTreeNode(false, false) { TopLeft = Leaf(true) };
        var sound = Internal(Leaf(true), Leaf(true), Leaf(false), Leaf(false));
        var root = Internal(Internal(malformed, Leaf(true), Leaf(true), Leaf(true)), sound, Leaf(false), Leaf(true));
        var successors = default(QuadTreeSuccessors);

        Assert.Throws<ArgumentException>(() => TreeFold.Fold<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, SizeAlgebra<QuadTreeNode>, int>(successors, root, default));
        Assert.Equal(5, TreeFold.Fold<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, SizeAlgebra<QuadTreeNode>, int>(successors, sound, default));
    }

    // QuadTreeNode is a record, so four leaves of one colour are four equal values; the tree tier keeps no
    // visited set, so it still enters each of them.
    [Fact]
    public void EqualQuadrants_AreEachEntered()
    {
        var root = Internal(Leaf(true), Leaf(true), Leaf(true), Leaf(true));

        Assert.Equal(root.TopLeft, root.BottomRight);
        AssertEachNodeEnteredOnce(Reduce.Tree<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, DepthFirstReduceOrder<QuadTreeNode>, Recording, List<QuadTreeNode>>(
            default, root, []), 5);
    }

    // Program B's first identity case (the review of cc92615f): the same tree walked at the graph tier keeps
    // a visited set, and which vertices it counts as one is the set's identity witness. Under the record's
    // structural equality - the one-argument hashed set's - the four equal leaves are one vertex and the
    // walk enters two nodes; under reference identity each node is its own vertex and the walk enters all
    // five, as the tree tier does. The identity is now in the walk's type rather than in a comparer hidden
    // inside a backing collection.
    [Fact]
    public void EqualQuadrants_AtTheGraphTier_AreOneVertexStructurally_AndFiveByReference()
    {
        var root = Internal(Leaf(true), Leaf(true), Leaf(true), Leaf(true));

        Assert.Equal(2, WalkUnder<StructuralIdentity<QuadTreeNode>>(root).Count);
        Assert.Equal(2, WalkUnder(root, new HashVertexSet<QuadTreeNode>()).Count);
        AssertEachNodeEnteredOnce(WalkUnder<ReferenceIdentity<QuadTreeNode>>(root), 5);
    }

    // Reference identity is node identity, not occurrence identity: one leaf object hung in all four
    // quadrants - a subtree shared by reference, as a compressed quad tree shares equal quadrants - is one
    // vertex to it, while the tree tier, which keeps no identity at all, enters it four times.
    [Fact]
    public void ASharedQuadrant_IsOneVertexByReference_AndFourOccurrencesToTheTreeTier()
    {
        var leaf = Leaf(true);
        var root = Internal(leaf, leaf, leaf, leaf);

        Assert.Equal(2, WalkUnder<ReferenceIdentity<QuadTreeNode>>(root).Count);
        Assert.Equal(5, Reduce.Tree<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, DepthFirstReduceOrder<QuadTreeNode>, Recording, List<QuadTreeNode>>(
            default, root, []).Count);
    }

    private static List<QuadTreeNode> WalkUnder<TIdentity>(QuadTreeNode root)
        where TIdentity : struct, IVertexIdentity<QuadTreeNode>
        => WalkUnder(root, new HashVertexSet<QuadTreeNode, TIdentity>());

    private static List<QuadTreeNode> WalkUnder<TVisited>(QuadTreeNode root, TVisited visited)
        where TVisited : struct, IVertexSet<QuadTreeNode>
        => Reduce.Graph<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, DepthFirstReduceOrder<QuadTreeNode>, Recording, List<QuadTreeNode>, TVisited>(
            default, root, [], visited);

    private static void AssertEachNodeEnteredOnce(List<QuadTreeNode> entered, int size)
    {
        Assert.Equal(size, entered.Count);
        Assert.Equal(size, entered.ToHashSet(ReferenceEqualityComparer.Instance).Count);
    }

    // A grid of side 2^k painted in random square blocks of a random side 2^j, so leaves fall at every
    // level from the root down to single cells.
    private static int[][] RandomBlockGrid(Random random, int side)
    {
        var block = 1 << random.Next(int.Log2(side) + 1);
        var density = random.NextDouble();
        var grid = QuadTreeGrid.Allocate(side);

        for (var row = 0; row < side; row += block)
        {
            for (var col = 0; col < side; col += block)
            {
                var value = random.NextDouble() < density ? 1 : 0;

                for (var r = row; r < row + block; r++)
                {
                    for (var c = col; c < col + block; c++)
                    {
                        grid[r][c] = value;
                    }
                }
            }
        }

        return grid;
    }

    // The quad tree of a square region, with what its construction says it holds.
    private static Built Build(int[][] grid, int row, int col, int side)
    {
        if (IsUniform(grid, row, col, side))
        {
            return new Built(Leaf(grid[row][col] == 1), 1, 1, 1);
        }

        var half = side / 2;
        Built[] quadrants =
        [
            Build(grid, row, col, half), Build(grid, row, col + half, half),
            Build(grid, row + half, col, half), Build(grid, row + half, col + half, half),
        ];

        return new Built(
            Internal(quadrants[0].Node, quadrants[1].Node, quadrants[2].Node, quadrants[3].Node),
            1 + quadrants.Sum(quadrant => quadrant.Size),
            1 + quadrants.Max(quadrant => quadrant.Height),
            quadrants.Sum(quadrant => quadrant.Leaves));
    }

    private static bool IsUniform(int[][] grid, int row, int col, int side)
    {
        for (var r = row; r < row + side; r++)
        {
            for (var c = col; c < col + side; c++)
            {
                if (grid[r][c] != grid[row][col])
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static QuadTreeNode Leaf(bool value) => new(value, true);

    private static QuadTreeNode Internal(QuadTreeNode topLeft, QuadTreeNode topRight, QuadTreeNode bottomLeft, QuadTreeNode bottomRight) =>
        new(false, false) { TopLeft = topLeft, TopRight = topRight, BottomLeft = bottomLeft, BottomRight = bottomRight };

    private readonly record struct Built(QuadTreeNode Node, int Size, int Height, int Leaves);

    // How many leaves a subtree has.
    private readonly struct LeafCount : IFoldAlgebra<QuadTreeNode, int>
    {
        public int Empty => 0;

        public int Combine(QuadTreeNode node, ReadOnlySpan<int> children)
        {
            if (children.IsEmpty)
            {
                return 1;
            }

            var leaves = 0;

            foreach (var count in children)
            {
                leaves += count;
            }

            return leaves;
        }
    }

    // The share of its region a subtree paints: a leaf all or nothing, an internal node the mean of its
    // quadrants'. Every share is a multiple of 4^-depth, which a double holds exactly at these depths.
    private readonly struct PaintedShare : IFoldAlgebra<QuadTreeNode, double>
    {
        public double Empty => 0;

        public double Combine(QuadTreeNode node, ReadOnlySpan<double> children)
        {
            if (children.IsEmpty)
            {
                return node.Val ? 1 : 0;
            }

            var total = 0.0;

            foreach (var share in children)
            {
                total += share;
            }

            return total / children.Length;
        }
    }

    // The cells painted so far, counted from each painted leaf's depth: its region's side halves per level.
    private sealed class PaintedArea(int side)
    {
        public int Side { get; } = side;

        public int Cells { get; set; }
    }

    private readonly struct PaintedCells : IReduceAlgebra<QuadTreeNode, PaintedArea>
    {
        public static PaintedArea Seed => new(1);

        public static PaintedArea Enter(PaintedArea state, QuadTreeNode node, int depth)
        {
            if (node is { IsLeaf: true, Val: true })
            {
                var regionSide = state.Side >> depth;
                state.Cells += regionSide * regionSide;
            }

            return state;
        }
    }

    // Records the order nodes are entered in.
    private readonly struct Recording : IReduceAlgebra<QuadTreeNode, List<QuadTreeNode>>
    {
        public static List<QuadTreeNode> Seed => [];

        public static List<QuadTreeNode> Enter(List<QuadTreeNode> state, QuadTreeNode node, int depth)
        {
            state.Add(node);
            return state;
        }
    }
}
