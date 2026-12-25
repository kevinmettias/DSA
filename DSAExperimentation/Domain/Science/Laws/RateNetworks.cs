using DSAExperimentation.Transitions.VectorFields;

namespace DSAExperimentation.Domain.Science.Laws;

// Animals that eat one another, a disease that spreads and a drug that passes through the blood are reactions in a well
// stirred tank. Each is a list of what meets and what comes of it, and MassActionField makes the motion out of the list. So
// none of these has a step of its own, and any of the methods that follow a field follows them.
/// <summary>The motions of populations and of substances, each as a list of reactions.</summary>
public static class RateNetworks
{
    // Two that meet become one, just often enough that at the capacity as many are lost as are born.
    /// <summary>A population that grows until it has no more room.</summary>
    /// <param name="growth">How often each one doubles where there is room.</param>
    /// <param name="capacity">How many there is room for.</param>
    /// <returns>The motion of the one number.</returns>
    public static MassActionField LimitedGrowth(double growth, double capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);

        return new(1, [([0], [0, 0], growth), ([0, 0], [0], growth / capacity)]);
    }

    /// <summary>A population of prey and one of the animals that live on it.</summary>
    /// <param name="growth">How often each prey doubles.</param>
    /// <param name="predation">How often one predator catches one prey.</param>
    /// <param name="reproduction">How often a predator doubles, for each prey.</param>
    /// <param name="death">How often a predator dies.</param>
    /// <returns>The motion of the prey and the predators, in that order.</returns>
    public static MassActionField PredatorAndPrey(double growth, double predation, double reproduction, double death) =>
        new(2, [([0], [0, 0], growth), ([0, 1], [1], predation), ([0, 1], [0, 1, 1], reproduction), ([1], [], death)]);

    /// <summary>A disease from which people recover for good.</summary>
    /// <param name="transmission">How often an infected person infects one that is not immune.</param>
    /// <param name="recovery">How often an infected person recovers.</param>
    /// <returns>The motion of the shares of people who can be infected, are infected and have recovered, in that order.</returns>
    public static MassActionField Epidemic(double transmission, double recovery) =>
        new(3, [([0, 1], [1, 1], transmission), ([1], [2], recovery)]);

    /// <summary>A substance that is brought in evenly and leaves the faster the more of it there is.</summary>
    /// <param name="inflow">How much comes in.</param>
    /// <param name="elimination">The share that leaves.</param>
    /// <returns>The motion of the one amount.</returns>
    public static MassActionField Compartment(double inflow, double elimination) =>
        new(1, [([], [0], inflow), ([0], [], elimination)]);
}
