using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Clifford;

// A quadratic form over a field witness: its polar bilinear form and its value, with the quadratic
// law q(v) = B(v, v) and B symmetric and bilinear. DiagonalQuadraticForm is the finite diagonal
// witness used by FiniteCliffordAlgebra.
/// <summary>A quadratic form and its polar bilinear form.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
/// <typeparam name="TVector">The vector representation.</typeparam>
public interface IQuadraticForm<TField, TVector>
    where TField : struct, IField<long>
    where TVector : notnull
{
    /// <summary>Evaluates the quadratic form at a vector.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>q(vector).</returns>
    long Evaluate(TVector vector);

    /// <summary>Evaluates the polar bilinear form.</summary>
    /// <param name="left">The first vector.</param>
    /// <param name="right">The second vector.</param>
    /// <returns>B(left, right).</returns>
    long Bilinear(TVector left, TVector right);
}

/// <summary>The diagonal quadratic form sum_i c_i x_i^2 over a field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public readonly struct DiagonalQuadraticForm<TField> : IQuadraticForm<TField, long[]>
    where TField : struct, IField<long>
{
    private readonly long[] _diagonal;

    /// <summary>Builds the diagonal form with one coefficient per coordinate.</summary>
    /// <param name="diagonal">The diagonal coefficients.</param>
    public DiagonalQuadraticForm(long[] diagonal)
    {
        ArgumentNullException.ThrowIfNull(diagonal);
        _diagonal = [.. diagonal];
    }

    /// <summary>The diagonal coefficients.</summary>
    public IReadOnlyList<long> Diagonal => _diagonal;

    /// <inheritdoc/>
    public long Evaluate(long[] vector) => Bilinear(vector, vector);

    /// <inheritdoc/>
    public long Bilinear(long[] left, long[] right)
    {
        if (left.Length != _diagonal.Length || right.Length != _diagonal.Length)
        {
            throw new ArgumentException("The vector length must match the form's dimension.");
        }

        var sum = TField.Identity;

        for (var index = 0; index < _diagonal.Length; index++)
        {
            var term = TField.Multiply(_diagonal[index], TField.Multiply(left[index], right[index]));
            sum = TField.Combine(sum, term);
        }

        return sum;
    }
}
