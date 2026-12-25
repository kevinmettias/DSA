using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;

// Seven, a prime large enough that scaling a pivot row needs a real inverse.
internal readonly struct ModuloSeven : IPrimeModulus
{
    public static long Value => 7;
}
