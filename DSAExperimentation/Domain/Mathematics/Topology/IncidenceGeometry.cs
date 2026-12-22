namespace DSAExperimentation.Domain.Mathematics.Topology;

// Incidence geometry: points, lines and incidence, with no coordinates and no field in the contracts.
// A finite projective plane satisfies the two-point/two-line uniqueness laws, line size and a quadrangle;
// a finite affine plane adds Playfair's parallel axiom. FanoProjectivePlane in FiniteGeometry.cs is the
// order-2 witness. SpreadProjectivePlane constructs the order-9 translation planes from a spread of 2D
// subspaces of F_3^4: the regular spread gives the Desarguesian plane and replacing one regulus by its
// opposite regulus gives the Hall plane, a finite non-Desarguesian plane.
/// <summary>A finite affine plane: an incidence structure satisfying the affine plane axioms.</summary>
/// <typeparam name="TPoint">The point type.</typeparam>
/// <typeparam name="TLine">The line type.</typeparam>
public interface IAffinePlane<TPoint, TLine> : IIncidenceStructure<TPoint, TLine>;

/// <summary>Law checks for finite projective and affine planes.</summary>
public static class IncidenceGeometryLaws
{
    /// <summary>Checks the finite projective-plane axioms.</summary>
    /// <typeparam name="TPoint">The point type.</typeparam>
    /// <typeparam name="TLine">The line type.</typeparam>
    /// <param name="plane">The incidence structure.</param>
    /// <returns>True when every pair of points lies on a unique line, every pair of lines meets in a unique point, and a quadrangle exists.</returns>
    public static bool SatisfiesProjectivePlane<TPoint, TLine>(IProjectiveSpace<TPoint, TLine> plane)
    {
        ArgumentNullException.ThrowIfNull(plane);

        if (plane.Points.Count < 4 || plane.Lines.Count < 4)
        {
            return false;
        }

        foreach (var line in plane.Lines)
        {
            if (plane.Points.Count(point => plane.IsIncident(point, line)) < 3)
            {
                return false;
            }
        }

        foreach (var point in plane.Points)
        {
            if (plane.Lines.Count(line => plane.IsIncident(point, line)) < 3)
            {
                return false;
            }
        }

        for (var first = 0; first < plane.Points.Count; first++)
        {
            for (var second = first + 1; second < plane.Points.Count; second++)
            {
                var through = plane.Lines.Where(line =>
                    plane.IsIncident(plane.Points[first], line) && plane.IsIncident(plane.Points[second], line)).ToList();

                if (through.Count != 1)
                {
                    return false;
                }
            }
        }

        for (var first = 0; first < plane.Lines.Count; first++)
        {
            for (var second = first + 1; second < plane.Lines.Count; second++)
            {
                var common = plane.Points.Count(point =>
                    plane.IsIncident(point, plane.Lines[first]) && plane.IsIncident(point, plane.Lines[second]));

                if (common != 1)
                {
                    return false;
                }
            }
        }

        for (var first = 0; first < plane.Points.Count; first++)
        {
            for (var second = first + 1; second < plane.Points.Count; second++)
            {
                for (var third = second + 1; third < plane.Points.Count; third++)
                {
                    if (Collinear(plane, plane.Points[first], plane.Points[second], plane.Points[third]))
                    {
                        continue;
                    }

                    for (var fourth = third + 1; fourth < plane.Points.Count; fourth++)
                    {
                        var p0 = plane.Points[first];
                        var p1 = plane.Points[second];
                        var p2 = plane.Points[third];
                        var p3 = plane.Points[fourth];

                        if (!Collinear(plane, p0, p1, p3)
                            && !Collinear(plane, p0, p2, p3)
                            && !Collinear(plane, p1, p2, p3))
                        {
                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>Checks the finite affine-plane axioms, including Playfair's axiom.</summary>
    /// <typeparam name="TPoint">The point type.</typeparam>
    /// <typeparam name="TLine">The line type.</typeparam>
    /// <param name="plane">The affine plane.</param>
    /// <returns>True when every pair of points lies on a unique line and there is a unique parallel through each off-line point.</returns>
    public static bool SatisfiesAffinePlane<TPoint, TLine>(IAffinePlane<TPoint, TLine> plane)
    {
        ArgumentNullException.ThrowIfNull(plane);

        if (plane.Points.Count < 4 || plane.Lines.Count < 6)
        {
            return false;
        }

        foreach (var line in plane.Lines)
        {
            if (plane.Points.Count(point => plane.IsIncident(point, line)) < 3)
            {
                return false;
            }
        }

        for (var first = 0; first < plane.Points.Count; first++)
        {
            for (var second = first + 1; second < plane.Points.Count; second++)
            {
                var through = plane.Lines.Where(line =>
                    plane.IsIncident(plane.Points[first], line) && plane.IsIncident(plane.Points[second], line)).ToList();

                if (through.Count != 1)
                {
                    return false;
                }
            }
        }

        foreach (var point in plane.Points)
        {
            foreach (var line in plane.Lines)
            {
                if (plane.IsIncident(point, line))
                {
                    continue;
                }

                var parallels = plane.Lines.Where(other =>
                    plane.IsIncident(point, other)
                    && !plane.Points.Any(candidate => plane.IsIncident(candidate, other) && plane.IsIncident(candidate, line))).ToList();

                if (parallels.Count != 1)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static bool Collinear<TPoint, TLine>(IProjectiveSpace<TPoint, TLine> plane, TPoint first, TPoint second, TPoint third) =>
        plane.Lines.Any(line =>
            plane.IsIncident(first, line)
            && plane.IsIncident(second, line)
            && plane.IsIncident(third, line));
}

/// <summary>The affine plane of order 3 over F_3^2: nine points and four parallel classes of three lines.</summary>
public sealed class AffinePlaneOrder3 : IAffinePlane<int, int>
{
    /// <summary>Builds the affine plane AG(2,3).</summary>
    public AffinePlaneOrder3()
    {
        Points = Enumerable.Range(0, 9).ToArray();
        Lines = Enumerable.Range(0, 12).ToArray();
    }

    /// <inheritdoc/>
    public IReadOnlyList<int> Points { get; }

    /// <inheritdoc/>
    public IReadOnlyList<int> Lines { get; }

    /// <inheritdoc/>
    public bool IsIncident(int point, int line)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(point);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(point, 9);
        ArgumentOutOfRangeException.ThrowIfNegative(line);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(line, 12);
        var x = point % 3;
        var y = point / 3;

        if (line < 3)
        {
            return y == line;
        }

        if (line < 6)
        {
            return x == line - 3;
        }

        if (line < 9)
        {
            return y == (x + (line - 6)) % 3;
        }

        return y == ((2 * x) + (line - 9)) % 3;
    }
}

/// <summary>The finite projective plane of order 9 obtained from a spread of F_3^4.</summary>
public sealed class SpreadProjectivePlane : IProjectiveSpace<int, int>
{
    private const int Order = 9;
    private readonly HashSet<int>[] _linePoints;

    private SpreadProjectivePlane(IReadOnlyList<int[]> spread)
    {
        if (spread.Count != Order + 1)
        {
            throw new ArgumentException("A spread of F_3^4 has ten lines.", nameof(spread));
        }

        var covered = new bool[81];

        foreach (var subspace in spread)
        {
            if (subspace.Length != 9)
            {
                throw new ArgumentException("Each spread subspace has nine vectors.", nameof(spread));
            }

            foreach (var vector in subspace)
            {
                if (vector != 0)
                {
                    if (covered[vector])
                    {
                        throw new ArgumentException("Spread subspaces must be disjoint outside zero.", nameof(spread));
                    }

                    covered[vector] = true;
                }
            }
        }

        if (covered.Skip(1).Any(coveredVector => !coveredVector))
        {
            throw new ArgumentException("The spread must cover every nonzero vector of F_3^4 once.", nameof(spread));
        }

        Points = Enumerable.Range(0, 91).ToArray();
        Lines = Enumerable.Range(0, 91).ToArray();
        _linePoints = new HashSet<int>[91];

        for (var direction = 0; direction < spread.Count; direction++)
        {
            var subspace = spread[direction];
            var cosetOf = new int[81];
            Array.Fill(cosetOf, -1);
            var cosetCount = 0;

            for (var vector = 0; vector < 81; vector++)
            {
                if (cosetOf[vector] >= 0)
                {
                    continue;
                }

                foreach (var element in subspace)
                {
                    cosetOf[Add(vector, element)] = cosetCount;
                }

                cosetCount++;
            }

            for (var coset = 0; coset < Order; coset++)
            {
                var line = (direction * Order) + coset;
                _linePoints[line] = [];

                for (var vector = 0; vector < 81; vector++)
                {
                    if (cosetOf[vector] == coset)
                    {
                        _linePoints[line].Add(vector);
                    }
                }

                _linePoints[line].Add(81 + direction);
            }
        }

        _linePoints[90] = [.. Enumerable.Range(81, 10)];
    }

    /// <inheritdoc/>
    public IReadOnlyList<int> Points { get; }

    /// <inheritdoc/>
    public IReadOnlyList<int> Lines { get; }

    /// <summary>Builds the Desarguesian plane PG(2,9) from the regular spread.</summary>
    /// <returns>The plane.</returns>
    public static SpreadProjectivePlane DesarguesianOrder9() => new(BuildSpread(replaceRegulus: false));

    /// <summary>Builds the Hall plane of order 9 by replacing one regulus with its opposite regulus.</summary>
    /// <returns>The non-Desarguesian finite plane.</returns>
    public static SpreadProjectivePlane HallOrder9() => new(BuildSpread(replaceRegulus: true));

    /// <inheritdoc/>
    public bool IsIncident(int point, int line)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(point);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(point, 91);
        ArgumentOutOfRangeException.ThrowIfNegative(line);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(line, 91);
        return _linePoints[line].Contains(point);
    }

    private static List<int[]> BuildSpread(bool replaceRegulus)
    {
        var regular = new List<int[]>();

        // The graph subspaces y = M x for M = a I + b J with J^2 = -I over F_3, plus the vertical line.
        for (var a = 0; a < 3; a++)
        {
            for (var b = 0; b < 3; b++)
            {
                var first = Encode(1, 0, a, b);
                var second = Encode(0, 1, (2 * b) % 3, a);
                regular.Add(Span2(first, second));
            }
        }

        regular.Add(Span2(Encode(0, 0, 1, 0), Encode(0, 0, 0, 1)));

        if (!replaceRegulus)
        {
            return regular;
        }

        var regulus = new List<int[]>
        {
            Span2(Encode(0, 0, 1, 0), Encode(0, 0, 0, 1)),
            Span2(Encode(1, 0, 0, 0), Encode(0, 1, 0, 0)),
            Span2(Encode(1, 0, 1, 0), Encode(0, 1, 0, 1)),
            Span2(Encode(1, 0, 2, 0), Encode(0, 1, 0, 2)),
        };
        var regulusKeys = regulus.Select(Key).ToHashSet();
        var opposite = new List<int[]>();

        foreach (var line in AllTwoDimensionalSubspaces())
        {
            if (regulusKeys.Contains(Key(line)))
            {
                continue;
            }

            if (regulus.All(member => ProjectiveIntersectionSize(line, member) == 1))
            {
                opposite.Add(line);
            }
        }

        if (opposite.Count != 4)
        {
            throw new InvalidOperationException("The selected four spread lines do not form a regulus.");
        }

        return [.. regular.Where(line => !regulusKeys.Contains(Key(line))), .. opposite];
    }

    private static IEnumerable<int[]> AllTwoDimensionalSubspaces()
    {
        var seen = new Dictionary<string, int[]>(StringComparer.Ordinal);

        for (var first = 1; first < 81; first++)
        {
            for (var second = first + 1; second < 81; second++)
            {
                if (Normalize(first) == Normalize(second))
                {
                    continue;
                }

                var span = Span2(first, second);
                seen.TryAdd(Key(span), span);
            }
        }

        return seen.Values;
    }

    private static int ProjectiveIntersectionSize(int[] left, int[] right)
    {
        var rightSet = right.ToHashSet();
        return left.Where(rightSet.Contains).Where(vector => vector != 0).Select(Normalize).Distinct().Count();
    }

    private static string Key(IReadOnlyList<int> subspace) =>
        string.Join(",", subspace.Order());

    private static int[] Span2(int first, int second)
    {
        var result = new List<int>();

        for (var left = 0; left < 3; left++)
        {
            for (var right = 0; right < 3; right++)
            {
                result.Add(Add(Scale(left, first), Scale(right, second)));
            }
        }

        result.Sort();
        return [.. result];
    }

    private static int Encode(int first, int second, int third, int fourth) =>
        first + (3 * second) + (9 * third) + (27 * fourth);

    private static int Add(int left, int right)
    {
        var result = 0;
        var place = 1;

        for (var coordinate = 0; coordinate < 4; coordinate++)
        {
            var l = left % 3;
            var r = right % 3;
            left /= 3;
            right /= 3;
            result += ((l + r) % 3) * place;
            place *= 3;
        }

        return result;
    }

    private static int Scale(int scalar, int vector)
    {
        var result = 0;
        var place = 1;

        for (var coordinate = 0; coordinate < 4; coordinate++)
        {
            result += ((vector % 3) * scalar % 3) * place;
            vector /= 3;
            place *= 3;
        }

        return result;
    }

    private static int Normalize(int vector)
    {
        var copy = vector;

        for (var coordinate = 0; coordinate < 4; coordinate++)
        {
            var value = copy % 3;

            if (value != 0)
            {
                return value == 1 ? vector : Scale(2, vector);
            }

            copy /= 3;
        }

        return 0;
    }
}
