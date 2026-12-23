using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A DAG of reversible quantum gates with depth and state-vector execution.</summary>
public sealed class GateCircuit
{
    private readonly IReadOnlyList<CircuitGate> _gates;

    /// <summary>Creates a circuit over the given number of qubits.</summary>
    /// <param name="qubitCount">The number of qubits.</param>
    /// <param name="gates">The gates in dependency order.</param>
    public GateCircuit(int qubitCount, IReadOnlyList<CircuitGate> gates)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(qubitCount);
        ArgumentNullException.ThrowIfNull(gates);
        _gates = gates;
        QubitCount = qubitCount;
        Depth = ComputeDepth();
    }

    /// <summary>The number of qubits.</summary>
    public int QubitCount { get; }

    /// <summary>The critical-path depth in gate layers.</summary>
    public int Depth { get; }

    /// <summary>Executes the circuit from |0...0⟩ and returns the state vector.</summary>
    /// <returns>The final state vector.</returns>
    public Complex[] Run()
    {
        var state = new Complex[1 << QubitCount];
        state[0] = Complex.One;

        foreach (var gate in _gates)
        {
            state = gate.Kind switch
            {
                "H" => StateVectorSimulation.Hadamard(state, gate.Target),
                "X" => StateVectorSimulation.PauliX(state, gate.Target),
                "CNOT" => StateVectorSimulation.Cnot(state, gate.Control!.Value, gate.Target),
                _ => throw new InvalidOperationException($"Unknown quantum gate {gate.Kind}."),
            };
        }

        return state;
    }

    private int ComputeDepth()
    {
        var layer = new int[QubitCount];
        var maximum = 0;

        foreach (var gate in _gates)
        {
            var dependency = layer[gate.Target];
            if (gate.Control.HasValue)
            {
                dependency = Math.Max(dependency, layer[gate.Control.Value]);
            }

            var gateLayer = dependency + 1;
            layer[gate.Target] = gateLayer;
            if (gate.Control.HasValue)
            {
                layer[gate.Control.Value] = gateLayer;
            }

            maximum = Math.Max(maximum, gateLayer);
        }

        return maximum;
    }
}
