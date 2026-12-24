using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Domain.Devices.Jugs;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Domain.Devices.Jugs;

// The jugs walked from empty by breadth first search: the volumes they come to are the multiples of the
// capacities' greatest common divisor that fit (Bezout), and the classic puzzles take the classic number
// of steps.
public sealed partial class MeasuringJugsTests
{
    [Theory]
    [InlineData(3, 5)]
    [InlineData(4, 6)]
    [InlineData(7, 11)]
    [InlineData(6, 9)]
    [InlineData(5, 5)]
    public void Next_FromEmpty_MeasuresTheMultiplesOfTheDivisor(int one, int other)
    {
        var steps = StepsFromEmpty(new MeasuringJugs(one, other));
        var measured = steps.Keys.SelectMany(state => state.Volumes).Distinct().Order();
        var divisor = Divisor(one, other);

        Assert.Equal(Enumerable.Range(0, (Math.Max(one, other) / divisor) + 1).Select(times => times * divisor), measured);
    }

    [Fact]
    public void Next_ThreeAndFive_MeasuresFourInSixSteps()
    {
        var steps = StepsFromEmpty(new MeasuringJugs(3, 5));

        Assert.Equal(6, steps.Where(pair => pair.Key.Volumes.Contains(4)).Min(pair => pair.Value));
    }

    [Fact]
    public void Next_ThreeJugs_PoursBetweenEveryPair()
    {
        // Eight measures of wine shared equally with jugs of five and three takes seven pourings.
        var jugs = new MeasuringJugs(8, 5, 3);
        var full = jugs.Next(jugs.Empty, 0);
        var pourings = Walk(new PouringOnly(jugs, 6), full);

        Assert.Equal(12, jugs.MoveCount(full));
        Assert.Equal(7, pourings[new JugVolumes([4, 4, 0])]);
        Assert.All(pourings.Keys, state => Assert.Equal(8, state.Volumes.Sum()));
    }

    [Fact]
    public void MeasuringJugs_NoJugOrOneThatHoldsNothing_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MeasuringJugs([]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new MeasuringJugs(3, 0));
    }

    private static IReadOnlyDictionary<JugVolumes, int> StepsFromEmpty(MeasuringJugs jugs) => Walk(jugs, jugs.Empty);

    private static IReadOnlyDictionary<JugVolumes, int> Walk<TJugs>(TJugs jugs, JugVolumes start)
        where TJugs : struct, ITransition<JugVolumes>
    {
        var steps = new HashVertexMap<JugVolumes, int>();

        _ = Reduce.Graph<
            TransitionSuccessors<JugVolumes, TJugs>, JugVolumes, TransitionChildren<JugVolumes, TJugs>,
            NaturalChildOrder<JugVolumes, TransitionChildren<JugVolumes, TJugs>>, TransitionChildren<JugVolumes, TJugs>,
            BreadthFirstReduceOrder<JugVolumes>, VertexMapDistanceAlgebra<JugVolumes, HashVertexMap<JugVolumes, int>>,
            HashVertexMap<JugVolumes, int>, HashVertexSet<JugVolumes>>(
            new TransitionSuccessors<JugVolumes, TJugs>(jugs), start, steps, new HashVertexSet<JugVolumes>());

        return steps.Values;
    }

    private static int Divisor(int one, int other) => other == 0 ? one : Divisor(other, one % other);

    // The moves after the fills and the empties.
    private readonly struct PouringOnly(MeasuringJugs jugs, int skipped) : ITransition<JugVolumes>
    {
        private readonly MeasuringJugs _jugs = jugs;
        private readonly int _skipped = skipped;

        public int MoveCount(JugVolumes state) => _jugs.MoveCount(state) - _skipped;

        public JugVolumes Next(JugVolumes state, int move) => _jugs.Next(state, move + _skipped);
    }
}
