using DSAExperimentation.Algorithms.Search.LocalSearch;

namespace DSAExperimentation.Tests.Algorithms.Search.LocalSearch;

public sealed class SimulatedAnnealingTests
{
    // At a fixed temperature the share of the time spent in a state is e^(−cost/temperature) over the sum of them.
    [Fact]
    public void AtOneTemperature_TheStatesHaveTheSharesOfBoltzmann()
    {
        double[] costs = [0.0, 1.0, 0.5, 2.0, 0.2];
        const double Temperature = 0.8;
        const int Steps = 400_000;
        var visits = new int[costs.Length];

        SimulatedAnnealing.Minimize(
            0,
            (state, below) =>
            {
                visits[state]++;
                return (state + (below(2) == 0 ? 1 : 4)) % 5;
            },
            state => costs[state], _ => Temperature, Steps, seed: 149);

        var whole = costs.Sum(cost => Math.Exp(-cost / Temperature));
        Assert.All(costs.Zip(visits), pair => Assert.Equal(Math.Exp(-pair.First / Temperature) / whole, (double)pair.Second / Steps, 0.005));
    }

    // Two hollows, the deeper one behind a hill.
    [Theory]
    [InlineData(0.0, 4)]
    [InlineData(3.0, 15)]
    public void AHill_IsOnlyCrossedWithSomeHeat(double heat, int expected)
    {
        double[] heights = [9, 7, 5, 3, 1, 2, 3, 4, 5, 4, 3, 2, 1, 0, -1, -2, 0, 2, 4, 6];

        var (state, cost) = SimulatedAnnealing.Minimize(
            0, (state, below) => Math.Clamp(state + (2 * below(2)) - 1, 0, heights.Length - 1), state => heights[state],
            step => heat * (1.0 - (step / 20_000.0)), 20_000, seed: 7);

        Assert.Equal((expected, heights[expected]), (state, cost));
    }

    // With so much heat the walk ends anywhere, but the answer is the best state that it came through.
    [Fact]
    public void TheBestStateOnTheWay_IsTheAnswer()
    {
        for (var seed = 0UL; seed < 20; seed++)
        {
            var least = double.PositiveInfinity;

            var (state, cost) = SimulatedAnnealing.Minimize(
                50, (state, below) => state + (2 * below(2)) - 1, Cost, _ => 1e9, 1_000, seed);

            Assert.Equal((least, least), (Math.Abs(state - 30.5), cost));

            double Cost(int place)
            {
                least = Math.Min(least, Math.Abs(place - 30.5));
                return Math.Abs(place - 30.5);
            }
        }
    }

    [Fact]
    public void WithoutSteps_TheStartIsTheAnswer() =>
        Assert.Equal((3, 9.0), SimulatedAnnealing.Minimize(3, (state, _) => state + 1, state => state * state, _ => 1.0, 0, 1));
}
