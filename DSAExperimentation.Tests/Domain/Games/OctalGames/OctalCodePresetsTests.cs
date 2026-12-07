using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Tests.Domain.Games.OctalGames;

// The codes are the fact itself: Nim is 0.333..., Kayles 0.77 and Dawson's Kayles 0.07, every digit
// past the longest take zero.
public sealed partial class OctalCodePresetsTests
{
    private const int TakesChecked = 100;
    private const int TwoDigits = 2;

    [Fact]
    public void Nim_IsThreeForEveryTake()
    {
        Assert.Equal(int.MaxValue, Nim.LongestTake);
        Assert.All(Enumerable.Range(1, TakesChecked), take => Assert.Equal(3, (int)Nim.DigitOf(take)));
    }

    [Fact]
    public void Kayles_IsZeroPointSevenSeven() => Assert.Equal("0.77", CodeOf<Kayles>());

    [Fact]
    public void DawsonsKayles_IsZeroPointZeroSeven() => Assert.Equal("0.07", CodeOf<DawsonsKayles>());

    [Fact]
    public void FiniteCodes_AreZeroBeyondTheirLongestTake()
    {
        Assert.Equal(TwoDigits, Kayles.LongestTake);
        Assert.Equal(TwoDigits, DawsonsKayles.LongestTake);
        Assert.Equal(OctalDigit.None, Kayles.DigitOf(TwoDigits + 1));
        Assert.Equal(OctalDigit.None, DawsonsKayles.DigitOf(TwoDigits + 1));
    }

    private static string CodeOf<TCode>()
        where TCode : struct, IOctalCode =>
        $"0.{string.Concat(Enumerable.Range(1, TCode.LongestTake).Select(take => (int)TCode.DigitOf(take)))}";
}
