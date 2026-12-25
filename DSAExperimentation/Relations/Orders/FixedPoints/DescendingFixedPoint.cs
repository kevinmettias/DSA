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

/// <summary>Computes a greatest fixed point by descending iteration from Top, the coinductive dual.</summary>
/// <typeparam name="T">The lattice element type.</typeparam>
/// <typeparam name="TMap">The monotone map witness.</typeparam>
/// <typeparam name="TLattice">The complete lattice witness.</typeparam>
public readonly struct DescendingFixedPoint<T, TMap, TLattice> : IGreatestFixedPoint<T, TMap>
    where TMap : struct, IMonotoneMap<T>
    where TLattice : struct, ICompleteLattice<T>
{
    private const int IterationGuard = 1_000_000;

    /// <inheritdoc/>
    public static T Fix(TMap map)
    {
        var current = TLattice.Top;
        var equality = EqualityComparer<T>.Default;

        for (var step = 0; step < IterationGuard; step++)
        {
            var next = TMap.Apply(current);

            if (equality.Equals(next, current))
            {
                return current;
            }

            current = next;
        }

        throw new InvalidOperationException("A monotone map on a finite complete lattice did not stabilize.");
    }
}
