using System.Text;
using DSAExperimentation.Domain.Mathematics.Computability;

namespace DSAExperimentation.Algorithms.Computability;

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
            var symbol = tape.TryGetValue(head, out var written) ? written : machine.Blank;
            var transition = machine.Transition(state, symbol);
            tape[head] = transition.WriteSymbol;
            leftmost = Math.Min(leftmost, head);
            rightmost = Math.Max(rightmost, head);
            head += transition.HeadMove;
            state = transition.NextState;
            steps++;
        }

        var builder = new StringBuilder();

        for (var position = leftmost; position <= rightmost; position++)
        {
            if (tape.TryGetValue(position, out var symbol) && symbol != machine.Blank)
            {
                builder.Append(symbol);
            }
        }

        return new TuringMachineRun(builder.ToString(), state, machine.IsHalting(state), steps);
    }
}
