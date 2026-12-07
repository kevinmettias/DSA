namespace DSAExperimentation.Domain.Games.CodeBreaking;

// Mastermind as Invicta published it (Meirowitz, 1970): four pegs of six colors, a color repeatable.
/// <summary>Mastermind: four positions, six colors, repeats allowed.</summary>
public readonly struct ClassicMastermind : ICodeSpace
{
    private const int CodePositions = 4;
    private const int CodeSymbols = 6;

    /// <summary>Four.</summary>
    public static int Positions => CodePositions;

    /// <summary>Six.</summary>
    public static int Symbols => CodeSymbols;

    /// <summary>Yes: a symbol may fill several positions.</summary>
    public static bool RepeatsAllowed => true;
}
