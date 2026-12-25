using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using BitChildren = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNodeChildren<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BinarySlots<
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode>>;
using BitTopology = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNodeTopology<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BinarySlots<
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode>>;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The bit trie's own members beside the set contract: its root, and the tree-topology witness it
// has as a trie over an ordered store. Its set contract is TrieContractTests', run over an int's
// bits in TrieTests, and its maximum-XOR query is MaxXorSetContractTests', run over it through
// BitTrieSet.
public sealed partial class BitTrieTests
{
    // 0 and 1 share every bit but the last: the root, the 31 nodes of their shared chain, and the
    // two leaves where they part.
    private const int NodesOfZeroAndOne = 34;

    [Fact]
    public void Root_IsTheSameNodeAcrossCalls()
    {
        var trie = new BitTrie();

        Assert.Same(trie.Root, trie.Root);
    }

    // The tree-topology witness is real, not just a satisfied interface: TreeMetrics.Size, generic
    // over any ITreeTopology, counts every node with no bit-trie code.
    [Fact]
    public void Size_ViaTreeMetrics_CountsEveryNodeAcrossASharedBitPrefixChain()
    {
        var trie = TrieOf([0, 1]);

        Assert.Equal(NodesOfZeroAndOne, TreeMetrics.Size<BitTrieNode, BitTopology, BitChildren>(trie.Root));
    }

    private static BitTrie TrieOf(int[] values)
    {
        var trie = new BitTrie();

        foreach (var value in values)
        {
            trie.Insert(value);
        }

        return trie;
    }
}
