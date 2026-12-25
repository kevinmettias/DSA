using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The one trie's BitTrie, through its view BitTrieSet, held to IMaxXorSet's contract: the facts MaxXorSetContractTests
// states are generated under MaxXorSetContracts (phase 5); this class keeps what the view adds, that it holds no state
// of its own: a value inserted through it is in the trie it was made over.
public sealed partial class BitTrieSetTests
{
    private const int InsertedValue = 12;

    [Fact]
    public void Insert_ThroughTheView_IsHeldByTheTrie()
    {
        var trie = new BitTrie();
        new BitTrieSet(trie).Insert(InsertedValue);

        Assert.Equal((1, true), (trie.Count, trie.HasKey(InsertedValue)));
    }
}
