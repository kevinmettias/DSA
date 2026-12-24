using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// The diagram draws a Cartan matrix: a node for each simple root, and between two of them a_ij·a_ji lines, that is none at
// right angles, one at 120 degrees, two at 135 and three at 150. It is a graph over the existing ISuccessors contract.
/// <summary>The Dynkin diagram of a Cartan matrix, as a graph.</summary>
/// <param name="cartan">The Cartan matrix.</param>
public sealed class DynkinDiagram(CartanMatrix cartan) : ISuccessors<int, ListChildren<int>>
{
    /// <summary>The number of nodes.</summary>
    public int Rank => cartan.Rank;

    /// <summary>How many lines join two nodes.</summary>
    /// <param name="first">One node.</param>
    /// <param name="second">Another node.</param>
    /// <returns>0, 1, 2 or 3. Of two nodes joined by more than one line, the one with the greater squared length is the long root.</returns>
    public int Bonds(int first, int second) => first == second ? 0 : cartan[first, second] * cartan[second, first];

    /// <inheritdoc/>
    public ListChildren<int> Successors(int vertex)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)vertex, (uint)Rank);
        return new ListChildren<int>([.. Enumerable.Range(0, Rank).Where(other => Bonds(vertex, other) > 0)]);
    }
}
