using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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
                        result[index] += new Complex(0, -1) * one;
                        result[index | bit] += new Complex(0, 1) * zero;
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
