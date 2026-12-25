using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

// Forms on a space can be multiplied and differentiated, and x·y = ±y·x with the minus sign when both degrees are odd. Up to
// what homology sees, a small algebra of this kind can stand for all the forms: for a sphere, for a product of spheres or for
// a closed simply connected 4-manifold the cohomology itself will do.
/// <summary>A graded-commutative algebra over the fractions of finite dimension, with a differential that raises the degree by 1.</summary>
public sealed class FiniteCochainAlgebra
{
    private readonly int[] _degrees;
    private readonly Rational[][][] _products;
    private readonly Rational[][] _differentials;

    /// <summary>An algebra given on a basis whose first element is the unit.</summary>
    /// <param name="degrees">The degree of each basis element.</param>
    /// <param name="product">The terms of the product of two basis elements other than the unit, or nothing for 0.</param>
    /// <param name="differential">The terms of the differential of a basis element; left out, it is 0.</param>
    public FiniteCochainAlgebra(
        IReadOnlyList<int> degrees,
        Func<int, int, IEnumerable<(int Basis, Rational Coefficient)>> product,
        Func<int, IEnumerable<(int Basis, Rational Coefficient)>>? differential = null)
    {
        ArgumentNullException.ThrowIfNull(degrees);
        ArgumentNullException.ThrowIfNull(product);
        _degrees = [.. degrees];
        var all = Enumerable.Range(0, _degrees.Length);
        _products = [.. all.Select(left => all.Select(right => left == 0 ? Vector([(right, 1)])
            : right == 0 ? Vector([(left, 1)])
            : Vector(product(left, right))).ToArray())];
        _differentials = [.. all.Select(element => Vector(differential?.Invoke(element) ?? []))];
    }

    /// <summary>The degree of each basis element.</summary>
    public IReadOnlyList<int> Degrees => _degrees;

    /// <summary>The cohomology of spheres that share one point: no products but those with the unit.</summary>
    /// <param name="dimensions">The dimension of each sphere, at least 1.</param>
    /// <returns>The algebra.</returns>
    public static FiniteCochainAlgebra Spheres(params int[] dimensions) => new([0, .. dimensions], (_, _) => []);

    /// <summary>The powers of one element up to a height: the cohomology of a projective space over the complex numbers, for degree 2.</summary>
    /// <param name="degree">The degree of the element, which is even, as an odd one squares to 0.</param>
    /// <param name="height">The least power that is 0.</param>
    /// <returns>The algebra.</returns>
    public static FiniteCochainAlgebra TruncatedPolynomials(int degree, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(degree % 2, 0);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
        return new([.. Enumerable.Range(0, height).Select(power => power * degree)],
            (left, right) => left + right < height ? [(left + right, 1)] : []);
    }

    /// <summary>The cohomology of a closed manifold with classes only at the bottom, in the middle and at the top.</summary>
    /// <param name="degree">The middle degree d; the manifold has dimension 2d.</param>
    /// <param name="form">The products of the middle classes, as multiples of the top class.</param>
    /// <returns>The algebra.</returns>
    public static FiniteCochainAlgebra OfIntersectionForm(int degree, long[][] form)
    {
        ArgumentNullException.ThrowIfNull(form);
        var top = form.Length + 1;
        return new([0, .. form.Select(_ => degree), 2 * degree],
            (left, right) => left < top && right < top ? [(top, form[left - 1][right - 1])] : []);
    }

    /// <summary>The algebra of a product of spaces: (a ⊗ b)(c ⊗ d) = ±ac ⊗ bd, with the minus sign when b and c are odd.</summary>
    /// <param name="other">The algebra of the second space.</param>
    /// <returns>The tensor product; its basis element for i and j is i · other.Degrees.Count + j.</returns>
    public FiniteCochainAlgebra Tensor(FiniteCochainAlgebra other)
    {
        ArgumentNullException.ThrowIfNull(other);
        var width = other._degrees.Length;

        IEnumerable<(int Basis, Rational Coefficient)> Both(Rational[] first, Rational[] second, bool isNegative) =>
            from left in Enumerable.Range(0, first.Length)
            from right in Enumerable.Range(0, second.Length)
            select ((left * width) + right, isNegative ? -(first[left] * second[right]) : first[left] * second[right]);

        return new(
            [.. _degrees.SelectMany(first => other._degrees.Select(second => first + second))],
            (left, right) => Both(
                _products[left / width][right / width], other._products[left % width][right % width],
                other._degrees[left % width] * _degrees[right / width] % 2 != 0),
            element => Both(_differentials[element / width], other.Basis(element % width), false)
                .Concat(Both(Basis(element / width), other._differentials[element % width], _degrees[element / width] % 2 != 0)));
    }

    /// <summary>Multiplies two elements.</summary>
    /// <param name="left">The coefficients of the first.</param>
    /// <param name="right">The coefficients of the second.</param>
    /// <returns>The coefficients of the product.</returns>
    public Rational[] Multiply(IReadOnlyList<Rational> left, IReadOnlyList<Rational> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return Combination(
            from first in Enumerable.Range(0, _degrees.Length)
            where left[first].Sign != 0
            from second in Enumerable.Range(0, _degrees.Length)
            where right[second].Sign != 0
            select (left[first] * right[second], _products[first][second]));
    }

    /// <summary>The differential of an element.</summary>
    /// <param name="element">Its coefficients.</param>
    /// <returns>The coefficients of the differential.</returns>
    public Rational[] Differentiate(IReadOnlyList<Rational> element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return Combination(element.Zip(_differentials));
    }

    /// <summary>One element of the basis.</summary>
    /// <param name="index">Which one.</param>
    /// <returns>Its coefficients.</returns>
    public Rational[] Basis(int index) => Vector([(index, 1)]);

    /// <summary>The dimension of the cohomology in a degree: what is closed, less what is a differential.</summary>
    /// <param name="degree">The degree.</param>
    /// <returns>The dimension.</returns>
    public int CohomologyDimension(int degree) => _degrees.Count(own => own == degree) - RankFrom(degree) - RankFrom(degree - 1);

    /// <summary>Checks everything that the table and the differential have to satisfy.</summary>
    /// <returns>
    /// True when the unit has degree 0, degrees add up, products associate and commute up to sign, the differential
    /// raises the degree by 1, squares to 0 and follows the product rule.
    /// </returns>
    public bool SatisfiesLaws()
    {
        var all = Enumerable.Range(0, _degrees.Length);
        bool IsOf(Rational[] element, int degree) => all.All(place => element[place].Sign == 0 || _degrees[place] == degree);
        Rational[] Signed(int degree, Rational[] element) => degree % 2 == 0 ? element : [.. element.Select(entry => -entry)];
        Rational[] Sum(Rational[] left, Rational[] right) => [.. left.Zip(right, (x, y) => x + y)];

        return _degrees[0] == 0
            && all.All(x => IsOf(_differentials[x], _degrees[x] + 1) && Differentiate(_differentials[x]).All(entry => entry.Sign == 0))
            && all.All(x => all.All(y =>
                IsOf(_products[x][y], _degrees[x] + _degrees[y])
                && _products[x][y].SequenceEqual(Signed(_degrees[x] * _degrees[y], _products[y][x]))
                && Differentiate(_products[x][y]).SequenceEqual(Sum(
                    Multiply(_differentials[x], Basis(y)), Signed(_degrees[x], Multiply(Basis(x), _differentials[y]))))
                && all.All(z => Multiply(_products[x][y], Basis(z)).SequenceEqual(Multiply(Basis(x), _products[y][z])))));
    }

    private int RankFrom(int degree) => FieldElimination<Rational, Rational>.Rank(
        [.. _differentials.Where((_, element) => _degrees[element] == degree)]);

    private Rational[] Vector(IEnumerable<(int Basis, Rational Coefficient)> terms)
    {
        var vector = new Rational[_degrees.Length];

        foreach (var (basis, coefficient) in terms)
        {
            vector[basis] += coefficient;
        }

        return vector;
    }

    private Rational[] Combination(IEnumerable<(Rational Factor, Rational[] Vector)> terms)
    {
        var sum = new Rational[_degrees.Length];

        foreach (var (factor, vector) in terms)
        {
            for (var place = 0; factor.Sign != 0 && place < sum.Length; place++)
            {
                sum[place] += factor * vector[place];
            }
        }

        return sum;
    }
}
