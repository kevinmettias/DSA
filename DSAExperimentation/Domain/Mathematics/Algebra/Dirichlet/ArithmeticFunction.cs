namespace DSAExperimentation.Domain.Mathematics.Algebra.Dirichlet;

// A finitely supported arithmetic function N+ -> T: positive integer arguments map to values, and
// arguments outside the finite support are absent (the scalar ring's zero). Entries are kept in
// ascending argument order; equality compares the finite support and values structurally, so ring
// witnesses can use arithmetic functions as ordinary values.
/// <summary>A finitely supported function from positive integers to a ring's value type.</summary>
/// <typeparam name="TElement">The value type of the scalar ring.</typeparam>
public sealed class ArithmeticFunction<TElement> : IEquatable<ArithmeticFunction<TElement>>
    where TElement : notnull
{
    private readonly SortedDictionary<int, TElement> _values;

    /// <summary>Builds an arithmetic function from its finite entries.</summary>
    /// <param name="entries">The positive arguments and values; keys must be positive.</param>
    /// <exception cref="ArgumentOutOfRangeException">An argument is not positive.</exception>
    public ArithmeticFunction(IEnumerable<KeyValuePair<int, TElement>> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        _values = [];

        foreach (var (argument, value) in entries)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(argument);
            _values[argument] = value;
        }
    }

    /// <summary>The finite entries, in ascending argument order.</summary>
    public IReadOnlyList<KeyValuePair<int, TElement>> Entries => [.. _values];

    /// <summary>Reads the value at an argument when it lies in the finite support.</summary>
    /// <param name="argument">The positive argument.</param>
    /// <param name="value">The value when present.</param>
    /// <returns>True when the argument is in the support.</returns>
    public bool TryGet(int argument, out TElement value) => _values.TryGetValue(argument, out value!);

    /// <inheritdoc/>
    public bool Equals(ArithmeticFunction<TElement>? other)
    {
        if (other is null || _values.Count != other._values.Count)
        {
            return false;
        }

        var equality = EqualityComparer<TElement>.Default;

        foreach (var (argument, value) in _values)
        {
            if (!other._values.TryGetValue(argument, out var otherValue)
                || !equality.Equals(value, otherValue))
            {
                return false;
            }
        }

        return true;
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ArithmeticFunction<TElement> other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var (argument, value) in _values)
        {
            hash.Add(argument);
            hash.Add(value);
        }

        return hash.ToHashCode();
    }
}
