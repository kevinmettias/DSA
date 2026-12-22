using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Geometry;

// Betweenness is Tarski's ternary order relation B(a,b,c): b lies between a and c. The contract states
// only the ternary relation; OrderBetweenness derives it from U8's partial/total order, so the line's
// order-geometric content is a witness over the existing order contracts rather than a second order.
// The law suite checks weak reflexivity (endpoints), symmetry, identity and transitivity.
/// <summary>A ternary betweenness relation.</summary>
/// <typeparam name="T">The point type.</typeparam>
public interface IBetweenness<T>
{
    /// <summary>Says whether the middle argument lies between the two endpoints.</summary>
    /// <param name="first">The first endpoint.</param>
    /// <param name="middle">The middle point.</param>
    /// <param name="last">The second endpoint.</param>
    /// <returns>True when middle lies between first and last.</returns>
    static abstract bool Between(T first, T middle, T last);
}

/// <summary>Tarski's betweenness law checks: endpoints, symmetry, identity and transitivity.</summary>
public static class BetweennessLaws
{
    /// <summary>Checks the weak endpoint reflexivity law B(a,a,b) and B(a,b,b).</summary>
    /// <typeparam name="T">The point type.</typeparam>
    /// <typeparam name="TBetweenness">The betweenness witness.</typeparam>
    /// <param name="samples">The finite sample points.</param>
    /// <returns>True when each point lies between itself and every sample.</returns>
    public static bool IsWeaklyReflexive<T, TBetweenness>(IReadOnlyList<T> samples)
        where TBetweenness : struct, IBetweenness<T>
    {
        ArgumentNullException.ThrowIfNull(samples);

        foreach (var first in samples)
        {
            foreach (var second in samples)
            {
                if (!TBetweenness.Between(first, first, second)
                    || !TBetweenness.Between(first, second, second))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks symmetry: B(a,b,c) implies B(c,b,a).</summary>
    /// <typeparam name="T">The point type.</typeparam>
    /// <typeparam name="TBetweenness">The betweenness witness.</typeparam>
    /// <param name="samples">The finite sample points.</param>
    /// <returns>True when reversal preserves betweenness.</returns>
    public static bool IsSymmetric<T, TBetweenness>(IReadOnlyList<T> samples)
        where TBetweenness : struct, IBetweenness<T>
    {
        ArgumentNullException.ThrowIfNull(samples);

        foreach (var first in samples)
        {
            foreach (var middle in samples)
            {
                foreach (var last in samples)
                {
                    if (TBetweenness.Between(first, middle, last)
                        && !TBetweenness.Between(last, middle, first))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Checks identity: B(a,b,c) and B(a,c,b) imply b = c.</summary>
    /// <typeparam name="T">The point type.</typeparam>
    /// <typeparam name="TBetweenness">The betweenness witness.</typeparam>
    /// <param name="samples">The finite sample points.</param>
    /// <returns>True when both middle points can only agree.</returns>
    public static bool SatisfiesIdentity<T, TBetweenness>(IReadOnlyList<T> samples)
        where TBetweenness : struct, IBetweenness<T>
    {
        ArgumentNullException.ThrowIfNull(samples);
        var comparer = EqualityComparer<T>.Default;

        foreach (var first in samples)
        {
            foreach (var second in samples)
            {
                foreach (var third in samples)
                {
                    if (TBetweenness.Between(first, second, third)
                        && TBetweenness.Between(first, third, second)
                        && !comparer.Equals(second, third))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Checks Tarski's transitivity: B(a,b,c) and B(b,c,d) imply B(a,b,d) and B(a,c,d).</summary>
    /// <typeparam name="T">The point type.</typeparam>
    /// <typeparam name="TBetweenness">The betweenness witness.</typeparam>
    /// <param name="samples">The finite sample points.</param>
    /// <returns>True when transitivity holds on every quadruple.</returns>
    public static bool IsTransitive<T, TBetweenness>(IReadOnlyList<T> samples)
        where TBetweenness : struct, IBetweenness<T>
    {
        ArgumentNullException.ThrowIfNull(samples);
        var comparer = EqualityComparer<T>.Default;

        foreach (var first in samples)
        {
            foreach (var second in samples)
            {
                foreach (var third in samples)
                {
                    if (!TBetweenness.Between(first, second, third)
                        || comparer.Equals(second, third))
                    {
                        continue;
                    }

                    foreach (var fourth in samples)
                    {
                        if (TBetweenness.Between(second, third, fourth)
                            && (!TBetweenness.Between(first, second, fourth)
                                || !TBetweenness.Between(first, third, fourth)))
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Checks all Tarski betweenness order axioms on the supplied samples.</summary>
    /// <typeparam name="T">The point type.</typeparam>
    /// <typeparam name="TBetweenness">The betweenness witness.</typeparam>
    /// <param name="samples">The finite sample points.</param>
    /// <returns>True when every axiom holds.</returns>
    public static bool SatisfiesTarski<T, TBetweenness>(IReadOnlyList<T> samples)
        where TBetweenness : struct, IBetweenness<T> =>
        IsWeaklyReflexive<T, TBetweenness>(samples)
        && IsSymmetric<T, TBetweenness>(samples)
        && SatisfiesIdentity<T, TBetweenness>(samples)
        && IsTransitive<T, TBetweenness>(samples);
}

/// <summary>The natural total order on integers, a U8 order witness.</summary>
public readonly struct NaturalIntegerOrder : ITotalOrder<int>
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual(int left, int right) => left <= right;
}

/// <summary>Betweenness on a line derived from a U8 order witness.</summary>
/// <typeparam name="TOrder">The order witness.</typeparam>
/// <typeparam name="T">The point type.</typeparam>
public readonly struct OrderBetweenness<TOrder, T> : IBetweenness<T>
    where TOrder : struct, IPartialOrder<T>
{
    /// <inheritdoc/>
    public static bool Between(T first, T middle, T last) =>
        (TOrder.LessThanOrEqual(first, middle) && TOrder.LessThanOrEqual(middle, last))
        || (TOrder.LessThanOrEqual(last, middle) && TOrder.LessThanOrEqual(middle, first));
}
