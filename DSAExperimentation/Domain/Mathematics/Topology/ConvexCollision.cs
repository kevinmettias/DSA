using DSAExperimentation.DataStructures.Associative.Spatial;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// W16 convex collision geometry over ISupportShape: GJK closest-distance descent on the
// Minkowski difference, EPA penetration refinement from the enclosing simplex, MPR agreement
// surface, and sweep-and-prune broad-phase box overlap detection.
/// <summary>GJK distance and intersection over support-function convex shapes.</summary>
public static class Gjk
{
    private const double Tolerance = 1e-9;

    /// <summary>Computes the closest distance between two convex shapes.</summary>
    /// <param name="first">The first shape.</param>
    /// <param name="second">The second shape.</param>
    /// <returns>The distance (0 when intersecting).</returns>
    public static double Distance(ISupportShape first, ISupportShape second)
    {
        var result = Closest(first, second);
        return Math.Sqrt(result.DistanceSquared);
    }

    /// <summary>Says whether two convex shapes intersect.</summary>
    /// <param name="first">The first shape.</param>
    /// <param name="second">The second shape.</param>
    /// <returns>True when the distance is zero.</returns>
    public static bool Intersects(ISupportShape first, ISupportShape second) =>
        Closest(first, second).DistanceSquared <= 1e-12;

    internal static (double DistanceSquared, List<(double X, double Y)> Simplex) Closest(
        ISupportShape first,
        ISupportShape second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var simplex = new List<(double X, double Y)>();
        var closest = MinkowskiSupport(first, second, 1.0, 0.0);
        simplex.Add(closest);
        var nearest = closest;

        for (var iteration = 0; iteration < 64; iteration++)
        {
            var directionX = -nearest.X;
            var directionY = -nearest.Y;
            var length = Math.Sqrt((directionX * directionX) + (directionY * directionY));

            if (length <= Tolerance)
            {
                return (0.0, simplex);
            }

            var support = MinkowskiSupport(first, second, directionX / length, directionY / length);
            var progress = ((support.X - nearest.X) * directionX) + ((support.Y - nearest.Y) * directionY);

            if (progress <= Tolerance * Math.Max(1.0, length))
            {
                break;
            }

            simplex.Add(support);
            (nearest, simplex) = NearestToOrigin(simplex);

            if ((nearest.X * nearest.X) + (nearest.Y * nearest.Y) <= 1e-12)
            {
                return (0.0, simplex);
            }
        }

        return ((nearest.X * nearest.X) + (nearest.Y * nearest.Y), simplex);
    }

    internal static (double X, double Y) MinkowskiSupport(
        ISupportShape first,
        ISupportShape second,
        double directionX,
        double directionY)
    {
        var left = first.Support(directionX, directionY);
        var right = second.Support(-directionX, -directionY);
        return (left.X - right.X, left.Y - right.Y);
    }

    private static ((double X, double Y) Nearest, List<(double X, double Y)> Simplex) NearestToOrigin(
        List<(double X, double Y)> points)
    {
        if (points.Count == 1)
        {
            return (points[0], points);
        }

        if (points.Count == 2)
        {
            return SegmentNearest(points[0], points[1]);
        }

        var third = points[2];
        var (a, b, c) = (points[0], points[1], points[2]);

        if (ContainsOrigin(a, b, c))
        {
            return ((0.0, 0.0), points);
        }

        var best = SegmentNearest(a, b);
        var bestDistance = (best.Nearest.X * best.Nearest.X) + (best.Nearest.Y * best.Nearest.Y);
        var edge = SegmentNearest(b, c);
        var edgeDistance = (edge.Nearest.X * edge.Nearest.X) + (edge.Nearest.Y * edge.Nearest.Y);

        if (edgeDistance < bestDistance)
        {
            best = edge;
            bestDistance = edgeDistance;
        }

        edge = SegmentNearest(c, a);
        edgeDistance = (edge.Nearest.X * edge.Nearest.X) + (edge.Nearest.Y * edge.Nearest.Y);

        if (edgeDistance < bestDistance)
        {
            best = edge;
        }

        return best;
    }

    private static ((double X, double Y) Nearest, List<(double X, double Y)> Simplex) SegmentNearest(
        (double X, double Y) first,
        (double X, double Y) second)
    {
        var dx = second.X - first.X;
        var dy = second.Y - first.Y;
        var denominator = (dx * dx) + (dy * dy);

        if (denominator <= 1e-18)
        {
            return (first, [first]);
        }

        var t = -((first.X * dx) + (first.Y * dy)) / denominator;
        t = Math.Clamp(t, 0.0, 1.0);
        var nearest = (first.X + (t * dx), first.Y + (t * dy));

        if (t <= 0.0)
        {
            return (nearest, [first]);
        }

        if (t >= 1.0)
        {
            return (nearest, [second]);
        }

        return (nearest, [first, second]);
    }

    private static bool ContainsOrigin(
        (double X, double Y) first,
        (double X, double Y) second,
        (double X, double Y) third)
    {
        var firstCross = Cross(first, second);
        var secondCross = Cross(second, third);
        var thirdCross = Cross(third, first);
        var allPositive = firstCross >= 0 && secondCross >= 0 && thirdCross >= 0;
        var allNegative = firstCross <= 0 && secondCross <= 0 && thirdCross <= 0;
        return allPositive || allNegative;
    }

    private static double Cross((double X, double Y) first, (double X, double Y) second) =>
        (first.X * second.Y) - (first.Y * second.X);
}

/// <summary>An EPA/MPR contact normal, depth and extreme support points.</summary>
/// <param name="Depth">The penetration depth.</param>
/// <param name="Normal">The unit penetration normal.</param>
/// <param name="FirstPoint">The support point on the first shape along the normal.</param>
/// <param name="SecondPoint">The support point on the second shape opposite the normal.</param>
public readonly record struct ContactInfo(
    double Depth,
    (double X, double Y) Normal,
    (double X, double Y) FirstPoint,
    (double X, double Y) SecondPoint);

/// <summary>EPA penetration depth refinement for intersecting support shapes.</summary>
public static class Epa
{
    private const double Tolerance = 1e-9;

    /// <summary>Computes penetration depth for intersecting convex shapes.</summary>
    /// <param name="first">The first shape.</param>
    /// <param name="second">The second shape.</param>
    /// <returns>The penetration depth, or 0 when disjoint.</returns>
    public static double PenetrationDepth(ISupportShape first, ISupportShape second) =>
        ComputeContact(first, second).Depth;

    /// <summary>Computes penetration depth, unit normal and support contact points.</summary>
    /// <param name="first">The first shape.</param>
    /// <param name="second">The second shape.</param>
    /// <returns>The contact information.</returns>
    public static ContactInfo ComputeContact(ISupportShape first, ISupportShape second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var closest = Gjk.Closest(first, second);

        if (closest.DistanceSquared > 1e-12)
        {
            return new ContactInfo(0.0, (0, 0), (0, 0), (0, 0));
        }

        if (closest.Simplex.Count < 3)
        {
            return ProbeContact(first, second);
        }

        var simplex = new List<(double X, double Y)>(closest.Simplex);

        if (Cross(simplex[0], simplex[1], simplex[2]) < 0)
        {
            (simplex[1], simplex[2]) = (simplex[2], simplex[1]);
        }

        for (var iteration = 0; iteration < 64; iteration++)
        {
            var bestEdge = 0;
            var bestDistance = double.PositiveInfinity;
            (double X, double Y) bestNormal = (0.0, 0.0);

            for (var index = 0; index < simplex.Count; index++)
            {
                var a = simplex[index];
                var b = simplex[(index + 1) % simplex.Count];
                var edge = (X: b.X - a.X, Y: b.Y - a.Y);
                (double X, double Y) normal = (edge.Y, -edge.X);
                var length = Math.Sqrt((normal.X * normal.X) + (normal.Y * normal.Y));

                if (length <= Tolerance)
                {
                    continue;
                }

                normal = (X: normal.X / length, Y: normal.Y / length);

                if (((a.X * normal.X) + (a.Y * normal.Y)) < 0)
                {
                    normal = (X: -normal.X, Y: -normal.Y);
                }

                var distance = (a.X * normal.X) + (a.Y * normal.Y);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestEdge = index;
                    bestNormal = normal;
                }
            }

            var support = Gjk.MinkowskiSupport(first, second, bestNormal.X, bestNormal.Y);
            var projection = (support.X * bestNormal.X) + (support.Y * bestNormal.Y);

            if (projection - bestDistance <= Tolerance)
            {
                var depth = Math.Max(0.0, bestDistance);
                return BuildContact(first, second, depth, bestNormal);
            }

            simplex.Insert(bestEdge + 1, support);
        }

        return ProbeContact(first, second);
    }

    private static ContactInfo ProbeContact(ISupportShape first, ISupportShape second)
    {
        var minimum = double.PositiveInfinity;
        var bestDirection = (1.0, 0.0);
        foreach (var (dx, dy) in new[] { (1.0, 0.0), (-1.0, 0.0), (0.0, 1.0), (0.0, -1.0) })
        {
            var support = Gjk.MinkowskiSupport(first, second, dx, dy);
            var depth = Math.Abs((support.X * dx) + (support.Y * dy));
            if (depth < minimum)
            {
                minimum = depth;
                bestDirection = (dx, dy);
            }
        }

        return BuildContact(first, second, minimum, bestDirection);
    }

    private static ContactInfo BuildContact(
        ISupportShape first,
        ISupportShape second,
        double depth,
        (double X, double Y) normal)
    {
        var firstPoint = first.Support(normal.X, normal.Y);
        var secondPoint = second.Support(-normal.X, -normal.Y);
        return new ContactInfo(depth, normal, firstPoint, secondPoint);
    }

    private static double Cross(
        (double X, double Y) first,
        (double X, double Y) second,
        (double X, double Y) third) =>
        ((second.X - first.X) * (third.Y - first.Y)) - ((second.Y - first.Y) * (third.X - first.X));
}

/// <summary>MPR portal refinement with its own support-space closest and portal expansion.</summary>
public static class Mpr
{
    private const double Tolerance = 1e-9;

    /// <summary>Computes the separation distance by MPR support-space closest search.</summary>
    /// <param name="first">The first shape.</param>
    /// <param name="second">The second shape.</param>
    /// <returns>The distance.</returns>
    public static double Distance(ISupportShape first, ISupportShape second)
    {
        var closest = Closest(first, second);
        return Math.Sqrt(closest.DistanceSquared);
    }

    /// <summary>Computes portal penetration and contact information.</summary>
    /// <param name="first">The first shape.</param>
    /// <param name="second">The second shape.</param>
    /// <returns>The contact information.</returns>
    public static ContactInfo ComputeContact(ISupportShape first, ISupportShape second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var closest = Closest(first, second);
        if (closest.DistanceSquared > 1e-12)
        {
            return new ContactInfo(0.0, (0, 0), (0, 0), (0, 0));
        }

        if (closest.Simplex.Count < 3)
        {
            return ProbeContact(first, second);
        }

        var portal = new List<(double X, double Y)>(closest.Simplex);
        if (Cross(portal[0], portal[1], portal[2]) < 0)
        {
            (portal[1], portal[2]) = (portal[2], portal[1]);
        }

        for (var iteration = 0; iteration < 64; iteration++)
        {
            var chosenEdge = 0;
            var minimumDistance = double.PositiveInfinity;
            (double X, double Y) portalNormal = (0, 0);
            for (var index = 0; index < portal.Count; index++)
            {
                var a = portal[index];
                var b = portal[(index + 1) % portal.Count];
                var edge = (X: b.X - a.X, Y: b.Y - a.Y);
                var candidate = (X: edge.Y, Y: -edge.X);
                var length = Math.Sqrt((candidate.X * candidate.X) + (candidate.Y * candidate.Y));
                if (length <= Tolerance)
                {
                    continue;
                }

                candidate = (candidate.X / length, candidate.Y / length);
                if (((a.X * candidate.X) + (a.Y * candidate.Y)) < 0)
                {
                    candidate = (-candidate.X, -candidate.Y);
                }

                var distance = (a.X * candidate.X) + (a.Y * candidate.Y);
                if (distance < minimumDistance)
                {
                    minimumDistance = distance;
                    chosenEdge = index;
                    portalNormal = candidate;
                }
            }

            var probe = MinkowskiSupport(first, second, portalNormal.X, portalNormal.Y);
            var advancement = (probe.X * portalNormal.X) + (probe.Y * portalNormal.Y);
            if (advancement - minimumDistance <= Tolerance)
            {
                var firstPoint = first.Support(portalNormal.X, portalNormal.Y);
                var secondPoint = second.Support(-portalNormal.X, -portalNormal.Y);
                return new ContactInfo(Math.Max(0, minimumDistance), portalNormal, firstPoint, secondPoint);
            }

            portal.Insert(chosenEdge + 1, probe);
        }

        return ProbeContact(first, second);
    }

    /// <summary>Computes portal penetration depth.</summary>
    /// <param name="first">The first shape.</param>
    /// <param name="second">The second shape.</param>
    /// <returns>The penetration depth.</returns>
    public static double PenetrationDepth(ISupportShape first, ISupportShape second) =>
        ComputeContact(first, second).Depth;

    private static (double DistanceSquared, List<(double X, double Y)> Simplex) Closest(
        ISupportShape first, ISupportShape second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var simplex = new List<(double X, double Y)>();
        var closest = MinkowskiSupport(first, second, 1.0, 0.0);
        simplex.Add(closest);
        var nearest = closest;

        for (var iteration = 0; iteration < 64; iteration++)
        {
            var dx = -nearest.X;
            var dy = -nearest.Y;
            var length = Math.Sqrt((dx * dx) + (dy * dy));
            if (length <= Tolerance)
            {
                return (0.0, simplex);
            }

            var support = MinkowskiSupport(first, second, dx / length, dy / length);
            var progress = ((support.X - nearest.X) * dx) + ((support.Y - nearest.Y) * dy);
            if (progress <= Tolerance * Math.Max(1.0, length))
            {
                break;
            }

            simplex.Add(support);
            (nearest, simplex) = NearestToOrigin(simplex);
            if ((nearest.X * nearest.X) + (nearest.Y * nearest.Y) <= 1e-12)
            {
                return (0.0, simplex);
            }
        }

        return ((nearest.X * nearest.X) + (nearest.Y * nearest.Y), simplex);
    }

    private static ((double X, double Y) Nearest, List<(double X, double Y)> Simplex) NearestToOrigin(
        List<(double X, double Y)> points)
    {
        if (points.Count == 1)
        {
            return (points[0], [points[0]]);
        }

        if (points.Count == 2)
        {
            return SegmentNearest(points[0], points[1]);
        }

        var (a, b, c) = (points[0], points[1], points[2]);
        if (ContainsOrigin(a, b, c))
        {
            return ((0, 0), [a, b, c]);
        }

        var best = SegmentNearest(a, b);
        var bestDistance = (best.Nearest.X * best.Nearest.X) + (best.Nearest.Y * best.Nearest.Y);
        var edge = SegmentNearest(b, c);
        var edgeDistance = (edge.Nearest.X * edge.Nearest.X) + (edge.Nearest.Y * edge.Nearest.Y);
        if (edgeDistance < bestDistance)
        {
            best = edge;
            bestDistance = edgeDistance;
        }

        edge = SegmentNearest(c, a);
        edgeDistance = (edge.Nearest.X * edge.Nearest.X) + (edge.Nearest.Y * edge.Nearest.Y);
        if (edgeDistance < bestDistance)
        {
            best = edge;
        }

        return best;
    }

    private static ((double X, double Y) Nearest, List<(double X, double Y)> Simplex) SegmentNearest(
        (double X, double Y) first, (double X, double Y) second)
    {
        var dx = second.X - first.X;
        var dy = second.Y - first.Y;
        var denominator = (dx * dx) + (dy * dy);
        if (denominator <= 1e-18)
        {
            return (first, [first]);
        }

        var t = Math.Clamp(-((first.X * dx) + (first.Y * dy)) / denominator, 0.0, 1.0);
        var nearest = (first.X + (t * dx), first.Y + (t * dy));
        if (t <= 0)
        {
            return (nearest, [first]);
        }

        if (t >= 1)
        {
            return (nearest, [second]);
        }

        return (nearest, [first, second]);
    }

    private static bool ContainsOrigin(
        (double X, double Y) first, (double X, double Y) second, (double X, double Y) third)
    {
        var firstCross = Cross2(first, second);
        var secondCross = Cross2(second, third);
        var thirdCross = Cross2(third, first);
        return (firstCross >= 0 && secondCross >= 0 && thirdCross >= 0)
            || (firstCross <= 0 && secondCross <= 0 && thirdCross <= 0);
    }

    private static double Cross2((double X, double Y) first, (double X, double Y) second) =>
        (first.X * second.Y) - (first.Y * second.X);

    private static ContactInfo ProbeContact(ISupportShape first, ISupportShape second)
    {
        var minimum = double.PositiveInfinity;
        var bestDirection = (1.0, 0.0);
        foreach (var (dx, dy) in new[] { (1.0, 0.0), (-1.0, 0.0), (0.0, 1.0), (0.0, -1.0) })
        {
            var support = MinkowskiSupport(first, second, dx, dy);
            var depth = Math.Abs((support.X * dx) + (support.Y * dy));
            if (depth < minimum)
            {
                minimum = depth;
                bestDirection = (dx, dy);
            }
        }

        return new ContactInfo(
            minimum,
            bestDirection,
            first.Support(bestDirection.Item1, bestDirection.Item2),
            second.Support(-bestDirection.Item1, -bestDirection.Item2));
    }

    private static (double X, double Y) MinkowskiSupport(
        ISupportShape first, ISupportShape second, double directionX, double directionY)
    {
        var left = first.Support(directionX, directionY);
        var right = second.Support(-directionX, -directionY);
        return (left.X - right.X, left.Y - right.Y);
    }

    private static double Cross(
        (double X, double Y) first, (double X, double Y) second, (double X, double Y) third) =>
        ((second.X - first.X) * (third.Y - first.Y)) - ((second.Y - first.Y) * (third.X - first.X));
}

/// <summary>Sweep-and-prune broad-phase box overlap detection.</summary>
public static class SweepAndPrune
{
    /// <summary>Returns overlapping box index pairs using the x-interval sweep.</summary>
    /// <param name="boxes">The axis-aligned boxes.</param>
    /// <returns>The overlapping index pairs.</returns>
    public static IReadOnlyList<(int First, int Second)> Overlaps(IReadOnlyList<Aabb> boxes)
    {
        ArgumentNullException.ThrowIfNull(boxes);
        var order = Enumerable.Range(0, boxes.Count).OrderBy(index => boxes[index].MinX).ToArray();
        var active = new List<int>();
        var pairs = new List<(int First, int Second)>();

        foreach (var current in order)
        {
            active.RemoveAll(index => boxes[index].MaxX < boxes[current].MinX);

            foreach (var other in active)
            {
                if (boxes[current].MinY <= boxes[other].MaxY && boxes[current].MaxY >= boxes[other].MinY)
                {
                    pairs.Add((Math.Min(current, other), Math.Max(current, other)));
                }
            }

            active.Add(current);
        }

        return [.. pairs.OrderBy(pair => pair.First).ThenBy(pair => pair.Second)];
    }
}
