using DSAExperimentation.Transformations.LinearMaps;

namespace DSAExperimentation.Transitions.VectorFields;

// With minus the Laplacian of a grid for the map and minus the conductivity for the scale this is the heat
// equation. Steps that only look at where they start then have to be shorter than the square of the spacing over the
// number of neighbors, or the shortest waves grow; implicit steps do not.
/// <summary>The field in which every point moves by a multiple of its image under a linear map.</summary>
/// <typeparam name="TMap">The map.</typeparam>
/// <param name="map">The square map.</param>
/// <param name="scale">The multiple.</param>
public readonly struct MapField<TMap>(TMap map, double scale) : ITimeVaryingField
    where TMap : ILinearMap
{
    /// <inheritdoc/>
    public int Dimension => map.Rows;

    /// <inheritdoc/>
    public void Velocity(double time, ReadOnlySpan<double> state, Span<double> velocity)
    {
        map.Apply(state, velocity);

        for (var index = 0; index < velocity.Length; index++)
        {
            velocity[index] *= scale;
        }
    }
}
