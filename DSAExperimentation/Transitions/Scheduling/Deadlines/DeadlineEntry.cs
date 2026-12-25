namespace DSAExperimentation.Transitions.Scheduling.Deadlines;

// One scheduled item: its deadline, and the sequence number that makes two items with the same
// deadline leave in the order they were scheduled. The sequence is the queue's bookkeeping, not
// something a caller names, so a deadline tie never depends on heap layout.
/// <summary>An item scheduled in a deadline queue, with its deadline and scheduling sequence.</summary>
/// <typeparam name="TItem">The scheduled item's type.</typeparam>
/// <param name="Item">The scheduled item.</param>
/// <param name="Deadline">The moment the item is due, counted in the caller's units.</param>
/// <param name="Sequence">The scheduling order, breaking ties between equal deadlines.</param>
public readonly record struct DeadlineEntry<TItem>(TItem Item, int Deadline, long Sequence);
