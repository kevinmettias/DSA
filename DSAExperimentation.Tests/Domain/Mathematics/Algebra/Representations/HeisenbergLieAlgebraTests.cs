using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class HeisenbergLieAlgebraTests
{
    // [2X + 3P + 5Z, 7X + 11P + 13Z] = (2·11 − 3·7) Z.
    [Fact]
    public void HeisenbergLieAlgebra_SatisfiesLieAxiomsAndCommutator()
    {
        var constants = HeisenbergLieAlgebra.StructureConstants();

        Assert.True(HeisenbergLieAlgebra.SatisfiesLieAxioms(constants));
        Assert.Equal([0, 0, 1], HeisenbergLieAlgebra.Bracket(constants, [1, 0, 0], [0, 1, 0]));
        Assert.Equal([0, 0, 1], HeisenbergLieAlgebra.Bracket(constants, [2, 3, 5], [7, 11, 13]));
        Assert.Equal([0, 0, 0], HeisenbergLieAlgebra.Bracket(constants, [0, 0, 1], [7, 11, 13]));
    }

    [Fact]
    public void Bracket_IsTheCommutatorOfTheMatrices()
    {
        var constants = HeisenbergLieAlgebra.StructureConstants();
        var random = new Random(3);

        for (var trial = 0; trial < 50; trial++)
        {
            long[] left = [random.Next(-9, 10), random.Next(-9, 10), random.Next(-9, 10)];
            long[] right = [random.Next(-9, 10), random.Next(-9, 10), random.Next(-9, 10)];
            var first = HeisenbergLieAlgebra.Matrix(left);
            var second = HeisenbergLieAlgebra.Matrix(right);
            var bracket = HeisenbergLieAlgebra.Matrix(HeisenbergLieAlgebra.Bracket(constants, left, right));

            for (var row = 0; row < 3; row++)
            {
                for (var column = 0; column < 3; column++)
                {
                    Assert.Equal(
                        Enumerable.Range(0, 3).Sum(inner =>
                            (first[row][inner] * second[inner][column]) - (second[row][inner] * first[inner][column])),
                        bracket[row][column]);
                }
            }
        }
    }

    // The cross product is a Lie bracket whose nested brackets do not vanish. Changing [P,Z] to P in the Heisenberg
    // table breaks Jacobi, since [X,[P,Z]] = Z is then left over, and an even table is not antisymmetric.
    [Fact]
    public void LieAxioms_TellOtherTablesApart()
    {
        long[][][] cross =
        [
            [[0, 0, 0], [0, 0, 1], [0, -1, 0]],
            [[0, 0, -1], [0, 0, 0], [1, 0, 0]],
            [[0, 1, 0], [-1, 0, 0], [0, 0, 0]],
        ];
        var withoutJacobi = HeisenbergLieAlgebra.StructureConstants();
        withoutJacobi[1][2] = [0, 1, 0];
        withoutJacobi[2][1] = [0, -1, 0];
        var symmetric = HeisenbergLieAlgebra.StructureConstants();
        symmetric[1][0] = [0, 0, 1];

        Assert.True(HeisenbergLieAlgebra.SatisfiesLieAxioms(cross));
        Assert.False(HeisenbergLieAlgebra.SatisfiesLieAxioms(withoutJacobi));
        Assert.False(HeisenbergLieAlgebra.SatisfiesLieAxioms(symmetric));
    }
}
