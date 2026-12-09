using DSAExperimentation.DataStructures.Associative.Bitwise;

namespace DSAExperimentation.Tests.DataStructures.Associative.Bitwise;

// The runs the sorted XOR arms share, over values sorted as unsigned patterns - 1, 2, 3, then int.MinValue, whose top
// bit sorts it last: a lower bound reads unsigned, a split finds where a bit turns on, the partner search narrows to
// the largest XOR, and a bit reads unsigned.
public sealed partial class BitPatternRunsTests
{
    private static readonly List<int> Values = [1, 2, 3, int.MinValue];

    [Fact]
    public void LowerBound_ReadsTheTargetUnsigned() => Assert.Equal((1, 3), (BitPatternRuns.LowerBound(Values, 2), BitPatternRuns.LowerBound(Values, 1u << 31)));

    [Fact]
    public void FirstWithBit_IsWhereTheBitTurnsOn() => Assert.Equal(1, BitPatternRuns.FirstWithBit(Values, 0, 3, 1));

    [Fact]
    public void MaxXorPartner_IsTheValueWhoseXorIsLargest() => Assert.Equal(3, BitPatternRuns.MaxXorPartner(Values, 1));

    [Fact]
    public void BitOf_ReadsTheValueUnsigned() => Assert.Equal((1, 0), (BitPatternRuns.BitOf(int.MinValue, 31), BitPatternRuns.BitOf(1, 31)));
}
