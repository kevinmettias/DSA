using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Relations.Constraints.Linear;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Transitions.Games.NormalForm;

// Finite two-player game engines: the Nash equilibria of any two payoff matrices by enumerating corners,
// the zero-sum maximin/minimax values computed through U21's simplex engine (the minimax theorem is
// the strong-duality equality of the two linear programs), iterated elimination of pure strategies that
// another pure strategy strictly dominates, and the Shapley value from marginal contributions.
/// <summary>Nash, minimax, dominance and Shapley computations on finite games.</summary>
public static class NormalFormGames
{
    private const double Tolerance = 1e-9;

    // Payoffs can be moved and scaled until all are positive without changing any best reply. The strategies of a player,
    // each divided by the most the opponent can win against it, then fill a polytope: no coordinate is negative, and no
    // reply wins more than 1. A pair of its points is an equilibrium when every pure strategy is either left out or wins
    // that 1, a best reply. This only depends on which bounds are tight, so every equilibrium is a mixture of those at the
    // corners, and with rational payoffs the corners are rational. There are about C(m + n, m) corners to try.
    /// <summary>Finds the Nash equilibria that no mixture of others gives, exactly.</summary>
    /// <param name="game">A game with at least one strategy for each player.</param>
    /// <returns>All of them, at least one; a game with ties can have segments of further equilibria between them.</returns>
    public static IReadOnlyList<NashEquilibrium> ExtremeEquilibria(INormalFormGame game)
    {
        ArgumentNullException.ThrowIfNull(game);

        if (game.RowCount == 0 || game.ColumnCount == 0)
        {
            throw new ArgumentException("Both players need a strategy.", nameof(game));
        }

        var ofRows = PositiveMultiples(game.RowCount, game.ColumnCount, game.RowPayoff);
        var ofColumns = PositiveMultiples(game.ColumnCount, game.RowCount, (column, row) => game.ColumnPayoff(row, column));
        var rowCorners = Corners(ofColumns, game.RowCount);
        var columnCorners = Corners(ofRows, game.ColumnCount);

        return
        [
            .. from row in rowCorners
               from column in columnCorners
               where row.IsLeftOut.Zip(column.IsBestReply, (left, best) => left || best).All(settled => settled)
                   && column.IsLeftOut.Zip(row.IsBestReply, (left, best) => left || best).All(settled => settled)
               select new NashEquilibrium(Normalized(row.Point), Normalized(column.Point)),
        ];
    }

    // The payoffs of one player, a row for each of its strategies, as whole numbers of at least 1 in the same order.
    private static Rational[][] PositiveMultiples(int own, int opposing, Func<int, int, double> payoff)
    {
        var multiples = CommonIntegerMultiple.Of(
            [.. from strategy in Enumerable.Range(0, own) from reply in Enumerable.Range(0, opposing) select payoff(strategy, reply)]);
        var least = multiples.Min();
        return [.. multiples.Select(value => new Rational(value - least + 1, 1)).Chunk(opposing)];
    }

    // The corners but 0 of the points z ≥ 0 with row·z ≤ 1 for each row, with the coordinates that are 0 and the rows that
    // are 1 there. A corner lies on as many independent bounds as it has coordinates, so all choices of that many are tried.
    private static List<(Rational[] Point, bool[] IsLeftOut, bool[] IsBestReply)> Corners(Rational[][] rows, int size)
    {
        Rational[][] bounds =
        [
            .. Enumerable.Range(0, size).Select(axis =>
                Enumerable.Range(0, size).Select(other => other == axis ? Rational.One : Rational.Identity).ToArray()),
            .. rows,
        ];
        var corners = new Dictionary<string, (Rational[] Point, bool[] IsLeftOut, bool[] IsBestReply)>();

        foreach (var tight in Choices(bounds.Length, size))
        {
            Rational[] right = [.. tight.Select(bound => bound < size ? Rational.Identity : Rational.One)];
            Rational[][] equations = [.. tight.Select(bound => bounds[bound])];

            if (FieldElimination<Rational, Rational>.Rank(equations) < size)
            {
                continue;
            }

            var point = FieldElimination<Rational, Rational>.Solve(equations, right, size)!;
            Rational[] wins = [.. rows.Select(row => row.Zip(point, (payoff, weight) => payoff * weight).Aggregate((sum, term) => sum + term))];

            if (point.All(weight => weight.Sign >= 0) && point.Any(weight => weight.Sign > 0) && wins.All(win => win <= Rational.One))
            {
                corners[string.Join(' ', point)] =
                    (point, [.. point.Select(weight => weight.Sign == 0)], [.. wins.Select(win => win == Rational.One)]);
            }
        }

        return [.. corners.Values];
    }

    private static IEnumerable<int[]> Choices(int count, int size, int from = 0) =>
        size == 0
            ? [[]]
            : Enumerable.Range(from, Math.Max(0, count - from - size + 1))
                .SelectMany(first => Choices(count, size - 1, first + 1), (first, rest) => (int[])[first, .. rest]);

    private static Rational[] Normalized(Rational[] weights)
    {
        var total = weights.Aggregate((sum, weight) => sum + weight);
        return [.. weights.Select(weight => weight / total)];
    }

    /// <summary>Computes the row player's maximin value of a zero-sum game via U21's simplex solver.</summary>
    /// <param name="game">The row payoff matrix of a zero-sum game.</param>
    /// <returns>The maximin value.</returns>
    public static double Maximin(INormalFormGame game) => Safest(game).Value;

    /// <summary>The mixed strategy with which the row player of a zero-sum game wins at least the maximin value.</summary>
    /// <param name="game">The row payoff matrix of a zero-sum game.</param>
    /// <returns>The probability of each row.</returns>
    public static double[] MaximinStrategy(INormalFormGame game) => Safest(game).Strategy;

    /// <summary>The mixed strategy with which the column player of a zero-sum game loses at most the minimax value.</summary>
    /// <param name="game">The row payoff matrix of a zero-sum game.</param>
    /// <returns>The probability of each column.</returns>
    public static double[] MinimaxStrategy(INormalFormGame game)
    {
        ArgumentNullException.ThrowIfNull(game);
        return Safest(new NegatedTransposeGame(game)).Strategy;
    }

    private static (double Value, double[] Strategy) Safest(INormalFormGame game)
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
        return (result.Objective - shift, result.Primal[..game.RowCount]);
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

    /// <summary>
    /// Finds the rows that survive iterated elimination of strictly dominated pure strategies, in which both
    /// players drop theirs round after round until none is left to drop.
    /// </summary>
    /// <param name="game">The game.</param>
    /// <returns>The surviving row indices in ascending order; the order of elimination does not affect them.</returns>
    public static int[] IteratedRowElimination(INormalFormGame game)
    {
        ArgumentNullException.ThrowIfNull(game);
        var rows = Enumerable.Range(0, game.RowCount).ToList();
        var columns = Enumerable.Range(0, game.ColumnCount).ToList();

        while (RemoveDominated(rows, columns, game.RowPayoff)
            || RemoveDominated(columns, rows, (column, row) => game.ColumnPayoff(row, column)))
        {
        }

        return [.. rows];
    }

    private static bool RemoveDominated(List<int> own, List<int> opposing, Func<int, int, double> payoff) =>
        own.RemoveAll(strategy => own.Any(other => opposing.All(
            reply => payoff(other, reply) > payoff(strategy, reply) + Tolerance))) > 0;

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
