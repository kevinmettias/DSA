using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames.Fixtures;

// The codes beside the presets (TakeUpToThree, DawsonsChess, SplitOnly, NeverEmpty) are written as
// their digits, so every digit shape appears in a differential test; this reads one of them.
internal static class OctalCodes
{
    // Reads a code's digit for a take from the digits written after "0.", with zero past the last.
    public static OctalDigit DigitOf(string digits, int take) =>
        take >= 1 && take <= digits.Length ? (OctalDigit)(digits[take - 1] - '0') : OctalDigit.None;
}
