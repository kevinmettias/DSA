using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// TwoFieldBitTrie, the hand-specialized strategy for the maximum-XOR set: the facts MaxXorSetContractTests states are
// generated under MaxXorSetContracts (phase 5); this class keeps what the strategy adds, that the set is a struct over
// shared contents, so a copy inserts into the same set.
public sealed partial class TwoFieldBitTrieTests
{
    private const int InsertedValue = 12;

    [Fact]
    public void Insert_ThroughACopy_IsHeldByTheOriginal()
    {
        var set = TwoFieldBitTrie.Empty();
        var copy = set;
        copy.Insert(InsertedValue);

        Assert.Equal((1, true), (set.Count, set.HasKey(InsertedValue)));
    }
}
