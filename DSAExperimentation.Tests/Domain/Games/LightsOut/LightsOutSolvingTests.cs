using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Domain.Games.LightsOut;
using DSAExperimentation.Domain.Mathematics.Lattices;
using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Tests.Domain.Games.LightsOut;

// The system solved, as the literature knows it: the n x n classic board's null space has the
// dimensions of OEIS A075462 (2 at n = 5, so a quarter of the 5x5 boards can be solved, each in
// four ways), the 5x5 board with three states has a null space of three, and Merlin's square has
// none. Every solution found darkens its board when its presses are played, a board is solvable
// exactly when it is orthogonal to every quiet pattern, and on 3x3 every one of the 512 boards is
// reached by exactly one set of presses, found by trying them all. The fewest presses that darken a
// board with every light on are 5 on 3x3, 4 on 4x4 and the known 15 on 5x5, and a 2x3 board with three
// states and every light at 1 takes 4, each count found again by a separate Python program trying
// every set of presses.
public sealed partial class LightsOutSolvingTests
{
    private const int LargestSide = 20;
    private const int RandomBoards = 200;
    private const int ClassicSide = 5;
    private const int SmallSide = 3;

    // OEIS A075462, n = 1 to 20: the null space's dimension for the n x n board, over two states.
    private static readonly int[] ClassicNullities = [0, 0, 0, 4, 2, 0, 0, 0, 8, 0, 6, 0, 0, 4, 0, 8, 2, 0, 16, 0];

    [Fact]
    public void NullSpace_SquareClassicBoards_IsOeisA075462() =>
        Assert.Equal(
            ClassicNullities,
            Enumerable.Range(1, LargestSide).Select(side => NullityOf<GridPresses, TwoStateLights>(Square(side))));

    [Fact]
    public void NullSpace_FiveByFiveThreeStates_IsThree() =>
        Assert.Equal(3, NullityOf<GridPresses, ThreeStateLights>(Square(ClassicSide)));

    [Fact]
    public void Rank_MerlinsMagicSquare_IsFull() =>
        Assert.Equal(9, ModularLinearSystem<TwoStateLights>.Rank(LightsOutRules<TwoStateLights>.PressMatrix(default(MerlinsMagicSquare))));

    [Fact]
    public void TrySolve_ClassicBoards_SolvesExactlyTheBoardsOrthogonalToTheQuietPatterns() =>
        AssertSolvesAndDarkens<GridPresses, TwoStateLights>(Square(ClassicSide), new Random(1998));

    [Fact]
    public void TrySolve_ThreeStateBoards_SolvesExactlyTheBoardsOrthogonalToTheQuietPatterns() =>
        AssertSolvesAndDarkens<GridPresses, ThreeStateLights>(Square(ClassicSide), new Random(2000));

    [Fact]
    public void TrySolve_WrappingAndKingsBoards_DarkenWhatTheySolve()
    {
        AssertSolvesAndDarkens<GridPresses, TwoStateLights>(new GridPresses(4, 6, GridDirections.Orthogonal, wraps: true), new Random(46));
        AssertSolvesAndDarkens<GridPresses, ThreeStateLights>(new GridPresses(4, 4, GridDirections.Octilinear, wraps: false), new Random(44));
    }

    [Fact]
    public void TrySolve_MerlinsMagicSquare_SolvesEveryBoard() =>
        AssertSolvesAndDarkens<MerlinsMagicSquare, TwoStateLights>(default, new Random(1978));

    [Fact]
    public void TrySolve_ThreeByThree_FindsTheOnlyPressesOfEveryBoard()
    {
        var rule = Square(SmallSide);
        var cells = rule.LightCount;
        var matrix = LightsOutRules<TwoStateLights>.PressMatrix(rule);

        for (var presses = 0; presses < 1 << cells; presses++)
        {
            var lights = new int[cells];

            for (var button = 0; button < cells; button++)
            {
                if ((presses >> button & 1) != 0)
                {
                    LightsOutRules<TwoStateLights>.Press(rule, lights, button);
                }
            }

            Assert.True(ModularLinearSystem<TwoStateLights>.TrySolve(matrix, LightsOutRules<TwoStateLights>.DarkeningTarget(lights), out var solution));
            Assert.Equal(Enumerable.Range(0, cells).Select(button => (long)(presses >> button & 1)), solution);
        }
    }

    [Theory]
    [InlineData(3, 5)]
    [InlineData(4, 4)]
    [InlineData(5, 15)]
    public void TrySolveLeastSum_EveryLightOn_TakesTheFewestPresses(int side, int fewest) =>
        Assert.Equal(fewest, FewestPressesToDarken<GridPresses, TwoStateLights>(Square(side), lit: 1));

    [Fact]
    public void TrySolveLeastSum_AThreeStateBoard_TakesTheFewestPresses() =>
        Assert.Equal(4, FewestPressesToDarken<GridPresses, ThreeStateLights>(new GridPresses(2, 3, GridDirections.Orthogonal, wraps: false), lit: 1));

    private static GridPresses Square(int side) => new(side, side, GridDirections.Orthogonal, wraps: false);

    private static int NullityOf<TRule, TStates>(TRule rule)
        where TRule : struct, IPressRule
        where TStates : struct, IPrimeModulus
        => ModularLinearSystem<TStates>.NullSpace(LightsOutRules<TStates>.PressMatrix(rule)).Count;

    private static void AssertSolvesAndDarkens<TRule, TStates>(TRule rule, Random random)
        where TRule : struct, IPressRule
        where TStates : struct, IPrimeModulus
    {
        var states = (int)TStates.Value;
        var matrix = LightsOutRules<TStates>.PressMatrix(rule);
        var quiet = QuietPatternsOfTheTranspose<TStates>(matrix);

        for (var board = 0; board < RandomBoards; board++)
        {
            var lights = Enumerable.Range(0, rule.LightCount).Select(_ => random.Next(states)).ToArray();
            var solvable = ModularLinearSystem<TStates>.TrySolve(matrix, LightsOutRules<TStates>.DarkeningTarget(lights), out var solution);

            Assert.Equal(quiet.All(pattern => Dot(pattern, lights) % states == 0), solvable);

            if (solvable)
            {
                Play<TRule, TStates>(rule, lights, solution);
                Assert.True(LightsOutRules<TStates>.IsDark(lights));
            }
        }
    }

    // Solves the board with every light in the given state for its fewest presses, plays them, checks
    // the board goes dark, and returns how many presses it took.
    private static long FewestPressesToDarken<TRule, TStates>(TRule rule, int lit)
        where TRule : struct, IPressRule
        where TStates : struct, IPrimeModulus
    {
        var lights = Enumerable.Repeat(lit, rule.LightCount).ToArray();
        var target = LightsOutRules<TStates>.DarkeningTarget(lights);

        Assert.True(ModularLinearSystem<TStates>.TrySolveLeastSum(LightsOutRules<TStates>.PressMatrix(rule), target, out var presses));
        Play<TRule, TStates>(rule, lights, presses);
        Assert.True(LightsOutRules<TStates>.IsDark(lights));
        return presses.Sum();
    }

    // Presses each button as many times as the presses say.
    private static void Play<TRule, TStates>(TRule rule, int[] lights, long[] presses)
        where TRule : struct, IPressRule
        where TStates : struct, IPrimeModulus
    {
        for (var button = 0; button < presses.Length; button++)
        {
            for (var press = 0; press < presses[button]; press++)
            {
                LightsOutRules<TStates>.Press(rule, lights, button);
            }
        }
    }

    // M x = b is solvable exactly when b is orthogonal to the null space of M's transpose.
    private static List<long[]> QuietPatternsOfTheTranspose<TStates>(long[][] matrix)
        where TStates : struct, IPrimeModulus
    {
        var transpose = Enumerable.Range(0, matrix[0].Length)
            .Select(column => matrix.Select(row => row[column]).ToArray())
            .ToArray();

        return ModularLinearSystem<TStates>.NullSpace(transpose);
    }

    private static long Dot(long[] pattern, int[] lights) => pattern.Zip(lights, (weight, light) => weight * light).Sum();
}
