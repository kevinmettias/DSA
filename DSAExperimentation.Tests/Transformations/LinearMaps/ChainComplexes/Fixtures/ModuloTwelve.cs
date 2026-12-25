using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;

// 12, composite: two squared times three.
internal readonly struct ModuloTwelve : IModulus
{
    public static long Value => 12;
}
