using DSAExperimentation.Relations.Spaces;
using DSAExperimentation.Relations.Spaces.Classes;

namespace DSAExperimentation.Tests.Relations.Spaces.Classes;

public sealed class SupportVectorMachineTests
{
    // A textbook case: the boundary is x/2 + y/2 = 2, held by the first and the last example.
    [Fact]
    public void ThreePoints_HaveTheBoundaryWorkedByHand()
    {
        var machine = SupportVectorMachine.Train([[3.0, 3.0], [4.0, 3.0], [1.0, 1.0]], [1, 1, -1], Kernels.Linear);

        Assert.Equal(0.25, machine.Multipliers[0], 9);
        Assert.Equal(0.0, machine.Multipliers[1], 9);
        Assert.Equal(0.25, machine.Multipliers[2], 9);
        Assert.Equal(-2.0, machine.Offset, 9);
        Assert.Equal(1.5, machine.Score([4.0, 3.0]), 9);
    }

    // With the kernel (1 + x·y)² the exclusive or is separated by the product of the two coordinates.
    [Fact]
    public void ExclusiveOr_IsSeparatedByAProduct()
    {
        var machine = SupportVectorMachine.Train(
            [[-1.0, -1.0], [-1.0, 1.0], [1.0, -1.0], [1.0, 1.0]], [-1, 1, 1, -1],
            (left, right) => Kernels.Polynomial(left, right, degree: 2, constant: 1.0));

        Assert.All(machine.Multipliers, multiplier => Assert.Equal(0.125, multiplier, 9));
        Assert.Equal(-6.0, machine.Score([2.0, 3.0]), 8);
        Assert.Equal(1, machine.Predict([-0.5, 0.25]));
    }

    [Theory]
    [InlineData(double.PositiveInfinity, 1.0)]
    [InlineData(0.25, 0.5)]
    public void ASmallPenalty_LetsExamplesIntoTheMargin(double penalty, double expectedScore)
    {
        var machine = SupportVectorMachine.Train([[-1.0], [1.0]], [-1, 1], Kernels.Linear, penalty);

        Assert.Equal(expectedScore, machine.Score([1.0]), 9);
        Assert.Equal(-expectedScore, machine.Score([-1.0]), 9);
    }

    [Fact]
    public void AMislabelledExample_DoesNotStopTheTraining()
    {
        var machine = SupportVectorMachine.Train(
            [[-3.0], [-2.0], [2.5], [2.0], [3.0]], [-1, -1, -1, 1, 1], Kernels.Linear, penalty: 1.0);

        Assert.Equal(-1, machine.Predict([-2.0]));
        Assert.Equal(1, machine.Predict([2.0]));
        Assert.Equal(1.0, machine.Multipliers[2], 9);
    }

    [Fact]
    public void NoDirection_HasAWiderMargin()
    {
        var random = new Random(61);
        for (var round = 0; round < 40; round++)
        {
            var angle = random.NextDouble() * Math.Tau;
            var (across, along) = (Math.Cos(angle), Math.Sin(angle));
            var labels = Enumerable.Range(0, 14).Select(index => index % 2 == 0 ? 1 : -1).ToArray();
            var features = labels.Select(label =>
            {
                var (distance, slide) = (label * (0.5 + (2.0 * random.NextDouble())), 4.0 * random.NextDouble());
                return (double[])[(distance * across) - (slide * along), (distance * along) + (slide * across)];
            }).ToArray();

            var machine = SupportVectorMachine.Train(features, labels, Kernels.Linear);
            var margin = 1.0 / Math.Sqrt(machine.Multipliers.Sum());
            var widest = CandidateAngles(features, labels).Max(candidate => Gap(features, labels, candidate));

            Assert.Equal(widest, margin, 1e-9);
            Assert.All(features.Zip(labels), pair => Assert.True(pair.Second * machine.Score(pair.First) >= 1.0 - 1e-7));
        }
    }

    [Fact]
    public void OneClassAlone_IsRefused() =>
        Assert.Throws<ArgumentException>(() => SupportVectorMachine.Train([[0.0], [1.0]], [1, 1], Kernels.Linear));

    // The shortest way between two polygons joins two corners, or a corner and a side it is perpendicular to. So the
    // widest gap lies along the line between two examples of different classes, or across one between two of the same.
    private static IEnumerable<double> CandidateAngles(double[][] features, int[] labels) =>
        from first in Enumerable.Range(0, features.Length)
        from second in Enumerable.Range(0, features.Length)
        where first != second
        let direction = Math.Atan2(features[first][1] - features[second][1], features[first][0] - features[second][0])
        select labels[first] == labels[second] ? direction + (Math.PI / 2.0) : direction;

    // Half the distance between the two classes along one direction.
    private static double Gap(double[][] features, int[] labels, double angle)
    {
        var heights = features.Select(feature => (feature[0] * Math.Cos(angle)) + (feature[1] * Math.Sin(angle))).ToArray();
        return (heights.Where((_, index) => labels[index] > 0).Min() - heights.Where((_, index) => labels[index] < 0).Max()) / 2.0;
    }
}
