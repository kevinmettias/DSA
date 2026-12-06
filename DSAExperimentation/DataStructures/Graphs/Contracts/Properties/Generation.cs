namespace DSAExperimentation.DataStructures.Graphs.Contracts.Properties;

// The shared generation counter behind the stamped property maps: a slot is current while it holds
// Current. Advancing moves Current on; at int.MaxValue it wipes the stamps once and restarts at 1, so a
// stamp from an earlier generation can never be mistaken for the current one. Stamp 0 is never current,
// which is what a freshly allocated stamp array holds.
internal sealed class Generation
{
    private const int First = 1;

    public int Current { get; private set; } = First;

    public void Advance(int[] stamps)
    {
        if (Current == int.MaxValue)
        {
            Array.Clear(stamps);
            Current = First;
            return;
        }

        Current++;
    }
}
