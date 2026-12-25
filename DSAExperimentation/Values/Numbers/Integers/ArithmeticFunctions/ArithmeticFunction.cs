using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Values.Numbers.Integers.ArithmeticFunctions;

// A finitely supported arithmetic function N+ -> T: positive integer arguments map to values, and
// arguments outside the finite support have the scalar ring's zero. The ring is part of the type because its
// zero decides the support: an entry of 0 is dropped, so two functions are equal exactly when they agree
// everywhere. Entries are kept in ascending argument order.
/// <summary>A finitely supported function from positive integers to a ring's value type.</summary>
/// <typeparam name="TElement">The value type of the scalar ring.</typeparam>
/// <typeparam name="TScalarRing">The scalar ring witness, whose additive identity is the value outside the support.</typeparam>
public sealed class ArithmeticFunction<TElement, TScalarRing> : IEquatable<ArithmeticFunction<TElement, TScalarRing>>
    where TElement : notnull
    where TScalarRing : struct, ICommutativeRing<TElement>
{
    private static readonly EqualityComparer<TElement> Equality = EqualityComparer<TElement>.Default;

    private readonly SortedDictionary<int, TElement> _values;

    /// <summary>Builds an arithmetic function from its finite entries.</summary>
    /// <param name="entries">The positive arguments and values; the last entry of an argument counts.</param>
    /// <exception cref="ArgumentOutOfRangeException">An argument is not positive.</exception>
    public ArithmeticFunction(IEnumerable<KeyValuePair<int, TElement>> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        _values = [];

        foreach (var (argument, value) in entries)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(argument);

            if (Equality.Equals(value, TScalarRing.Identity))
            {
                _values.Remove(argument);
            }
            else
            {
                _values[argument] = value;
            }
        }
    }

    /// <summary>The nonzero entries, in ascending argument order.</summary>
    public IReadOnlyList<KeyValuePair<int, TElement>> Entries => [.. _values];

    /// <summary>Reads the value at an argument when it lies in the finite support.</summary>
    /// <param name="argument">The positive argument.</param>
    /// <param name="value">The value when present.</param>
    /// <returns>True when the argument is in the support.</returns>
    public bool TryGet(int argument, out TElement value) => _values.TryGetValue(argument, out value!);

    /// <inheritdoc/>
    public bool Equals(ArithmeticFunction<TElement, TScalarRing>? other) =>
        other is not null
        && _values.Count == other._values.Count
        && _values.All(entry => other._values.TryGetValue(entry.Key, out var value) && Equality.Equals(entry.Value, value));

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ArithmeticFunction<TElement, TScalarRing> other && Equals(other);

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
