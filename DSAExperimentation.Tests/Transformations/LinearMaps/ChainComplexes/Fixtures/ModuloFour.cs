using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;

// 4, composite: a power of two, whose residue 2 is a zero divisor.
internal readonly struct ModuloFour : IModulus
{
    public static long Value => 4;
}
