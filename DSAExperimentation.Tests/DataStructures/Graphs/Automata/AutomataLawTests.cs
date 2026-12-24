using DSAExperimentation.Algorithms.Automata;
using DSAExperimentation.DataStructures.Graphs.Automata;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Automata;

// Regex (a|b)*a, its determinized DFA and its minimized DFA agree on sample words; the minimized DFA
// has two states, the syntactic monoid has three transformations, and the Kleene algebra star
// identity One + a*a = a* holds on finite words.
public sealed class AutomataLawTests
{
    private static readonly char[] Alphabet = ['a', 'b'];
    private static readonly string[] Samples = ["", "a", "b", "ab", "ba", "aab", "aba", "bbb", "abba"];

    private static RegexNode EndingInA()
    {
        var any = RegexNode.Union(RegexNode.Literal('a'), RegexNode.Literal('b'));
        return RegexNode.Concat(RegexNode.Star(any), RegexNode.Literal('a'));
    }

    [Fact]
    public void RegexDfaAndMinimizedDfa_AgreeOnSmallLanguage()
    {
        var regex = EndingInA();
        var dfa = AutomataAlgorithms.DfaFromRegex(regex, Alphabet);
        var minimized = AutomataAlgorithms.Minimize(dfa);

        foreach (var word in Samples)
        {
            var expected = word.EndsWith('a');
            Assert.Equal(expected, regex.Matches(word));
            Assert.Equal(expected, dfa.Contains(word));
            Assert.Equal(expected, minimized.Contains(word));
        }

        Assert.True(minimized.StateCount < dfa.StateCount);
    }

    [Fact]
    public void SyntacticMonoid_OfEndingInA_IsFiniteWithThreeElements()
    {
        var minimized = AutomataAlgorithms.Minimize(AutomataAlgorithms.DfaFromRegex(EndingInA(), Alphabet));
        var monoid = AutomataAlgorithms.SyntacticMonoid(minimized);

        Assert.Equal(3, monoid.Size);
        Assert.Equal(0, monoid.Identity);
    }

    [Fact]
    public void KleeneAlgebra_StarIdentity_HoldsOnSamples()
    {
        var a = RegexNode.Literal('a');
        var star = RegexKleeneAlgebra.Star(a);
        var unfolded = RegexKleeneAlgebra.Add(
            RegexKleeneAlgebra.One,
            RegexKleeneAlgebra.Multiply(a, star));

        foreach (var word in new[] { "", "a", "aa", "aaa", "b" })
        {
            Assert.Equal(star.Matches(word), unfolded.Matches(word));
        }
    }

    [Fact]
    public void SubsetConstruction_PreservesNfaLanguage()
    {
        var regex = RegexNode.Star(RegexNode.Union(RegexNode.Literal('a'), RegexNode.Literal('b')));
        var dfa = AutomataAlgorithms.DfaFromRegex(regex, Alphabet);

        foreach (var word in Samples)
        {
            Assert.True(regex.Matches(word));
            Assert.True(dfa.Contains(word));
        }
    }

    [Fact]
    public void DfaFromRegex_GivesTheEmptyExpressionTheEmptyLanguage()
    {
        var empty = AutomataAlgorithms.DfaFromRegex(RegexNode.Empty, Alphabet);
        var union = AutomataAlgorithms.DfaFromRegex(RegexNode.Union(RegexNode.Empty, RegexNode.Literal('a')), Alphabet);
        var concatenation = AutomataAlgorithms.DfaFromRegex(
            RegexNode.Concat(RegexNode.Literal('a'), RegexNode.Empty), Alphabet);

        foreach (var word in Samples)
        {
            Assert.False(empty.Contains(word));
            Assert.Equal(word == "a", union.Contains(word));
            Assert.False(concatenation.Contains(word));
        }
    }

    // By the Myhill-Nerode theorem the least automaton has one state for each distinct set of continuations that
    // lead into the language. The empty set needs no state here, because a missing transition rejects. Automata of
    // at most five states are told apart by words of up to four letters.
    [Fact]
    public void Minimize_LeavesOneStatePerSetOfContinuations()
    {
        var random = new Random(20261223);
        var words = new List<string> { "" };
        for (var index = 0; words[index].Length < 5; index++)
        {
            words.AddRange(Alphabet.Select(symbol => words[index] + symbol));
        }

        for (var sample = 0; sample < 300; sample++)
        {
            var stateCount = random.Next(1, 6);
            var dfa = new Dfa(
                Alphabet,
                [.. Enumerable.Range(0, stateCount).Select(_ => new[] { random.Next(-1, stateCount), random.Next(-1, stateCount) })],
                [.. Enumerable.Range(0, stateCount).Select(_ => random.Next(2) == 0)],
                random.Next(stateCount));
            var continuations = words
                .Select(prefix => string.Concat(words.Select(word => dfa.Contains(prefix + word) ? '1' : '0')))
                .Where(signature => signature.Contains('1'))
                .Distinct()
                .Count();

            var minimized = AutomataAlgorithms.Minimize(dfa);

            Assert.Equal(Math.Max(1, continuations), minimized.StateCount);
            Assert.All(words, word => Assert.Equal(dfa.Contains(word), minimized.Contains(word)));
        }
    }

    // The language {a}: the empty word, a, and every other word act differently, and the last one is a zero.
    [Fact]
    public void SyntacticMonoid_HandlesMissingTransitions()
    {
        var minimized = AutomataAlgorithms.Minimize(AutomataAlgorithms.DfaFromRegex(RegexNode.Literal('a'), Alphabet));

        Assert.Equal(3, AutomataAlgorithms.SyntacticMonoid(minimized).Size);
    }
}
