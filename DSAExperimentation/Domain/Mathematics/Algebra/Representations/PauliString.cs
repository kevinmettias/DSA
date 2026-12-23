namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A tensor product of Pauli operators on n qubits.</summary>
/// <param name="Operators">The operator on each qubit.</param>
public sealed record PauliString(PauliOperator[] Operators)
{
    /// <summary>Builds a single-qubit Pauli operator on a register.</summary>
    /// <param name="qubitCount">The number of qubits.</param>
    /// <param name="qubit">The target qubit.</param>
    /// <param name="operator">The Pauli operator.</param>
    /// <returns>The Pauli string.</returns>
    public static PauliString Single(int qubitCount, int qubit, PauliOperator @operator)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(qubitCount);
        if (qubit < 0 || qubit >= qubitCount)
        {
            throw new ArgumentOutOfRangeException(nameof(qubit));
        }

        var operators = new PauliOperator[qubitCount];
        operators[qubit] = @operator;
        return new PauliString(operators);
    }

    /// <summary>Builds the identity Pauli string.</summary>
    /// <param name="qubitCount">The number of qubits.</param>
    /// <returns>The identity string.</returns>
    public static PauliString IdentityString(int qubitCount) =>
        new(Enumerable.Repeat(PauliOperator.Identity, qubitCount).ToArray());

    /// <summary>Checks whether this Pauli string is the identity.</summary>
    /// <returns>True when every qubit carries I.</returns>
    public bool IsIdentity => Operators.All(value => value == PauliOperator.Identity);
}
