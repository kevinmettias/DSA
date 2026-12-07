namespace DSAExperimentation.Domain.Games.CodeBreaking;

// How a code-breaking game answers a guess. Mastermind and Bulls and Cows report exact and misplaced
// symbols (MastermindScoring); LC 843's word game and other black-peg-only games report the exact
// ones alone (ExactMatches). The answer is a function of the guess and the secret alone, so a
// codebreaker who knows the rule can narrow the secrets to those that would have answered the same.
/// <summary>A code-breaking game's answer to a guess against a secret.</summary>
public interface IFeedbackRule
{
    /// <summary>Scores a guess against a secret.</summary>
    /// <typeparam name="TSpace">The code space both codes belong to.</typeparam>
    /// <param name="guess">The guessed code.</param>
    /// <param name="secret">The secret code.</param>
    /// <returns>The codemaker's answer.</returns>
    static abstract CodeFeedback Score<TSpace>(int guess, int secret)
        where TSpace : struct, ICodeSpace;
}
