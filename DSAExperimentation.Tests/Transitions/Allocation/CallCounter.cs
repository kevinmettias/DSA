namespace DSAExperimentation.Tests.Transitions.Allocation;

// The calls a counting test double receives, by operation name, for the operation-count tests (the review of
// 2026-12-09, its §6E): a snapshot before a step, and the calls made since it.
internal sealed class CallCounter
{
    private readonly Dictionary<string, int> _calls = new(StringComparer.Ordinal);

    public void Count(string operation) => _calls[operation] = _calls.GetValueOrDefault(operation) + 1;

    public Dictionary<string, int> Snapshot() => new(_calls, StringComparer.Ordinal);

    // The operations called since the snapshot, each with how often; operations not called are left out.
    public Dictionary<string, int> Since(Dictionary<string, int> snapshot) =>
        _calls.Where(call => call.Value > snapshot.GetValueOrDefault(call.Key))
            .ToDictionary(call => call.Key, call => call.Value - snapshot.GetValueOrDefault(call.Key), StringComparer.Ordinal);
}
