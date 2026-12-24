using DSAExperimentation.Domain.Devices.Clock;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Devices.Clock;

// The old clock puzzles: the angle at a time, and how often the hands meet and stand square.
public sealed partial class AnalogClockTests
{
    private const int MinutesPerHour = 60;
    private const int MinutesInHalfADay = 720;

    [Theory]
    [InlineData(3, 0, 90, 1)]
    [InlineData(12, 0, 0, 1)]
    [InlineData(12, 30, 165, 1)]
    [InlineData(3, 30, 75, 1)]
    [InlineData(3, 15, 15, 2)]
    [InlineData(6, 0, 180, 1)]
    public void Hands_AtATime_StandTheKnownAngleApart(int hour, int minute, int degrees, int over)
    {
        Rational time = (hour * MinutesPerHour) + minute;

        var arc = CircleArcs.SmallerBetween(AnalogClock.HourHand(time), AnalogClock.MinuteHand(time));

        Assert.Equal(new Rational(degrees, over * 360), arc);
    }

    [Fact]
    public void Hands_InHalfADay_MeetElevenTimes()
    {
        // The minute hand gains a whole turn on the hour hand every 720/11 minutes.
        for (var meeting = 0; meeting < 11; meeting++)
        {
            var time = new Rational(meeting * MinutesInHalfADay, 11);
            Assert.Equal(AnalogClock.HourHand(time), AnalogClock.MinuteHand(time));
        }

        var places = Enumerable.Range(0, 11 * MinutesInHalfADay).Select(step => new Rational(step, 11));
        Assert.Equal(11, places.Count(time => AnalogClock.HourHand(time) == AnalogClock.MinuteHand(time)));
    }

    [Fact]
    public void Hands_InHalfADay_StandSquareTwentyTwoTimes()
    {
        // Square times fall at 720/11 * (k/2 + 1/4) minutes, 180/11 times an odd number.
        var places = Enumerable.Range(0, 11 * MinutesInHalfADay).Select(step => new Rational(step, 11));
        var quarter = new Rational(1, 4);

        Assert.Equal(22, places.Count(time => CircleArcs.SmallerBetween(AnalogClock.HourHand(time), AnalogClock.MinuteHand(time)) == quarter));
    }

    [Fact]
    public void Hands_AHalfDayLater_AreWhereTheyWere()
    {
        var time = new Rational(1234, 7);

        Assert.Equal(AnalogClock.HourHand(time), AnalogClock.HourHand(time + MinutesInHalfADay));
        Assert.Equal(AnalogClock.MinuteHand(time), AnalogClock.MinuteHand(time - MinutesPerHour));
    }
}
