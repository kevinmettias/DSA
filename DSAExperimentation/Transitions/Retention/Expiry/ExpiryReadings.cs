namespace DSAExperimentation.Transitions.Retention.Expiry;

// The consumer the expiring-set contract is written for (program S), kept beside the mechanisms because the Algorithms
// tier may not read Mechanisms: a script of sets, renewals and counts at nondecreasing times replayed through any
// IExpiringSet (LC 1797, design authentication manager), answering each count - written once and run unchanged over
// the queue of lives, the TTL cache, lives in any ordered set, and the scanned list.
/// <summary>Readings of a timed script that rely on the expiring-set contract alone.</summary>
public static class ExpiryReadings
{
    /// <summary>Each count's answer, the script replayed in order.</summary>
    /// <typeparam name="TSet">The expiring set, empty, which the script runs against.</typeparam>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <param name="set">The set.</param>
    /// <param name="script">The commands, each with its key (ignored by a count) and its time, times nondecreasing.</param>
    /// <returns>The number of keys alive at each count, in the script's order.</returns>
    public static int[] CountsOf<TSet, TKey>(TSet set, IReadOnlyList<(ExpiryCommand Command, TKey Key, int Time)> script)
        where TSet : IExpiringSet<TKey>
        where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(script);
        var counts = new List<int>();

        foreach (var (command, key, time) in script)
        {
            switch (command)
            {
                case ExpiryCommand.Set:
                    set.Set(key, time);
                    break;
                case ExpiryCommand.Renew:
                    set.TryRenew(key, time);
                    break;
                default:
                    counts.Add(set.CountAlive(time));
                    break;
            }
        }

        return [.. counts];
    }
}
