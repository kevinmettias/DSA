namespace DSAExperimentation.Relations.Orders.Intervals;

/// <summary>Left-edge channel routing over horizontal intervals.</summary>
public static class ChannelRouting
{
    /// <summary>Assigns each interval a track with the left-edge greedy algorithm.</summary>
    /// <param name="intervals">The horizontal intervals as (start, end) columns.</param>
    /// <returns>The track index of each input interval.</returns>
    public static int[] AssignTracks(IReadOnlyList<(int Start, int End)> intervals)
    {
        ArgumentNullException.ThrowIfNull(intervals);
        var tracks = new int[intervals.Count];
        var trackEnds = new List<int>();
        var order = Enumerable.Range(0, intervals.Count)
            .OrderBy(index => intervals[index].Start)
            .ThenBy(index => intervals[index].End)
            .ToArray();

        foreach (var index in order)
        {
            var (start, end) = intervals[index];
            if (start > end)
            {
                throw new ArgumentException("An interval must start at or before its end.", nameof(intervals));
            }

            var assigned = false;
            for (var track = 0; track < trackEnds.Count; track++)
            {
                if (trackEnds[track] < start)
                {
                    tracks[index] = track;
                    trackEnds[track] = end;
                    assigned = true;
                    break;
                }
            }

            if (!assigned)
            {
                tracks[index] = trackEnds.Count;
                trackEnds.Add(end);
            }
        }

        return tracks;
    }

    /// <summary>The number of tracks used by the left-edge assignment.</summary>
    /// <param name="intervals">The horizontal intervals.</param>
    /// <returns>The track count, zero for no intervals.</returns>
    public static int TrackCount(IReadOnlyList<(int Start, int End)> intervals) =>
        intervals.Count == 0 ? 0 : AssignTracks(intervals).Max() + 1;
}
