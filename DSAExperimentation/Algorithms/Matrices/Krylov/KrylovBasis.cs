using DSAExperimentation.Algorithms.Matrices.Maps;
using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Algorithms.Matrices.Krylov;

// Arnoldi's process (1951). The vectors b, Ab, A²b, ... soon all point one way; made orthonormal one after
// another they are a sound basis of the same space. In that basis the map is a small matrix with one row of
// entries below its diagonal, and what the space does not yet hold of the map is that matrix's last entry.
// For a symmetric map the small matrix has three diagonals and Lanczos's shorter recurrence gives them, but
// rounding then lets old directions back in; here every vector is made orthogonal to all earlier ones, and
// twice, which is enough to keep them so.
/// <summary>An orthonormal basis of the vectors a map makes from one vector, grown a vector at a time.</summary>
/// <typeparam name="TMap">The map.</typeparam>
public sealed class KrylovBasis<TMap>
    where TMap : ILinearMap
{
    private const int TimesMadeOrthogonal = 2;

    private readonly TMap _map;
    private readonly List<double[]> _vectors;

    // Entry i of column k is how much of vector i the image of vector k holds; k + 2 entries.
    private readonly List<double[]> _columns = [];

    /// <summary>How many vectors' images are known.</summary>
    public int Dimension => _columns.Count;

    /// <summary>How much of the last image lies outside the space of the vectors before it: 0 when none does.</summary>
    public double Remainder { get; private set; }

    /// <summary>Whether the map takes the space into itself, so that it cannot be grown.</summary>
    public bool IsInvariant { get; private set; }

    /// <summary>Starts a basis from a vector.</summary>
    /// <param name="map">The square map.</param>
    /// <param name="start">The first vector, of any length but 0.</param>
    /// <exception cref="ArgumentException">The map is not square, or the vector is 0 or does not fit it.</exception>
    public KrylovBasis(TMap map, ReadOnlySpan<double> start)
    {
        ArgumentNullException.ThrowIfNull(map);
        var length = Vectors.Length(start);

        if (map.Rows != map.Columns || map.Rows != start.Length || !(length > 0))
        {
            throw new ArgumentException("The map must be square, and the vector fit it and not be 0.", nameof(start));
        }

        _map = map;
        _vectors = [Scaled(start, 1 / length)];
    }

    /// <summary>Applies the map to the last vector, and adds what is new in the image as the next vector.</summary>
    /// <returns>Whether it was applied: not when the space is invariant.</returns>
    public bool TryGrow()
    {
        if (IsInvariant)
        {
            return false;
        }

        var image = new double[_map.Rows];
        _map.Apply(_vectors[^1], image);
        var before = Vectors.Length(image);
        var column = new double[_vectors.Count + 1];

        for (var time = 0; time < TimesMadeOrthogonal; time++)
        {
            for (var index = 0; index < _vectors.Count; index++)
            {
                var share = Vectors.Dot(_vectors[index], image);
                column[index] += share;
                Vectors.AddMultiple(image, -share, _vectors[index]);
            }
        }

        Remainder = Vectors.Length(image);
        IsInvariant = _vectors.Count == _map.Rows || Remainder <= _map.Rows * Binary64.MachineEpsilon * before;
        Remainder = IsInvariant ? 0 : Remainder;
        column[^1] = Remainder;
        _columns.Add(column);

        if (!IsInvariant)
        {
            _vectors.Add(Scaled(image, 1 / Remainder));
        }

        return true;
    }

    /// <summary>Writes out the map as the basis sees it: entry (i, k) is how much of vector i the image of vector k holds.</summary>
    /// <returns>A square matrix with the side <see cref="Dimension"/>.</returns>
    public double[,] Projection()
    {
        var projection = new double[Dimension, Dimension];

        for (var column = 0; column < Dimension; column++)
        {
            for (var row = 0; row <= Math.Min(column + 1, Dimension - 1); row++)
            {
                projection[row, column] = _columns[column][row];
            }
        }

        return projection;
    }

    /// <summary>Adds up multiples of the first vectors.</summary>
    /// <param name="shares">How much of each, at most as many as there are vectors.</param>
    /// <returns>The vector with these coordinates in the basis.</returns>
    public double[] Combine(ReadOnlySpan<double> shares)
    {
        var sum = new double[_map.Rows];

        for (var index = 0; index < shares.Length; index++)
        {
            Vectors.AddMultiple(sum, shares[index], _vectors[index]);
        }

        return sum;
    }

    /// <summary>Reads the last known image in the basis.</summary>
    /// <returns>How much of each vector it holds, the remainder last.</returns>
    internal ReadOnlySpan<double> LastColumn() => _columns[^1];

    private static double[] Scaled(ReadOnlySpan<double> vector, double factor)
    {
        var scaled = new double[vector.Length];
        Vectors.AddMultiple(scaled, factor, vector);

        return scaled;
    }
}
