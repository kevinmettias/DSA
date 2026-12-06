using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;

// The arena walk both segment-tree witnesses share, built once from a leaf count because a segment
// tree's layout is fixed by it: which node indices the tree's folds visit over [0, leafCount - 1],
// each live node's two children in split order, and the dense ranking of those live indices. The
// walk splits by SegmentRange.Split, the step the structure's own folds descend by
// (SegmentRangeSplit), so the indexed view and the folds cannot disagree about the arena.
internal sealed class SegmentTreeArenaLayout
{
    private readonly int[] _childStarts;

    private readonly int[] _childCounts;

    private int _nextChild;

    public int[] Children { get; }

    public int[] Rank { get; }

    public int[] Nodes { get; }

    public int LiveCount { get; private set; }

    public SegmentTreeArenaLayout(int leafCount)
    {
        var arenaNodes = ArenaNodeCount(leafCount);

        Children = new int[AlgorithmConstants.BranchingFactor * Math.Max(leafCount - 1, 0)];
        _childStarts = new int[arenaNodes];
        _childCounts = new int[arenaNodes];
        Rank = new int[arenaNodes];
        Nodes = new int[Math.Max((AlgorithmConstants.BranchingFactor * leafCount) - 1, 0)];
        Array.Fill(Rank, -1);

        if (leafCount > 0)
        {
            Visit(new SegmentRange(0, 0, leafCount - 1));
        }
    }

    public OffsetChildren Successors(int node) =>
        new(Children, _childStarts[node], _childCounts[node]);

    // The number of arena slots the split recursion can reach, one past its largest node index, so a
    // rank table can answer for every index the structure's own arena could hold a node at.
    private static int ArenaNodeCount(int leafCount)
    {
        if (leafCount <= 0)
        {
            return 0;
        }

        var largest = LargestNode(new SegmentRange(0, 0, leafCount - 1));

        return largest + 1;
    }

    private static int LargestNode(SegmentRange range)
    {
        if (!default(SegmentRangeSplit).TrySplit(range, out var left, out var right))
        {
            return range.Node;
        }

        return Math.Max(LargestNode(left), LargestNode(right));
    }

    private void Visit(SegmentRange range)
    {
        var node = range.Node;
        Rank[node] = LiveCount;
        Nodes[LiveCount] = node;
        LiveCount++;

        if (!default(SegmentRangeSplit).TrySplit(range, out var left, out var right))
        {
            return;
        }

        _childStarts[node] = _nextChild;
        _childCounts[node] = AlgorithmConstants.BranchingFactor;
        Children[_nextChild++] = left.Node;
        Children[_nextChild++] = right.Node;

        Visit(left);
        Visit(right);
    }
}
