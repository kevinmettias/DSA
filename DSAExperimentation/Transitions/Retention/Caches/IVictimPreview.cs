namespace DSAExperimentation.Transitions.Retention.Caches;

// To weigh a newcomer against the entry it would push out, a rule must see that entry before it is given
// up, and leave it where it stands when it wins. Naming a victim forgets it, so looking is a capability of
// its own, which the policies that keep an order have for nothing.
/// <summary>An eviction policy that can show the key it would name next without giving it up.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
public interface IVictimPreview<TKey> : IVictimSequence<TKey>
{
    /// <summary>Whether the policy knows no key.</summary>
    bool IsEmpty { get; }

    /// <summary>The key a call for a victim would name now.</summary>
    /// <exception cref="InvalidOperationException">The policy holds no key to give up.</exception>
    TKey NextVictim { get; }
}
