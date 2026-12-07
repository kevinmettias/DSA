using DSAExperimentation.DataStructures.Graphs.Automata;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Automata;

// The review's automata discussion, the construction half: one loop grows a trie and an automaton's
// trie portion through the shared store contract, and the lookup half walks what it grew.
public sealed partial class LabeledTransitionStoreTests
{
    [Fact]
    public void Build_OverATrie_GrowsThePathOnce()
    {
        var root = new TrieNode<HashedChildren<int>, int>();
        var store = new TrieTransitionStore<HashedChildren<int>, int>();

        var a = store.GetOrAddTargetFrom(root, 'a');
        var again = store.GetOrAddTargetFrom(root, 'a');
        var b = store.GetOrAddTargetFrom(a, 'b');

        Assert.Same(a, again);
        Assert.True(store.TryTargetFrom(a, 'b', out var found));
        Assert.Same(b, found);
        Assert.False(store.TryTargetFrom(root, 'b', out _));
    }

    [Fact]
    public void Build_OverAnAutomaton_GrowsThePathOnce()
    {
        var root = new AhoCorasickNode(EqualityComparer<char>.Default);
        var store = new AhoCorasickTransitionStore(EqualityComparer<char>.Default);

        var x = store.GetOrAddTargetFrom(root, 'x');
        var again = store.GetOrAddTargetFrom(root, 'x');
        var y = store.GetOrAddTargetFrom(x, 'y');

        Assert.Same(x, again);
        Assert.True(store.TryTargetFrom(x, 'y', out var found));
        Assert.Same(y, found);
        Assert.False(store.TryTargetFrom(root, 'y', out _));
    }

    [Fact]
    public void Build_ThroughTheContract_AnswersTheLookupHalf()
    {
        ILabeledTransitionStore<AhoCorasickNode, char> store =
            new AhoCorasickTransitionStore(EqualityComparer<char>.Default);
        var root = new AhoCorasickNode(EqualityComparer<char>.Default);

        var walked = root;

        foreach (var label in "abc")
        {
            walked = store.GetOrAddTargetFrom(walked, label);
        }

        Assert.True(store.TryTargetFrom(root, 'a', out var a));
        Assert.True(store.TryTargetFrom(a, 'b', out _));
    }
}
