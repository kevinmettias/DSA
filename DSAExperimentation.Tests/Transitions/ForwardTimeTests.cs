using DSAExperimentation.Transitions;

namespace DSAExperimentation.Tests.Transitions;

// The clock every timed structure moves: it starts before every moment, answers with the moment it left, stands still when
// the same one is named again, and refuses to go back without moving.
public sealed partial class ForwardTimeTests
{
    [Fact]
    public void AdvanceTo_LaterMoments_AnswersWithTheOneBefore()
    {
        var time = new ForwardTime();

        Assert.Equal((int.MinValue, 3, 3), (time.AdvanceTo(3), time.AdvanceTo(3), time.AdvanceTo(8)));
    }

    [Fact]
    public void AdvanceTo_AnEarlierMoment_ThrowsAndStaysWhereItWas()
    {
        var time = new ForwardTime();
        time.AdvanceTo(3);

        Assert.Throws<ArgumentOutOfRangeException>(() => time.AdvanceTo(2));
        Assert.Equal(3, time.AdvanceTo(4));
    }
}
