using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames.Fixtures;

// 0.137: Dawson's chess as an octal game, whose digits 1, 3 and 7 add one bit at a time.
internal readonly struct DawsonsChess : IOctalCode
{
    private const string Digits = "137";

    public static int LongestTake => Digits.Length;

    public static OctalDigit DigitOf(int take) => OctalCodes.DigitOf(Digits, take);
}
