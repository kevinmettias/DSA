using System.Runtime.CompilerServices;

namespace DSAExperimentation.DataStructures.Graphs.Properties;

// Reference identity as a vertex identity witness: two vertices are the same only when they are the same
// object, whatever their type's Equals says. Over a tree whose nodes are records - the quad tree - it makes
// each node a vertex of its own, so a graph-tier walk enters every node, as the tree tier does.
//
// It is node identity, not occurrence identity: a node object reached along two paths - a subtree shared
// by reference, as a compressed quad tree would share equal quadrants - is still one vertex. Telling those
// occurrences apart needs a vertex that carries its position, which no consumer needs yet (the ledger's
// identity item, option (c)).
/// <summary>Vertices are the same only when they are the same object.</summary>
/// <typeparam name="TVertex">The vertex type, a reference type.</typeparam>
public readonly struct ReferenceIdentity<TVertex> : IVertexIdentity<TVertex>
    where TVertex : class
{
    /// <inheritdoc/>
    public static bool Same(TVertex left, TVertex right) => ReferenceEquals(left, right);

    /// <inheritdoc/>
    public static int HashOf(TVertex vertex) => RuntimeHelpers.GetHashCode(vertex);
}
