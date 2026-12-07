using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Tests.Algorithms.LinearAlgebra.Fixtures;

// Two, the smallest prime, over which Lights Out's classic boards are solved.
internal readonly struct ModuloTwo : IPrimeModulus
{
    public static long Value => 2;
}
