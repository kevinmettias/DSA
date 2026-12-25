using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Reducing;
using Dedicated = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.SlotTreeSuccessors<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeNode<int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeSlots<int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeSlotsSource<int>>;
using DedicatedChildren = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.ChildSlotsChildren<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeNode<int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeSlots<int>>;
using FormChildren = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.ChildSlotsChildren<
    int, DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeFormSlots<int>>;

namespace DSAExperimentation.Experiments.Families.Trees;

// The binary-tree representation matrix (program S; phase 5, P3.3-W1a): one binary tree read into a neutral form,
// derived as a general graph, a DAG and an n-ary tree and as the dedicated BinaryTreeNode tree, and measured under
// every algorithm tier each derivation declares. The experiment has no generic contract suite of its own; its harness
// tests hold every cell of the matrix to the dedicated tree-tier baseline, so its configurations are admitted to the
// benchmark alone.
/// <summary>The binary-tree representation family's configurations and their measured cells.</summary>
[Family(typeof(BinaryTreeRepresentationConfigurations.IBinaryTreeRepresentationStrategy<>), Benchmark = "BinaryTreeRepresentationBenchmarks")]
public static class BinaryTreeRepresentationConfigurations
{
    private const string NoLawSuite = "the representation matrix has no generic law suite; its harness tests hold the cells to the dedicated baseline";

    /// <summary>A cell of the binary-tree representation matrix.</summary>
    /// <typeparam name="TSelf">The cell type itself.</typeparam>
    public interface IBinaryTreeRepresentationStrategy<TSelf>
        where TSelf : struct, IBinaryTreeRepresentationStrategy<TSelf>
    {
        /// <summary>Measures the tree's height and size through this cell.</summary>
        /// <param name="strategy">The cell value.</param>
        /// <param name="form">The neutral binary-tree form.</param>
        /// <param name="dedicated">The dedicated BinaryTreeNode tree.</param>
        /// <returns>The tree's height in vertices and its size.</returns>
        static abstract (int Height, int Size) Measure(TSelf strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated);
    }

    /// <summary>The graph tier over the graph form.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("GraphTierOverGraphForm", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static GraphTierOverGraphFormStrategy GraphTierOverGraphForm() => default;

    /// <summary>The graph tier over the DAG form.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("GraphTierOverDagForm", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static GraphTierOverDagFormStrategy GraphTierOverDagForm() => default;

    /// <summary>The graph tier over the tree form.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("GraphTierOverTreeForm", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static GraphTierOverTreeFormStrategy GraphTierOverTreeForm() => default;

    /// <summary>The graph tier over the tree form with the dedicated tree's tracked guard, isolating guard storage from representation.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("GraphTierOverTreeFormTrackedGuard", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static GraphTierOverTreeFormTrackedGuardStrategy GraphTierOverTreeFormTrackedGuard() => default;

    /// <summary>The graph tier over the dedicated tree.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("GraphTierOverDedicatedTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static GraphTierOverDedicatedTreeStrategy GraphTierOverDedicatedTree() => default;

    /// <summary>The DAG tier over the DAG form.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("DagTierOverDagForm", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static DagTierOverDagFormStrategy DagTierOverDagForm() => default;

    /// <summary>The DAG tier over the tree form.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("DagTierOverTreeForm", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static DagTierOverTreeFormStrategy DagTierOverTreeForm() => default;

    /// <summary>The DAG tier over the dedicated tree.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("DagTierOverDedicatedTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static DagTierOverDedicatedTreeStrategy DagTierOverDedicatedTree() => default;

    /// <summary>The tree tier over the tree form.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("TreeTierOverTreeForm", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static TreeTierOverTreeFormStrategy TreeTierOverTreeForm() => default;

    /// <summary>The tree tier over the dedicated tree, the matrix's baseline.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("TreeTierOverDedicatedTree", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static TreeTierOverDedicatedTreeStrategy TreeTierOverDedicatedTree() => default;

    /// <summary>The binary tier over the form's slots.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("BinaryTierOverFormSlots", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static BinaryTierOverFormSlotsStrategy BinaryTierOverFormSlots() => default;

    /// <summary>The binary tier over the dedicated tree's slots.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("BinaryTierOverDedicatedSlots", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static BinaryTierOverDedicatedSlotsStrategy BinaryTierOverDedicatedSlots() => default;

    /// <summary>The graph tier over the graph form strategy.</summary>
    public readonly struct GraphTierOverGraphFormStrategy : IBinaryTreeRepresentationStrategy<GraphTierOverGraphFormStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(GraphTierOverGraphFormStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            Reduce.Graph<
                BinaryTreeFormSuccessors<int>, BinaryTreeFormVertices<int>, int, FormChildren,
                DepthFirstReduceOrder<int>, HeightAndSizeReduceAlgebra<int>, (int Height, int Size)>(
                new BinaryTreeFormSuccessors<int>(form), new BinaryTreeFormVertices<int>(form), form.Root);
    }

    /// <summary>The graph tier over the DAG form strategy.</summary>
    public readonly struct GraphTierOverDagFormStrategy : IBinaryTreeRepresentationStrategy<GraphTierOverDagFormStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(GraphTierOverDagFormStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            Reduce.Graph<
                BinaryTreeFormDagSuccessors<int>, BinaryTreeFormVertices<int>, int, FormChildren,
                DepthFirstReduceOrder<int>, HeightAndSizeReduceAlgebra<int>, (int Height, int Size)>(
                new BinaryTreeFormDagSuccessors<int>(form), new BinaryTreeFormVertices<int>(form), form.Root);
    }

    /// <summary>The graph tier over the tree form strategy.</summary>
    public readonly struct GraphTierOverTreeFormStrategy : IBinaryTreeRepresentationStrategy<GraphTierOverTreeFormStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(GraphTierOverTreeFormStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            Reduce.Graph<
                BinaryTreeFormTreeSuccessors<int>, BinaryTreeFormVertices<int>, int, FormChildren,
                DepthFirstReduceOrder<int>, HeightAndSizeReduceAlgebra<int>, (int Height, int Size)>(
                new BinaryTreeFormTreeSuccessors<int>(form), new BinaryTreeFormVertices<int>(form), form.Root);
    }

    /// <summary>The graph tier over the tree form with the dedicated tree's tracked guard strategy.</summary>
    public readonly struct GraphTierOverTreeFormTrackedGuardStrategy : IBinaryTreeRepresentationStrategy<GraphTierOverTreeFormTrackedGuardStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(GraphTierOverTreeFormTrackedGuardStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            Reduce.Graph<
                BinaryTreeFormTreeSuccessors<int>, int, FormChildren,
                DepthFirstReduceOrder<int>, HeightAndSizeReduceAlgebra<int>, (int Height, int Size),
                HashVertexSet<int>>(
                new BinaryTreeFormTreeSuccessors<int>(form), form.Root, HeightAndSizeReduceAlgebra<int>.Seed, new HashVertexSet<int>());
    }

    /// <summary>The graph tier over the dedicated tree strategy.</summary>
    public readonly struct GraphTierOverDedicatedTreeStrategy : IBinaryTreeRepresentationStrategy<GraphTierOverDedicatedTreeStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(GraphTierOverDedicatedTreeStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            Reduce.Graph<
                Dedicated, BinaryTreeNode<int>, DedicatedChildren,
                DepthFirstReduceOrder<BinaryTreeNode<int>>, HeightAndSizeReduceAlgebra<BinaryTreeNode<int>>, (int Height, int Size),
                HashVertexSet<BinaryTreeNode<int>>>(
                default, dedicated, HeightAndSizeReduceAlgebra<BinaryTreeNode<int>>.Seed, new HashVertexSet<BinaryTreeNode<int>>());
    }

    /// <summary>The DAG tier over the DAG form strategy.</summary>
    public readonly struct DagTierOverDagFormStrategy : IBinaryTreeRepresentationStrategy<DagTierOverDagFormStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(DagTierOverDagFormStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            DagFold.Fold<BinaryTreeFormDagSuccessors<int>, int, FormChildren, ZipFoldAlgebra<int, int, int, HeightAlgebra<int>, SizeAlgebra<int>>, (int Height, int Size)>(
                new BinaryTreeFormDagSuccessors<int>(form), form.Root, default);
    }

    /// <summary>The DAG tier over the tree form strategy.</summary>
    public readonly struct DagTierOverTreeFormStrategy : IBinaryTreeRepresentationStrategy<DagTierOverTreeFormStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(DagTierOverTreeFormStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            DagFold.Fold<BinaryTreeFormTreeSuccessors<int>, int, FormChildren, ZipFoldAlgebra<int, int, int, HeightAlgebra<int>, SizeAlgebra<int>>, (int Height, int Size)>(
                new BinaryTreeFormTreeSuccessors<int>(form), form.Root, default);
    }

    /// <summary>The DAG tier over the dedicated tree strategy.</summary>
    public readonly struct DagTierOverDedicatedTreeStrategy : IBinaryTreeRepresentationStrategy<DagTierOverDedicatedTreeStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(DagTierOverDedicatedTreeStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            DagFold.Fold<Dedicated, BinaryTreeNode<int>, DedicatedChildren, ZipFoldAlgebra<BinaryTreeNode<int>, int, int, HeightAlgebra<BinaryTreeNode<int>>, SizeAlgebra<BinaryTreeNode<int>>>, (int Height, int Size)>(
                default, dedicated, default);
    }

    /// <summary>The tree tier over the tree form strategy.</summary>
    public readonly struct TreeTierOverTreeFormStrategy : IBinaryTreeRepresentationStrategy<TreeTierOverTreeFormStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(TreeTierOverTreeFormStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            TreeMetrics.HeightAndSize<BinaryTreeFormTreeSuccessors<int>, int, FormChildren>(
                new BinaryTreeFormTreeSuccessors<int>(form), form.Root);
    }

    /// <summary>The tree tier over the dedicated tree strategy.</summary>
    public readonly struct TreeTierOverDedicatedTreeStrategy : IBinaryTreeRepresentationStrategy<TreeTierOverDedicatedTreeStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(TreeTierOverDedicatedTreeStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            TreeMetrics.HeightAndSize<Dedicated, BinaryTreeNode<int>, DedicatedChildren>(default, dedicated);
    }

    /// <summary>The binary tier over the form's slots strategy.</summary>
    public readonly struct BinaryTierOverFormSlotsStrategy : IBinaryTreeRepresentationStrategy<BinaryTierOverFormSlotsStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(BinaryTierOverFormSlotsStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            Reduce.Binary<
                BinaryTreeFormSlotsSource<int>, int, BinaryTreeFormSlots<int>, InOrderSlotReduceOrder<int, BinaryTreeFormSlots<int>>,
                HeightAndSizeReduceAlgebra<int>, (int Height, int Size)>(new BinaryTreeFormSlotsSource<int>(form), form.Root);
    }

    /// <summary>The binary tier over the dedicated tree's slots strategy.</summary>
    public readonly struct BinaryTierOverDedicatedSlotsStrategy : IBinaryTreeRepresentationStrategy<BinaryTierOverDedicatedSlotsStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Measure(BinaryTierOverDedicatedSlotsStrategy strategy, BinaryTreeForm<int> form, BinaryTreeNode<int> dedicated) =>
            Reduce.Binary<
                BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>,
                InOrderSlotReduceOrder<BinaryTreeNode<int>, BinaryTreeSlots<int>>,
                HeightAndSizeReduceAlgebra<BinaryTreeNode<int>>, (int Height, int Size)>(default, dedicated);
    }

    private readonly struct HeightAndSizeReduceAlgebra<TVertex> : IReduceAlgebra<TVertex, (int Height, int Size)>
    {
        public static (int Height, int Size) Seed => (0, 0);

        public static (int Height, int Size) Enter((int Height, int Size) state, TVertex node, int depth) =>
            (Math.Max(state.Height, depth + 1), state.Size + 1);
    }
}
