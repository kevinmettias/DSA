using DSAExperimentation.Relations.Graphs.Walking;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

// The binary tree's walk with one decision made and one open: the two slots are fixed, and TMoment says when a vertex is
// entered. InOrderSlotReduceOrder is this with EnteredBetween. Another order is another type argument and no other walk, and
// a new way to reach the slots serves all of them.
//
// The source must present a tree (see IBinaryOrderStrategy), so no visited set is kept.
/// <summary>Walks a binary tree by slot, the left subtree before the right one, and enters each vertex when it is told to.</summary>
/// <typeparam name="TVertex">A node of the tree.</typeparam>
/// <typeparam name="TSlots">One node's slot view.</typeparam>
/// <typeparam name="TMoment">When a vertex is entered.</typeparam>
public readonly struct SlotReduceOrder<TVertex, TSlots, TMoment> : IBinaryOrderStrategy<TVertex, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where TMoment : struct, IEntryMoment
{
    static TState IBinaryOrderStrategy<TVertex, TSlots>.Evaluate<TSource, TAlgebra, TState>(
        TVertex root, TState seed, TSource source) =>
        SlotsRecursion<TVertex, TSlots, TMoment>.Evaluate<TSource, UnguardedVisit<TVertex>, TAlgebra, TState>(
            root, seed, source, default);

    static TState IBinaryOrderStrategy<TVertex, TSlots>.EvaluateFrom<TSource, TAlgebra, TState>(
        IEnumerable<TVertex> roots, TState seed, TSource source) =>
        SlotsRecursion<TVertex, TSlots, TMoment>.EvaluateFrom<TSource, UnguardedVisit<TVertex>, TAlgebra, TState>(
            roots, seed, source, default);
}
