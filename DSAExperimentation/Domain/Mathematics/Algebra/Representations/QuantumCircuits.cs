using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A reversible quantum gate on one or two qubits.</summary>
/// <param name="Kind">The gate kind: H, X or CNOT.</param>
/// <param name="Target">The target qubit.</param>
/// <param name="Control">The control qubit for CNOT.</param>
public readonly record struct QuantumGate(string Kind, int Target, int? Control = null);

/// <summary>A DAG of reversible quantum gates with depth and state-vector execution.</summary>
public sealed class QuantumCircuit
{
    private readonly IReadOnlyList<QuantumGate> _gates;

    /// <summary>Creates a circuit over the given number of qubits.</summary>
    /// <param name="qubitCount">The number of qubits.</param>
    /// <param name="gates">The gates in dependency order.</param>
    public QuantumCircuit(int qubitCount, IReadOnlyList<QuantumGate> gates)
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
                "H" => QuantumComputing.Hadamard(state, gate.Target),
                "X" => QuantumComputing.PauliX(state, gate.Target),
                "CNOT" => QuantumComputing.Cnot(state, gate.Control!.Value, gate.Target),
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

/// <summary>The finite quantum Fourier transform over a cyclic register.</summary>
public static class QuantumFourierTransform
{
    /// <summary>Applies the QFT matrix QFT[y, x] = exp(2π i x y / N) / √N.</summary>
    /// <param name="state">The input amplitudes.</param>
    /// <returns>The transformed amplitudes.</returns>
    public static Complex[] Apply(Complex[] state) => Transform(state, forward: true);

    /// <summary>Applies the inverse QFT.</summary>
    /// <param name="state">The input amplitudes.</param>
    /// <returns>The inverse-transformed amplitudes.</returns>
    public static Complex[] Inverse(Complex[] state) => Transform(state, forward: false);

    private static Complex[] Transform(Complex[] state, bool forward)
    {
        ArgumentNullException.ThrowIfNull(state);
        var count = state.Length;
        var result = new Complex[count];
        var scale = 1.0 / Math.Sqrt(count);
        var sign = forward ? 1.0 : -1.0;

        for (var output = 0; output < count; output++)
        {
            var sum = Complex.Zero;
            for (var input = 0; input < count; input++)
            {
                var angle = sign * 2.0 * Math.PI * input * output / count;
                var phase = new Complex(Math.Cos(angle), Math.Sin(angle));
                sum += state[input] * phase;
            }

            result[output] = sum * scale;
        }

        return result;
    }
}

/// <summary>Shor's factoring reduction to the library's existing integer factorization.</summary>
public static class ShorReduction
{
    /// <summary>Factors an integer by the existing distinct-prime-factorization content.</summary>
    /// <param name="value">The integer to factor.</param>
    /// <returns>The distinct prime factors, ascending.</returns>
    public static long[] Factor(long value) => [.. Rings.PrimeFactorization.Distinct(value)];
}
