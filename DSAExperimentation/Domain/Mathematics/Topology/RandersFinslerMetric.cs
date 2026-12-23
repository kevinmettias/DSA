namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>The Randers norm α(v)+β(v) with α Euclidean and β(v)=0.25 v_x, a non-quadratic Finsler norm.</summary>
public readonly struct RandersFinslerMetric : IFinslerMetric
{
    /// <inheritdoc/>
    public double Norm(double[] point, double[] direction)
    {
        ArgumentNullException.ThrowIfNull(point);
        ArgumentNullException.ThrowIfNull(direction);

        if (direction.Length < 2)
        {
            throw new ArgumentException("The Randers plane needs two direction coordinates.", nameof(direction));
        }

        return Math.Sqrt((direction[0] * direction[0]) + (direction[1] * direction[1])) + (0.25 * direction[0]);
    }
}
