using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using BitTrieChildren = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNodeChildren<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BinarySlots<DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode>>;
using BitTrieSuccessors = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.StaticTreeSuccessors<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNodeTopology<
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode,
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BinarySlots<DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode>>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNodeChildren<
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode,
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BinarySlots<DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.BitTrieNode>>>;
using WordTrieChildren = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieChildren<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.AlphabetSlots<
        DSAExperimentation.Domain.Language.English.EnglishLowercase,
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.DenseTrieLayout,
        int>,
    int>;
using WordTrieNode = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNode<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.AlphabetSlots<
        DSAExperimentation.Domain.Language.English.EnglishLowercase,
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.DenseTrieLayout,
        int>,
    int>;
using WordTrieSuccessors = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.StaticTreeSuccessors<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieTopology<
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.AlphabetSlots<
            DSAExperimentation.Domain.Language.English.EnglishLowercase,
            DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.DenseTrieLayout,
            int>,
        int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNode<
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.AlphabetSlots<
            DSAExperimentation.Domain.Language.English.EnglishLowercase,
            DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.DenseTrieLayout,
            int>,
        int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieChildren<
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.AlphabetSlots<
            DSAExperimentation.Domain.Language.English.EnglishLowercase,
            DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.DenseTrieLayout,
            int>,
        int>>;

namespace DSAExperimentation.Experiments.Families.Trees;

// The tree-tier successor configurations (program S; phase 5): the static tree witnesses over the binary tree, the
// rooted tree, the builder's search tree, the word trie and the bit trie; the array-and-index witnesses of the
// parent array, the segment arena and the two Fenwick forests; the dedicated tree from a form; and the form as an
// n-ary tree. Each runs TreeSuccessorsContractTests, whose hook type supplies the witness and its roots over a
// fixture.
/// <summary>The tree successor contract family's configurations and their fixture hooks.</summary>
[Family(typeof(ITreeSuccessors<,>), LawSuite = "TreeSuccessorsContractTests")]
public static class TreeSuccessorContractsConfigurations
{
    private const int SegmentLeafCount = 5;
    private const int FenwickSize = 10;
    private const int Absent = BinaryTreeForm<int>.Absent;

    /// <summary>The hooks a tree successor configuration gives the contract suite.</summary>
    /// <typeparam name="TSuccessors">The tree witness type.</typeparam>
    /// <typeparam name="TVertex">The tree's vertex type.</typeparam>
    /// <typeparam name="TChildren">The vertex's children view type.</typeparam>
    public interface ITreeSuccessorsHooks<TSuccessors, TVertex, TChildren>
        : DagSuccessorContractsConfigurations.IDagSuccessorsHooks<TSuccessors, TVertex, TChildren>
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>;

    /// <summary>The static binary tree witness.</summary>
    /// <returns>The witness.</returns>
    [Configuration("BinaryTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(BinaryTreeNode<int>), typeof(BinaryTreeChildren<int>), typeof(BinaryTreeHooks) })]
    public static StaticTreeSuccessors<BinaryTreeTopology<int>, BinaryTreeNode<int>, BinaryTreeChildren<int>> BinaryTree() => default;

    /// <summary>The static rooted tree witness.</summary>
    /// <returns>The witness.</returns>
    [Configuration("RootedTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(RootedTreeNode), typeof(ListChildren<RootedTreeNode>), typeof(RootedTreeHooks) })]
    public static StaticTreeSuccessors<RootedTreeTopology, RootedTreeNode, ListChildren<RootedTreeNode>> RootedTree() => default;

    /// <summary>The static binary tree witness over a builder's search tree.</summary>
    /// <returns>The witness.</returns>
    [Configuration("BuilderBinarySearchTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(BinaryTreeNode<int>), typeof(BinaryTreeChildren<int>), typeof(BuilderBinarySearchTreeHooks) })]
    public static StaticTreeSuccessors<BinaryTreeTopology<int>, BinaryTreeNode<int>, BinaryTreeChildren<int>> BuilderBinarySearchTree() => default;

    /// <summary>The static word trie witness.</summary>
    /// <returns>The witness.</returns>
    [Configuration("WordTrie", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(WordTrieNode), typeof(WordTrieChildren), typeof(WordTrieHooks) })]
    public static WordTrieSuccessors WordTrie() => default;

    /// <summary>The static bit trie witness.</summary>
    /// <returns>The witness.</returns>
    [Configuration("BitTrie", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(BitTrieNode), typeof(BitTrieChildren), typeof(BitTrieHooks) })]
    public static BitTrieSuccessors BitTrie() => default;

    /// <summary>The parent array's own-id witness.</summary>
    /// <returns>The witness.</returns>
    [Configuration("ParentArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(OffsetChildren), typeof(ParentArrayHooks) })]
    public static ParentArraySuccessors ParentArray() => new(Parents());

    /// <summary>The segment arena's node-index witness.</summary>
    /// <returns>The witness.</returns>
    [Configuration("SegmentArena", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(OffsetChildren), typeof(SegmentArenaHooks) })]
    public static SegmentTreeSuccessors SegmentArena() => new(SegmentLeafCount);

    /// <summary>The Fenwick update forest's witness.</summary>
    /// <returns>The witness.</returns>
    [Configuration("FenwickUpdateForest", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(OffsetChildren), typeof(FenwickUpdateForestHooks) })]
    public static FenwickUpdateTreeSuccessors FenwickUpdateForest() => new(FenwickSize);

    /// <summary>The Fenwick query forest's witness.</summary>
    /// <returns>The witness.</returns>
    [Configuration("FenwickQueryForest", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(OffsetChildren), typeof(FenwickQueryForestHooks) })]
    public static FenwickQueryTreeSuccessors FenwickQueryForest() => new(FenwickSize);

    /// <summary>The dedicated tree a form builds, walked through its slots.</summary>
    /// <returns>The witness.</returns>
    [Configuration("DedicatedTreeFromForm", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified,
        LawSuiteArguments = new[]
        {
            typeof(BinaryTreeNode<int>),
            typeof(ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>),
            typeof(DedicatedTreeFromFormHooks),
        })]
    public static SlotTreeSuccessors<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>> DedicatedTreeFromForm() => default;

    /// <summary>The form derived as an n-ary tree.</summary>
    /// <returns>The witness.</returns>
    [Configuration("FormAsTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(ChildSlotsChildren<int, BinaryTreeFormSlots<int>>), typeof(FormAsTreeHooks) })]
    public static BinaryTreeFormTreeSuccessors<int> FormAsTree() => new(SampleForm());

    /// <summary>The binary tree hooks.</summary>
    public readonly struct BinaryTreeHooks
        : ITreeSuccessorsHooks<StaticTreeSuccessors<BinaryTreeTopology<int>, BinaryTreeNode<int>, BinaryTreeChildren<int>>, BinaryTreeNode<int>, BinaryTreeChildren<int>>
    {
        private static readonly BinaryTreeNode<int> BuiltRoot = BuildRoot();

        /// <inheritdoc/>
        public static StaticTreeSuccessors<BinaryTreeTopology<int>, BinaryTreeNode<int>, BinaryTreeChildren<int>> Successors => default;

        /// <inheritdoc/>
        public static IReadOnlyList<BinaryTreeNode<int>> Roots => [BuiltRoot];

        private static BinaryTreeNode<int> BuildRoot()
        {
            var root = new BinaryTreeNode<int>(1);
            root.Left = new BinaryTreeNode<int>(2);
            root.Right = new BinaryTreeNode<int>(3);
            root.Left.Left = new BinaryTreeNode<int>(4);
            root.Left.Right = new BinaryTreeNode<int>(5);

            return root;
        }
    }

    /// <summary>The rooted tree hooks.</summary>
    public readonly struct RootedTreeHooks
        : ITreeSuccessorsHooks<StaticTreeSuccessors<RootedTreeTopology, RootedTreeNode, ListChildren<RootedTreeNode>>, RootedTreeNode, ListChildren<RootedTreeNode>>
    {
        private static readonly RootedTreeNode BuiltRoot = ParentArrayTree.Build([-1, 0, 0, 1, 1])[0];

        /// <inheritdoc/>
        public static StaticTreeSuccessors<RootedTreeTopology, RootedTreeNode, ListChildren<RootedTreeNode>> Successors => default;

        /// <inheritdoc/>
        public static IReadOnlyList<RootedTreeNode> Roots => [BuiltRoot];
    }

    /// <summary>The builder's search tree hooks.</summary>
    public readonly struct BuilderBinarySearchTreeHooks
        : ITreeSuccessorsHooks<StaticTreeSuccessors<BinaryTreeTopology<int>, BinaryTreeNode<int>, BinaryTreeChildren<int>>, BinaryTreeNode<int>, BinaryTreeChildren<int>>
    {
        private static readonly BinaryTreeNode<int> BuiltRoot = BuildRoot();

        /// <inheritdoc/>
        public static StaticTreeSuccessors<BinaryTreeTopology<int>, BinaryTreeNode<int>, BinaryTreeChildren<int>> Successors => default;

        /// <inheritdoc/>
        public static IReadOnlyList<BinaryTreeNode<int>> Roots => [BuiltRoot];

        private static BinaryTreeNode<int> BuildRoot()
        {
            var tree = new BinarySearchTree<int>();

            foreach (var value in new[] { 4, 2, 6, 1, 3, 5, 7 })
            {
                tree.Insert(value);
            }

            return tree.Root ?? throw new InvalidOperationException("The builder's tree has a root.");
        }
    }

    /// <summary>The word trie hooks.</summary>
    public readonly struct WordTrieHooks : ITreeSuccessorsHooks<WordTrieSuccessors, WordTrieNode, WordTrieChildren>
    {
        private static readonly WordTrieNode BuiltRoot = BuildRoot();

        /// <inheritdoc/>
        public static WordTrieSuccessors Successors => default;

        /// <inheritdoc/>
        public static IReadOnlyList<WordTrieNode> Roots => [BuiltRoot];

        private static WordTrieNode BuildRoot()
        {
            var trie = new Trie<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>();
            trie.Set("tea", 1);
            trie.Set("tee", 2);
            trie.Set("ten", 3);

            return trie.Root;
        }
    }

    /// <summary>The bit trie hooks.</summary>
    public readonly struct BitTrieHooks : ITreeSuccessorsHooks<BitTrieSuccessors, BitTrieNode, BitTrieChildren>
    {
        private static readonly BitTrieNode BuiltRoot = BuildRoot();

        /// <inheritdoc/>
        public static BitTrieSuccessors Successors => default;

        /// <inheritdoc/>
        public static IReadOnlyList<BitTrieNode> Roots => [BuiltRoot];

        private static BitTrieNode BuildRoot()
        {
            var trie = new BitTrie();
            trie.Insert(0);
            trie.Insert(5);

            return trie.Root;
        }
    }

    /// <summary>The parent array hooks.</summary>
    public readonly struct ParentArrayHooks : ITreeSuccessorsHooks<ParentArraySuccessors, int, OffsetChildren>
    {
        /// <inheritdoc/>
        public static ParentArraySuccessors Successors => new(Parents());

        /// <inheritdoc/>
        public static IReadOnlyList<int> Roots => [0];
    }

    /// <summary>The segment arena hooks.</summary>
    public readonly struct SegmentArenaHooks : ITreeSuccessorsHooks<SegmentTreeSuccessors, int, OffsetChildren>
    {
        /// <inheritdoc/>
        public static SegmentTreeSuccessors Successors => new(SegmentLeafCount);

        /// <inheritdoc/>
        public static IReadOnlyList<int> Roots => [0];
    }

    /// <summary>The Fenwick update forest hooks.</summary>
    public readonly struct FenwickUpdateForestHooks : ITreeSuccessorsHooks<FenwickUpdateTreeSuccessors, int, OffsetChildren>
    {
        /// <inheritdoc/>
        public static FenwickUpdateTreeSuccessors Successors => new(FenwickSize);

        /// <inheritdoc/>
        public static IReadOnlyList<int> Roots => [.. new FenwickUpdateTreeSuccessors(FenwickSize).Roots];
    }

    /// <summary>The Fenwick query forest hooks.</summary>
    public readonly struct FenwickQueryForestHooks : ITreeSuccessorsHooks<FenwickQueryTreeSuccessors, int, OffsetChildren>
    {
        /// <inheritdoc/>
        public static FenwickQueryTreeSuccessors Successors => new(FenwickSize);

        /// <inheritdoc/>
        public static IReadOnlyList<int> Roots => [.. new FenwickQueryTreeSuccessors(FenwickSize).Roots];
    }

    /// <summary>The dedicated tree from form hooks.</summary>
    public readonly struct DedicatedTreeFromFormHooks
        : ITreeSuccessorsHooks<SlotTreeSuccessors<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>, BinaryTreeNode<int>, ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>>
    {
        private static readonly BinaryTreeNode<int> BuiltRoot = SampleForm().ToBinaryTreeNode();

        /// <inheritdoc/>
        public static SlotTreeSuccessors<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>> Successors => default;

        /// <inheritdoc/>
        public static IReadOnlyList<BinaryTreeNode<int>> Roots => [BuiltRoot];
    }

    /// <summary>The form as tree hooks.</summary>
    public readonly struct FormAsTreeHooks : ITreeSuccessorsHooks<BinaryTreeFormTreeSuccessors<int>, int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>
    {
        private static readonly BinaryTreeForm<int> Form = SampleForm();

        /// <inheritdoc/>
        public static BinaryTreeFormTreeSuccessors<int> Successors => new(Form);

        /// <inheritdoc/>
        public static IReadOnlyList<int> Roots => [Form.Root];
    }

    private static int[] Parents() => [-1, 0, 0, 1, 1];

    private static BinaryTreeForm<int> SampleForm() =>
        new(
            [1, 2, 3, 4, 5, 6],
            [1, 3, Absent, Absent, Absent, Absent],
            [2, 4, 5, Absent, Absent, Absent]);
}
