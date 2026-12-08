using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Properties;

// The open-addressing table (program S, R5) where probing can go wrong: keys kept through several doublings,
// keys whose hashes all collide - every probe runs from one home slot - and a table cleared and filled again.
// The property-map contract suite holds its vertex map to a dictionary model.
public sealed partial class ProbingTableTests
{
    private const int ManyKeys = 1000;
    private const int CollidingKeys = 50;

    [Fact]
    public void Set_PastSeveralDoublings_KeepsEveryValue()
    {
        var table = new ProbingTable<int, int, StructuralIdentity<int>>();

        for (var key = 0; key < ManyKeys; key++)
        {
            table.Set(key, -key);
        }

        Assert.All(Enumerable.Range(0, ManyKeys), key => Assert.True(table.TryGetValue(key, out var value) && value == -key));
    }

    [Fact]
    public void TryGetValue_WhenEveryHashCollides_FindsEachKeyAlongTheProbe()
    {
        var table = new ProbingTable<int, int, CollidingIdentity>();

        for (var key = 0; key < CollidingKeys; key++)
        {
            table.Set(key, key);
        }

        Assert.All(Enumerable.Range(0, CollidingKeys), key => Assert.True(table.TryGetValue(key, out var value) && value == key));
        Assert.False(table.TryGetValue(CollidingKeys, out _));
    }

    [Fact]
    public void Clear_EmptiesTheTable()
    {
        var table = new ProbingTable<int, int, StructuralIdentity<int>>();
        table.Set(1, 1);

        table.Clear();

        Assert.False(table.TryGetValue(1, out _));
    }

    [Fact]
    public void Clear_LeavesTheTableUsable()
    {
        var table = new ProbingTable<int, int, StructuralIdentity<int>>();
        table.Set(1, 1);
        table.Clear();

        table.Set(2, 2);

        Assert.True(table.TryGetValue(2, out _));
    }

    // Every vertex hashes alike, so every key shares one home slot and is found only by probing past the others.
    private readonly struct CollidingIdentity : IVertexIdentity<int>
    {
        public static bool Same(int left, int right) => left == right;

        public static int HashOf(int vertex) => 0;
    }
}
