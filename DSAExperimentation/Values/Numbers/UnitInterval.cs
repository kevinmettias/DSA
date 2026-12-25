using System.Numerics;

namespace DSAExperimentation.Values.Numbers;

// Products and complements never leave the interval, and neither does a mixture of two of its numbers. Those are the rules
// of chances: the chance of two independent events, of an event not happening, and of an event that depends on another.
// Degrees of truth and places along a curve are numbers of the same kind. The default is 0, which belongs to it.
/// <summary>A number from 0 to 1, both included: a chance, a share of a whole or a degree of truth.</summary>
public readonly record struct UnitInterval : IComparable<UnitInterval>, IMultiplyOperators<UnitInterval, UnitInterval, UnitInterval>
{
    /// <summary>Checks a number once, so that nothing that receives it has to.</summary>
    /// <param name="value">The number.</param>
    /// <exception cref="ArgumentOutOfRangeException">The number is below 0, above 1 or not a number.</exception>
    public UnitInterval(double value)
    {
        if (value is not (>= 0.0 and <= 1.0))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "The number must be from 0 to 1.");
        }

        Value = value;
    }

    /// <summary>The least number: what never happens, nothing of a whole, false.</summary>
    public static UnitInterval Zero => default;

    /// <summary>The greatest number: what always happens, all of a whole, true.</summary>
    public static UnitInterval One => new(1.0);

    /// <summary>The number itself.</summary>
    public double Value { get; }

    /// <summary>What is missing to 1: the chance that the event does not happen.</summary>
    public UnitInterval Complement => new(1.0 - Value);

    /// <summary>Whether the number is neither 0 nor 1.</summary>
    public bool IsInside => Value is > 0.0 and < 1.0;

    /// <summary>The number, which every number from 0 to 1 is.</summary>
    /// <param name="number">The number.</param>
    public static implicit operator double(UnitInterval number) => number.Value;

    /// <summary>The product: the chance that two independent events both happen.</summary>
    /// <param name="left">One number.</param>
    /// <param name="right">The other.</param>
    /// <returns>The product.</returns>
    public static UnitInterval operator *(UnitInterval left, UnitInterval right) => new(left.Value * right.Value);

    // A quotient of two numbers of which the lower is no greater never rounds to more than 1.
    /// <summary>The share that a part is of a whole.</summary>
    /// <param name="part">The part, from 0 to the whole.</param>
    /// <param name="whole">The whole, above 0.</param>
    /// <returns>The share.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The whole is not above 0, or the part is not within it.</exception>
    public static UnitInterval Share(double part, double whole)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(whole);
        return new UnitInterval(part / whole);
    }

    // The two products add up to at most 1, and rounding can add no more than its last digit.
    /// <summary>The chance of an event that depends on whether this one happens.</summary>
    /// <param name="whenItDoes">The chance when this event happens.</param>
    /// <param name="whenItDoesNot">The chance when it does not.</param>
    /// <returns>The mean of the two, weighted by this number and its complement.</returns>
    public UnitInterval Mixture(UnitInterval whenItDoes, UnitInterval whenItDoesNot) =>
        new(Math.Min(1.0, (Value * whenItDoes.Value) + (Complement.Value * whenItDoesNot.Value)));

    /// <summary>Refuses 0 and 1, for a formula that divides by the number or takes its logarithm.</summary>
    /// <param name="name">The name of the argument.</param>
    /// <returns>The number itself.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The number is 0 or 1.</exception>
    public UnitInterval RequireInside(string name) =>
        IsInside ? this : throw new ArgumentOutOfRangeException(name, Value, "The number must be above 0 and below 1.");

    /// <inheritdoc/>
    public int CompareTo(UnitInterval other) => Value.CompareTo(other.Value);

    /// <inheritdoc/>
    public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
