namespace DSAExperimentation.Domain.Games.OctalGames;

// Dawson's Kayles: Kayles in which every throw knocks down exactly two adjacent pins, so the code is
// 0.07, a single pin never falls alone, and a row of one pin is a dead end.
/// <summary>Dawson's Kayles: a move knocks down exactly two adjacent pins from a row.</summary>
public readonly struct DawsonsKayles : IOctalCode
{
    private const int PinsKnockedDown = 2;

    /// <summary>Two: every throw knocks down exactly two pins.</summary>
    public static int LongestTake => PinsKnockedDown;

    /// <summary>Finds the digit for a take: 7 for two pins, 0 for any other number.</summary>
    /// <param name="take">How many pins the move knocks down.</param>
    /// <returns><see cref="OctalDigit.AnyRemainder"/> for two pins; <see cref="OctalDigit.None"/> otherwise.</returns>
    public static OctalDigit DigitOf(int take) =>
        take == PinsKnockedDown ? OctalDigit.AnyRemainder : OctalDigit.None;
}
