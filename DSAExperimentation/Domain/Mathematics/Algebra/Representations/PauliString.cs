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

    /// <summary>Reads a Pauli string from its letters.</summary>
    /// <param name="letters">I, X, Y or Z for each qubit.</param>
    /// <returns>The Pauli string.</returns>
    public static PauliString Parse(string letters)
    {
        ArgumentNullException.ThrowIfNull(letters);
        return new PauliString([.. letters.Select(letter => letter switch
        {
            'I' => PauliOperator.Identity,
            'X' => PauliOperator.X,
            'Y' => PauliOperator.Y,
            'Z' => PauliOperator.Z,
            _ => throw new ArgumentException($"{letter} is not a Pauli operator.", nameof(letters)),
        })]);
    }

    /// <summary>The product with another Pauli string, up to a phase.</summary>
    /// <param name="other">The other Pauli string.</param>
    /// <returns>On each qubit, the product of the two operators without its factor ±1 or ±i.</returns>
    public PauliString Times(PauliString other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (other.Operators.Length != Operators.Length)
        {
            throw new ArgumentException("The Pauli strings must act on the same qubits.", nameof(other));
        }

        return new PauliString([.. Operators.Zip(other.Operators, Product)]);

        // Two different ones of X, Y and Z give the third.
        static PauliOperator Product(PauliOperator left, PauliOperator right) =>
            left == PauliOperator.Identity ? right
            : right == PauliOperator.Identity ? left
            : left == right ? PauliOperator.Identity
            : Array.Find([PauliOperator.X, PauliOperator.Y, PauliOperator.Z], third => third != left && third != right);
    }

    /// <summary>Checks whether this Pauli string commutes with another on the same qubits.</summary>
    /// <param name="other">The other Pauli string.</param>
    /// <returns>True when the two differ, without either being I, on an even number of qubits.</returns>
    public bool CommutesWith(PauliString other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (other.Operators.Length != Operators.Length)
        {
            throw new ArgumentException("The Pauli strings must act on the same qubits.", nameof(other));
        }

        return Operators.Zip(other.Operators).Count(pair =>
            pair.First != PauliOperator.Identity
            && pair.Second != PauliOperator.Identity
            && pair.First != pair.Second) % 2 == 0;
    }

    /// <summary>Two Pauli strings are equal when they have the same operator on every qubit.</summary>
    /// <param name="other">The other Pauli string.</param>
    /// <returns>True when they are the same tensor product.</returns>
    public bool Equals(PauliString? other) => other is not null && Operators.AsSpan().SequenceEqual(other.Operators);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = default(HashCode);
        foreach (var @operator in Operators)
        {
            hash.Add(@operator);
        }

        return hash.ToHashCode();
    }

    /// <summary>Checks whether this Pauli string is the identity.</summary>
    /// <returns>True when every qubit carries I.</returns>
    public bool IsIdentity => Operators.All(value => value == PauliOperator.Identity);
}
