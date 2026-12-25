using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Game;

/// <summary>The outcome class of a finite partizan game.</summary>
public enum PartizanOutcome
{
    /// <summary>Left wins moving first or second.</summary>
    LeftWins,

    /// <summary>Right wins moving first or second.</summary>
    RightWins,

    /// <summary>The first player to move wins.</summary>
    NextPlayerWins,

    /// <summary>The first player to move loses.</summary>
    PreviousPlayerWins,
}

/// <summary>A finite partizan game: its Left and Right options.</summary>
/// <param name="leftOptions">The games Left may move to.</param>
/// <param name="rightOptions">The games Right may move to.</param>
public sealed class PartizanGame(IReadOnlyList<PartizanGame> leftOptions, IReadOnlyList<PartizanGame> rightOptions)
{
    /// <summary>The Left options.</summary>
    public IReadOnlyList<PartizanGame> LeftOptions => leftOptions;

    /// <summary>The Right options.</summary>
    public IReadOnlyList<PartizanGame> RightOptions => rightOptions;

    /// <summary>The zero game, with no options.</summary>
    public static PartizanGame Zero { get; } = new([], []);

    /// <summary>The star game {0 | 0}, the first-player win.</summary>
    public static PartizanGame Star { get; } = new([Zero], [Zero]);

    /// <summary>The game 1 = {0 | }, Left wins regardless of who starts.</summary>
    public static PartizanGame One { get; } = new([Zero], []);

    /// <summary>Whether Left wins when it is Left's turn.</summary>
    public bool LeftWinsWhenLeftToMove => LeftOptions.Any(option => option.LeftWinsWhenRightToMove);

    /// <summary>Whether Left wins when it is Right's turn.</summary>
    public bool LeftWinsWhenRightToMove => RightOptions.All(option => option.LeftWinsWhenLeftToMove);

    /// <summary>Classifies the game by normal-play outcome.</summary>
    /// <returns>The outcome class.</returns>
    public PartizanOutcome Outcome()
    {
        var leftFirst = LeftWinsWhenLeftToMove;
        var leftSecond = LeftWinsWhenRightToMove;
        return (leftFirst, leftSecond) switch
        {
            (true, true) => PartizanOutcome.LeftWins,
            (false, false) => PartizanOutcome.RightWins,
            (true, false) => PartizanOutcome.NextPlayerWins,
            _ => PartizanOutcome.PreviousPlayerWins,
        };
    }
}

/// <summary>The core of a finite cooperative game.</summary>
public static class CooperativeGame
{
    /// <summary>Whether an allocation lies in the core of a transferable-utility game.</summary>
    /// <param name="allocation">One payoff per player.</param>
    /// <param name="value">The characteristic function indexed by coalition bit mask.</param>
    /// <param name="tolerance">The numeric slack allowed in core inequalities.</param>
    /// <returns>True when total value is distributed and no coalition improves on its value.</returns>
    public static bool IsInCore(double[] allocation, IReadOnlyList<double> value, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(allocation);
        ArgumentNullException.ThrowIfNull(value);
        var players = allocation.Length;
        if (value.Count != 1 << players || Math.Abs(allocation.Sum() - value[^1]) > tolerance)
        {
            return false;
        }

        for (var coalition = 0; coalition < value.Count - 1; coalition++)
        {
            var coalitionValue = 0.0;
            for (var player = 0; player < players; player++)
            {
                if ((coalition & (1 << player)) != 0)
                {
                    coalitionValue += allocation[player];
                }
            }

            if (coalitionValue < value[coalition] - tolerance)
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>A finite dyadic surreal number numerator / 2^denominatorExponent.</summary>
/// <param name="Numerator">The numerator.</param>
/// <param name="DenominatorExponent">The nonnegative exponent of two in the denominator.</param>
public readonly record struct SurrealNumber(long Numerator, int DenominatorExponent) : IComparable<SurrealNumber>
{
    /// <summary>The zero surreal number.</summary>
    public static SurrealNumber Zero => new(0, 0);

    /// <summary>The surreal number one.</summary>
    public static SurrealNumber One => new(1, 0);

    /// <summary>Builds a normalized dyadic surreal number.</summary>
    /// <param name="numerator">The numerator.</param>
    /// <param name="denominatorExponent">The denominator exponent of two, at least zero.</param>
    /// <returns>The normalized value.</returns>
    public static SurrealNumber Create(long numerator, int denominatorExponent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(denominatorExponent);
        return Normalized(numerator, denominatorExponent);
    }

    /// <summary>Adds two dyadic surreal numbers.</summary>
    /// <param name="left">One summand.</param>
    /// <param name="right">The other summand.</param>
    /// <returns>Their sum.</returns>
    public static SurrealNumber operator +(SurrealNumber left, SurrealNumber right)
    {
        var exponent = Math.Max(left.DenominatorExponent, right.DenominatorExponent);
        return Normalized(left.NumeratorOver(exponent) + right.NumeratorOver(exponent), exponent);
    }

    /// <summary>Negates a dyadic surreal number.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Its negation.</returns>
    public static SurrealNumber operator -(SurrealNumber value) =>
        new(checked(-value.Numerator), value.DenominatorExponent);

    /// <summary>Multiplies two dyadic surreal numbers.</summary>
    /// <param name="left">One factor.</param>
    /// <param name="right">The other factor.</param>
    /// <returns>Their product.</returns>
    public static SurrealNumber operator *(SurrealNumber left, SurrealNumber right) =>
        Normalized(
            (Int128)left.Numerator * right.Numerator,
            checked(left.DenominatorExponent + right.DenominatorExponent));

    /// <inheritdoc/>
    public int CompareTo(SurrealNumber other) =>
        DenominatorExponent <= other.DenominatorExponent
            ? CompareScaled(Numerator, other.DenominatorExponent - DenominatorExponent, other.Numerator)
            : -CompareScaled(other.Numerator, DenominatorExponent - other.DenominatorExponent, Numerator);

    // Compares scaled * 2^shift with plain. Past 64 places a nonzero left side outweighs any long.
    private static int CompareScaled(long scaled, int shift, long plain)
    {
        if (shift <= 64)
        {
            return ((Int128)scaled << shift).CompareTo(plain);
        }

        return scaled == 0 ? 0L.CompareTo(plain) : Math.Sign(scaled);
    }

    // Lowest terms first, then the range check, so a value that fits is never refused.
    private static SurrealNumber Normalized(Int128 numerator, int denominatorExponent)
    {
        if (numerator == 0)
        {
            return Zero;
        }

        while (denominatorExponent > 0 && Int128.IsEvenInteger(numerator))
        {
            numerator /= 2;
            denominatorExponent--;
        }

        return new SurrealNumber(checked((long)numerator), denominatorExponent);
    }

    // This value's numerator over 2^exponent. Past 63 places a nonzero numerator exceeds a long by more
    // than any other summand can take back.
    private Int128 NumeratorOver(int exponent)
    {
        var shift = exponent - DenominatorExponent;

        if (Numerator != 0 && shift > 63)
        {
            throw new OverflowException("The sum has no 64-bit dyadic numerator.");
        }

        return Numerator == 0 ? 0 : (Int128)Numerator << shift;
    }
}

/// <summary>Discounted payoffs in a repeated game.</summary>
public static class RepeatedGame
{
    /// <summary>The finite-horizon discounted payoff sum δ^t u_t.</summary>
    /// <param name="periodPayoffs">The payoff of each period.</param>
    /// <param name="discountFactor">The discount factor in [0, 1).</param>
    /// <returns>The discounted payoff.</returns>
    public static double DiscountedPayoff(IReadOnlyList<double> periodPayoffs, double discountFactor)
    {
        ArgumentNullException.ThrowIfNull(periodPayoffs);
        if (discountFactor < 0.0 || discountFactor >= 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(discountFactor));
        }

        var total = 0.0;
        var weight = 1.0;
        foreach (var payoff in periodPayoffs)
        {
            total += weight * payoff;
            weight *= discountFactor;
        }

        return total;
    }
}

/// <summary>Replicator dynamics for an evolutionary game with a payoff matrix.</summary>
public static class ReplicatorDynamics
{
    /// <summary>Advances the population frequencies by one Euler step of the replicator equation.</summary>
    /// <param name="population">The population frequency vector summing to one.</param>
    /// <param name="payoffs">The symmetric payoff matrix.</param>
    /// <param name="deltaTime">The positive step size.</param>
    /// <returns>The updated population frequencies.</returns>
    public static double[] Step(double[] population, double[][] payoffs, double deltaTime)
    {
        ArgumentNullException.ThrowIfNull(population);
        ArgumentNullException.ThrowIfNull(payoffs);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deltaTime);
        // Each strategy's fitness is its row of payoffs extended by how common each opponent is: one
        // weighted step read backwards over the payoff matrix (WeightedStep, Program Y proof B).
        var fitness = WeightedStep.BackOverEveryPair<PlusTimes<double>, double, JaggedWeights<double>>(
            new(payoffs, population.Length), population);
        var average = 0.0;

        for (var strategy = 0; strategy < population.Length; strategy++)
        {
            average += population[strategy] * fitness[strategy];
        }

        var next = new double[population.Length];
        for (var index = 0; index < population.Length; index++)
        {
            next[index] = population[index] + (deltaTime * population[index] * (fitness[index] - average));
        }

        return next;
    }
}
