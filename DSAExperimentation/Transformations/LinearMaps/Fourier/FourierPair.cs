using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

// A transform and the way back. The way back is the transform with the inverse root, whose powers are the same ones read
// from the end, and a division by the length. So one table serves both.
/// <summary>The discrete Fourier transform of one length, its inverse, and the convolution they give.</summary>
/// <typeparam name="TArithmetic">The operations on the values.</typeparam>
/// <typeparam name="TValue">The type of the values.</typeparam>
/// <typeparam name="TTransform">How the transform is worked out.</typeparam>
public sealed class FourierPair<TArithmetic, TValue, TTransform>
    where TArithmetic : struct, IArithmetic<TValue>
    where TTransform : struct, IFourierTransform<TValue>
{
    private readonly TValue[] _roots;
    private readonly TValue[] _inverseRoots;

    /// <summary>Gets how many values are transformed.</summary>
    public int Length => _roots.Length;

    /// <summary>Builds the pair from the powers of a root.</summary>
    /// <param name="roots">The powers of a primitive root of one, from the power 0 on, as many as its order.</param>
    /// <exception cref="ArgumentNullException">The powers are null.</exception>
    /// <exception cref="ArgumentException"><typeparamref name="TTransform"/> does not take that length.</exception>
    public FourierPair(IReadOnlyList<TValue> roots)
    {
        ArgumentNullException.ThrowIfNull(roots);

        if (roots.Count == 0 || !TTransform.Takes(roots.Count))
        {
            throw new ArgumentException($"{typeof(TTransform).Name} transforms no line of {roots.Count} values.", nameof(roots));
        }

        _roots = [.. roots];
        _inverseRoots = [_roots[0], .. _roots.Skip(1).Reverse()];
    }

    /// <summary>Transforms the values.</summary>
    /// <param name="values">As many values as the pair is for.</param>
    /// <returns>The coefficients.</returns>
    public TValue[] Forward(ReadOnlySpan<TValue> values) => Transformed(values, _roots);

    /// <summary>Finds the values with given coefficients.</summary>
    /// <param name="coefficients">As many coefficients as the pair is for.</param>
    /// <returns>The values whose transform they are.</returns>
    public TValue[] Inverse(ReadOnlySpan<TValue> coefficients)
    {
        var values = Transformed(coefficients, _inverseRoots);
        var length = TArithmetic.FromInteger(Length);

        for (var index = 0; index < values.Length; index++)
        {
            values[index] = TArithmetic.Divide(values[index], length);
        }

        return values;
    }

    /// <summary>Convolves two lines that are read as rings: result k adds up the products of values whose places add up to k.</summary>
    /// <param name="left">As many values as the pair is for.</param>
    /// <param name="right">As many again.</param>
    /// <returns>The cyclic convolution.</returns>
    public TValue[] Convolve(ReadOnlySpan<TValue> left, ReadOnlySpan<TValue> right)
    {
        var (product, factor) = (Forward(left), Forward(right));

        for (var index = 0; index < product.Length; index++)
        {
            product[index] = TArithmetic.Multiply(product[index], factor[index]);
        }

        return Inverse(product);
    }

    private TValue[] Transformed(ReadOnlySpan<TValue> values, TValue[] roots)
    {
        if (values.Length != Length)
        {
            throw new ArgumentException($"The transform is for {Length} values and was given {values.Length}.", nameof(values));
        }

        var transformed = new TValue[Length];
        TTransform.Transform(values, 1, roots, 1, transformed);
        return transformed;
    }
}
