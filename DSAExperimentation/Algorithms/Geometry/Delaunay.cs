using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Algorithms.Geometry;

// Planar Delaunay triangulation by the finite empty-circumcircle characterization: every
// non-collinear triple whose circumcircle contains no other site strictly inside is a Delaunay
// triangle. This is the exact finite witness for small point sets; Voronoi nearest-site queries are
// provided beside it on the same sites.
/// <summary>Finite Delaunay triangulation and Voronoi nearest-site queries.</summary>
public static class Delaunay
{
    private const double Tolerance = 1e-9;

    /// <summary>Finds all Delaunay triangles of a small planar point set.</summary>
    /// <param name="points">The sites.</param>
    /// <returns>The empty-circumcircle triangles.</returns>
    public static IReadOnlyList<Triangle> Triangulate(IReadOnlyList<PlanarPoint> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        var triangles = new List<Triangle>();

        for (var first = 0; first < points.Count; first++)
        {
            for (var second = first + 1; second < points.Count; second++)
            {
                for (var third = second + 1; third < points.Count; third++)
                {
                    if (!TryCircumcircle(points[first], points[second], points[third], out var centerX, out var centerY, out var radiusSquared))
                    {
                        continue;
                    }

                    var empty = true;

                    for (var other = 0; other < points.Count; other++)
                    {
                        if (other == first || other == second || other == third)
                        {
                            continue;
                        }

                        var dx = points[other].X - centerX;
                        var dy = points[other].Y - centerY;

                        if (dx * dx + dy * dy < radiusSquared - Tolerance)
                        {
                            empty = false;
                            break;
                        }
                    }

                    if (empty)
                    {
                        triangles.Add(OrientCounterClockwise(points, first, second, third));
                    }
                }
            }
        }

        return triangles;
    }

    /// <summary>Returns the index of the nearest site to a query point.</summary>
    /// <param name="points">The sites.</param>
    /// <param name="query">The query point.</param>
    /// <returns>The nearest site index, or -1 when empty.</returns>
    public static int NearestSite(IReadOnlyList<PlanarPoint> points, PlanarPoint query)
    {
        ArgumentNullException.ThrowIfNull(points);

        if (points.Count == 0)
        {
            return -1;
        }

        var best = 0;
        var bestDistance = double.PositiveInfinity;

        for (var index = 0; index < points.Count; index++)
        {
            var dx = points[index].X - query.X;
            var dy = points[index].Y - query.Y;
            var distance = dx * dx + dy * dy;

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = index;
            }
        }

        return best;
    }

    private static bool TryCircumcircle(
        PlanarPoint first,
        PlanarPoint second,
        PlanarPoint third,
        out double centerX,
        out double centerY,
        out double radiusSquared)
    {
        var denominator = 2.0 * (first.X * (second.Y - third.Y)
            + second.X * (third.Y - first.Y)
            + third.X * (first.Y - second.Y));

        if (Math.Abs(denominator) <= Tolerance)
        {
            centerX = 0;
            centerY = 0;
            radiusSquared = 0;
            return false;
        }

        var firstSquared = first.X * first.X + first.Y * first.Y;
        var secondSquared = second.X * second.X + second.Y * second.Y;
        var thirdSquared = third.X * third.X + third.Y * third.Y;
        centerX = (firstSquared * (second.Y - third.Y)
            + secondSquared * (third.Y - first.Y)
            + thirdSquared * (first.Y - second.Y)) / denominator;
        centerY = (firstSquared * (third.X - second.X)
            + secondSquared * (first.X - third.X)
            + thirdSquared * (second.X - first.X)) / denominator;
        var dx = first.X - centerX;
        var dy = first.Y - centerY;
        radiusSquared = dx * dx + dy * dy;
        return true;
    }

    private static Triangle OrientCounterClockwise(
        IReadOnlyList<PlanarPoint> points,
        int first,
        int second,
        int third)
    {
        var cross = (points[second].X - points[first].X) * (points[third].Y - points[first].Y)
            - (points[second].Y - points[first].Y) * (points[third].X - points[first].X);

        return cross >= 0 ? new Triangle(first, second, third) : new Triangle(first, third, second);
    }
}
