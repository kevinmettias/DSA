namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

/// <summary>Stuck-at fault simulation, test generation and fault equivalence over a circuit DAG.</summary>
public static class FaultSimulation
{
    /// <summary>The output signature of a stuck-at fault over all input assignments.</summary>
    /// <param name="circuit">The circuit.</param>
    /// <param name="gateIndex">The faulted gate index.</param>
    /// <param name="stuckValue">The stuck-at value.</param>
    /// <returns>A bit per input assignment and output pair.</returns>
    public static ulong Signature(BooleanCircuit circuit, int gateIndex, bool stuckValue)
    {
        ArgumentNullException.ThrowIfNull(circuit);
        if (circuit.InputCount > 6)
        {
            throw new ArgumentOutOfRangeException(nameof(circuit), "The finite witness handles at most six inputs.");
        }

        var assignments = 1 << circuit.InputCount;
        var outputs = circuit.Evaluate(new bool[circuit.InputCount]).Length;
        if (assignments * outputs > 63)
        {
            throw new ArgumentOutOfRangeException(nameof(circuit), "The signature has at most 63 bits.");
        }

        ulong signature = 0;
        var bit = 0;

        for (var assignment = 0; assignment < assignments; assignment++)
        {
            var input = new bool[circuit.InputCount];
            for (var index = 0; index < input.Length; index++)
            {
                input[index] = ((assignment >> index) & 1) != 0;
            }

            var faulted = circuit.EvaluateWithFault(input, gateIndex, stuckValue);
            foreach (var output in faulted)
            {
                if (output)
                {
                    signature |= 1UL << bit;
                }

                bit++;
            }
        }

        return signature;
    }

    /// <summary>Finds an input detecting a stuck-at fault, or null when the fault is undetectable.</summary>
    /// <param name="circuit">The circuit.</param>
    /// <param name="gateIndex">The faulted gate index.</param>
    /// <param name="stuckValue">The stuck-at value.</param>
    /// <returns>A detecting input assignment, or null.</returns>
    public static bool[]? FindTest(BooleanCircuit circuit, int gateIndex, bool stuckValue)
    {
        ArgumentNullException.ThrowIfNull(circuit);
        var assignments = 1 << circuit.InputCount;

        for (var assignment = 0; assignment < assignments; assignment++)
        {
            var input = new bool[circuit.InputCount];
            for (var index = 0; index < input.Length; index++)
            {
                input[index] = ((assignment >> index) & 1) != 0;
            }

            var good = circuit.Evaluate(input);
            var faulty = circuit.EvaluateWithFault(input, gateIndex, stuckValue);
            if (!good.SequenceEqual(faulty))
            {
                return input;
            }
        }

        return null;
    }

    /// <summary>Whether two stuck-at faults produce the same output behaviour on every input.</summary>
    /// <param name="circuit">The circuit.</param>
    /// <param name="firstGate">The first faulted gate.</param>
    /// <param name="firstStuck">The first stuck-at value.</param>
    /// <param name="secondGate">The second faulted gate.</param>
    /// <param name="secondStuck">The second stuck-at value.</param>
    /// <returns>True when the faults are equivalent.</returns>
    public static bool AreEquivalent(
        BooleanCircuit circuit, int firstGate, bool firstStuck, int secondGate, bool secondStuck) =>
        Signature(circuit, firstGate, firstStuck) == Signature(circuit, secondGate, secondStuck);
}
