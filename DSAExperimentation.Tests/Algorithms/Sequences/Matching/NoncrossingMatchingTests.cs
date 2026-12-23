using DSAExperimentation.Algorithms.Sequences.Matching;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Matching;

// The recurrence against every noncrossing matching of short random sequences, enumerated, under a symmetric rule and
// under one that is not: brackets, where only an opener before a closer pairs.
public sealed partial class NoncrossingMatchingTests
{
    private const int Seed = 5;
    private const int Sequences = 200;
    private const int LongestSequence = 9;

    public static TheoryData<string, int> BracketsAndTheirPairs { get; } = new()
    {
        { "", 0 },
        { "(", 0 },
        { ")(", 0 },
        { "(())()", 3 },
        { "())(()", 2 },
    };

    [Fact]
    public void MaximumPairs_ShortSequences_IsTheBestOfEveryMatching()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Sequences; trial++)
        {
            var sequence = random.GetItems("AUGC".AsSpan(), random.Next(LongestSequence + 1));
            Assert.Equal(Enumerated<Complementary>(sequence), NoncrossingMatching.MaximumPairs<char, Complementary>(sequence));

            var brackets = random.GetItems("()".AsSpan(), random.Next(LongestSequence + 1));
            Assert.Equal(Enumerated<Brackets>(brackets), NoncrossingMatching.MaximumPairs<char, Brackets>(brackets));
        }
    }

    [Theory]
    [MemberData(nameof(BracketsAndTheirPairs))]
    public void MaximumPairs_Brackets_CountsTheBalancedOnes(string brackets, int pairs) =>
        Assert.Equal(pairs, NoncrossingMatching.MaximumPairs<char, Brackets>(brackets));

    // The first element unmatched, or matched with each partner it can have, which splits the rest in two.
    private static int Enumerated<TPairing>(ReadOnlySpan<char> sequence)
        where TPairing : struct, IPairing<char>
    {
        if (sequence.Length < 2)
        {
            return 0;
        }

        var best = Enumerated<TPairing>(sequence[1..]);

        for (var partner = 1; partner < sequence.Length; partner++)
        {
            if (TPairing.CanPair(sequence[0], sequence[partner]))
            {
                best = Math.Max(best, 1 + Enumerated<TPairing>(sequence[1..partner]) + Enumerated<TPairing>(sequence[(partner + 1)..]));
            }
        }

        return best;
    }

    private readonly struct Complementary : IPairing<char>
    {
        public static bool CanPair(char earlier, char later) => (earlier, later) is ('A', 'U') or ('U', 'A') or ('G', 'C') or ('C', 'G');
    }

    private readonly struct Brackets : IPairing<char>
    {
        public static bool CanPair(char earlier, char later) => earlier == '(' && later == ')';
    }
}
