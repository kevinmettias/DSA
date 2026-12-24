using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class HeisenbergLieAlgebraTests
{
    // [2X + 3P + 5Z, 7X + 11P + 13Z] = (2·11 − 3·7) Z.
    [Fact]
    public void HeisenbergLieAlgebra_SatisfiesLieAxiomsAndCommutator()
    {
        var algebra = HeisenbergLieAlgebra.Algebra;

        Assert.True(algebra.SatisfiesLieLaws());
        Assert.Equal([0, 0, 1], algebra.Bracket([1, 0, 0], [0, 1, 0]));
        Assert.Equal([0, 0, 1], algebra.Bracket([2, 3, 5], [7, 11, 13]));
        Assert.Equal([0, 0, 0], algebra.Bracket([0, 0, 1], [7, 11, 13]));
    }

    [Fact]
    public void Bracket_IsTheCommutatorOfTheMatrices()
    {
        var random = new Random(3);

        for (var trial = 0; trial < 50; trial++)
        {
            Rational[] left = [random.Next(-9, 10), random.Next(-9, 10), random.Next(-9, 10)];
            Rational[] right = [random.Next(-9, 10), random.Next(-9, 10), random.Next(-9, 10)];

            Assert.Equal(
                MatrixLieAlgebra<Rational, Rational>.Bracket(HeisenbergLieAlgebra.Matrix(left), HeisenbergLieAlgebra.Matrix(right), 3),
                HeisenbergLieAlgebra.Matrix(HeisenbergLieAlgebra.Algebra.Bracket(left, right)));
        }
    }
}
