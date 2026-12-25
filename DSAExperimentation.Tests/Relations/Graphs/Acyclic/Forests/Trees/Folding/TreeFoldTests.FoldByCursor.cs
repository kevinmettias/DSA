using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Cursors;
using DSAExperimentation.Relations.Graphs.Folding;

using Children = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedTrieChildren<int>;
using Node = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNode<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedChildren<int>, int>;
using Successors = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedTrieSuccessors<int>;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Folding;

// TreeFold.FoldByCursor, the tree fold's access dimension (program S, S14). On random hashed tries - whose children an index read
// reaches by walking the map, O(i) - TreeFold.FoldByCursor gives what the indexed recursion gives under each
// of C1's four frame cursors: the resumed and carried positions, which read a node's children in one pass,
// the indexed cursor, and the materialized copy. The algebra is position-sensitive, so the cursors are held
// to the order Get gives, and each node is combined once. A trie one word deep and far deeper than the call
// stack allows folds to its height.
public sealed partial class TreeFoldTests
{
    private const int Seed = 2026;
    private const int Tries = 60;
    private const int MostWords = 40;
    private const int LongestWord = 8;
    private const int DeepWord = 200_000;
    private const long Modulus = 1_000_000_007;

    [Fact]
    public void FoldByCursor_OnRandomHashedTries_UnderEveryCursor_FoldsWhatTheIndexedRecursionFolds()
    {
        var random = new Random(Seed);

        for (var trie = 0; trie < Tries; trie++)
        {
            var root = RandomTrie(random);
            var (expectedCalls, calls) = (new CallCount(), new CallCount());
            var expected = TreeFold.Fold<Successors, Node, Children, Signature, long>(default, root, new Signature(expectedCalls));

            Assert.Equal(expected, TreeFold.FoldByCursor<Successors, Node, Children, ResumedFrameCursor<Node, Successors, Children, HashMapPosition>, Signature, long>(
                default, root, new Signature(calls)));
            Assert.Equal(expectedCalls.Value, calls.Value);
            Assert.Equal(expected, TreeFold.FoldByCursor<Successors, Node, Children, CarriedFrameCursor<Node, Successors, Children, HashMapPosition>, Signature, long>(
                default, root, new Signature(new CallCount())));
            Assert.Equal(expected, TreeFold.FoldByCursor<Successors, Node, Children, IndexedFrameCursor<Node, Successors, Children>, Signature, long>(
                default, root, new Signature(new CallCount())));
            Assert.Equal(expected, TreeFold.FoldByCursor<Successors, Node, Children, MaterializedFrameCursor<Node, Successors, Children>, Signature, long>(
                default, root, new Signature(new CallCount())));
        }
    }

    [Fact]
    public void FoldByCursor_ATrieDeeperThanTheCallStack_FoldsToItsHeight()
    {
        var root = new Node();
        var node = root;

        for (var letter = 0; letter < DeepWord; letter++)
        {
            node = node.Children.GetOrAddChildFor((char)('a' + (letter % 26)));
        }

        Assert.Equal(DeepWord + 1, TreeFold.FoldByCursor<Successors, Node, Children, ResumedFrameCursor<Node, Successors, Children, HashMapPosition>, Height, int>(
            default, root, default));
    }

    private static Node RandomTrie(Random random)
    {
        var root = new Node();

        for (var word = random.Next(1, MostWords); word > 0; word--)
        {
            var node = root;

            for (var length = random.Next(1, LongestWord + 1); length > 0; length--)
            {
                node = node.Children.GetOrAddChildFor((char)('a' + random.Next(26)));
            }
        }

        return root;
    }

    private sealed class CallCount
    {
        public int Value { get; set; }
    }

    // A node's signature over its children's in order, so a child read out of Get's order changes it.
    private readonly struct Signature(CallCount calls) : IFoldAlgebra<Node, long>
    {
        public long Empty => 0;

        public long Combine(Node node, ReadOnlySpan<long> children)
        {
            calls.Value++;
            var signature = 1L;

            for (var position = 0; position < children.Length; position++)
            {
                signature = ((signature * 31) + ((position + 1) * children[position])) % Modulus;
            }

            return signature;
        }
    }

    private readonly struct Height : IFoldAlgebra<Node, int>
    {
        public int Empty => 0;

        public int Combine(Node node, ReadOnlySpan<int> children)
        {
            var tallest = 0;

            foreach (var child in children)
            {
                tallest = Math.Max(tallest, child);
            }

            return tallest + 1;
        }
    }
}
