namespace DSAExperimentation.Transformations.RealFunctions.Roots;

// Oliveira and Takahashi's ITP method (2020). The point where the chord crosses 0 is moved a little towards
// the middle, so that the other end moves too, and then no farther from the middle than keeps one promise: after
// as many steps as bisection needs and one more, the bracket is as narrow as bisection's. No function costs it
// more than that one step, and on a smooth one it converges faster than any line.
/// <summary>The chord's crossing, held near enough to the middle never to fall behind bisection by more than a step.</summary>
public readonly struct InterpolateTruncateProjectStep : IBracketStep
{
    private const double TruncationShare = 0.2;
    private const int SpareSteps = 1;

    /// <inheritdoc/>
    public double Choose(in RootBracket bracket)
    {
        var middle = bracket.Middle;
        var crossing = bracket.Latest - (bracket.LatestValue * ((bracket.Opposite - bracket.Latest) / (bracket.OppositeValue - bracket.LatestValue)));
        var toMiddle = middle - crossing;
        var truncation = TruncationShare / bracket.FirstWidth * bracket.Width * bracket.Width;
        var truncated = truncation <= Math.Abs(toMiddle) ? crossing + Math.CopySign(truncation, toMiddle) : middle;
        var stepsInAll = Math.Ceiling(Math.Log2(bracket.FirstWidth / bracket.Resolution)) + SpareSteps;
        var radius = (bracket.Resolution / 2 * Math.Pow(2, stepsInAll - bracket.Steps)) - (bracket.Width / 2);

        return Math.Abs(truncated - middle) <= radius ? truncated : middle - Math.CopySign(radius, toMiddle);
    }
}
