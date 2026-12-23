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
        var fitness = new double[population.Length];
        var average = 0.0;

        for (var first = 0; first < population.Length; first++)
        {
            for (var second = 0; second < population.Length; second++)
            {
                fitness[first] += payoffs[first][second] * population[second];
            }

            average += population[first] * fitness[first];
        }

        var next = new double[population.Length];
        for (var index = 0; index < population.Length; index++)
        {
            next[index] = population[index] + (deltaTime * population[index] * (fitness[index] - average));
        }

        return next;
    }
}
