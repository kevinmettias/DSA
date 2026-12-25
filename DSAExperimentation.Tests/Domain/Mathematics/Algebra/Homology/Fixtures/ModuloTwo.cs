using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

// Two, the smallest prime, over which Lights Out's classic boards are solved.
internal readonly struct ModuloTwo : IPrimeModulus
{
    public static long Value => 2;
}
