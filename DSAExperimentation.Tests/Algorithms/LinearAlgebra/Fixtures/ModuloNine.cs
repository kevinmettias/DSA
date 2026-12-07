using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Tests.Algorithms.LinearAlgebra.Fixtures;

// 9, composite: the square of three.
internal readonly struct ModuloNine : IModulus
{
    public static long Value => 9;
}
