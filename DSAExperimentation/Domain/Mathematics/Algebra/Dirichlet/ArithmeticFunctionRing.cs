using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Dirichlet;

// Arithmetic functions under pointwise addition and Dirichlet convolution form the ring ICommutativeRing
// over a scalar commutative ring: Identity is the zero function, One is epsilon (1 at argument 1, zero
// elsewhere), Combine adds pointwise, Invert negates pointwise, and Multiply convolves:
// (f * g)(n) = sum_{d | n} f(d) g(n/d). The finite support makes the pair sum finite.
/// <summary>The commutative ring of finitely supported arithmetic functions under Dirichlet convolution.</summary>
/// <typeparam name="TElement">The scalar ring's value type.</typeparam>
/// <typeparam name="TScalarRing">The scalar commutative ring witness.</typeparam>
public readonly struct ArithmeticFunctionRing<TElement, TScalarRing> : ICommutativeRing<ArithmeticFunction<TElement>>
    where TElement : notnull
    where TScalarRing : struct, ICommutativeRing<TElement>
{
    private static readonly EqualityComparer<TElement> IdentityComparer = EqualityComparer<TElement>.Default;

    /// <inheritdoc/>
    public static ArithmeticFunction<TElement> Identity => new([]);

    /// <inheritdoc/>
    public static ArithmeticFunction<TElement> One => new([new KeyValuePair<int, TElement>(1, TScalarRing.One)]);

    /// <inheritdoc/>
    public static ArithmeticFunction<TElement> Combine(
        ArithmeticFunction<TElement> left, ArithmeticFunction<TElement> right)
    {
        var sum = ValuesOf(left);

        foreach (var (argument, value) in right.Entries)
        {
            var combined = TScalarRing.Combine(sum.GetValueOrDefault(argument, TScalarRing.Identity), value);
            SetIfNonZero(sum, argument, combined);
        }

        return new(sum);
    }

    /// <inheritdoc/>
    public static ArithmeticFunction<TElement> Invert(ArithmeticFunction<TElement> value) =>
        new(value.Entries.Select(entry => new KeyValuePair<int, TElement>(entry.Key, TScalarRing.Invert(entry.Value))));

    /// <inheritdoc/>
    public static ArithmeticFunction<TElement> Multiply(
        ArithmeticFunction<TElement> left, ArithmeticFunction<TElement> right)
    {
        var product = new SortedDictionary<int, TElement>();
        var leftEntries = left.Entries;
        var rightEntries = right.Entries;

        for (var first = 0; first < leftEntries.Count; first++)
        {
            for (var second = 0; second < rightEntries.Count; second++)
            {
                var argument = leftEntries[first].Key * rightEntries[second].Key;
                var term = TScalarRing.Multiply(leftEntries[first].Value, rightEntries[second].Value);
                var combined = TScalarRing.Combine(product.GetValueOrDefault(argument, TScalarRing.Identity), term);
                SetIfNonZero(product, argument, combined);
            }
        }

        return new(product);
    }

    private static SortedDictionary<int, TElement> ValuesOf(ArithmeticFunction<TElement> function)
    {
        var values = new SortedDictionary<int, TElement>();

        foreach (var (argument, value) in function.Entries)
        {
            values[argument] = value;
        }

        return values;
    }

    private static void SetIfNonZero(SortedDictionary<int, TElement> values, int argument, TElement value)
    {
        if (IdentityComparer.Equals(value, TScalarRing.Identity))
        {
            values.Remove(argument);
        }
        else
        {
            values[argument] = value;
        }
    }
}
