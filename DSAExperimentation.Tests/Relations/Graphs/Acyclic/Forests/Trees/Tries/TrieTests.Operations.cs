using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The trie's operation counts on its child store (the review's complexity contracts): setting a key
// makes one transition lookup per letter, finding a key makes one per letter until a missing edge
// stops it, and a prefix query walks only the prefix. A mutant that rescans a node's children or
// walks past a missing edge fails these counts while the map's answers stay right.
public sealed partial class TrieTests
{
    [Fact]
    public void Set_MakesOneLookupPerLetter()
    {
        var trie = new Trie<CountingStore, int>();
        CountingStore.Reset();

        trie.Set("cat", 1);

        Assert.Equal(3, CountingStore.Lookups);
        Assert.Equal(3, CountingStore.Adds);
    }

    [Fact]
    public void Set_ExistingPath_AddsNoNode()
    {
        var trie = new Trie<CountingStore, int>();
        trie.Set("cat", 1);
        CountingStore.Reset();

        trie.Set("cat", 2);

        Assert.Equal(3, CountingStore.Lookups);
        Assert.Equal(0, CountingStore.Adds);
    }

    [Fact]
    public void HasKey_MakesOneLookupPerLetter()
    {
        var trie = new Trie<CountingStore, int>();
        trie.Set("cat", 1);
        CountingStore.Reset();

        Assert.True(trie.HasKey("cat"));
        Assert.Equal(3, CountingStore.Lookups);
    }

    [Fact]
    public void HasKey_MissingEdge_StopsAtThatLetter()
    {
        var trie = new Trie<CountingStore, int>();
        trie.Set("cat", 1);
        CountingStore.Reset();

        Assert.False(trie.HasKey("dog"));
        Assert.Equal(1, CountingStore.Lookups);
    }

    [Fact]
    public void HasPrefix_WalksOnlyThePrefix()
    {
        var trie = new Trie<CountingStore, int>();
        trie.Set("cat", 1);
        CountingStore.Reset();

        Assert.True(trie.HasPrefix("ca"));
        Assert.Equal(2, CountingStore.Lookups);
    }

    private struct CountingStore : ILetteredTrieChildStore<CountingStore, TrieNode<CountingStore, int>, char>
    {
        private Dictionary<char, TrieNode<CountingStore, int>>? _children;

        public static int Lookups { get; private set; }

        public static int Adds { get; private set; }

        public static void Reset()
        {
            Lookups = 0;
            Adds = 0;
        }

        public static CountingStore Empty() => new() { _children = [] };

        public readonly TrieNode<CountingStore, int>? ChildFor(char key)
        {
            Lookups++;
            return _children!.TryGetValue(key, out var child) ? child : null;
        }

        public TrieNode<CountingStore, int> GetOrAddChildFor(char key)
        {
            Lookups++;

            if (_children!.TryGetValue(key, out var child))
            {
                return child;
            }

            Adds++;
            child = NewNode<TrieNode<CountingStore, int>>();
            _children[key] = child;
            return child;
        }

        private static TNode NewNode<TNode>()
            where TNode : class, ITrieNode<TNode, CountingStore> => TNode.New();
    }
}
