namespace DSAExperimentation.Domain.Mathematics.Algebra.Lattices;

// The least fixed point of a monotone map over a finite complete lattice: fix f = sup_n f^n(bottom).
// Starting from Bottom and iterating Apply until the value stabilizes is the ascending Kleene chain;
// monotonicity and finiteness guarantee it reaches the least fixed point. The map is a static witness so
// the iteration is one obligation a fixed-point witness satisfies; the implementation lives in
// Algorithms/FixedPoints, and no engine here duplicates an existing recursive computation.
/// <summary>The least fixed point of a monotone map on a complete lattice.</summary>
/// <typeparam name="T">The lattice element type.</typeparam>
/// <typeparam name="TMap">The monotone map witness.</typeparam>
public interface ILeastFixedPoint<T, TMap>
    where TMap : struct, IMonotoneMap<T>
{
    /// <summary>Computes the least fixed point of the map over the lattice.</summary>
    /// <param name="map">The monotone map.</param>
    /// <returns>The least x with map.Apply(x) = x.</returns>
    static abstract T Fix(TMap map);
}
