using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Domain.Devices.Clock;

// A clock face is hands turning at fixed rates over one dial of twelve hours: the minute hand goes round
// once an hour and the hour hand once in twelve, so the two are at 1:12 and the face repeats every 720
// minutes. A hand's place is a fraction of a turn clockwise from twelve, kept exact, since the angle
// between hands, the times they meet and the dial's own marks are all twelfths and sixtieths of a turn.
// It is a face and not a source of time: the minute is given to it (ARCHITECTURE 17.6c).
/// <summary>An analog clock's face: where its hands point at a minute of the half day.</summary>
public static class AnalogClock
{
    /// <summary>The hours marked round the dial.</summary>
    public const int HoursOnDial = 12;

    /// <summary>The minutes the minute hand takes to go round.</summary>
    public const int MinutesPerHour = 60;

    /// <summary>The minutes after which the face shows the same again.</summary>
    public const int MinutesOnDial = HoursOnDial * MinutesPerHour;

    /// <summary>Finds where the hour hand points.</summary>
    /// <param name="minute">Minutes since twelve o'clock, whole or not; a later half day shows the same.</param>
    /// <returns>The fraction of a turn clockwise from twelve, from 0 and below 1.</returns>
    public static Rational HourHand(Rational minute) => CircleArcs.PartOfTurn(minute / MinutesOnDial);

    /// <summary>Finds where the minute hand points.</summary>
    /// <param name="minute">Minutes since twelve o'clock, whole or not.</param>
    /// <returns>The fraction of a turn clockwise from twelve, from 0 and below 1.</returns>
    public static Rational MinuteHand(Rational minute) => CircleArcs.PartOfTurn(minute / MinutesPerHour);
}
