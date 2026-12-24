using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Lie;

public sealed class FiniteLieAlgebraTests
{
    // In the basis e, f, h with [h,e] = 2e, [h,f] = −2f and [e,f] = h, the Killing form has K(e,f) = 4 and K(h,h) = 8.
    [Fact]
    public void KillingForm_OfTracelessTwoByTwoMatricesIsThePublishedOne()
    {
        var algebra = FiniteLieAlgebra<Rational, Rational>.Spanned([[0, 1, 0, 0], [0, 0, 1, 0], [1, 0, 0, -1]], 2);

        Assert.Equal([2, 0, 0], algebra.Bracket([0, 0, 1], [1, 0, 0]));
        Assert.Equal([0, -2, 0], algebra.Bracket([0, 0, 1], [0, 1, 0]));
        Assert.Equal([0, 0, 1], algebra.Bracket([1, 0, 0], [0, 1, 0]));
        Assert.Equal([[0, 4, 0], [4, 0, 0], [0, 0, 8]], algebra.KillingForm());
    }

    [Fact]
    public void Adjoint_IsARepresentation()
    {
        var algebra = FiniteLieAlgebra<Rational, Rational>.Spanned([[1, 0, 0, 0], [0, 1, 0, 0], [0, 0, 1, 0], [0, 0, 0, 1]], 2);
        Rational[] x = [1, 2, 3, 4], y = [5, -1, 0, 2];

        Assert.Equal(
            algebra.Adjoint(algebra.Bracket(x, y)),
            MatrixLieAlgebra<Rational, Rational>.Bracket(algebra.Adjoint(x), algebra.Adjoint(y), 4));
    }

    // Upper triangular matrices are solvable and not nilpotent, strictly upper triangular ones are nilpotent, and the
    // traceless ones are their own commutators. The Heisenberg algebra is the nilpotent one of size 3.
    [Fact]
    public void Series_TellSolvableNilpotentAndSimpleAlgebrasApart()
    {
        var triangular = FiniteLieAlgebra<Rational, Rational>.Spanned(
            [Unit(3, 0, 0), Unit(3, 1, 1), Unit(3, 2, 2), Unit(3, 0, 1), Unit(3, 1, 2), Unit(3, 0, 2)], 3);
        var strict = FiniteLieAlgebra<Rational, Rational>.Spanned([Unit(3, 0, 1), Unit(3, 1, 2), Unit(3, 0, 2)], 3);
        var traceless = FiniteLieAlgebra<Rational, Rational>.Spanned([[0, 1, 0, 0], [0, 0, 1, 0], [1, 0, 0, -1]], 2);

        Assert.Equal([6, 3, 1, 0], triangular.DerivedSeries());
        Assert.Equal([6, 3], triangular.LowerCentralSeries());
        Assert.Equal([3, 1, 0], strict.LowerCentralSeries());
        Assert.Equal([3], traceless.DerivedSeries());
        Assert.Equal([3, 1, 0], HeisenbergLieAlgebra.Algebra.LowerCentralSeries());
        Assert.Equal([0, 0, 1], Assert.Single(HeisenbergLieAlgebra.Algebra.Center()));
        Assert.Single(triangular.Center());
    }

    // Changing [P,Z] to P in the Heisenberg table breaks Jacobi, since [X,[P,Z]] = Z is then left over, and a table with
    // [P,X] = [X,P] is not antisymmetric.
    [Fact]
    public void LieLaws_TellOtherTablesApart()
    {
        Rational[][][] Table() => [[[0, 0, 0], [0, 0, 1], [0, 0, 0]], [[0, 0, -1], [0, 0, 0], [0, 0, 0]], [[0, 0, 0], [0, 0, 0], [0, 0, 0]]];
        var (withoutJacobi, symmetric) = (Table(), Table());
        (withoutJacobi[1][2], withoutJacobi[2][1]) = ([0, 1, 0], [0, -1, 0]);
        symmetric[1][0] = [0, 0, 1];

        Assert.True(new FiniteLieAlgebra<Rational, Rational>(Table()).SatisfiesLieLaws());
        Assert.False(new FiniteLieAlgebra<Rational, Rational>(withoutJacobi).SatisfiesLieLaws());
        Assert.False(new FiniteLieAlgebra<Rational, Rational>(symmetric).SatisfiesLieLaws());
    }

    [Fact]
    public void Spanned_RefusesMatricesThatAreNotABasisOfAnAlgebra()
    {
        Assert.Throws<ArgumentException>(() => FiniteLieAlgebra<Rational, Rational>.Spanned([[0, 1, 0, 0], [0, 0, 1, 0]], 2));
        Assert.Throws<ArgumentException>(() => FiniteLieAlgebra<Rational, Rational>.Spanned([[0, 1, 0, 0], [0, 2, 0, 0]], 2));
    }

    private static Rational[] Unit(int size, int row, int column) =>
        [.. Enumerable.Range(0, size * size).Select(index => (Rational)(index == (row * size) + column ? 1 : 0))];
}
