using System.Globalization;

namespace DSAExperimentation.Domain.Mathematics.Relation;

// A cardinal number, the size of a set: two sets have the same size when a one-to-one pairing
// matches them up. A finite set's size is a count. The infinite sizes stated here are the beth
// numbers: ℶ0 is ℵ0, the size of the naturals, and so of the integers and the rationals, which can
// be listed one by one; each next beth is the size of the previous one's subsets, 2 to its power,
// which Cantor's theorem makes larger, so ℶ1, the continuum, is the size of the reals. Whether the
// continuum is ℵ1, the first size after ℵ0, is the continuum hypothesis, which the usual axioms
// (ZFC) neither prove nor refute (Gödel 1940, Cohen 1963), so the continuum is named as a beth,
// where it is exact, and not as an aleph.
//
// A cardinal is an ordinal (Ordinal) that forgets the order inside the set. The sizes in their own
// order are 0, 1, 2, ... and then the beths, so one ordinal gives the position of a size in that
// order: a count n sits at n, and the beth of index b at ω + b. The index is itself an ordinal, so
// beth ω, the first size above every beth of a finite index, has a position of its own at ω·2.
// Every position is some size, so the value C# makes without a constructor, position 0, is the size
// of the empty set.
//
// The arithmetic is ZFC's, with choice: a sum or product of two sizes, either infinite, is the
// larger of them (a product with zero is zero), so ℵ0 + 1 = 1 + ℵ0 = ℵ0. Adding one element to an
// infinite set does not change its size, which is where cardinals part from ordinals: ω + 1 is a
// longer order than ω, though both have ℵ0 elements.
/// <summary>
/// A cardinal number: a finite count, or an infinite beth number such as ℵ0 or the continuum.
/// </summary>
public readonly record struct Cardinal : IComparable<Cardinal>
{
    private const string PowerTooLargeMessage = "2 to this count does not fit a long.";
    private const string FiniteFormat = "Cardinal {{ Count = {0} }}";
    private const string BethFormat = "Cardinal {{ BethIndex = {0} }}";
    private const string OmegasFormat = "\u03c9\u00b7{0}";
    private const string OmegasAndMoreFormat = "\u03c9\u00b7{0}+{1}";

    // The largest power of two a long holds, read from long's own largest value: 2^62.
    private static readonly int LargestPowerOfTwoExponent = (int)long.Log2(long.MaxValue);

    // Where the size stands in the order of sizes: the count itself, or ω plus the beth index.
    private readonly Ordinal _position;

    private Cardinal(Ordinal position) => _position = position;

    /// <summary>Gets ℵ0, the size of the naturals, the smallest infinite cardinal.</summary>
    public static Cardinal AlephNull { get; } = Beth(0);

    /// <summary>Gets the continuum, 2 to the power ℵ0, the size of the reals.</summary>
    public static Cardinal Continuum { get; } = Beth(1);

    /// <summary>Gets a value indicating whether the cardinal is a finite count.</summary>
    public bool IsFinite => _position.IsFinite;

    private bool IsZero => _position == Ordinal.Zero;

    /// <summary>The size of a finite set.</summary>
    /// <param name="count">The number of elements, at least zero.</param>
    /// <returns>The finite cardinal.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="count"/> is negative.
    /// </exception>
    public static Cardinal Finite(long count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return new(Ordinal.Finite(count));
    }

    /// <summary>
    /// The beth number of a finite index: ℵ0 at 0, and each next one 2 to the previous one's power.
    /// </summary>
    /// <param name="index">The beth index, at least zero.</param>
    /// <returns>The infinite cardinal.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="index"/> is negative.
    /// </exception>
    public static Cardinal Beth(long index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        return Beth(Ordinal.Finite(index));
    }

    /// <summary>The beth number of an index that may itself be infinite, such as beth ω.</summary>
    /// <param name="index">The beth index as an ordinal.</param>
    /// <returns>The infinite cardinal at ω + <paramref name="index"/>.</returns>
    public static Cardinal Beth(Ordinal index) => new(Ordinal.Omega.Plus(index));

    /// <summary>Reads the count of a finite cardinal.</summary>
    /// <param name="count">The number of elements, or 0 when the cardinal is infinite.</param>
    /// <returns>True when the cardinal is a finite count.</returns>
    public bool TryGetCount(out long count)
    {
        count = IsFinite ? _position.FinitePart : 0;

        return IsFinite;
    }

    /// <summary>Reads the beth index of an infinite cardinal: 0 for ℵ0, 1 for the continuum.</summary>
    /// <param name="index">The beth index, or 0 when the cardinal is finite.</param>
    /// <returns>True when the cardinal is infinite.</returns>
    public bool TryGetBethIndex(out Ordinal index)
    {
        // A beth stands at ω plus its index, so the index is the position less one copy of ω.
        index = IsFinite ? Ordinal.Zero : Ordinal.Of(_position.OmegaCoefficient - 1, _position.FinitePart);

        return !IsFinite;
    }

    /// <summary>The size of the union of two disjoint sets of these sizes.</summary>
    /// <param name="other">The other set's size.</param>
    /// <returns>The finite sum, or the larger size when either is infinite.</returns>
    public Cardinal Plus(Cardinal other)
    {
        if (IsFinite && other.IsFinite)
        {
            return Finite(checked(_position.FinitePart + other._position.FinitePart));
        }

        return Max(this, other);
    }

    /// <summary>The size of the set of pairs drawn from two sets of these sizes.</summary>
    /// <param name="other">The other set's size.</param>
    /// <returns>The finite product; zero when either is zero; otherwise the larger size.</returns>
    public Cardinal Times(Cardinal other)
    {
        if (IsFinite && other.IsFinite)
        {
            return Finite(checked(_position.FinitePart * other._position.FinitePart));
        }

        if (IsZero || other.IsZero)
        {
            return Finite(0);
        }

        return Max(this, other);
    }

    /// <summary>The size of the set of all subsets of a set of this size, 2 to its power.</summary>
    /// <returns>
    /// 2 to the count for a finite cardinal; the next beth number for an infinite one.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// 2 to a finite count does not fit a long.
    /// </exception>
    public Cardinal PowerSet()
    {
        if (!IsFinite)
        {
            // The next size up is the next position, whatever the index is: beth ω's power set is
            // beth ω + 1, which no index of a finite beth reaches.
            return new(_position.Successor());
        }

        if (_position.FinitePart > LargestPowerOfTwoExponent)
        {
            throw new InvalidOperationException(PowerTooLargeMessage);
        }

        return Finite(1L << (int)_position.FinitePart);
    }

    /// <summary>Compares two sizes: every finite cardinal is below every infinite one.</summary>
    /// <param name="other">The size to compare with.</param>
    /// <returns>Negative, zero or positive as this size is smaller, equal or larger.</returns>
    public int CompareTo(Cardinal other) => _position.CompareTo(other._position);

    // A size is read as a count or as a beth, so the cardinal prints the one that holds. An index
    // past every finite one prints as the ordinal it is.
    /// <inheritdoc/>
    public override string ToString()
    {
        if (TryGetCount(out var count))
        {
            return string.Format(CultureInfo.InvariantCulture, FiniteFormat, count);
        }

        TryGetBethIndex(out var index);

        return string.Format(CultureInfo.InvariantCulture, BethFormat, TextOf(index));
    }

    // An index of its own order prints in Cantor normal form, so that beth \u03c9 is told from beth 1.
    private static string TextOf(Ordinal index)
    {
        if (index.IsFinite)
        {
            return index.FinitePart.ToString(CultureInfo.InvariantCulture);
        }

        return string.Format(
            CultureInfo.InvariantCulture,
            index.FinitePart == 0 ? OmegasFormat : OmegasAndMoreFormat,
            index.OmegaCoefficient,
            index.FinitePart);
    }

    private static Cardinal Max(Cardinal first, Cardinal second)
    {
        var isFirstLarger = first.CompareTo(second) >= 0;

        return isFirstLarger ? first : second;
    }
}
