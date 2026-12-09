using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.DataStructures.Associative;

// The association list finds a key by scanning with the keys' equality, so a comparer may fold keys together.
// The contract suite holds the rest.
public sealed partial class AssociationListTests
{
    [Fact]
    public void Set_UnderACaseFoldingComparer_ReplacesTheFoldedKey()
    {
        var map = new AssociationList<string, int>(StringComparer.OrdinalIgnoreCase);
        map.Set("Tree", 1);

        map.Set("TREE", 2);

        Assert.True(map.TryGetValue("tree", out var value));
        Assert.Equal((2, 1), (value, map.Count));
    }

    [Fact]
    public void TryGetValue_AnAbsentKey_IsFalse() => Assert.False(new AssociationList<int, int>().TryGetValue(1, out _));

    [Fact]
    public void Clear_LeavesNoKey()
    {
        var map = new AssociationList<int, int>();
        map.Set(1, 2);

        map.Clear();

        Assert.Equal(0, map.Count);
    }
}
