using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes;

// Four algebras known to be L-infinity for reasons outside this repository, and what breaks each: a Lie algebra; the
// graded commutators of a complex's endomorphisms; a Lie algebra with its invariant 3-cocycle as l3 (the string Lie
// 2-algebra); and any antisymmetric bracket at all, once its Jacobiator is made exact by a contracting copy.
public sealed class LInfinityTests
{
    [Fact]
    public void SatisfiesRelations_ALieAlgebra_Holds()
        => Assert.True(LInfinityLaws.SatisfiesRelations(new Operations([0, 0, 0], 2, (order, inputs, output) =>
            order == 2 ? Epsilon(inputs[0], inputs[1], output) : 0), 4));

    [Fact]
    public void SatisfiesRelations_ASymmetricBracket_Fails()
        => Assert.False(LInfinityLaws.SatisfiesRelations(new Operations([0, 0], 2, (order, inputs, output) =>
            order == 2 && inputs[0] == 0 && inputs[1] == 0 && output == 1 ? 1 : 0), 3));

    // The matrices on a complex k -> k with the differential E01: E00 and E11 are even, E01 and E10 odd.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SatisfiesRelations_CommutatorsOfAComplexsEndomorphisms_NeedTheirGradedSigns(bool graded)
    {
        int[] degrees = [0, 1, -1, 0];

        Assert.Equal(graded, LInfinityLaws.SatisfiesRelations(new Operations(degrees, 2, Coefficient), 4));

        long Coefficient(int order, IReadOnlyList<int> inputs, int output) => order switch
        {
            1 => Commutator(1, inputs[0], output),
            2 => Commutator(inputs[0], inputs[1], output),
            _ => 0,
        };

        long Commutator(int left, int right, int output)
        {
            var bothOdd = graded && degrees[left] % 2 != 0 && degrees[right] % 2 != 0;

            return Product(left, right, output) + (bothOdd ? 1 : 6) * Product(right, left, output);
        }

        static long Product(int left, int right, int output)
            => left % 2 == right / 2 && output == left / 2 * 2 + right % 2 ? 1 : 0;
    }

    [Fact]
    public void SatisfiesRelations_AThreeCocycle_Holds()
    {
        Assert.True(LInfinityLaws.SatisfiesRelations(new StringLieTwoAlgebra<ModuloSeven>(1), 5));
        Assert.True(LInfinityLaws.SatisfiesRelations(new StringLieTwoAlgebra<ModuloSeven>(-3), 5));
        Assert.Equal(4, new StringLieTwoAlgebra<ModuloSeven>(-3).Coefficient(3, [0, 1, 2], 3));
        Assert.Equal(3, new StringLieTwoAlgebra<ModuloSeven>(-3).Coefficient(3, [1, 0, 2], 3));
    }

    // Basis x0..x3 of degree 0 and h0..h3 of degree -1 with l1(h) = x. Any antisymmetric bracket on the x's extends, with
    // l3 the negated Jacobiator; without l3 the Jacobi identity fails and nothing makes up for it.
    [Fact]
    public void SatisfiesRelations_AnyBracketWithItsJacobiatorMadeExact_HoldsOnlyWithL3()
    {
        const int Half = 4;
        var random = new Random(55);
        var bracket = new long[Half, Half, Half];

        for (var left = 0; left < Half; left++)
        {
            for (var right = left + 1; right < Half; right++)
            {
                for (var output = 0; output < Half; output++)
                {
                    bracket[left, right, output] = random.Next(7);
                    bracket[right, left, output] = 7 - bracket[left, right, output];
                }
            }
        }

        int[] degrees = [0, 0, 0, 0, -1, -1, -1, -1];

        Assert.True(LInfinityLaws.SatisfiesRelations(new Operations(degrees, 3, Coefficient), 4));
        Assert.False(LInfinityLaws.SatisfiesRelations(new Operations(degrees, 2, Coefficient), 4));

        long Coefficient(int order, IReadOnlyList<int> inputs, int output)
        {
            var lowered = inputs.Count(input => input >= Half);

            return order switch
            {
                1 => lowered == 1 && output == inputs[0] - Half ? 1 : 0,
                2 => lowered <= 1 && output / Half == lowered ? bracket[inputs[0] % Half, inputs[1] % Half, output % Half] : 0,
                3 => lowered == 0 && output >= Half ? 7 * 7 - Jacobiator(inputs[0], inputs[1], inputs[2], output - Half) % 7 : 0,
                _ => 0,
            };
        }

        long Jacobiator(int x, int y, int z, int output)
        {
            var sum = 0L;

            for (var middle = 0; middle < Half; middle++)
            {
                sum += bracket[x, y, middle] * bracket[middle, z, output]
                    + bracket[y, z, middle] * bracket[middle, x, output]
                    + bracket[z, x, middle] * bracket[middle, y, output];
            }

            return sum;
        }
    }

    private static long Epsilon(int first, int second, int third)
        => ((second - first) * (third - first) * (third - second) / 2 + 7) % 7;

    private readonly struct Operations(int[] degrees, int maxOrder, Func<int, IReadOnlyList<int>, int, long> coefficient)
        : ILInfinityAlgebra<PrimeField<ModuloSeven>>
    {
        public int MaxOrder => maxOrder;

        public int Dimension => degrees.Length;

        public int BasisDegree(int basis) => degrees[basis];

        public long Coefficient(int order, IReadOnlyList<int> inputs, int output)
            => order <= maxOrder ? coefficient(order, inputs, output) % 7 : 0;
    }
}
