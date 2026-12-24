namespace DSAExperimentation.Domain.Mathematics.Topology;

// Triangles that share corners and edges, without a place in space. They make a closed surface when every edge lies in
// two of them and the triangles around every corner form one ring; two balls that touch in a corner pass the first test
// and not the second. Such a surface, when it is in one piece, is known from two things: whether its triangles can all be
// turned the same way round, and corners − edges + triangles. These give the number of handles on a sphere, or for a
// surface that cannot be oriented the number of crosscaps.
/// <summary>A space made of triangles that are glued at their corners and edges.</summary>
public sealed class GluedTriangles
{
    private const int OnASphere = 2;

    private readonly (int A, int B, int C)[] _triangles;
    private readonly ILookup<(int First, int Second), int> _trianglesAt;

    /// <summary>Initializes a new instance of the <see cref="GluedTriangles"/> class.</summary>
    /// <param name="triangles">The three corners of each triangle, in any order. Equal numbers mean the same corner.</param>
    /// <exception cref="ArgumentException">There is no triangle, one has a corner twice, or two have the same corners.</exception>
    public GluedTriangles(IReadOnlyList<(int A, int B, int C)> triangles)
    {
        ArgumentNullException.ThrowIfNull(triangles);
        _triangles = [.. triangles.Select(Sorted)];

        if (_triangles.Length == 0 || _triangles.Any(triangle => triangle.A == triangle.B || triangle.B == triangle.C)
            || _triangles.Distinct().Count() < _triangles.Length)
        {
            throw new ArgumentException("Each triangle has three different corners, and no two have the same three.", nameof(triangles));
        }

        _trianglesAt = _triangles
            .SelectMany((triangle, index) => EdgesOf(triangle).Select(edge => (Edge: edge, Index: index)))
            .ToLookup(side => side.Edge, side => side.Index);
        Corners = _triangles.SelectMany(triangle => new[] { triangle.A, triangle.B, triangle.C }).Distinct().Count();
        IsConnected = AreInOnePiece(_trianglesAt.Select(edge => edge.Key));
        IsClosed = _trianglesAt.All(edge => edge.Count() == 2) && LinksOfCorners().All(AreInOnePiece);
        IsOrientable = CanBeTurnedAlike();
    }

    /// <summary>The number of corners.</summary>
    public int Corners { get; }

    /// <summary>The number of edges.</summary>
    public int Edges => _trianglesAt.Count;

    /// <summary>The number of triangles.</summary>
    public int Triangles => _triangles.Length;

    /// <summary>Corners less edges plus triangles.</summary>
    public int EulerCharacteristic => Corners - Edges + Triangles;

    /// <summary>Whether one can walk from every corner to every other along edges.</summary>
    public bool IsConnected { get; }

    /// <summary>Whether around every point the triangles look like a piece of the plane.</summary>
    public bool IsClosed { get; }

    /// <summary>Whether the triangles can be turned so that any two with a common edge run through it in opposite ways.</summary>
    public bool IsOrientable { get; }

    /// <summary>The number of handles on the sphere, or of crosscaps when the surface cannot be oriented.</summary>
    /// <exception cref="InvalidOperationException">The triangles do not make one closed surface.</exception>
    public int Genus => (IsClosed, IsConnected, IsOrientable) switch
    {
        (true, true, true) => (OnASphere - EulerCharacteristic) / 2,
        (true, true, false) => OnASphere - EulerCharacteristic,
        _ => throw new InvalidOperationException("Only a closed surface in one piece has a genus."),
    };

    private static (int A, int B, int C) Sorted((int A, int B, int C) triangle)
    {
        int[] corners = [triangle.A, triangle.B, triangle.C];
        Array.Sort(corners);
        return (corners[0], corners[1], corners[2]);
    }

    private static (int First, int Second)[] EdgesOf((int A, int B, int C) triangle) =>
        [(triangle.A, triangle.B), (triangle.B, triangle.C), (triangle.A, triangle.C)];

    // The edge across from a corner, for each triangle there. In a closed surface these edges make one ring.
    private IEnumerable<IEnumerable<(int First, int Second)>> LinksOfCorners() => _triangles
        .SelectMany(triangle => new[]
        {
            (Corner: triangle.A, Across: (triangle.B, triangle.C)),
            (Corner: triangle.B, Across: (triangle.A, triangle.C)),
            (Corner: triangle.C, Across: (triangle.A, triangle.B)),
        })
        .GroupBy(side => side.Corner, side => side.Across);

    private static bool AreInOnePiece(IEnumerable<(int First, int Second)> edges)
    {
        var next = edges.SelectMany(edge => new[] { (From: edge.First, To: edge.Second), (From: edge.Second, To: edge.First) })
            .ToLookup(step => step.From, step => step.To);
        var start = next.First().Key;
        var reached = new HashSet<int> { start };
        var open = new Stack<int>([start]);

        while (open.TryPop(out var corner))
        {
            foreach (var other in next[corner].Where(reached.Add))
            {
                open.Push(other);
            }
        }

        return reached.Count == next.Count;
    }

    // A sorted triangle a, b, c runs a to b, b to c and c to a, so it goes up through its first two edges and down through
    // the third. Of two triangles at an edge one must go up and the other down, which leaves no way for three.
    private bool CanBeTurnedAlike()
    {
        var isTurned = new bool?[_triangles.Length];

        for (var start = 0; start < _triangles.Length; start++)
        {
            if (isTurned[start] is not null)
            {
                continue;
            }

            isTurned[start] = false;
            var open = new Stack<int>([start]);

            while (open.TryPop(out var current))
            {
                foreach (var edge in EdgesOf(_triangles[current]))
                {
                    foreach (var other in _trianglesAt[edge].Where(other => other != current))
                    {
                        var wanted = isTurned[current] != (GoesUp(current, edge) == GoesUp(other, edge));

                        if (isTurned[other] is null)
                        {
                            isTurned[other] = wanted;
                            open.Push(other);
                        }
                        else if (isTurned[other] != wanted)
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }

    private bool GoesUp(int triangle, (int First, int Second) edge) => edge != (_triangles[triangle].A, _triangles[triangle].C);
}
