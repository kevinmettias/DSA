using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A finite stabilizer code over Pauli generators with syndrome decoding.</summary>
public sealed class StabilizerCode
{
    private readonly PauliString[] _generators;

    /// <summary>Creates a stabilizer code from its independent generators.</summary>
    /// <param name="qubitCount">The number of physical qubits.</param>
    /// <param name="generators">The stabilizer generators, which commute and of which none is a product of others.</param>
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

        if (generators.Any(first => generators.Any(second => !first.CommutesWith(second))))
        {
            throw new ArgumentException("Generators that do not commute leave no state unchanged.", nameof(generators));
        }

        if (!AreIndependent(generators))
        {
            throw new ArgumentException("A generator that is a product of others checks nothing new.", nameof(generators));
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

        return [.. _generators.Select(generator => generator.CommutesWith(error) ? 0 : 1)];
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

    // Two bits describe the operator on a qubit, one for X and one for Z, and Y has both. A product of Pauli strings then
    // adds their bits modulo 2, up to a phase. Each string is reduced by the earlier ones, and only a product of them
    // leaves nothing.
    private static bool AreIndependent(IEnumerable<PauliString> generators)
    {
        var reduced = new List<BigInteger>();

        foreach (var generator in generators)
        {
            var bits = generator.Operators.Aggregate(BigInteger.Zero, (sum, @operator) => (sum << 2) + BitsOf(@operator));
            bits = reduced.Aggregate(bits, (rest, earlier) => BigInteger.Min(rest, rest ^ earlier));

            if (bits.IsZero)
            {
                return false;
            }

            reduced.Add(bits);
        }

        return true;
    }

    private static int BitsOf(PauliOperator @operator) => @operator switch
    {
        PauliOperator.X => 0b01,
        PauliOperator.Z => 0b10,
        PauliOperator.Y => 0b11,
        _ => 0b00,
    };
}
