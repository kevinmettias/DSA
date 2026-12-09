namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The two amounts of work the meld experiment measures (program S): the tournament alone - every run pushed and every
// queue melded into one - and the tournament followed by draining that queue, so meld's cost can be read apart from
// pop's.
/// <summary>How far a meld workload runs.</summary>
public enum MeldWork
{
    /// <summary>Every run pushed into a queue of its own and the queues melded into one.</summary>
    Melded,

    /// <summary>The melded queue drained, every element released in order.</summary>
    Merged,
}
