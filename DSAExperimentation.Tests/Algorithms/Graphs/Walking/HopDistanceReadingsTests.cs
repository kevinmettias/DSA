using DSAExperimentation.Algorithms.Graphs.Walking;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Walking;

// Distances along a path and a shortcut, with one vertex the source cannot reach.
public sealed partial class HopDistanceReadingsTests
{
    [Fact]
    public void DistancesFrom_APathWithAShortcut_TakeTheShortcut() =>
        Assert.Equal([0, 1, 2, 1, -1], HopDistanceReadings.DistancesFrom<CompressedSuccessors, OffsetChildren>(
            CompressedSuccessors.Of(5, [(0, 1), (1, 2), (2, 3), (0, 3)]), 5, 0));
}
