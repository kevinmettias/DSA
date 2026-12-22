using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

// Seven, a prime large enough that scaling a pivot row needs a real inverse.
internal readonly struct ModuloSeven : IPrimeModulus
{
    public static long Value => 7;
}
