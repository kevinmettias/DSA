using DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.CanonicalForm;

// The review's symmetry capability: a sequence's canonical form under rotation. Two strategies state
// the same canonical start - the direct comparison and Booth's linear walk - and a brute-force
// reference in these tests decides both on random sequences.
public sealed partial class RotationCanonicalFormTests
{
    [Fact]
    public void CanonicalStart_HandCases_AnswerTheLeastRotation()
    {
        Assert.Equal(0, StartOf<NaiveRotationCanonicalForm<int>>([]));
        Assert.Equal(0, StartOf<NaiveRotationCanonicalForm<int>>([7]));
        Assert.Equal(1, StartOf<NaiveRotationCanonicalForm<int>>([2, 1, 2, 1]));
        Assert.Equal(0, StartOf<NaiveRotationCanonicalForm<int>>([1, 2, 1, 2]));
        Assert.Equal(2, StartOf<NaiveRotationCanonicalForm<int>>([2, 2, 1]));
        Assert.Equal(0, StartOf<NaiveRotationCanonicalForm<int>>([1, 2, 3]));
        Assert.Equal(1, StartOf<NaiveRotationCanonicalForm<int>>([3, 1, 2]));
        Assert.Equal(2, StartOf<NaiveRotationCanonicalForm<int>>([3, 2, 1]));
    }

    [Fact]
    public void BothStrategies_AgreeOnEveryHandCase()
        => Assert.Equal(
            StartOf<NaiveRotationCanonicalForm<int>>([2, 1, 2, 1]),
            StartOf<BoothRotationCanonicalForm<int>>([2, 1, 2, 1]));

    [Fact]
    public void BothStrategies_MatchTheBruteForceReferenceOnRandomSequences()
    {
        var random = new Random(20261204);

        for (var sample = 0; sample < 200; sample++)
        {
            var sequence = new int[random.Next(0, 9)];

            for (var index = 0; index < sequence.Length; index++)
            {
                sequence[index] = random.Next(0, 4);
            }

            var expected = ReferenceStart(sequence);

            Assert.Equal(expected, StartOf<NaiveRotationCanonicalForm<int>>(sequence));
            Assert.Equal(expected, StartOf<BoothRotationCanonicalForm<int>>(sequence));
        }
    }

    private static int StartOf<TForm>(int[] sequence)
        where TForm : struct, IRotationCanonicalForm<int>
        => TForm.CanonicalStart(sequence);

    private static int ReferenceStart(int[] sequence)
    {
        if (sequence.Length == 0)
        {
            return 0;
        }

        var least = 0;

        for (var start = 1; start < sequence.Length; start++)
        {
            for (var offset = 0; offset < sequence.Length; offset++)
            {
                var candidate = sequence[(start + offset) % sequence.Length];
                var incumbent = sequence[(least + offset) % sequence.Length];

                if (candidate < incumbent)
                {
                    least = start;
                    break;
                }

                if (candidate > incumbent)
                {
                    break;
                }
            }
        }

        return least;
    }
}
