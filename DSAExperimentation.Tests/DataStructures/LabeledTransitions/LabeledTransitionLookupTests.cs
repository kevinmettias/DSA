using DSAExperimentation.DataStructures.AhoCorasick;
using DSAExperimentation.DataStructures.Graph.Dags.Trees.Tries;
using DSAExperimentation.DataStructures.LabeledTransitions;

namespace DSAExperimentation.Tests.DataStructures.LabeledTransitions;

// The review's automata discussion: a trie and an automaton share the labeled-transition step while
// their node layouts differ. One generic walker steps both through the shared contract.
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

    private static bool Reaches<TState, TLookup>(TLookup lookup, TState start, ReadOnlySpan<char> labels)
        where TState : class
        where TLookup : struct, ILabeledTransitionLookup<TState, char>
    {
        var state = start;

        foreach (var label in labels)
        {
            if (lookup.TargetFrom(state, label) is not { } next)
            {
                return false;
            }

            state = next;
        }

        return true;
    }
}
