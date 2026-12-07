namespace DSAExperimentation.Domain.Games.CodeBreaking;

// The answer of black-peg-only games such as LC 843's word guessing: how many positions hold the same
// symbol, and nothing about symbols in the wrong place.
/// <summary>An answer of exact positions only.</summary>
public readonly struct ExactMatches : IFeedbackRule
{
    /// <summary>Counts the positions where guess and secret agree.</summary>
    /// <typeparam name="TSpace">The code space both codes belong to.</typeparam>
    /// <param name="guess">The guessed code.</param>
    /// <param name="secret">The secret code.</param>
    /// <returns>The exact positions, with none misplaced.</returns>
    public static CodeFeedback Score<TSpace>(int guess, int secret)
        where TSpace : struct, ICodeSpace
    {
        var exact = 0;

        for (var position = 0; position < TSpace.Positions; position++)
        {
            exact += CodeSpace<TSpace>.SymbolAt(guess, position) == CodeSpace<TSpace>.SymbolAt(secret, position) ? 1 : 0;
        }

        return new CodeFeedback(exact, 0);
    }
}
