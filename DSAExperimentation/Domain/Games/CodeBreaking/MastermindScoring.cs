namespace DSAExperimentation.Domain.Games.CodeBreaking;

// Mastermind's answer, which Bulls and Cows shares: a black peg for each position where guess and
// secret agree, and a white peg for each further symbol they share, so the whites are, over every
// symbol, the lesser of its counts in the two codes, less the blacks. The answer is symmetric: guess
// and secret may swap without changing it.
/// <summary>Mastermind's answer: black pegs for exact positions, white pegs for shared symbols elsewhere.</summary>
public readonly struct MastermindScoring : IFeedbackRule
{
    // Codes of at most this many symbols count them on the stack.
    private const int StackSymbolLimit = 64;

    /// <summary>Scores a guess against a secret: exact positions, and shared symbols beyond them.</summary>
    /// <typeparam name="TSpace">The code space both codes belong to.</typeparam>
    /// <param name="guess">The guessed code.</param>
    /// <param name="secret">The secret code.</param>
    /// <returns>Black pegs as <see cref="CodeFeedback.Exact"/>, white pegs as <see cref="CodeFeedback.Misplaced"/>.</returns>
    public static CodeFeedback Score<TSpace>(int guess, int secret)
        where TSpace : struct, ICodeSpace
    {
        var symbols = TSpace.Symbols;
        var balance = symbols <= StackSymbolLimit ? stackalloc int[symbols] : new int[symbols];
        var exact = 0;
        var shared = 0;

        for (var position = 0; position < TSpace.Positions; position++)
        {
            var guessed = CodeSpace<TSpace>.SymbolAt(guess, position);
            var hidden = CodeSpace<TSpace>.SymbolAt(secret, position);

            if (guessed == hidden)
            {
                exact++;
                continue;
            }

            // A symbol the secret held unmatched pairs with the guess's, and the other way round:
            // balance counts the guess's unmatched copies up and the secret's down.
            shared += balance[guessed]++ < 0 ? 1 : 0;
            shared += balance[hidden]-- > 0 ? 1 : 0;
        }

        return new CodeFeedback(exact, shared);
    }
}
