namespace DSAExperimentation.Domain.Mathematics.Algebra.Lattices;

// A monotone self-map on an ordered carrier: Apply preserves the order, so iterating it from a bottom
// element only ever rises. The monotonicity law is the caller's to hold; the fixed-point contract uses
// the map's Apply and the carrier lattice's order.
/// <summary>A monotone map from an ordered carrier to itself.</summary>
/// <typeparam name="T">The carrier type.</typeparam>
public interface IMonotoneMap<T>
{
    /// <summary>Applies the map to a value.</summary>
    /// <param name="value">The input value.</param>
    /// <returns>The image value.</returns>
    static abstract T Apply(T value);
}
