using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The edge-map trie keeps a key's value at the state its letters lead to, and a prefix is any state an edge reaches.
public sealed partial class EdgeMapTrieTests
{
    [Fact]
    public void Set_ThenTryGetValue_ReadsTheValue()
    {
        var map = new EdgeMapTrie<int>();
        map.Set("tree", 3);

        Assert.True(map.TryGetValue("tree", out var value));
        Assert.Equal(3, value);
    }

    [Fact]
    public void HasKey_APrefixOfAKey_IsNoKey()
    {
        var map = new EdgeMapTrie<int>();
        map.Set("tree", 3);

        Assert.False(map.HasKey("tr"));
    }

    [Fact]
    public void HasPrefix_APrefixOfAKey_IsTrueAndAnotherFalse()
    {
        var map = new EdgeMapTrie<int>();
        map.Set("tree", 3);

        Assert.Equal((true, false), (map.HasPrefix("tre"), map.HasPrefix("ta")));
    }

    [Fact]
    public void Count_CountsDistinctKeys()
    {
        var map = new EdgeMapTrie<int>();
        map.Set("tree", 3);
        map.Set("tree", 4);

        Assert.Equal(1, map.Count);
    }
}
