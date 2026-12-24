using System.Text;

namespace DSAExperimentation.Domain.Mathematics.Category;

// Bounded single-tape simulation of an ITuringMachine: a dictionary-backed tape extending by blanks,
// a head position, and one transition per step. Running stops when a halting state is reached or the
// caller's step bound expires; unbounded halting is deliberately not a service of this engine.
/// <summary>Simulates a Turing machine for a bounded number of steps.</summary>
public static class TuringMachineSimulator
{
    /// <summary>Runs the machine from an input word on the tape.</summary>
    /// <param name="machine">The machine.</param>
    /// <param name="input">The initial tape contents at positions starting at zero.</param>
    /// <param name="stepLimit">The maximum number of transitions.</param>
    /// <returns>The tape, final state, halting flag and step count.</returns>
    public static TuringMachineRun Run(ITuringMachine machine, string input, int stepLimit)
    {
        ArgumentNullException.ThrowIfNull(machine);
        return Run(machine, input, stepLimit, asking: null, _ => false);
    }

    /// <summary>Runs a machine that may ask an oracle. Each question counts as a step.</summary>
    /// <param name="machine">The machine.</param>
    /// <param name="input">The initial tape contents at positions starting at zero.</param>
    /// <param name="stepLimit">The maximum number of steps.</param>
    /// <param name="oracle">Whether a word belongs to the set the machine asks about.</param>
    /// <returns>The tape, final state, halting flag and step count.</returns>
    public static TuringMachineRun Run(IOracleMachine machine, string input, int stepLimit, Func<string, bool> oracle)
    {
        ArgumentNullException.ThrowIfNull(machine);
        ArgumentNullException.ThrowIfNull(oracle);
        return Run(machine, input, stepLimit, machine, oracle);
    }

    private static TuringMachineRun Run(ITuringMachine machine, string input, int stepLimit, IOracleMachine? asking, Func<string, bool> oracle)
    {
        ArgumentNullException.ThrowIfNull(input);
        var tape = new Dictionary<long, char>();
        var leftmost = 0L;
        var rightmost = -1L;

        for (var index = 0; index < input.Length; index++)
        {
            tape[index] = input[index];
            rightmost = Math.Max(rightmost, index);
        }

        var state = machine.StartState;
        var head = 0L;
        var steps = 0;

        while (!machine.IsHalting(state) && steps < stepLimit)
        {
            steps++;

            if (asking is not null && asking.IsAsking(state))
            {
                state = asking.AfterAnswer(state, oracle(WordFrom(head)));
                continue;
            }

            var symbol = SymbolAt(head);
            var transition = machine.Transition(state, symbol);
            tape[head] = transition.WriteSymbol;
            leftmost = Math.Min(leftmost, head);
            rightmost = Math.Max(rightmost, head);
            head += transition.HeadMove;
            state = transition.NextState;
        }

        var builder = new StringBuilder();

        for (var position = leftmost; position <= rightmost; position++)
        {
            builder.Append(SymbolAt(position));
        }

        return new TuringMachineRun(builder.ToString().Trim(machine.Blank), state, machine.IsHalting(state), steps);

        char SymbolAt(long position) => tape.TryGetValue(position, out var symbol) ? symbol : machine.Blank;

        string WordFrom(long position)
        {
            var word = new StringBuilder();

            for (; SymbolAt(position) != machine.Blank; position++)
            {
                word.Append(SymbolAt(position));
            }

            return word.ToString();
        }
    }
}
