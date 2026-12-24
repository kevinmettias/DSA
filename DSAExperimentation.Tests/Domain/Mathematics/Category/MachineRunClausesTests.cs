using DSAExperimentation.Algorithms.Symbolic;
using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// A solver for clauses against running the machine on every input of the allowed form.
public sealed class MachineRunClausesTests
{
    private const int Accept = 0;
    private const int Reject = 1;

    // Machines with random rules for three states, on two symbols and the blank.
    [Fact]
    public void Clauses_RandomMachines_AreSatisfiableExactlyWhenSomeInputIsAccepted()
    {
        var random = new Random(1971);
        var (accepted, refused) = (0, 0);

        for (var round = 0; round < 150; round++)
        {
            var rules = Enumerable.Range(0, 15).Select(_ => new TuringTransition(random.Next(5), "01 "[random.Next(3)], random.Next(-1, 2))).ToArray();
            var machine = new TableMachine(2, (state, symbol) => rules[(state * 3) + "01 ".IndexOf(symbol)]);
            string[] input = [.. Enumerable.Range(0, 3).Select(_ => new[] { "0", "1", "01" }[random.Next(3)])];
            var steps = random.Next(1, 7);
            var run = new MachineRunClauses(machine, 5, ['0', '1', ' '], state => state == Accept, input, steps);
            string[] good = [.. Words(input).Where(word => Accepts(machine, word, steps))];
            var solved = CnfSat.Cdcl(run.Clauses);

            Assert.Equal(good.Length > 0, solved.Satisfiable);
            (accepted, refused) = solved.Satisfiable ? (accepted + 1, refused) : (accepted, refused + 1);

            if (solved.Satisfiable)
            {
                Assert.Contains(run.InputOf(solved.Assignment), good);
            }
        }

        Assert.True(accepted > 25 && refused > 25, $"{accepted} and {refused}");
    }

    // The machine checks that a word reads the same both ways by striking out its ends. With the first half given, the clauses
    // leave one certificate for the second.
    [Fact]
    public void InputOf_APalindromeMachine_CompletesTheWord()
    {
        const string Symbols = "01 ";
        var machine = new TableMachine(2, (state, symbol) => (state, symbol) switch
        {
            (2, ' ') => new(Accept, ' ', 0),
            (2, '0') => new(3, ' ', 1),
            (2, '1') => new(4, ' ', 1),
            (3 or 4, not ' ') => new(state, symbol, 1),
            (3 or 4, _) => new(state + 2, ' ', -1),
            (5 or 6, ' ') => new(Accept, ' ', 0),
            (5, '0') or (6, '1') => new(7, ' ', -1),
            (7, not ' ') => new(7, symbol, -1),
            (7, _) => new(2, ' ', 1),
            _ => new(Reject, symbol, 0),
        });
        MachineRunClauses Run(params string[] input) => new(machine, 8, [.. Symbols], state => state == Accept, input, 16);

        var open = Run("0", "1", "01", "01");
        var solved = CnfSat.Cdcl(open.Clauses);
        Assert.True(solved.Satisfiable);
        Assert.Equal("0110", open.InputOf(solved.Assignment));
        Assert.False(CnfSat.Cdcl(Run("0", "1", "01", "1").Clauses).Satisfiable);
    }

    private static bool Accepts(ITuringMachine machine, string word, int steps) =>
        TuringMachineSimulator.Run(machine, word, steps) is { Halted: true, FinalState: Accept };

    private static IEnumerable<string> Words(string[] input) =>
        input.Aggregate((IEnumerable<string>)[string.Empty], (words, choices) => words.SelectMany(word => choices.Select(symbol => word + symbol)));

    private sealed class TableMachine(int start, Func<int, char, TuringTransition> rule) : ITuringMachine
    {
        public char Blank => ' ';

        public int StartState => start;

        public bool IsHalting(int state) => state is Accept or Reject;

        public TuringTransition Transition(int state, char symbol) => rule(state, symbol);
    }
}
