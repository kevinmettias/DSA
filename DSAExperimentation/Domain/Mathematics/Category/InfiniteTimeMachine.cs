using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The end of a run that may take infinitely many steps.</summary>
/// <param name="Steps">The number of steps, an ordinal.</param>
/// <param name="Tape">The tape at the end.</param>
/// <param name="State">The halting state.</param>
public sealed record InfiniteTimeRun(OrdinalCnF Steps, string Tape, int State);

// Hamkins and Kidder let a Turing machine go on after infinitely many steps. At a limit of time the head is back at the
// start, the machine is in a special limit state, and a cell is 1 when it was 1 again and again before the limit, and 0
// when it was 0 from some time on.
//
// Here the tape has finitely many cells, so there are finitely many configurations, and a run can be followed through all
// ordinals. The run through ω^(k+1) steps is a sequence of runs through ω^k steps, which comes back to a configuration.
// From there it goes around for as long as the limit is away, and a cell is 1 at the limit when it was 1 anywhere on the
// way around. A run never halts when a limit configuration comes back to itself after ω^k steps and no cell that is 0 in
// it was 1 in between: then all later limits are the same. If the run does not halt this happens for some k. The change
// that ω^k steps make to any configuration is an element x(k) of a finite semigroup, x(k + 1) = x(k) · x(k + 1) since
// 1 + ω = ω, and such a chain comes to a stand.
/// <summary>Runs a Turing machine on a finite tape through infinite time.</summary>
public static class InfiniteTimeMachine
{
    private const char Set = '1';
    private const char Clear = '0';

    /// <summary>Runs a machine until it halts, however many steps that takes.</summary>
    /// <param name="machine">The machine. It writes only 0 and 1, and its head stays on the tape.</param>
    /// <param name="limitState">The state that the machine is in at limits of time.</param>
    /// <param name="tape">The cells at the start, each 0 or 1.</param>
    /// <returns>The end of the run, or null when it never halts.</returns>
    /// <exception cref="InvalidOperationException">The head leaves the tape, or something else than 0 or 1 is written.</exception>
    public static InfiniteTimeRun? Run(ITuringMachine machine, int limitState, string tape)
    {
        ArgumentNullException.ThrowIfNull(machine);
        ArgumentException.ThrowIfNullOrEmpty(tape);
        if (tape.Any(cell => cell is not (Set or Clear)))
        {
            throw new ArgumentException("A cell is 0 or 1.", nameof(tape));
        }

        var known = new Dictionary<(int Power, Configuration From), Passage>();
        var start = new Configuration(machine.StartState, 0, tape);
        for (var power = 1; ; power++)
        {
            var passage = Pass(power, start);
            if (passage.Halted is { } steps)
            {
                return new InfiniteTimeRun(steps, passage.To.Tape, passage.To.State);
            }

            var limit = passage.To;
            var again = Pass(power, limit);
            if (again.Halted is null && again.To == limit && Union(again.Seen, limit.Tape) == limit.Tape)
            {
                return null;
            }
        }

        // What happens in the next ω^power steps.
        Passage Pass(int power, Configuration from)
        {
            if (known.TryGetValue((power, from), out var passage))
            {
                return passage;
            }

            return known[(power, from)] = machine.IsHalting(from.State) ? new Passage(from, from.Tape, OrdinalCnF.Zero)
                : power == 0 ? new Passage(Step(from), from.Tape, null)
                : ToLimit(power, from);
        }

        Passage ToLimit(int power, Configuration from)
        {
            var (visited, seen) = (new Dictionary<Configuration, int>(), new List<string>());
            var at = from;
            while (visited.TryAdd(at, seen.Count))
            {
                var part = Pass(power - 1, at);
                if (part.Halted is { } rest)
                {
                    var before = OrdinalCnF.Multiply(
                        OrdinalCnF.OmegaPower(OrdinalCnF.Finite(power - 1)), OrdinalCnF.Finite(seen.Count));
                    return new Passage(part.To, part.Seen, OrdinalCnF.Add(before, rest));
                }

                seen.Add(part.Seen);
                at = part.To;
            }

            var around = seen.Skip(visited[at]).Aggregate(Union);
            return new Passage(new Configuration(limitState, 0, around), seen.Aggregate(Union), null);
        }

        Configuration Step(Configuration from)
        {
            var (next, symbol, move) = machine.Transition(from.State, from.Tape[from.Head]);
            var head = from.Head + move;
            return symbol is Set or Clear && head >= 0 && head < from.Tape.Length
                ? new Configuration(next, head, from.Tape.Remove(from.Head, 1).Insert(from.Head, symbol.ToString()))
                : throw new InvalidOperationException("The machine must write 0 or 1 and keep its head on the tape.");
        }
    }

    private static string Union(string first, string second) =>
        new([.. first.Zip(second, (one, other) => one == Set ? one : other)]);

    private readonly record struct Configuration(int State, int Head, string Tape);

    // Where some steps lead, the cells that were 1 on the way, and the number of steps if the machine halted.
    private sealed record Passage(Configuration To, string Seen, OrdinalCnF? Halted);
}
