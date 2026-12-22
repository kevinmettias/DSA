namespace DSAExperimentation.Domain.Mathematics.Homotopy;

/// <summary>The rational homotopy ranks of a finite Sullivan minimal model.</summary>
/// <param name="RanksByDegree">Generator counts by homotopy degree.</param>
public sealed record MinimalSullivanModel(IReadOnlyDictionary<int, int> RanksByDegree)
{
    /// <summary>The number of minimal generators in a degree (0 when none).</summary>
    /// <param name="degree">The homotopy degree.</param>
    /// <returns>The rational homotopy rank.</returns>
    public int RankAt(int degree) => RanksByDegree.TryGetValue(degree, out var rank) ? rank : 0;
}

// Finite minimal-model shadows: the rational homotopy groups of a simply-connected finite complex
// are the graded dual of the free graded Lie algebra on the desuspended generators of its Quillen
// model. PBW converts the tensor Hilbert series 1/(1 - sum t^w_i) into free graded Lie dimensions,
// giving the minimal-model generator ranks for spheres and wedges up to a chosen degree.
/// <summary>Finite free graded Lie dimensions and minimal Sullivan models.</summary>
public static class SullivanMinimalModels
{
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
}
