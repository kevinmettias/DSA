namespace DSAExperimentation.Tests.DataStructures.Capabilities.Windows;

// The bounded configurations' capacity (program S): a script pushes at most thirty keys and the deque holds all of
// them with room to spare, so no push is refused here; BoundedMonotonicWindowTests holds the refusal. The
// configurations themselves are generated from WindowAggregateConfigurations (phase 5).
public static partial class WindowAggregateContracts
{
    private const int ScriptCapacity = 64;
}
