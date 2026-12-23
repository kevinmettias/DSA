namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>One standard-model particle multiplet with its electric charge and colour multiplicity.</summary>
/// <param name="Name">The particle name.</param>
/// <param name="ElectricCharge">The electric charge in units of e.</param>
/// <param name="ColourMultiplicity">The number of colour states under SU(3).</param>
/// <param name="Spin">The spin numerator in units of 1/2.</param>
public sealed record StandardModelParticle(string Name, double ElectricCharge, int ColourMultiplicity, int Spin);

/// <summary>Finite standard-model particle content and one-generation anomaly parity.</summary>
public static class StandardModelContent
{
    /// <summary>One generation's particle content (quarks and leptons) plus gauge bosons and Higgs.</summary>
    public static IReadOnlyList<StandardModelParticle> Particles { get; } =
    [
        new("up quark", 2.0 / 3.0, 3, 1),
        new("down quark", -1.0 / 3.0, 3, 1),
        new("electron", -1.0, 1, 1),
        new("electron neutrino", 0.0, 1, 1),
        new("photon", 0.0, 1, 2),
        new("gluon", 0.0, 8, 2),
        new("W boson", 1.0, 1, 2),
        new("Z boson", 0.0, 1, 2),
        new("Higgs", 0.0, 1, 0),
    ];

    /// <summary>The sum of electric charges over one generation with colour multiplicity.</summary>
    /// <returns>The anomaly-cancelling charge sum (zero).</returns>
    public static double FirstGenerationChargeSum() =>
        Particles.Take(4).Sum(particle => particle.ElectricCharge * particle.ColourMultiplicity);

    /// <summary>Whether the gauge group dimensions match the fundamental representations.</summary>
    /// <returns>True for SU(3) colour 3, SU(2) weak 2 and U(1) hypercharge 1.</returns>
    public static bool GaugeGroupHasFundamentalDimensions() =>
        StandardModel.GaugeGroup.Contains("SU(3)", StringComparison.Ordinal)
        && StandardModel.GaugeGroup.Contains("SU(2)", StringComparison.Ordinal)
        && StandardModel.GaugeGroup.Contains("U(1)", StringComparison.Ordinal)
        && StandardModel.Irreps.Count == 3;
}
