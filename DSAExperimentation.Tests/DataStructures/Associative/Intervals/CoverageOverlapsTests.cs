using DSAExperimentation.DataStructures.Associative.Intervals;
using DSAExperimentation.DataStructures.Sequences.Aggregates;

namespace DSAExperimentation.Tests.DataStructures.Associative.Intervals;

// CoverageOverlaps over the dedicated sum range tree: each member once, and an interval leaving the universe
// refused; the interval-overlap contract suite holds the laws under three range-add structures.
public sealed partial class CoverageOverlapsTests
{
    private const int Universe = 10;

    [Fact]
    public void Universe_IsTheCountsLength() => Assert.Equal(Universe, Build().Universe);

    [Fact]
    public void Add_ThenHasOverlap_FindsIt()
    {
        var coverage = Build();
        coverage.Add(2, 4);

        Assert.True(coverage.HasOverlap(4, 9));
    }

    [Fact]
    public void HasOverlap_PastTheUniverse_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => Build().HasOverlap(0, Universe));

    private static CoverageOverlaps<SumRangeFenwickTree<long>> Build() => new(Universe, length => new(length));
}
