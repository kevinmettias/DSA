namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>One standard-model particle with its electric charge, colour multiplicity and spin.</summary>
/// <param name="Name">The particle name.</param>
/// <param name="ElectricCharge">The electric charge in units of e.</param>
/// <param name="ColourMultiplicity">The number of colour states under SU(3).</param>
/// <param name="TwiceSpin">Twice the spin: 1 for a fermion, 2 for a gauge boson and 0 for the Higgs.</param>
public sealed record StandardModelParticle(string Name, double ElectricCharge, int ColourMultiplicity, int TwiceSpin);

/// <summary>The particles of the standard model and the gauge multiplets of its first generation.</summary>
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

    /// <summary>The left-handed multiplets of the first generation.</summary>
    public static IReadOnlyList<FermionMultiplet> FirstGeneration { get; } =
    [
        new("quark doublet", 3, 2, 1),
        new("up antiquark", -3, 1, -4),
        new("down antiquark", -3, 1, 2),
        new("lepton doublet", 1, 2, -3),
        new("positron", 1, 1, 6),
    ];
}
