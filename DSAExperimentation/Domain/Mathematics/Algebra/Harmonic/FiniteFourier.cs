using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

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
                table[frequency][position] = Power<TField>(primitiveRoot, Exponent<TGroup>(frequency, position));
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
    {
        var order = values.Length;
        var table = CharacterTable<TGroup, TField>(order, primitiveRoot);
        var result = new long[order];

        for (var frequency = 0; frequency < order; frequency++)
        {
            var sum = TField.Identity;

            for (var position = 0; position < order; position++)
            {
                sum = TField.Combine(sum, TField.Multiply(values[position], table[frequency][position]));
            }

            result[frequency] = sum;
        }

        return result;
    }

    /// <summary>Applies the inverse DFT: the root-inverse transform scaled by the group order's inverse.</summary>
    /// <typeparam name="TGroup">The cyclic additive group witness.</typeparam>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="values">The transformed vector.</param>
    /// <param name="primitiveRoot">The same primitive root used by the forward transform.</param>
    /// <returns>The original vector.</returns>
    public static long[] InverseTransform<TGroup, TField>(long[] values, long primitiveRoot)
        where TGroup : struct, IAbelianGroup<int>
        where TField : struct, IField<long>
    {
        var order = values.Length;
        var inverseRoot = TField.MultiplicativeInverse(primitiveRoot);
        var unscaled = Transform<TGroup, TField>(values, inverseRoot);
        var orderInField = Scalar<TField>(order);
        var scale = TField.MultiplicativeInverse(orderInField);

        for (var index = 0; index < unscaled.Length; index++)
        {
            unscaled[index] = TField.Multiply(unscaled[index], scale);
        }

        return unscaled;
    }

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
    {
        if (left.Length != right.Length)
        {
            throw new ArgumentException("The cyclic convolution needs equal lengths.", nameof(right));
        }

        var leftTransform = Transform<TGroup, TField>(left, primitiveRoot);
        var rightTransform = Transform<TGroup, TField>(right, primitiveRoot);

        for (var index = 0; index < leftTransform.Length; index++)
        {
            leftTransform[index] = TField.Multiply(leftTransform[index], rightTransform[index]);
        }

        return InverseTransform<TGroup, TField>(leftTransform, primitiveRoot);
    }

    private static int Exponent<TGroup>(int frequency, int position)
        where TGroup : struct, IAbelianGroup<int>
    {
        var sum = TGroup.Identity;

        for (var step = 0; step < position; step++)
        {
            sum = TGroup.Combine(sum, frequency);
        }

        return sum;
    }

    private static long Power<TField>(long value, int exponent)
        where TField : struct, IField<long>
    {
        var result = TField.One;

        for (var step = 0; step < exponent; step++)
        {
            result = TField.Multiply(result, value);
        }

        return result;
    }

    private static long Scalar<TField>(int value)
        where TField : struct, IField<long>
    {
        var result = TField.Identity;

        for (var step = 0; step < value; step++)
        {
            result = TField.Combine(result, TField.One);
        }

        return result;
    }
}
