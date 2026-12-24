using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// A wave that keeps its shape while it swings solves the Helmholtz equation, −Δu = k²u, so the wavenumbers k that fit in
// a region are the square roots of the eigenvalues of its Laplacian, and the pitch of each is k times the speed of the
// wave. The region is a set of points of a grid, so a string, a membrane of any outline and the air in a room are one
// case. Where the region ends the wave is either held at 0, as at the rim of a drum, or free, as the pressure of the air
// is at a wall: a held neighbor pulls the point back towards 0 and a free one does not pull at all.
//
// The differences to n neighbors at one distance h, spread evenly over all directions of d dimensions, add up to n/(2d)
// times h²Δu. That is 1 where each dimension has its own pair of neighbors, as on a line or in a grid of squares or cubes,
// but 3/2 with the six neighbors in a grid of triangles, so there the number of dimensions has to be given.
/// <summary>The waves that can stand in a region of a grid, from the spectrum of its Laplacian.</summary>
public static class StandingWaves
{
    /// <summary>The wavenumbers that fit in a region, from the lowest up, each as often as there are waves with it.</summary>
    /// <typeparam name="TPoint">The points of the grid.</typeparam>
    /// <param name="region">The points of the region.</param>
    /// <param name="neighbors">The neighbors of a point in the whole grid.</param>
    /// <param name="spacing">The distance between neighbors.</param>
    /// <param name="heldAtTheEdge">Whether the wave is 0 just outside the region, or is free there.</param>
    /// <param name="dimensions">
    /// How many dimensions the grid has, or null when each has its own pair of neighbors.
    /// </param>
    /// <returns>As many wavenumbers as the region has points, in radians for each unit of length.</returns>
    public static double[] Wavenumbers<TPoint>(
        IReadOnlyCollection<TPoint> region, Func<TPoint, IEnumerable<TPoint>> neighbors, double spacing,
        bool heldAtTheEdge = true, int? dimensions = null)
        where TPoint : notnull
    {
        ArgumentNullException.ThrowIfNull(region);
        ArgumentNullException.ThrowIfNull(neighbors);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(spacing);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dimensions ?? 1, nameof(dimensions));
        var positions = region.Select((point, index) => (point, index)).ToDictionary(pair => pair.point, pair => pair.index);
        var laplacian = region.Select(_ => new double[region.Count]).ToArray();
        var counts = new HashSet<int>();

        foreach (var (point, row) in positions)
        {
            var around = neighbors(point).ToArray();
            counts.Add(around.Length);

            foreach (var neighbor in around)
            {
                var isInside = positions.TryGetValue(neighbor, out var column);
                laplacian[row][row] += isInside || heldAtTheEdge ? 1.0 : 0.0;
                if (isInside)
                {
                    laplacian[row][column] -= 1.0;
                }
            }
        }

        if (counts.Count > 1)
        {
            throw new ArgumentException("Every point of a grid has the same number of neighbors.", nameof(neighbors));
        }

        var share = dimensions is { } count ? counts.FirstOrDefault() / (2.0 * count) : 1.0;

        // The lowest eigenvalue of a free region is 0, which rounding can put just below.
        return [.. SymmetricSpectrum.Of(laplacian).Select(value => Math.Sqrt(Math.Max(value, 0.0) / share) / spacing)];
    }

    /// <summary>How often a standing wave swings in a unit of time.</summary>
    /// <param name="wavenumber">Its wavenumber.</param>
    /// <param name="speed">How fast waves travel in the region.</param>
    /// <returns>The frequency, in swings for each unit of time.</returns>
    public static double Frequency(double wavenumber, double speed) => wavenumber * speed / Math.Tau;
}
