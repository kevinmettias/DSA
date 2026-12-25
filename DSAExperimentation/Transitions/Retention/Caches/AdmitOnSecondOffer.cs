namespace DSAExperimentation.Transitions.Retention.Caches;

// An entry offered once is refused and its key remembered; offered again while remembered, it is let in.
// Keys asked for once and never again then cost the cache nothing, and one that comes back costs one more
// load. Only so many keys are remembered, the latest refused, so the memory is bounded whatever the
// requests are, and a key that comes back after more refusals than that starts again.
//
// A struct whose state lives in the ledger it references, as the eviction policies are, so a copy shares
// one history. The default value has no ledger and is not a usable policy.
/// <summary>Lets an entry in when its key is offered a second time.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
public readonly struct AdmitOnSecondOffer<TKey> : IAdmissionPolicy<TKey>
    where TKey : notnull
{
    private readonly Ledger _ledger;

    /// <summary>Creates a policy that has seen no key.</summary>
    /// <param name="remembered">How many refused keys to remember, at least 1.</param>
    public AdmitOnSecondOffer(int remembered)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(remembered, 1);
        _ledger = new(remembered);
    }

    /// <inheritdoc/>
    public bool Admits(TKey key, long weight)
    {
        if (_ledger.Places.Remove(key, out var place))
        {
            _ledger.Refused.Remove(place);
            return true;
        }

        if (_ledger.Refused.Count == _ledger.Remembered)
        {
            _ledger.Places.Remove(_ledger.Refused.First!.Value);
            _ledger.Refused.RemoveFirst();
        }

        _ledger.Places[key] = _ledger.Refused.AddLast(key);

        return false;
    }

    private sealed class Ledger(int remembered)
    {
        public int Remembered { get; } = remembered;

        // The refused keys, the earliest first, and where each stands.
        public LinkedList<TKey> Refused { get; } = new();

        public Dictionary<TKey, LinkedListNode<TKey>> Places { get; } = [];
    }
}
