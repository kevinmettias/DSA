using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames.Fixtures;

// 0.333: LC 292's subtraction game: a turn takes one to three counters from one heap.
internal readonly struct TakeUpToThree : IOctalCode
{
    private const string Digits = "333";

    public static int LongestTake => Digits.Length;

    public static OctalDigit DigitOf(int take) => OctalCodes.DigitOf(Digits, take);
}
