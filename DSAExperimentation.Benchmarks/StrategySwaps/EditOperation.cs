namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One step of an editing session (program S): typing at the cursor, deleting before it, or moving it.
internal enum EditOperation
{
    Type,
    Delete,
    Left,
    Right,
}
