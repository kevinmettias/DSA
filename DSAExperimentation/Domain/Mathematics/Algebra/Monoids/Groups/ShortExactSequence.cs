namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

// 1 -> N -> G -> Q -> 1: G is an extension of Q by N. The first map is an injective homomorphism, the second a surjective
// one, and what the second sends to Q's identity is exactly the first one's image, which is therefore normal in G with
// quotient Q. The three groups' own laws are the caller's to have (FiniteGroup.SatisfiesLaws).
/// <summary>Short exact sequences of finite groups.</summary>
public static class ShortExactSequence
{
    /// <summary>Tells whether two maps between three groups make a short exact sequence.</summary>
    /// <typeparam name="TKernel">The kernel's elements.</typeparam>
    /// <typeparam name="TElement">The extension's elements.</typeparam>
    /// <typeparam name="TQuotient">The quotient's elements.</typeparam>
    /// <param name="kernel">The group N the sequence starts from.</param>
    /// <param name="extension">The group G in the middle.</param>
    /// <param name="quotient">The group Q the sequence ends at.</param>
    /// <param name="inclusion">The map from N into G.</param>
    /// <param name="projection">The map from G onto Q.</param>
    /// <returns><see langword="true"/> when the sequence is exact at each of the three groups.</returns>
    public static bool IsExact<TKernel, TElement, TQuotient>(
        FiniteGroup<TKernel> kernel,
        FiniteGroup<TElement> extension,
        FiniteGroup<TQuotient> quotient,
        Func<TKernel, TElement> inclusion,
        Func<TElement, TQuotient> projection)
        where TKernel : notnull
        where TElement : notnull
        where TQuotient : notnull
    {
        ArgumentNullException.ThrowIfNull(kernel);
        ArgumentNullException.ThrowIfNull(extension);
        ArgumentNullException.ThrowIfNull(quotient);

        if (!kernel.IsHomomorphismTo(extension, inclusion) || !extension.IsHomomorphismTo(quotient, projection))
        {
            return false;
        }

        var image = kernel.Elements.Select(inclusion).ToHashSet();

        // Exact at N, where nothing is lost; at Q, where everything is reached; and at G, where the image is the kernel.
        return image.Count == kernel.Elements.Count
            && extension.Elements.Select(projection).Distinct().Count() == quotient.Elements.Count
            && image.SetEquals(extension.Elements.Where(element => IsIdentity(quotient, projection(element))));
    }

    // In a group the identity is the only element that is its own square.
    private static bool IsIdentity<TElement>(FiniteGroup<TElement> group, TElement element)
        where TElement : notnull =>
        group.Combine(element, element).Equals(element);
}
