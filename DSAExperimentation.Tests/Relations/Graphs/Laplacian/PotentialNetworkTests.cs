using DSAExperimentation.Relations.Graphs.Laplacian;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;
using Exact = DSAExperimentation.Relations.Graphs.Laplacian.PotentialNetwork<
    DSAExperimentation.Values.Numbers.Fractions.Rational,
    DSAExperimentation.Transformations.LinearMaps.Elimination.ExactElimination<
        DSAExperimentation.Values.Numbers.Fractions.Rational, DSAExperimentation.Values.Numbers.Fractions.Rational>>;
using Rounded = DSAExperimentation.Relations.Graphs.Laplacian.PotentialNetwork<
    double, DSAExperimentation.Transformations.LinearMaps.Elimination.RealElimination>;

namespace DSAExperimentation.Tests.Relations.Graphs.Laplacian;

// The laws of a network are checked over fractions, where a balance is 0 and not nearly 0.
public sealed class PotentialNetworkTests
{
    private const int Repetitions = 60;

    // The puzzle of the cube whose 12 edges are resistors of 1 ohm: the resistance between two corners, by how many edges
    // lie between them.
    [Theory]
    [InlineData(0b001, 7, 12)]
    [InlineData(0b011, 3, 4)]
    [InlineData(0b111, 5, 6)]
    public void Potentials_OfACubeOfResistors_GiveTheKnownResistances(int corner, int numerator, int denominator)
    {
        var edges = Enumerable.Range(0, 8).SelectMany(from => new[] { 1, 2, 4 }.Where(bit => (from & bit) == 0).Select(bit => (from, from | bit, Rational.One)));
        var potentials = new Exact(8, edges).Potentials(Ground(corner), new Dictionary<int, Rational> { [0] = 1 });

        Assert.Equal(new Rational(numerator, denominator), potentials![0]);
    }

    [Fact]
    public void Potentials_OfAnyNetwork_BalanceEveryFreeVertexAndLieBetweenTheNeighbors()
    {
        foreach (var (count, branches, random) in Networks())
        {
            var network = new Exact(count, branches);
            var held = new Dictionary<int, Rational> { [0] = random.Next(-5, 6), [count - 1] = random.Next(-5, 6) };
            var source = random.Next(1, count - 1);
            var still = network.Potentials(held)!;
            var fed = network.Potentials(held, new Dictionary<int, Rational> { [source] = 3 })!;

            foreach (var vertex in Enumerable.Range(1, count - 2))
            {
                var neighbors = branches.Where(branch => branch.From != branch.To && (branch.From == vertex || branch.To == vertex))
                    .Select(branch => still[branch.From == vertex ? branch.To : branch.From]).ToArray();

                Assert.Equal(0, network.Supplies(still)[vertex]);
                Assert.Equal(vertex == source ? 3 : 0, network.Supplies(fed)[vertex]);
                Assert.True(neighbors.Min() <= still[vertex] && still[vertex] <= neighbors.Max());
            }

            Assert.Equal(0, network.Supplies(fed).Aggregate((sum, supply) => sum + supply));
        }
    }

    // Tellegen's theorem: what the branches use up is what the vertices are given.
    [Fact]
    public void Flows_TimesTheirDrops_AddUpToWhatTheVerticesAreGiven()
    {
        foreach (var (count, branches, random) in Networks())
        {
            var network = new Exact(count, branches);
            var potentials = network.Potentials(Ground(0), new Dictionary<int, Rational> { [1] = random.Next(-5, 6), [2] = random.Next(-5, 6) })!;
            var used = branches.Zip(network.Flows(potentials), (branch, flow) => flow * (potentials[branch.From] - potentials[branch.To]));
            var given = network.Supplies(potentials).Zip(potentials, (supply, potential) => supply * potential);

            Assert.Equal(used.Aggregate((sum, part) => sum + part), given.Aggregate((sum, part) => sum + part));
        }
    }

    // What a source at one vertex does at another is what the same source there does here.
    [Fact]
    public void Potentials_WithSourceAndReadingExchanged_AreTheSame()
    {
        foreach (var (count, branches, _) in Networks())
        {
            var network = new Exact(count, branches);

            Assert.Equal(
                network.Potentials(Ground(0), new Dictionary<int, Rational> { [1] = 1 })![2],
                network.Potentials(Ground(0), new Dictionary<int, Rational> { [2] = 1 })![1]);
        }
    }

    [Fact]
    public void Potentials_InRoundedNumbers_AreNearTheExactOnes()
    {
        foreach (var (count, branches, _) in Networks())
        {
            var exact = new Exact(count, branches).Potentials(Ground(0), new Dictionary<int, Rational> { [1] = 1 })!;
            var rounded = new Rounded(count, branches.Select(branch => (branch.From, branch.To, Rounding(branch.Conductance))))
                .Potentials(new Dictionary<int, double> { [0] = 0.0 }, new Dictionary<int, double> { [1] = 1.0 })!;

            Assert.All(exact.Zip(rounded), pair => Assert.Equal(Rounding(pair.First), pair.Second, 1e-10));
        }
    }

    // A rod between two walls at 0 that is loaded all along: finite elements of one dimension are a path of springs.
    [Fact]
    public void Potentials_OfAPath_AreItsFiniteElements()
    {
        const int Intervals = 12;
        const double Step = 1.0 / Intervals;
        var network = new Rounded(Intervals + 1, Enumerable.Range(0, Intervals).Select(left => (left, left + 1, 1.0 / Step)));
        var potentials = network.Potentials(
            new Dictionary<int, double> { [0] = 0.0, [Intervals] = 0.0 }, Enumerable.Range(1, Intervals - 1).ToDictionary(vertex => vertex, _ => Step))!;

        Assert.All(FiniteElement1D.SolvePoisson(Intervals).Zip(potentials), pair => Assert.Equal(pair.First, pair.Second, 1e-12));
    }

    // The vertex 3 gets what keeps 1 and 2 equal: 1 is held at 5, so 3 stands as far above 5 as the two branches say.
    [Fact]
    public void Potentials_WithAnEquality_SupplyTheThirdVertex()
    {
        var network = new Exact(4, [(0, 2, 1), (2, 3, new Rational(1, 2))]);
        var held = new Dictionary<int, Rational> { [0] = 0, [1] = 5 };
        var potentials = network.Potentials(held, equalities: [(1, 2, 3)])!;

        Assert.Equal([0, 5, 5, 15], potentials);
        Assert.Equal([-5, 0, 0, 5], network.Supplies(potentials));
        Assert.Throws<ArgumentException>(() => network.Potentials(held, equalities: [(1, 2, 0)]));
        Assert.Throws<ArgumentException>(() => network.Potentials(held, equalities: [(1, 2, 3), (0, 2, 3)]));
    }

    [Fact]
    public void Potentials_OfAVertexThatHangsLoose_AreNotDetermined()
    {
        Assert.Null(new Exact(3, [(0, 1, 1)]).Potentials(Ground(0)));
        Assert.Null(new Exact(4, [(0, 2, 1)]).Potentials(new Dictionary<int, Rational> { [0] = 0, [1] = 5 }, equalities: [(1, 2, 3)]));
        Assert.Throws<ArgumentException>(() => new Exact(2, [(0, 2, 1)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Exact(0, []));
    }

    private static Dictionary<int, Rational> Ground(int vertex) => new() { [vertex] = 0 };

    private static double Rounding(Rational value) => (double)value.Numerator / (double)value.Denominator;

    // Connected networks, some branches of which join the same vertices or go back to their own.
    private static IEnumerable<(int Count, (int From, int To, Rational Conductance)[] Branches, Random Random)> Networks()
    {
        var random = new Random(31);
        for (var repetition = 0; repetition < Repetitions; repetition++)
        {
            var count = random.Next(3, 8);
            yield return (
                count,
                [
                    .. Enumerable.Range(1, count - 1).Select(vertex => (random.Next(vertex), vertex, Conductance())),
                    .. Enumerable.Range(0, random.Next(6)).Select(_ => (random.Next(count), random.Next(count), Conductance())),
                ],
                random);
        }

        Rational Conductance() => new(random.Next(1, 10), random.Next(1, 5));
    }
}
