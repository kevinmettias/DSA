namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>The real symplectic plane R^2 with form Ω((x1,y1),(x2,y2)) = x1*y2 - y1*x2.</summary>
public readonly struct SymplecticPlane : ISymplecticVectorSpace<(double X, double Y)>
{
    /// <inheritdoc/>
    public int Dimension => 2;

    /// <inheritdoc/>
    public double Pair((double X, double Y) left, (double X, double Y) right) =>
        left.X * right.Y - left.Y * right.X;
}
