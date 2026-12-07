namespace DSAExperimentation.Domain.Games.CodeBreaking;

// The secrets of a code-breaking game: a code is a row of positions, each holding one of a number of
// symbols (Mastermind's colored pegs, Bulls and Cows' digits), with or without a symbol repeated.
// A code is numbered by reading its symbols as the digits of a number in base Symbols, the first
// position most significant, so the codes are the numbers below Symbols^Positions, those with a
// repeated symbol left out when repeats are not allowed (CodeSpace).
/// <summary>A code-breaking game's codes: positions, symbols, and whether a symbol may repeat.</summary>
public interface ICodeSpace
{
    /// <summary>How many positions a code has; one or more.</summary>
    static abstract int Positions { get; }

    /// <summary>How many symbols a position may hold; one or more, and Symbols^Positions fits an int.</summary>
    static abstract int Symbols { get; }

    /// <summary>Whether a code may hold a symbol in more than one position; a space without repeats has at most 64 symbols.</summary>
    static abstract bool RepeatsAllowed { get; }
}
