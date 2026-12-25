using System.Numerics;
using DSAExperimentation.Relations.Graphs.Laplacian;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// Ohm's law for a resistor, Fourier's for a wall, Poiseuille's for a pipe and Hooke's for a spring say the same: what flows
// is a conductance times a difference. What flows is electricity, heat, a fluid or a force, and what differs is a voltage,
// a temperature, a pressure or a place. The kinds say which of them a network is, and it is a network only when the flow is
// the product of the other two, so voltages with thermal conductances do not compile.
//
// A current that goes back and forth is the same over complex numbers, where a coil and a capacitor conduct too. An ideal
// operational amplifier puts out whatever current keeps its two inputs at one voltage, and draws none through them.
/// <summary>A network at rest, in which as much leaves each node as comes in.</summary>
/// <typeparam name="TPotential">The kind of what differs between the nodes.</typeparam>
/// <typeparam name="TConductance">The kind of what each branch conducts by.</typeparam>
/// <typeparam name="TFlow">The kind of what flows.</typeparam>
/// <typeparam name="TNumber">The numbers.</typeparam>
/// <typeparam name="TElimination">How the equations are solved.</typeparam>
/// <param name="nodeCount">How many nodes there are, each named by its index.</param>
/// <param name="branches">The two ends of each branch and its conductance.</param>
public sealed class FlowNetwork<TPotential, TConductance, TFlow, TNumber, TElimination>(
    int nodeCount, IEnumerable<(int From, int To, Quantity<TConductance, TNumber> Conductance)> branches)
    where TPotential : IQuantityKind
    where TConductance : IQuantityKind
    where TFlow : IProduct<TConductance, TPotential>
    where TNumber : IAdditionOperators<TNumber, TNumber, TNumber>, ISubtractionOperators<TNumber, TNumber, TNumber>,
        IMultiplyOperators<TNumber, TNumber, TNumber>, IAdditiveIdentity<TNumber, TNumber>, IMultiplicativeIdentity<TNumber, TNumber>
    where TElimination : struct, IElimination<TNumber>
{
    private readonly PotentialNetwork<TNumber, TElimination> _network =
        new(nodeCount, branches.Select(branch => (branch.From, branch.To, branch.Conductance.Value)));

    /// <summary>Finds the potential of every node.</summary>
    /// <param name="held">The nodes that are kept at a potential from outside, such as the ground.</param>
    /// <param name="sources">What flows in from outside at other nodes; nothing where none is given.</param>
    /// <param name="amplifiers">The two inputs and the output of each ideal amplifier.</param>
    /// <returns>The potentials.</returns>
    /// <exception cref="InvalidOperationException">The potentials are not determined.</exception>
    /// <exception cref="ArgumentException">A node is the output of two amplifiers, or it is held.</exception>
    public Quantity<TPotential, TNumber>[] Potentials(
        IReadOnlyDictionary<int, Quantity<TPotential, TNumber>> held, IReadOnlyDictionary<int, Quantity<TFlow, TNumber>>? sources = null,
        IReadOnlyCollection<(int Plus, int Minus, int Output)>? amplifiers = null)
    {
        ArgumentNullException.ThrowIfNull(held);
        var potentials = _network.Potentials(Numbers(held), sources is null ? null : Numbers(sources), amplifiers)
            ?? throw new InvalidOperationException("The potentials are not determined: a node or an amplifier hangs loose.");

        return [.. potentials.Select(potential => new Quantity<TPotential, TNumber>(potential))];
    }

    /// <summary>What flows along each branch, from its first end to its second.</summary>
    /// <param name="potentials">The potential of every node.</param>
    /// <returns>The flows, negative where it goes the other way.</returns>
    public Quantity<TFlow, TNumber>[] Flows(IReadOnlyList<Quantity<TPotential, TNumber>> potentials) =>
        [.. _network.Flows([.. potentials.Select(potential => potential.Value)]).Select(flow => new Quantity<TFlow, TNumber>(flow))];

    /// <summary>What each node must be given from outside to stay at its potential.</summary>
    /// <param name="potentials">The potential of every node.</param>
    /// <returns>The flows into the nodes, 0 at a node left to itself.</returns>
    public Quantity<TFlow, TNumber>[] Supplies(IReadOnlyList<Quantity<TPotential, TNumber>> potentials) =>
        [.. _network.Supplies([.. potentials.Select(potential => potential.Value)]).Select(flow => new Quantity<TFlow, TNumber>(flow))];

    private static Dictionary<int, TNumber> Numbers<TKind>(IReadOnlyDictionary<int, Quantity<TKind, TNumber>> quantities)
        where TKind : IQuantityKind => quantities.ToDictionary(pair => pair.Key, pair => pair.Value.Value);
}
