using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The static tree and DAG witnesses of the two tier contracts, each over a fixture and inheriting
// the suite's laws. The four static tree witnesses reach the instance shape through
// StaticTreeSuccessors, and the DAG fixture through StaticDagSuccessors, so the suite exercises the
// adapter as well as the witness it carries. The array-and-index tree witnesses are configured in
// ArrayTreeSuccessorContractTests, and the internal heap array's law is composed in
// HeapArraySuccessorsTests.
public sealed partial class SuccessorContractTests
{
    public sealed class BinaryTree
        : TreeSuccessorsContractTests<
            BinaryTreeNode<int>,
            StaticTreeSuccessors<BinaryTreeTopology<int>, BinaryTreeNode<int>, BinaryTreeChildren<int>>,
            BinaryTreeChildren<int>>
    {
        private readonly BinaryTreeNode<int> _root = BuildRoot();

        protected override StaticTreeSuccessors<BinaryTreeTopology<int>, BinaryTreeNode<int>, BinaryTreeChildren<int>>
            Successors => default;

        protected override IReadOnlyList<BinaryTreeNode<int>> Roots => [_root];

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

    public sealed class RootedTree
        : TreeSuccessorsContractTests<
            RootedTreeNode,
            StaticTreeSuccessors<RootedTreeTopology, RootedTreeNode, ListChildren<RootedTreeNode>>,
            ListChildren<RootedTreeNode>>
    {
        private readonly RootedTreeNode _root = BuildRoot();

        protected override StaticTreeSuccessors<RootedTreeTopology, RootedTreeNode, ListChildren<RootedTreeNode>>
            Successors => default;

        protected override IReadOnlyList<RootedTreeNode> Roots => [_root];

        private static RootedTreeNode BuildRoot() => ParentArrayTree.Build([-1, 0, 0, 1, 1])[0];
    }

    // BinaryTreeTopology has no construction path, so the row names the library's own builder as
    // the witness the suite can hold: a tree BinarySearchTree made keeps the promise.
    public sealed class BuilderBinarySearchTree
        : TreeSuccessorsContractTests<
            BinaryTreeNode<int>,
            StaticTreeSuccessors<BinaryTreeTopology<int>, BinaryTreeNode<int>, BinaryTreeChildren<int>>,
            BinaryTreeChildren<int>>
    {
        private readonly BinaryTreeNode<int> _root = BuildRoot();

        protected override StaticTreeSuccessors<BinaryTreeTopology<int>, BinaryTreeNode<int>, BinaryTreeChildren<int>>
            Successors => default;

        protected override IReadOnlyList<BinaryTreeNode<int>> Roots => [_root];

        private static BinaryTreeNode<int> BuildRoot()
        {
            var tree = new BinarySearchTree<int>();

            foreach (var value in new[] { 4, 2, 6, 1, 3, 5, 7 })
            {
                tree.Insert(value);
            }

            var root = tree.Root;
            Assert.NotNull(root);

            return root;
        }
    }

    public sealed class WordTrie
        : TreeSuccessorsContractTests<
            TrieNode<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>,
            StaticTreeSuccessors<
                TrieTopology<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>,
                TrieNode<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>,
                TrieChildren<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>>,
            TrieChildren<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>>
    {
        private readonly TrieNode<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int> _root = BuildRoot();

        protected override StaticTreeSuccessors<
            TrieTopology<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>,
            TrieNode<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>,
            TrieChildren<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>> Successors => default;

        protected override IReadOnlyList<TrieNode<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>>
            Roots => [_root];

        private static TrieNode<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int> BuildRoot()
        {
            var trie = new Trie<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>();
            trie.Set("tea", 1);
            trie.Set("tee", 2);
            trie.Set("ten", 3);

            return trie.Root;
        }
    }

    public sealed class BitTrie
        : TreeSuccessorsContractTests<
            BitTrieNode,
            StaticTreeSuccessors<
                TrieNodeTopology<BitTrieNode, BinarySlots<BitTrieNode>>,
                BitTrieNode,
                TrieNodeChildren<BitTrieNode, BinarySlots<BitTrieNode>>>,
            TrieNodeChildren<BitTrieNode, BinarySlots<BitTrieNode>>>
    {
        private readonly BitTrieNode _root = BuildRoot();

        protected override StaticTreeSuccessors<
            TrieNodeTopology<BitTrieNode, BinarySlots<BitTrieNode>>,
            BitTrieNode,
            TrieNodeChildren<BitTrieNode, BinarySlots<BitTrieNode>>> Successors => default;

        protected override IReadOnlyList<BitTrieNode> Roots => [_root];

        private static BitTrieNode BuildRoot()
        {
            var root = new BitTrieNode();
            var zero = root.Children.GetOrAddChildFor(0);
            zero.Children.GetOrAddChildFor(1);
            root.Children.GetOrAddChildFor(1);

            return root;
        }
    }

    // A DAG that shares one descendant between two parents - allowed at this tier, and the case a
    // tree-only fixture would wrongly reject.
    public sealed class SharedDiamondDag
        : DagSuccessorsContractTests<
            RootedTreeNode,
            StaticDagSuccessors<RootedTreeTopology, RootedTreeNode, ListChildren<RootedTreeNode>>,
            ListChildren<RootedTreeNode>>
    {
        private readonly RootedTreeNode _root = BuildRoot();

        protected override StaticDagSuccessors<RootedTreeTopology, RootedTreeNode, ListChildren<RootedTreeNode>>
            Successors => default;

        protected override IReadOnlyList<RootedTreeNode> Roots => [_root];

        private static RootedTreeNode BuildRoot()
        {
            var root = new RootedTreeNode(0);
            var left = new RootedTreeNode(1);
            var right = new RootedTreeNode(2);
            var shared = new RootedTreeNode(3);
            root.Children.Add(left);
            root.Children.Add(right);
            left.Children.Add(shared);
            right.Children.Add(shared);

            return root;
        }
    }
}
