using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

// 6, composite: two primes' product, whose residues 2, 3 and 4 are zero divisors.
internal readonly struct ModuloSix : IModulus
{
    public static long Value => 6;
}
