using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

// The form's dense universe: node i is vertex i, so an index is the vertex's own identity (§21.9),
// which is the bijection IDenseVertices states. P2.3's universe overloads and DenseVertexSet then
// walk a derived form with an array visited set and no vertex map.
/// <summary>A <see cref="BinaryTreeForm{TValue}"/>'s nodes as a dense vertex universe.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
public readonly struct BinaryTreeFormVertices<TValue> : IDenseVertices<int>
{
    private readonly BinaryTreeForm<TValue> _form;

    /// <inheritdoc/>
    public int Count => _form.Count;

    /// <summary>Witnesses the nodes of a form.</summary>
    /// <param name="form">The form whose nodes are the universe.</param>
    public BinaryTreeFormVertices(BinaryTreeForm<TValue> form) => _form = form;

    /// <inheritdoc/>
    public int VertexAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _form.Count);

        return index;
    }

    /// <inheritdoc/>
    public int IndexOf(int vertex) => vertex;
}
