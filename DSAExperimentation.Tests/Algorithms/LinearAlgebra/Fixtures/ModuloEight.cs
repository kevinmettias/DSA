using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Tests.Algorithms.LinearAlgebra.Fixtures;

// 8, composite: the cube of two.
internal readonly struct ModuloEight : IModulus
{
    public static long Value => 8;
}
