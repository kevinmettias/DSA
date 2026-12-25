using DSAExperimentation.Transitions.DecisionProcesses;

namespace DSAExperimentation.Tests.Transitions.DecisionProcesses;

public sealed class QLearningTests
{
    // Going to and fro is best: V0 = 1/2 + V1/2 and V1 = 3 + V0/2, so V0 = 8/3 and V1 = 13/3.
    [Fact]
    public void CertainTransitions_ReachTheFixedPoint()
    {
        var process = new MarkovDecisionProcess(
            2, 2, 0.5,
            [[[0.0, 1.0], [1.0, 0.0]], [[1.0, 0.0], [0.0, 1.0]]],
            [[0.5, 1.0], [3.0, 2.0]]);

        var values = QLearning.Learn(process, samples: 1000, rate: _ => 1.0, seed: 7);

        Assert.Equal(8.0 / 3.0, values[0][0], 9);
        Assert.Equal(7.0 / 3.0, values[0][1], 9);
        Assert.Equal(13.0 / 3.0, values[1][0], 9);
        Assert.Equal(25.0 / 6.0, values[1][1], 9);
    }

    // With one action there is nothing to choose: V0 = 1 + (V0 + V1)/4 and V1 = V0/2, so V0 = 8/5 and V1 = 4/5.
    [Fact]
    public void OneAction_IsAveragedOverChance()
    {
        var process = new MarkovDecisionProcess(2, 1, 0.5, [[[0.5, 0.5]], [[1.0, 0.0]]], [[1.0], [0.0]]);

        var values = QLearning.Learn(process, 200_000, visit => Math.Pow(visit, -0.8), seed: 11);

        Assert.Equal(1.6, values[0][0], 0.01);
        Assert.Equal(0.8, values[1][0], 0.01);
    }

    [Fact]
    public void RandomProcesses_ComeCloseToValueIteration()
    {
        var random = new Random(297);
        for (var round = 0; round < 12; round++)
        {
            var process = new MarkovDecisionProcess(
                3, 2, 0.6,
                [.. Enumerable.Range(0, 3).Select(_ => Enumerable.Range(0, 2).Select(_ => Distribution(random)).ToArray())],
                [.. Enumerable.Range(0, 3).Select(_ => Enumerable.Range(0, 2).Select(_ => random.NextDouble()).ToArray())]);
            var expected = BellmanValueIteration.Solve(process);

            var values = QLearning.Learn(process, 200_000, visit => Math.Pow(visit, -0.8), (ulong)round);

            for (var state = 0; state < 3; state++)
            {
                Assert.Equal(expected[state], values[state].Max(), 0.03);
            }
        }
    }

    [Fact]
    public void WithoutSamples_NothingIsLearned()
    {
        var process = new MarkovDecisionProcess(1, 1, 0.5, [[[1.0]]], [[1.0]]);

        Assert.Equal(0.0, QLearning.Learn(process, 0, _ => 1.0, seed: 1)[0][0]);
        Assert.Equal(1.0, QLearning.Learn(process, 1, _ => 1.0, seed: 1)[0][0]);
        Assert.Equal(1.5, QLearning.Learn(process, 2, _ => 1.0, seed: 1)[0][0]);
        Assert.Throws<ArgumentException>(() => QLearning.Learn(process with { Discount = 1.0 }, 1, _ => 1.0, seed: 1));
    }

    private static double[] Distribution(Random random)
    {
        double[] weights = [random.NextDouble(), random.NextDouble(), random.NextDouble()];
        var total = weights.Sum();
        return [.. weights.Select(weight => weight / total)];
    }
}
