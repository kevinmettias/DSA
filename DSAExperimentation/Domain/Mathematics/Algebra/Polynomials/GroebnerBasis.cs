using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;

/// <summary>A term of a multivariate polynomial: an exponent vector and a nonzero coefficient.</summary>
/// <param name="Exponents">The exponent of each variable.</param>
/// <param name="Coefficient">The coefficient modulo the field modulus.</param>
public sealed record PolynomialTerm(int[] Exponents, long Coefficient);

/// <summary>A multivariate polynomial over a prime field, with terms in descending lexicographic order.</summary>
/// <typeparam name="TModulus">The prime modulus witness.</typeparam>
public sealed class MultivariatePolynomial<TModulus>
    where TModulus : struct, IPrimeModulus
{
    private readonly List<PolynomialTerm> _terms;

    private MultivariatePolynomial(int variableCount, List<PolynomialTerm> terms)
    {
        VariableCount = variableCount;
        _terms = terms;
    }

    /// <summary>The number of variables.</summary>
    public int VariableCount { get; }

    /// <summary>The nonzero terms in descending lexicographic order.</summary>
    public IReadOnlyList<PolynomialTerm> Terms => _terms;

    /// <summary>Whether the polynomial is zero.</summary>
    public bool IsZero => _terms.Count == 0;

    /// <summary>The leading term, or null when the polynomial is zero.</summary>
    public PolynomialTerm? LeadingTerm => _terms.Count == 0 ? null : _terms[0];

    /// <summary>The zero polynomial in the given number of variables.</summary>
    /// <param name="variableCount">The number of variables.</param>
    /// <returns>Zero.</returns>
    public static MultivariatePolynomial<TModulus> Zero(int variableCount) => new(variableCount, []);

    /// <summary>Builds a normalized polynomial from terms, combining like monomials.</summary>
    /// <param name="variableCount">The number of variables.</param>
    /// <param name="terms">The raw terms.</param>
    /// <returns>The normalized polynomial.</returns>
    public static MultivariatePolynomial<TModulus> FromTerms(
        int variableCount, IEnumerable<PolynomialTerm> terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        var combined = new Dictionary<string, (int[] Exponents, long Coefficient)>();

        foreach (var term in terms)
        {
            if (term.Exponents.Length != variableCount)
            {
                throw new ArgumentException("Every term must have one exponent per variable.", nameof(terms));
            }

            var key = string.Join(',', term.Exponents);
            var residue = Mod(term.Coefficient);
            if (combined.TryGetValue(key, out var existing))
            {
                combined[key] = (existing.Exponents, Mod(existing.Coefficient + residue));
            }
            else
            {
                combined[key] = ((int[])term.Exponents.Clone(), residue);
            }
        }

        var normalized = combined.Values
            .Where(value => value.Coefficient != 0)
            .Select(value => new PolynomialTerm(value.Exponents, value.Coefficient))
            .OrderByDescending(term => term, ExponentComparer.Instance)
            .ToList();
        return new MultivariatePolynomial<TModulus>(variableCount, normalized);
    }

    /// <summary>The constant polynomial.</summary>
    /// <param name="coefficient">The coefficient.</param>
    /// <param name="variableCount">The number of variables.</param>
    /// <returns>The constant polynomial.</returns>
    public static MultivariatePolynomial<TModulus> Constant(long coefficient, int variableCount) =>
        FromTerms(variableCount, [new PolynomialTerm(new int[variableCount], coefficient)]);

    /// <summary>The polynomial for one variable.</summary>
    /// <param name="index">The zero-based variable index.</param>
    /// <param name="variableCount">The number of variables.</param>
    /// <returns>The variable's polynomial.</returns>
    public static MultivariatePolynomial<TModulus> Variable(int index, int variableCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, variableCount);
        var exponents = new int[variableCount];
        exponents[index] = 1;
        return FromTerms(variableCount, [new PolynomialTerm(exponents, 1)]);
    }

    /// <summary>Adds two polynomials.</summary>
    /// <param name="left">One summand.</param>
    /// <param name="right">The other summand.</param>
    /// <returns>Their sum.</returns>
    public static MultivariatePolynomial<TModulus> Add(
        MultivariatePolynomial<TModulus> left, MultivariatePolynomial<TModulus> right)
    {
        RequireSameVariables(left, right);
        return FromTerms(left.VariableCount, left._terms.Concat(right._terms));
    }

    /// <summary>Subtracts one polynomial from another.</summary>
    /// <param name="left">The minuend.</param>
    /// <param name="right">The subtrahend.</param>
    /// <returns>Their difference.</returns>
    public static MultivariatePolynomial<TModulus> Subtract(
        MultivariatePolynomial<TModulus> left, MultivariatePolynomial<TModulus> right)
    {
        RequireSameVariables(left, right);
        return FromTerms(left.VariableCount, left._terms.Concat(right._terms.Select(term => new PolynomialTerm(term.Exponents, -term.Coefficient))));
    }

    /// <summary>Negates a polynomial.</summary>
    /// <param name="value">The polynomial.</param>
    /// <returns>Its additive inverse.</returns>
    public static MultivariatePolynomial<TModulus> Negate(MultivariatePolynomial<TModulus> value) =>
        FromTerms(value.VariableCount, value._terms.Select(term => new PolynomialTerm(term.Exponents, -term.Coefficient)));

    /// <summary>Multiplies two polynomials.</summary>
    /// <param name="left">One factor.</param>
    /// <param name="right">The other factor.</param>
    /// <returns>Their product.</returns>
    public static MultivariatePolynomial<TModulus> Multiply(
        MultivariatePolynomial<TModulus> left, MultivariatePolynomial<TModulus> right)
    {
        RequireSameVariables(left, right);
        var terms = new List<PolynomialTerm>();

        foreach (var leftTerm in left._terms)
        {
            foreach (var rightTerm in right._terms)
            {
                var exponents = new int[left.VariableCount];
                for (var index = 0; index < exponents.Length; index++)
                {
                    exponents[index] = leftTerm.Exponents[index] + rightTerm.Exponents[index];
                }

                terms.Add(new PolynomialTerm(exponents, leftTerm.Coefficient * rightTerm.Coefficient));
            }
        }

        return FromTerms(left.VariableCount, terms);
    }

    /// <summary>Multiplies a polynomial by a monomial and scalar.</summary>
    /// <param name="value">The polynomial.</param>
    /// <param name="exponents">The monomial exponent vector.</param>
    /// <param name="scalar">The scalar coefficient.</param>
    /// <returns>The shifted product.</returns>
    public static MultivariatePolynomial<TModulus> MultiplyByMonomial(
        MultivariatePolynomial<TModulus> value, int[] exponents, long scalar)
    {
        ArgumentNullException.ThrowIfNull(exponents);
        if (exponents.Length != value.VariableCount)
        {
            throw new ArgumentException("The monomial must have one exponent per variable.", nameof(exponents));
        }

        var terms = value._terms.Select(term =>
        {
            var shifted = new int[value.VariableCount];
            for (var index = 0; index < shifted.Length; index++)
            {
                shifted[index] = term.Exponents[index] + exponents[index];
            }

            return new PolynomialTerm(shifted, term.Coefficient * scalar);
        });
        return FromTerms(value.VariableCount, terms);
    }

    private static long Mod(long value)
    {
        var modulus = TModulus.Value;
        var residue = value % modulus;
        return residue < 0 ? residue + modulus : residue;
    }

    private static void RequireSameVariables(
        MultivariatePolynomial<TModulus> left, MultivariatePolynomial<TModulus> right)
    {
        if (left.VariableCount != right.VariableCount)
        {
            throw new ArgumentException("Polynomials must have the same number of variables.");
        }
    }

    private sealed class ExponentComparer : IComparer<PolynomialTerm>
    {
        public static ExponentComparer Instance { get; } = new();

        public int Compare(PolynomialTerm? x, PolynomialTerm? y)
        {
            if (ReferenceEquals(x, y))
            {
                return 0;
            }

            if (x is null)
            {
                return -1;
            }

            if (y is null)
            {
                return 1;
            }

            for (var index = 0; index < x.Exponents.Length; index++)
            {
                var comparison = x.Exponents[index].CompareTo(y.Exponents[index]);
                if (comparison != 0)
                {
                    return comparison;
                }
            }

            return 0;
        }
    }
}

/// <summary>Buchberger's algorithm and polynomial reduction over a prime field.</summary>
/// <typeparam name="TModulus">The prime modulus witness.</typeparam>
public static class GroebnerBasis<TModulus>
    where TModulus : struct, IPrimeModulus
{
    /// <summary>Computes a Groebner basis of the ideal generated by the given polynomials.</summary>
    /// <param name="generators">The polynomial generators.</param>
    /// <param name="variableCount">The number of variables.</param>
    /// <returns>The Groebner basis under lexicographic order.</returns>
    public static IReadOnlyList<MultivariatePolynomial<TModulus>> Compute(
        IReadOnlyList<MultivariatePolynomial<TModulus>> generators, int variableCount)
    {
        ArgumentNullException.ThrowIfNull(generators);
        var basis = generators.Where(polynomial => !polynomial.IsZero).ToList();
        var pairs = new Queue<(int First, int Second)>();

        for (var first = 0; first < basis.Count; first++)
        {
            for (var second = first + 1; second < basis.Count; second++)
            {
                pairs.Enqueue((first, second));
            }
        }

        while (pairs.Count > 0)
        {
            var (first, second) = pairs.Dequeue();
            var remainder = Reduce(SamplePolynomial(basis[first], basis[second]), basis);

            if (remainder.IsZero)
            {
                continue;
            }

            var newIndex = basis.Count;
            basis.Add(remainder);

            for (var index = 0; index < newIndex; index++)
            {
                pairs.Enqueue((index, newIndex));
            }
        }

        return basis;
    }

    /// <summary>Reduces a polynomial modulo a list of polynomials until no term can be reduced.</summary>
    /// <param name="polynomial">The polynomial to reduce.</param>
    /// <param name="basis">The reducing polynomials.</param>
    /// <returns>
    /// A remainder none of whose terms is divisible by a leading term of <paramref name="basis"/>; it is the
    /// unique normal form when the basis is a Gröbner basis.
    /// </returns>
    public static MultivariatePolynomial<TModulus> Reduce(
        MultivariatePolynomial<TModulus> polynomial, IReadOnlyList<MultivariatePolynomial<TModulus>> basis)
    {
        ArgumentNullException.ThrowIfNull(polynomial);
        ArgumentNullException.ThrowIfNull(basis);
        var remaining = polynomial;
        var irreducible = new List<PolynomialTerm>();

        while (remaining.LeadingTerm is { } leading)
        {
            var divisor = basis.FirstOrDefault(candidate =>
                candidate.LeadingTerm is { } lead && Divides(lead.Exponents, leading.Exponents));

            if (divisor?.LeadingTerm is not { } divisorLeading)
            {
                irreducible.Add(leading);
                remaining = MultivariatePolynomial<TModulus>.FromTerms(
                    polynomial.VariableCount, remaining.Terms.Skip(1));
                continue;
            }

            var factorExponents = leading.Exponents
                .Zip(divisorLeading.Exponents, (exponent, divided) => exponent - divided)
                .ToArray();
            var factorCoefficient = checked(leading.Coefficient * Inverse(divisorLeading.Coefficient) % TModulus.Value);
            remaining = MultivariatePolynomial<TModulus>.Subtract(
                remaining,
                MultivariatePolynomial<TModulus>.MultiplyByMonomial(divisor, factorExponents, factorCoefficient));
        }

        return MultivariatePolynomial<TModulus>.FromTerms(polynomial.VariableCount, irreducible);
    }

    private static MultivariatePolynomial<TModulus> SamplePolynomial(
        MultivariatePolynomial<TModulus> first, MultivariatePolynomial<TModulus> second)
    {
        var firstLead = first.LeadingTerm!;
        var secondLead = second.LeadingTerm!;
        var lcm = new int[firstLead.Exponents.Length];

        for (var index = 0; index < lcm.Length; index++)
        {
            lcm[index] = Math.Max(firstLead.Exponents[index], secondLead.Exponents[index]);
        }

        var firstFactor = new int[lcm.Length];
        var secondFactor = new int[lcm.Length];

        for (var index = 0; index < lcm.Length; index++)
        {
            firstFactor[index] = lcm[index] - firstLead.Exponents[index];
            secondFactor[index] = lcm[index] - secondLead.Exponents[index];
        }

        var left = MultivariatePolynomial<TModulus>.MultiplyByMonomial(
            first, firstFactor, Inverse(firstLead.Coefficient));
        var right = MultivariatePolynomial<TModulus>.MultiplyByMonomial(
            second, secondFactor, Inverse(secondLead.Coefficient));
        return MultivariatePolynomial<TModulus>.Subtract(left, right);
    }

    private static bool Divides(int[] divisor, int[] dividend)
    {
        for (var index = 0; index < divisor.Length; index++)
        {
            if (divisor[index] > dividend[index])
            {
                return false;
            }
        }

        return true;
    }

    private static long Inverse(long value)
    {
        var modulus = TModulus.Value;
        var result = 1L;
        var baseValue = value % modulus;
        var exponent = modulus - 2;

        while (exponent > 0)
        {
            if ((exponent & 1) == 1)
            {
                result = result * baseValue % modulus;
            }

            baseValue = baseValue * baseValue % modulus;
            exponent >>= 1;
        }

        return result;
    }
}
