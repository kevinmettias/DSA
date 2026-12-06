using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// The one reverse witness: built once from a forward successor value and a dense universe, so every
// predecessor list is laid out by the vertices' own indices and answering a predecessor view is one
// array read. It is built rather than computed per call because reversing a relation needs every
// edge, and a walk would otherwise pay for the whole relation again at each vertex.
//
// The lists are made by the constructor and only read afterwards; copies share them for the same
// reason every view in Contracts/Ordering does - the witness is handed about by value and there is
// one relation, not one per copy.
/// <summary>The forward relation of a successor value, reversed by its vertices' own indices.</summary>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TSuccessors">The forward relation to reverse.</typeparam>
/// <typeparam name="TChildren">The view over one vertex's forward successors.</typeparam>
/// <typeparam name="TVertices">The dense universe whose indices lay the predecessor lists out.</typeparam>
public readonly struct ReversedSuccessors<TVertex, TSuccessors, TChildren, TVertices>
    : IPredecessors<TVertex, ListChildren<TVertex>>
    where TVertex : notnull
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
    where TVertices : struct, IDenseVertices<TVertex>
{
    private readonly TVertices _vertices;

    private readonly List<TVertex>[] _predecessors;

    /// <summary>Reverses a successor relation over its vertex universe.</summary>
    /// <param name="successors">The forward relation to reverse.</param>
    /// <param name="vertices">The universe whose indices the predecessor lists are laid out by.</param>
    public ReversedSuccessors(TSuccessors successors, TVertices vertices)
    {
        _vertices = vertices;
        _predecessors = new List<TVertex>[vertices.Count];

        for (var index = 0; index < _predecessors.Length; index++)
        {
            _predecessors[index] = [];
        }

        for (var index = 0; index < vertices.Count; index++)
        {
            var from = vertices.VertexAt(index);
            var children = successors.Successors(from);

            for (var child = 0; child < children.Count; child++)
            {
                var to = vertices.IndexOf(children.Get(child));

                if (to >= 0)
                {
                    _predecessors[to].Add(from);
                }
            }
        }
    }

    /// <inheritdoc/>
    public ListChildren<TVertex> Predecessors(TVertex vertex) => new(_predecessors[_vertices.IndexOf(vertex)]);
}
