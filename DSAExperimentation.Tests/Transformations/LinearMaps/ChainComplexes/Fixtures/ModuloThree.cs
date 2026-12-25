using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;

// Three, where 2 is its own inverse, so a pivot of 2 is scaled by 2 rather than left alone.
internal readonly struct ModuloThree : IPrimeModulus
{
    public static long Value => 3;
}
