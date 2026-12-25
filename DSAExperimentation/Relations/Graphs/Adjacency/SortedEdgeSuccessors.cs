using DSAExperimentation.DataStructures;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Relations.Graphs.Adjacency;

// Successors as a sorted edge list (program S; the problem-minimal arm of the unweighted representations): the edges
// themselves, sorted by source with each source's targets in edge order, and a vertex's run found by two binary searches
// over the sources - no offset per vertex, the edge list alone, O(log E) to find a run the compressed form finds in two
// reads.
/// <summary>Successors read off the edge list sorted by source, each run found by binary search.</summary>
/// <param name="sources">Each edge's source, ascending.</param>
/// <param name="targets">Each edge's target, aligned with its source.</param>
public readonly struct SortedEdgeSuccessors(int[] sources, int[] targets) : ISuccessors<int, OffsetChildren>
{
    /// <inheritdoc/>
    public OffsetChildren Successors(int vertex)
    {
        var first = FirstAtLeast(vertex);

        return new(targets, first, FirstAtLeast(vertex + 1) - first);
    }

    // The first edge whose source is at least the vertex, or the edge count.
    private int FirstAtLeast(int vertex)
    {
        var (low, high) = (0, sources.Length);

        while (low < high)
        {
            var middle = low + ((high - low) / AlgorithmConstants.HalvingFactor);

            if (sources[middle] < vertex)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }

    /// <summary>Sorts a directed edge list by source, keeping each source's targets in edge order.</summary>
    /// <param name="edges">Each edge's source and target.</param>
    /// <returns>The successors over the sorted edges.</returns>
    public static SortedEdgeSuccessors Of(IReadOnlyList<(int From, int To)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        var sorted = edges.OrderBy(edge => edge.From).ToArray();

        return new SortedEdgeSuccessors([.. sorted.Select(edge => edge.From)], [.. sorted.Select(edge => edge.To)]);
    }
}
