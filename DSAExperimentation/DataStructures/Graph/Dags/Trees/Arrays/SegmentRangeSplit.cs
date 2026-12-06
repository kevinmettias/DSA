using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;
using DSAExperimentation.DataStructures.SegmentTree;

namespace DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;

// The segment tree's arena as a full binary tree over its ranges: a range of more than one leaf splits
// at its midpoint into the two child ranges SegmentRange.Split names, and a range of one leaf is a
// leaf. The vertex carries its node index and the leaves it covers together, so the split is computed
// from the vertex alone, with no table: this is the witness the tree's own operations fold over
// (BinaryCutFold), where SegmentTreeSuccessors is the indexed view a general walk reads. Internal, as
// SegmentRange is; empty, so passing it costs nothing.
internal readonly struct SegmentRangeSplit : IBinarySplit<SegmentRange>
{
    public bool TrySplit(SegmentRange vertex, out SegmentRange left, out SegmentRange right)
    {
        if (vertex.Start == vertex.End)
        {
            left = default;
            right = default;
            return false;
        }

        (left, right) = vertex.Split();
        return true;
    }
}
