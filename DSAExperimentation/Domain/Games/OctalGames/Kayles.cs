namespace DSAExperimentation.Domain.Games.OctalGames;

// Kayles (Dudeney, 1908): a row of pins, from which a move knocks down one pin or two adjacent ones.
// Knocking down pins at an end leaves one shorter row, in the middle two rows, so a heap is a row and
// both digits are 7: the code is 0.77.
/// <summary>Kayles: a move knocks down one pin or two adjacent pins from a row.</summary>
public readonly struct Kayles : IOctalCode
{
    private const int MostPinsKnockedDown = 2;

    /// <summary>Two: the most pins one throw knocks down.</summary>
    public static int LongestTake => MostPinsKnockedDown;

    /// <summary>Finds the digit for a take: 7 for one or two pins, which may leave no row, one or two.</summary>
    /// <param name="take">How many pins the move knocks down.</param>
    /// <returns><see cref="OctalDigit.AnyRemainder"/> for one or two pins; <see cref="OctalDigit.None"/> otherwise.</returns>
    public static OctalDigit DigitOf(int take) =>
        take is >= 1 and <= MostPinsKnockedDown ? OctalDigit.AnyRemainder : OctalDigit.None;
}
