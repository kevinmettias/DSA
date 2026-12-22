namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>A convex shape that reports its farthest point along a direction.</summary>
public interface ISupportShape
{
    /// <summary>Returns the support point maximizing dot(point, direction).</summary>
    /// <param name="directionX">The direction x component.</param>
    /// <param name="directionY">The direction y component.</param>
    /// <returns>The support point.</returns>
    (double X, double Y) Support(double directionX, double directionY);
}

/// <summary>A finite convex polygon witnessed by its vertex list.</summary>
public sealed class ConvexPolygon2 : ISupportShape
{
    /// <summary>Builds a polygon from its vertices.</summary>
    /// <param name="vertices">The polygon vertices.</param>
    public ConvexPolygon2(IReadOnlyList<(double X, double Y)> vertices)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        Vertices = [.. vertices];
    }

    /// <summary>The polygon vertices.</summary>
    public IReadOnlyList<(double X, double Y)> Vertices { get; }

    /// <inheritdoc/>
    public (double X, double Y) Support(double directionX, double directionY)
    {
        var best = Vertices[0];
        var bestDot = (best.X * directionX) + (best.Y * directionY);

        foreach (var vertex in Vertices.Skip(1))
        {
            var dot = (vertex.X * directionX) + (vertex.Y * directionY);

            if (dot > bestDot)
            {
                bestDot = dot;
                best = vertex;
            }
        }

        return best;
    }
}
