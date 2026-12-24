namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// A finite-dimensional representation of SU(2) is known from its weights, the eigenvalues of one generator with their
// multiplicities, and the irreducible one of spin j has each of -j, -j + 1, ..., j once. So a weight m >= 0 occurs once for
// every irreducible part of spin at least m that agrees with it on being whole or half, and the parts of spin exactly m
// number the occurrences of m less those of m + 1. Everything is doubled here, so half-integer spins stay integers.
/// <summary>Splits a representation of SU(2) into irreducible ones by its weights.</summary>
public static class SpinDecomposition
{
    private const int NextWeight = 2;
    private const string NoRepresentation = "The weights belong to no representation of SU(2).";

    /// <summary>Lists twice each weight of the irreducible representation of a spin.</summary>
    /// <param name="twiceSpin">Twice the spin, not negative; one more than it is the dimension.</param>
    /// <returns>Twice the weights, ascending.</returns>
    public static IReadOnlyList<int> Weights(int twiceSpin)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(twiceSpin);

        return [.. Enumerable.Range(0, twiceSpin + 1).Select(step => (NextWeight * step) - twiceSpin)];
    }

    /// <summary>Finds the irreducible parts of the representation with the given weights.</summary>
    /// <param name="twiceWeights">Twice each weight, repeated as often as it occurs.</param>
    /// <returns>Twice the spin of each part, ascending.</returns>
    /// <exception cref="ArgumentException">No representation has these weights.</exception>
    public static IReadOnlyList<int> Of(IReadOnlyList<int> twiceWeights)
    {
        ArgumentNullException.ThrowIfNull(twiceWeights);
        var occurrences = twiceWeights.CountBy(weight => weight).ToDictionary();
        int[] spins =
        [
            .. occurrences.Keys.Where(weight => weight >= 0).Order().SelectMany(weight =>
                Enumerable.Repeat(weight, Math.Max(0, occurrences[weight] - occurrences.GetValueOrDefault(weight + NextWeight)))),
        ];

        // The parts found must give back exactly the weights they were found from.
        if (!spins.SelectMany(Weights).Order().SequenceEqual(twiceWeights.Order()))
        {
            throw new ArgumentException(NoRepresentation, nameof(twiceWeights));
        }

        return spins;
    }

    /// <summary>Finds the irreducible parts of the product of two irreducible representations.</summary>
    /// <param name="firstTwiceSpin">Twice the first spin.</param>
    /// <param name="secondTwiceSpin">Twice the second spin.</param>
    /// <returns>Twice the spin of each part, ascending: the Clebsch-Gordan series.</returns>
    public static IReadOnlyList<int> OfProduct(int firstTwiceSpin, int secondTwiceSpin)
    {
        var second = Weights(secondTwiceSpin);

        return Of([.. Weights(firstTwiceSpin).SelectMany(first => second.Select(other => first + other))]);
    }
}
