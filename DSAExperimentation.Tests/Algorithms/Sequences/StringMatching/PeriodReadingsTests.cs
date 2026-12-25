using DSAExperimentation.Algorithms.Sequences.StringMatching;
using DSAExperimentation.DataStructures.Sequences.Text;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Algorithms.Sequences.StringMatching;

// The smallest dividing period is the same over every implementation: abcabcabc repeats abc, abab ab, abcd
// nothing shorter than itself, and abcab's period 3 does not divide its length, so it counts as itself.
public sealed partial class PeriodReadingsTests
{
    public static TheoryData<string, int> Texts { get; } = new()
    {
        { "abcabcabc", 3 },
        { "abab", 2 },
        { "abcd", 4 },
        { "abcab", 5 },
    };

    [Theory]
    [MemberData(nameof(Texts))]
    public void SmallestDividingPeriodOf_EveryImplementation_FindsThePeriod(string text, int period) =>
        Assert.All(
            [
                PeriodReadings.SmallestDividingPeriodOf(new DirectCommonPrefix(text)),
                PeriodReadings.SmallestDividingPeriodOf(new HashedCommonPrefix(text)),
                PeriodReadings.SmallestDividingPeriodOf(new LongestCommonPrefixQueries<SegmentTree<int, Minimum<int>>>(new SuffixArray(text), values => new(values))),
            ],
            found => Assert.Equal(period, found));
}
