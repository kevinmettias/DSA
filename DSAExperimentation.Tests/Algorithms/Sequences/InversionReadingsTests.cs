using DSAExperimentation.Algorithms.Sequences;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Algorithms.Sequences;

// LC 315's examples answered alike by five point-add structures: smaller values after each, equal values not counted.
public sealed partial class InversionReadingsTests
{
    public static TheoryData<int[], int[]> Examples { get; } = new()
    {
        { [5, 2, 6, 1], [2, 1, 1, 0] },
        { [-1], [0] },
        { [-1, -1], [0, 0] },
    };

    [Theory]
    [MemberData(nameof(Examples))]
    public void SmallerAfterEach_EachExample_IsItsAnswer(int[] values, int[] smaller) =>
        Assert.All(UnderEveryArm(values), answer => Assert.Equal(smaller, answer));

    private static int[][] UnderEveryArm(int[] values) =>
    [
        InversionReadings.SmallerAfterEach(values, ranks => new FenwickTree<int, Addition<int>>(ranks)),
        InversionReadings.SmallerAfterEach(values, ranks => new SumFenwickTree<int>(ranks)),
        InversionReadings.SmallerAfterEach(values, ranks => new PointAssignAsPointAdd<int, Addition<int>, SegmentTree<int, Addition<int>>>(new(new int[ranks]))),
        InversionReadings.SmallerAfterEach(values, ranks => new SqrtBlocks<int, Addition<int>>(new int[ranks])),
        InversionReadings.SmallerAfterEach(values, ranks => new PointAddArray<int, Addition<int>>(new int[ranks])),
    ];
}
