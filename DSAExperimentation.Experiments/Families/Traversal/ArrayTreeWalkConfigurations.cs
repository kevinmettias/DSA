using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Experiments.Families.Traversal;

// The array tree-walk strategies (program S; phase 5): one fold over a balanced tree entered once through the class
// nodes ParentArrayTree.Build makes and once through a parent array's own ids with the array-and-index witness. The
// experiment has no generic contract suite of its own; its harness tests hold the arms to one another, so both
// configurations are admitted to the benchmark alone.
/// <summary>The array tree-walk family's configurations and their fold entry points.</summary>
[Family(typeof(ArrayTreeWalkConfigurations.IArrayTreeWalk<>), Benchmark = "ArrayTreeWalkBenchmarks")]
public static class ArrayTreeWalkConfigurations
{
    private const string NoLawSuite = "the array tree-walk experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A tree-walk strategy evaluated over a balanced tree.</summary>
    /// <typeparam name="TSelf">The walk type itself.</typeparam>
    public interface IArrayTreeWalk<TSelf>
        where TSelf : struct, IArrayTreeWalk<TSelf>
    {
        /// <summary>Counts the tree's nodes through this walk.</summary>
        /// <param name="walk">The walk value.</param>
        /// <param name="root">The class-node root.</param>
        /// <param name="successors">The parent-array witness over the same tree.</param>
        /// <returns>The tree's node count.</returns>
        static abstract int Count(TSelf walk, RootedTreeNode root, ParentArraySuccessors successors);
    }

    /// <summary>The class-node walk.</summary>
    /// <returns>The walk value.</returns>
    [Configuration("ClassNodes", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static ClassNodeWalkStrategy ClassNodes() => default;

    /// <summary>The array-and-index walk.</summary>
    /// <returns>The walk value.</returns>
    [Configuration("ArrayIndices", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ArrayIndexWalkStrategy ArrayIndices() => default;

    /// <summary>The class-node walk strategy.</summary>
    public readonly struct ClassNodeWalkStrategy : IArrayTreeWalk<ClassNodeWalkStrategy>
    {
        /// <inheritdoc/>
        public static int Count(ClassNodeWalkStrategy walk, RootedTreeNode root, ParentArraySuccessors successors) =>
            TreeFold.Fold<
                RootedTreeNode, RootedTreeTopology, ListChildren<RootedTreeNode>,
                CountNodes<RootedTreeNode>, int>(root);
    }

    /// <summary>The array-and-index walk strategy.</summary>
    public readonly struct ArrayIndexWalkStrategy : IArrayTreeWalk<ArrayIndexWalkStrategy>
    {
        /// <inheritdoc/>
        public static int Count(ArrayIndexWalkStrategy walk, RootedTreeNode root, ParentArraySuccessors successors) =>
            TreeFold.Fold<ParentArraySuccessors, int, OffsetChildren, CountNodes<int>, int>(
                successors, 0, default);
    }

    private readonly struct CountNodes<TNode> : IFoldAlgebra<TNode, int>
    {
        public int Empty => 0;

        public int Combine(TNode node, ReadOnlySpan<int> children)
        {
            var count = 1;

            foreach (var child in children)
            {
                count += child;
            }

            return count;
        }
    }
}
