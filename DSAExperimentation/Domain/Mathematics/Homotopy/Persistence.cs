using DSAExperimentation.Domain.Mathematics.Algebra.Homology;

namespace DSAExperimentation.Domain.Mathematics.Homotopy;

/// <summary>A finite chain complex with a real filtration value on each cell.</summary>
public interface IFilteredChainComplex
{
    /// <summary>The number of cells.</summary>
    int CellCount { get; }

    /// <summary>The dimension of a cell.</summary>
    /// <param name="cell">The cell index.</param>
    /// <returns>The cell dimension.</returns>
    int Dimension(int cell);

    /// <summary>The filtration value at which a cell enters.</summary>
    /// <param name="cell">The cell index.</param>
    /// <returns>The filtration value.</returns>
    double Filtration(int cell);

    /// <summary>The boundary terms of a cell as (face index, coefficient) pairs.</summary>
    /// <param name="cell">The cell index.</param>
    /// <returns>The boundary terms.</returns>
    IReadOnlyList<(int Cell, int Coefficient)> BoundaryOf(int cell);
}

/// <summary>A filtration interval [Birth, Death) with Death null for an essential class.</summary>
/// <param name="Dimension">The homology degree.</param>
/// <param name="Birth">The birth filtration value.</param>
/// <param name="Death">The death filtration value, or null when essential.</param>
public sealed record PersistenceInterval(int Dimension, double Birth, double? Death);

/// <summary>A mutable finite filtered chain complex builder.</summary>
public sealed class FilteredComplex : IFilteredChainComplex
{
    private readonly List<CellData> _cells = [];

    /// <summary>Adds a cell and returns its index.</summary>
    /// <param name="dimension">The cell dimension.</param>
    /// <param name="filtration">The filtration value.</param>
    /// <param name="boundary">The boundary terms as (face index, coefficient).</param>
    /// <returns>The new cell index.</returns>
    public int AddCell(int dimension, double filtration, params (int Cell, int Coefficient)[] boundary)
    {
        ArgumentNullException.ThrowIfNull(boundary);
        var index = _cells.Count;
        _cells.Add(new CellData(dimension, filtration, boundary));
        return index;
    }

    /// <inheritdoc/>
    public int CellCount => _cells.Count;

    /// <inheritdoc/>
    public int Dimension(int cell) => _cells[cell].Dimension;

    /// <inheritdoc/>
    public double Filtration(int cell) => _cells[cell].Filtration;

    /// <inheritdoc/>
    public IReadOnlyList<(int Cell, int Coefficient)> BoundaryOf(int cell) => _cells[cell].Boundary;

    private sealed record CellData(
        int Dimension,
        double Filtration,
        IReadOnlyList<(int Cell, int Coefficient)> Boundary);
}

/// <summary>Discrete Morse matching and critical-cell reduction over U41's finite simplicial complex.</summary>
public static class DiscreteMorse
{
    /// <summary>Builds a greedy matching between incident faces of adjacent dimensions.</summary>
    /// <param name="complex">The finite simplicial complex.</param>
    /// <returns>A map from matched lower-dimension face indices to upper-dimension face indices.</returns>
    public static IReadOnlyDictionary<int, int> GreedyMatching(ISimplicialComplex complex)
    {
        ArgumentNullException.ThrowIfNull(complex);
        var matched = new Dictionary<int, int>();
        var used = new HashSet<int>();

        foreach (var upper in Enumerable.Range(0, complex.Faces.Count)
                     .OrderByDescending(index => complex.Faces[index].Length)
                     .ThenBy(index => index))
        {
            if (used.Contains(upper) || complex.Faces[upper].Length < 2)
            {
                continue;
            }

            var upperVertices = complex.Faces[upper].ToHashSet();

            for (var lower = 0; lower < complex.Faces.Count; lower++)
            {
                if (used.Contains(lower)
                    || complex.Faces[lower].Length != complex.Faces[upper].Length - 1)
                {
                    continue;
                }

                if (complex.Faces[lower].All(upperVertices.Contains))
                {
                    matched[lower] = upper;
                    used.Add(lower);
                    used.Add(upper);
                    break;
                }
            }
        }

        return matched;
    }

    /// <summary>The cell indices left critical by a matching (neither matched below nor above).</summary>
    /// <param name="complex">The finite simplicial complex.</param>
    /// <param name="matching">The lower-to-upper matching.</param>
    /// <returns>The critical face indices.</returns>
    public static IReadOnlyList<int> CriticalCells(
        ISimplicialComplex complex,
        IReadOnlyDictionary<int, int> matching)
    {
        ArgumentNullException.ThrowIfNull(complex);
        ArgumentNullException.ThrowIfNull(matching);
        var matched = new HashSet<int>();

        foreach (var pair in matching)
        {
            matched.Add(pair.Key);
            matched.Add(pair.Value);
        }

        return [.. Enumerable.Range(0, complex.Faces.Count).Where(index => !matched.Contains(index))];
    }

    /// <summary>Says whether the matching admits no directed gradient cycle.</summary>
    /// <param name="complex">The finite simplicial complex.</param>
    /// <param name="matching">The lower-to-upper matching.</param>
    /// <returns>True when the directed gradient graph is acyclic.</returns>
    public static bool IsAcyclic(ISimplicialComplex complex, IReadOnlyDictionary<int, int> matching)
    {
        ArgumentNullException.ThrowIfNull(complex);
        ArgumentNullException.ThrowIfNull(matching);
        var adjacency = new List<int>[complex.Faces.Count];

        for (var index = 0; index < adjacency.Length; index++)
        {
            adjacency[index] = [];
        }

        foreach (var (lower, upper) in matching)
        {
            adjacency[lower].Add(upper);
        }

        for (var upper = 0; upper < complex.Faces.Count; upper++)
        {
            var upperVertices = complex.Faces[upper].ToHashSet();

            for (var lower = 0; lower < complex.Faces.Count; lower++)
            {
                if (complex.Faces[lower].Length != complex.Faces[upper].Length - 1)
                {
                    continue;
                }

                if (!matching.TryGetValue(lower, out var matchedUpper) || matchedUpper != upper)
                {
                    if (complex.Faces[lower].All(upperVertices.Contains))
                    {
                        adjacency[upper].Add(lower);
                    }
                }
            }
        }

        var state = new int[adjacency.Length];

        for (var start = 0; start < adjacency.Length; start++)
        {
            if (state[start] == 0 && HasCycle(start, adjacency, state))
            {
                return false;
            }
        }

        return true;
    }

    private static bool HasCycle(int node, List<int>[] adjacency, int[] state)
    {
        state[node] = 1;

        foreach (var next in adjacency[node])
        {
            if (state[next] == 1)
            {
                return true;
            }

            if (state[next] == 0 && HasCycle(next, adjacency, state))
            {
                return true;
            }
        }

        state[node] = 2;
        return false;
    }
}
