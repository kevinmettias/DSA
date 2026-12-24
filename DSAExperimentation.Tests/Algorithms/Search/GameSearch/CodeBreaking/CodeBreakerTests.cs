using DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;
using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.CodeBreaking;

// Narrowing keeps exactly the candidates that would have answered the same, in order; and the guess
// counts the decision tree finds for each secret match playing that secret alone, guess by guess:
// every classic secret under the first consistent guess, and a few under Knuth's, whose every guess
// scores the whole space.
public sealed partial class CodeBreakerTests
{
    private const int KnuthSamples = 4;

    [Fact]
    public void Narrow_KeepsTheCandidatesThatAnswerTheSame()
    {
        var codes = CodeSpace<ClassicMastermind>.All();
        var answer = new CodeFeedback(2, 0);
        var narrowed = CodeBreaker<ClassicMastermind, MastermindScoring>.Narrow(codes, 7, answer);

        Assert.Equal(codes.Where(secret => MastermindScoring.Score<ClassicMastermind>(7, secret) == answer), narrowed);
        Assert.Equal(114, narrowed.Count);
    }

    // Knuth 1977: after the guess 1122 the answers that can come leave these many of the 1296 codes, and always choosing the guess
    // whose worst answer leaves fewest finds 1, 6, 62, 533 and 694 of them with one to five guesses.
    [Fact]
    public void GuessCounts_Knuth_AreThePublishedOnes()
    {
        var codes = CodeSpace<ClassicMastermind>.All();
        int[] left = [.. codes.CountBy(secret => MastermindScoring.Score<ClassicMastermind>(7, secret)).Select(answer => answer.Value).OrderDescending()];
        var counts = CodeBreaker<ClassicMastermind, MastermindScoring>.GuessCounts<KnuthMinimax>();

        Assert.Equal([256, 256, 256, 208, 114, 96, 36, 32, 20, 16, 4, 1, 1], left);
        Assert.Equal([1, 6, 62, 533, 694], codes.CountBy(secret => counts[secret]).OrderBy(guesses => guesses.Key).Select(guesses => guesses.Value));
    }

    [Fact]
    public void GuessCounts_FirstConsistent_MatchPlayingEverySecretAlone()
    {
        var codes = CodeSpace<ClassicMastermind>.All();
        var counts = CodeBreaker<ClassicMastermind, MastermindScoring>.GuessCounts<FirstConsistentGuess>();

        Assert.All(codes, secret => Assert.Equal(counts[secret], PlayAlone<FirstConsistentGuess>(codes, secret)));
    }

    [Fact]
    public void GuessCounts_Knuth_MatchPlayingSampledSecretsAlone()
    {
        var codes = CodeSpace<ClassicMastermind>.All();
        var counts = CodeBreaker<ClassicMastermind, MastermindScoring>.GuessCounts<KnuthMinimax>();
        var random = new Random(1970);

        for (var sample = 0; sample < KnuthSamples; sample++)
        {
            var secret = codes[random.Next(codes.Count)];

            Assert.Equal(counts[secret], PlayAlone<KnuthMinimax>(codes, secret));
        }
    }

    private static int PlayAlone<TStrategy>(List<int> codes, int secret)
        where TStrategy : struct, IGuessStrategy
    {
        var candidates = codes;

        for (var guesses = 1; ; guesses++)
        {
            var guess = TStrategy.NextGuess<ClassicMastermind, MastermindScoring>(candidates, codes);
            var answer = MastermindScoring.Score<ClassicMastermind>(guess, secret);

            if (answer == CodeFeedback.Solved<ClassicMastermind>())
            {
                return guesses;
            }

            candidates = CodeBreaker<ClassicMastermind, MastermindScoring>.Narrow(candidates, guess, answer);
        }
    }
}
