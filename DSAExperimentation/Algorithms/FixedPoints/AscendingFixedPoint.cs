using DSAExperimentation.Domain.Mathematics.Algebra.Lattices;

namespace DSAExperimentation.Algorithms.FixedPoints;

// The ascending Kleene iteration for ILeastFixedPoint over a finite complete lattice: start at
// Bottom, apply the monotone map until the value no longer changes. Monotonicity makes the chain
// ascending, and finiteness bounds its length by the lattice height. The bound below is a guard
// against a non-monotone map (whose iteration may fail to stabilize), not a second fixed-point body:
// Memoizer, Tabulation, RetrogradeAnalysis and SemiringPathSearch remain the existing engines; this
// witness is the lattice-iteration contract their fixed-point notion specializes.
/// <summary>Computes a least fixed point by ascending iteration from Bottom.</summary>
public readonly struct AscendingFixedPoint<T, TMap, TLattice> : ILeastFixedPoint<T, TMap>
    where TMap : struct, IMonotoneMap<T>
    where TLattice : struct, ICompleteLattice<T>
{
    private const int IterationGuard = 1_000_000;

    /// <inheritdoc/>
    public static T Fix(TMap map)
    {
        var current = TLattice.Bottom;
        var identity = EqualityComparer<T>.Default;

        for (var step = 0; step < IterationGuard; step++)
        {
            var next = TMap.Apply(current);

            if (identity.Equals(next, current))
            {
                return current;
            }

            current = next;
        }

        throw new InvalidOperationException("A monotone map on a finite complete lattice did not stabilize.");
    }
}
