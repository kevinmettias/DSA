using DSAExperimentation.Algorithms.FixedPoints;
using DSAExperimentation.Domain.Mathematics.Algebra.Lattices;

namespace DSAExperimentation.Domain.Mathematics.Economics;

// The finite exchange economy's price lattice: integer price levels 0..8 for good x normalized
// against good y at 1, ordered by Meet=min and Join=max. The two Cobb-Douglas agents (α=β=1) have
// decreasing excess demand Z(p) = 1/2 + 2/p - 1 = 2/p - 1/2 at endowments (1,0) and (0,4), so the
// price-adjustment step F(p) = p + sign(Z(p)) is monotone; U9's ascending Kleene chain from Bottom=0
// reaches the least fixed point p=4, where both markets clear.
/// <summary>The complete lattice of integer price levels 0 through 8.</summary>
public readonly struct PriceLevelLattice : ICompleteLattice<int>
{
    /// <inheritdoc/>
    public static int Top => 8;

    /// <inheritdoc/>
    public static int Bottom => 0;

    /// <inheritdoc/>
    public static int Meet(int left, int right) => Math.Min(left, right);

    /// <inheritdoc/>
    public static int Join(int left, int right) => Math.Max(left, right);
}

/// <summary>The monotone price-adjustment map for the two-agent Cobb-Douglas exchange economy.</summary>
public readonly struct WalrasianPriceMap : IMonotoneMap<int>
{
    private const double Tolerance = 1e-9;

    /// <summary>The total endowment of good x.</summary>
    public static double TotalX => 1.0;

    /// <summary>The total endowment of good y.</summary>
    public static double TotalY => 4.0;

    /// <summary>Computes excess demand for good x at price level p (good y price 1).</summary>
    /// <param name="priceLevel">The price of good x.</param>
    /// <returns>Total demand minus total endowment of good x.</returns>
    public static double ExcessDemand(double priceLevel) =>
        0.5 * TotalX + (0.5 * TotalY / priceLevel) - TotalX;

    /// <inheritdoc/>
    public static int Apply(int value)
    {
        var excess = ExcessDemand(value);

        if (excess > Tolerance)
        {
            return Math.Min(PriceLevelLattice.Top, value + 1);
        }

        if (excess < -Tolerance)
        {
            return Math.Max(PriceLevelLattice.Bottom, value - 1);
        }

        return value;
    }
}

/// <summary>A Walrasian price and market-clearing allocation for the finite exchange economy.</summary>
/// <param name="PriceLevel">The equilibrium integer price of good x.</param>
/// <param name="FirstAgentX">Agent one's good-x consumption.</param>
/// <param name="SecondAgentX">Agent two's good-x consumption.</param>
/// <param name="FirstAgentY">Agent one's good-y consumption.</param>
/// <param name="SecondAgentY">Agent two's good-y consumption.</param>
public sealed record WalrasianAllocation(
    int PriceLevel,
    double FirstAgentX,
    double SecondAgentX,
    double FirstAgentY,
    double SecondAgentY);

/// <summary>Finds the Walrasian equilibrium as a U9 least fixed point.</summary>
public static class WalrasianEquilibrium
{
    /// <summary>Computes the equilibrium price by ascending fixed-point iteration and derives demands.</summary>
    /// <returns>The equilibrium price and both agents' demands.</returns>
    public static WalrasianAllocation Compute()
    {
        var price = AscendingFixedPoint<int, WalrasianPriceMap, PriceLevelLattice>.Fix(default);
        var firstIncome = price * 1.0;
        var secondIncome = price * 0.0 + 4.0;
        var firstX = 0.5 * firstIncome / price;
        var secondX = 0.5 * secondIncome / price;
        var firstY = 0.5 * firstIncome;
        var secondY = 0.5 * secondIncome;
        return new WalrasianAllocation(price, firstX, secondX, firstY, secondY);
    }
}
