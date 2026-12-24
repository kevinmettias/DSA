using DSAExperimentation.Domain.Mathematics.Algebra.Homology;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>
/// The simplicial set of a simplicial complex whose vertices are in order: its simplices are the sequences of vertices that
/// never go down and whose members make a face.
/// </summary>
public sealed class OrderedComplexSimplicialSet : ISimplicialSet
{
    private readonly int[][][] _simplices;
    private readonly Dictionary<string, int>[] _places;

    /// <summary>Lists the simplices up to a dimension.</summary>
    /// <param name="complex">The complex.</param>
    /// <param name="degree">The highest dimension, at least 0.</param>
    public OrderedComplexSimplicialSet(ISimplicialComplex complex, int degree)
    {
        ArgumentNullException.ThrowIfNull(complex);
        ArgumentOutOfRangeException.ThrowIfNegative(degree);
        Degree = degree;
        _simplices = new int[degree + 1][][];
        _simplices[0] = [.. complex.Faces.Where(face => face.Length == 1)];

        for (var dimension = 1; dimension <= degree; dimension++)
        {
            _simplices[dimension] =
            [
                .. from simplex in _simplices[dimension - 1]
                   from vertex in _simplices[0]
                   where vertex[0] >= simplex[^1] && complex.ContainsFace([.. simplex.Append(vertex[0]).Distinct()])
                   select (int[])[.. simplex, vertex[0]],
            ];
        }

        _places = [.. _simplices.Select(simplices => simplices.Index()
            .ToDictionary(entry => string.Join(",", entry.Item), entry => entry.Index, StringComparer.Ordinal))];
    }

    /// <inheritdoc/>
    public int Degree { get; }

    /// <inheritdoc/>
    public int Count(int degree) => _simplices[degree].Length;

    /// <inheritdoc/>
    public int Face(int degree, int simplex, int faceIndex)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degree, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((uint)faceIndex, (uint)degree, nameof(faceIndex));
        return Place(degree - 1, _simplices[degree][simplex].Where((_, place) => place != faceIndex));
    }

    /// <inheritdoc/>
    public int Degeneracy(int degree, int simplex, int degeneracyIndex)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(degree, Degree);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((uint)degeneracyIndex, (uint)degree, nameof(degeneracyIndex));
        return Place(degree + 1, _simplices[degree][simplex].SelectMany((vertex, place) => Enumerable.Repeat(vertex, place == degeneracyIndex ? 2 : 1)));
    }

    private int Place(int degree, IEnumerable<int> vertices) => _places[degree][string.Join(",", vertices)];
}
