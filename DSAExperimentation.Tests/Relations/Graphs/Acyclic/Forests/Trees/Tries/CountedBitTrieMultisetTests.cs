using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The one trie's CountedBitTrie, through its view CountedBitTrieMultiset: the facts XorMultisetContractTests states
// are generated under XorMultisetContracts (phase 5); this class keeps what the view adds, that it holds no state of
// its own: a value inserted through it is in the trie it was made over.
public sealed partial class CountedBitTrieMultisetTests
{
    private const int InsertedValue = 12;

    [Fact]
    public void Insert_ThroughTheView_IsHeldByTheTrie()
    {
        var trie = new CountedBitTrie();
        new CountedBitTrieMultiset(trie).Insert(InsertedValue);

        Assert.Equal((1, true), (trie.Count, trie.TryRemove(InsertedValue)));
    }
}
