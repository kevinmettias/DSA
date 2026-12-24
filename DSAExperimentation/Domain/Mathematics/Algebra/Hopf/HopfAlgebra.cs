using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Hopf;

/// <summary>A Hopf algebra with multiplication, antipode, counit and coproduct.</summary>
/// <typeparam name="TElement">The algebra element type.</typeparam>
/// <typeparam name="TTensor">The tensor-square representation.</typeparam>
public interface IHopfAlgebra<TElement, TTensor> : IMonoid<TElement>
{
    /// <summary>The antipode S.</summary>
    /// <param name="value">The element.</param>
    /// <returns>S(value).</returns>
    static abstract TElement Antipode(TElement value);

    /// <summary>The counit ε.</summary>
    /// <param name="value">The element.</param>
    /// <returns>The scalar counit value.</returns>
    static abstract long Counit(TElement value);

    /// <summary>The coproduct Δ.</summary>
    /// <param name="value">The element.</param>
    /// <returns>The tensor-square element.</returns>
    static abstract TTensor Coproduct(TElement value);
}

/// <summary>An element of the integral group algebra Z[C_2] as a*e + b*g.</summary>
/// <param name="IdentityCoefficient">The coefficient of e.</param>
/// <param name="GeneratorCoefficient">The coefficient of the involution g.</param>
public readonly record struct C2HopfElement(int IdentityCoefficient, int GeneratorCoefficient)
{
    /// <summary>Adds two elements.</summary>
    /// <param name="left">One element.</param>
    /// <param name="right">The other element.</param>
    /// <returns>Their sum.</returns>
    public static C2HopfElement operator +(C2HopfElement left, C2HopfElement right) =>
        new(left.IdentityCoefficient + right.IdentityCoefficient, left.GeneratorCoefficient + right.GeneratorCoefficient);

    /// <summary>Scales an element by an integer.</summary>
    /// <param name="element">The element.</param>
    /// <param name="scalar">The integer scalar.</param>
    /// <returns>The scaled element.</returns>
    public static C2HopfElement Scale(C2HopfElement element, int scalar) =>
        new(element.IdentityCoefficient * scalar, element.GeneratorCoefficient * scalar);
}

/// <summary>The four coefficients of an element of Z[C_2] tensor Z[C_2].</summary>
/// <param name="EE">Coefficient of e⊗e.</param>
/// <param name="EG">Coefficient of e⊗g.</param>
/// <param name="GE">Coefficient of g⊗e.</param>
/// <param name="GG">Coefficient of g⊗g.</param>
public readonly record struct C2HopfTensor(int EE, int EG, int GE, int GG);

/// <summary>The Hopf algebra Z[C_2] with antipode fixing e and g and coproduct g ↦ g⊗g.</summary>
public readonly struct C2HopfAlgebra : IHopfAlgebra<C2HopfElement, C2HopfTensor>
{
    /// <inheritdoc/>
    public static C2HopfElement Identity => new(1, 0);

    /// <inheritdoc/>
    public static C2HopfElement Combine(C2HopfElement left, C2HopfElement right) =>
        new(
            (left.IdentityCoefficient * right.IdentityCoefficient) + (left.GeneratorCoefficient * right.GeneratorCoefficient),
            (left.IdentityCoefficient * right.GeneratorCoefficient) + (left.GeneratorCoefficient * right.IdentityCoefficient));

    /// <inheritdoc/>
    public static C2HopfElement Antipode(C2HopfElement value) => value;

    /// <inheritdoc/>
    public static long Counit(C2HopfElement value) => value.IdentityCoefficient + value.GeneratorCoefficient;

    /// <inheritdoc/>
    public static C2HopfTensor Coproduct(C2HopfElement value) =>
        new(value.IdentityCoefficient, 0, 0, value.GeneratorCoefficient);

    /// <summary>Evaluates (μ ∘ (S⊗id) ∘ Δ)(value): applies the antipode on the left tensor factor.</summary>
    /// <param name="tensor">The coproduct tensor.</param>
    /// <returns>The resulting group-algebra element.</returns>
    public static C2HopfElement AntipodeLeftProduct(C2HopfTensor tensor) =>
        new(
            tensor.EE + tensor.GG,
            tensor.EG + tensor.GE);

    /// <summary>Evaluates (id⊗ε) on a tensor: collapses the right factor by the counit.</summary>
    /// <param name="tensor">The coproduct tensor.</param>
    /// <returns>The left-factor element.</returns>
    public static C2HopfElement ApplyCounitRight(C2HopfTensor tensor) =>
        new(tensor.EE + tensor.EG, tensor.GE + tensor.GG);
}

// Both are polynomials in q with nonnegative integer coefficients, and are evaluated as such. The familiar quotients by
// q - 1 and by products of q^i - 1 are 0 over 0 at the roots of unity and lose their digits near them.
/// <summary>Finite q-integers and Gaussian binomial coefficients.</summary>
public static class QuantumIntegers
{
    /// <summary>Computes [n]_q = 1 + q + ... + q^(n-1).</summary>
    /// <param name="n">The nonnegative integer n.</param>
    /// <param name="q">The deformation parameter.</param>
    /// <returns>The q-integer.</returns>
    public static double Of(int n, double q)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);

        var sum = 0.0;

        for (var term = 0; term < n; term++)
        {
            sum = sum * q + 1.0;
        }

        return sum;
    }

    /// <summary>Computes the Gaussian binomial coefficient [n choose k]_q.</summary>
    /// <param name="n">The top integer.</param>
    /// <param name="k">The bottom integer.</param>
    /// <param name="q">The deformation parameter.</param>
    /// <returns>The q-binomial coefficient.</returns>
    public static double GaussianBinomial(int n, int k, double q)
    {
        if (n < 0 || k < 0 || k > n)
        {
            return 0.0;
        }

        k = Math.Min(k, n - k);

        // Pascal's rule for q: [m, j] = [m - 1, j - 1] + q^j [m - 1, j].
        var powers = new double[k + 1];
        var row = new double[k + 1];
        powers[0] = row[0] = 1.0;

        for (var index = 1; index <= k; index++)
        {
            powers[index] = powers[index - 1] * q;
        }

        for (var total = 1; total <= n; total++)
        {
            for (var chosen = Math.Min(total, k); chosen > 0; chosen--)
            {
                row[chosen] = row[chosen - 1] + powers[chosen] * row[chosen];
            }
        }

        return row[k];
    }
}
