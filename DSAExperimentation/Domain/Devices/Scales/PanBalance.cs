using System.Numerics;

namespace DSAExperimentation.Domain.Devices.Scales;

/// <summary>A two-pan balance: it compares what lies in its pans and says no more.</summary>
public static class PanBalance
{
    /// <summary>Weighs one pan against the other.</summary>
    /// <typeparam name="TWeight">The weights' number type.</typeparam>
    /// <param name="left">The weights in the left pan.</param>
    /// <param name="right">The weights in the right pan.</param>
    /// <returns>Which pan is heavier, if either is.</returns>
    public static WeighingOutcome Weigh<TWeight>(ReadOnlySpan<TWeight> left, ReadOnlySpan<TWeight> right)
        where TWeight : INumber<TWeight> => TotalOf(left).CompareTo(TotalOf(right)) switch
        {
            > 0 => WeighingOutcome.LeftHeavier,
            < 0 => WeighingOutcome.RightHeavier,
            _ => WeighingOutcome.Level,
        };

    private static TWeight TotalOf<TWeight>(ReadOnlySpan<TWeight> weights)
        where TWeight : INumber<TWeight>
    {
        var total = TWeight.Zero;

        foreach (var weight in weights)
        {
            total += weight;
        }

        return total;
    }
}
