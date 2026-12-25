using DSAExperimentation.Operations.Modules.LieAlgebras;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Groups;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Operations.Modules.LieAlgebras;

public sealed class LieAlgebraLawTests
{
    [Fact]
    public void Commutator_SatisfiesTheLieLaws()
    {
        AssertLieLaws<long, PrimeField<ModuloSeven>, long[], CommutatorAlgebra<long, PrimeField<ModuloSeven>, long[], MatrixRing<long, PrimeField<ModuloSeven>, Two>>>(
            [[1, 0, 0, 0], [0, 1, 0, 0], [0, 0, 1, 0], [0, 0, 0, 1]], [0, 0, 0, 0],
            (left, right) => [.. left.Zip(right, PrimeField<ModuloSeven>.Combine)], (left, right) => left.SequenceEqual(right));
    }

    // The commutator needs a ring and nothing else about it. Where the ring commutes there is nothing left of the bracket.
    [Fact]
    public void Commutator_OfACommutativeRing_IsZero() =>
        Assert.Equal(
            (0, 0),
            CommutatorAlgebra<long, PrimeField<ModuloSeven>, (long Real, long Imaginary), GaussianExtension<long, PrimeField<ModuloSeven>>>
                .Bracket((1, 2), (3, 5)));

    [Fact]
    public void CrossProduct_SatisfiesTheLieLaws()
    {
        AssertLieLaws<Rational, Rational, (Rational X, Rational Y, Rational Z), CrossProductAlgebra<Rational, Rational>>(
            [(1, 0, 0), (0, 1, 0), (0, 0, 1), (2, 3, 5)], (0, 0, 0),
            (left, right) => (left.X + right.X, left.Y + right.Y, left.Z + right.Z), (left, right) => left == right);
        Assert.Equal((-3, 6, -3), CrossProductAlgebra<Rational, Rational>.Bracket((1, 2, 3), (4, 5, 6)));
    }

    // Antisymmetric matrices of size 3 with the commutator are space with the cross product, up to the sign of the basis.
    [Fact]
    public void CrossProduct_HasTheStructureConstantsOfTheRotations()
    {
        Rational[][] basis = [[0, 0, 0, 0, 0, -1, 0, 1, 0], [0, 0, 1, 0, 0, 0, -1, 0, 0], [0, -1, 0, 1, 0, 0, 0, 0, 0]];
        var rotations = FiniteLieAlgebra<Rational, Rational>.Spanned(basis, 3);

        Assert.Equal([-3, 6, -3], rotations.Bracket([1, 2, 3], [4, 5, 6]));
    }

    private static void AssertLieLaws<TElement, TField, TVector, TAlgebra>(
        TVector[] elements, TVector zero, Func<TVector, TVector, TVector> add, Func<TVector, TVector, bool> same)
        where TField : struct, IField<TElement>
        where TVector : notnull
        where TAlgebra : struct, ILieAlgebra<TElement, TField, TVector>
    {
        foreach (var x in elements)
        {
            Assert.True(same(zero, TAlgebra.Bracket(x, x)));

            foreach (var y in elements)
            {
                Assert.True(same(zero, add(TAlgebra.Bracket(x, y), TAlgebra.Bracket(y, x))));
                Assert.All(elements, z => Assert.True(same(zero, add(
                    TAlgebra.Bracket(x, TAlgebra.Bracket(y, z)),
                    add(TAlgebra.Bracket(y, TAlgebra.Bracket(z, x)), TAlgebra.Bracket(z, TAlgebra.Bracket(x, y)))))));
            }
        }
    }

    private readonly struct Two : IMatrixSize
    {
        public static int Size => 2;
    }
}
