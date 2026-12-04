using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.SegmentTree;

namespace DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;

// The arena walk both segment-tree witnesses share, built once from a leaf count because a segment
// tree's layout is fixed by it: which node indices SegmentTreeBuild and the tree's own recursions
// visit over [0, leafCount - 1], each live node's two children in split order, and the dense ranking
// of those live indices. SegmentTreeIndex's child arithmetic and the Split midpoint are the steps the
// structure itself walks by, read from their one source rather than restated here.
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
            Visit(0, 0, leafCount - 1);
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

        var largest = LargestNode(0, 0, leafCount - 1);

        return largest + 1;
    }

    private static int LargestNode(int node, int start, int end)
    {
        if (start == end)
        {
            return node;
        }

        var mid = start + ((end - start) / AlgorithmConstants.HalvingFactor);
        var left = LargestNode(SegmentTreeIndex.LeftChild(node), start, mid);
        var right = LargestNode(SegmentTreeIndex.RightChild(node), mid + 1, end);

        return Math.Max(left, right);
    }

    private void Visit(int node, int start, int end)
    {
        Rank[node] = LiveCount;
        Nodes[LiveCount] = node;
        LiveCount++;

        if (start == end)
        {
            return;
        }

        var mid = start + ((end - start) / AlgorithmConstants.HalvingFactor);
        var left = SegmentTreeIndex.LeftChild(node);
        var right = SegmentTreeIndex.RightChild(node);

        _childStarts[node] = _nextChild;
        _childCounts[node] = AlgorithmConstants.BranchingFactor;
        Children[_nextChild++] = left;
        Children[_nextChild++] = right;

        Visit(left, start, mid);
        Visit(right, mid + 1, end);
    }
}
