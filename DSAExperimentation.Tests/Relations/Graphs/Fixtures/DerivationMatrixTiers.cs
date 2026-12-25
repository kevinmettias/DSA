using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Fixtures;

// The algorithm tiers the derivation matrices cross with a binary tree's representations (program S), one entry
// per column: a guarded depth-first reduce (graph), DagFold's height and size (DAG), an unguarded depth-first
// reduce (tree) and the in-order slot reduce (binary). Each is constrained on its own tier only, so a row whose
// witness does not declare a tier cannot call that column. Vertices are read back as labels, so a row over
// linked nodes answers in the same terms as a row over indices.
internal static class DerivationMatrixTiers
{
    public static int[] PreOrder<TSuccessors, TVertex, TChildren>(TSuccessors successors, TVertex root, Func<TVertex, int> label)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex> =>
        [.. Reduce.Graph<TSuccessors, TVertex, TChildren, DepthFirstReduceOrder<TVertex>, EnteredListReduceAlgebra<TVertex>, List<TVertex>, HashVertexSet<TVertex>>(
            successors, root, [], new HashVertexSet<TVertex>()).Select(label)];

    public static (int Height, int Size) HeightAndSize<TSuccessors, TVertex, TChildren>(TSuccessors successors, TVertex root)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex> =>
        DagFold.Fold<TSuccessors, TVertex, TChildren, ZipFoldAlgebra<TVertex, int, int, HeightAlgebra<TVertex>, SizeAlgebra<TVertex>>, (int, int)>(
            successors, root, default);

    public static int[] PostOrder<TSuccessors, TVertex, TChildren>(TSuccessors successors, TVertex root, Func<TVertex, int> label)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex> =>
        [.. Reduce.Tree<TSuccessors, TVertex, TChildren, DepthFirstReduceOrder<TVertex>, ExitedListReduceAlgebra<TVertex>, List<TVertex>>(
            successors, root, []).Select(label)];

    public static int[] InOrder<TSource, TVertex, TSlots>(TSource source, TVertex root, Func<TVertex, int> label)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex> =>
        [.. Reduce.Binary<TSource, TVertex, TSlots, InOrderSlotReduceOrder<TVertex, TSlots>, EnteredListReduceAlgebra<TVertex>, List<TVertex>>(
            source, root, []).Select(label)];

    // Every column, for a row that states the binary tree contract, against the pre- and post-order its child
    // order gives; the height, size and in-order have no child order.
    public static void AssertEveryTier<TTree, TVertex, TChildren, TSlots>(
        TTree tree, TVertex root, Func<TVertex, int> label, int[] preOrder, int[] postOrder)
        where TTree : struct, IBinaryTree<TVertex, TChildren, TSlots>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSlots : struct, IBinaryChildSlots<TVertex>
    {
        Assert.Equal(preOrder, PreOrder<TTree, TVertex, TChildren>(tree, root, label));
        Assert.Equal(LoneChildBinaryTree.HeightAndSize, HeightAndSize<TTree, TVertex, TChildren>(tree, root));
        Assert.Equal(postOrder, PostOrder<TTree, TVertex, TChildren>(tree, root, label));
        Assert.Equal(LoneChildBinaryTree.InOrder, InOrder<TTree, TVertex, TSlots>(tree, root, label));
    }
}
