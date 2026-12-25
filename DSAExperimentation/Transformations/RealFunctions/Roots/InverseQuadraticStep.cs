namespace DSAExperimentation.Transformations.RealFunctions.Roots;

// Chandrupatla (1997). The parabola through the last three points, read the other way round, says where the
// value is 0, and near a simple root each step multiplies the digits by about 1.8. Brent's method takes the same
// parabola when its last steps have shrunk enough; here it is taken exactly when it is monotonic between the
// two ends, which the two ratios tell, and otherwise the middle is.
/// <summary>The parabola through the last three points where it can be trusted, and the middle elsewhere.</summary>
public readonly struct InverseQuadraticStep : IBracketStep
{
    /// <inheritdoc/>
    public double Choose(in RootBracket bracket)
    {
        var (latest, opposite, replaced) = (bracket.LatestValue, bracket.OppositeValue, bracket.ReplacedValue);
        var place = (bracket.Latest - bracket.Opposite) / (bracket.Replaced - bracket.Opposite);
        var level = (latest - opposite) / (replaced - opposite);

        // At the first step there are two points, both ratios are infinite, and the comparisons are false.
        if (!(level * level < place && (1 - level) * (1 - level) < 1 - place))
        {
            return bracket.Middle;
        }

        var share = (latest / (opposite - latest) * (replaced / (opposite - replaced)))
            + ((bracket.Replaced - bracket.Latest) / (bracket.Opposite - bracket.Latest) * (latest / (replaced - latest)) * (opposite / (replaced - opposite)));

        return bracket.Latest + (share * (bracket.Opposite - bracket.Latest));
    }
}
