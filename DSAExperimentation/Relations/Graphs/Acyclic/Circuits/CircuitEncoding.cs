using DSAExperimentation.Relations.Constraints;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

// Tseitin's encoding: a variable for each gate, and the clauses that make it equal to what the gate computes. There are
// at most four for each gate, so the clauses grow with the circuit and not with its truth table, and an assignment that
// satisfies them is an input together with the value of every wire. Two copies of a circuit that share their inputs ask
// whether they can differ; copies in a row, each reading the state the last one left, ask what a machine can do.
/// <summary>Circuits as clauses, for questions about them that a satisfiability solver can answer.</summary>
public sealed class CircuitEncoding
{
    private readonly List<int[]> _clauses = [];
    private int _variables;

    /// <summary>The clauses so far, as signed variable numbers.</summary>
    public IReadOnlyList<int[]> Clauses => _clauses;

    /// <summary>Finds an input for which two circuits give different outputs.</summary>
    /// <param name="first">The first circuit.</param>
    /// <param name="second">A circuit with as many inputs and outputs.</param>
    /// <returns>Such an input, or <see langword="null"/> when the circuits are equivalent.</returns>
    public static bool[]? Difference(BooleanCircuit first, BooleanCircuit second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        if (first.InputCount != second.InputCount || first.Outputs.Count != second.Outputs.Count)
        {
            throw new ArgumentException("The circuits need the same inputs and outputs.", nameof(second));
        }

        var encoding = new CircuitEncoding();
        var inputs = encoding.NewVariables(first.InputCount);
        return encoding.InputThatTellsApart(inputs, encoding.Add(first, inputs), encoding.Add(second, inputs));
    }

    /// <summary>Finds an input that shows a stuck gate at some output.</summary>
    /// <param name="circuit">The circuit.</param>
    /// <param name="gate">The number of the gate.</param>
    /// <param name="stuckValue">The value its output is stuck at.</param>
    /// <returns>Such an input, or <see langword="null"/> when no input shows the fault.</returns>
    public static bool[]? DetectingInput(BooleanCircuit circuit, int gate, bool stuckValue)
    {
        ArgumentNullException.ThrowIfNull(circuit);
        ArgumentOutOfRangeException.ThrowIfNegative(gate);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(gate, circuit.GateCount);
        var encoding = new CircuitEncoding();
        var inputs = encoding.NewVariables(circuit.InputCount);
        return encoding.InputThatTellsApart(inputs, encoding.Add(circuit, inputs), encoding.Add(circuit, inputs, (gate, stuckValue)));
    }

    /// <summary>Makes variables that no clause mentions yet.</summary>
    /// <param name="count">How many.</param>
    /// <returns>Their numbers.</returns>
    public int[] NewVariables(int count) => [.. Enumerable.Range(0, count).Select(_ => ++_variables)];

    /// <summary>Requires one of some literals to be true.</summary>
    /// <param name="clause">The literals: the number of a variable, negative for its negation.</param>
    public void Require(params int[] clause) => _clauses.Add(clause);

    /// <summary>Adds a copy of a circuit.</summary>
    /// <param name="circuit">The circuit.</param>
    /// <param name="inputs">The literal each input reads.</param>
    /// <param name="stuck">A gate whose output is fixed instead of computed, if any.</param>
    /// <returns>The literal of each output.</returns>
    public int[] Add(BooleanCircuit circuit, IReadOnlyList<int> inputs, (int Gate, bool Value)? stuck = null)
    {
        ArgumentNullException.ThrowIfNull(circuit);
        ArgumentNullException.ThrowIfNull(inputs);
        if (inputs.Count != circuit.InputCount)
        {
            throw new ArgumentException("Every input needs a literal.", nameof(inputs));
        }

        List<int> nodes = [.. inputs];
        foreach (var (kind, sources) in circuit.Gates)
        {
            var isStuck = stuck is { } fault && nodes.Count - circuit.InputCount == fault.Gate;
            nodes.Add(isStuck ? Constant(stuck!.Value.Value) : Gate(kind, nodes[sources[0]], nodes[sources[^1]]));
        }

        return [.. circuit.Outputs.Select(output => nodes[output])];
    }

    /// <summary>Looks for values of all variables that satisfy every clause and one literal more.</summary>
    /// <param name="wanted">The extra literal, which is not kept.</param>
    /// <returns>The value of each variable, or <see langword="null"/> when there are none.</returns>
    public Func<int, bool>? Solve(int wanted)
    {
        var result = CnfSat.Cdcl([.. _clauses, [wanted]]);
        return result.Satisfiable ? variable => result.Assignment.GetValueOrDefault(variable) : null;
    }

    private bool[]? InputThatTellsApart(int[] inputs, int[] first, int[] second)
    {
        int[] differences = [.. first.Zip(second, (left, right) => Gate(LogicGate.Xor, left, right))];
        var some = NewVariables(1)[0];
        Require([-some, .. differences]);
        var values = Solve(some);

        return values is null ? null : [.. inputs.Select(values)];
    }

    private int Constant(bool value)
    {
        var variable = NewVariables(1)[0];
        Require(value ? variable : -variable);
        return variable;
    }

    private int Gate(LogicGate kind, int left, int right)
    {
        if (kind == LogicGate.Not)
        {
            return -left;
        }

        var output = NewVariables(1)[0];
        switch (kind)
        {
            case LogicGate.And:
                Require(-output, left);
                Require(-output, right);
                Require(output, -left, -right);
                break;
            case LogicGate.Or:
                Require(output, -left);
                Require(output, -right);
                Require(-output, left, right);
                break;
            default:
                Require(-output, left, right);
                Require(-output, -left, -right);
                Require(output, -left, right);
                Require(output, left, -right);
                break;
        }

        return output;
    }
}
