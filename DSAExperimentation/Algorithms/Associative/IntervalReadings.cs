using DSAExperimentation.DataStructures.Capabilities.Intervals;

namespace DSAExperimentation.Algorithms.Associative;

// The consumer the interval-overlap contract is written for (program S): a calendar's bookings (LC 729, My Calendar
// I), each accepted only when it overlaps no accepted one - written once against IIntervalOverlaps and run unchanged
// over the merged sorted array, the interval search tree, coverage counts in any range-add structure and the
// scanned list. A booking is half-open, [start, end), so it is asked and added as the closed [start, end - 1].
/// <summary>Readings of an interval collection that rely on the interval-overlap contract alone.</summary>
public static class IntervalReadings
{
    /// <summary>Which bookings a calendar accepts, each in turn, refusing any that overlaps an accepted one.</summary>
    /// <typeparam name="TCalendar">The interval collection, which the accepted bookings join.</typeparam>
    /// <param name="calendar">The calendar.</param>
    /// <param name="bookings">The half-open bookings, in order, each start before its end.</param>
    /// <returns>Whether each booking was accepted.</returns>
    public static bool[] AcceptedBookings<TCalendar>(TCalendar calendar, IReadOnlyList<(int Start, int End)> bookings)
        where TCalendar : IIntervalOverlaps<int>
    {
        ArgumentNullException.ThrowIfNull(bookings);
        var accepted = new bool[bookings.Count];

        for (var index = 0; index < accepted.Length; index++)
        {
            var (start, end) = bookings[index];
            var last = end - 1;
            accepted[index] = !calendar.HasOverlap(start, last);

            if (accepted[index])
            {
                calendar.Add(start, last);
            }
        }

        return accepted;
    }
}
