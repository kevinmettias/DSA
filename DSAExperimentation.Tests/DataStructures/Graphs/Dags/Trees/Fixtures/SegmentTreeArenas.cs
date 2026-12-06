using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Fixtures;

// The arena SegmentRange.Split's recursion visits, computed from the structure's own arithmetic
// rather than from the witness under test: every node index with the leaf range it covers, in split
// order. The witnesses are compared with this, so an agreement test cannot pass by agreeing with
// itself.
internal static class SegmentTreeArenas
{
    public static Dictionary<int, (int Start, int End)> Ranges(int leafCount)
    {
        var ranges = new Dictionary<int, (int Start, int End)>();

        if (leafCount > 0)
        {
            AddRanges(0, 0, leafCount - 1, ranges);
        }

        return ranges;
    }

    private static void AddRanges(
        int node, int start, int end, Dictionary<int, (int Start, int End)> ranges)
    {
        ranges[node] = (start, end);

        if (start == end)
        {
            return;
        }

        var mid = start + ((end - start) / AlgorithmConstants.HalvingFactor);

        AddRanges(SegmentTreeIndex.LeftChild(node), start, mid, ranges);
        AddRanges(SegmentTreeIndex.RightChild(node), mid + 1, end, ranges);
    }
}
