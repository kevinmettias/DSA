using DSAExperimentation.DataStructures.Graphs.Automata;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Automata;

// The review's automata discussion: a trie and an automaton share the labeled-transition step while
// their node layouts differ. One generic walker, LabeledWalk, steps both through the shared contract -
// and, since states may be values (round 8, H4), the suffix automaton too, whose states are indices.
public sealed partial class LabeledTransitionLookupTests
{
    [Fact]
    public void Walk_OverATrie_StepsTheLettersPresent()
    {
        var root = new TrieNode<HashedChildren<int>, int>();
        var child = root.Children.GetOrAddChildFor('a');
        child.Children.GetOrAddChildFor('b');

        var lookup = new TrieTransitionLookup<HashedChildren<int>, int>();

        Assert.True(Reaches(lookup, root, "ab"));
        Assert.False(Reaches(lookup, root, "ac"));
    }

    [Fact]
    public void Walk_OverAnAutomaton_StepsTheTrieTransitions()
    {
        var root = new AhoCorasickNode(EqualityComparer<char>.Default);
        var child = new AhoCorasickNode(EqualityComparer<char>.Default);
        root.Children.Set('x', child);

        var lookup = new AhoCorasickTransitionLookup();

        Assert.True(Reaches(lookup, root, "x"));
        Assert.False(Reaches(lookup, root, "y"));
    }

    // The suffix automaton through the shared lookup: the walk reaches exactly the text's substrings, as
    // its own substring test says, over every substring and a sample of strings that are not.
    [Fact]
    public void Walk_OverTheSuffixAutomaton_ReachesExactlyTheSubstrings()
    {
        const string text = "abracadabra";
        var automaton = new SuffixAutomaton(text);
        var substrings = Enumerable.Range(0, text.Length)
            .SelectMany(start => Enumerable.Range(1, text.Length - start).Select(length => text.Substring(start, length)));

        Assert.All(substrings, substring => Assert.True(Reaches(automaton.Transitions, 0, substring)));

        foreach (var probe in new[] { "ac", "rab", "abraa", "z", "abracadabraa", "dabr" })
        {
            Assert.Equal(automaton.HasSubstring(probe), Reaches(automaton.Transitions, 0, probe));
        }
    }

    private static bool Reaches<TState, TLookup>(TLookup lookup, TState start, ReadOnlySpan<char> labels)
        where TState : notnull
        where TLookup : struct, ILabeledTransitionLookup<TState, char>
        => LabeledWalk.TryWalk<TLookup, TState, char>(lookup, start, labels, out _);
}
