using DSAExperimentation.DataStructures.Associative.Spatial;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Spatial;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// LC 3025's three examples answered alike by four range counters: a diagonal line admits no placement, an
// anti-diagonal admits each neighbouring pair, and people sharing a row or a column may span a line.
public sealed partial class PlacementReadingsTests
{
    private const int Side = 8;
    private const int CellSide = 2;

    public static TheoryData<int[], int[], int> Examples { get; } = new()
    {
        { [1, 2, 3], [1, 2, 3], 0 },
        { [6, 4, 2], [2, 4, 6], 2 },
        { [3, 1, 1], [1, 3, 1], 2 },
    };

    [Theory]
    [MemberData(nameof(Examples))]
    public void EmptyPlacementsOf_EachExample_IsItsAnswer(int[] xs, int[] ys, int placements)
    {
        (int X, int Y)[] people = [.. xs.Zip(ys)];

        Assert.All(UnderEveryArm(people), answer => Assert.Equal(placements, answer));
    }

    private static int[] UnderEveryArm((int X, int Y)[] people) =>
    [
        PlacementReadings.EmptyPlacementsOf(new PointKdTree(), people),
        PlacementReadings.EmptyPlacementsOf(new GridBuckets(CellSide), people),
        PlacementReadings.EmptyPlacementsOf(new GridCounts<MatrixFenwickTree<int, Addition<int>>>(Side, Side, rows => new(rows)), people),
        PlacementReadings.EmptyPlacementsOf(new PointList(), people),
    ];
}
