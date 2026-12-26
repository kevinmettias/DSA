using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

// A tree says that each vertex comes after its parent. Shuffle all n vertices: a vertex comes first among those of its own
// subtree in one case out of as many as the subtree has vertices, and whether it does says nothing about any other vertex. So
// of the n! orders the share that keeps to the tree is one over the product of the sizes of all subtrees. (For shapes of
// partitions the same formula goes by the name of hook lengths.)
//
// The usual way interleaves the orders of the children at every vertex, which takes a binomial or a table of factorials. Here
// a vertex adds its size to one product, and there is one division at the end. That division is why the tree has to have fewer
// vertices than the modulus: from there on the sizes could multiply to zero.
/// <summary>The orders in which the vertices of a tree can be taken, each after its parent.</summary>
public static class LinearExtensions
{
    /// <summary>Counts the orders that keep to a tree, modulo a prime.</summary>
    /// <typeparam name="TSuccessors">The tree's adjacency.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The children of one vertex.</typeparam>
    /// <typeparam name="TModulus">The prime.</typeparam>
    /// <param name="successors">The tree's adjacency.</param>
    /// <param name="root">The root, which is always visited.</param>
    /// <returns>The number of orders, modulo the prime.</returns>
    /// <exception cref="ArgumentException">The tree has as many vertices as the prime, or more.</exception>
    public static long CountModulo<TSuccessors, TVertex, TChildren, TModulus>(TSuccessors successors, TVertex root)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TModulus : struct, IPrimeModulus
    {
        var (size, sizes) = AssistedFold.KeptAside<
            TSuccessors, TVertex, TChildren, int, long,
            SizeAlgebra<TVertex>, OwnSize<TVertex>, MultiplicativeCommutativeMonoid<PrimeField<TModulus>, long>>(
            successors, root, default, default);

        if (size >= TModulus.Value)
        {
            throw new ArgumentException("The tree must have fewer vertices than the modulus.", nameof(root));
        }

        var orders = ModularInverse.ByFermat<TModulus>(sizes);

        for (var taken = 2; taken <= size; taken++)
        {
            orders = orders * taken % TModulus.Value;
        }

        return orders;
    }

    /// <summary>Counts the orders that keep to a tree of nodes, which may be empty, modulo a prime.</summary>
    /// <typeparam name="TNode">The node type.</typeparam>
    /// <typeparam name="TTopology">How a node's children are read.</typeparam>
    /// <typeparam name="TChildren">The children of one node.</typeparam>
    /// <typeparam name="TModulus">The prime.</typeparam>
    /// <param name="root">The root, or null for no tree, which has one order: the empty one.</param>
    /// <returns>The number of orders, modulo the prime.</returns>
    public static long CountModulo<TNode, TTopology, TChildren, TModulus>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TModulus : struct, IPrimeModulus =>
        root is null
            ? 1 % TModulus.Value
            : CountModulo<StaticTreeSuccessors<TTopology, TNode, TChildren>, TNode, TChildren, TModulus>(default, root);

    private readonly struct OwnSize<TVertex> : IVertexShare<TVertex, int, long>
    {
        public long Of(TVertex vertex, int help, ReadOnlySpan<int> childHelps) => help;
    }
}
