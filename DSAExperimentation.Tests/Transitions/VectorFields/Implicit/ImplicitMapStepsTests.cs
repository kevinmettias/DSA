using DSAExperimentation.Relations.Graphs.Laplacian;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Transitions.VectorFields;
using DSAExperimentation.Transitions.VectorFields.Implicit;
using DSAExperimentation.Transitions.VectorFields.RungeKutta;

namespace DSAExperimentation.Tests.Transitions.VectorFields.Implicit;

public sealed class ImplicitMapStepsTests
{
    private const int Side = 24;
    private const double Spacing = 1.0 / (Side + 1);
    private const double Conductivity = 0.1;

    private static readonly GridLaplacian Plate = new(new LatticeBox([Side, Side], wraps: false), Spacing);

    // sin(πx) sin(πy) keeps its shape on a plate held at 0 around the edge and dies out by the same factor in every step:
    // the one the rule gives for its eigenvalue, 2 · 4/h² · sin²(πh/2).
    [Fact]
    public void Integrate_LetsAWaveOfHeatDieOutByTheRulesFactor()
    {
        AssertFactor<BackwardEuler>(z => 1 / (1 + z));
        AssertFactor<ImplicitTrapezoid>(z => (1 - (z / 2)) / (1 + (z / 2)));

        static void AssertFactor<TRule>(Func<double, double> factorOf)
            where TRule : struct, IImplicitRule
        {
            const double Step = 0.05;
            const int Steps = 7;
            double[] wave = [.. Enumerable.Range(0, Side * Side).Select(cell => WaveAt(cell / Side) * WaveAt(cell % Side))];
            var eigenvalue = 8 / (Spacing * Spacing) * Math.Pow(Math.Sin(Math.PI * Spacing / 2), 2);
            var factor = Math.Pow(factorOf(Step * Conductivity * eigenvalue), Steps);
            var end = ImplicitMapSteps.Integrate<TRule, GridLaplacian>(Plate, Conductivity, wave, Step, Steps);

            Assert.All(wave.Zip(end), pair => Assert.Equal(factor * pair.First, pair.Second, 10));
        }

        static double WaveAt(int place) => Math.Sin(Math.PI * Spacing * (place + 1));
    }

    // From one hot cell, steps many times too long for an explicit method; it explodes, and this does not.
    [Fact]
    public void Integrate_IsStableWhereExplicitStepsExplode()
    {
        var hot = new double[Side * Side];
        hot[300] = 1;
        var explicitly = EvenSteps.Integrate<EulerTableau, MapField<GridLaplacian>>(new(Plate, -Conductivity), 0, hot, 5, 100);
        var implicitly = ImplicitMapSteps.Integrate<BackwardEuler, GridLaplacian>(Plate, Conductivity, hot, 0.05, 100);

        Assert.False(explicitly.End.Max(Math.Abs) < 1e10);
        Assert.All(implicitly, value => Assert.InRange(value, 0, 1));
    }

    // With no way out and no source the heat stays, and spreads until it is even.
    [Fact]
    public void Integrate_KeepsTheHeatOfAClosedPlate()
    {
        var closed = new GridLaplacian(new LatticeBox([10, 10], wraps: false), 0.1, heldAtTheEdge: false);
        var hot = new double[100];
        hot[0] = 100;
        var soon = ImplicitMapSteps.Integrate<ImplicitTrapezoid, GridLaplacian>(closed, 1, hot, 0.001, 5);
        var late = ImplicitMapSteps.Integrate<BackwardEuler, GridLaplacian>(closed, 1, hot, 0.5, 60);

        Assert.Equal(100, soon.Sum(), 8);
        Assert.True(soon[0] > 2);
        Assert.All(late, value => Assert.Equal(1, value, 8));
    }

    // A source against a cold edge settles where the two balance: on a rod, the parabola x(1 - x)/2.
    [Fact]
    public void Integrate_WithASourceSettlesOnThePoissonSolution()
    {
        const int Cells = 19;
        var rod = new GridLaplacian(new LatticeBox([Cells], wraps: false), 1.0 / (Cells + 1));
        var end = ImplicitMapSteps.Integrate<BackwardEuler, GridLaplacian>(rod, 1, new double[Cells], 1, 20, [.. Enumerable.Repeat(1.0, Cells)]);

        Assert.All(end.Select((value, index) => (value, (index + 1.0) / (Cells + 1))), pair => Assert.Equal(pair.Item2 * (1 - pair.Item2) / 2, pair.value, 9));
    }

    [Fact]
    public void Integrate_RefusesWhatDoesNotFit()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ImplicitMapSteps.Integrate<BackwardEuler, GridLaplacian>(Plate, -1, new double[Side * Side], 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ImplicitMapSteps.Integrate<BackwardEuler, GridLaplacian>(Plate, 1, new double[Side * Side], 1, 1, [1.0]));
    }
}
