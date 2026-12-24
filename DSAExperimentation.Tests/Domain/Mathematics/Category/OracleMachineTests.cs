using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class OracleMachineTests
{
    // One machine, two oracles: it cuts symbols off the front until the rest belongs to the set.
    [Fact]
    public void Run_TheSameMachineWithAnotherOracle_ComputesAnotherFunction()
    {
        var longestPalindrome = TuringMachineSimulator.Run(new CutUntilItBelongs(), "abcacb", 100, word => word.SequenceEqual(word.Reverse()));
        var evenlyManyA = TuringMachineSimulator.Run(new CutUntilItBelongs(), "abcacb", 100, word => word.Count(letter => letter == 'a') == 1);

        Assert.Equal(("bcacb", true), (longestPalindrome.Tape, longestPalindrome.Halted));
        Assert.Equal(("bcacb", true), (evenlyManyA.Tape, evenlyManyA.Halted));
        Assert.Equal("cb", TuringMachineSimulator.Run(new CutUntilItBelongs(), "abcacb", 100, word => word.Length == 2).Tape);

        // Asking, cutting and asking again.
        Assert.Equal(3, longestPalindrome.Steps);
    }

    // The jump: ask whether the machine with one's own number halts on that number, and do the opposite. The machine that does so
    // behaves on every number unlike the machine with this number, whatever the list, so no list with a true oracle contains it.
    [Fact]
    public void Run_MachineThatDoesTheOpposite_DiffersFromEveryMachineOfTheList()
    {
        ITuringMachine[] listed = [new CountsDown(goesOn: false), new CountsDown(goesOn: true), new HaltsOnEvenLength()];

        for (var number = 0; number < listed.Length; number++)
        {
            var word = new string('1', number);
            var halts = TuringMachineSimulator.Run(listed[number], word, 1000).Halted;
            var opposite = TuringMachineSimulator.Run(new Opposite(), word, 1000, asked => TuringMachineSimulator.Run(listed[asked.Length], asked, 1000).Halted);

            Assert.NotEqual(halts, opposite.Halted);
        }
    }

    private sealed class CutUntilItBelongs : IOracleMachine
    {
        public char Blank => '_';

        public int StartState => 0;

        public bool IsHalting(int state) => state == 2;

        public bool IsAsking(int state) => state == 0;

        public int AfterAnswer(int state, bool answer) => answer ? 2 : 1;

        public TuringTransition Transition(int state, char symbol) => new(0, Blank, 1);
    }

    private sealed class Opposite : IOracleMachine
    {
        public char Blank => '_';

        public int StartState => 0;

        public bool IsHalting(int state) => state == 2;

        public bool IsAsking(int state) => state == 0;

        public int AfterAnswer(int state, bool answer) => answer ? 1 : 2;

        public TuringTransition Transition(int state, char symbol) => new(1, symbol, 0);
    }

    // Erases the word. Then it stops, or goes on for ever.
    private sealed class CountsDown(bool goesOn) : ITuringMachine
    {
        public char Blank => '_';

        public int StartState => 0;

        public bool IsHalting(int state) => state == 1;

        public TuringTransition Transition(int state, char symbol) => new(symbol == Blank && !goesOn ? 1 : 0, Blank, 1);
    }

    private sealed class HaltsOnEvenLength : ITuringMachine
    {
        public char Blank => '_';

        public int StartState => 0;

        public bool IsHalting(int state) => state == 2;

        public TuringTransition Transition(int state, char symbol) =>
            symbol == Blank ? new(state == 0 ? 2 : 1, Blank, 0) : new(1 - state, symbol, 1);
    }
}
