using DSAExperimentation.Domain.Computing.Circuits;

namespace DSAExperimentation.Algorithms.Symbolic;

// To choose k vertices of a graph is to make k inputs of a circuit true. The circuit for independent vertices has one
// large gate over small ones, and the circuit for dominating vertices has a large gate over large ones. That is the
// difference between the classes W[1] and W[2], for which the two problems are complete.
/// <summary>Satisfying a circuit with a given number of true inputs, and two graph problems written that way.</summary>
public static class WeightedSatisfiability
{
    /// <summary>Finds inputs that satisfy a circuit, exactly so many of them true.</summary>
    /// <param name="circuit">The circuit.</param>
    /// <param name="weight">The number of true inputs, which is the parameter k.</param>
    /// <returns>The true inputs in ascending order, or null when no choice of that size satisfies the circuit.</returns>
    public static IReadOnlyList<int>? Solve(WeftCircuit circuit, int weight)
    {
        ArgumentNullException.ThrowIfNull(circuit);
        ArgumentOutOfRangeException.ThrowIfNegative(weight);
        var inputs = new bool[circuit.InputCount];
        return Choose(0, weight) ? [.. Enumerable.Range(0, inputs.Length).Where(input => inputs[input])] : null;

        bool Choose(int from, int left)
        {
            if (left == 0)
            {
                return circuit.Evaluate(inputs);
            }

            for (var input = from; input <= inputs.Length - left; input++)
            {
                inputs[input] = true;
                if (Choose(input + 1, left - 1))
                {
                    return true;
                }

                inputs[input] = false;
            }

            return false;
        }
    }

    /// <summary>The circuit that is satisfied by the sets of vertices without an edge between them: weft 1.</summary>
    /// <param name="vertexCount">The number of vertices, which are the inputs.</param>
    /// <param name="edges">The edges.</param>
    /// <returns>An AND over all edges of "not both ends".</returns>
    public static WeftCircuit IndependentSet(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        return new WeftCircuit(vertexCount,
        [
            .. edges.Select(edge => (LogicGate.And, (int[])[edge.First, edge.Second])),
            .. edges.Select((_, index) => (LogicGate.Not, (int[])[vertexCount + index])),
            (LogicGate.And, [.. Enumerable.Range(vertexCount + edges.Count, edges.Count)]),
        ]);
    }

    /// <summary>The circuit that is satisfied by the sets of vertices that every vertex is in or next to: weft 2.</summary>
    /// <param name="vertexCount">The number of vertices, which are the inputs.</param>
    /// <param name="edges">The edges.</param>
    /// <returns>An AND over all vertices of "it or a neighbour".</returns>
    public static WeftCircuit DominatingSet(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        var near = edges.Concat(edges.Select(edge => (First: edge.Second, Second: edge.First)))
            .ToLookup(edge => edge.First, edge => edge.Second);
        return new WeftCircuit(vertexCount,
        [
            .. Enumerable.Range(0, vertexCount).Select(vertex => (LogicGate.Or, (int[])[vertex, .. near[vertex].Distinct()])),
            (LogicGate.And, [.. Enumerable.Range(vertexCount, vertexCount)]),
        ]);
    }
}
