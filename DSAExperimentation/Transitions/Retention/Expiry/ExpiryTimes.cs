namespace DSAExperimentation.Transitions.Retention.Expiry;

// The moment a life that starts now ends, one rule for every expiring-set arm (the audit after the 2026-12-09 review):
// the sum is taken in long and saturates at int.MaxValue, so a life that would end past the int's range ends at its
// last moment instead of wrapping to a negative time and ending at once. Three arms had added in int and two had
// saturated, so the arms disagreed about a key set near the end of the range.
internal static class ExpiryTimes
{
    // The end of a life of the given length that starts now, saturating at int.MaxValue.
    internal static int After(int now, int timeToLive) => (int)Math.Min((long)now + timeToLive, int.MaxValue);
}
