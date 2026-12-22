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
}
