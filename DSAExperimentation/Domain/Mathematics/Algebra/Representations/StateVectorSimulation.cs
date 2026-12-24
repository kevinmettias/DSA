using System.Numerics;
using Complex = DSAExperimentation.Domain.Mathematics.Algebra.Rings.Complex;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>State-vector simulation of small reversible quantum circuits and algorithms.</summary>
public static class StateVectorSimulation
{
    private const double InvSqrt2 = 0.70710678118654752440;

    /// <summary>Applies a Hadamard gate to one qubit of a state vector.</summary>
    /// <param name="state">The state vector over n qubits.</param>
    /// <param name="qubit">The zero-based target qubit (least significant bit first).</param>
    /// <returns>The new state vector.</returns>
    public static Complex[] Hadamard(Complex[] state, int qubit)
    {
        var bit = BitOf(state, qubit, nameof(qubit));
        var result = (Complex[])state.Clone();

        for (var index = 0; index < state.Length; index++)
        {
            if ((index & bit) != 0)
            {
                continue;
            }

            var zero = state[index];
            var one = state[index | bit];
            result[index] = (zero + one) * InvSqrt2;
            result[index | bit] = (zero - one) * InvSqrt2;
        }

        return result;
    }

    /// <summary>Applies a Pauli-X gate to one qubit.</summary>
    /// <param name="state">The state vector.</param>
    /// <param name="qubit">The target qubit.</param>
    /// <returns>The new state vector.</returns>
    public static Complex[] PauliX(Complex[] state, int qubit)
    {
        var bit = BitOf(state, qubit, nameof(qubit));
        var result = (Complex[])state.Clone();

        for (var index = 0; index < state.Length; index++)
        {
            if ((index & bit) == 0)
            {
                result[index] = state[index | bit];
                result[index | bit] = state[index];
            }
        }

        return result;
    }

    /// <summary>Applies a controlled-NOT gate.</summary>
    /// <param name="state">The state vector.</param>
    /// <param name="control">The control qubit.</param>
    /// <param name="target">The target qubit, another one.</param>
    /// <returns>The new state vector.</returns>
    public static Complex[] Cnot(Complex[] state, int control, int target)
    {
        var controlBit = BitOf(state, control, nameof(control));
        var targetBit = BitOf(state, target, nameof(target));
        if (control == target)
        {
            throw new ArgumentException("A qubit cannot control itself.", nameof(target));
        }

        var result = (Complex[])state.Clone();

        for (var index = 0; index < state.Length; index++)
        {
            if ((index & controlBit) != 0)
            {
                result[index ^ targetBit] = state[index];
            }
        }

        return result;
    }

    /// <summary>The Bell state (|00⟩+|11⟩)/√2 prepared by H then CNOT.</summary>
    /// <returns>The four-component state.</returns>
    public static Complex[] BellState()
    {
        Complex[] initial = [Complex.One, Complex.Zero, Complex.Zero, Complex.Zero];
        var superposition = Hadamard(initial, 0);
        return Cnot(superposition, 0, 1);
    }

    /// <summary>Runs one Grover iteration set on a two-qubit search space.</summary>
    /// <param name="qubitCount">The number of qubits; the search space has 2^n items.</param>
    /// <param name="markedIndex">The marked item index.</param>
    /// <returns>The final state vector.</returns>
    public static Complex[] Grover(int qubitCount, int markedIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(qubitCount);
        var size = 1 << qubitCount;
        if (markedIndex < 0 || markedIndex >= size)
        {
            throw new ArgumentOutOfRangeException(nameof(markedIndex));
        }

        var state = new Complex[size];
        var amplitude = 1.0 / Math.Sqrt(size);
        for (var index = 0; index < size; index++)
        {
            state[index] = new Complex(amplitude, 0.0);
        }

        var iterations = (int)Math.Floor((Math.PI / 4.0) * Math.Sqrt(size));

        for (var iteration = 0; iteration < Math.Max(1, iterations); iteration++)
        {
            state[markedIndex] = -state[markedIndex];
            var mean = state.Aggregate(Complex.Zero, (sum, value) => sum + value) / size;
            for (var index = 0; index < size; index++)
            {
                state[index] = (mean * 2.0) - state[index];
            }
        }

        return state;
    }

    /// <summary>Runs the one-bit Deutsch-Jozsa test and returns whether the function is constant.</summary>
    /// <param name="function">The Boolean function on one bit.</param>
    /// <returns>True when the function is constant, false when balanced.</returns>
    public static bool DeutschJozsaIsConstant(Func<int, bool> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        Complex[] initial = [Complex.Zero, Complex.Zero, Complex.One, Complex.Zero];
        var state = Hadamard(Hadamard(initial, 0), 1);
        var afterOracle = new Complex[4];

        for (var index = 0; index < 4; index++)
        {
            var query = index & 1;
            var target = (index >> 1) & 1;
            var newTarget = target ^ (function(query) ? 1 : 0);
            afterOracle[(newTarget << 1) | query] += state[index];
        }

        var afterQuery = Hadamard(afterOracle, 0);
        var zeroQueryProbability = 0.0;
        for (var index = 0; index < 4; index++)
        {
            if ((index & 1) == 0)
            {
                zeroQueryProbability += afterQuery[index].SquaredMagnitude;
            }
        }

        return zeroQueryProbability > 0.5;
    }

    /// <summary>The squared amplitude of a basis state, the Born probability.</summary>
    /// <param name="state">The state vector.</param>
    /// <param name="index">The basis index.</param>
    /// <returns>The measurement probability.</returns>
    public static double Probability(Complex[] state, int index)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state[index].SquaredMagnitude;
    }

    private static int BitOf(Complex[] state, int qubit, string name)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (!BitOperations.IsPow2(state.Length))
        {
            throw new ArgumentException("A register of n qubits has 2^n amplitudes.", nameof(state));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(qubit, name);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(qubit, BitOperations.Log2((uint)state.Length), name);

        return 1 << qubit;
    }
}
