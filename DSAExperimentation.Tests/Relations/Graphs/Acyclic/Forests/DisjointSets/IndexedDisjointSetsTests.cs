using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.DisjointSets;

// IndexedDisjointSets over a few word keys, numbered by a sorted array and partitioned by quick-find: each member
// once; the keyed contract suite holds the laws under four pairings of map and disjoint sets.
public sealed partial class IndexedDisjointSetsTests
{
    private const string Unknown = "z";

    private static readonly string[] Keys = ["a", "b", "c", "a"];

    [Fact]
    public void Count_IsTheDistinctKeys() => Assert.Equal(3, Build().Count);

    [Fact]
    public void HasKey_AnUnknownKey_IsFalse() => Assert.False(Build().HasKey(Unknown));

    [Fact]
    public void TryFind_AfterAUnion_GivesBothKeysOneRepresentative()
    {
        var sets = Build();
        sets.TryUnion("a", "c");

        Assert.True(sets.TryFind("a", out var first) && sets.TryFind("c", out var second) && first == second);
    }

    [Fact]
    public void TryUnion_AnUnknownKey_IsFalse() => Assert.False(Build().TryUnion("a", Unknown));

    [Fact]
    public void IsConnected_KeysNeverUnited_IsFalse() => Assert.False(Build().IsConnected("a", "b"));

    private static IndexedDisjointSets<string, SortedArrayMap<string, int>, QuickFind> Build() => new(Keys, new(), count => new(count));
}
