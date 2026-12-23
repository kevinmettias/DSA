namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A character row for one S_3 irreducible representation.</summary>
/// <param name="Name">The representation name.</param>
/// <param name="Dimension">Its dimension.</param>
/// <param name="Values">Character values on the three conjugacy classes.</param>
public sealed record S3Irrep(string Name, int Dimension, IReadOnlyList<int> Values);

/// <summary>The character table of the small gauge-group witness S_3 and standard-model facts.</summary>
public static class StandardModel
{
    /// <summary>The gauge group statement.</summary>
    public static string GaugeGroup => "SU(3) × SU(2) × U(1)";

    /// <summary>The spin-half particle statement.</summary>
    public static string SpinHalf => "A spin-½ particle carries the two-dimensional irreducible representation of SU(2).";

    /// <summary>The symmetry-breaking pattern statement.</summary>
    public static string HiggsBreaking => "The Higgs field breaks SU(2) × U(1) to U(1).";

    /// <summary>Conjugacy-class sizes of S_3: identity, transpositions and 3-cycles.</summary>
    public static IReadOnlyList<int> ClassSizes => [1, 3, 2];

    /// <summary>The three irreducible characters of S_3.</summary>
    public static IReadOnlyList<S3Irrep> Irreps { get; } =
    [
        new("trivial", 1, [1, 1, 1]),
        new("sign", 1, [1, -1, 1]),
        new("standard", 2, [2, 0, -1]),
    ];

    /// <summary>Checks character orthogonality Σ_classes |C| χ_i(C) χ_j(C) = |G| δ_ij.</summary>
    /// <returns>True when the character rows are orthonormal.</returns>
    public static bool CharactersAreOrthonormal()
    {
        for (var first = 0; first < Irreps.Count; first++)
        {
            for (var second = 0; second < Irreps.Count; second++)
            {
                var sum = 0;

                for (var index = 0; index < ClassSizes.Count; index++)
                {
                    sum += ClassSizes[index] * Irreps[first].Values[index] * Irreps[second].Values[index];
                }

                var expected = first == second ? 6 : 0;

                if (sum != expected)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
