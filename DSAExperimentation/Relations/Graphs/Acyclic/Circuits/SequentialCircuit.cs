namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

// A machine with a finite memory is a circuit without memory whose first outputs are fed back into its first inputs, one
// clock tick later. Everything about the machine is decided by that circuit and by the values the memory starts with.
/// <summary>A clocked circuit: combinational logic with registers that carry its state from tick to tick.</summary>
public sealed class SequentialCircuit
{
    private readonly bool[] _start;

    /// <summary>Closes a combinational circuit through registers.</summary>
    /// <param name="logic">Its first inputs are the state, and its first outputs the next state.</param>
    /// <param name="start">What the registers hold before the first tick.</param>
    public SequentialCircuit(BooleanCircuit logic, IReadOnlyList<bool> start)
    {
        ArgumentNullException.ThrowIfNull(logic);
        ArgumentNullException.ThrowIfNull(start);
        if (start.Count > logic.InputCount || start.Count > logic.Outputs.Count)
        {
            throw new ArgumentException("Every register needs an input and an output of the logic.", nameof(start));
        }

        Logic = logic;
        _start = [.. start];
    }

    /// <summary>The combinational part.</summary>
    public BooleanCircuit Logic { get; }

    /// <summary>What the registers hold before the first tick.</summary>
    public IReadOnlyList<bool> Start => _start;

    /// <summary>The number of inputs that come from outside.</summary>
    public int InputCount => Logic.InputCount - _start.Length;

    /// <summary>The number of outputs that go outside.</summary>
    public int OutputCount => Logic.Outputs.Count - _start.Length;

    /// <summary>One tick.</summary>
    /// <param name="state">What the registers hold.</param>
    /// <param name="inputs">The inputs from outside.</param>
    /// <returns>What the registers hold next, and the outputs during the tick.</returns>
    public (bool[] Next, bool[] Outputs) Step(IReadOnlyList<bool> state, IReadOnlyList<bool> inputs)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(inputs);
        if (state.Count != _start.Length || inputs.Count != InputCount)
        {
            throw new ArgumentException("The state and the inputs must fit the circuit.", nameof(inputs));
        }

        var values = Logic.Evaluate([.. state, .. inputs]);
        return (values[.._start.Length], values[_start.Length..]);
    }
}
