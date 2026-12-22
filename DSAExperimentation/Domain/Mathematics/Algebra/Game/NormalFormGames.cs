using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Game;

// Finite two-player game engines: Nash equilibrium by support enumeration for two-by-two games,
// the zero-sum maximin/minimax values computed through U21's simplex engine (the minimax theorem is
// the strong-duality equality of the two linear programs), strict Pareto dominance for iterated
// elimination of dominated strategies, and the Shapley value from marginal contributions.
/// <summary>Nash, minimax, dominance and Shapley computations on finite games.</summary>
public static class NormalFormGames
{
    private const double Tolerance = 1e-9;

    /// <summary>Finds a Nash equilibrium of a two-by-two normal-form game by support enumeration.</summary>
    /// <param name="game">A two-by-two game.</param>
    /// <returns>A pure or fully mixed equilibrium.</returns>
    public static NashEquilibrium NashEquilibrium2x2(INormalFormGame game)
    {
        ArgumentNullException.ThrowIfNull(game);

        if (game.RowCount != 2 || game.ColumnCount != 2)
        {
            throw new ArgumentException("The support-enumeration witness handles two-by-two games.", nameof(game));
        }

        for (var row = 0; row < 2; row++)
        {
            for (var column = 0; column < 2; column++)
            {
                var rowBest = game.RowPayoff(row, column) >= game.RowPayoff(1 - row, column) - Tolerance;
                var columnBest = game.ColumnPayoff(row, column) >= game.ColumnPayoff(row, 1 - column) - Tolerance;

                if (rowBest && columnBest)
                {
                    var rowStrategy = new double[2];
                    rowStrategy[row] = 1.0;
                    var columnStrategy = new double[2];
                    columnStrategy[column] = 1.0;
                    return new NashEquilibrium(rowStrategy, columnStrategy);
                }
            }
        }

        var columnDenominator = game.ColumnPayoff(0, 0) - game.ColumnPayoff(1, 0)
            - game.ColumnPayoff(0, 1) + game.ColumnPayoff(1, 1);
        var rowProbability = (game.ColumnPayoff(1, 1) - game.ColumnPayoff(1, 0)) / columnDenominator;

        var rowDenominator = game.RowPayoff(0, 0) - game.RowPayoff(0, 1)
            - game.RowPayoff(1, 0) + game.RowPayoff(1, 1);
        var columnProbability = (game.RowPayoff(1, 1) - game.RowPayoff(0, 1)) / rowDenominator;

        return new NashEquilibrium(
            [rowProbability, 1.0 - rowProbability],
            [columnProbability, 1.0 - columnProbability]);
    }

    /// <summary>Computes the row player's maximin value of a zero-sum game via U21's simplex solver.</summary>
    /// <param name="game">The row payoff matrix of a zero-sum game.</param>
    /// <returns>The maximin value.</returns>
    public static double Maximin(INormalFormGame game)
    {
        ArgumentNullException.ThrowIfNull(game);
        var minimum = double.PositiveInfinity;

        for (var row = 0; row < game.RowCount; row++)
        {
            for (var column = 0; column < game.ColumnCount; column++)
            {
                minimum = Math.Min(minimum, game.RowPayoff(row, column));
            }
        }

        var shift = 1.0 - minimum;
        var constraints = new double[game.ColumnCount + 1][];
        var bounds = new double[game.ColumnCount + 1];
        constraints[0] = new double[game.RowCount + 1];

        for (var row = 0; row < game.RowCount; row++)
        {
            constraints[0][row] = 1.0;
        }

        bounds[0] = 1.0;

        for (var column = 0; column < game.ColumnCount; column++)
        {
            constraints[column + 1] = new double[game.RowCount + 1];

            for (var row = 0; row < game.RowCount; row++)
            {
                constraints[column + 1][row] = -(game.RowPayoff(row, column) + shift);
            }

            constraints[column + 1][game.RowCount] = 1.0;
            bounds[column + 1] = 0.0;
        }

        var objective = new double[game.RowCount + 1];
        objective[game.RowCount] = 1.0;
        var result = SimplexSolver.Maximize(constraints, bounds, objective);
        return result.Objective - shift;
    }

    /// <summary>Computes the column player's minimax value of a zero-sum game.</summary>
    /// <param name="game">The row payoff matrix of a zero-sum game.</param>
    /// <returns>The minimax value.</returns>
    public static double Minimax(INormalFormGame game)
    {
        ArgumentNullException.ThrowIfNull(game);
        var transposed = new NegatedTransposeGame(game);
        return -Maximin(transposed);
    }

    /// <summary>Returns row indices not strictly dominated by another row.</summary>
    /// <param name="game">The game.</param>
    /// <returns>Surviving row indices after one elimination round.</returns>
    public static int[] IteratedRowElimination(INormalFormGame game)
    {
        ArgumentNullException.ThrowIfNull(game);
        var surviving = new List<int>();

        for (var row = 0; row < game.RowCount; row++)
        {
            var dominated = false;

            for (var other = 0; other < game.RowCount && !dominated; other++)
            {
                if (other == row)
                {
                    continue;
                }

                var atLeast = true;
                var better = false;

                for (var column = 0; column < game.ColumnCount; column++)
                {
                    var otherPayoff = game.RowPayoff(other, column);
                    var payoff = game.RowPayoff(row, column);
                    atLeast &= otherPayoff >= payoff - Tolerance;
                    better |= otherPayoff > payoff + Tolerance;
                }

                dominated = atLeast && better;
            }

            if (!dominated)
            {
                surviving.Add(row);
            }
        }

        return [.. surviving];
    }

    /// <summary>Computes the Shapley value of a finite cooperative game.</summary>
    /// <param name="value">Characteristic function indexed by coalition bit mask.</param>
    /// <param name="players">The number of players.</param>
    /// <returns>One Shapley value per player.</returns>
    public static double[] ShapleyValue(IReadOnlyList<double> value, int players)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (players < 0 || value.Count != 1 << players)
        {
            throw new ArgumentException("The characteristic function needs 2^players entries.", nameof(value));
        }

        var factorial = new double[players + 1];
        factorial[0] = 1.0;

        for (var index = 1; index <= players; index++)
        {
            factorial[index] = factorial[index - 1] * index;
        }

        var shapley = new double[players];
        var full = (1 << players) - 1;

        for (var player = 0; player < players; player++)
        {
            var mask = 1 << player;

            for (var coalition = 0; coalition <= full; coalition++)
            {
                if ((coalition & mask) != 0)
                {
                    continue;
                }

                var size = System.Numerics.BitOperations.PopCount((uint)coalition);
                var weight = factorial[size] * factorial[players - size - 1] / factorial[players];
                shapley[player] += weight * (value[coalition | mask] - value[coalition]);
            }
        }

        return shapley;
    }

    private sealed class NegatedTransposeGame(INormalFormGame game) : INormalFormGame
    {
        public int RowCount => game.ColumnCount;

        public int ColumnCount => game.RowCount;

        public double RowPayoff(int row, int column) => -game.RowPayoff(column, row);

        public double ColumnPayoff(int row, int column) => -game.ColumnPayoff(column, row);
    }
}
