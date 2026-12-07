using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames.Fixtures;

// 0.4: A take of one counter that must split the heap, so heaps of one and two are dead ends.
internal readonly struct SplitOnly : IOctalCode
{
    private const string Digits = "4";

    public static int LongestTake => Digits.Length;

    public static OctalDigit DigitOf(int take) => OctalCodes.DigitOf(Digits, take);
}
