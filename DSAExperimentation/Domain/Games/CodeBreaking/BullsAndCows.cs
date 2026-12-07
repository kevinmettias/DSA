namespace DSAExperimentation.Domain.Games.CodeBreaking;

// Bulls and Cows, the pencil-and-paper game: four distinct digits. Its bulls and cows are Mastermind's
// black and white pegs (MastermindScoring); LC 299 scores them on digit strings of any length, repeats
// included.
/// <summary>Bulls and Cows: four positions, ten digits, none repeated.</summary>
public readonly struct BullsAndCows : ICodeSpace
{
    private const int CodePositions = 4;
    private const int CodeSymbols = 10;

    /// <summary>Four.</summary>
    public static int Positions => CodePositions;

    /// <summary>Ten.</summary>
    public static int Symbols => CodeSymbols;

    /// <summary>No: every position holds a different symbol.</summary>
    public static bool RepeatsAllowed => false;
}
