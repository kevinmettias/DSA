using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The common-prefix loop answers each pair in order.
public sealed partial class CommonPrefixRunTests
{
    private const string Text = "abcabc";

    private static readonly (int First, int Second)[] Pairs = [(0, 3), (1, 2)];
    private static readonly int[] Shared = [3, 0];

    [Fact]
    public void Of_EachPair_IsItsSharedLength() =>
        Assert.Equal(Shared, CommonPrefixRun.Of(new DirectCommonPrefix(Text), new CommonPrefixWorkload(Text, Pairs)));
}
