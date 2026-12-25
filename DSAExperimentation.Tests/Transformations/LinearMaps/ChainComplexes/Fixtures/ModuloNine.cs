using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;

// 9, composite: the square of three.
internal readonly struct ModuloNine : IModulus
{
    public static long Value => 9;
}
