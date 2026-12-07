using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Mathematics.Lattices;

// A point of the integer lattice Z^n, or a step between two of its points: n integer coordinates, one
// per axis. Steps add coordinate by coordinate, and a step's opposite is its negation, so the lattice's
// points under addition are the free abelian group of rank n. The square lattice is Z^2, whose steps
// GridStep names for a grid's rows and columns; a cube of cells is Z^3, and Life in three dimensions is
// played on it. Two vectors are equal when their coordinates are, so a vector is its coordinates.
/// <summary>A point or a step of the integer lattice Z^n: one integer coordinate per axis.</summary>
public readonly record struct LatticeVector
{
    private readonly ImmutableArray<int> _coordinates;

    /// <summary>Initializes a vector from its coordinates.</summary>
    /// <param name="coordinates">One coordinate per axis, the first axis first; at least one.</param>
    public LatticeVector(params ReadOnlySpan<int> coordinates)
    {
        ArgumentOutOfRangeException.ThrowIfZero(coordinates.Length, nameof(coordinates));
        _coordinates = [.. coordinates];
    }

    /// <summary>Gets how many axes the vector has: the n of Z^n.</summary>
    public int Dimensions => _coordinates.Length;


    /// <summary>Adds two vectors of the same dimension, coordinate by coordinate.</summary>
    /// <param name="left">One vector.</param>
    /// <param name="right">The other, as many axes as the first.</param>
    /// <returns>Their sum.</returns>
    public static LatticeVector operator +(LatticeVector left, LatticeVector right)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(right.Dimensions, left.Dimensions, nameof(right));

        var sum = new int[left.Dimensions];

        for (var axis = 0; axis < sum.Length; axis++)
        {
            sum[axis] = left.Coordinate(axis) + right.Coordinate(axis);
        }

        return new LatticeVector([.. sum]);
    }

    /// <summary>Negates a vector, the step back.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>Its opposite.</returns>
    public static LatticeVector operator -(LatticeVector vector) => new([.. vector._coordinates.Select(coordinate => -coordinate)]);

    /// <summary>The zero vector of a dimension: the origin, or the step that stays.</summary>
    /// <param name="dimensions">How many axes; at least one.</param>
    /// <returns>The vector with every coordinate 0.</returns>
    public static LatticeVector Zero(int dimensions) => new(new int[dimensions]);

    /// <summary>Gets the vector's coordinate on an axis.</summary>
    /// <param name="axis">The axis, from 0.</param>
    /// <returns>The coordinate.</returns>
    public int Coordinate(int axis) => _coordinates[axis];

    /// <summary>Compares two vectors by their coordinates, which the record's equality operators use.</summary>
    /// <param name="other">The other vector.</param>
    /// <returns>Whether their coordinates are equal.</returns>
    public bool Equals(LatticeVector other) => _coordinates.AsSpan().SequenceEqual(other._coordinates.AsSpan());

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var coordinate in _coordinates)
        {
            hash.Add(coordinate);
        }

        return hash.ToHashCode();
    }

    /// <summary>Writes the vector as its coordinates in parentheses.</summary>
    /// <returns>Such as (1, 0, -1).</returns>
    public override string ToString() => $"({string.Join(", ", _coordinates)})";
}
