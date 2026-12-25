using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

// LeetCode's 10^9 + 7, whose residues' products come within a factor of ten of a long's range.
internal readonly struct ModuloBillionSeven : IPrimeModulus
{
    public static long Value => 1_000_000_007;
}
