namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

/// <summary>The primitive combinational gate kinds.</summary>
public enum LogicGate
{
    /// <summary>Logical conjunction.</summary>
    And,

    /// <summary>Logical disjunction.</summary>
    Or,

    /// <summary>Exclusive disjunction.</summary>
    Xor,

    /// <summary>Logical negation.</summary>
    Not,
}

// A structural combinational circuit: a DAG of gate nodes over primary inputs with named outputs.
// Depth is the critical-path length (the worst-case gate delay in unit-delay time) and area is the
// gate count. The circuit evaluates structurally; no behavioral simulator or timing model is implied.
/// <summary>A structural combinational circuit DAG with evaluation, depth and area.</summary>
public sealed class BooleanCircuit
{
    private readonly Gate[] _gates;
    private readonly int[] _outputs;
    private readonly int[] _depths;

    private BooleanCircuit(int inputCount, Gate[] gates, int[] outputs, int[] depths)
    {
        InputCount = inputCount;
        _gates = gates;
        _outputs = outputs;
        _depths = depths;
        Gates = [.. gates.Select(gate => (gate.Kind, (IReadOnlyList<int>)gate.Inputs))];
    }

    /// <summary>The number of primary inputs.</summary>
    public int InputCount { get; }

    /// <summary>The gate count (the combinational area).</summary>
    public int GateCount => _gates.Length;

    /// <summary>The gates in an order in which each reads only nodes before it. Nodes are numbered from the inputs on.</summary>
    public IReadOnlyList<(LogicGate Kind, IReadOnlyList<int> Inputs)> Gates { get; }

    /// <summary>The node of each output.</summary>
    public IReadOnlyList<int> Outputs => _outputs;

    /// <summary>The critical-path gate depth.</summary>
    public int Depth => _outputs.Length == 0 ? 0 : _outputs.Max(output => _depths[output]);

    /// <summary>Evaluates the circuit on an input assignment.</summary>
    /// <param name="inputs">One boolean per primary input.</param>
    /// <returns>One boolean per output.</returns>
    public bool[] Evaluate(bool[] inputs)
    {
        return EvaluateWithFault(inputs, faultGate: null, stuckValue: false);
    }

    /// <summary>Evaluates the circuit with one gate stuck at a constant value.</summary>
    /// <param name="inputs">One boolean per primary input.</param>
    /// <param name="faultGate">The zero-based gate index to force, or null for the fault-free circuit.</param>
    /// <param name="stuckValue">The constant output forced at the faulted gate.</param>
    /// <returns>One boolean per output.</returns>
    public bool[] EvaluateWithFault(bool[] inputs, int? faultGate, bool stuckValue)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        if (inputs.Length != InputCount)
        {
            throw new ArgumentException("The assignment must match the input count.", nameof(inputs));
        }

        if (faultGate is < 0 || faultGate >= _gates.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(faultGate));
        }

        var values = new bool[InputCount + _gates.Length];
        Array.Copy(inputs, values, InputCount);

        for (var index = 0; index < _gates.Length; index++)
        {
            var gate = _gates[index];
            var node = InputCount + index;
            values[node] = index == faultGate
                ? stuckValue
                : gate.Kind switch
                {
                    LogicGate.And => values[gate.Inputs[0]] && values[gate.Inputs[1]],
                    LogicGate.Or => values[gate.Inputs[0]] || values[gate.Inputs[1]],
                    LogicGate.Xor => values[gate.Inputs[0]] ^ values[gate.Inputs[1]],
                    LogicGate.Not => !values[gate.Inputs[0]],
                    _ => throw new InvalidOperationException("Unknown gate kind."),
                };
        }

        return [.. _outputs.Select(output => values[output])];
    }

    /// <summary>Builds a circuit from its gates.</summary>
    /// <param name="inputCount">The number of primary inputs, which are the first nodes.</param>
    /// <param name="gates">The gates in order, each a node of its own that reads nodes before it.</param>
    /// <param name="outputs">The node of each output.</param>
    /// <returns>The circuit.</returns>
    public static BooleanCircuit FromGates(
        int inputCount, IEnumerable<(LogicGate Kind, int[] Inputs)> gates, IReadOnlyList<int> outputs)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(inputCount);
        ArgumentNullException.ThrowIfNull(gates);
        ArgumentNullException.ThrowIfNull(outputs);
        var builder = new Builder(inputCount);
        var nodes = inputCount;
        foreach (var (kind, inputs) in gates)
        {
            if (inputs.Length != (kind == LogicGate.Not ? 1 : 2))
            {
                throw new ArgumentException("A negation reads one node and every other gate two.", nameof(gates));
            }

            nodes = builder.Add(kind, inputs) + 1;
        }

        if (outputs.Any(output => output < 0 || output >= nodes))
        {
            throw new ArgumentOutOfRangeException(nameof(outputs), "Every output must be a node of the circuit.");
        }

        return builder.Build([.. outputs]);
    }

    /// <summary>A half adder: inputs a, b; outputs sum and carry.</summary>
    /// <returns>The circuit.</returns>
    public static BooleanCircuit HalfAdder()
    {
        var builder = new Builder(2);
        var sum = builder.Add(LogicGate.Xor, 0, 1);
        var carry = builder.Add(LogicGate.And, 0, 1);
        return builder.Build([sum, carry]);
    }

    /// <summary>A full adder: inputs a, b, carry-in; outputs sum and carry-out.</summary>
    /// <returns>The circuit.</returns>
    public static BooleanCircuit FullAdder()
    {
        var builder = new Builder(3);
        var firstSum = builder.Add(LogicGate.Xor, 0, 1);
        var firstCarry = builder.Add(LogicGate.And, 0, 1);
        var sum = builder.Add(LogicGate.Xor, firstSum, 2);
        var secondCarry = builder.Add(LogicGate.And, firstSum, 2);
        var carry = builder.Add(LogicGate.Or, firstCarry, secondCarry);
        return builder.Build([sum, carry]);
    }

    /// <summary>
    /// An N-bit ripple-carry adder: inputs are A bits, B bits and carry-in; outputs are sum bits and
    /// carry-out.
    /// </summary>
    /// <param name="bits">The operand width.</param>
    /// <returns>The circuit.</returns>
    public static BooleanCircuit RippleCarryAdder(int bits)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bits);
        var builder = new Builder((bits * 2) + 1);
        var carry = bits * 2;
        var outputs = new int[bits + 1];

        for (var bit = 0; bit < bits; bit++)
        {
            var sum = builder.Add(LogicGate.Xor, bit, bits + bit);
            var firstCarry = builder.Add(LogicGate.And, bit, bits + bit);
            outputs[bit] = builder.Add(LogicGate.Xor, sum, carry);
            var secondCarry = builder.Add(LogicGate.And, sum, carry);
            carry = builder.Add(LogicGate.Or, firstCarry, secondCarry);
        }

        outputs[bits] = carry;
        return builder.Build(outputs);
    }

    /// <summary>
    /// An N-bit carry-lookahead adder computing each carry from generate/propagate terms in balanced
    /// AND/OR trees.
    /// </summary>
    /// <param name="bits">The operand width.</param>
    /// <returns>The circuit.</returns>
    public static BooleanCircuit CarryLookaheadAdder(int bits)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bits);
        var builder = new Builder((bits * 2) + 1);
        var carryIn = bits * 2;
        var propagates = new int[bits];
        var generates = new int[bits];

        for (var bit = 0; bit < bits; bit++)
        {
            propagates[bit] = builder.Add(LogicGate.Xor, bit, bits + bit);
            generates[bit] = builder.Add(LogicGate.And, bit, bits + bit);
        }

        var carries = new int[bits + 1];
        carries[0] = carryIn;

        for (var position = 1; position <= bits; position++)
        {
            var terms = new List<int>();
            for (var generateIndex = position - 1; generateIndex >= 0; generateIndex--)
            {
                var factors = new List<int>();
                for (var factor = position - 1; factor > generateIndex; factor--)
                {
                    factors.Add(propagates[factor]);
                }

                factors.Add(generates[generateIndex]);
                terms.Add(AndAll(builder, factors));
            }

            var carryFactors = new List<int>();
            for (var factor = position - 1; factor >= 0; factor--)
            {
                carryFactors.Add(propagates[factor]);
            }

            carryFactors.Add(carryIn);
            terms.Add(AndAll(builder, carryFactors));
            carries[position] = OrAll(builder, terms);
        }

        var outputs = new int[bits + 1];
        for (var bit = 0; bit < bits; bit++)
        {
            outputs[bit] = builder.Add(LogicGate.Xor, propagates[bit], carries[bit]);
        }

        outputs[bits] = carries[bits];
        return builder.Build(outputs);
    }

    private static int AndAll(Builder builder, IReadOnlyList<int> nodes)
    {
        var current = new List<int>(nodes);
        while (current.Count > 1)
        {
            var next = new List<int>();
            for (var index = 0; index < current.Count; index += 2)
            {
                next.Add(index + 1 < current.Count
                    ? builder.Add(LogicGate.And, current[index], current[index + 1])
                    : current[index]);
            }

            current = next;
        }

        return current[0];
    }

    private static int OrAll(Builder builder, IReadOnlyList<int> nodes)
    {
        var current = new List<int>(nodes);
        while (current.Count > 1)
        {
            var next = new List<int>();
            for (var index = 0; index < current.Count; index += 2)
            {
                next.Add(index + 1 < current.Count
                    ? builder.Add(LogicGate.Or, current[index], current[index + 1])
                    : current[index]);
            }

            current = next;
        }

        return current[0];
    }

    private readonly record struct Gate(LogicGate Kind, int[] Inputs);

    internal sealed class Builder
    {
        private readonly List<Gate> _gates = [];
        private readonly List<int> _depths = [];

        public Builder(int inputCount)
        {
            InputCount = inputCount;
            _depths.AddRange(Enumerable.Repeat(0, inputCount));
        }

        public int InputCount { get; }

        public int Add(LogicGate kind, params int[] inputs)
        {
            foreach (var input in inputs)
            {
                if (input < 0 || input >= _depths.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(inputs), "Gate input is not defined.");
                }
            }

            var depth = inputs.Max(input => _depths[input]) + 1;
            var node = _depths.Count;
            _gates.Add(new Gate(kind, inputs));
            _depths.Add(depth);
            return node;
        }

        public BooleanCircuit Build(int[] outputs) =>
            new(InputCount, [.. _gates], [.. outputs], [.. _depths]);
    }
}
