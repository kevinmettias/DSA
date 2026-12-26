using DSAExperimentation.Relations.Orders.Lattices;

namespace DSAExperimentation.Relations.Orders.FixedPoints;

/// <summary>The greatest fixed point of a monotone map over a finite complete lattice.</summary>
/// <typeparam name="T">The lattice element type.</typeparam>
/// <typeparam name="TMap">The monotone map witness.</typeparam>
public interface IGreatestFixedPoint<T, TMap>
    where TMap : struct, IMonotoneMap<T>
{
    /// <summary>Computes the greatest fixed point of the map.</summary>
    /// <param name="map">The monotone map.</param>
    /// <returns>The greatest x with map.Apply(x) = x.</returns>
    static abstract T Fix(TMap map);
}

// A map that is monotone in a lattice is monotone in the opposite one, and its greatest fixed point here is its least there.
/// <summary>Computes a greatest fixed point by descending iteration from Top, the coinductive dual.</summary>
/// <typeparam name="T">The lattice element type.</typeparam>
/// <typeparam name="TMap">The monotone map witness.</typeparam>
/// <typeparam name="TLattice">The complete lattice witness.</typeparam>
public readonly struct DescendingFixedPoint<T, TMap, TLattice> : IGreatestFixedPoint<T, TMap>
    where TMap : struct, IMonotoneMap<T>
    where TLattice : struct, ICompleteLattice<T>
{
    /// <inheritdoc/>
    public static T Fix(TMap map) => AscendingFixedPoint<T, TMap, OppositeLattice<T, TLattice>>.Fix(map);
}
