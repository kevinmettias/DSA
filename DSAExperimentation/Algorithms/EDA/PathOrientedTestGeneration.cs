using DSAExperimentation.Domain.Computing.Circuits;

namespace DSAExperimentation.Algorithms.EDA;

// PODEM. The good circuit and the faulty one are computed side by side from inputs that are partly unknown. To show a
// fault, the good gate must have the other value than the stuck one, and that difference must travel to an output. The
// search looks for the next value that helps, follows unknown wires back from it to one input, and decides only that
// input, so it branches on inputs alone. It gives a branch up as soon as the difference can neither arise nor get
// further. Both values of a decided input are tried, so an answer of null means that no input shows the fault.
/// <summary>The search for an input that shows a stuck gate, by deciding one input at a time.</summary>
public static class PathOrientedTestGeneration
{
    /// <summary>Finds an input for which a stuck gate changes some output.</summary>
    /// <param name="circuit">The circuit.</param>
    /// <param name="gate">The number of the gate.</param>
    /// <param name="stuckValue">The value its output is stuck at.</param>
    /// <returns>Such an input, or <see langword="null"/> when there is none.</returns>
    public static bool[]? FindTest(BooleanCircuit circuit, int gate, bool stuckValue)
    {
        ArgumentNullException.ThrowIfNull(circuit);
        ArgumentOutOfRangeException.ThrowIfNegative(gate);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(gate, circuit.GateCount);
        var search = new Search(circuit, circuit.InputCount + gate, stuckValue);

        return search.Succeeds() ? search.Input() : null;
    }

    private sealed class Search(BooleanCircuit circuit, int site, bool stuckValue)
    {
        private readonly IReadOnlyList<(LogicGate Kind, IReadOnlyList<int> Inputs)> _gates = circuit.Gates;
        private readonly bool?[] _good = new bool?[circuit.InputCount + circuit.GateCount];
        private readonly bool?[] _faulty = new bool?[circuit.InputCount + circuit.GateCount];

        public bool[] Input() => [.. _good.Take(circuit.InputCount).Select(value => value ?? false)];

        public bool Succeeds()
        {
            Compute();
            if (circuit.Outputs.Any(Differs))
            {
                return true;
            }

            if (Wanted() is not var (rail, node, value))
            {
                return false;
            }

            var (input, first) = TracedBack(rail, node, value);
            foreach (var choice in (bool[])[first, !first])
            {
                _good[input] = _faulty[input] = choice;
                if (Succeeds())
                {
                    return true;
                }
            }

            _good[input] = _faulty[input] = null;
            return false;
        }

        private void Compute()
        {
            for (var node = circuit.InputCount; node < _good.Length; node++)
            {
                var (kind, inputs) = _gates[node - circuit.InputCount];
                _good[node] = Value(kind, _good[inputs[0]], _good[inputs[^1]]);
                _faulty[node] = node == site ? stuckValue : Value(kind, _faulty[inputs[0]], _faulty[inputs[^1]]);
            }
        }

        private static bool? Value(LogicGate kind, bool? left, bool? right) => kind switch
        {
            LogicGate.And => left & right,
            LogicGate.Or => left | right,
            LogicGate.Xor => left ^ right,
            _ => !left,
        };

        private bool Differs(int node) => _good[node] is { } good && _faulty[node] is { } faulty && good != faulty;

        private bool IsOpen(int node) => _good[node] is null || _faulty[node] is null;

        // The value that would make the difference arise, or carry it through the next gate; null when neither is possible.
        private (bool?[] Rail, int Node, bool Value)? Wanted()
        {
            if (_good[site] is not { } good)
            {
                return (_good, site, !stuckValue);
            }

            return good == stuckValue ? null : NextOnTheWay();
        }

        private (bool?[] Rail, int Node, bool Value)? NextOnTheWay()
        {
            var leadsOut = new bool[_good.Length];
            foreach (var output in circuit.Outputs)
            {
                leadsOut[output] = IsOpen(output);
            }

            for (var node = _good.Length - 1; node >= circuit.InputCount; node--)
            {
                var (kind, inputs) = _gates[node - circuit.InputCount];
                if (!leadsOut[node])
                {
                    continue;
                }

                if (inputs.Any(Differs))
                {
                    // The difference is at one input and the other is open; this value of it lets the difference through.
                    var side = inputs.First(IsOpen);
                    return (_good[side] is null ? _good : _faulty, side, kind == LogicGate.And);
                }

                foreach (var input in inputs)
                {
                    leadsOut[input] |= IsOpen(input);
                }
            }

            return null;
        }

        // An open gate has an open input on the same rail, so the way back ends at an input that is not decided yet.
        private (int Input, bool Value) TracedBack(bool?[] rail, int node, bool value)
        {
            while (node >= circuit.InputCount)
            {
                var (kind, inputs) = _gates[node - circuit.InputCount];
                var open = inputs.First(input => rail[input] is null);
                value = kind switch
                {
                    LogicGate.Not => !value,
                    LogicGate.Xor => value ^ (inputs.Select(input => rail[input]).FirstOrDefault(known => known is not null) ?? false),
                    _ => value,
                };
                node = open;
            }

            return (node, value);
        }
    }
}
