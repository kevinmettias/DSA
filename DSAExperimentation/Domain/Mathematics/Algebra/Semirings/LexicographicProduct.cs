namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// Two selective semirings composed lexicographically: a pair is chosen by its first component, and only
// a tie there is settled by the second; extending multiplies each component. Over min-plus x min-plus
// with edge values (weight, 1) a path search finds the shortest distance and, among the shortest paths,
// the fewest edges - a tie-break composed from two algebras rather than written into a search. The
// review's algebra discussion names product algebras; this is the one that keeps selectivity, so every
// selective-semiring consumer (SemiringPathSearch, SemiringOrder) accepts it unchanged.
//
// A pair with either component at its semiring's Zero is no path at all, so Multiply collapses it to the
// pair Zero: a saturated min-plus distance with a finite hop count must not read as a path. The
// product's elements are therefore the pairs with neither component Zero, and the pair Zero itself;
// Add and Multiply never leave that set. The product
// is a semiring when the first semiring's Multiply is cancellative on the values in use (min-plus over
// finite distances is: a + c = b + c gives a = b); the law tests check the pairs this library ships.
//
// So the first semiring has to be exact, and only the first. Rounding loses cancellation: over doubles 1 + 1e-17 and
// 1 + 2e-17 are both 1, so a longer path ties with a shorter one, and the second component then decides a tie that is
// not there. The second component decides nothing after it, so there a rounded value is off by a little and no more.
/// <summary>The lexicographic product of two selective semirings: chosen by the first component, ties by the second.</summary>
/// <typeparam name="TFirst">The semiring that decides first, whose laws are exact.</typeparam>
/// <typeparam name="TSecond">The semiring that settles a tie in the first.</typeparam>
/// <typeparam name="First">The first component's value type.</typeparam>
/// <typeparam name="Second">The second component's value type.</typeparam>
public readonly struct LexicographicProduct<TFirst, TSecond, First, Second> : ISelectiveSemiring<(First First, Second Second)>
    where TFirst : struct, ISelectiveSemiring<First>, ISemiring<First>
    where TSecond : struct, ISelectiveSemiring<Second>
{
    /// <summary>Both components' Zero: no path.</summary>
    public static (First First, Second Second) Zero => (TFirst.Zero, TSecond.Zero);

    /// <summary>Both components' One: the empty path.</summary>
    public static (First First, Second Second) One => (TFirst.One, TSecond.One);

    /// <summary>0: choosing gives back one of the two pairs.</summary>
    public static double AddRoundoff => 0;

    /// <summary>The second component's rounding, since the first has none.</summary>
    public static double MultiplyRoundoff => TSecond.MultiplyRoundoff;

    /// <summary>The pair the first component selects, or on a tie there, the pair the second selects.</summary>
    /// <param name="left">One pair.</param>
    /// <param name="right">The other pair.</param>
    /// <returns>The selected pair, one of the two.</returns>
    public static (First First, Second Second) Add((First First, Second Second) left, (First First, Second Second) right)
    {
        if (!EqualityComparer<First>.Default.Equals(left.First, right.First))
        {
            return EqualityComparer<First>.Default.Equals(TFirst.Add(left.First, right.First), left.First) ? left : right;
        }

        return EqualityComparer<Second>.Default.Equals(TSecond.Add(left.Second, right.Second), left.Second) ? left : right;
    }

    /// <summary>Each component extended by its own semiring, or Zero when either component is no path.</summary>
    /// <param name="left">The pair extended.</param>
    /// <param name="right">The pair it is extended by.</param>
    /// <returns>The extended pair.</returns>
    public static (First First, Second Second) Multiply((First First, Second Second) left, (First First, Second Second) right)
    {
        var first = TFirst.Multiply(left.First, right.First);
        var second = TSecond.Multiply(left.Second, right.Second);

        return EqualityComparer<First>.Default.Equals(first, TFirst.Zero) || EqualityComparer<Second>.Default.Equals(second, TSecond.Zero)
            ? Zero
            : (first, second);
    }
}
