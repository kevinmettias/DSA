using DSAExperimentation.Algorithms.RealFunctions.Roots;

namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

// Someone works while young for the wage w, saves a part and lives on it when old, together with what it earned. Of the
// lifetime utilities u(c) + βu(c'), with u(c) = c^(1-θ)/(1-θ), or log c for θ = 1, the largest is reached where c' = c·(βR)^(1/θ).
// The savings of one generation are the capital that the next one works with, and that capital sets the wage and the return: per
// worker, k makes A·k^α, of which the wage is what the return on the capital leaves.
/// <summary>An economy in which every generation works while young and lives on its savings when old.</summary>
public sealed class OverlappingGenerations
{
    private readonly double _capitalShare;
    private readonly double _discountFactor;
    private readonly double _riskAversion;

    /// <summary>Sets up the economy.</summary>
    /// <param name="capitalShare">The share α of what is made that goes to the capital, between 0 and 1.</param>
    /// <param name="discountFactor">How much the utility of old age counts for the young, above 0.</param>
    /// <param name="riskAversion">The curvature θ of the utility, above 0; 1 stands for the logarithm.</param>
    public OverlappingGenerations(double capitalShare, double discountFactor, double riskAversion = 1)
    {
        if (!(capitalShare is > 0 and < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(capitalShare));
        }

        if (!(discountFactor > 0 && double.IsFinite(discountFactor)))
        {
            throw new ArgumentOutOfRangeException(nameof(discountFactor));
        }

        if (!(riskAversion > 0 && double.IsFinite(riskAversion)))
        {
            throw new ArgumentOutOfRangeException(nameof(riskAversion));
        }

        (_capitalShare, _discountFactor, _riskAversion) = (capitalShare, discountFactor, riskAversion);
    }

    /// <summary>How much a worker makes with one unit of capital, above 0.</summary>
    public double Productivity
    {
        get;
        init => field = value > 0 && double.IsFinite(value) ? value : throw new ArgumentOutOfRangeException(nameof(value));
    } = 1;

    /// <summary>The part of the capital that wears out within a generation, from 0 to 1.</summary>
    public double Depreciation
    {
        get;
        init => field = value is >= 0 and <= 1 ? value : throw new ArgumentOutOfRangeException(nameof(value));
    } = 1;

    /// <summary>How many more workers each generation has than the one before, as a part of it, above -1.</summary>
    public double PopulationGrowth
    {
        get;
        init => field = value > -1 && double.IsFinite(value) ? value : throw new ArgumentOutOfRangeException(nameof(value));
    }

    /// <summary>What a worker makes.</summary>
    /// <param name="capital">The capital per worker.</param>
    /// <returns>The product A·k^α.</returns>
    public double Output(double capital) => Productivity * Math.Pow(capital, _capitalShare);

    /// <summary>What a worker earns.</summary>
    /// <param name="capital">The capital per worker.</param>
    /// <returns>The wage.</returns>
    public double Wage(double capital) => (1 - _capitalShare) * Output(capital);

    /// <summary>What a unit of capital is worth after a generation.</summary>
    /// <param name="capital">The capital per worker, above 0.</param>
    /// <returns>What it earned and what is left of it.</returns>
    public double Return(double capital) => (_capitalShare * Output(capital) / capital) + 1 - Depreciation;

    /// <summary>The part of the wage that the young save.</summary>
    /// <param name="grossReturn">What a unit saved is worth when they are old, above 0.</param>
    /// <returns>The part that gives the largest lifetime utility.</returns>
    public double SavingRate(double grossReturn)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(grossReturn);

        return 1 / (1 + SpentPerUnitSaved(grossReturn));
    }

    /// <summary>The capital per worker of the next generation.</summary>
    /// <param name="capital">The capital per worker of this one, above 0.</param>
    /// <returns>What the young save out of their wage, for each worker of the next generation.</returns>
    public double NextCapital(double capital)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capital);

        return SavedFrom(Wage(capital));
    }

    /// <summary>The capital per worker, generation after generation.</summary>
    /// <param name="first">The capital per worker of the first generation, above 0.</param>
    /// <returns>An endless sequence that starts with it and approaches the steady state.</returns>
    public IEnumerable<double> Capitals(double first)
    {
        for (var capital = first; ; capital = NextCapital(capital))
        {
            yield return capital;
        }
    }

    // Capital k is kept up when (1+n)·k·(1 + spent per unit saved) is the wage (1-α)·A·k^α. Divided by k^α the left side grows
    // from 0 without end, so exactly one k does it. The logarithm is searched, as k can have any size.
    /// <summary>The capital per worker that stays the same from generation to generation.</summary>
    /// <returns>The capital of the steady state, which every path approaches.</returns>
    public double SteadyState()
    {
        const double Widest = 700;

        return Math.Exp(Root(
            logarithm => Math.Log((1 + PopulationGrowth) * (1 + SpentPerUnitSaved(Return(Math.Exp(logarithm))))) + logarithm
                - Math.Log(Wage(1)) - (_capitalShare * logarithm),
            -Widest,
            Widest));
    }

    // What is left to consume when the capital per worker stays the same is k^α·A - (n + δ)·k. It is largest where a unit of
    // capital earns just what the new workers and the wear take.
    /// <summary>The capital per worker with which everyone could consume the most for ever.</summary>
    /// <returns>The capital of the golden rule, endless when nothing wears out and the number of workers does not grow.</returns>
    public double GoldenRule()
    {
        var needed = PopulationGrowth + Depreciation;

        return needed > 0 ? Math.Pow(_capitalShare * Productivity / needed, 1 / (1 - _capitalShare)) : double.PositiveInfinity;
    }

    /// <summary>What a generation can consume, young and old together, for each worker.</summary>
    /// <param name="capital">The capital per worker it starts with.</param>
    /// <param name="next">The capital per worker it leaves.</param>
    /// <returns>What is made and what is left of the capital, less what is passed on.</returns>
    public double Consumption(double capital, double next) =>
        Output(capital) + ((1 - Depreciation) * capital) - ((1 + PopulationGrowth) * next);

    /// <summary>Whether the generations save too much, so that all of them could consume more.</summary>
    /// <returns>True when the steady state holds more capital than the golden rule.</returns>
    public bool IsInefficient() => SteadyState() > GoldenRule();

    // Saved per worker of the next generation, k' has to equal the wage over (1+n)(1 + spent per unit saved), and the return on
    // which that spending depends falls with k'. The product k'·(1 + spent per unit saved) still grows with k', so one k' fits.
    private double SavedFrom(double wage)
    {
        var most = wage / (1 + PopulationGrowth);

        return Root(next => next > 0 ? (next * (1 + SpentPerUnitSaved(Return(next)))) - most : -most, 0, most);
    }

    private double SpentPerUnitSaved(double grossReturn) =>
        Math.Pow(_discountFactor, -1 / _riskAversion) * Math.Pow(grossReturn, 1 - (1 / _riskAversion));

    private static double Root(Func<double, double> function, double from, double to) => BracketedRoot.Find(function, from, to).Value;
}
