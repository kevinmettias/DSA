namespace DSAExperimentation.Domain.Games.CodeBreaking;

// What the codemaker answers a guess with: how many positions hold the right symbol (Mastermind's
// black pegs, Bulls and Cows' bulls) and how many more symbols are right but in the wrong position
// (white pegs, cows). A rule that reports only the first leaves the second zero.
/// <summary>The answer to a guess: symbols in the right position, and right symbols in the wrong one.</summary>
/// <param name="Exact">Positions where the guess and the secret hold the same symbol.</param>
/// <param name="Misplaced">Further symbols the guess shares with the secret, in other positions.</param>
public readonly record struct CodeFeedback(int Exact, int Misplaced)
{
    /// <summary>The answer to the secret itself: every position exact.</summary>
    /// <typeparam name="TSpace">The code space.</typeparam>
    /// <returns>Positions exact and none misplaced.</returns>
    public static CodeFeedback Solved<TSpace>()
        where TSpace : struct, ICodeSpace
        => new(TSpace.Positions, 0);

    /// <summary>Numbers the answer among every answer a code space allows, for counting answers in an array.</summary>
    /// <typeparam name="TSpace">The code space.</typeparam>
    /// <returns>Exact times (Positions + 1) plus Misplaced: from 0 below (Positions + 1) squared.</returns>
    public int Index<TSpace>()
        where TSpace : struct, ICodeSpace
        => (Exact * (TSpace.Positions + 1)) + Misplaced;
}
