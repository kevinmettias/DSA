using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;

// The binary slot fold built from the tree fold. The slots of a binary tree are themselves a tree: a slot that holds a
// vertex has that vertex's two slots below it, and an empty slot has none. Folding that tree gives an algebra a left
// and a right result at every vertex, empty ones included, which is what BinarySlotFold promises and what a fold over
// the vertices, whose lone child might be either, cannot give.
//
// It takes TreeFold's evaluation strategies with it. BinarySlotFold recurses, so a tree as deep as a list overflows
// the call stack; here IterativeFoldEvaluation folds one. BinarySlotFold is the faster on ordinary trees, since it
// passes two results as arguments where this one puts them on a stack and folds every empty slot as a vertex.
/// <summary>Folds a binary tree through its slots, as a tree fold over the slots themselves.</summary>
public static class SlotTreeFold
{
    /// <summary>Folds the tree below a root, by recursion.</summary>
    /// <typeparam name="TSource">How a vertex's slots are found.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TSlots">The slots of one vertex.</typeparam>
    /// <typeparam name="TAlgebra">How a vertex's result follows from its two slots' results.</typeparam>
    /// <typeparam name="TResult">The result type.</typeparam>
    /// <param name="source">The slots.</param>
    /// <param name="root">The root; what is below it must be a tree.</param>
    /// <returns>The root's result.</returns>
    public static TResult Fold<TSource, TVertex, TSlots, TAlgebra, TResult>(TSource source, TVertex root)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TAlgebra : struct, IBinarySlotFoldAlgebra<TVertex, TResult>
        => Evaluate<RecursiveFoldEvaluation<Slot<TVertex>>, TSource, TVertex, TSlots, TAlgebra, TResult>(source, root);

    /// <summary>Folds the tree below a root with no recursion, so that its depth is limited by memory alone.</summary>
    /// <typeparam name="TSource">How a vertex's slots are found.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TSlots">The slots of one vertex.</typeparam>
    /// <typeparam name="TAlgebra">How a vertex's result follows from its two slots' results.</typeparam>
    /// <typeparam name="TResult">The result type.</typeparam>
    /// <param name="source">The slots.</param>
    /// <param name="root">The root; what is below it must be a tree.</param>
    /// <returns>The root's result.</returns>
    public static TResult FoldIteratively<TSource, TVertex, TSlots, TAlgebra, TResult>(TSource source, TVertex root)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TAlgebra : struct, IBinarySlotFoldAlgebra<TVertex, TResult>
        => Evaluate<IterativeFoldEvaluation<Slot<TVertex>>, TSource, TVertex, TSlots, TAlgebra, TResult>(source, root);

    private static TResult Evaluate<TStrategy, TSource, TVertex, TSlots, TAlgebra, TResult>(TSource source, TVertex root)
        where TStrategy : struct, IFoldEvaluationStrategy<Slot<TVertex>>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TAlgebra : struct, IBinarySlotFoldAlgebra<TVertex, TResult>
        => TreeFold.Fold<
            SlotsBelow<TSource, TVertex, TSlots>, Slot<TVertex>, TwoSlots<TVertex, TSlots>, TStrategy,
            SlotAlgebra<TVertex, TAlgebra, TResult>, TResult>(new(source), new(true, root), default);

    // One position of the tree: the vertex in it, or nothing.
    private readonly record struct Slot<TVertex>(bool IsFull, TVertex? Vertex);

    private readonly struct SlotsBelow<TSource, TVertex, TSlots>(TSource source)
        : ITreeSuccessors<Slot<TVertex>, TwoSlots<TVertex, TSlots>>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
    {
        public TwoSlots<TVertex, TSlots> Successors(Slot<TVertex> slot) =>
            slot.IsFull ? new(true, source.SlotsOf(slot.Vertex!)) : default;
    }

    private readonly struct TwoSlots<TVertex, TSlots>(bool isFull, TSlots slots) : IChildren<Slot<TVertex>>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
    {
        public int Count => isFull ? 2 : 0;

        public Slot<TVertex> Get(int index) => slots.HasChildIn(index) ? new(true, slots.ChildIn(index)) : default;
    }

    private readonly struct SlotAlgebra<TVertex, TAlgebra, TResult> : IFoldAlgebra<Slot<TVertex>, TResult>
        where TVertex : notnull
        where TAlgebra : struct, IBinarySlotFoldAlgebra<TVertex, TResult>
    {
        public TResult Empty => TAlgebra.Empty;

        public TResult Combine(Slot<TVertex> slot, ReadOnlySpan<TResult> children) =>
            slot.IsFull
                ? TAlgebra.Combine(slot.Vertex!, children[BinaryChildSlot.Left], children[BinaryChildSlot.Right])
                : TAlgebra.Empty;
    }
}
