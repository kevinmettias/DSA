using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Associative.Spatial;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The range-counting loop counts each step's rectangle after its point arrives.
public sealed partial class SpatialCountRunTests
{
    private static readonly (int X, int Y)[] Points = [(1, 1), (5, 5)];
    private static readonly (int MinX, int MinY, int MaxX, int MaxY)[] Rectangles = [(0, 0, 2, 2), (0, 0, 9, 9)];
    private static readonly int[] Counts = [1, 2];

    [Fact]
    public void Of_EachStep_SeesItsPoint() => Assert.Equal(Counts, SpatialCountRun.Of(new PointList(), new SpatialCountWorkload(Points, Rectangles)));
}
