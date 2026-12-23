using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The classical and Tsirelson bounds for the CHSH Bell inequality.</summary>
public static class TsirelsonBound
{
    /// <summary>The classical CHSH local-realistic bound, 2.</summary>
    public static double ClassicalValue => 2.0;

    /// <summary>The quantum Tsirelson bound, 2√2.</summary>
    public static double QuantumValue => 2.0 * Math.Sqrt(2.0);

    /// <summary>The maximum CHSH correlation expected for the optimal quantum strategy.</summary>
    /// <returns>The Tsirelson value.</returns>
    public static double Correlator() => QuantumValue;
}

/// <summary>The three-qubit GHZ state and the Mermin nonlocality inequality.</summary>
public static class GhzNonlocality
{
    /// <summary>The classical local-realistic bound on the Mermin operator, 2.</summary>
    public static double ClassicalBound => 2.0;

    /// <summary>The GHZ quantum Mermin value, 4.</summary>
    public static double QuantumValue => 4.0;

    /// <summary>Builds the GHZ state (|000⟩+|111⟩)/√2.</summary>
    /// <returns>The eight-component state vector.</returns>
    public static Complex[] GhzState()
    {
        var root = 1.0 / Math.Sqrt(2.0);
        return
        [
            new(root, 0), Complex.Zero, Complex.Zero, Complex.Zero,
            Complex.Zero, Complex.Zero, Complex.Zero, new(root, 0),
        ];
    }

    /// <summary>Computes the Mermin operator expectation on the GHZ state.</summary>
    /// <returns>The expectation value, four for GHZ.</returns>
    public static double MerminExpectation()
    {
        var state = GhzState();
        return Expectation(state, PauliOperator.X, PauliOperator.X, PauliOperator.X)
            - Expectation(state, PauliOperator.X, PauliOperator.Y, PauliOperator.Y)
            - Expectation(state, PauliOperator.Y, PauliOperator.X, PauliOperator.Y)
            - Expectation(state, PauliOperator.Y, PauliOperator.Y, PauliOperator.X);
    }

    private static double Expectation(Complex[] state, PauliOperator first, PauliOperator second, PauliOperator third)
    {
        var transformed = ApplyThree(state, first, second, third);
        var inner = Complex.Zero;
        for (var index = 0; index < state.Length; index++)
        {
            inner += Complex.Conjugate(state[index]) * transformed[index];
        }

        return inner.Real;
    }

    private static Complex[] ApplyThree(
        Complex[] state, PauliOperator first, PauliOperator second, PauliOperator third)
    {
        var result = state;
        result = Apply(result, 0, first);
        result = Apply(result, 1, second);
        return Apply(result, 2, third);
    }

    private static Complex[] Apply(Complex[] state, int qubit, PauliOperator @operator)
    {
        var result = new Complex[state.Length];
        var bit = 1 << qubit;
        for (var index = 0; index < state.Length; index++)
        {
            if ((index & bit) == 0)
            {
                var zero = state[index];
                var one = state[index | bit];
                switch (@operator)
                {
                    case PauliOperator.X:
                        result[index] += one;
                        result[index | bit] += zero;
                        break;
                    case PauliOperator.Y:
                        result[index] += new Complex(0, 1) * one;
                        result[index | bit] += new Complex(0, -1) * zero;
                        break;
                    case PauliOperator.Z:
                        result[index] += zero;
                        result[index | bit] -= one;
                        break;
                    default:
                        result[index] += zero;
                        result[index | bit] += one;
                        break;
                }
            }
        }

        return result;
    }
}

/// <summary>Known finite quantum and classical capacities of the erasure channel.</summary>
public static class QuantumErasureCapacity
{
    /// <summary>The quantum capacity 1 − 2p for an erasure channel with erasure probability p.</summary>
    /// <param name="erasureProbability">The erasure probability in [0, 1].</param>
    /// <returns>The quantum capacity in qubits per channel use.</returns>
    public static double QuantumCapacity(double erasureProbability)
    {
        if (double.IsNaN(erasureProbability) || erasureProbability < 0 || erasureProbability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(erasureProbability));
        }

        return Math.Max(0, 1.0 - (2.0 * erasureProbability));
    }

    /// <summary>The classical capacity 1 − p of the same channel.</summary>
    /// <param name="erasureProbability">The erasure probability in [0, 1].</param>
    /// <returns>The classical capacity in bits per channel use.</returns>
    public static double ClassicalCapacity(double erasureProbability)
    {
        if (double.IsNaN(erasureProbability) || erasureProbability < 0 || erasureProbability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(erasureProbability));
        }

        return 1.0 - erasureProbability;
    }

    /// <summary>The coherent information 1 − 2p of the erasure channel.</summary>
    /// <param name="erasureProbability">The erasure probability in [0, 1].</param>
    /// <returns>The coherent information in qubits per channel use.</returns>
    public static double CoherentInformation(double erasureProbability)
    {
        if (double.IsNaN(erasureProbability) || erasureProbability < 0 || erasureProbability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(erasureProbability));
        }

        return 1.0 - (2.0 * erasureProbability);
    }
}

/// <summary>Finite linearity contradiction behind the no-cloning theorem.</summary>
public static class NoCloning
{
    /// <summary>Computes the gap between the linear extension of a basis-cloning map and a cloned superposition.</summary>
    /// <returns>The Euclidean distance between the linearly extended image and the cloned product state.</returns>
    public static double LinearityGap()
    {
        var root = 1.0 / Math.Sqrt(2.0);
        // Linearly extending U|00>=|00>, U|10>=|11> gives (|00>+|11>)/sqrt(2) on (|0>+|1>)/sqrt(2) |0>.
        Complex[] linearImage =
        [
            new(root, 0), Complex.Zero, Complex.Zero, new(root, 0),
        ];
        // A cloning map would instead produce |+>|+> = (|00>+|01>+|10>+|11>)/2.
        Complex[] cloneImage =
        [
            new(0.5, 0), new(0.5, 0), new(0.5, 0), new(0.5, 0),
        ];
        var squared = 0.0;
        for (var index = 0; index < 4; index++)
        {
            squared += (linearImage[index] - cloneImage[index]).SquaredMagnitude;
        }

        return Math.Sqrt(squared);
    }

    /// <summary>Checks whether the linear extension differs from the cloned superposition.</summary>
    /// <returns>True when the cloning map violates linearity.</returns>
    public static bool LinearityForbidsClone() => LinearityGap() > 1e-9;
}
