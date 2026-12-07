using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Tests.Domain.Games.CodeBreaking;

// The presets' sizes as the games count them: 6^4 Mastermind codes, 8^5 Super Mastermind codes and
// 10 x 9 x 8 x 7 Bulls and Cows codes; a code's number read back as its symbols, first position
// most significant.
public sealed partial class CodeSpaceTests
{
    [Fact]
    public void All_ClassicMastermind_IsSixToTheFourth() => Assert.Equal(1296, CodeSpace<ClassicMastermind>.All().Count);

    [Fact]
    public void All_SuperMastermind_IsEightToTheFifth() => Assert.Equal(32768, CodeSpace<SuperMastermind>.All().Count);

    [Fact]
    public void All_BullsAndCows_IsTheArrangementsOfFourDistinctDigits()
    {
        Assert.Equal(10000, CodeSpace<BullsAndCows>.Spellings);
        Assert.Equal(10 * 9 * 8 * 7, CodeSpace<BullsAndCows>.All().Count);
    }

    [Fact]
    public void SymbolAt_ReadsTheCodesDigitsFirstPositionMostSignificant()
    {
        // 1, 2, 3, 4 in base six is 1 x 216 + 2 x 36 + 3 x 6 + 4 = 310.
        Assert.Equal([1, 2, 3, 4], Enumerable.Range(0, 4).Select(position => CodeSpace<ClassicMastermind>.SymbolAt(310, position)));
    }

    [Theory]
    [InlineData(1234, true)]
    [InlineData(9876, true)]
    [InlineData(1123, false)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(10000, false)]
    public void IsCode_BullsAndCows_RefusesARepeatedDigitAndNumbersOutOfRange(int code, bool expected) =>
        Assert.Equal(expected, CodeSpace<BullsAndCows>.IsCode(code));

    [Fact]
    public void All_IsInIncreasingOrder()
    {
        var codes = CodeSpace<BullsAndCows>.All();

        Assert.Equal(codes.Order(), codes);
        Assert.Equal(123, codes[0]);
    }

    [Fact]
    public void Presets_StateTheirPositionsSymbolsAndRepeats()
    {
        Assert.Equal((4, 6, true), (ClassicMastermind.Positions, ClassicMastermind.Symbols, ClassicMastermind.RepeatsAllowed));
        Assert.Equal((5, 8, true), (SuperMastermind.Positions, SuperMastermind.Symbols, SuperMastermind.RepeatsAllowed));
        Assert.Equal((4, 10, false), (BullsAndCows.Positions, BullsAndCows.Symbols, BullsAndCows.RepeatsAllowed));
    }
}
