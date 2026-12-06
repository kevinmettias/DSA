namespace DSAExperimentation.Algorithms.Sequences.SlidingWindow;

// The window a sweep settled on: its inclusive bounds, or that no window was feasible. An empty result
// carries default bounds the Length getter reads as zero, so a caller can compare lengths without a
// separate found check and still ask Found when "no window" differs from "the empty window".
/// <summary>The feasible window a sliding-window sweep settled on.</summary>
/// <param name="Found">Whether any window was feasible.</param>
/// <param name="Left">The window's 0-based left bound, inclusive.</param>
/// <param name="Right">The window's 0-based right bound, inclusive.</param>
public readonly record struct SlidingWindowResult(bool Found, int Left, int Right)
{
    /// <summary>The window's length in items, zero when no window was feasible.</summary>
    public int Length
    {
        get
        {
            if (!Found)
            {
                return 0;
            }

            return Right - Left + 1;
        }
    }
}
