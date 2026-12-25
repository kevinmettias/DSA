using DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Circuits;

/// <summary>Circuits with gates and wires chosen at random, and all their inputs.</summary>
internal static class RandomCircuits
{
    public static BooleanCircuit Next(Random random, int inputs, int gates, int outputs)
    {
        var nodes = Enumerable.Range(0, gates).Select(gate =>
        {
            var kind = (LogicGate)random.Next(4);
            int[] sources = [.. Enumerable.Range(0, kind == LogicGate.Not ? 1 : 2).Select(_ => random.Next(inputs + gate))];
            return (kind, sources);
        });

        // The last gates are the outputs, so that few gates lead nowhere.
        return BooleanCircuit.FromGates(inputs, nodes, [.. Enumerable.Range(inputs + gates - outputs, outputs)]);
    }

    public static IEnumerable<bool[]> Assignments(int inputs) =>
        Enumerable.Range(0, 1 << inputs).Select(bits => Enumerable.Range(0, inputs).Select(input => (bits >> input & 1) != 0).ToArray());
}
