using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

// MemberListPartition, the member lists merged smaller into larger, over a few word keys: each member once; the keyed contract suite holds the laws.
public sealed partial class MemberListPartitionTests
{
    private const string Unknown = "z";

    private static readonly string[] Keys = ["a", "b", "c", "a"];

    [Fact]
    public void Count_IsTheDistinctKeys() => Assert.Equal(3, new MemberListPartition<string>(Keys).Count);

    [Fact]
    public void HasKey_AnUnknownKey_IsFalse() => Assert.False(new MemberListPartition<string>(Keys).HasKey(Unknown));

    [Fact]
    public void TryFind_AfterAUnion_GivesBothKeysOneRepresentative()
    {
        var sets = new MemberListPartition<string>(Keys);
        sets.TryUnion("a", "c");

        Assert.True(sets.TryFind("a", out var first) && sets.TryFind("c", out var second) && first == second);
    }

    [Fact]
    public void TryUnion_AnUnknownKey_IsFalse() => Assert.False(new MemberListPartition<string>(Keys).TryUnion("a", Unknown));

    [Fact]
    public void IsConnected_KeysNeverUnited_IsFalse() => Assert.False(new MemberListPartition<string>(Keys).IsConnected("a", "b"));
}
