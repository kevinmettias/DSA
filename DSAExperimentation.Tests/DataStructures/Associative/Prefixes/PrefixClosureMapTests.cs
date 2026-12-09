using DSAExperimentation.DataStructures.Associative.Prefixes;

namespace DSAExperimentation.Tests.DataStructures.Associative.Prefixes;

// The prefix closure keeps every prefix of every key, so a prefix query is one membership test.
public sealed partial class PrefixClosureMapTests
{
    [Fact]
    public void Set_ThenTryGetValue_ReadsTheValue()
    {
        var map = new PrefixClosureMap<int>();
        map.Set("tree", 3);

        Assert.True(map.TryGetValue("tree", out var value));
        Assert.Equal(3, value);
    }

    [Fact]
    public void HasKey_APrefixOfAKey_IsNoKey()
    {
        var map = new PrefixClosureMap<int>();
        map.Set("tree", 3);

        Assert.False(map.HasKey("tr"));
    }

    [Fact]
    public void HasPrefix_APrefixOfAKey_IsTrueAndAnotherFalse()
    {
        var map = new PrefixClosureMap<int>();
        map.Set("tree", 3);

        Assert.Equal((true, false), (map.HasPrefix("tre"), map.HasPrefix("ta")));
    }

    [Fact]
    public void Count_CountsDistinctKeys()
    {
        var map = new PrefixClosureMap<int>();
        map.Set("tree", 3);
        map.Set("tree", 4);

        Assert.Equal(1, map.Count);
    }
}
