using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// PooledCountedBitTrie, the hand-specialized strategy for the XOR multiset, through its view
// PooledCountedBitTrieMultiset: the facts XorMultisetContractTests states are generated under XorMultisetContracts
// (phase 5); this class keeps what the view adds, that it holds no state of its own: a value inserted through it is in
// the trie it was made over.
public sealed partial class PooledCountedBitTrieMultisetTests
{
    private const int InsertedValue = 12;

    [Fact]
    public void Insert_ThroughTheView_IsHeldByTheTrie()
    {
        var trie = new PooledCountedBitTrie();
        new PooledCountedBitTrieMultiset(trie).Insert(InsertedValue);

        Assert.Equal((1, true), (trie.Count, trie.TryRemove(InsertedValue)));
    }
}
