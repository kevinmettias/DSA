using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transformations.LinearMaps.Unitary;

// The CHSH expression E(a0,b0) + E(a0,b1) + E(a1,b0) - E(a1,b1). Answers fixed in advance reach 2. Two people who
// share a Bell pair can measure a spin along an angle in one plane each, and the largest eigenvalue of the operator
// they then measure says how far any shared state can take them with those angles.
/// <summary>The CHSH expression for predetermined answers and for measurements on a shared pair of qubits.</summary>
public static class TsirelsonBound
{
    private static readonly (double First, double Second) BestAlice = (0.0, Math.PI / 2);
    private static readonly (double First, double Second) BestBob = (Math.PI / 4, -Math.PI / 4);

    /// <summary>The greatest value of the expression over the 16 ways to fix all four answers in advance.</summary>
    public static double ClassicalValue =>
        Enumerable.Range(0, 16).Max(answers =>
        {
            int Answer(int index) => ((answers >> index) & 1) == 0 ? 1 : -1;
            return (Answer(0) * (Answer(2) + Answer(3))) + (Answer(1) * (Answer(2) - Answer(3)));
        });

    /// <summary>The greatest value for qubits, 2√2, as the norm of the CHSH operator at the best angles.</summary>
    public static double QuantumValue => OperatorNorm(BestAlice, BestBob);

    /// <summary>The mean product of the two results when a Bell pair (|00> + |11>)/√2 is measured.</summary>
    /// <param name="alice">The angle of the first measurement.</param>
    /// <param name="bob">The angle of the second measurement.</param>
    /// <returns>The correlation, between −1 and 1.</returns>
    public static double Correlator(double alice, double bob)
    {
        var observable = Product(Spin(alice), Spin(bob));

        // The Bell pair has the amplitude 1/√2 at the first and the last of the four basis states.
        return (observable[0][0] + observable[0][3] + observable[3][0] + observable[3][3]) / 2.0;
    }

    /// <summary>The value of the CHSH expression for a Bell pair and two angles on each side.</summary>
    /// <param name="alice">The two angles of the first person.</param>
    /// <param name="bob">The two angles of the second person.</param>
    /// <returns>The value.</returns>
    public static double BellPairValue((double First, double Second) alice, (double First, double Second) bob) =>
        Correlator(alice.First, bob.First) + Correlator(alice.First, bob.Second)
        + Correlator(alice.Second, bob.First) - Correlator(alice.Second, bob.Second);

    /// <summary>The greatest absolute value of the CHSH expression that any shared state gives at these angles.</summary>
    /// <param name="alice">The two angles of the first person.</param>
    /// <param name="bob">The two angles of the second person.</param>
    /// <returns>The norm of the CHSH operator.</returns>
    public static double OperatorNorm((double First, double Second) alice, (double First, double Second) bob)
    {
        double[][][] terms =
        [
            Product(Spin(alice.First), Spin(bob.First)),
            Product(Spin(alice.First), Spin(bob.Second)),
            Product(Spin(alice.Second), Spin(bob.First)),
            Product(Spin(alice.Second), Spin(bob.Second)),
        ];
        double[][] chsh =
        [
            .. Enumerable.Range(0, 4).Select(row => Enumerable.Range(0, 4).Select(column =>
                terms[0][row][column] + terms[1][row][column] + terms[2][row][column] - terms[3][row][column]).ToArray()),
        ];
        return AdversaryMethod.SpectralNorm(chsh);
    }

    // The spin along an angle in the plane of the Pauli matrices Z and X.
    private static double[][] Spin(double angle) =>
        [[Math.Cos(angle), Math.Sin(angle)], [Math.Sin(angle), -Math.Cos(angle)]];

    // What each person measures acts on one half of the shared state, so both together are the tensor product.
    private static double[][] Product(double[][] left, double[][] right) =>
        WrittenWeights.AsRows<double, TensorWeights<FloatingPlusTimes<double>, double, JaggedWeights<double>, JaggedWeights<double>>>(
            new(new(left, 2), new(right, 2)));
}
