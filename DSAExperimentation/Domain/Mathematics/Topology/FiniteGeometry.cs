namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>The two-dimensional affine space over F2, equipped with translation and difference.</summary>
public readonly struct AffinePlaneF2 : IAffineSpace<(int X, int Y), (int X, int Y)>
{
    /// <inheritdoc/>
    public (int X, int Y) Difference((int X, int Y) target, (int X, int Y) origin) =>
        (target.X ^ origin.X, target.Y ^ origin.Y);

    /// <inheritdoc/>
    public (int X, int Y) Translate((int X, int Y) point, (int X, int Y) vector) =>
        (point.X ^ vector.X, point.Y ^ vector.Y);

    /// <inheritdoc/>
    public (int X, int Y) Add((int X, int Y) left, (int X, int Y) right) =>
        (left.X ^ right.X, left.Y ^ right.Y);
}

/// <summary>The real symplectic plane R^2 with form Ω((x1,y1),(x2,y2)) = x1*y2 - y1*x2.</summary>
public readonly struct SymplecticPlane : ISymplecticVectorSpace<(double X, double Y)>
{
    /// <inheritdoc/>
    public int Dimension => 2;

    /// <inheritdoc/>
    public double Pair((double X, double Y) left, (double X, double Y) right) =>
        left.X * right.Y - left.Y * right.X;
}

/// <summary>The Fano plane PG(2,2) as a finite projective plane incidence structure.</summary>
public sealed class FanoProjectivePlane : IProjectiveSpace<int, int>
{
    private static readonly int[][] LineMembers =
    [
        [0, 1, 3],
        [1, 2, 4],
        [2, 3, 5],
        [3, 4, 6],
        [4, 5, 0],
        [5, 6, 1],
        [6, 0, 2],
    ];

    /// <inheritdoc/>
    public IReadOnlyList<int> Points { get; } = [0, 1, 2, 3, 4, 5, 6];

    /// <inheritdoc/>
    public IReadOnlyList<int> Lines { get; } = [0, 1, 2, 3, 4, 5, 6];

    /// <inheritdoc/>
    public bool IsIncident(int point, int line) => Array.IndexOf(LineMembers[line], point) >= 0;
}
