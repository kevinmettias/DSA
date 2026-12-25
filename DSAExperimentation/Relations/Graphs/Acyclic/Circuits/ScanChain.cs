namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

// The registers of a chip cannot be reached from its pins, so a fault in the logic between them is hard to provoke and
// hard to see. A scan chain puts a switch before each register: in one position it takes its next value as before, in the
// other it takes the value of the register before it. With the switch over, any state is shifted in through one pin and
// out through another, and the logic can be tested as if its registers were pins.
/// <summary>The registers of a clocked circuit strung together, to be set and read from outside.</summary>
public static class ScanChain
{
    /// <summary>Adds the switches: two more inputs, shift and scan-in, and one more output, scan-out.</summary>
    /// <param name="circuit">A circuit with at least one register.</param>
    /// <returns>The circuit with its chain; while shift is off it does what the first did.</returns>
    public static SequentialCircuit Insert(SequentialCircuit circuit)
    {
        ArgumentNullException.ThrowIfNull(circuit);
        var (logic, registers) = (circuit.Logic, circuit.Start.Count);
        ArgumentOutOfRangeException.ThrowIfZero(registers, nameof(circuit));
        var (shift, scanIn) = (logic.InputCount, logic.InputCount + 1);
        List<(LogicGate Kind, int[] Inputs)> gates =
            [.. logic.Gates.Select(gate => (gate.Kind, gate.Inputs.Select(Renumbered).ToArray()))];
        var hold = Add(LogicGate.Not, shift);
        int[] next =
        [
            .. Enumerable.Range(0, registers).Select(register => Add(
                LogicGate.Or,
                Add(LogicGate.And, shift, register == 0 ? scanIn : register - 1),
                Add(LogicGate.And, hold, Renumbered(logic.Outputs[register])))),
        ];

        return new SequentialCircuit(
            BooleanCircuit.FromGates(
                logic.InputCount + 2, gates, [.. next, .. logic.Outputs.Skip(registers).Select(Renumbered), registers - 1]),
            circuit.Start);

        // The two new inputs come before the gates, so the number of every gate goes up by two.
        int Renumbered(int node) => node < logic.InputCount ? node : node + 2;

        int Add(LogicGate kind, params int[] inputs)
        {
            gates.Add((kind, inputs));
            return logic.InputCount + 2 + gates.Count - 1;
        }
    }

    /// <summary>Tests one tick of the logic through the pins: shifts a state in, ticks once, shifts the next state out.</summary>
    /// <param name="scanned">A circuit with a chain.</param>
    /// <param name="held">What its registers happen to hold before.</param>
    /// <param name="state">The state to tick from.</param>
    /// <param name="inputs">The inputs during the tick, without those of the chain.</param>
    /// <returns>The state after the tick and the outputs during it, without that of the chain.</returns>
    public static (bool[] Next, bool[] Outputs) Tick(
        SequentialCircuit scanned, IReadOnlyList<bool> held, IReadOnlyList<bool> state, IReadOnlyList<bool> inputs)
    {
        ArgumentNullException.ThrowIfNull(scanned);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(inputs);
        var registers = held;

        // The value for the last register goes in first, since it has the longest way.
        foreach (var value in state.Reverse())
        {
            registers = scanned.Step(registers, [.. inputs, true, value]).Next;
        }

        var (after, outputs) = scanned.Step(registers, [.. inputs, false, false]);
        var next = new bool[state.Count];
        for (var register = state.Count - 1; register >= 0; register--)
        {
            (after, var shifted) = scanned.Step(after, [.. inputs, true, false]);
            next[register] = shifted[^1];
        }

        return (next, outputs[..^1]);
    }
}
