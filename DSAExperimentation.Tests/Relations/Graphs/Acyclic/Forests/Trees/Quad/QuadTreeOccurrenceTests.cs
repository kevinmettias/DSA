using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Quad;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Quad;

// The tree of occurrences, the third identity the quad tree needs (program B's first item, option (c)):
// a vertex is a node at a path. One leaf object hung in all four quadrants is two vertices by node
// reference or structure, and five occurrences, which a graph-tier walk now enters as the tree tier does.
// On random grids built into quad trees and then compressed - every structurally equal subtree made one
// shared object, so the node graph is a DAG - the graph-tier walk over occurrences still enters every
// occurrence once, and each leaf's path names the square of the grid it paints. Paths step into
// quadrants in reading order and stop at depth 31; occurrences are equal by path alone; malformed nodes
// are refused as QuadTreeSuccessors refuses them.
public sealed class QuadTreeOccurrenceTests
{
    private const int Seed = 2026;
    private const int Trials = 200;
    private const int LargestSideExponent = 5;

    [Fact]
    public void ASharedQuadrant_IsFiveOccurrences_AsTheTreeTierEntersIt()
    {
        var leaf = new QuadTreeNode(true, true);
        var root = Internal(leaf, leaf, leaf, leaf);

        var occurrences = WalkOccurrences(root);

        Assert.Equal(5, occurrences.Count);
        Assert.Equal(5, occurrences.Select(occurrence => occurrence.Path).Distinct().Count());
        Assert.Equal(4, occurrences.Count(occurrence => ReferenceEquals(occurrence.Node, leaf)));
    }

    [Fact]
    public void RandomCompressedQuadTrees_AreWalkedOccurrenceByOccurrence_EachLeafPaintingItsSquare()
    {
        var random = new Random(Seed);
        var sharingTrials = 0;

        for (var trial = 0; trial < Trials; trial++)
        {
            var side = 1 << random.Next(LargestSideExponent + 1);
            var grid = RandomGrid(random, side);
            var root = Compress(Build(grid, 0, 0, side), []);

            var occurrences = WalkOccurrences(root);
            var treeTier = Reduce.Tree<QuadTreeSuccessors, QuadTreeNode, QuadTreeChildren, DepthFirstReduceOrder<QuadTreeNode>, CountNodes, int>(
                default, root, 0);

            Assert.Equal(treeTier, occurrences.Count);
            sharingTrials += occurrences.Select(occurrence => occurrence.Node).Distinct(ReferenceEqualityComparer.Instance).Count() < occurrences.Count ? 1 : 0;

            var painted = QuadTreeGrid.Allocate(side);

            foreach (var occurrence in occurrences.Where(occurrence => occurrence.Node.IsLeaf))
            {
                var (square, row, col) = SquareOf(occurrence.Path, side);

                for (var r = row; r < row + square; r++)
                {
                    for (var c = col; c < col + square; c++)
                    {
                        Assert.Equal(0, painted[r][c]);
                        painted[r][c] = occurrence.Node.Val ? 1 : 2;
                    }
                }
            }

            Assert.Equal(grid.Select(row => row.Select(cell => cell == 1 ? 1 : 2)), painted);
        }

        // The compression shared nodes in most trials, so occurrences were told apart where nodes were not.
        Assert.True(sharingTrials > Trials / 2);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 0, 1)]
    [InlineData(2, 1, 0)]
    [InlineData(3, 1, 1)]
    public void Quadrant_StepsInReadingOrder(int quadrant, int row, int col) =>
        Assert.Equal(new QuadTreePath(2, 2 + row, 4 + col), new QuadTreePath(1, 1, 2).Quadrant(quadrant));

    [Fact]
    public void Quadrant_PastTheDeepestPath_IsRefused() =>
        Assert.Throws<InvalidOperationException>(() => new QuadTreePath(QuadTreePath.MaxDepth, 0, 0).Quadrant(0));

    [Fact]
    public void Quadrant_NotOneOfTheFour_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => QuadTreePath.Root.Quadrant(4));

    [Fact]
    public void Occurrences_AreEqualByPathAlone()
    {
        var path = new QuadTreePath(1, 0, 1);

        Assert.Equal(new QuadTreeOccurrence(new QuadTreeNode(true, true), path), new QuadTreeOccurrence(new QuadTreeNode(false, true), path));
        Assert.NotEqual(new QuadTreeOccurrence(new QuadTreeNode(true, true), path), new QuadTreeOccurrence(new QuadTreeNode(true, true), path.Quadrant(0)));
        Assert.NotEqual(new QuadTreeOccurrence(new QuadTreeNode(true, true), path), new QuadTreeOccurrence(new QuadTreeNode(true, true), new QuadTreePath(1, 0, 0)));
    }

    [Fact]
    public void Successors_ANodeMissingAQuadrant_IsRefusedAsTheNodeWitnessRefusesIt()
    {
        var broken = new QuadTreeNode(false, false) { TopLeft = new QuadTreeNode(true, true) };

        Assert.Throws<ArgumentException>(() => default(QuadTreeOccurrenceSuccessors).Successors(QuadTreeOccurrence.RootOf(broken)));
    }

    // A graph-tier walk over occurrences, keeping the one-argument hashed set: the occurrence's own
    // equality, which is its path's.
    private static List<QuadTreeOccurrence> WalkOccurrences(QuadTreeNode root) =>
        Reduce.Graph<QuadTreeOccurrenceSuccessors, QuadTreeOccurrence, QuadTreeOccurrenceChildren, DepthFirstReduceOrder<QuadTreeOccurrence>,
            RecordOccurrences, List<QuadTreeOccurrence>, HashVertexSet<QuadTreeOccurrence>>(
            default, QuadTreeOccurrence.RootOf(root), [], new HashVertexSet<QuadTreeOccurrence>());

    // The square a path names on a grid of the given side: its side and top-left cell.
    private static (int Square, int Row, int Col) SquareOf(QuadTreePath path, int side)
    {
        var square = side >> path.Depth;
        return (square, path.Row * square, path.Col * square);
    }

    private static int[][] RandomGrid(Random random, int side)
    {
        var block = 1 << random.Next(int.Log2(side) + 1);
        var grid = QuadTreeGrid.Allocate(side);

        for (var row = 0; row < side; row += block)
        {
            for (var col = 0; col < side; col += block)
            {
                var value = random.Next(2);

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

    // The quad tree of a square of the grid: a leaf where the square is one value, else four quadrants.
    private static QuadTreeNode Build(int[][] grid, int row, int col, int side)
    {
        if (side == 1)
        {
            return new QuadTreeNode(grid[row][col] == 1, true);
        }

        var half = side / 2;
        var quadrants = new[]
        {
            Build(grid, row, col, half), Build(grid, row, col + half, half),
            Build(grid, row + half, col, half), Build(grid, row + half, col + half, half),
        };

        return quadrants.All(quadrant => quadrant.IsLeaf && quadrant.Val == quadrants[0].Val)
            ? new QuadTreeNode(quadrants[0].Val, true)
            : Internal(quadrants[0], quadrants[1], quadrants[2], quadrants[3]);
    }

    // Every structurally equal subtree replaced by one shared object: hash-consing by the record's
    // equality, so the result shares equal quadrants by reference, as a compressed quad tree does.
    private static QuadTreeNode Compress(QuadTreeNode node, Dictionary<QuadTreeNode, QuadTreeNode> interned)
    {
        if (!node.IsLeaf)
        {
            node = Internal(
                Compress(node.TopLeft!, interned), Compress(node.TopRight!, interned),
                Compress(node.BottomLeft!, interned), Compress(node.BottomRight!, interned));
        }

        if (!interned.TryGetValue(node, out var shared))
        {
            shared = node;
            interned[node] = node;
        }

        return shared;
    }

    private static QuadTreeNode Internal(QuadTreeNode topLeft, QuadTreeNode topRight, QuadTreeNode bottomLeft, QuadTreeNode bottomRight) =>
        new(false, false) { TopLeft = topLeft, TopRight = topRight, BottomLeft = bottomLeft, BottomRight = bottomRight };

    private readonly struct RecordOccurrences : IReduceAlgebra<QuadTreeOccurrence, List<QuadTreeOccurrence>>
    {
        public static List<QuadTreeOccurrence> Seed => [];

        public static List<QuadTreeOccurrence> Enter(List<QuadTreeOccurrence> state, QuadTreeOccurrence node, int depth)
        {
            state.Add(node);
            return state;
        }
    }

    private readonly struct CountNodes : IReduceAlgebra<QuadTreeNode, int>
    {
        public static int Seed => 0;

        public static int Enter(int state, QuadTreeNode node, int depth) => state + 1;
    }
}
