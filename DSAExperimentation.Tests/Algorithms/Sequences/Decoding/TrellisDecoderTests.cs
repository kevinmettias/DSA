using DSAExperimentation.Algorithms.Sequences.Decoding;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Decoding;

// The decoder against every path of small random trellises, scored one by one. Scores are integers of either sign, few
// enough that ties are common, so the path is checked by its own score as well as the score returned.
public sealed partial class TrellisDecoderTests
{
    private const int Seed = 11;
    private const int Trellises = 100;
    private const int MostSteps = 6;
    private const int MostStates = 4;
    private const int ScoreBound = 5;

    [Fact]
    public void BestPath_SmallTrellises_ScoresTheBestOfEveryPath()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trellises; trial++)
        {
            var trellis = RandomTrellis(random, random.Next(1, MostSteps + 1), random.Next(1, MostStates + 1));
            var (score, path) = TrellisDecoder.BestPath(trellis);

            Assert.Equal(EveryPath(trellis).Max(candidate => ScoreOf(trellis, candidate)), score);
            Assert.Equal(score, ScoreOf(trellis, path));
        }
    }

    [Fact]
    public void BestPath_EveryPathEqual_StaysInTheFirstState() =>
        Assert.Equal([0, 0, 0], TrellisDecoder.BestPath(new TableTrellis(new double[3, 2], new double[2, 2])).Path);

    [Fact]
    public void BestPath_NoStepOrNoState_Throws()
    {
        Assert.Throws<ArgumentException>(() => TrellisDecoder.BestPath(new TableTrellis(new double[0, 2], new double[2, 2])));
        Assert.Throws<ArgumentException>(() => TrellisDecoder.BestPath(new TableTrellis(new double[2, 0], new double[0, 0])));
    }

    private static TableTrellis RandomTrellis(Random random, int steps, int states) =>
        new(RandomTable(random, steps, states), RandomTable(random, states, states));

    private static double[,] RandomTable(Random random, int rows, int columns)
    {
        var table = new double[rows, columns];

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                table[row, column] = random.Next(-ScoreBound, ScoreBound + 1);
            }
        }

        return table;
    }

    private static IEnumerable<int[]> EveryPath(TableTrellis trellis) =>
        Enumerable.Range(1, trellis.StepCount).Aggregate(
            (IEnumerable<int[]>)[[]],
            (paths, _) => paths.SelectMany(path => Enumerable.Range(0, trellis.StateCount).Select(state => (int[])[.. path, state])));

    private static double ScoreOf(TableTrellis trellis, int[] path) =>
        path.Select((state, step) => trellis.Enter(step, state) + (step == 0 ? 0 : trellis.Move(path[step - 1], state))).Sum();

    private readonly struct TableTrellis(double[,] enter, double[,] move) : ITrellis
    {
        public int StepCount => enter.GetLength(0);

        public int StateCount => enter.GetLength(1);

        public double Enter(int step, int state) => enter[step, state];

        public double Move(int from, int to) => move[from, to];
    }
}
