using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;
using DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.CanonicalForm;

// The review's canonical-form capability under relabelling: conjugate permutations share one
// representative, different classes do not, and the two strategies agree.
public sealed partial class PermutationCanonicalFormTests
{
    [Fact]
    public void Conjugates_ShareTheRepresentative()
    {
        var twoCycle = Permutation.FromCycles(4, [0, 1]);
        var relabelled = Permutation.FromCycles(4, [2, 3]);

        Assert.Equal(
            new CycleRelabellingCanonicalForm().Canonical(twoCycle),
            new CycleRelabellingCanonicalForm().Canonical(relabelled));
    }

    [Fact]
    public void DifferentClasses_HaveDifferentRepresentatives()
    {
        var oneTwoCycle = Permutation.FromCycles(4, [0, 1]);
        var twoTwoCycles = Permutation.FromCycles(4, [0, 1], [2, 3]);

        Assert.NotEqual(
            new CycleTypeCanonicalForm().Canonical(oneTwoCycle),
            new CycleTypeCanonicalForm().Canonical(twoTwoCycles));
    }

    [Fact]
    public void Representative_IsConjugateEquivalentToTheInput()
    {
        var random = new Random(20261205);

        for (var sample = 0; sample < 100; sample++)
        {
            var images = Enumerable.Range(0, random.Next(1, 9)).ToArray();
            random.Shuffle(images);
            var permutation = Permutation.FromImages(images);

            var representative = new CycleRelabellingCanonicalForm().Canonical(permutation);

            Assert.True(new ConjugatePermutationEquivalence().AreEquivalent(permutation, representative));
        }
    }

    [Fact]
    public void BothStrategies_AgreeOnRandomPermutations()
    {
        var random = new Random(11);

        for (var sample = 0; sample < 100; sample++)
        {
            var images = Enumerable.Range(0, random.Next(1, 9)).ToArray();
            random.Shuffle(images);
            var permutation = Permutation.FromImages(images);

            Assert.Equal(
                new CycleRelabellingCanonicalForm().Canonical(permutation),
                new CycleTypeCanonicalForm().Canonical(permutation));
        }
    }

    [Fact]
    public void CanonicalForm_IsIdempotent()
    {
        var permutation = Permutation.FromCycles(6, [0, 2, 4], [1, 5]);

        var once = new CycleRelabellingCanonicalForm().Canonical(permutation);
        var twice = new CycleRelabellingCanonicalForm().Canonical(once);

        Assert.Equal(once, twice);
    }

    [Fact]
    public void Identity_IsItsOwnRepresentative()
    {
        var identity = Permutation.Identity(4);

        Assert.Equal(identity, new CycleRelabellingCanonicalForm().Canonical(identity));
        Assert.Equal(identity, new CycleTypeCanonicalForm().Canonical(identity));
    }
}
