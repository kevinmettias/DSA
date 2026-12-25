using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

// The segment-tree witness held to P2.5's tree suite (through ArrayTreeSuccessorContractTests) and to
// the structure's own arena: the walk visits exactly the node indices SegmentRange.Split's recursion
// visits, and a TreeFold over the witness, combining in split order, gives every live node the value
// SegmentTreeBuild stored there. The monoid is concatenation, which is not commutative, so a witness
// that swapped a node's two children would fold a different value.
public sealed partial class SegmentTreeSuccessorsTests
{
    // Reversing a node's children changes a concatenation but not a sum, which is why the algebra is
    // not Addition: the agreement has to be sensitive to the order the witness states.
    private static readonly string[] Samples = ["0", "1", "2", "3", "4", "5"];

    public static TheoryData<int> LeafCounts => new() { 1, 2, 5, 6 };

    [Theory]
    [MemberData(nameof(LeafCounts))]
    public void Walk_VisitsExactlyTheNodesTheStructuresRecursionVisits(int leafCount)
    {
        var walked = Walk(new SegmentTreeSuccessors(leafCount), leafCount);

        Assert.Equal(
            SegmentTreeArenas.Ranges(leafCount).Keys.OrderBy(node => node), walked.OrderBy(node => node));
    }

    [Theory]
    [MemberData(nameof(LeafCounts))]
    public void Fold_EveryLiveNode_MatchesTheBuiltArena(int leafCount)
    {
        var initial = Samples[..leafCount];
        var arena = BuiltArena(initial);
        var ranges = SegmentTreeArenas.Ranges(leafCount);
        var recorded = new Dictionary<int, string>();

        TreeFold.Fold<SegmentTreeSuccessors, int, OffsetChildren, RecordingAlgebra, string>(
            new SegmentTreeSuccessors(leafCount), 0, new RecordingAlgebra(initial, ranges, recorded));

        foreach (var node in ranges.Keys)
        {
            Assert.Equal(arena.Get(node), recorded[node]);
        }
    }

    // The address of the fold above: the witness really is the arena's child relation, so a leaf's
    // view is empty and an internal node's view is its two split children in order.
    [Fact]
    public void Successors_Leaf_LeadsNowhere()
    {
        var successors = new SegmentTreeSuccessors(5);
        var leaf = successors.Successors(5);

        Assert.Equal(0, leaf.Count);
    }

    private static SegmentTreeArray<string> BuiltArena(string[] initial)
    {
        var arena = new SegmentTreeArray<string>(initial.Length);

        SegmentTreeBuild.Fill<string, TextConcat>(
            arena, new SegmentRange(0, 0, initial.Length - 1), initial);

        return arena;
    }

    private static HashSet<int> Walk(SegmentTreeSuccessors successors, int leafCount)
    {
        var visited = new HashSet<int>();

        if (leafCount > 0)
        {
            Collect(0, successors, visited);
        }

        return visited;
    }

    private static void Collect(int node, SegmentTreeSuccessors successors, HashSet<int> visited)
    {
        if (!visited.Add(node))
        {
            return;
        }

        var children = successors.Successors(node);

        for (var index = 0; index < children.Count; index++)
        {
            Collect(children.Get(index), successors, visited);
        }
    }

    // Concatenation in split order: the identity is the empty string and Combine keeps its operands'
    // order, so the folded value is the node's leaf run read left to right.
    private readonly struct TextConcat : IMonoid<string>
    {
        public static string Identity => string.Empty;

        public static string Combine(string left, string right) => string.Concat(left, right);
    }

    // Records every node's folded value so the test can compare the whole arena, not only its root.
    private readonly struct RecordingAlgebra(
        string[] initial,
        Dictionary<int, (int Start, int End)> ranges,
        Dictionary<int, string> recorded) : IFoldAlgebra<int, string>
    {
        public string Empty => string.Empty;

        public string Combine(int node, ReadOnlySpan<string> children)
        {
            var (start, end) = ranges[node];

            if (start == end)
            {
                recorded[node] = initial[start];

                return initial[start];
            }

            var value = string.Concat(children[0], children[1]);
            recorded[node] = value;

            return value;
        }
    }
}
