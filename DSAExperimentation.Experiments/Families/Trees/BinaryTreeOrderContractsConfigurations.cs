using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Trees;

// The binary-tree order configurations (program S; phase 5): the dedicated tree's slots source and the arena form's
// slots source, each running BinaryTreeOrderContractTests over one built binary search tree. The tree's shape and
// labels come from the hooks type each configuration names.
/// <summary>The binary-tree order contract family's configurations and their tree hooks.</summary>
[Family(typeof(IBinaryChildSlotsSource<,>), LawSuite = "BinaryTreeOrderContractTests")]
public static class BinaryTreeOrderContractsConfigurations
{
    // The binary search tree the suite is configured over: 50 at the root (node 0), 30 and 70 below it (nodes 1, 2),
    // 20 and 40 under 30 (nodes 3, 4), 80 as 70's right-only child (node 5) and 10 as 20's left-only child (node 6).
    private const int Absent = BinaryTreeForm<int>.Absent;
    private const int SearchTreeCount = 7;

    /// <summary>The hooks a binary-tree order configuration gives the contract suite.</summary>
    /// <typeparam name="TSource">The slots source type under test.</typeparam>
    /// <typeparam name="TVertex">The tree's vertex type.</typeparam>
    /// <typeparam name="TSlots">The vertex's slots type.</typeparam>
    public interface IBinaryTreeOrderHooks<TSource, TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
    {
        /// <summary>Gets the slots source of the built tree.</summary>
        static abstract TSource Source { get; }

        /// <summary>Gets the built tree's root.</summary>
        static abstract TVertex Root { get; }

        /// <summary>Gets how many nodes the built tree has.</summary>
        static abstract int NodeCount { get; }

        /// <summary>Gets the value a vertex holds.</summary>
        /// <param name="vertex">The vertex.</param>
        /// <returns>The vertex's value.</returns>
        static abstract int ValueOf(TVertex vertex);
    }

    /// <summary>The dedicated tree's slots source.</summary>
    /// <returns>The slots source.</returns>
    [Configuration("OverDedicatedTree", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(BinaryTreeNode<int>), typeof(BinaryTreeSlots<int>), typeof(DedicatedTreeHooks) })]
    public static BinaryTreeSlotsSource<int> OverDedicatedTree() => default;

    /// <summary>The arena form's slots source.</summary>
    /// <returns>The slots source.</returns>
    [Configuration("OverForm", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(BinaryTreeFormSlots<int>), typeof(FormTreeHooks) })]
    public static BinaryTreeFormSlotsSource<int> OverForm() => new(SearchTree());

    /// <summary>The dedicated tree hooks.</summary>
    public readonly struct DedicatedTreeHooks : IBinaryTreeOrderHooks<BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>>
    {
        private static readonly BinaryTreeNode<int> BuiltRoot = SearchTree().ToBinaryTreeNode();

        /// <inheritdoc/>
        public static BinaryTreeSlotsSource<int> Source => default;

        /// <inheritdoc/>
        public static BinaryTreeNode<int> Root => BuiltRoot;

        /// <inheritdoc/>
        public static int NodeCount => SearchTreeCount;

        /// <inheritdoc/>
        public static int ValueOf(BinaryTreeNode<int> vertex) => vertex.Value;
    }

    /// <summary>The form tree hooks.</summary>
    public readonly struct FormTreeHooks : IBinaryTreeOrderHooks<BinaryTreeFormSlotsSource<int>, int, BinaryTreeFormSlots<int>>
    {
        private static readonly BinaryTreeForm<int> Form = SearchTree();

        /// <inheritdoc/>
        public static BinaryTreeFormSlotsSource<int> Source => new(Form);

        /// <inheritdoc/>
        public static int Root => Form.Root;

        /// <inheritdoc/>
        public static int NodeCount => Form.Count;

        /// <inheritdoc/>
        public static int ValueOf(int vertex) => Form.ValueAt(vertex);
    }

    private static BinaryTreeForm<int> SearchTree() =>
        new(
            [50, 30, 70, 20, 40, 80, 10],
            [1, 3, Absent, 6, Absent, Absent, Absent],
            [2, 4, 5, Absent, Absent, Absent, Absent]);
}
