using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

namespace DSAExperimentation.Relations.Graphs.Reducing;

// The binary tier (P3.2): an order read by slot, so a child's position survives - what the tree tier's
// compacted children cannot express. It takes the source of each vertex's slot view, the value
// SlotTreeSuccessors holds, and no guard: the source promises access only, so acyclicity and unique
// ancestry are the caller's trusted tree precondition. A cyclic graph satisfying the slot interface
// overflows the recursive walk. Pre-order and post-order are the tree tier's depth-first order over
// SlotTreeSuccessors, so they need no entry point here.
public static partial class Reduce
{
    /// <summary>Reduces a binary tree by slot, in the given binary order, from a caller-supplied state.</summary>
    /// <param name="source">Makes each node's slot view; what it presents must be a tree.</param>
    /// <param name="root">The root, which is always visited.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after every node has been visited.</returns>
    public static TState Binary<TSource, TVertex, TSlots, TOrderStrategy, TAlgebra, TState>(
        TSource source, TVertex root, TState seed)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TOrderStrategy : struct, IBinaryOrderStrategy<TVertex, TSlots>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => TOrderStrategy.Evaluate<TSource, TAlgebra, TState>(root, seed, source);

    /// <summary>Reduces a binary tree by slot, in the given binary order, from the algebra's seed.</summary>
    /// <param name="source">Makes each node's slot view; what it presents must be a tree.</param>
    /// <param name="root">The root, which is always visited.</param>
    /// <returns>The state after every node has been visited.</returns>
    public static TState Binary<TSource, TVertex, TSlots, TOrderStrategy, TAlgebra, TState>(
        TSource source, TVertex root)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TOrderStrategy : struct, IBinaryOrderStrategy<TVertex, TSlots>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => Binary<TSource, TVertex, TSlots, TOrderStrategy, TAlgebra, TState>(source, root, TAlgebra.Seed);

    /// <summary>Reduces several binary trees by slot, each in turn, in the given binary order, from a caller-supplied state.</summary>
    /// <param name="source">Makes each node's slot view; what it presents must be a forest whose trees share no node.</param>
    /// <param name="roots">The trees' roots, each entered at depth 0.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after every node has been visited; <paramref name="seed"/> when there are no roots.</returns>
    public static TState BinaryFromAll<TSource, TVertex, TSlots, TOrderStrategy, TAlgebra, TState>(
        TSource source, IEnumerable<TVertex> roots, TState seed)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TOrderStrategy : struct, IBinaryOrderStrategy<TVertex, TSlots>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => TOrderStrategy.EvaluateFrom<TSource, TAlgebra, TState>(roots, seed, source);

    /// <summary>Reduces several binary trees by slot, each in turn, in the given binary order, from the algebra's seed.</summary>
    /// <param name="source">Makes each node's slot view; what it presents must be a forest whose trees share no node.</param>
    /// <param name="roots">The trees' roots, each entered at depth 0.</param>
    /// <returns>The state after every node has been visited; the algebra's seed when there are no roots.</returns>
    public static TState BinaryFromAll<TSource, TVertex, TSlots, TOrderStrategy, TAlgebra, TState>(
        TSource source, IEnumerable<TVertex> roots)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TOrderStrategy : struct, IBinaryOrderStrategy<TVertex, TSlots>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => BinaryFromAll<TSource, TVertex, TSlots, TOrderStrategy, TAlgebra, TState>(source, roots, TAlgebra.Seed);
}
