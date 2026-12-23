using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>The discrete abelian group Z^2 of integer lattice translations.</summary>
public readonly struct IntegerLattice2 : IAbelianGroup<(int X, int Y)>
{
    /// <inheritdoc/>
    public static (int X, int Y) Identity => (0, 0);

    /// <inheritdoc/>
    public static (int X, int Y) Combine((int X, int Y) left, (int X, int Y) right) =>
        (left.X + right.X, left.Y + right.Y);

    /// <inheritdoc/>
    public static (int X, int Y) Invert((int X, int Y) value) => (-value.X, -value.Y);
}
