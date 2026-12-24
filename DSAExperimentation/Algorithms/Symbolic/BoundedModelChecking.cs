using DSAExperimentation.Domain.Computing.Circuits;

namespace DSAExperimentation.Algorithms.Symbolic;

// The machine is laid out in time: a copy of its logic for each tick, where each copy reads the state the one before it
// left. An input of the whole layout that turns the output on is a run of the machine. The number of ticks grows by one
// at a time, so the first run found is a shortest one, and nothing is said about runs longer than the bound.
/// <summary>The search for a short run of a clocked circuit that turns an output on.</summary>
public static class BoundedModelChecking
{
    /// <summary>Finds a shortest run that turns an output on in its last tick.</summary>
    /// <param name="machine">The clocked circuit.</param>
    /// <param name="output">The output to watch, such as one that is on when something has gone wrong.</param>
    /// <param name="bound">The greatest number of ticks to try.</param>
    /// <returns>The inputs for each tick, or <see langword="null"/> when no run within the bound does it.</returns>
    public static bool[][]? ShortestRun(SequentialCircuit machine, int output, int bound)
    {
        ArgumentNullException.ThrowIfNull(machine);
        ArgumentOutOfRangeException.ThrowIfNegative(output);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(output, machine.OutputCount);
        var encoding = new CircuitEncoding();
        var state = encoding.NewVariables(machine.Start.Count);
        foreach (var (register, value) in state.Zip(machine.Start))
        {
            encoding.Require(value ? register : -register);
        }

        var ticks = new List<int[]>();
        while (ticks.Count < bound)
        {
            ticks.Add(encoding.NewVariables(machine.InputCount));
            var results = encoding.Add(machine.Logic, [.. state, .. ticks[^1]]);
            state = results[..machine.Start.Count];
            var watched = results[machine.Start.Count + output];
            if (encoding.Solve(watched) is { } values)
            {
                return [.. ticks.Select(inputs => inputs.Select(values).ToArray())];
            }

            // Known from now on: the output is off in this tick.
            encoding.Require(-watched);
        }

        return null;
    }
}
