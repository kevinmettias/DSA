using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

/// <summary>One generator of a Sullivan algebra.</summary>
/// <param name="Degree">Its degree, at least 1.</param>
/// <param name="Differential">Its differential: products of earlier generators, by their places in order, each with a coefficient.</param>
public sealed record SullivanGenerator(int Degree, FormalSum<string, Rational> Differential);

// The generators commute up to sign and satisfy nothing else, so an element is a combination of products of generators in
// ascending order, in which a generator of odd degree occurs at most once. Such a product is written as a string, with one
// character for each factor whose number is the place of the generator: strings compare by content, and joining two is
// multiplying them before they are put in order. The differential of a generator uses earlier ones only.
/// <summary>A free graded-commutative algebra over the fractions with a differential, built up one generator after another.</summary>
public sealed class SullivanAlgebra
{
    private readonly List<SullivanGenerator> _generators = [];

    /// <summary>The generators in the order in which they were added.</summary>
    public IReadOnlyList<SullivanGenerator> Generators => _generators;

    /// <summary>How many generators have a degree.</summary>
    /// <param name="degree">The degree.</param>
    /// <returns>Their number.</returns>
    public int RankAt(int degree) => _generators.Count(generator => generator.Degree == degree);

    /// <summary>Adds a generator.</summary>
    /// <param name="degree">Its degree, at least 1.</param>
    /// <param name="differential">Its differential, a closed element of the next degree.</param>
    public void Add(int degree, FormalSum<string, Rational> differential)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degree, 1);
        ArgumentNullException.ThrowIfNull(differential);

        if (differential.Terms.Keys.Any(word => word.Sum(DegreeOf) != degree + 1) || Differentiate(differential).Terms.Count > 0)
        {
            throw new ArgumentException("A differential is closed and has the next degree.", nameof(differential));
        }

        _generators.Add(new(degree, differential));
    }

    /// <summary>The products of generators that form a basis in a degree.</summary>
    /// <param name="degree">The degree.</param>
    /// <returns>The products.</returns>
    public IReadOnlyList<string> Basis(int degree) => [.. Words(degree, 0)];

    /// <summary>The differential of an element, by the product rule: a factor of odd degree changes the sign for those after it.</summary>
    /// <param name="element">The element.</param>
    /// <returns>Its differential.</returns>
    public FormalSum<string, Rational> Differentiate(FormalSum<string, Rational> element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return FreeModule<string, Rational, Rational>.Sum(
            from term in element.Terms
            from place in Enumerable.Range(0, term.Key.Length)
            from inner in _generators[term.Key[place]].Differential.Terms
            let before = term.Key[..place]
            let product = InOrder(before + inner.Key + term.Key[(place + 1)..])
            let sign = int.IsEvenInteger(before.Sum(DegreeOf)) ? 1 : -1
            select (sign * term.Value * inner.Value * product.Factor, product.Word));
    }

    /// <summary>The differential from one degree to the next as a matrix.</summary>
    /// <param name="degree">The degree it starts from.</param>
    /// <returns>For each product of the basis in this degree, the coefficients on the basis in the next one.</returns>
    public Rational[][] DifferentialAt(int degree)
    {
        var next = Basis(degree + 1);
        return [.. Basis(degree)
            .Select(word => Differentiate(FreeModule<string, Rational, Rational>.Of(word)))
            .Select(image => next.Select(word => FreeModule<string, Rational, Rational>.CoefficientOf(image, word)).ToArray())];
    }

    /// <summary>The dimension of the cohomology in a degree: what is closed, less what is a differential.</summary>
    /// <param name="degree">The degree.</param>
    /// <returns>The dimension.</returns>
    public int CohomologyDimension(int degree) => Basis(degree).Count
        - FieldElimination<Rational, Rational>.Rank(DifferentialAt(degree))
        - (degree == 0 ? 0 : FieldElimination<Rational, Rational>.Rank(DifferentialAt(degree - 1)));

    private int DegreeOf(char generator) => _generators[generator].Degree;

    // A product that starts with a generator goes on with the same one, unless it is odd, or with later ones.
    private IEnumerable<string> Words(int degree, int first) => degree == 0
        ? [string.Empty]
        : from generator in Enumerable.Range(first, _generators.Count - first)
          let own = _generators[generator].Degree
          where own <= degree
          from rest in Words(degree - own, own % 2 == 0 ? generator : generator + 1)
          select (char)generator + rest;

    // Exchanging two neighbours changes the sign when both are odd, and the square of an odd generator is 0.
    private (Rational Factor, string Word) InOrder(string word)
    {
        var letters = word.ToCharArray();
        var factor = Rational.One;

        for (var place = 1; place < letters.Length; place++)
        {
            for (var at = place; at > 0 && letters[at - 1] >= letters[at]; at--)
            {
                var areOdd = DegreeOf(letters[at - 1]) % 2 != 0 && DegreeOf(letters[at]) % 2 != 0;

                if (letters[at - 1] == letters[at])
                {
                    if (areOdd)
                    {
                        return (Rational.Identity, string.Empty);
                    }

                    break;
                }

                (letters[at - 1], letters[at]) = (letters[at], letters[at - 1]);
                factor = areOdd ? -factor : factor;
            }
        }

        return (factor, new(letters));
    }
}
