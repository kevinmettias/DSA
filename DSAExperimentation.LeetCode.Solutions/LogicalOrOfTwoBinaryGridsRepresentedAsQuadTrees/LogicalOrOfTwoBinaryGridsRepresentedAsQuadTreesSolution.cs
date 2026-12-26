using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.LeetCode.Solutions.ConstructQuadTree;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Quad;
using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.LeetCode.Solutions.LogicalOrOfTwoBinaryGridsRepresentedAsQuadTrees;

// LeetCode 558. Logical Or of Two Binary Grids Represented as Quad-Trees: four
// ways to OR two quad-trees representing same-size NxN binary
// grids. OrByDirectRecursiveMerge is the canonical answer - LeetCode's own two-Node
// signature - and walks both trees together, collapsing a subtree the moment either
// side is a uniform leaf (or both sides finish uniform and agree), never
// materializing a grid at all. OrByShortcutRecurrence is that merge taken apart: what is
// known when one side is all one colour, and how four quadrants make one square.
// OrByBruteForceGridMaterialize and
// OrByFenwickGridMaterialize instead flatten both input trees back to NxN grids, OR
// them cell-by-cell, then hand the merged grid to ConstructQuadTreeSolution (LC 427)
// to rebuild - the brute-force cell scan and the row-Fenwick-tree region check
// respectively. Materializing needs the grid's size explicitly, since a QuadTreeNode
// leaf alone does not carry it (a single leaf can represent any size grid) - an
// extra required input DirectRecursiveMerge alone can do without. See
// LogicalOrOfTwoBinaryGridsRepresentedAsQuadTreesBenchmarks.cs for how the three
// compare: the two materializing arms both pay a fixed O(size^2) regardless of how
// coarse either input tree actually is, while DirectRecursiveMerge is output-
// sensitive - its cost tracks the combined node count of the two INPUT trees, not
// the grid area.
[LeetCodeQuestion("logical-or-of-two-binary-grids-represented-as-quad-trees", LeetCodeAnswerOrder.AsWritten, AnswerCheck = typeof(LogicalOrOfTwoBinaryGridsRepresentedAsQuadTreesAnswerCheck))]
internal static class LogicalOrOfTwoBinaryGridsRepresentedAsQuadTreesSolution
{
    // The textbook answer, and the arm the two materializing ones are measured against
    // (ARCHITECTURE 17.5): it walks LeetCode's own nodes and nothing else.
    public static QuadTreeNode OrByDirectRecursiveMerge(QuadTreeNode tree1, QuadTreeNode tree2)
    {
        if (tree1.IsLeaf)
        {
            return tree1.Val ? tree1 : tree2;
        }

        if (tree2.IsLeaf)
        {
            return tree2.Val ? tree2 : tree1;
        }

        var topLeft = OrByDirectRecursiveMerge(tree1.TopLeft!, tree2.TopLeft!);
        var topRight = OrByDirectRecursiveMerge(tree1.TopRight!, tree2.TopRight!);
        var bottomLeft = OrByDirectRecursiveMerge(tree1.BottomLeft!, tree2.BottomLeft!);
        var bottomRight = OrByDirectRecursiveMerge(tree1.BottomRight!, tree2.BottomRight!);

        return Joined(topLeft, topRight, bottomLeft, bottomRight);
    }

    // The same merge as a recurrence over two squares that lie on each other. A side that is all one colour is the case
    // whose answer is known, and any other pair is worked out from its quadrants.
    public static QuadTreeNode OrByShortcutRecurrence(QuadTreeNode tree1, QuadTreeNode tree2)
    {
        var merging = new ShortcutRecurrence<(QuadTreeNode First, QuadTreeNode Second), QuadTreeNode, OneSideOfOneColour>(default, new QuadrantByQuadrant());

        return merging.Replay((tree1, tree2), merging);
    }

    // True is the zero of "or" and false its one: with an all-true side the whole is true, and with an all-false side it
    // is what the other side is.
    private readonly struct OneSideOfOneColour : IPropertySource<(QuadTreeNode First, QuadTreeNode Second), QuadTreeNode>
    {
        public bool TryGetValue((QuadTreeNode First, QuadTreeNode Second) key, [MaybeNullWhen(false)] out QuadTreeNode value)
        {
            value = key switch
            {
                ({ IsLeaf: true } first, var second) => first.Val ? first : second,
                (var first, { IsLeaf: true } second) => second.Val ? second : first,
                _ => null,
            };

            return value is not null;
        }
    }

    private sealed class QuadrantByQuadrant : IRecurrence<(QuadTreeNode First, QuadTreeNode Second), QuadTreeNode>
    {
        public QuadTreeNode Replay((QuadTreeNode First, QuadTreeNode Second) state, IRecurrence<(QuadTreeNode First, QuadTreeNode Second), QuadTreeNode> rest)
        {
            var (first, second) = state;

            return Joined(
                rest.Replay((first.TopLeft!, second.TopLeft!), rest),
                rest.Replay((first.TopRight!, second.TopRight!), rest),
                rest.Replay((first.BottomLeft!, second.BottomLeft!), rest),
                rest.Replay((first.BottomRight!, second.BottomRight!), rest));
        }
    }

    private static QuadTreeNode Joined(QuadTreeNode topLeft, QuadTreeNode topRight, QuadTreeNode bottomLeft, QuadTreeNode bottomRight)
    {
        if (HasUniformLeafQuadrants(topLeft, topRight, bottomLeft, bottomRight))
        {
            return new QuadTreeNode(Val: topLeft.Val, IsLeaf: true);
        }

        return new QuadTreeNode(Val: true, IsLeaf: false)
        {
            TopLeft = topLeft,
            TopRight = topRight,
            BottomLeft = bottomLeft,
            BottomRight = bottomRight,
        };
    }

    // The merged parent is uniform exactly when all four of its quadrants are leaves
    // and all four carry the same value - the one case that collapses back to a leaf.
    private static bool HasUniformLeafQuadrants(
        QuadTreeNode topLeft, QuadTreeNode topRight, QuadTreeNode bottomLeft, QuadTreeNode bottomRight) =>
        topLeft.IsLeaf && topRight.IsLeaf && bottomLeft.IsLeaf && bottomRight.IsLeaf
        && topLeft.Val == topRight.Val && topRight.Val == bottomLeft.Val && bottomLeft.Val == bottomRight.Val;

    // Materializes both trees to grids through this repo's QuadTreeGrid and rebuilds via
    // ConstructQuadTreeSolution's own raw-cell-scan baseline, reused rather than
    // re-inlined here.
    // LeetCode's shape (ARCHITECTURE 17.4): the two trees alone. The grid they stand for is no finer than the
    // deeper tree's leaves, a side of 2^depth cells, and a coarser leaf covers whole blocks of it, so the
    // grids materialized at that side rebuild into the same tree as at any finer one.
    public static QuadTreeNode OrByBruteForceGridMaterialize(QuadTreeNode tree1, QuadTreeNode tree2)
    {
        var size = SideOf(tree1, tree2);

        return OrByBruteForceGridMaterialize(tree1, tree2, size);
    }

    public static QuadTreeNode OrByFenwickGridMaterialize(QuadTreeNode tree1, QuadTreeNode tree2)
    {
        var size = SideOf(tree1, tree2);

        return OrByFenwickGridMaterialize(tree1, tree2, size);
    }

    public static QuadTreeNode OrByBruteForceGridMaterialize(QuadTreeNode tree1, QuadTreeNode tree2, int size)
    {
        var merged = MergeGrids(tree1, tree2, size);
        return ConstructQuadTreeSolution.BuildByBruteForceCellScan(merged);
    }

    public static QuadTreeNode OrByFenwickGridMaterialize(QuadTreeNode tree1, QuadTreeNode tree2, int size)
    {
        var merged = MergeGrids(tree1, tree2, size);
        return ConstructQuadTreeSolution.BuildByRowFenwickTree(merged);
    }

    private static int SideOf(QuadTreeNode tree1, QuadTreeNode tree2)
    {
        var depth = Math.Max(DepthOf(tree1), DepthOf(tree2));

        return 1 << depth;
    }

    private static int DepthOf(QuadTreeNode? node)
    {
        if (node is null || node.IsLeaf)
        {
            return 0;
        }

        var deepest = new[] { node.TopLeft, node.TopRight, node.BottomLeft, node.BottomRight }.Max(DepthOf);

        return deepest + 1;
    }

    private static int[][] MergeGrids(QuadTreeNode tree1, QuadTreeNode tree2, int size)
    {
        var grid1 = QuadTreeGrid.Materialize(tree1, size);
        var grid2 = QuadTreeGrid.Materialize(tree2, size);

        var merged = QuadTreeGrid.Allocate(size);
        for (var row = 0; row < size; row++)
        {
            for (var col = 0; col < size; col++)
            {
                merged[row][col] = grid1[row][col] | grid2[row][col];
            }
        }

        return merged;
    }
}
