using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// SU(2) × U(1) acts on the Higgs doublet (φ⁺, φ⁰), written here as the four real numbers Re φ⁺, Im φ⁺, Re φ⁰, Im φ⁰, by the
// matrices i·T₁, i·T₂, i·T₃ and i·Y, where T_a is half a Pauli matrix and Y is 1/2. In empty space the field is not 0 but has a
// constant neutral part. One combination of the four leaves that alone, T₃ + Y, and it is the electric charge: its field, the
// photon, stays without mass. The other three get masses from how far they move the constant part.
/// <summary>The symmetry of the electroweak forces and how the Higgs field breaks it.</summary>
public static class StandardModel
{
    private static readonly Rational Half = new(1, 2);

    /// <summary>The matrices of T₁, T₂, T₃ and Y on the Higgs doublet, each times i, row after row.</summary>
    public static IReadOnlyList<Rational[]> ElectroweakGenerators { get; } =
    [
        [0, 0, 0, -Half, 0, 0, Half, 0, 0, -Half, 0, 0, Half, 0, 0, 0],
        [0, 0, Half, 0, 0, 0, 0, Half, -Half, 0, 0, 0, 0, -Half, 0, 0],
        [0, -Half, 0, 0, Half, 0, 0, 0, 0, 0, 0, Half, 0, 0, -Half, 0],
        [0, -Half, 0, 0, Half, 0, 0, 0, 0, 0, 0, -Half, 0, 0, Half, 0],
    ];

    /// <summary>The value of the Higgs field in empty space, in units of its size.</summary>
    public static IReadOnlyList<Rational> HiggsVacuum { get; } = [0, 0, 1, 0];

    /// <summary>The combinations of T₁, T₂, T₃ and Y that leave empty space as it is.</summary>
    /// <returns>A basis of the Lie algebra of the symmetry that is left.</returns>
    public static List<Rational[]> UnbrokenGenerators() =>
        MatrixLieAlgebra<Rational, Rational>.StabilizerOf(ElectroweakGenerators, HiggsVacuum);

    /// <summary>The squared masses of the four fields before they are mixed into W, Z and photon.</summary>
    /// <param name="weak">The coupling g of the first three.</param>
    /// <param name="hypercharge">The coupling g′ of the fourth.</param>
    /// <returns>The symmetric matrix, in units of the squared vacuum value v² with φ⁰ = v/√2.</returns>
    public static Rational[][] SquaredMasses(Rational weak, Rational hypercharge)
    {
        // Each generator carries the vacuum somewhere, which is one weighted step read backwards over
        // the generator as a relation on the four real fields: its weights lie in one list, row after
        // row (WeightedStep, Program Y proof B). Rational reaches the step as the semiring every ring is.
        Rational[] vacuum = [.. HiggsVacuum];
        Rational[][] moved =
        [
            .. ElectroweakGenerators.Select((matrix, index) =>
                Carried(new StridedWeights<Rational>(matrix, HiggsVacuum.Count, HiggsVacuum.Count), vacuum)
                    .Select(entry => (index < 3 ? weak : hypercharge) * entry).ToArray()),
        ];

        // The energy |Dφ|² is half the squared mass for each real field, and |φ|² is half of v². Each
        // row of the answer is where the moved generators take one of them, which is the same step again.
        return [.. moved.Select(right => Carried(new JaggedWeights<Rational>(moved, HiggsVacuum.Count), right))];

        static Rational[] Carried<TMatrix>(TMatrix generator, Rational[] vector)
            where TMatrix : struct, IWeightMatrix<Rational> =>
            WeightedStep.BackOverEveryPair<RingSemiring<Rational, Rational>, Rational, TMatrix>(generator, vector);
    }
}
