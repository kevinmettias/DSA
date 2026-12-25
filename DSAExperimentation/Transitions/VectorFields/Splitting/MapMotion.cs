using DSAExperimentation.Transformations.LinearMaps;

namespace DSAExperimentation.Transitions.VectorFields.Splitting;

// With minus the Laplacian of a grid this is the wave equation, and each cell a mass on springs to its neighbors.
// A leap then has to be shorter than the time a wave needs from one cell to the next, over the root of the number
// of axes (Courant, Friedrichs and Lewy, 1928).
/// <summary>The motion in which a linear map of the position pulls it back: x'' = -scale · Ax.</summary>
/// <typeparam name="TMap">The map.</typeparam>
/// <param name="map">The square map, with no negative direction.</param>
/// <param name="scale">The strength of the pull: for a wave, the square of its speed.</param>
public readonly struct MapMotion<TMap>(TMap map, double scale) : ISeparableMotion
    where TMap : ILinearMap
{
    /// <inheritdoc/>
    public int Dimension => map.Rows;

    /// <inheritdoc/>
    public void Velocity(ReadOnlySpan<double> momentum, Span<double> velocity) => momentum.CopyTo(velocity);

    /// <inheritdoc/>
    public void Force(ReadOnlySpan<double> position, Span<double> force)
    {
        map.Apply(position, force);

        for (var index = 0; index < force.Length; index++)
        {
            force[index] *= -scale;
        }
    }
}
