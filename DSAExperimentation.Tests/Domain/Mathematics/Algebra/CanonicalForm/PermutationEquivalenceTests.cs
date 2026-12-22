using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;
using DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.CanonicalForm;

// The review's symmetry capability: equivalence of permutations is a relation a consumer names.
// Exact and conjugate relations agree on equal permutations and differ on relabelled ones, which is
// what makes the relation an axis rather than an assumption.
public sealed partial class PermutationEquivalenceTests
{
    [Fact]
    public void ExactRelation_HoldsOnlyForTheSameFunction()
    {
        var twoCycle = Permutation.FromCycles(4, [0, 1]);
        var relabelled = Permutation.FromCycles(4, [2, 3]);

        Assert.True(new ExactPermutationEquivalence().AreEquivalent(twoCycle, twoCycle));
        Assert.False(new ExactPermutationEquivalence().AreEquivalent(twoCycle, relabelled));
    }

    [Fact]
    public void ConjugateRelation_HoldsForRelabelledPermutations()
    {
        var twoCycle = Permutation.FromCycles(4, [0, 1]);
        var relabelled = Permutation.FromCycles(4, [2, 3]);

        Assert.True(new ConjugatePermutationEquivalence().AreEquivalent(twoCycle, relabelled));
        Assert.False(new ExactPermutationEquivalence().AreEquivalent(twoCycle, relabelled));
    }

    [Fact]
    public void ConjugateRelation_SeparatesDifferentCycleTypes()
    {
        var oneTwoCycle = Permutation.FromCycles(4, [0, 1]);
        var twoTwoCycles = Permutation.FromCycles(4, [0, 1], [2, 3]);

        Assert.False(new ConjugatePermutationEquivalence().AreEquivalent(oneTwoCycle, twoTwoCycles));

        // Three cycles either way - 3+1+1 against 2+2+1 - so only the lengths separate them: the
        // type is held apart from the cycle count, which a relation counting cycles would confuse.
        var threeCycle = Permutation.FromCycles(5, [0, 1, 2]);
        var twoTwoCyclesDegreeFive = Permutation.FromCycles(5, [0, 1], [2, 3]);

        Assert.False(new ConjugatePermutationEquivalence().AreEquivalent(threeCycle, twoTwoCyclesDegreeFive));
    }

    [Fact]
    public void ConjugateRelation_SeparatesDegrees()
    {
        var degreeThree = Permutation.Identity(3);
        var degreeFour = Permutation.Identity(4);

        Assert.False(new ConjugatePermutationEquivalence().AreEquivalent(degreeThree, degreeFour));
        Assert.True(new ConjugatePermutationEquivalence().AreEquivalent(degreeThree, Permutation.Identity(3)));
    }

    [Fact]
    public void RelationsAgreeOnEqualPermutations()
    {
        var permutation = Permutation.FromCycles(5, [0, 2, 4]);

        Assert.True(new ExactPermutationEquivalence().AreEquivalent(permutation, permutation));
        Assert.True(new ConjugatePermutationEquivalence().AreEquivalent(permutation, permutation));
    }
}
