using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Operations.Semirings.Rings.Polynomials;

// Dividing by several polynomials can leave different remainders, depending on which of them is used when. It leaves one
// remainder only when the polynomials are a Gröbner basis: when the leading term of everything they generate is divisible by
// a leading term of theirs. Two of them can spoil that only where their leading terms are made equal and cancel. Buchberger's
// algorithm divides every such difference, adds the remainder to the list when there is one, and stops when none is left. It
// does stop, because each added leading monomial is a multiple of none before it, and there is no endless list of those.
/// <summary>Division by several polynomials in several variables, and the lists for which it has one answer.</summary>
/// <typeparam name="Element">The coefficients.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
/// <typeparam name="TOrder">Which term of a polynomial leads.</typeparam>
public static class GroebnerBasis<Element, TField, TOrder>
    where TField : struct, IField<Element>
    where TOrder : struct, IMonomialOrder
{
    /// <summary>Finds a Gröbner basis of what some polynomials generate.</summary>
    /// <param name="generators">The polynomials.</param>
    /// <returns>Polynomials with leading coefficient 1 that generate the same ideal.</returns>
    public static IReadOnlyList<FormalSum<Monomial, Element>> Compute(IReadOnlyList<FormalSum<Monomial, Element>> generators)
    {
        var basis = Divisors(generators);
        var pairs = new Queue<(int First, int Second)>(
            from second in Enumerable.Range(0, basis.Count)
            from first in Enumerable.Range(0, second)
            select (first, second));

        while (pairs.TryDequeue(out var pair))
        {
            foreach (var added in Divisors([Remainder(Difference(basis[pair.First], basis[pair.Second]), basis)]))
            {
                foreach (var index in Enumerable.Range(0, basis.Count))
                {
                    pairs.Enqueue((index, basis.Count));
                }

                basis.Add(added);
            }
        }

        return [.. basis.Select(divisor => divisor.Polynomial)];
    }

    /// <summary>Takes multiples of some polynomials away from another one until no term can be removed that way.</summary>
    /// <param name="polynomial">The polynomial to divide.</param>
    /// <param name="basis">The polynomials to divide by.</param>
    /// <returns>
    /// A remainder none of whose terms is divisible by a leading term of <paramref name="basis"/>; when the basis is a
    /// Gröbner basis, it is the only one.
    /// </returns>
    public static FormalSum<Monomial, Element> Reduce(
        FormalSum<Monomial, Element> polynomial, IReadOnlyList<FormalSum<Monomial, Element>> basis)
    {
        ArgumentNullException.ThrowIfNull(polynomial);
        return Remainder(polynomial, Divisors(basis));
    }

    // Divides each polynomial by its leading coefficient, and leaves out the zero polynomial, which divides nothing.
    private static List<Divisor> Divisors(IReadOnlyList<FormalSum<Monomial, Element>> polynomials)
    {
        ArgumentNullException.ThrowIfNull(polynomials);
        return
        [
            .. from polynomial in polynomials
               where polynomial.Terms.Count > 0
               let lead = Lead(polynomial)
               select new Divisor(Times(polynomial, TField.MultiplicativeInverse(polynomial.Terms[lead]), Monomial.Identity), lead),
        ];
    }

    private static FormalSum<Monomial, Element> Remainder(FormalSum<Monomial, Element> polynomial, List<Divisor> basis)
    {
        var (left, kept) = (polynomial, FreeModule<Monomial, Element, TField>.Identity);

        while (left.Terms.Count > 0)
        {
            var lead = Lead(left);
            var leading = FreeModule<Monomial, Element, TField>.Sum((left.Terms[lead], lead));
            var index = basis.FindIndex(divisor => divisor.Lead.Divides(lead));

            if (index < 0)
            {
                kept = FreeModule<Monomial, Element, TField>.Combine(kept, leading);
            }

            left = Minus(left, index < 0 ? leading : Times(basis[index].Polynomial, left.Terms[lead], lead.Over(basis[index].Lead)));
        }

        return kept;
    }

    // Both are multiplied up to the smallest monomial that their leading ones divide, so that the leading terms cancel.
    private static FormalSum<Monomial, Element> Difference(Divisor first, Divisor second)
    {
        var common = Monomial.LeastCommonMultiple(first.Lead, second.Lead);
        return Minus(
            Times(first.Polynomial, TField.One, common.Over(first.Lead)),
            Times(second.Polynomial, TField.One, common.Over(second.Lead)));
    }

    private static Monomial Lead(FormalSum<Monomial, Element> polynomial) =>
        polynomial.Terms.Keys.Aggregate((later, monomial) => TOrder.LessThanOrEqual(later, monomial) ? monomial : later);

    private static FormalSum<Monomial, Element> Times(FormalSum<Monomial, Element> polynomial, Element coefficient, Monomial monomial) =>
        FreeModule<Monomial, Element, TField>.Sum(
            polynomial.Terms.Select(term => (TField.Multiply(term.Value, coefficient), Monomial.Combine(term.Key, monomial))));

    private static FormalSum<Monomial, Element> Minus(FormalSum<Monomial, Element> left, FormalSum<Monomial, Element> right) =>
        FreeModule<Monomial, Element, TField>.Combine(left, FreeModule<Monomial, Element, TField>.Invert(right));

    // The leading coefficient is 1.
    private readonly record struct Divisor(FormalSum<Monomial, Element> Polynomial, Monomial Lead);
}
