namespace DSAExperimentation.Relations.Spaces.Incidences;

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
