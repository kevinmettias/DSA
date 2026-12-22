using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// State-machine simulation: one of the direct computations recorded beside the core concept families.
internal sealed record StateMachineSimulation : Concept
{
    public override string Title => "State-machine simulation";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.SimulationAndText];

    public static Variation CappedServiceSum { get; } = new()
    {
        Concept = typeof(StateMachineSimulation),
        Title = "Capped service sum",
        Change = "each queue member contributes the smaller of its remaining demand and the target member's limit, accumulated in one pass",
    };

    public static Variation CircularBanQueue { get; } = new()
    {
        Concept = typeof(StateMachineSimulation),
        Title = "Circular ban queue",
        Change = "two party queues rotate through the senate, with the earlier index banning the later opponent and re-entering behind it",
    };

    public static Variation CircularQueueSimulation { get; } = new()
    {
        Concept = typeof(StateMachineSimulation),
        Title = "Circular queue simulation",
        Change = "preferences are held in a queue whose front rotates to the back whenever it disagrees with the current stack demand",
    };

    public static Variation CooldownMapScan { get; } = new()
    {
        Concept = typeof(StateMachineSimulation),
        Title = "Cooldown map scan",
        Change = "each task's next allowed day is stored in a map, and the current day advances past its cooldown before scheduling it",
    };

    public static Variation DequeRevealOrder { get; } = new()
    {
        Concept = typeof(StateMachineSimulation),
        Title = "Deque reveal order",
        Change = "sorted cards are assigned to positions by simulating the reveal-and-move-to-back process on a deque of indices",
    };

    public static Variation DirectionVectorSimulation { get; } = new()
    {
        Concept = typeof(StateMachineSimulation),
        Title = "Direction-vector simulation",
        Change = "instructions move a position along a facing vector that rotates by quarter turns, and the resulting state decides boundedness",
    };

    public static Variation PathNeighborColorChoice { get; } = new()
    {
        Concept = typeof(StateMachineSimulation),
        Title = "Path-neighbour colour choice",
        Change = "gardens on a path graph receive the first colour not used by already-coloured adjacent gardens",
    };

    public static Variation StackScoreReplay { get; } = new()
    {
        Concept = typeof(StateMachineSimulation),
        Title = "Stack score replay",
        Change = "ops are replayed on a stack, combining the top two entries for additions, pushing a doubled top, or popping the top",
    };
}
