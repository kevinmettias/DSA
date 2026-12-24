using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The kinds of error that a randomized decision makes. Each is what one probabilistic class allows.</summary>
[Flags]
public enum RandomizedError
{
    /// <summary>None of the bounds below is kept.</summary>
    Unbounded = 0,

    /// <summary>A yes-instance is accepted with probability at least 1/2, and a no-instance never: the error of RP.</summary>
    OnlyOnYes = 1,

    /// <summary>A yes-instance is always accepted, and a no-instance with probability at most 1/2: the error of coRP.</summary>
    OnlyOnNo = 2,

    /// <summary>Either answer is right with probability at least 2/3: the error of BPP.</summary>
    AThird = 4,
}

// A randomized algorithm is a deterministic one with a second input, the coins. With so few coins that every way they can
// fall is tried, its probabilities are fractions that are counted, not estimated. The classes also demand polynomial time
// and a bound for infinitely many inputs. What is computed here is the error on the inputs that are given.
/// <summary>A yes-or-no algorithm that tosses a fixed number of coins.</summary>
/// <typeparam name="TInput">The type of the inputs.</typeparam>
public sealed class RandomizedDecider<TInput>
{
    private const int MostCoins = 24;
    private readonly Func<TInput, int, bool> _accepts;

    /// <summary>Creates a decider.</summary>
    /// <param name="coins">The number of coins, at most 24.</param>
    /// <param name="accepts">The answer for an input when the coins fall as the low bits of a number.</param>
    public RandomizedDecider(int coins, Func<TInput, int, bool> accepts)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(coins);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(coins, MostCoins);
        ArgumentNullException.ThrowIfNull(accepts);
        Coins = coins;
        _accepts = accepts;
    }

    /// <summary>The number of coins tossed.</summary>
    public int Coins { get; }

    /// <summary>The probability of accepting an input.</summary>
    /// <param name="input">The input.</param>
    /// <returns>The share of the ways the coins can fall that accept.</returns>
    public Rational AcceptanceProbability(TInput input) =>
        new(Enumerable.Range(0, 1 << Coins).Count(fall => _accepts(input, fall)), BigInteger.One << Coins);

    /// <summary>Says which bounds on the error hold for all of the given inputs.</summary>
    /// <param name="instances">Inputs, each with the right answer.</param>
    /// <returns>The bounds that are kept.</returns>
    public RandomizedError ErrorOn(IEnumerable<(TInput Input, bool Answer)> instances)
    {
        ArgumentNullException.ThrowIfNull(instances);
        var kept = RandomizedError.OnlyOnYes | RandomizedError.OnlyOnNo | RandomizedError.AThird;
        foreach (var (input, answer) in instances)
        {
            var probability = AcceptanceProbability(input);
            var right = answer ? probability : Rational.One - probability;
            kept &= right == Rational.One ? kept
                : (right >= new Rational(1, 2) ? answer ? RandomizedError.OnlyOnYes : RandomizedError.OnlyOnNo : RandomizedError.Unbounded)
                    | (right >= new Rational(2, 3) ? RandomizedError.AThird : RandomizedError.Unbounded);
        }

        return kept;
    }

    // One accepting run is enough for an algorithm that never accepts wrongly, every run must accept for one that never
    // rejects wrongly, and more than half must accept for one that errs both ways.
    /// <summary>Runs the algorithm several times with fresh coins and accepts when enough runs do.</summary>
    /// <param name="times">The number of runs.</param>
    /// <param name="needed">The number of runs that must accept.</param>
    /// <returns>The repeated algorithm, which tosses that many times as many coins.</returns>
    public RandomizedDecider<TInput> Repeated(int times, int needed)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(times);
        var run = (1 << Coins) - 1;
        return new RandomizedDecider<TInput>(Coins * times, (input, fall) =>
            Enumerable.Range(0, times).Count(time => _accepts(input, (fall >> (time * Coins)) & run)) >= needed);
    }

    // When the errors on all inputs add up to less than 1, some fall of the coins errs on none of them. This is Adleman's
    // argument that the coins can be replaced by one fixed text for each length of the input.
    /// <summary>Finds a fall of the coins that gives the right answer on every one of the given inputs.</summary>
    /// <param name="instances">Inputs, each with the right answer.</param>
    /// <returns>The first such fall, or null when there is none.</returns>
    public int? CoinsForAll(IReadOnlyList<(TInput Input, bool Answer)> instances)
    {
        ArgumentNullException.ThrowIfNull(instances);
        return Enumerable.Range(0, 1 << Coins)
            .Where(fall => instances.All(instance => _accepts(instance.Input, fall) == instance.Answer))
            .Select(fall => (int?)fall).FirstOrDefault();
    }
}
