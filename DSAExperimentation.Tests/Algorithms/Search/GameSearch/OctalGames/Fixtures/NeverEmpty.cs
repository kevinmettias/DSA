using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames.Fixtures;

// 0.6: A take of one counter that may leave one heap or two but never empties a heap.
internal readonly struct NeverEmpty : IOctalCode
{
    private const string Digits = "6";

    public static int LongestTake => Digits.Length;

    public static OctalDigit DigitOf(int take) => OctalCodes.DigitOf(Digits, take);
}
