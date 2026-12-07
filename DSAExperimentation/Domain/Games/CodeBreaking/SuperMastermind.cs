namespace DSAExperimentation.Domain.Games.CodeBreaking;

// Super Mastermind (Invicta, 1975): five pegs of eight colors, a color repeatable.
/// <summary>Super Mastermind: five positions, eight colors, repeats allowed.</summary>
public readonly struct SuperMastermind : ICodeSpace
{
    private const int CodePositions = 5;
    private const int CodeSymbols = 8;

    /// <summary>Five.</summary>
    public static int Positions => CodePositions;

    /// <summary>Eight.</summary>
    public static int Symbols => CodeSymbols;

    /// <summary>Yes: a symbol may fill several positions.</summary>
    public static bool RepeatsAllowed => true;
}
