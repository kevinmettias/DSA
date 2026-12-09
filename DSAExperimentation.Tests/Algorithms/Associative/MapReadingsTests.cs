using DSAExperimentation.Algorithms.Associative;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Tests.Algorithms.Associative;

// The pair summing to a target is the same pair over every map: in 2 7 11 15 the pair summing to 9 is at 0 and 1,
// and none sums to 100.
public sealed partial class MapReadingsTests
{
    private static readonly int[] Values = [2, 7, 11, 15];

    [Fact]
    public void PairSummingTo_EveryMap_FindsTheFirstPair() =>
        Assert.All(
            [
                MapReadings.PairSummingTo(new HashMapVertexMap<int, int>(), Values, 9),
                MapReadings.PairSummingTo(new SortedArrayMap<int, int>(), Values, 9),
                MapReadings.PairSummingTo(new AssociationList<int, int>(), Values, 9),
                MapReadings.PairSummingTo(new HashVertexMap<int, int>(), Values, 9),
            ],
            pair => Assert.Equal((0, 1), pair));

    [Fact]
    public void PairSummingTo_NoPair_IsNone() => Assert.Equal((-1, -1), MapReadings.PairSummingTo(new HashMapVertexMap<int, int>(), Values, 100));
}
