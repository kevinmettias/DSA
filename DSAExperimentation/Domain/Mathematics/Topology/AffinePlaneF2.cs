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
