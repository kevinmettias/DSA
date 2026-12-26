using DSAExperimentation.Relations.Orders.BitPatternSets;

namespace DSAExperimentation.Tests.Relations.Orders.BitPatternSets;

// The runs the sorted XOR arms share, over values sorted as unsigned patterns - 1, 2, 3, then int.MinValue, whose top
// bit sorts it last: a lower bound reads unsigned, a split finds where a bit turns on, the walk from the top bit finds
// the largest XOR, and a bit reads unsigned.
public sealed partial class BitPatternRunsTests
{
    private static readonly List<int> Values = [1, 2, 3, int.MinValue];

    [Fact]
    public void LowerBound_ReadsTheTargetUnsigned() => Assert.Equal((1, 3), (BitPatternRuns.LowerBound(Values, 2), BitPatternRuns.LowerBound(Values, 1u << 31)));

    [Fact]
    public void FirstWithBit_IsWhereTheBitTurnsOn() => Assert.Equal(1, BitPatternRuns.FirstWithBit(Values, 0, 3, 1));

    [Fact]
    public void TryMaxXor_IsTheLargestXorReadUnsigned() =>
        Assert.Equal((true, int.MinValue | 1), (BitPatternRuns.TryMaxXor(Values, 1, out var largest), largest));

    [Fact]
    public void TryMaxXor_WithoutValues_IsFalse() =>
        Assert.Equal((false, 0), (BitPatternRuns.TryMaxXor([], 5, out var largest), largest));

    [Fact]
    public void BitOf_ReadsTheValueUnsigned() => Assert.Equal((1, 0), (BitPatternRuns.BitOf(int.MinValue, 31), BitPatternRuns.BitOf(1, 31)));
}
