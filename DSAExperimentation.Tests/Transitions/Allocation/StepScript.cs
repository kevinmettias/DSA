namespace DSAExperimentation.Tests.Transitions.Allocation;

// The seeded choices of an operation-count script (the review of 2026-12-09, its §6E): each step an allocation or,
// about as often, the release of a number or run still held, chosen at random, so released numbers come back and holes
// open and close throughout.
internal sealed class StepScript(int seed)
{
    private const double ReleaseShare = 0.45;

    private readonly Random _random = new(seed);
    private readonly List<(int Start, int Length)> _held = [];

    // The coming step's kind: never a release while nothing is held.
    public StepKind KindOfStep()
    {
        var releases = _held.Count > 0 && _random.NextDouble() < ReleaseShare;

        return releases ? StepKind.Release : StepKind.Allocation;
    }

    public int RequestLength(int longest) => _random.Next(1, longest + 1);

    public void Hold(int start, int length) => _held.Add((start, length));

    // A held number or run, chosen at random and forgotten.
    public (int Start, int Length) TakeHeld()
    {
        var index = _random.Next(_held.Count);
        var taken = _held[index];
        _held[index] = _held[^1];
        _held.RemoveAt(_held.Count - 1);

        return taken;
    }
}
