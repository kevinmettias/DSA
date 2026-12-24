using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class PostCorrespondenceTests
{
    // The example of Sipser's textbook, solved there by a/ab, b/ca, ca/a, a/ab, abc/c.
    [Fact]
    public void TheTextbookTiles_AreSolvedByTheTextbookRow()
    {
        var tiles = new PostCorrespondence([("b", "ca"), ("a", "ab"), ("ca", "a"), ("abc", "c")]);

        Assert.Equal([1, 0, 2, 1, 3], tiles.FindSolution(20));
        Assert.True(tiles.IsSolution([1, 0, 2, 1, 3]));
        Assert.False(tiles.IsSolution([1, 0, 2, 1]));
        Assert.False(tiles.IsSolution([]));
        Assert.Null(tiles.FindSolution(4));
    }

    // 100·1·100·100·1·0·0 above and 1·00·1·1·00·100·100 below are both 1001100100100.
    [Fact]
    public void ThreeSmallTiles_NeedSeven() =>
        Assert.Equal([0, 2, 0, 0, 2, 1, 1], new PostCorrespondence([("100", "1"), ("0", "100"), ("1", "00")]).FindSolution(100));

    [Fact]
    public void TheSearch_AgreesWithTryingAllRows()
    {
        var random = new Random(4);
        var solvable = 0;
        for (var round = 0; round < 400; round++)
        {
            var tiles = new PostCorrespondence(Enumerable.Range(0, 3).Select(_ => (Word(), Word())));
            var rows = new List<int[]> { Array.Empty<int>() };
            for (var from = 0; from < rows.Count && rows[from].Length < 5; from++)
            {
                rows.AddRange(Enumerable.Range(0, 3).Select(tile => (int[])[.. rows[from], tile]));
            }

            var shortest = rows.Find(tiles.IsSolution);
            var found = tiles.FindSolution(5);

            Assert.Equal(shortest?.Length, found?.Count);
            Assert.True(found is null || tiles.IsSolution(found));
            solvable += found is null ? 0 : 1;
        }

        Assert.InRange(solvable, 40, 360);

        string Word() => string.Concat(Enumerable.Range(0, random.Next(1, 4)).Select(_ => "ab"[random.Next(2)]));
    }

    // The automaton accepts every word if and only if there is no solution. Every short word is tried. Of the last tiles
    // every row is a solution, and those of one or two tiles are short enough.
    [Theory]
    [InlineData("a", "ab", "ba", "a", 1)]
    [InlineData("a", "ab", "b", "a", 0)]
    [InlineData("ab", "a", "", "b", 1)]
    [InlineData("a", "a", "b", "b", 6)]
    public void TheAutomaton_RejectsOnlySolutions(string top, string bottom, string secondTop, string secondBottom, int solutions)
    {
        var tiles = new PostCorrespondence([(top, bottom), (secondTop, secondBottom)]);
        var automaton = tiles.AllButSolutions();
        var rows = new List<int[]> { Array.Empty<int>() };
        for (var from = 0; from < rows.Count && rows[from].Length < 5; from++)
        {
            rows.AddRange([[.. rows[from], 0], [.. rows[from], 1]]);
        }

        var written = rows.Where(tiles.IsSolution).Select(tiles.Write).Where(text => text.Length <= 6).ToHashSet();
        var words = new List<string> { string.Empty };
        for (var from = 0; from < words.Count && words[from].Length < 6; from++)
        {
            words.AddRange(tiles.Symbols.Select(symbol => words[from] + symbol));
        }

        Assert.Equal(written, words.Where(word => !automaton.Accepts(word)).ToHashSet());
        Assert.Equal(solutions, written.Count);
    }

    // States: 0 goes right over the ones, 1 has written one more and goes back, 2 halts on the blank to the left.
    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("11")]
    public void AMachineThatHalts_GivesTilesWithASolution(string input)
    {
        var machine = new ScriptedMachine((state, symbol) => (state, symbol) switch
        {
            (0, '1') => new TuringTransition(0, '1', 1),
            (0, _) => new TuringTransition(1, '1', -1),
            (_, '1') => new TuringTransition(1, '1', -1),
            _ => new TuringTransition(2, symbol, 0),
        });
        var tiles = PostCorrespondence.OfHalting(machine, 3, ['1'], input);
        var row = tiles.FindSolution(400);

        Assert.True(TuringMachineSimulator.Run(machine, input, 100).Halted);
        Assert.NotNull(row);
        Assert.True(tiles.IsSolution(row));

        // So the language of the automaton is not the set of all words: it lacks this one, and has it with a letter changed.
        var (automaton, text) = (tiles.AllButSolutions(), tiles.Write(row));
        Assert.False(automaton.Accepts(text));
        Assert.True(automaton.Accepts(text[..^1]));
        Assert.True(automaton.Accepts(text + text[^1]));
        Assert.True(automaton.Accepts(text[1..]));
    }

    // The row spells the whole run, so it cannot be shorter than that, and a machine that runs for ever gives none.
    [Fact]
    public void AMachineThatRunsForEver_GivesTilesWithoutASolution()
    {
        var turning = new ScriptedMachine((state, symbol) => new TuringTransition(1 - state, symbol, state == 0 ? 1 : -1));
        var leaving = new ScriptedMachine((_, symbol) => new TuringTransition(0, symbol, 1));

        Assert.Null(PostCorrespondence.OfHalting(turning, 3, ['1'], "1").FindSolution(90));
        Assert.Null(PostCorrespondence.OfHalting(leaving, 3, ['1'], "1").FindSolution(90));
    }

    // On random machines the tiles have a short solution exactly when the machine halts within a few steps.
    [Fact]
    public void Tiles_AreSolvedExactlyWhenTheMachineHalts()
    {
        var random = new Random(9);
        var halting = 0;
        for (var round = 0; round < 60; round++)
        {
            var table = Enumerable.Range(0, 4).Select(_ => new TuringTransition(random.Next(3), random.Next(2) == 0 ? '1' : ' ', random.Next(3) - 1)).ToArray();
            var machine = new ScriptedMachine((state, symbol) => table[(2 * state) + (symbol == '1' ? 1 : 0)]);
            var run = TuringMachineSimulator.Run(machine, "1", 500);
            if (run.Halted && run.Steps > 6)
            {
                continue;
            }

            var row = PostCorrespondence.OfHalting(machine, 3, ['1'], "1").FindSolution(run.Halted ? 200 : 70);
            Assert.Equal(run.Halted, row is not null);
            halting += run.Halted ? 1 : 0;
        }

        Assert.InRange(halting, 15, 50);
    }

    [Fact]
    public void LettersThatAreMarks_AreRefused() =>
        Assert.Throws<ArgumentException>(() => new PostCorrespondence([("\uEA01", "a")]));

    // State 2 halts.
    private sealed class ScriptedMachine(Func<int, char, TuringTransition> transition) : ITuringMachine
    {
        public char Blank => ' ';

        public int StartState => 0;

        public bool IsHalting(int state) => state == 2;

        public TuringTransition Transition(int state, char symbol) => transition(state, symbol);
    }
}
