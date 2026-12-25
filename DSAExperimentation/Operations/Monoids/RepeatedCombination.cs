namespace DSAExperimentation.Operations.Monoids;

// A value combined with itself n times: a power under multiplication, a multiple under addition, a walk of n steps under
// composition. Because the operation may be regrouped, the copies are taken in pairs, then in pairs of pairs, and those
// the binary digits of n name are combined. That is at most 2·log2(n) combinations instead of n.
//
// It is what IIntegerModule.Scale has to equal, for a type that knows no quicker way.
//
// A rounded operation may be regrouped too. Each combination adds its error to those of the two values it takes, so the
// result is off by no more than n − 1 roundings, as it would be one copy at a time.
/// <summary>Combines many copies of one element, in a number of steps that grows with the logarithm of how many.</summary>
public static class RepeatedCombination
{
    /// <summary>Combines a number of copies of an element of a monoid.</summary>
    /// <typeparam name="TMonoid">The operation and its identity.</typeparam>
    /// <typeparam name="Element">The value combined.</typeparam>
    /// <param name="value">The element.</param>
    /// <param name="count">How many copies, 0 or more.</param>
    /// <returns>The copies combined, the identity for 0 of them.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The count is negative.</exception>
    public static Element Of<TMonoid, Element>(Element value, long count)
        where TMonoid : struct, IRoundedMonoid<Element> =>
        Of(value, count, TMonoid.Identity, default(OperationOf<TMonoid, Element>));

    /// <summary>Combines a number of copies of an element under an operation given as a value.</summary>
    /// <typeparam name="Element">The value combined.</typeparam>
    /// <typeparam name="TOperation">The operation, which may be regrouped freely.</typeparam>
    /// <param name="value">The element.</param>
    /// <param name="count">How many copies, 0 or more.</param>
    /// <param name="identity">What the operation leaves every element unchanged with.</param>
    /// <param name="operation">The operation.</param>
    /// <returns>The copies combined, the identity for 0 of them.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The count is negative.</exception>
    public static Element Of<Element, TOperation>(Element value, long count, Element identity, TOperation operation)
        where TOperation : struct, IBinaryOperation<Element>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var result = identity;

        while (count > 0)
        {
            if ((count & 1) == 1)
            {
                result = operation.Combine(result, value);
            }

            count >>= 1;

            // Doubled only while a later digit uses it, so no value larger than the answer needs is ever made.
            if (count > 0)
            {
                value = operation.Combine(value, value);
            }
        }

        return result;
    }

    private readonly struct OperationOf<TMonoid, Element> : IBinaryOperation<Element>
        where TMonoid : struct, IRoundedMonoid<Element>
    {
        public Element Combine(Element left, Element right) => TMonoid.Combine(left, right);
    }
}
