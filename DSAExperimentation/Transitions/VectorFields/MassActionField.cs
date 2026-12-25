using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transitions.VectorFields;

// Every reaction is an edge from the things that go in to the things that come out, and things meet in proportion to how
// much there is of each. The flow through an edge is so its rate times the amounts at its tail, and the motion is what the
// signed incidence of the edges makes of the flows.
/// <summary>The motion of amounts that react when they meet.</summary>
public sealed class MassActionField : ITimeVaryingField
{
    private readonly (int[] Reactants, double Rate)[] _reactions;
    private readonly int[,] _changes;

    /// <summary>Describes the motion by its reactions.</summary>
    /// <param name="speciesCount">How many amounts there are.</param>
    /// <param name="reactions">What goes in, what comes out, and how often they react. Something that goes in twice is listed twice.</param>
    public MassActionField(int speciesCount, IReadOnlyList<(int[] Reactants, int[] Products, double Rate)> reactions)
    {
        ArgumentNullException.ThrowIfNull(reactions);
        foreach (var reaction in reactions)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(reaction.Rate, nameof(reactions));
        }

        Dimension = speciesCount;
        _changes = SignedIncidence.Of(speciesCount, [.. reactions.Select(reaction => (reaction.Reactants, reaction.Products))]);
        _reactions = [.. reactions.Select(reaction => (reaction.Reactants, reaction.Rate))];
    }

    /// <inheritdoc/>
    public int Dimension { get; }

    /// <inheritdoc/>
    public void Velocity(double time, ReadOnlySpan<double> state, Span<double> velocity)
    {
        velocity.Clear();
        for (var index = 0; index < _reactions.Length; index++)
        {
            var (reactants, flow) = _reactions[index];
            foreach (var reactant in reactants)
            {
                flow *= state[reactant];
            }

            for (var species = 0; species < velocity.Length; species++)
            {
                velocity[species] += _changes[species, index] * flow;
            }
        }
    }
}
