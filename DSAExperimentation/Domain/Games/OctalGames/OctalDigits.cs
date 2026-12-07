namespace DSAExperimentation.Domain.Games.OctalGames;

// Reading an octal digit: bit j of the digit allows a take to leave exactly j heaps (OctalDigit), and
// no octal digit has a bit for three heaps or more.
/// <summary>Reads an octal code's digit.</summary>
public static class OctalDigits
{
    private const int MostHeapsLeft = 2;

    /// <summary>Finds whether a digit allows a take to leave a number of heaps.</summary>
    /// <param name="digit">The code's digit for the take.</param>
    /// <param name="heapsLeft">How many heaps the take would leave.</param>
    /// <returns>Whether <paramref name="heapsLeft"/> is 0, 1 or 2 and the digit's bit for it is set.</returns>
    public static bool Allows(this OctalDigit digit, int heapsLeft) =>
        (uint)heapsLeft <= MostHeapsLeft && (((int)digit >> heapsLeft) & 1) != 0;
}
