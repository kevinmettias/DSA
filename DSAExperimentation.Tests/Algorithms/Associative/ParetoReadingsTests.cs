using DSAExperimentation.Algorithms.Associative;
using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.Algorithms.Associative;

// The skyline grows by each arrival no point dominates and shrinks by what the arrival dominates.
public sealed partial class ParetoReadingsTests
{
    [Fact]
    public void SizesAfterEach_AStreamOfPoints_TracksTheSkylinesSize() =>
        Assert.Equal([1, 2, 2, 1, 2], ParetoReadings.SizesAfterEach(new StaircaseFrontier(), [(5, 5), (2, 8), (6, 6), (1, 1), (0, 4)]));
}
