using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Traversal.DepthFirst;
using DSAExperimentation.Relations.Joins.Earlier;

namespace DSAExperimentation.Relations.Joins.Stretches;

// Every vertex of a tree has one way down to it, and the ways of two vertices are the same up to where they part. A walk that
// goes back over each step it took stands on the way of one vertex after the other. A line is the tree in which none is parted.
/// <summary>The stretches on the ways down a tree.</summary>
public static class StretchesInTrees
{
    /// <summary>The sum over the stretches on every way down from the root, each counted once.</summary>
    /// <typeparam name="TNode">The vertex type; going into a vertex is a step.</typeparam>
    /// <typeparam name="TTopology">Finds the children of a vertex.</typeparam>
    /// <typeparam name="TChildren">The children of one vertex.</typeparam>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">What a stretch is worth.</typeparam>
    /// <typeparam name="TSemiring">Adds up stretches, and multiplies the parts of one.</typeparam>
    /// <typeparam name="TKeys">Says which stretches are looked for.</typeparam>
    /// <typeparam name="TWorth">Says what each is worth.</typeparam>
    /// <typeparam name="TEarlier">Keeps the earlier places.</typeparam>
    /// <param name="root">The root, or null for no tree.</param>
    /// <param name="sum">The sum, standing at the beginning of a way.</param>
    /// <returns>The sum.</returns>
    public static TValue Below<TNode, TTopology, TChildren, TKey, TValue, TSemiring, TKeys, TWorth, TEarlier>(
        TNode? root, StretchSum<TNode, TKey, TValue, TSemiring, TKeys, TWorth, TEarlier> sum)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TSemiring : struct, ISemiringOperations<TValue>
        where TKeys : struct, IStretchKeys<TNode, TKey>
        where TWorth : struct, IStretchWorth<TValue>
        where TEarlier : IEarlierPositions<TKey, TValue>
    {
        DepthFirstTraversal.Walk<TNode, TTopology, TChildren, ThereAndBack<TNode, TKey, TValue, TSemiring, TKeys, TWorth, TEarlier>>(
            root, new(sum, new()));

        return sum.Total;
    }

    private readonly struct ThereAndBack<TNode, TKey, TValue, TSemiring, TKeys, TWorth, TEarlier>(
        StretchSum<TNode, TKey, TValue, TSemiring, TKeys, TWorth, TEarlier> sum, Stack<StretchPlace<TKey, TValue>> way) : IDepthFirstHooks<TNode>
        where TSemiring : struct, ISemiringOperations<TValue>
        where TKeys : struct, IStretchKeys<TNode, TKey>
        where TWorth : struct, IStretchWorth<TValue>
        where TEarlier : IEarlierPositions<TKey, TValue>
    {
        public void Enter(TNode node, int depth) => way.Push(sum.Go(node));

        public void Exit(TNode node, int depth) => sum.GoBack(way.Pop());
    }
}
