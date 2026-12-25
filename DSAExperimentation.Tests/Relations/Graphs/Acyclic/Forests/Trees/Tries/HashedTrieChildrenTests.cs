using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The review's trie change: enumeration is a capability every store can have, separate from whether
// the enumeration is alphabetical, so a hashed trie now exposes the tree topology. Its order is the
// map's, which the set assertions respect.
public sealed partial class HashedTrieChildrenTests
{
    [Fact]
    public void HashedChildren_EnumeratesEveryChildByRank()
    {
        var root = new TrieNode<HashedChildren<int>, int>();
        var first = root.Children.GetOrAddChildFor('a');
        var second = root.Children.GetOrAddChildFor('b');

        Assert.Equal(2, root.Children.Count);
        Assert.Equivalent(
            new[] { first, second },
            new[] { root.Children.ChildOfRank(0), root.Children.ChildOfRank(1) });
        Assert.Throws<ArgumentOutOfRangeException>(() => root.Children.ChildOfRank(2));
    }

    [Fact]
    public void TrieChildren_OverAHashedStore_SweepsEveryChildOnce()
    {
        var root = new TrieNode<HashedChildren<int>, int>();
        var first = root.Children.GetOrAddChildFor('a');
        var second = root.Children.GetOrAddChildFor('b');
        var third = root.Children.GetOrAddChildFor('c');
        var children = new TrieChildren<HashedChildren<int>, int>(root);

        var swept = new List<TrieNode<HashedChildren<int>, int>>();
        for (var rank = 0; rank < children.Count; rank++)
        {
            swept.Add(children.Get(rank));
        }

        Assert.Equal(3, children.Count);
        Assert.Equivalent(new[] { first, second, third }, swept);
    }

    [Fact]
    public void TrieTopology_OverAHashedStore_AnswersTheNodeChildren()
    {
        var root = new TrieNode<HashedChildren<int>, int>();
        root.Children.GetOrAddChildFor('x');
        root.Children.GetOrAddChildFor('y');

        var children = TrieTopology<HashedChildren<int>, int>.GetChildren(root);

        Assert.Equal(2, children.Count);
    }
}
