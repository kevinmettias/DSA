using DSAExperimentation.Algorithms.Automata;
using DSAExperimentation.DataStructures.Graphs.Automata;

namespace DSAExperimentation.Tests.Algorithms.Automata;

public sealed class LanguageEquivalenceTests
{
    private static readonly char[] Letters = ['a', 'b'];

    // Words whose number of letters leaves one of the given remainders.
    private static Dfa LengthModulo(int modulus, params int[] remainders) => new(
        Letters,
        [.. Enumerable.Range(0, modulus).Select(state => new[] { (state + 1) % modulus, (state + 1) % modulus })],
        [.. Enumerable.Range(0, modulus).Select(state => remainders.Contains(state))],
        0);

    [Theory]
    [InlineData(new[] { 0, 2 }, null)]
    [InlineData(new[] { 0 }, "aa")]
    [InlineData(new[] { 0, 2, 3 }, "aaa")]
    [InlineData(new[] { 2 }, "")]
    public void EvenLength_IsComparedWithRemaindersOfFour(int[] remainders, string? difference) =>
        Assert.Equal(difference, LanguageEquivalence.ShortestDifference(LengthModulo(2, 0), LengthModulo(4, remainders)));

    // (ab)*a = a(ba)*, and (a|b)* = (a*b*)*; leaving out the last star loses "ba".
    [Fact]
    public void RegularExpressions_AreEqualWhenTheirLanguagesAre()
    {
        var (a, b) = (RegexNode.Literal('a'), RegexNode.Literal('b'));
        var blocks = RegexNode.Concat(RegexNode.Star(a), RegexNode.Star(b));

        Assert.True(LanguageEquivalence.AreEquivalent(
            Compile(RegexNode.Concat(RegexNode.Star(RegexNode.Concat(a, b)), a)),
            Compile(RegexNode.Concat(a, RegexNode.Star(RegexNode.Concat(b, a))))));
        Assert.True(LanguageEquivalence.AreEquivalent(
            Compile(RegexNode.Star(RegexNode.Union(a, b))), Compile(RegexNode.Star(blocks))));
        Assert.Equal("ba", LanguageEquivalence.ShortestDifference(
            Compile(RegexNode.Star(RegexNode.Union(a, b))), Compile(blocks)));
    }

    [Fact]
    public void RandomAutomata_AreToldApartByAShortestWord()
    {
        var random = new Random(345);
        var words = Words(longest: 7);
        var equal = 0;
        for (var round = 0; round < 1500; round++)
        {
            var (left, right) = (RandomAutomaton(random), RandomAutomaton(random));
            var expected = words.FirstOrDefault(word => left.Contains(word) != right.Contains(word));
            var actual = LanguageEquivalence.ShortestDifference(left, right);

            // Each side has at most four states once completed, so a word of at most six letters tells them apart.
            Assert.Equal(expected?.Length, actual?.Length);
            if (actual is null)
            {
                equal++;
            }
            else
            {
                Assert.NotEqual(left.Contains(actual), right.Contains(actual));
            }

            Assert.True(LanguageEquivalence.AreEquivalent(left, AutomataAlgorithms.Minimize(left)));
        }

        Assert.InRange(equal, 20, 1400);
    }

    [Fact]
    public void DifferentAlphabets_AreRefused() =>
        Assert.Throws<ArgumentException>(() => LanguageEquivalence.AreEquivalent(LengthModulo(2, 0), new Dfa(['a'], [[0]], [true], 0)));

    private static Dfa Compile(RegexNode expression) => AutomataAlgorithms.DfaFromRegex(expression, Letters);

    private static Dfa RandomAutomaton(Random random)
    {
        var states = random.Next(1, 4);
        return new Dfa(
            Letters,
            [.. Enumerable.Range(0, states).Select(_ => Letters.Select(_ => random.Next(-1, states)).ToArray())],
            [.. Enumerable.Range(0, states).Select(_ => random.Next(2) == 0)],
            random.Next(states));
    }

    private static List<string> Words(int longest)
    {
        List<string> words = [string.Empty];
        for (var index = 0; words[index].Length < longest; index++)
        {
            words.AddRange(Letters.Select(letter => words[index] + letter));
        }

        return words;
    }
}
