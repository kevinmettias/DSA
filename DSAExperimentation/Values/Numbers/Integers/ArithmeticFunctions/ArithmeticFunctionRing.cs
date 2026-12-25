using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Values.Numbers.Integers.ArithmeticFunctions;

// Arithmetic functions under pointwise addition and Dirichlet convolution form the ring ICommutativeRing
// over a scalar commutative ring: Identity is the zero function, One is epsilon (1 at argument 1, zero
// elsewhere), Combine adds pointwise, Invert negates pointwise, and Multiply convolves:
// (f * g)(n) = sum_{d | n} f(d) g(n/d). The finite support makes the pair sum finite.
/// <summary>The commutative ring of finitely supported arithmetic functions under Dirichlet convolution.</summary>
/// <typeparam name="TElement">The scalar ring's value type.</typeparam>
/// <typeparam name="TScalarRing">The scalar commutative ring witness.</typeparam>
public readonly struct ArithmeticFunctionRing<TElement, TScalarRing> : ICommutativeRing<ArithmeticFunction<TElement, TScalarRing>>
    where TElement : notnull
    where TScalarRing : struct, ICommutativeRing<TElement>
{
    /// <inheritdoc/>
    public static ArithmeticFunction<TElement, TScalarRing> Identity => new([]);

    /// <inheritdoc/>
    public static ArithmeticFunction<TElement, TScalarRing> One => new([new KeyValuePair<int, TElement>(1, TScalarRing.One)]);

    /// <inheritdoc/>
    public static ArithmeticFunction<TElement, TScalarRing> Combine(
        ArithmeticFunction<TElement, TScalarRing> left, ArithmeticFunction<TElement, TScalarRing> right)
    {
        var sum = new Dictionary<int, TElement>(left.Entries);

        foreach (var (argument, value) in right.Entries)
        {
            sum[argument] = TScalarRing.Combine(sum.GetValueOrDefault(argument, TScalarRing.Identity), value);
        }

        return new(sum);
    }

    /// <inheritdoc/>
    public static ArithmeticFunction<TElement, TScalarRing> Invert(ArithmeticFunction<TElement, TScalarRing> value) =>
        new(value.Entries.Select(entry => new KeyValuePair<int, TElement>(entry.Key, TScalarRing.Invert(entry.Value))));

    /// <inheritdoc/>
    /// <exception cref="OverflowException">Two arguments have a product past the largest argument, <see cref="int.MaxValue"/>.</exception>
    public static ArithmeticFunction<TElement, TScalarRing> Multiply(
        ArithmeticFunction<TElement, TScalarRing> left, ArithmeticFunction<TElement, TScalarRing> right)
    {
        var product = new Dictionary<int, TElement>();
        var rightEntries = right.Entries;

        foreach (var (first, leftValue) in left.Entries)
        {
            foreach (var (second, rightValue) in rightEntries)
            {
                var argument = checked(first * second);
                var term = TScalarRing.Multiply(leftValue, rightValue);
                product[argument] = TScalarRing.Combine(product.GetValueOrDefault(argument, TScalarRing.Identity), term);
            }
        }

        return new(product);
    }
}
