using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Tests.Algorithms.LinearAlgebra.Fixtures;

// 12, composite: two squared times three.
internal readonly struct ModuloTwelve : IModulus
{
    public static long Value => 12;
}
