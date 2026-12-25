namespace DSAExperimentation.Transitions.Protocols;

/// <summary>A Go-Back-N sliding-window sender simulator over an acknowledgment oracle.</summary>
public static class SlidingWindow
{
    /// <summary>Simulates reliable delivery with window-bounded transmissions and retransmissions on loss.</summary>
    /// <param name="totalFrames">The number of frames to deliver.</param>
    /// <param name="windowSize">The sender window size.</param>
    /// <param name="acknowledged">Whether a frame arrives on its first transmission.</param>
    /// <returns>The number of transmissions attempted.</returns>
    public static int Simulate(int totalFrames, int windowSize, Func<int, int, bool> acknowledged)
    {
        ArgumentNullException.ThrowIfNull(acknowledged);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(totalFrames);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(windowSize);
        var attempts = new int[totalFrames];
        var baseFrame = 0;
        var nextFrame = 0;
        var transmissions = 0;

        while (baseFrame < totalFrames)
        {
            while (nextFrame < totalFrames && nextFrame < baseFrame + windowSize)
            {
                attempts[nextFrame]++;
                transmissions++;
                nextFrame++;
            }

            if (acknowledged(baseFrame, attempts[baseFrame]))
            {
                baseFrame++;
            }
            else
            {
                nextFrame = baseFrame;
            }
        }

        return transmissions;
    }
}
