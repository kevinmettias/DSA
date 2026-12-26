using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Operations.Modules.Free;

// The module that knows nothing about its basis but that the elements are different. That is why it is easy to map out of:
// a linear map is known as soon as it is known where the basis elements go, and they may go anywhere. Extend is that map. A
// map that is linear in each of two arguments is known by where the pairs go, and ExtendBilinearly is that one, for values
// that are themselves multiples of basis elements. Every algebra whose elements are finite sums gets its product this way:
// from the product of two basis elements, and nothing else about the algebra has to be written.
//
// The coefficients have to be compared with zero, so the ring must write zero in one way only.
/// <summary>The free module over a commutative ring: finite sums of basis elements with coefficients.</summary>
/// <typeparam name="Basis">The basis elements, compared by their own equality.</typeparam>
/// <typeparam name="Element">The coefficients.</typeparam>
/// <typeparam name="TRing">The ring of the coefficients.</typeparam>
public readonly struct FreeModule<Basis, Element, TRing> : IModule<FormalSum<Basis, Element>, Element>
    where Basis : notnull
    where TRing : struct, ICommutativeRing<Element>
{
    /// <summary>The sum without terms.</summary>
    public static FormalSum<Basis, Element> Identity { get; } = new([]);

    /// <summary>One basis element, taken once.</summary>
    /// <param name="basis">The basis element.</param>
    /// <returns>The sum with that term alone.</returns>
    public static FormalSum<Basis, Element> Of(Basis basis) => Sum((TRing.One, basis));

    /// <summary>Adds up terms, of which several may have the same basis element.</summary>
    /// <param name="terms">The terms.</param>
    /// <returns>Their sum.</returns>
    public static FormalSum<Basis, Element> Sum(params IEnumerable<(Element Coefficient, Basis Basis)> terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        return Added([], terms);
    }

    /// <summary>The coefficient of a basis element, which is zero when the sum has no such term.</summary>
    /// <param name="value">The sum.</param>
    /// <param name="basis">The basis element.</param>
    /// <returns>Its coefficient.</returns>
    public static Element CoefficientOf(FormalSum<Basis, Element> value, Basis basis)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Terms.TryGetValue(basis, out var coefficient) ? coefficient : TRing.Identity;
    }

    /// <summary>The sum of two sums.</summary>
    /// <param name="left">The first sum.</param>
    /// <param name="right">The second sum.</param>
    /// <returns>Both together.</returns>
    public static FormalSum<Basis, Element> Combine(FormalSum<Basis, Element> left, FormalSum<Basis, Element> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return Added(new(left.Terms), right.Terms.Select(term => (term.Value, term.Key)));
    }

    /// <summary>The sum with every coefficient negated.</summary>
    /// <param name="value">The sum.</param>
    /// <returns>What gives zero together with it.</returns>
    public static FormalSum<Basis, Element> Invert(FormalSum<Basis, Element> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Sum(value.Terms.Select(term => (TRing.Invert(term.Value), term.Key)));
    }

    /// <summary>The sum with every coefficient multiplied.</summary>
    /// <param name="value">The sum.</param>
    /// <param name="scalar">The factor.</param>
    /// <returns>The multiple of the sum.</returns>
    public static FormalSum<Basis, Element> Scale(FormalSum<Basis, Element> value, Element scalar)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Sum(value.Terms.Select(term => (TRing.Multiply(scalar, term.Value), term.Key)));
    }

    /// <summary>The one linear map with the given values on the basis, applied to a sum.</summary>
    /// <typeparam name="Target">The elements of the module that the map goes to.</typeparam>
    /// <typeparam name="TModule">That module.</typeparam>
    /// <param name="value">The sum.</param>
    /// <param name="image">Where each basis element goes.</param>
    /// <returns>Where the sum goes.</returns>
    public static Target Extend<Target, TModule>(FormalSum<Basis, Element> value, Func<Basis, Target> image)
        where TModule : struct, IModule<Target, Element>
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(image);
        return value.Terms.Aggregate(
            TModule.Identity, (sum, term) => TModule.Combine(sum, TModule.Scale(image(term.Key), term.Value)));
    }

    // The values are single terms and not sums, because in every algebra here two basis elements have such a product, and a
    // sum for each pair would be made only to be taken apart.
    /// <summary>The one map linear in each argument with the given values on pairs of basis elements, applied to two sums.</summary>
    /// <typeparam name="Left">The basis of the first sum.</typeparam>
    /// <typeparam name="Right">The basis of the second sum.</typeparam>
    /// <param name="left">The first sum.</param>
    /// <param name="right">The second sum.</param>
    /// <param name="image">Where each pair goes: a multiple of one basis element, and the multiple may be zero.</param>
    /// <returns>Where the two sums go.</returns>
    public static FormalSum<Basis, Element> ExtendBilinearly<Left, Right>(
        FormalSum<Left, Element> left, FormalSum<Right, Element> right, Func<Left, Right, (Element Coefficient, Basis Basis)> image)
        where Left : notnull
        where Right : notnull
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ArgumentNullException.ThrowIfNull(image);
        return Sum(
            from first in left.Terms
            from second in right.Terms
            let term = image(first.Key, second.Key)
            select (TRing.Multiply(TRing.Multiply(first.Value, second.Value), term.Coefficient), term.Basis));
    }

    private static FormalSum<Basis, Element> Added(
        Dictionary<Basis, Element> sums, IEnumerable<(Element Coefficient, Basis Basis)> terms)
    {
        foreach (var (coefficient, basis) in terms)
        {
            var sum = TRing.Combine(sums.TryGetValue(basis, out var before) ? before : TRing.Identity, coefficient);

            if (EqualityComparer<Element>.Default.Equals(sum, TRing.Identity))
            {
                sums.Remove(basis);
            }
            else
            {
                sums[basis] = sum;
            }
        }

        return new(sums);
    }
}
