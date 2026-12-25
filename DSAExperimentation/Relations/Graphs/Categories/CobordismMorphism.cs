namespace DSAExperimentation.Relations.Graphs.Categories;

// A compact curve with boundary is a set of arcs and circles, so a one-dimensional cobordism between two sets
// of points is known, up to the homeomorphisms that fix its ends, by which end each arc joins to which and by
// how many circles float free. The points are numbered with the source's first and the target's after them.
/// <summary>An unoriented one-dimensional cobordism: arcs pairing up its boundary points, and closed circles.</summary>
public sealed class CobordismMorphism : IEquatable<CobordismMorphism>
{
    private readonly int[] _partners;

    /// <summary>Builds a cobordism from its pairing of boundary points.</summary>
    /// <param name="sourceBoundary">The number of points in the source.</param>
    /// <param name="targetBoundary">The number of points in the target.</param>
    /// <param name="partners">For each point, source points first, the point at the other end of its arc.</param>
    /// <param name="closedCircles">The number of closed circles.</param>
    /// <exception cref="ArgumentException">The partners do not pair the points up.</exception>
    public CobordismMorphism(int sourceBoundary, int targetBoundary, IReadOnlyList<int> partners, int closedCircles = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sourceBoundary);
        ArgumentOutOfRangeException.ThrowIfNegative(targetBoundary);
        ArgumentOutOfRangeException.ThrowIfNegative(closedCircles);
        ArgumentNullException.ThrowIfNull(partners);

        if (partners.Count != sourceBoundary + targetBoundary
            || partners.Where((partner, point) => partner < 0 || partner >= partners.Count || partner == point || partners[partner] != point).Any())
        {
            throw new ArgumentException("Every boundary point must share an arc with exactly one other.", nameof(partners));
        }

        SourceBoundary = sourceBoundary;
        TargetBoundary = targetBoundary;
        ClosedCircles = closedCircles;
        _partners = [.. partners];
    }

    /// <summary>The arc that joins two source points: a pair of points is born nowhere and ends here.</summary>
    public static CobordismMorphism Cap { get; } = new(2, 0, [1, 0]);

    /// <summary>The arc that joins two target points.</summary>
    public static CobordismMorphism Cup { get; } = new(0, 2, [1, 0]);

    /// <summary>The two arcs that cross, carrying each of two points to the other's place.</summary>
    public static CobordismMorphism Swap { get; } = new(2, 2, [3, 2, 1, 0]);

    /// <summary>One closed circle and no boundary.</summary>
    public static CobordismMorphism Circle { get; } = new(0, 0, [], 1);

    /// <summary>The number of source boundary points.</summary>
    public int SourceBoundary { get; }

    /// <summary>The number of target boundary points.</summary>
    public int TargetBoundary { get; }

    /// <summary>The number of closed circles.</summary>
    public int ClosedCircles { get; }

    /// <summary>For each boundary point, source points first, the point at the other end of its arc.</summary>
    public IReadOnlyList<int> Partners => _partners;

    /// <summary>The cylinder: one arc from each source point to the same point of the target.</summary>
    /// <param name="points">The number of points at either end.</param>
    /// <returns>The identity cobordism.</returns>
    public static CobordismMorphism Identity(int points)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(points);
        return new(points, points, [.. Enumerable.Range(0, 2 * points).Select(point => (point + points) % (2 * points))]);
    }

    /// <summary>Glues another cobordism on at the target end. Arcs join into longer ones, and those that close up become circles.</summary>
    /// <param name="next">The cobordism that starts where this one ends.</param>
    /// <returns>The glued cobordism.</returns>
    public CobordismMorphism Then(CobordismMorphism next)
    {
        ArgumentNullException.ThrowIfNull(next);

        if (TargetBoundary != next.SourceBoundary)
        {
            throw new ArgumentException("Cobordism boundaries are not composable.", nameof(next));
        }

        var isPassed = new bool[TargetBoundary];
        var partners = new int[SourceBoundary + next.TargetBoundary];

        for (var point = 0; point < SourceBoundary; point++)
        {
            partners[point] = FollowFromHere(point);
        }

        for (var point = 0; point < next.TargetBoundary; point++)
        {
            partners[SourceBoundary + point] = FollowFromNext(TargetBoundary + point);
        }

        var circles = ClosedCircles + next.ClosedCircles;

        for (var middle = 0; middle < TargetBoundary; middle++)
        {
            if (isPassed[middle])
            {
                continue;
            }

            circles++;

            for (var at = middle; !isPassed[at];)
            {
                var across = _partners[SourceBoundary + at] - SourceBoundary;
                isPassed[at] = true;
                isPassed[across] = true;
                at = next._partners[across];
            }
        }

        return new CobordismMorphism(SourceBoundary, next.TargetBoundary, partners, circles);

        // Follows the arc at a point of this cobordism until it comes out, through the seam as often as it takes.
        int FollowFromHere(int point)
        {
            var end = _partners[point];

            if (end < SourceBoundary)
            {
                return end;
            }

            isPassed[end - SourceBoundary] = true;
            return FollowFromNext(end - SourceBoundary);
        }

        int FollowFromNext(int point)
        {
            var end = next._partners[point];

            if (end >= TargetBoundary)
            {
                return SourceBoundary + end - TargetBoundary;
            }

            isPassed[end] = true;
            return FollowFromHere(SourceBoundary + end);
        }
    }

    /// <summary>Sets another cobordism beside this one.</summary>
    /// <param name="other">The cobordism to put after this one's points at either end.</param>
    /// <returns>The disjoint union.</returns>
    public CobordismMorphism Beside(CobordismMorphism other)
    {
        ArgumentNullException.ThrowIfNull(other);
        var source = SourceBoundary + other.SourceBoundary;
        var partners = new int[_partners.Length + other._partners.Length];

        for (var point = 0; point < _partners.Length; point++)
        {
            partners[Here(point)] = Here(_partners[point]);
        }

        for (var point = 0; point < other._partners.Length; point++)
        {
            partners[There(point)] = There(other._partners[point]);
        }

        return new CobordismMorphism(source, TargetBoundary + other.TargetBoundary, partners, ClosedCircles + other.ClosedCircles);

        int Here(int point) => point < SourceBoundary ? point : point + other.SourceBoundary;

        int There(int point) => point < other.SourceBoundary ? SourceBoundary + point : _partners.Length + point;
    }

    /// <inheritdoc/>
    public bool Equals(CobordismMorphism? other) =>
        other is not null
        && SourceBoundary == other.SourceBoundary
        && ClosedCircles == other.ClosedCircles
        && _partners.AsSpan().SequenceEqual(other._partners);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as CobordismMorphism);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(SourceBoundary);
        hash.Add(ClosedCircles);

        foreach (var partner in _partners)
        {
            hash.Add(partner);
        }

        return hash.ToHashCode();
    }
}
