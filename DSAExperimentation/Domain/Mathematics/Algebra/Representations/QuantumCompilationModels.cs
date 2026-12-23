namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite local gate-cancellation optimization over reversible circuits.</summary>
public static class QuantumCircuitOptimizer
{
    /// <summary>Cancels adjacent identical involutive gates (H, X, CNOT).</summary>
    /// <param name="gates">The gate sequence.</param>
    /// <returns>The simplified gate sequence.</returns>
    public static IReadOnlyList<QuantumGate> CancelAdjacentInvolutions(IReadOnlyList<QuantumGate> gates)
    {
        ArgumentNullException.ThrowIfNull(gates);
        var simplified = new List<QuantumGate>();
        foreach (var gate in gates)
        {
            if (gate.Kind is not ("H" or "X" or "CNOT"))
            {
                throw new ArgumentException($"Unsupported gate kind '{gate.Kind}'.", nameof(gates));
            }

            if (simplified.Count > 0 && SameGate(simplified[^1], gate))
            {
                simplified.RemoveAt(simplified.Count - 1);
            }
            else
            {
                simplified.Add(gate);
            }
        }

        return simplified;
    }

    private static bool SameGate(QuantumGate first, QuantumGate second) =>
        first.Kind == second.Kind && first.Target == second.Target && first.Control == second.Control;
}
