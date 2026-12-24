namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

// A finite group whose elements and operation are known only at run time, such as the symmetries of a lattice whose size
// is a constructor argument. IGroup is the contract where the group is fixed by a type. Nothing here assumes the laws:
// SatisfiesLaws checks them by trying every element, which takes the cube of the group's order.
/// <summary>A finite set of elements and an operation on them, offered as a group.</summary>
/// <typeparam name="TElement">The elements' type.</typeparam>
/// <param name="Elements">Every element, each once.</param>
/// <param name="Combine">The operation.</param>
public sealed record FiniteGroup<TElement>(IReadOnlyList<TElement> Elements, Func<TElement, TElement, TElement> Combine)
    where TElement : notnull
{
    /// <summary>Tells whether the elements form a group under the operation.</summary>
    /// <returns>
    /// <see langword="true"/> when no element repeats, products stay inside, the operation associates, and there is an
    /// identity under which every element has an inverse.
    /// </returns>
    public bool SatisfiesLaws()
    {
        var members = Elements.ToHashSet();

        return members.Count == Elements.Count
            && Elements.All(left => Elements.All(right => members.Contains(Combine(left, right))))
            && Elements.All(first => Elements.All(second => Elements.All(third => Associates(first, second, third))))
            && Elements.Any(IsIdentityWithInverses);
    }

    private bool Associates(TElement first, TElement second, TElement third) =>
        Combine(Combine(first, second), third).Equals(Combine(first, Combine(second, third)));

    private bool IsIdentityWithInverses(TElement candidate) =>
        Elements.All(element => Combine(candidate, element).Equals(element) && Combine(element, candidate).Equals(element))
        && Elements.All(element => Elements.Any(inverse => Combine(element, inverse).Equals(candidate)));

    /// <summary>Tells whether a map carries this group's products to another's.</summary>
    /// <typeparam name="TTarget">The other group's elements.</typeparam>
    /// <param name="target">The other group.</param>
    /// <param name="map">The map, defined on every element of this one.</param>
    /// <returns><see langword="true"/> when it lands in the other group and respects both operations.</returns>
    public bool IsHomomorphismTo<TTarget>(FiniteGroup<TTarget> target, Func<TElement, TTarget> map)
        where TTarget : notnull
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(map);
        var members = target.Elements.ToHashSet();

        return Elements.All(element => members.Contains(map(element)))
            && Elements.All(left => Elements.All(right => map(Combine(left, right)).Equals(target.Combine(map(left), map(right)))));
    }
}
