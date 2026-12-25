namespace DSAExperimentation.Transitions.Protocols;

/// <summary>Selective-repeat sender simulation over an acknowledgment oracle.</summary>
public static class SelectiveRepeat
{
    /// <summary>Simulates selective retransmission of only unacknowledged in-window frames.</summary>
    /// <param name="totalFrames">The number of frames to deliver.</param>
    /// <param name="windowSize">The sender window size.</param>
    /// <param name="acknowledged">Whether a frame attempt arrives.</param>
    /// <returns>The number of transmissions attempted.</returns>
    public static int Simulate(int totalFrames, int windowSize, Func<int, int, bool> acknowledged)
    {
        ArgumentNullException.ThrowIfNull(acknowledged);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(totalFrames);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(windowSize);
        var attempts = new int[totalFrames];
        var received = new bool[totalFrames];
        var baseFrame = 0;
        var transmissions = 0;

        while (baseFrame < totalFrames)
        {
            var upper = Math.Min(totalFrames, baseFrame + windowSize);
            for (var frame = baseFrame; frame < upper; frame++)
            {
                if (received[frame])
                {
                    continue;
                }

                attempts[frame]++;
                transmissions++;
                if (acknowledged(frame, attempts[frame]))
                {
                    received[frame] = true;
                }
            }

            while (baseFrame < totalFrames && received[baseFrame])
            {
                baseFrame++;
            }
        }

        return transmissions;
    }
}
