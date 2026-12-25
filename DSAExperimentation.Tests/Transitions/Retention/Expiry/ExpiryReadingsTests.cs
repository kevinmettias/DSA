using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// LC 1797's first example: tokens live five units, a renewal of a lapsed token does nothing, and each count answers
// the tokens alive at its time.
public sealed partial class ExpiryReadingsTests
{
    [Fact]
    public void CountsOf_TheAuthenticationExample_AnswersEachCount() =>
        Assert.Equal([1, 0], ExpiryReadings.CountsOf<ExpiringSet<string>, string>(new ExpiringSet<string>(5),
        [
            (ExpiryCommand.Renew, "aaa", 1),
            (ExpiryCommand.Set, "aaa", 2),
            (ExpiryCommand.Count, "", 6),
            (ExpiryCommand.Set, "bbb", 7),
            (ExpiryCommand.Renew, "aaa", 8),
            (ExpiryCommand.Renew, "bbb", 10),
            (ExpiryCommand.Count, "", 15),
        ]));
}
