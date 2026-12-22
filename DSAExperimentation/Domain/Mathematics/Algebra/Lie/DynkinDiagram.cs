using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// The A_n Dynkin diagram as a graph over the existing ISuccessors contract: vertices 0..rank-1,
// consecutive vertices joined by a simple edge, no edge elsewhere. It reuses DataStructures/Graphs'
// ListChildren view rather than introducing a second graph type.
/// <summary>The path graph A_n as a Dynkin diagram over ISuccessors.</summary>
public sealed class DynkinDiagramA : ISuccessors<int, ListChildren<int>>
{
    private readonly int _rank;

    /// <summary>Builds the A_rank Dynkin diagram.</summary>
    /// <param name="rank">The diagram's rank, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rank"/> is below 1.</exception>
    public DynkinDiagramA(int rank)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rank, 1);
        _rank = rank;
    }

    /// <summary>The diagram's number of vertices.</summary>
    public int Rank => _rank;

    /// <inheritdoc/>
    public ListChildren<int> Successors(int vertex)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)vertex, (uint)_rank);
        var neighbors = new List<int>(2);

        if (vertex > 0)
        {
            neighbors.Add(vertex - 1);
        }

        if (vertex + 1 < _rank)
        {
            neighbors.Add(vertex + 1);
        }

        return new ListChildren<int>(neighbors);
    }
}
