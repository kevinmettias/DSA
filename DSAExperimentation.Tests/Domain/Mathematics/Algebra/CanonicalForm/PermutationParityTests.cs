using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;
using DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.CanonicalForm;

// The review's parity capability: two independent theorems decide a permutation's sign, and they must
// agree on every permutation, not only on the hand cases.
public sealed partial class PermutationParityTests
{
    public static TheoryData<int[]> SignCases => new()
    {
        { [0, 1, 2] },
        { [1, 0, 2] },
        { [1, 2, 0] },
        { [2, 1, 0] },
        { [0, 1, 2, 3, 4] },
        { [4, 3, 2, 1, 0] },
    };

    [Theory]
    [MemberData(nameof(SignCases))]
    public void BothStrategies_AgreeOnTheSign(int[] images)
    {
        var permutation = Permutation.FromImages(images);
        var cycleSign = new CycleCountParity().Sign(permutation);
        var inversionSign = new InversionCountParity().Sign(permutation);

        Assert.Equal(cycleSign, inversionSign);
        Assert.True(cycleSign is PermutationCycles.EvenSign or PermutationCycles.OddSign);
    }

    [Fact]
    public void BothStrategies_AgreeOnRandomPermutations()
    {
        var random = new Random(20261205);

        for (var sample = 0; sample < 100; sample++)
        {
            var images = Enumerable.Range(0, random.Next(1, 9)).ToArray();
            random.Shuffle(images);
            var permutation = Permutation.FromImages(images);

            Assert.Equal(
                new CycleCountParity().Sign(permutation),
                new InversionCountParity().Sign(permutation));
        }
    }

    [Fact]
    public void Sign_IdentifiesTheKnownCases()
    {
        var identity = Permutation.Identity(4);
        var transposition = Permutation.FromCycles(4, [0, 1]);
        var threeCycle = Permutation.FromCycles(4, [0, 1, 2]);

        Assert.Equal(PermutationCycles.EvenSign, new InversionCountParity().Sign(identity));
        Assert.Equal(PermutationCycles.OddSign, new InversionCountParity().Sign(transposition));
        Assert.Equal(PermutationCycles.EvenSign, new InversionCountParity().Sign(threeCycle));
    }
}
