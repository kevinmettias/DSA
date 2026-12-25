using System.Numerics;

namespace DSAExperimentation.Relations.Constraints.Linear;

/// <summary>A sum of variables with whole coefficients and a whole number.</summary>
public sealed class LinearTerm : IEquatable<LinearTerm>
{
    // Only the variables that occur, in ascending order, so that equal terms are equal lists.
    private readonly (int Variable, BigInteger Coefficient)[] _parts;

    private LinearTerm(IEnumerable<(int Variable, BigInteger Coefficient)> parts, BigInteger constant)
    {
        _parts = [.. parts.Where(part => !part.Coefficient.IsZero).OrderBy(part => part.Variable)];
        Constant = constant;
    }

    /// <summary>The number that is added to the variables.</summary>
    public BigInteger Constant { get; }

    /// <summary>The variables that occur, in ascending order.</summary>
    public IEnumerable<int> Variables => _parts.Select(part => part.Variable);

    /// <summary>The largest number that divides every coefficient, which is 0 for a term without variables.</summary>
    public BigInteger CoefficientDivisor => _parts.Aggregate(BigInteger.Zero, (divisor, part) => BigInteger.GreatestCommonDivisor(divisor, part.Coefficient));

    /// <summary>A variable by itself.</summary>
    /// <param name="index">The variable's number, from 0.</param>
    /// <returns>The term.</returns>
    public static LinearTerm Variable(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        return new([(index, BigInteger.One)], BigInteger.Zero);
    }

    /// <summary>A number by itself.</summary>
    /// <param name="value">The number.</param>
    public static implicit operator LinearTerm(BigInteger value) => new([], value);

    /// <summary>A number by itself.</summary>
    /// <param name="value">The number.</param>
    public static implicit operator LinearTerm(long value) => new([], value);

    /// <summary>Adds two terms.</summary>
    /// <param name="left">The first term.</param>
    /// <param name="right">The second term.</param>
    public static LinearTerm operator +(LinearTerm left, LinearTerm right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return new(
            left._parts.Concat(right._parts)
                .GroupBy(part => part.Variable)
                .Select(group => (group.Key, group.Aggregate(BigInteger.Zero, (sum, part) => sum + part.Coefficient))),
            left.Constant + right.Constant);
    }

    /// <summary>Subtracts one term from another.</summary>
    /// <param name="left">The first term.</param>
    /// <param name="right">The term to take away.</param>
    public static LinearTerm operator -(LinearTerm left, LinearTerm right) => left + (BigInteger.MinusOne * right);

    /// <summary>Multiplies a term by a number.</summary>
    /// <param name="factor">The number.</param>
    /// <param name="term">The term.</param>
    public static LinearTerm operator *(BigInteger factor, LinearTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        return new(term._parts.Select(part => (part.Variable, factor * part.Coefficient)), factor * term.Constant);
    }

    /// <summary>How often a variable is counted.</summary>
    /// <param name="variable">The variable's number.</param>
    /// <returns>Its coefficient, 0 when it does not occur.</returns>
    public BigInteger CoefficientOf(int variable) => _parts.FirstOrDefault(part => part.Variable == variable).Coefficient;

    /// <summary>Puts a term in the place of a variable.</summary>
    /// <param name="variable">The variable's number.</param>
    /// <param name="value">What it stands for.</param>
    /// <returns>The term without the variable, unless the value contains it.</returns>
    public LinearTerm With(int variable, LinearTerm value) =>
        new LinearTerm(_parts.Where(part => part.Variable != variable), Constant) + (CoefficientOf(variable) * value);

    /// <summary>Changes every coefficient and the constant.</summary>
    /// <param name="change">What becomes of each number.</param>
    /// <returns>The changed term.</returns>
    public LinearTerm Map(Func<BigInteger, BigInteger> change)
    {
        ArgumentNullException.ThrowIfNull(change);
        return new(_parts.Select(part => (part.Variable, change(part.Coefficient))), change(Constant));
    }

    /// <inheritdoc/>
    public bool Equals(LinearTerm? other) => other is not null && Constant == other.Constant && _parts.AsSpan().SequenceEqual(other._parts);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as LinearTerm);

    /// <inheritdoc/>
    public override int GetHashCode() => _parts.Aggregate(Constant.GetHashCode(), HashCode.Combine);

    /// <inheritdoc/>
    public override string ToString() => string.Join(" + ", _parts.Select(part => $"{part.Coefficient}·x{part.Variable}").Append($"{Constant}"));
}
