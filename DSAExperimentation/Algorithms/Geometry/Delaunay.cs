using System.Numerics;
using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Algorithms.Geometry;

// Planar Delaunay triangulation by the empty-circumcircle characterization: a circle through three sites with no site
// strictly inside belongs to the triangulation. Usually it holds only those three, but more sites can lie on it, as at the
// corners of a square, and then the polygon they form is cut into triangles once rather than once for each triple. Which
// side of a line or a circle a site is on is the sign of a determinant, and it is worked out in integers in the same
// proportions as the coordinates, so neither rounding nor the unit of length can change it. It tries every triple, which
// is for small sets; Voronoi nearest-site queries are provided beside it on the same sites.
/// <summary>Finite Delaunay triangulation and Voronoi nearest-site queries.</summary>
public static class Delaunay
{
    /// <summary>Triangulates a small planar point set.</summary>
    /// <param name="points">The sites; of sites in one place only the first is used.</param>
    /// <returns>Triangles with empty circumcircles that cover the convex hull once, or none when all sites are on a line.</returns>
    public static IReadOnlyList<Triangle> Triangulate(IReadOnlyList<PlanarPoint> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        var coordinates = CommonIntegerMultiple.Of([.. points.SelectMany(point => new[] { point.X, point.Y })]);
        var sites = coordinates.Chunk(2).Select((pair, index) => new Site(index, pair[0], pair[1]))
            .DistinctBy(site => (site.X, site.Y)).ToArray();
        var triangles = new List<Triangle>();

        for (var first = 0; first < sites.Length; first++)
        {
            for (var second = first + 1; second < sites.Length; second++)
            {
                for (var third = second + 1; third < sites.Length; third++)
                {
                    AddPolygon(sites, first, second, third, triangles);
                }
            }
        }

        return triangles;
    }

    // Adds the triangles of the circle through three sites, if it is empty and they are the first three sites on it.
    private static void AddPolygon(Site[] sites, int first, int second, int third, List<Triangle> triangles)
    {
        var turn = Turn(sites[first], sites[second], sites[third]);

        if (turn == 0)
        {
            return;
        }

        var onTheCircle = new List<Site> { sites[second], sites[third] };

        for (var other = 0; other < sites.Length; other++)
        {
            if (other == first || other == second || other == third)
            {
                continue;
            }

            var side = turn * SideOfCircle(sites[first], sites[second], sites[third], sites[other]);

            if (side > 0 || (side == 0 && other < third))
            {
                return;
            }

            if (side == 0)
            {
                onTheCircle.Add(sites[other]);
            }
        }

        // Seen from one corner of a convex polygon the others lie within a half turn, so turning left orders them.
        onTheCircle.Sort((left, right) => -Turn(sites[first], left, right));
        triangles.AddRange(onTheCircle.Zip(onTheCircle.Skip(1), (left, right) =>
            new Triangle(sites[first].Index, left.Index, right.Index)));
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

    // 1 when the three sites turn left, −1 when they turn right and 0 when they are on a line.
    private static int Turn(Site first, Site second, Site third) =>
        (((second.X - first.X) * (third.Y - first.Y)) - ((second.Y - first.Y) * (third.X - first.X))).Sign;

    // For three sites that turn left: 1 when the other is inside their circle, −1 outside and 0 on it. The points of a
    // circle lie in a plane once each is raised to the square of its distance from the other site, and this is the side of
    // that plane on which the other site stays behind.
    private static int SideOfCircle(Site first, Site second, Site third, Site other)
    {
        var (a, b, c) = (first.From(other), second.From(other), third.From(other));
        return ((a.Square * ((b.X * c.Y) - (b.Y * c.X)))
            - (b.Square * ((a.X * c.Y) - (a.Y * c.X)))
            + (c.Square * ((a.X * b.Y) - (a.Y * b.X)))).Sign;
    }

    private readonly record struct Site(int Index, BigInteger X, BigInteger Y)
    {
        public (BigInteger X, BigInteger Y, BigInteger Square) From(Site other)
        {
            var (x, y) = (X - other.X, Y - other.Y);
            return (x, y, (x * x) + (y * y));
        }
    }
}
