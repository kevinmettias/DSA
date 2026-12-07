using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Tests.Domain.Games.CodeBreaking;

// LC 299's two examples, scored as bulls and cows; a guess and secret that share every symbol but no
// position; the answer's symmetry and its fourteen values over classic Mastermind; and the balance
// count held to the definition, the lesser count of each symbol less the exact positions, on random
// Super Mastermind codes.
public sealed partial class MastermindScoringTests
{
    private const int RandomPairs = 2000;
    private const int ClassicAnswers = 14;

    [Theory]
    [InlineData(1807, 7810, 1, 3)]
    [InlineData(1123, 111, 1, 1)]
    [InlineData(1234, 4321, 0, 4)]
    [InlineData(1234, 1234, 4, 0)]
    [InlineData(1234, 5678, 0, 0)]
    public void Score_DecimalCodes_CountsBullsAndCows(int secret, int guess, int bulls, int cows) =>
        Assert.Equal(new CodeFeedback(bulls, cows), MastermindScoring.Score<DecimalDigits>(guess, secret));

    [Fact]
    public void Score_ClassicMastermind_IsSymmetricAndTakesFourteenValues()
    {
        var codes = CodeSpace<ClassicMastermind>.All();
        var answers = new HashSet<CodeFeedback>();

        foreach (var guess in codes)
        {
            foreach (var secret in codes)
            {
                var answer = MastermindScoring.Score<ClassicMastermind>(guess, secret);
                Assert.Equal(answer, MastermindScoring.Score<ClassicMastermind>(secret, guess));
                answers.Add(answer);
            }
        }

        Assert.Equal(ClassicAnswers, answers.Count);
        Assert.DoesNotContain(new CodeFeedback(3, 1), answers);
    }

    [Fact]
    public void Score_SuperMastermind_AgreesWithTheSymbolCountDefinition()
    {
        var random = new Random(1975);
        var spellings = CodeSpace<SuperMastermind>.Spellings;

        for (var pair = 0; pair < RandomPairs; pair++)
        {
            var guess = random.Next(spellings);
            var secret = random.Next(spellings);
            var guessed = SymbolsOf<SuperMastermind>(guess);
            var hidden = SymbolsOf<SuperMastermind>(secret);
            var exact = guessed.Zip(hidden).Count(pairAt => pairAt.First == pairAt.Second);
            var common = Enumerable.Range(0, SuperMastermind.Symbols)
                .Sum(symbol => Math.Min(guessed.Count(at => at == symbol), hidden.Count(at => at == symbol)));

            Assert.Equal(new CodeFeedback(exact, common - exact), MastermindScoring.Score<SuperMastermind>(guess, secret));
        }
    }

    private static int[] SymbolsOf<TSpace>(int code)
        where TSpace : struct, ICodeSpace =>
        [.. Enumerable.Range(0, TSpace.Positions).Select(position => CodeSpace<TSpace>.SymbolAt(code, position))];

    // Four decimal digits with repeats, so LC 299's examples are their own numbers.
    private readonly struct DecimalDigits : ICodeSpace
    {
        public static int Positions => 4;

        public static int Symbols => 10;

        public static bool RepeatsAllowed => true;
    }
}
