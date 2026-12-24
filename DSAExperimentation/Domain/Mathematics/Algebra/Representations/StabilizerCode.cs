using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// The generators split the states of the qubits by whether each leaves them as they are or changes their sign, and the code is
// the part that all leave. An error moves the code to another part, which its syndrome names. Errors that combine to a product
// of generators do the same to the code, so a correction need not be the error itself. An error that commutes with all generators
// without being such a product goes unnoticed and changes what is encoded; the fewest qubits one can act on is the distance.
/// <summary>A quantum error-correcting code, given by Pauli strings that leave its states unchanged.</summary>
public sealed class StabilizerCode
{
    private static readonly PauliOperator[] Errors = [PauliOperator.X, PauliOperator.Z, PauliOperator.Y];

    private readonly PauliString[] _generators;
    private readonly List<BigInteger> _basis = [];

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

        foreach (var generator in generators)
        {
            var rest = Reduced(generator);

            if (rest.IsZero)
            {
                throw new ArgumentException("A generator that is a product of others checks nothing new.", nameof(generators));
            }

            _basis.Add(rest);
        }

        _generators = [.. generators];
    }

    /// <summary>The number of physical qubits.</summary>
    public int QubitCount => _generators[0].Operators.Length;

    /// <summary>The number of stabilizer generators.</summary>
    public int GeneratorCount => _generators.Length;

    /// <summary>The number of qubits that the code protects.</summary>
    public int LogicalQubitCount => QubitCount - GeneratorCount;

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

    /// <summary>Whether a Pauli string is a product of generators, up to its phase, and so does nothing to the code.</summary>
    /// <param name="error">The Pauli string.</param>
    /// <returns>True when it is.</returns>
    public bool IsStabilizer(PauliString error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return Reduced(error).IsZero;
    }

    /// <summary>Finds an error on as few qubits as possible that has a given syndrome.</summary>
    /// <param name="syndrome">One bit for each generator.</param>
    /// <returns>The error. Applying it again undoes every error that differs from it by a product of generators.</returns>
    public PauliString LeastErrorOf(IReadOnlyList<int> syndrome)
    {
        ArgumentNullException.ThrowIfNull(syndrome);

        if (syndrome.Count != GeneratorCount || syndrome.Any(bit => bit is not (0 or 1)))
        {
            throw new ArgumentException("A syndrome has a bit for each generator.", nameof(syndrome));
        }

        // The generators are independent, so each syndrome has an error, also one on no more qubits than there are generators.
        for (var weight = 0; ; weight++)
        {
            if (Complete(new PauliOperator[QubitCount], [.. syndrome], weight, isLogical: false) is { } error)
            {
                return error;
            }
        }
    }

    /// <summary>The fewest qubits on which an error can act that no generator notices and that changes what is encoded.</summary>
    /// <returns>The code's distance d. Errors on fewer than d/2 qubits are corrected.</returns>
    /// <exception cref="InvalidOperationException">The code encodes nothing.</exception>
    public int Distance()
    {
        if (LogicalQubitCount == 0)
        {
            throw new InvalidOperationException("A code without logical qubits has nothing to lose.");
        }

        var weight = 1;

        while (Complete(new PauliOperator[QubitCount], new int[GeneratorCount], weight, isLogical: true) is null)
        {
            weight++;
        }

        return weight;
    }

    /// <summary>The three-qubit bit-flip code with stabilizers ZZI and IZZ.</summary>
    /// <returns>The stabilizer code.</returns>
    public static StabilizerCode BitFlipThreeQubit() => Of("ZZI", "IZZ");

    /// <summary>The three-qubit phase-flip code with stabilizers XXI and IXX.</summary>
    /// <returns>The stabilizer code.</returns>
    public static StabilizerCode PhaseFlipThreeQubit() => Of("XXI", "IXX");

    /// <summary>The five-qubit code, the smallest that corrects every error on one qubit.</summary>
    /// <returns>The stabilizer code.</returns>
    public static StabilizerCode FiveQubit() => Of("XZZXI", "IXZZX", "XIXZZ", "ZXIXZ");

    /// <summary>Steane's code on seven qubits, whose checks for either kind of flip are those of the Hamming code.</summary>
    /// <returns>The stabilizer code.</returns>
    public static StabilizerCode Steane() => Of("IIIXXXX", "IXXIIXX", "XIXIXIX", "IIIZZZZ", "IZZIIZZ", "ZIZIZIZ");

    /// <summary>Shor's code on nine qubits: the phase-flip code, with each of its qubits in the bit-flip code.</summary>
    /// <returns>The stabilizer code.</returns>
    public static StabilizerCode Shor() => Of(
        "ZZIIIIIII", "IZZIIIIII", "IIIZZIIII", "IIIIZZIII", "IIIIIIZZI", "IIIIIIIZZ", "XXXXXXIII", "IIIXXXXXX");

    // A qubit sits on each edge of a square grid on a torus. X on the edges at a point and Z on the edges around a square share
    // no edge or two, so they commute. The product of all the points is 1, and so is that of all the squares, so one of each is
    // left out. What goes unnoticed and matters are the loops around the torus.
    /// <summary>Kitaev's toric code on a grid of n×n squares.</summary>
    /// <param name="size">The number n, at least 2.</param>
    /// <returns>The code, with 2n² qubits, of which two are encoded, and distance n.</returns>
    public static StabilizerCode Toric(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 2);
        int Right(int row, int column) => 2 * (((row % size) * size) + (column % size));
        int Down(int row, int column) => Right(row, column) + 1;
        PauliString On(PauliOperator @operator, params int[] edges)
        {
            var operators = new PauliOperator[2 * size * size];
            Array.ForEach(edges, edge => operators[edge] = @operator);
            return new PauliString(operators);
        }

        var places = Enumerable.Range(1, (size * size) - 1).Select(place => (Row: place / size, Column: place % size)).ToArray();
        return new StabilizerCode(
            2 * size * size,
            [
                .. places.Select(at => On(
                    PauliOperator.X, Right(at.Row, at.Column), Right(at.Row, at.Column + size - 1), Down(at.Row, at.Column), Down(at.Row + size - 1, at.Column))),
                .. places.Select(at => On(
                    PauliOperator.Z, Right(at.Row, at.Column), Right(at.Row + 1, at.Column), Down(at.Row, at.Column), Down(at.Row, at.Column + 1))),
            ]);
    }

    private static StabilizerCode Of(params string[] generators) =>
        new(generators[0].Length, [.. generators.Select(PauliString.Parse)]);

    // Extends an error by operators on exactly some more qubits until no generator is left to explain. A generator that still
    // notices the error must meet one of the new operators, so only the qubits it acts on are tried. When none notices it, but it
    // does nothing to the code, any qubit can be next.
    private PauliString? Complete(PauliOperator[] error, int[] open, int left, bool isLogical)
    {
        var unexplained = Array.IndexOf(open, 1);

        if (left == 0)
        {
            var found = new PauliString([.. error]);
            return unexplained < 0 && (!isLogical || !IsStabilizer(found)) ? found : null;
        }

        for (var qubit = 0; qubit < error.Length; qubit++)
        {
            if (error[qubit] != PauliOperator.Identity
                || (unexplained >= 0 && _generators[unexplained].Operators[qubit] == PauliOperator.Identity))
            {
                continue;
            }

            foreach (var @operator in Errors.Where(own => unexplained < 0 || own != _generators[unexplained].Operators[qubit]))
            {
                error[qubit] = @operator;
                int[] next = [.. open.Zip(_generators, (bit, generator) =>
                    generator.Operators[qubit] == PauliOperator.Identity || generator.Operators[qubit] == @operator ? bit : 1 - bit)];
                var found = Complete(error, next, left - 1, isLogical);
                error[qubit] = PauliOperator.Identity;

                if (found is not null)
                {
                    return found;
                }
            }
        }

        return null;
    }

    // Two bits describe the operator on a qubit, one for X and one for Z, and Y has both. A product of Pauli strings then
    // adds their bits modulo 2, up to a phase. Each string is reduced by the earlier ones, and only a product of them
    // leaves nothing.
    private BigInteger Reduced(PauliString pauli) => _basis.Aggregate(
        pauli.Operators.Aggregate(BigInteger.Zero, (sum, @operator) => (sum << 2) + BitsOf(@operator)),
        (rest, earlier) => BigInteger.Min(rest, rest ^ earlier));

    private static int BitsOf(PauliOperator @operator) => @operator switch
    {
        PauliOperator.X => 0b01,
        PauliOperator.Z => 0b10,
        PauliOperator.Y => 0b11,
        _ => 0b00,
    };
}
