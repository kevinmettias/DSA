namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One step of the deque experiment's script (program S): a push or a pop, at the front or the back.
internal enum DequeOperation
{
    PushFront,
    PushBack,
    PopFront,
    PopBack,
}
