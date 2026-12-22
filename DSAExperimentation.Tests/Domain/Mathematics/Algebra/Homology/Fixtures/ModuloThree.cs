using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

// Three, where 2 is its own inverse, so a pivot of 2 is scaled by 2 rather than left alone.
internal readonly struct ModuloThree : IPrimeModulus
{
    public static long Value => 3;
}
