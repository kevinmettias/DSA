using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;

// Playing a code-breaking game with a guessing strategy. After each answer the candidates narrow to
// the secrets that would have answered the guess the same way. A strategy chooses from the candidates
// alone, so every secret that leads to the same candidates gets the same guess, and playing every
// secret at once is walking the strategy's decision tree: guess at a node, split its candidates by
// answer, and go down each class. That costs each node's choice once, rather than once per secret.
/// <summary>Plays a code-breaking game: narrows the candidates by an answer, and counts the guesses a strategy needs.</summary>
/// <typeparam name="TSpace">The code space.</typeparam>
/// <typeparam name="TRule">How guesses are answered.</typeparam>
public static class CodeBreaker<TSpace, TRule>
    where TSpace : struct, ICodeSpace
    where TRule : struct, IFeedbackRule
{
    /// <summary>Finds the candidates that would have answered a guess as it was answered.</summary>
    /// <param name="candidates">The secrets consistent so far.</param>
    /// <param name="guess">The code guessed.</param>
    /// <param name="answer">The answer the guess got.</param>
    /// <returns>A new list of the candidates scoring <paramref name="answer"/> against the guess, in their order.</returns>
    public static List<int> Narrow(List<int> candidates, int guess, CodeFeedback answer) =>
        candidates.FindAll(secret => TRule.Score<TSpace>(guess, secret) == answer);

    /// <summary>Counts, for every secret, the guesses a strategy needs to break it, the last guess the secret itself.</summary>
    /// <typeparam name="TStrategy">The guessing strategy.</typeparam>
    /// <returns>A new map from each code to its guess count.</returns>
    public static Dictionary<int, int> GuessCounts<TStrategy>()
        where TStrategy : struct, IGuessStrategy
    {
        var codes = CodeSpace<TSpace>.All();
        var counts = new Dictionary<int, int>(codes.Count);
        var nodes = new Stack<(List<int> Candidates, int Depth)>();
        nodes.Push((codes, 1));

        // Every class pushed is smaller than its node's candidates, by the guess or by its answer, so
        // the walk ends.
        while (nodes.TryPop(out var node))
        {
            var guess = TStrategy.NextGuess<TSpace, TRule>(node.Candidates, codes);

            foreach (var group in node.Candidates.GroupBy(secret => TRule.Score<TSpace>(guess, secret)))
            {
                if (group.Key == CodeFeedback.Solved<TSpace>())
                {
                    counts[group.Single()] = node.Depth;
                }
                else
                {
                    nodes.Push(([.. group], node.Depth + 1));
                }
            }
        }

        return counts;
    }
}
