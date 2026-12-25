using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// A module over the two by two matrices is a sum of copies of the column space, whatever basis it is written in,
// and its linear maps are matrices over the field: b by a of them from a copies to b.
public sealed class MoritaEquivalenceTests
{
    [Fact]
    public void ColumnSpace_MakesTheTwoModuleCategoriesEquivalent()
    {
        Assert.True(MoritaEquivalence.EquivalentModuleCategoriesOnSmallExample<ModuloTwo>(3));
        Assert.True(MoritaEquivalence.EquivalentModuleCategoriesOnSmallExample<ModuloSeven>());
    }

    [Fact]
    public void HomDimension_BetweenModulesInAnyBasis_IsTheProductOfTheirCopies()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 20; round++)
        {
            var source = random.Next(1, 4);
            var target = random.Next(1, 4);
            var first = InAnotherBasis<ModuloSeven>(MoritaEquivalence.TensorModule<ModuloSeven>(source), random);
            var second = InAnotherBasis<ModuloSeven>(MoritaEquivalence.TensorModule<ModuloSeven>(target), random);

            Assert.True(MoritaEquivalence.IsModule<ModuloSeven>(first));
            Assert.True(MoritaEquivalence.ComesFromAFieldSpace<ModuloSeven>(first));
            Assert.Equal(source, MoritaEquivalence.CornerDimension<ModuloSeven>(first));
            Assert.Equal(source * target, MoritaEquivalence.HomDimension<ModuloSeven>(first, second));
        }
    }

    // Four identity matrices multiply to one another, but E11 E22 has to be zero.
    [Fact]
    public void IsModule_OfMatricesThatBreakTheRelations_IsFalse()
    {
        var identity = MoritaEquivalence.IdentityMatrix<ModuloSeven>(2);

        Assert.False(MoritaEquivalence.IsModule<ModuloSeven>([identity, identity, identity, identity]));
        Assert.Throws<ArgumentException>(() => MoritaEquivalence.IsModule<ModuloSeven>([identity]));
    }

    // Row operations on one side undone by column operations on the other: P A P^-1 for a P built from them.
    private static long[][][] InAnotherBasis<TModulus>(long[][][] action, Random random)
        where TModulus : struct, IPrimeModulus
    {
        var size = action[0].Length;

        for (var step = 0; step < 4 * size; step++)
        {
            var (first, second) = (random.Next(size), random.Next(size));

            if (first == second)
            {
                continue;
            }

            var factor = random.NextInt64(1, TModulus.Value);
            var change = MoritaEquivalence.IdentityMatrix<TModulus>(size);
            var undo = MoritaEquivalence.IdentityMatrix<TModulus>(size);
            change[first][second] = factor;
            undo[first][second] = TModulus.Value - factor;
            action = [.. action.Select(matrix => MoritaEquivalence.MultiplyMatrix<TModulus>(MoritaEquivalence.MultiplyMatrix<TModulus>(change, matrix), undo))];
        }

        return action;
    }
}
