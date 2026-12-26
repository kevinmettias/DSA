using DSAExperimentation.Operations.Modules.Algebras;
using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Modules.LieAlgebras;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Spaces.Forms;
using DSAExperimentation.Transformations.LinearMaps.Groups;

namespace DSAExperimentation.Tests.Operations.Modules.Algebras;

// A blade is written as the set of its generators: 1 is 0b00, e1 is 0b01, e2 is 0b10 and e1e2 is 0b11.
public sealed class CliffordAlgebraLawTests
{
    private static readonly FormalSum<uint, long> Zero = Sum();

    [Fact]
    public void Plane_HasTheKnownTableAndSquaresVectorsToTheirForm()
    {
        var plane = new CliffordAlgebra<long, PrimeField<ModulusSeven>>(1, 1);
        var (one, e1, e2, e12) = (Sum((1, 0b00)), Sum((1, 0b01)), Sum((1, 0b10)), Sum((1, 0b11)));

        Assert.Equal(one, plane.Multiply(e1, e1));
        Assert.Equal(one, plane.Multiply(e2, e2));
        Assert.Equal(e12, plane.Multiply(e1, e2));
        Assert.Equal(Sum((-1, 0b11)), plane.Multiply(e2, e1));
        Assert.Equal(Sum((-1, 0b00)), plane.Multiply(e12, e12));

        var form = new DiagonalQuadraticForm<PrimeField<ModulusSeven>>([1, 1]);
        Assert.All(new long[][] { [1, 2], [3, 5], [0, 6] }, vector =>
        {
            var element = Sum((vector[0], 0b01), (vector[1], 0b10));
            Assert.Equal(Sum((form.Evaluate(vector), 0b00)), plane.Multiply(element, element));
        });
    }

    [Fact]
    public void SquaresOfZero_GiveTheExteriorAlgebra()
    {
        var exterior = new CliffordAlgebra<long, PrimeField<ModulusSeven>>(0, 0);

        Assert.Equal(Zero, exterior.Multiply(Sum((1, 0b01)), Sum((1, 0b01))));
        Assert.Equal(Zero, exterior.Multiply(Sum((1, 0b10)), Sum((1, 0b10))));
        Assert.Equal(Sum((1, 0b11)), exterior.Multiply(Sum((1, 0b01)), Sum((1, 0b10))));
        Assert.Equal(Zero, exterior.Multiply(Sum((1, 0b11)), Sum((1, 0b11))));
    }

    // The signs come from counting exchanges, so what is worth checking is that they do not depend on the bracketing, and that
    // the two rules that define the algebra hold for each pair of generators.
    [Fact]
    public void FourGenerators_AssociateAndKeepTheTwoRules()
    {
        long[] squares = [2, 0, 6, 1];
        var algebra = new CliffordAlgebra<long, PrimeField<ModulusSeven>>(squares);
        var blades = Enumerable.Range(0, 16).Select(blade => Sum((1, (uint)blade))).ToArray();

        Assert.Equal(squares, algebra.Squares);
        Assert.All(
            from left in blades from middle in blades from right in blades select (left, middle, right),
            blade => Assert.Equal(
                algebra.Multiply(algebra.Multiply(blade.left, blade.middle), blade.right),
                algebra.Multiply(blade.left, algebra.Multiply(blade.middle, blade.right))));
        Assert.All(from first in Enumerable.Range(0, 4) from second in Enumerable.Range(0, 4) select (first, second), pair =>
        {
            var (first, second) = (Sum((1, 1u << pair.first)), Sum((1, 1u << pair.second)));
            var bothWays = FreeModule<uint, long, PrimeField<ModulusSeven>>.Combine(algebra.Multiply(first, second), algebra.Multiply(second, first));
            Assert.Equal(pair.first == pair.second ? Sum((2 * squares[pair.first], 0)) : Zero, bothWays);
        });
    }

    [Fact]
    public void TheLastOfThirtyTwoGenerators_IsUsedAndOneMoreIsRefused()
    {
        var algebra = new CliffordAlgebra<long, PrimeField<ModulusSeven>>(Enumerable.Repeat(3L, 32));

        Assert.Equal(Sum((3, 0)), algebra.Multiply(Sum((1, 1u << 31)), Sum((1, 1u << 31))));
        Assert.Equal(Sum((-1, 1u << 31 | 1)), algebra.Multiply(Sum((1, 1u << 31)), Sum((1, 1))));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CliffordAlgebra<long, PrimeField<ModulusSeven>>(Enumerable.Repeat(3L, 33)));
        Assert.Throws<ArgumentException>(() => new CliffordAlgebra<long, PrimeField<ModulusSeven>>(1, 1).Multiply(Sum((1, 0b100)), Sum((1, 0))));
    }

    [Fact]
    public void Spin2_IsTheOneDimensionalZeroBracketWitness()
    {
        var algebra = FiniteLieAlgebra<long, PrimeField<ModulusSeven>>.Spanned(
            Spin2MatrixLieGroup<long, PrimeField<ModulusSeven>>.Basis, Spin2MatrixLieGroup<long, PrimeField<ModulusSeven>>.MatrixSize);

        Assert.Equal(1, algebra.Dimension);
        Assert.Single(algebra.Center());
    }

    // The even units of the Clifford algebra of the plane: the ones the matrix group holds are those with a² + b² = 1.
    // Over F_7 there are 8, since the solutions of a² + b² = 1 number 7 + 1 when −1 is not a square.
    [Fact]
    public void Spin2_IsTheUnitEvenElements()
    {
        var plane = new CliffordAlgebra<long, PrimeField<ModulusSeven>>(1, 1);
        var members = 0;

        for (var a = 0L; a < 7; a++)
        {
            for (var b = 0L; b < 7; b++)
            {
                var isUnit = plane.Multiply(Sum((a, 0b00), (b, 0b11)), Sum((a, 0b00), (-b, 0b11))).Equals(Sum((1, 0b00)));
                Assert.Equal(isUnit, Spin2MatrixLieGroup<long, PrimeField<ModulusSeven>>.Contains([a, (7 - b) % 7, b, a]));
                members += isUnit ? 1 : 0;
            }
        }

        Assert.Equal(8, members);
    }

    private static FormalSum<uint, long> Sum(params (long Coefficient, uint Blade)[] terms) =>
        FreeModule<uint, long, PrimeField<ModulusSeven>>.Sum(terms.Select(term => ((term.Coefficient % 7 + 7) % 7, term.Blade)));

    private readonly struct ModulusSeven : IPrimeModulus
    {
        public static long Value => 7;
    }
}
