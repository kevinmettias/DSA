namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A finite stabilizer code over Pauli generators with syndrome decoding.</summary>
public sealed class StabilizerCode
{
    private readonly PauliString[] _generators;

    /// <summary>Creates a stabilizer code from its independent generators.</summary>
    /// <param name="qubitCount">The number of physical qubits.</param>
    /// <param name="generators">The stabilizer generators.</param>
    public StabilizerCode(int qubitCount, IReadOnlyList<PauliString> generators)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(qubitCount);
        ArgumentNullException.ThrowIfNull(generators);
        if (generators.Count == 0)
        {
            throw new ArgumentException("A stabilizer code needs at least one generator.", nameof(generators));
        }

        if (generators.Any(generator => generator.Operators.Length != qubitCount))
        {
            throw new ArgumentException("Every generator must act on all qubits.", nameof(generators));
        }

        _generators = [.. generators];
    }

    /// <summary>The number of physical qubits.</summary>
    public int QubitCount => _generators[0].Operators.Length;

    /// <summary>The number of stabilizer generators.</summary>
    public int GeneratorCount => _generators.Length;

    /// <summary>The stabilizer generators.</summary>
    public IReadOnlyList<PauliString> Generators => _generators;

    /// <summary>The syndrome of a Pauli error: one anticommutation bit per generator.</summary>
    /// <param name="error">The Pauli error.</param>
    /// <returns>The syndrome bits.</returns>
    public int[] Syndrome(PauliString error)
    {
        ArgumentNullException.ThrowIfNull(error);
        if (error.Operators.Length != QubitCount)
        {
            throw new ArgumentException("Error acts on the wrong number of qubits.", nameof(error));
        }

        var syndrome = new int[GeneratorCount];
        for (var generator = 0; generator < GeneratorCount; generator++)
        {
            var parity = 0;
            for (var qubit = 0; qubit < QubitCount; qubit++)
            {
                if (Anticommute(_generators[generator].Operators[qubit], error.Operators[qubit]))
                {
                    parity ^= 1;
                }
            }

            syndrome[generator] = parity;
        }

        return syndrome;
    }

    /// <summary>Finds a single-qubit Pauli correction matching the error syndrome.</summary>
    /// <param name="error">The detected error (expected at most single-qubit).</param>
    /// <returns>The correction Pauli string, or null when no single-qubit correction matches.</returns>
    public PauliString? FindSingleQubitCorrection(PauliString error)
    {
        ArgumentNullException.ThrowIfNull(error);
        var target = Syndrome(error);
        if (target.All(bit => bit == 0))
        {
            return PauliString.IdentityString(QubitCount);
        }

        for (var qubit = 0; qubit < QubitCount; qubit++)
        {
            foreach (var @operator in new[] { PauliOperator.X, PauliOperator.Z, PauliOperator.Y })
            {
                var candidate = PauliString.Single(QubitCount, qubit, @operator);
                if (Syndrome(candidate).SequenceEqual(target))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    /// <summary>The three-qubit bit-flip code with stabilizers ZZ I and I ZZ.</summary>
    /// <returns>The stabilizer code.</returns>
    public static StabilizerCode BitFlipThreeQubit() =>
        new(3,
        [
            new PauliString([PauliOperator.Z, PauliOperator.Z, PauliOperator.Identity]),
            new PauliString([PauliOperator.Identity, PauliOperator.Z, PauliOperator.Z]),
        ]);

    /// <summary>The three-qubit phase-flip code with stabilizers XX I and I XX.</summary>
    /// <returns>The stabilizer code.</returns>
    public static StabilizerCode PhaseFlipThreeQubit() =>
        new(3,
        [
            new PauliString([PauliOperator.X, PauliOperator.X, PauliOperator.Identity]),
            new PauliString([PauliOperator.Identity, PauliOperator.X, PauliOperator.X]),
        ]);

    private static bool Anticommute(PauliOperator first, PauliOperator second) =>
        first != PauliOperator.Identity
        && second != PauliOperator.Identity
        && first != second;
}
