namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

// A gate that reads only two values can look at everything only through many layers. Gates that read as many values as
// they like, the large ones, need few. The weft is the largest number of large gates on a way through the circuit. The
// problem whether a circuit of bounded depth and weft t can be satisfied with exactly k inputs true defines the class W[t].
/// <summary>A circuit with one output whose AND and OR gates read any number of nodes.</summary>
public sealed class WeftCircuit
{
    private const int MostInputsOfASmallGate = 2;
    private readonly (LogicGate Kind, int[] Inputs)[] _gates;

    /// <summary>Creates a circuit.</summary>
    /// <param name="inputCount">The number of inputs, which are the first nodes.</param>
    /// <param name="gates">The gates in order, each a node that reads nodes before it. The last one is the output.</param>
    public WeftCircuit(int inputCount, IEnumerable<(LogicGate Kind, int[] Inputs)> gates)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(inputCount);
        ArgumentNullException.ThrowIfNull(gates);
        InputCount = inputCount;
        _gates = [.. gates];
        var (depths, wefts) = (new int[inputCount + _gates.Length], new int[inputCount + _gates.Length]);
        for (var gate = 0; gate < _gates.Length; gate++)
        {
            var ((kind, inputs), node) = (_gates[gate], inputCount + gate);
            if (kind == LogicGate.Xor || (kind == LogicGate.Not && inputs.Length != 1) || inputs.Any(input => input < 0 || input >= node))
            {
                throw new ArgumentException("A gate is an AND or an OR of nodes before it, or the negation of one.", nameof(gates));
            }

            depths[node] = inputs.Select(input => depths[input]).DefaultIfEmpty(0).Max() + 1;
            wefts[node] = inputs.Select(input => wefts[input]).DefaultIfEmpty(0).Max() + (inputs.Length > MostInputsOfASmallGate ? 1 : 0);
        }

        if (depths.Length == 0)
        {
            throw new ArgumentException("A circuit needs a node for its output.", nameof(gates));
        }

        (Depth, Weft) = (depths[^1], wefts[^1]);
    }

    /// <summary>The number of inputs.</summary>
    public int InputCount { get; }

    /// <summary>The largest number of gates on a way from an input to the output.</summary>
    public int Depth { get; }

    /// <summary>The largest number of gates with more than two inputs on a way from an input to the output.</summary>
    public int Weft { get; }

    /// <summary>The output for given inputs.</summary>
    /// <param name="inputs">The value of each input.</param>
    /// <returns>The value of the last node. An AND of nothing is true, and an OR of nothing is false.</returns>
    public bool Evaluate(IReadOnlyList<bool> inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        if (inputs.Count != InputCount)
        {
            throw new ArgumentException("Every input needs a value.", nameof(inputs));
        }

        var values = new bool[InputCount + _gates.Length];
        for (var input = 0; input < InputCount; input++)
        {
            values[input] = inputs[input];
        }

        for (var gate = 0; gate < _gates.Length; gate++)
        {
            var (kind, read) = _gates[gate];
            values[InputCount + gate] = kind switch
            {
                LogicGate.And => read.All(node => values[node]),
                LogicGate.Or => read.Any(node => values[node]),
                _ => !values[read[0]],
            };
        }

        return values[^1];
    }
}
