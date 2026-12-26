using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

// A free resolution of a module M is an exact sequence ... -> F2 -> F1 -> F0 -> M -> 0 of free modules: M by
// generators, relations between them, relations between those, and so on. Applying a functor to F and taking
// homology measures how far the functor is from being exact, whichever resolution was chosen. This type only
// makes resolutions it knows to be exact: over the integers a finite abelian group needs two steps, since a
// subgroup of a free group is free, while over the residues modulo N the module Z/d has one that never ends,
// multiplying by d and by N/d in turn, and only as much of it as was asked for is kept.
/// <summary>A free resolution of a finitely generated module over the integers or the residues modulo N.</summary>
public sealed class FreeResolution
{
    private readonly int[] _ranks;
    private readonly long[][][] _boundaries;

    private FreeResolution(long ringModulus, bool isComplete, int[] ranks, long[][][] boundaries)
    {
        RingModulus = ringModulus;
        IsComplete = isComplete;
        _ranks = ranks;
        _boundaries = boundaries;
    }

    /// <summary>The modulus of the ring the modules are over; 0 for the integers.</summary>
    public long RingModulus { get; }

    /// <summary>Whether every module past the last degree kept is zero, rather than left out.</summary>
    public bool IsComplete { get; }

    /// <summary>The number of degrees kept.</summary>
    public int DegreeCount => _ranks.Length;

    /// <summary>The resolution of a direct sum of cyclic groups over the integers.</summary>
    /// <param name="orders">The order of each cyclic summand; 0 for a summand Z.</param>
    /// <returns>One generator per summand, and one relation per finite summand.</returns>
    public static FreeResolution OfAbelianGroup(params long[] orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        if (orders.Any(order => order < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(orders), "A cyclic group's order is not negative.");
        }

        var finite = Enumerable.Range(0, orders.Length).Where(summand => orders[summand] != 0).ToArray();
        var relations = Enumerable.Range(0, orders.Length)
            .Select(generator => finite.Select(summand => summand == generator ? orders[summand] : 0L).ToArray()).ToArray();

        return new FreeResolution(0, isComplete: true, [orders.Length, finite.Length], [relations]);
    }

    /// <summary>The periodic resolution of Z/d as a module over the residues modulo N, for d a divisor of N.</summary>
    /// <param name="ringModulus">N, positive.</param>
    /// <param name="order">d, a positive divisor of N.</param>
    /// <param name="degreeCount">How many degrees to keep, at least one.</param>
    /// <returns>A copy of the ring in every degree, with multiplication by d and by N/d in turn.</returns>
    public static FreeResolution OverResidues(long ringModulus, long order, int degreeCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ringModulus);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(degreeCount);

        if (ringModulus % order != 0)
        {
            throw new ArgumentException("The order must divide the ring's modulus.", nameof(order));
        }

        long[][][] boundaries =
        [
            .. Enumerable.Range(1, degreeCount - 1).Select(degree => new long[][] { [degree % 2 == 1 ? order : ringModulus / order] }),
        ];

        return new FreeResolution(ringModulus, isComplete: false, [.. Enumerable.Repeat(1, degreeCount)], boundaries);
    }

    /// <summary>The complex F ⊗ Z/b, whose homology is Tor.</summary>
    /// <typeparam name="TModulus">The modulus b of the coefficients.</typeparam>
    /// <returns>The same matrices read modulo b.</returns>
    public IChainComplex<TModulus> Tensor<TModulus>()
        where TModulus : struct, IModulus
    {
        ThrowIfNotAModule<TModulus>();
        return new MatrixComplex<TModulus>(_ranks, [[], .. _boundaries]);
    }

    /// <summary>The complex Hom(F, Z/b), whose homology is Ext, counted down so that degree i of Hom stands at the last degree less i.</summary>
    /// <typeparam name="TModulus">The modulus b of the coefficients.</typeparam>
    /// <returns>The transposed matrices read modulo b, in the opposite order.</returns>
    public IChainComplex<TModulus> Hom<TModulus>()
        where TModulus : struct, IModulus
    {
        ThrowIfNotAModule<TModulus>();
        return new MatrixComplex<TModulus>(
            [.. _ranks.Reverse()],
            [[], .. Enumerable.Range(1, _boundaries.Length).Select(degree => Transpose(_boundaries[^degree], _ranks[^degree])).ToArray()]);
    }

    private void ThrowIfNotAModule<TModulus>()
        where TModulus : struct, IModulus
    {
        if (RingModulus % TModulus.Value != 0)
        {
            throw new ArgumentException($"The residues modulo {TModulus.Value} are no module over those modulo {RingModulus}.");
        }
    }

    private static long[][] Transpose(long[][] matrix, int columns) =>
        WrittenWeights.AsRows<long, TransposedWeights<long, JaggedWeights<long>>>(new(new(matrix, columns)));

    private sealed class MatrixComplex<TModulus>(int[] ranks, long[][][] boundaries) : IChainComplex<TModulus>
        where TModulus : struct, IModulus
    {
        public int DegreeCount => ranks.Length;

        public int RankAt(int degree) => ranks[degree];

        public long[][] BoundaryAt(int degree) => boundaries[degree];
    }
}
