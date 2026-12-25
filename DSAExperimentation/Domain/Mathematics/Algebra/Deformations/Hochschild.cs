using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Deformations;

// A finite-dimensional associative algebra is the table m[a][b][c] of the coefficients of its products of basis elements. An
// n-cochain f takes n elements to one, linearly in each, and its differential is
//
//     (δf)(a1, ..., a(n+1)) = a1·f(a2, ...) − f(a1·a2, ...) + ... ± f(..., an·a(n+1)) ∓ f(a1, ..., an)·a(n+1).
//
// The kernel of δ modulo its image is the Hochschild cohomology HHⁿ: the center for n = 0, the derivations modulo a ↦ xa − ax
// for n = 1, and for n = 2 the first-order deformations: m + t·f is associative up to t² exactly when δf = 0, and those that
// only change the basis are the δg. Without leaving out any power of t, m + f is associative exactly when δf equals the
// associator f(f(a,b),c) − f(a,f(b,c)), the Maurer-Cartan equation. The class of that associator in HH³ stands in the way of
// taking a first-order deformation one order further.
/// <summary>Hochschild cohomology and the deformations of a finite-dimensional associative algebra.</summary>
/// <typeparam name="TElement">The coefficients.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
public static class HochschildCohomology<TElement, TField>
    where TField : struct, IField<TElement>
{
    /// <summary>The dimension of the cohomology HHⁿ of an algebra with values in itself.</summary>
    /// <param name="product">The associative product: entry [a][b][c] is the coefficient of basis element c in a·b.</param>
    /// <param name="degree">n, at least 0. The work grows with the dimension to the power 3n.</param>
    /// <returns>The dimension.</returns>
    public static int Dimension(TElement[][][] product, int degree)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(degree);
        RequireAssociative(product);
        var cochains = Power(product.Length, degree + 1);
        return cochains - Rank(product, degree) - (degree == 0 ? 0 : Rank(product, degree - 1));
    }

    /// <summary>The number of independent first-order deformations that no change of basis undoes.</summary>
    /// <param name="product">The associative product.</param>
    /// <returns>The dimension of HH².</returns>
    public static int FirstOrderDeformationDimension(TElement[][][] product) => Dimension(product, 2);

    /// <summary>The differential of a cochain.</summary>
    /// <param name="product">The associative product.</param>
    /// <param name="cochain">
    /// The values of f on basis elements: the coefficients of f(a1, ..., an) one after the other, with a1 changing slowest.
    /// </param>
    /// <param name="degree">The number n of arguments.</param>
    /// <returns>The values of δf in the same order.</returns>
    public static TElement[] Differential(TElement[][][] product, IReadOnlyList<TElement> cochain, int degree)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(cochain);
        ArgumentOutOfRangeException.ThrowIfNegative(degree);
        var size = product.Length;

        if (cochain.Count != Power(size, degree + 1))
        {
            throw new ArgumentException("A cochain has a value for every choice of basis elements.", nameof(cochain));
        }

        var result = Enumerable.Repeat(TField.Identity, Power(size, degree + 2)).ToArray();
        var arguments = new int[degree + 1];

        for (var place = 0; place < result.Length; place += size)
        {
            for (var (rest, index) = (place / size, degree); index >= 0; (rest, index) = (rest / size, index - 1))
            {
                arguments[index] = rest % size;
            }

            for (var term = 0; term <= degree + 1; term++)
            {
                AddTerm(product, cochain, arguments, term, result.AsSpan(place, size));
            }
        }

        return result;
    }

    /// <summary>Whether m + t·f is associative up to t².</summary>
    /// <param name="product">The associative product m.</param>
    /// <param name="change">The change f of the product, as a table like m.</param>
    /// <returns>True when δf = 0.</returns>
    public static bool IsFirstOrderDeformation(TElement[][][] product, TElement[][][] change)
    {
        RequireAssociative(product);
        return Differential(product, Flat(change), 2).All(IsZero);
    }

    /// <summary>Whether m + f is associative, with no term left out.</summary>
    /// <param name="product">The associative product m.</param>
    /// <param name="change">The change f of the product, as a table like m.</param>
    /// <returns>True when f solves the Maurer-Cartan equation: δf is the associator of f.</returns>
    public static bool SolvesMaurerCartan(TElement[][][] product, TElement[][][] change)
    {
        RequireAssociative(product);
        return Differential(product, Flat(change), 2).SequenceEqual(Associator(change));
    }

    /// <summary>Continues a first-order deformation by one order.</summary>
    /// <param name="product">The associative product m.</param>
    /// <param name="change">A first-order deformation f.</param>
    /// <returns>A table g for which m + t·f + t²·g is associative up to t³, or null when the associator of f is not zero in HH³.</returns>
    public static TElement[][][]? Extend(TElement[][][] product, TElement[][][] change)
    {
        if (!IsFirstOrderDeformation(product, change))
        {
            throw new ArgumentException("The change is not a first-order deformation.", nameof(change));
        }

        var size = product.Length;
        var images = Images(product, 2);
        TElement[][] equations = [.. Enumerable.Range(0, Power(size, 4)).Select(row => images.Select(image => image[row]).ToArray())];
        return FieldElimination<TElement, TField>.Solve(equations, Associator(change), images.Length) is { } solution
            ? [.. solution.Chunk(size).Chunk(size)]
            : null;
    }

    // Term 0 multiplies by the first argument, term n + 1 by the last, and the others multiply two neighbours.
    private static void AddTerm(
        TElement[][][] product, IReadOnlyList<TElement> cochain, int[] arguments, int term, Span<TElement> result)
    {
        var size = product.Length;
        var degree = arguments.Length - 1;

        for (var middle = 0; middle < size; middle++)
        {
            for (var target = 0; target < size; target++)
            {
                TElement value;

                if (term == 0)
                {
                    value = TField.Multiply(product[arguments[0]][middle][target], cochain[(Index(arguments.AsSpan(1), size) * size) + middle]);
                }
                else if (term == degree + 1)
                {
                    value = TField.Multiply(cochain[(Index(arguments.AsSpan(0, degree), size) * size) + middle], product[middle][arguments[degree]][target]);
                }
                else
                {
                    int[] merged = [.. arguments[..(term - 1)], middle, .. arguments[(term + 1)..]];
                    value = TField.Multiply(product[arguments[term - 1]][arguments[term]][middle], cochain[(Index(merged, size) * size) + target]);
                }

                result[target] = TField.Combine(result[target], term % 2 == 0 ? value : TField.Invert(value));
            }
        }
    }

    // f(f(a, b), c) − f(a, f(b, c)).
    private static TElement[] Associator(TElement[][][] table)
    {
        var size = table.Length;
        var indices = Enumerable.Range(0, size).ToArray();
        return
        [
            .. from a in indices
               from b in indices
               from c in indices
               from target in indices
               select indices.Aggregate(TField.Identity, (sum, middle) => TField.Combine(sum, TField.Combine(
                   TField.Multiply(table[a][b][middle], table[middle][c][target]),
                   TField.Invert(TField.Multiply(table[b][c][middle], table[a][middle][target]))))),
        ];
    }

    private static int Rank(TElement[][][] product, int degree) => FieldElimination<TElement, TField>.Rank(Images(product, degree));

    // The differentials of the cochains that are 1 in one place.
    private static TElement[][] Images(TElement[][][] product, int degree)
    {
        var count = Power(product.Length, degree + 1);
        return [.. Enumerable.Range(0, count).Select(place =>
            Differential(product, [.. Enumerable.Range(0, count).Select(other => other == place ? TField.One : TField.Identity)], degree))];
    }

    private static TElement[] Flat(TElement[][][] table)
    {
        ArgumentNullException.ThrowIfNull(table);
        return [.. table.SelectMany(row => row.SelectMany(entry => entry))];
    }

    private static int Index(ReadOnlySpan<int> arguments, int size)
    {
        var index = 0;

        foreach (var argument in arguments)
        {
            index = (index * size) + argument;
        }

        return index;
    }

    private static int Power(int size, int exponent) =>
        RepeatedCombination.Of<MultiplicativeMonoid<CheckedInteger<int>, int>, int>(size, exponent);

    private static bool IsZero(TElement value) => EqualityComparer<TElement>.Default.Equals(value, TField.Identity);

    private static void RequireAssociative(TElement[][][] product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (product.Any(row => row.Length != product.Length || row.Any(entry => entry.Length != product.Length))
            || !Associator(product).All(IsZero))
        {
            throw new ArgumentException("The table is not an associative product.", nameof(product));
        }
    }
}

/// <summary>The polynomials in one variable up to a power that is 0.</summary>
/// <typeparam name="TElement">The coefficients.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
public static class TruncatedPolynomials<TElement, TField>
    where TField : struct, IField<TElement>
{
    /// <summary>The product in the basis 1, x, x², ....</summary>
    /// <param name="order">The first power of x that is 0, at least 1. For 2 these are the dual numbers.</param>
    /// <returns>The table: entry [a][b][c] is the coefficient of xᶜ in xᵃ·xᵇ.</returns>
    public static TElement[][][] Product(int order)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(order, 1);
        var powers = Enumerable.Range(0, order).ToArray();
        return [.. powers.Select(a => powers.Select(b => powers.Select(c => a + b == c ? TField.One : TField.Identity).ToArray()).ToArray())];
    }
}
