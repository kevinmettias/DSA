namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>
/// A left-handed fermion multiplet of SU(3) × SU(2) × U(1). Right-handed particles are listed as their left-handed
/// antiparticles.
/// </summary>
/// <param name="Name">The name of the multiplet.</param>
/// <param name="Colour">3 for a colour triplet, −3 for an antitriplet and 1 for no colour.</param>
/// <param name="WeakStates">2 for a doublet of the weak group and 1 for a singlet.</param>
/// <param name="SixfoldHypercharge">Six times the hypercharge, which is a whole number.</param>
public sealed record FermionMultiplet(string Name, int Colour, int WeakStates, int SixfoldHypercharge)
{
    /// <summary>The number of particle states.</summary>
    public int StateCount => Math.Abs(Colour) * WeakStates;

    /// <summary>Six times the electric charge of each weak state, by Q = T₃ + Y.</summary>
    public IReadOnlyList<int> SixfoldCharges =>
        WeakStates == 2 ? [SixfoldHypercharge + 3, SixfoldHypercharge - 3] : [SixfoldHypercharge];
}
