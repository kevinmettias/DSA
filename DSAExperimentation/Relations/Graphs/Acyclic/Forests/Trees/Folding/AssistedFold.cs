using System.Runtime.CompilerServices;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;

// Three ways to a result that needs another fold's results, each worked out of the one before.
//
//   Afresh     says what is meant: at every vertex the help is folded from the bottom, for it and for each child. A vertex is
//              folded once for each vertex above it, so a line of n vertices takes about n² steps.
//   InPairs    hands the help up beside the result. A child's help has been worked out already when its parent asks, and it
//              follows from the vertex alone, so it need not be worked out again. n steps.
//   KeptAside  is for a total. Nothing looks into a total on its way up, it is only combined, so it need not travel: one
//              variable beside the walk takes the shares as the vertices are finished. The walk carries the helps alone.
//              It asks that combining be associative, since the shares are combined one after another and no longer subtree by
//              subtree. The order is the same, so they need not commute.
//
// The second is the pair that a functional program returns, and the third is the `ref best` of an interview. The first is the
// answer people write before either, and it is what the other two are held to.
//
// All three are for trees. In a graph where vertices are shared a vertex is met once for each way to it, and a total can mean
// each vertex once or each way once. That is a question to answer before gathering anything.
/// <summary>A fold over a tree that needs the results of another fold, computed in three ways.</summary>
public static class AssistedFold
{
    /// <summary>Works out the help from the bottom at every vertex, which is the definition.</summary>
    /// <typeparam name="TSuccessors">The tree's adjacency.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The children of one vertex.</typeparam>
    /// <typeparam name="THelp">The result of the fold that helps.</typeparam>
    /// <typeparam name="TResult">The result type.</typeparam>
    /// <typeparam name="THelper">The fold that helps.</typeparam>
    /// <typeparam name="TAssisted">The fold that is helped.</typeparam>
    /// <param name="successors">The tree's adjacency.</param>
    /// <param name="root">The root, which is always visited.</param>
    /// <param name="helper">The fold that helps.</param>
    /// <param name="assisted">The fold that is helped.</param>
    /// <returns>Both results at the root.</returns>
    public static (THelp Help, TResult Result) Afresh<TSuccessors, TVertex, TChildren, THelp, TResult, THelper, TAssisted>(
        TSuccessors successors, TVertex root, THelper helper, TAssisted assisted)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where THelper : struct, IFoldAlgebra<TVertex, THelp>
        where TAssisted : struct, IAssistedFoldAlgebra<TVertex, THelp, TResult> =>
        (TreeFold.Fold<TSuccessors, TVertex, TChildren, THelper, THelp>(successors, root, helper),
            TreeFold.Fold<TSuccessors, TVertex, TChildren, HelpedAfresh<TSuccessors, TVertex, TChildren, THelp, TResult, THelper, TAssisted>, TResult>(
                successors, root, new(successors, helper, assisted)));

    /// <summary>Works out both results in one walk that returns them together.</summary>
    /// <typeparam name="TSuccessors">The tree's adjacency.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The children of one vertex.</typeparam>
    /// <typeparam name="THelp">The result of the fold that helps.</typeparam>
    /// <typeparam name="TResult">The result type.</typeparam>
    /// <typeparam name="THelper">The fold that helps.</typeparam>
    /// <typeparam name="TAssisted">The fold that is helped.</typeparam>
    /// <param name="successors">The tree's adjacency.</param>
    /// <param name="root">The root, which is always visited.</param>
    /// <param name="helper">The fold that helps.</param>
    /// <param name="assisted">The fold that is helped.</param>
    /// <returns>Both results at the root.</returns>
    public static (THelp Help, TResult Result) InPairs<TSuccessors, TVertex, TChildren, THelp, TResult, THelper, TAssisted>(
        TSuccessors successors, TVertex root, THelper helper, TAssisted assisted)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where THelper : struct, IFoldAlgebra<TVertex, THelp>
        where TAssisted : struct, IAssistedFoldAlgebra<TVertex, THelp, TResult> =>
        TreeFold.Fold<
            TSuccessors, TVertex, TChildren,
            AssistedFoldAlgebra<TVertex, THelp, TResult, THelper, TAssisted>, (THelp Help, TResult Result)>(
            successors, root, new(helper, assisted));

    /// <summary>Works out the helping fold in one walk, and combines the vertices' shares in a variable beside it.</summary>
    /// <typeparam name="TSuccessors">The tree's adjacency.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The children of one vertex.</typeparam>
    /// <typeparam name="THelp">The result of the fold that helps.</typeparam>
    /// <typeparam name="TTotal">The type of a share and of the total.</typeparam>
    /// <typeparam name="THelper">The fold that helps.</typeparam>
    /// <typeparam name="TShare">What each vertex adds.</typeparam>
    /// <typeparam name="TMonoid">Combines two totals.</typeparam>
    /// <param name="successors">The tree's adjacency.</param>
    /// <param name="root">The root, which is always visited.</param>
    /// <param name="helper">The fold that helps.</param>
    /// <param name="share">What each vertex adds.</param>
    /// <returns>The helping fold's result at the root, and the total over all vertices.</returns>
    public static (THelp Help, TTotal Total) KeptAside<TSuccessors, TVertex, TChildren, THelp, TTotal, THelper, TShare, TMonoid>(
        TSuccessors successors, TVertex root, THelper helper, TShare share)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where THelper : struct, IFoldAlgebra<TVertex, THelp>
        where TShare : struct, IVertexShare<TVertex, THelp, TTotal>
        where TMonoid : struct, IMonoid<TTotal>
    {
        // The recursion finishes the children in order and then the vertex. A walk that finished them in another order would
        // give a monoid that does not commute another total, so the way of evaluating is not the caller's to choose here.
        var total = new StrongBox<TTotal>(TMonoid.Identity);
        var help = TreeFold.Fold<TSuccessors, TVertex, TChildren, SharesAside<TVertex, THelp, TTotal, THelper, TShare, TMonoid>, THelp>(
            successors, root, new(helper, share, total));

        return (help, total.Value!);
    }

    /// <summary>Works out both results in one walk over a tree of nodes, which may be empty.</summary>
    /// <typeparam name="TNode">The node type.</typeparam>
    /// <typeparam name="TTopology">How a node's children are read.</typeparam>
    /// <typeparam name="TChildren">The children of one node.</typeparam>
    /// <typeparam name="THelp">The result of the fold that helps.</typeparam>
    /// <typeparam name="TResult">The result type.</typeparam>
    /// <typeparam name="THelper">The fold that helps.</typeparam>
    /// <typeparam name="TAssisted">The fold that is helped.</typeparam>
    /// <param name="root">The root, or null for no tree.</param>
    /// <param name="helper">The fold that helps.</param>
    /// <param name="assisted">The fold that is helped.</param>
    /// <returns>Both results at the root, or both folds' results for nothing.</returns>
    public static (THelp Help, TResult Result) InPairs<TNode, TTopology, TChildren, THelp, TResult, THelper, TAssisted>(
        TNode? root, THelper helper, TAssisted assisted)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where THelper : struct, IFoldAlgebra<TNode, THelp>
        where TAssisted : struct, IAssistedFoldAlgebra<TNode, THelp, TResult> =>
        root is null
            ? (helper.Empty, assisted.Empty)
            : InPairs<StaticTreeSuccessors<TTopology, TNode, TChildren>, TNode, TChildren, THelp, TResult, THelper, TAssisted>(
                default, root, helper, assisted);

    /// <summary>Works out the helping fold in one walk over a tree of nodes, which may be empty, and combines the shares beside it.</summary>
    /// <typeparam name="TNode">The node type.</typeparam>
    /// <typeparam name="TTopology">How a node's children are read.</typeparam>
    /// <typeparam name="TChildren">The children of one node.</typeparam>
    /// <typeparam name="THelp">The result of the fold that helps.</typeparam>
    /// <typeparam name="TTotal">The type of a share and of the total.</typeparam>
    /// <typeparam name="THelper">The fold that helps.</typeparam>
    /// <typeparam name="TShare">What each node adds.</typeparam>
    /// <typeparam name="TMonoid">Combines two totals.</typeparam>
    /// <param name="root">The root, or null for no tree.</param>
    /// <param name="helper">The fold that helps.</param>
    /// <param name="share">What each node adds.</param>
    /// <returns>The helping fold's result at the root and the total over all nodes, or their values for nothing.</returns>
    public static (THelp Help, TTotal Total) KeptAside<TNode, TTopology, TChildren, THelp, TTotal, THelper, TShare, TMonoid>(
        TNode? root, THelper helper, TShare share)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where THelper : struct, IFoldAlgebra<TNode, THelp>
        where TShare : struct, IVertexShare<TNode, THelp, TTotal>
        where TMonoid : struct, IMonoid<TTotal> =>
        root is null
            ? (helper.Empty, TMonoid.Identity)
            : KeptAside<StaticTreeSuccessors<TTopology, TNode, TChildren>, TNode, TChildren, THelp, TTotal, THelper, TShare, TMonoid>(
                default, root, helper, share);

    private struct HelpedAfresh<TSuccessors, TVertex, TChildren, THelp, TResult, THelper, TAssisted>(
        TSuccessors successors, THelper helper, TAssisted assisted) : IFoldAlgebra<TVertex, TResult>
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where THelper : struct, IFoldAlgebra<TVertex, THelp>
        where TAssisted : struct, IAssistedFoldAlgebra<TVertex, THelp, TResult>
    {
        private TAssisted _assisted = assisted;

        public TResult Empty => _assisted.Empty;

        public TResult Combine(TVertex node, ReadOnlySpan<TResult> children)
        {
            var below = successors.Successors(node);
            var childHelps = new THelp[below.Count];

            for (var place = 0; place < childHelps.Length; place++)
            {
                childHelps[place] = HelpAt(below.Get(place));
            }

            return _assisted.Combine(node, HelpAt(node), childHelps, children);
        }

        private readonly THelp HelpAt(TVertex vertex) =>
            TreeFold.Fold<TSuccessors, TVertex, TChildren, THelper, THelp>(successors, vertex, helper);
    }

    private struct SharesAside<TVertex, THelp, TTotal, THelper, TShare, TMonoid>(THelper helper, TShare share, StrongBox<TTotal> total)
        : IFoldAlgebra<TVertex, THelp>
        where THelper : struct, IFoldAlgebra<TVertex, THelp>
        where TShare : struct, IVertexShare<TVertex, THelp, TTotal>
        where TMonoid : struct, IMonoid<TTotal>
    {
        private THelper _helper = helper;
        private TShare _share = share;

        public THelp Empty => _helper.Empty;

        public THelp Combine(TVertex node, ReadOnlySpan<THelp> children)
        {
            var help = _helper.Combine(node, children);
            total.Value = TMonoid.Combine(total.Value!, _share.Of(node, help, children));

            return help;
        }
    }
}
