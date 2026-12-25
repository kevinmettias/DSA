using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

// The discrete Fourier transform over a finite cyclic abelian group Z_order, with coefficients in a
// field witness and a caller-supplied primitive order-th root of unity. Characters are the rows
// chi_k(x) = root^(k*x); the transform and its inverse are matrix products by the character table
// and its root-inverse counterpart scaled by order^-1. Convolution is cyclic; the convolution
// theorem follows from the characters being a basis. Only finite abelian cyclic groups are claimed;
// non-abelian representation theory and continuous Fourier analysis are outside this folder.
/// <summary>Finite cyclic discrete Fourier transform, character table and convolution over a field.</summary>
public static class FiniteFourier
{
    /// <summary>Builds the character table: row k, column x is root^(k*x).</summary>
    /// <typeparam name="TGroup">The cyclic additive group witness over residues 0..order-1.</typeparam>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="order">The group order.</param>
    /// <param name="primitiveRoot">A primitive order-th root of unity in the field.</param>
    /// <returns>The order by order character table.</returns>
    public static long[][] CharacterTable<TGroup, TField>(int order, long primitiveRoot)
        where TGroup : struct, IAbelianGroup<int>
        where TField : struct, IField<long>
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);
        var table = new long[order][];

        for (var frequency = 0; frequency < order; frequency++)
        {
            table[frequency] = new long[order];

            for (var position = 0; position < order; position++)
            {
                table[frequency][position] = RepeatedCombination.Of<MultiplicativeMonoid<TField, long>, long>(
                    primitiveRoot, RepeatedCombination.Of<TGroup, int>(frequency, position));
            }
        }

        return table;
    }

    /// <summary>Applies the forward DFT to a vector indexed by the cyclic group's residues.</summary>
    /// <typeparam name="TGroup">The cyclic additive group witness.</typeparam>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="values">The vector, length equals the group order.</param>
    /// <param name="primitiveRoot">A primitive order-th root of unity.</param>
    /// <returns>The transformed vector.</returns>
    public static long[] Transform<TGroup, TField>(long[] values, long primitiveRoot)
        where TGroup : struct, IAbelianGroup<int>
        where TField : struct, IField<long>
        => PairOf<TGroup, TField, FourierByDefinition<FieldArithmetic<TField, long>, long>>(values.Length, primitiveRoot).Forward(values);

    /// <summary>Applies the inverse DFT: the root-inverse transform scaled by the group order's inverse.</summary>
    /// <typeparam name="TGroup">The cyclic additive group witness.</typeparam>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="values">The transformed vector.</param>
    /// <param name="primitiveRoot">The same primitive root used by the forward transform.</param>
    /// <returns>The original vector.</returns>
    public static long[] InverseTransform<TGroup, TField>(long[] values, long primitiveRoot)
        where TGroup : struct, IAbelianGroup<int>
        where TField : struct, IField<long>
        => PairOf<TGroup, TField, FourierByDefinition<FieldArithmetic<TField, long>, long>>(values.Length, primitiveRoot).Inverse(values);

    /// <summary>Cyclically convolves two vectors on the cyclic group by transforming, multiplying pointwise and inverting.</summary>
    /// <typeparam name="TGroup">The cyclic additive group witness.</typeparam>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="left">The first vector.</param>
    /// <param name="right">The second vector, the same length.</param>
    /// <param name="primitiveRoot">A primitive order-th root of unity.</param>
    /// <returns>The cyclic convolution.</returns>
    public static long[] Convolve<TGroup, TField>(long[] left, long[] right, long primitiveRoot)
        where TGroup : struct, IAbelianGroup<int>
        where TField : struct, IField<long>
        => left.Length == right.Length
            ? PairOf<TGroup, TField, FourierByDefinition<FieldArithmetic<TField, long>, long>>(left.Length, primitiveRoot).Convolve(left, right)
            : throw new ArgumentException("The cyclic convolution needs equal lengths.", nameof(right));

    /// <summary>Finds the transform of one length over a field, worked out in a way of the caller's choice.</summary>
    /// <typeparam name="TGroup">The cyclic additive group witness.</typeparam>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <typeparam name="TTransform">How the transform is worked out.</typeparam>
    /// <param name="order">The group order, a length that <typeparamref name="TTransform"/> takes.</param>
    /// <param name="primitiveRoot">A primitive root of unity of that order.</param>
    /// <returns>The transform and its inverse.</returns>
    public static FourierPair<FieldArithmetic<TField, long>, long, TTransform> PairOf<TGroup, TField, TTransform>(int order, long primitiveRoot)
        where TGroup : struct, IAbelianGroup<int>
        where TField : struct, IField<long>
        where TTransform : struct, IFourierTransform<long>
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

        // The root's own row of the character table. Its places are elements of the group, reached from 1 as the group adds.
        return new([.. Enumerable.Range(0, order).Select(place => RepeatedCombination.Of<MultiplicativeMonoid<TField, long>, long>(
            primitiveRoot, RepeatedCombination.Of<TGroup, int>(order > 1 ? 1 : 0, place)))]);
    }
}
