using DSAExperimentation.Transformations.Permutations;
using DSAExperimentation.Transformations.Permutations.CanonicalForms;

namespace DSAExperimentation.Tests.Transformations.Permutations.CanonicalForms;

// S_3 has cycle types 1^3 (1), 1·2 (3) and 3 (2); its cycle index evaluated at p_k = m gives the
// multiset count binomial(m+2, 3): 4 colors-2 and 10 for m=3. The permutation species has EGF
// coefficients [1,1,1,1], while sets have [1,1,1/2,1/6].
public sealed class SpeciesTests
{
    [Fact]
    public void SymmetricGroupS3_HasKnownCycleTypes()
    {
        var cycleIndex = CycleIndex.SymmetricGroup(3);

        Assert.Equal(6, cycleIndex.Order);
        Assert.Equal(1, cycleIndex.TermCounts["1,1,1"]);
        Assert.Equal(3, cycleIndex.TermCounts["1,2"]);
        Assert.Equal(2, cycleIndex.TermCounts["3"]);
        Assert.Equal(1.0 / 6.0, cycleIndex.Coefficient("1,1,1"), 12);
    }

    [Fact]
    public void SymmetricGroup_CycleIndexEvaluatesToMultisetCounts()
    {
        var cycleIndex = CycleIndex.SymmetricGroup(3);

        Assert.Equal(4.0, cycleIndex.Evaluate([2.0, 2.0, 2.0]), 12);
        Assert.Equal(10.0, cycleIndex.Evaluate([3.0, 3.0, 3.0]), 12);
    }

    [Fact]
    public void SpeciesGeneratingFunctions_MatchKnownCoefficients()
    {
        Assert.Equal([1.0, 1.0, 1.0, 1.0], SpeciesGeneratingFunctions.ExponentialCoefficients(
            SpeciesGeneratingFunctions.LinearOrders(3)));
        Assert.Equal([1.0, 1.0, 0.5, 1.0 / 6.0], SpeciesGeneratingFunctions.ExponentialCoefficients(
            SpeciesGeneratingFunctions.Sets(3)));
    }

    [Fact]
    public void CycleIndex_OfPermutation_UsesExistingCycleDecomposition()
    {
        var transposition = Permutation.FromCycles(3, [0, 1]);
        var cycleIndex = CycleIndex.OfPermutations([transposition]);

        Assert.Equal(1, cycleIndex.TermCounts["1,2"]);
        Assert.Equal(6.0, cycleIndex.Evaluate([2.0, 3.0, 4.0]), 12);
    }

    // One set per size, so the coefficients are those of e^x: 1/n!, and 21! no longer fits a long.
    [Fact]
    public void ExponentialCoefficients_OfSets_AreInverseFactorialsPastTwentyOne()
    {
        var coefficients = SpeciesGeneratingFunctions.ExponentialCoefficients(Enumerable.Repeat(1, 26).ToArray());

        Assert.Equal(1.0, coefficients[21] / 1.9572941063391263e-20, 12);
        Assert.Equal(1.0, coefficients[25] / 6.4469502843844734e-26, 12);
        Assert.Equal(Math.E, coefficients.Sum(), 12);
    }
}
