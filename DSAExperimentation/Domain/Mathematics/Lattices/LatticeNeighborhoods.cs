using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Mathematics.Lattices;

// The two neighborhoods of range r around a point of Z^n that cellular automata count over. Moore's is
// the box, every point at most r away along each axis (the Chebyshev ball), (2r + 1)^n - 1 points
// beside the center: the king's 8 in the plane, 26 in a cube. Von Neumann's is the diamond, every point
// whose distances along the axes add up to at most r (the taxicab ball), 2n at range 1; with the center
// it holds the Delannoy number D(n, r) of points, the centred octahedral numbers 1, 7, 25, 63, ... in
// three dimensions. The steps are listed in lexicographic order of their coordinates, the first axis
// slowest, and the center is left out.
/// <summary>Moore's and von Neumann's neighborhoods of any range in Z^n.</summary>
public static class LatticeNeighborhoods
{
    /// <summary>Moore's neighborhood: every step at most the range along each axis.</summary>
    /// <param name="dimensions">How many axes; at least one.</param>
    /// <param name="range">How far along each axis; at least one.</param>
    /// <returns>A new array of (2r + 1)^n - 1 steps.</returns>
    public static ImmutableArray<LatticeVector> Moore(int dimensions, int range) =>
        Within(dimensions, range, coordinates => true);

    /// <summary>Von Neumann's neighborhood: every step whose distances along the axes add up to at most the range.</summary>
    /// <param name="dimensions">How many axes; at least one.</param>
    /// <param name="range">How far in all; at least one.</param>
    /// <returns>A new array of D(n, r) - 1 steps.</returns>
    public static ImmutableArray<LatticeVector> VonNeumann(int dimensions, int range) =>
        Within(dimensions, range, coordinates => coordinates.Sum(Math.Abs) <= range);

    // Every step in the box of the range, the center left out, kept when the shape holds it; an
    // odometer over the coordinates, each from -range to range, the last axis fastest.
    private static ImmutableArray<LatticeVector> Within(int dimensions, int range, Func<int[], bool> inShape)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(dimensions, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(range, 1);

        var steps = ImmutableArray.CreateBuilder<LatticeVector>();
        var coordinates = Enumerable.Repeat(-range, dimensions).ToArray();

        do
        {
            var isNeighbor = coordinates.Any(coordinate => coordinate != 0) && inShape(coordinates);

            if (isNeighbor)
            {
                steps.Add(new LatticeVector(coordinates));
            }
        }
        while (Advance(coordinates, range));

        return steps.ToImmutable();
    }

    // Moves the odometer one step, the last axis fastest; returns false once every axis has wrapped.
    private static bool Advance(int[] coordinates, int range)
    {
        for (var axis = coordinates.Length - 1; axis >= 0; axis--)
        {
            if (coordinates[axis] < range)
            {
                coordinates[axis]++;
                return true;
            }

            coordinates[axis] = -range;
        }

        return false;
    }
}
