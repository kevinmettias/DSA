namespace DSAExperimentation.Transitions.Retention.Expiry;

// Shared by the timed mechanisms that refuse a moment earlier than one already named - the expiring sets and the
// deadline queues - each refusing for the identical reason, the same "genuinely shared, not coincidentally identical"
// reasoning CacheConstants records.
internal static class TimedConstants
{
    public const string TimeRunsBackwardsMessage = "Time must not run backwards.";
}
