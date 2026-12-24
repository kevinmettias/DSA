using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>The rational homotopy ranks of a finite Sullivan minimal model.</summary>
/// <param name="RanksByDegree">Generator counts by homotopy degree.</param>
public sealed record MinimalSullivanModel(IReadOnlyDictionary<int, int> RanksByDegree)
{
    /// <summary>The number of minimal generators in a degree (0 when none).</summary>
    /// <param name="degree">The homotopy degree.</param>
    /// <returns>The rational homotopy rank.</returns>
    public int RankAt(int degree) => RanksByDegree.TryGetValue(degree, out var rank) ? rank : 0;
}

// Forms see the homotopy groups of a simply connected space up to torsion: replace them by a free algebra with the same
// cohomology in which every differential is a combination of products, and the generators of degree n count the rank of the
// n-th homotopy group (Sullivan, 1977). The model is built up degree by degree. When the cohomology agrees below degree n, the
// generators of degree n are chosen to hit the classes that are missing in degree n and to kill those of degree n + 1 that the
// space does not have.
//
// Spheres and wedges of spheres have a second way to the same numbers: the homotopy groups of the loop space form a free Lie
// algebra, whose dimensions follow from those of its enveloping algebra, 1/(1 − Σ t^w), by the theorem of Poincaré, Birkhoff
// and Witt.
/// <summary>The rational homotopy groups of simply connected spaces.</summary>
public static class SullivanMinimalModels
{
    /// <summary>The minimal model of a cochain algebra, up to a degree.</summary>
    /// <param name="algebra">An algebra that satisfies its laws, with only the unit in degree 0 and nothing in degree 1.</param>
    /// <param name="maxDegree">The highest degree in which generators are wanted.</param>
    /// <returns>The generators up to this degree. The cohomology agrees up to it, too.</returns>
    /// <exception cref="ArgumentException">The algebra is not simply connected in this sense.</exception>
    public static SullivanAlgebra Of(FiniteCochainAlgebra algebra, int maxDegree)
    {
        ArgumentNullException.ThrowIfNull(algebra);

        if (algebra.Degrees.Count(degree => degree == 0) != 1 || algebra.Degrees.Contains(1))
        {
            throw new ArgumentException("Only the unit may have a degree below 2.", nameof(algebra));
        }

        var model = new SullivanAlgebra();
        var images = new List<Rational[]>();

        Rational[] ImageOf(string word) => word.Aggregate(algebra.Basis(0), (product, generator) => algebra.Multiply(product, images[generator]));
        Rational[][] Forms(int degree) => [.. Enumerable.Range(0, algebra.Degrees.Count).Where(form => algebra.Degrees[form] == degree).Select(algebra.Basis)];

        for (var degree = 2; degree <= maxDegree; degree++)
        {
            var (words, next) = (model.Basis(degree), model.Basis(degree + 1));
            var (outOf, further) = (model.DifferentialAt(degree), model.DifferentialAt(degree + 1));
            var forms = Forms(degree);

            // The closed forms that are neither differentials nor images of what the model has already.
            var closed = Relations(forms.Select(algebra.Differentiate)).Select(relation => Combine(relation, forms, algebra.Degrees.Count));
            var reached = Relations(outOf).Select(relation => Combine(relation, [.. words.Select(ImageOf)], algebra.Degrees.Count))
                .Concat(Forms(degree - 1).Select(algebra.Differentiate));
            var missing = Independent([.. reached], [.. closed]);

            // The closed elements of the model whose image is the differential of a form, given together with that form.
            Rational[][] killing =
            [
                .. Relations(further.Zip(next, (image, word) => (Rational[])[.. image, .. ImageOf(word)])
                    .Concat(forms.Select(form => (Rational[])[.. new Rational[further.FirstOrDefault()?.Length ?? 0], .. algebra.Differentiate(form).Select(entry => -entry)]))),
            ];
            var extra = Independent([.. outOf], [.. killing.Select(relation => relation[..next.Count])]);

            foreach (var place in missing)
            {
                model.Add(degree, new Dictionary<string, Rational>());
                images.Add(closed.ElementAt(place));
            }

            foreach (var relation in extra.Select(place => killing[place]))
            {
                model.Add(degree, next.Zip(relation).Where(term => term.Second.Sign != 0).ToDictionary(term => term.First, term => term.Second));
                images.Add(Combine(relation[next.Count..], forms, algebra.Degrees.Count));
            }
        }

        return model;
    }

    /// <summary>The minimal model of a sphere S^n (n ≥ 2) through its known rational homotopy groups.</summary>
    /// <param name="dimension">The sphere dimension n.</param>
    /// <returns>The minimal model ranks by degree.</returns>
    public static MinimalSullivanModel Sphere(int dimension)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(dimension, 2);
        var weight = dimension - 1;
        var maxLieDegree = weight == 1 ? 2 : 2 * weight;
        var lie = FreeGradedLieDimensions([weight], maxLieDegree);
        return new MinimalSullivanModel(Shift(lie));
    }

    /// <summary>The minimal model of a wedge S^a ∨ S^b of simply-connected spheres (a, b ≥ 2).</summary>
    /// <param name="firstDimension">The first sphere dimension.</param>
    /// <param name="secondDimension">The second sphere dimension.</param>
    /// <returns>The minimal model ranks through degree max(a,b)+2.</returns>
    public static MinimalSullivanModel Wedge(int firstDimension, int secondDimension)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(firstDimension, 2);
        ArgumentOutOfRangeException.ThrowIfLessThan(secondDimension, 2);
        var maxLieDegree = Math.Max(firstDimension, secondDimension) + 1;
        var lie = FreeGradedLieDimensions([firstDimension - 1, secondDimension - 1], maxLieDegree);
        return new MinimalSullivanModel(Shift(lie));
    }

    /// <summary>Dimensions of the free graded Lie algebra on generators of the given weights.</summary>
    /// <param name="generatorWeights">The desuspended generator degrees.</param>
    /// <param name="maxDegree">The largest degree returned.</param>
    /// <returns>Lie dimensions by degree.</returns>
    public static IReadOnlyDictionary<int, int> FreeGradedLieDimensions(
        IReadOnlyList<int> generatorWeights,
        int maxDegree)
    {
        ArgumentNullException.ThrowIfNull(generatorWeights);
        ArgumentOutOfRangeException.ThrowIfNegative(maxDegree);
        var multiplicities = new int[maxDegree + 1];

        foreach (var weight in generatorWeights)
        {
            if (weight <= 0 || weight > maxDegree)
            {
                throw new ArgumentOutOfRangeException(nameof(generatorWeights));
            }

            multiplicities[weight]++;
        }

        var tensor = new int[maxDegree + 1];
        tensor[0] = 1;

        for (var degree = 1; degree <= maxDegree; degree++)
        {
            var sum = 0;

            for (var weight = 1; weight <= degree; weight++)
            {
                sum += multiplicities[weight] * tensor[degree - weight];
            }

            tensor[degree] = sum;
        }

        var product = new int[maxDegree + 1];
        product[0] = 1;
        var lie = new Dictionary<int, int>();

        for (var degree = 1; degree <= maxDegree; degree++)
        {
            var dimension = tensor[degree] - product[degree];

            if (dimension != 0)
            {
                lie[degree] = dimension;
                MultiplyByFactor(product, degree, dimension, degree % 2 == 1, maxDegree);
            }
        }

        return lie;
    }

    private static void MultiplyByFactor(int[] product, int degree, int exponent, bool alternating, int maxDegree)
    {
        var original = (int[])product.Clone();

        for (var target = 0; target <= maxDegree; target++)
        {
            product[target] = 0;
        }

        for (var baseDegree = 0; baseDegree <= maxDegree; baseDegree++)
        {
            if (original[baseDegree] == 0)
            {
                continue;
            }

            if (alternating)
            {
                long binomial = 1;

                for (var count = 0; baseDegree + count * degree <= maxDegree && count <= exponent; count++)
                {
                    if (count > 0)
                    {
                        binomial = binomial * (exponent - count + 1) / count;
                    }

                    product[baseDegree + count * degree] += original[baseDegree] * (int)binomial;
                }
            }
            else
            {
                long binomial = 1;

                for (var count = 0; baseDegree + count * degree <= maxDegree; count++)
                {
                    if (count > 0)
                    {
                        binomial = binomial * (exponent + count - 1) / count;
                    }

                    product[baseDegree + count * degree] += original[baseDegree] * (int)binomial;
                }
            }
        }
    }

    private static Dictionary<int, int> Shift(IReadOnlyDictionary<int, int> lieDimensions)
    {
        var ranks = new Dictionary<int, int>();

        foreach (var pair in lieDimensions)
        {
            ranks[pair.Key + 1] = pair.Value;
        }

        return ranks;
    }

    // The combinations of vectors that are 0.
    private static List<Rational[]> Relations(IEnumerable<Rational[]> vectors)
    {
        Rational[][] all = [.. vectors];
        return FieldElimination<Rational, Rational>.NullSpace(
            [.. Enumerable.Range(0, all.FirstOrDefault()?.Length ?? 0).Select(place => all.Select(vector => vector[place]).ToArray())], all.Length);
    }

    private static Rational[] Combine(Rational[] coefficients, Rational[][] vectors, int length) =>
        [.. Enumerable.Range(0, length).Select(place => coefficients.Zip(vectors, (factor, vector) => factor * vector[place]).Aggregate((Rational)0, (sum, term) => sum + term))];

    // Which vectors to add to the given ones so that they span the same as all together, without any that is not needed: in a
    // matrix with the vectors as columns, a column has a pivot when it does not depend on those before it.
    private static IEnumerable<int> Independent(Rational[][] given, Rational[][] added)
    {
        Rational[][] all = [.. given, .. added];
        return all.Length == 0 ? [] : FieldElimination<Rational, Rational>
            .Reduce([.. Enumerable.Range(0, all[0].Length).Select(place => all.Select(vector => vector[place]).ToArray())], all.Length)
            .Where(column => column >= given.Length)
            .Select(column => column - given.Length);
    }
}
