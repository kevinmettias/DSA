using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.MonteCarlo;

// Chooses a move by playing the game out many times from a tree of the positions tried so far. Alpha-beta
// needs a good estimate of a position the rules do not decide, and Go and Hex have none that is cheap;
// here the estimate is the mean of random playouts, and the tree makes them less random as it grows.
//
// Each round walks down the tree, at every position first trying each move once and after that the move
// whose upper confidence bound is highest: its mean value plus the exploration weight times
// sqrt(ln N / n), where the position was reached N times and the move tried n times (UCB1: Auer,
// Cesa-Bianchi and Fischer, 2002; on trees, Kocsis and Szepesvari, 2006). The first position not in the
// tree yet joins it, a playout from there gives a value, and the value is added to every move on the
// way, turned to its mover's side. A move seldom tried keeps a wide bound, so none is ever dropped for
// good, and as the rounds go on the means tend to the values negamax finds; the tests hold it to them.
//
// The search asks a game for its rules alone (IAlternatingGame), so one engine plays Go, whose
// positions carry their history and so never repeat in a transposition table, Hex, Quarto and
// Pentago. A node holds its position; a game's states are values or immutable, so none is undone.
/// <summary>Chooses a move by Monte Carlo tree search: random playouts from a tree grown toward the better moves.</summary>
public static class MonteCarloTreeSearch
{
    private const string GameOver = "The game is over: there is no move to choose.";

    /// <summary>Chooses a move from a position: the one most playouts went through.</summary>
    /// <typeparam name="TGame">The game's rules.</typeparam>
    /// <typeparam name="TPlayout">How a playout picks its moves.</typeparam>
    /// <typeparam name="TEvaluation">The estimate of a position a playout stops at before the game ends.</typeparam>
    /// <typeparam name="TState">A position.</typeparam>
    /// <typeparam name="TScore">The game's score.</typeparam>
    /// <param name="game">The game's rules.</param>
    /// <param name="playout">How a playout picks its moves.</param>
    /// <param name="evaluation">The estimate of a position a playout stops at before the game ends.</param>
    /// <param name="start">The position to move from, with at least one move.</param>
    /// <param name="budget">How many playouts to make, how long, and how much to explore.</param>
    /// <param name="random">Where the playouts' chance comes from.</param>
    /// <returns>The move, its mean value to the player making it, and how many playouts went through it.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The budget has no playout, or a negative length or weight.</exception>
    /// <exception cref="ArgumentException"><paramref name="start"/> has no move.</exception>
    public static MonteCarloMove BestMove<TGame, TPlayout, TEvaluation, TState, TScore>(
        TGame game, TPlayout playout, TEvaluation evaluation, TState start, MonteCarloBudget budget, Random random)
        where TGame : struct, IAlternatingGame<TState, TScore>
        where TPlayout : struct, IPlayoutPolicy<TState>
        where TEvaluation : struct, IStaticEvaluation<TState, TScore>
        where TScore : INumber<TScore>
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(budget.Playouts, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(budget.PlayoutPlies);
        ArgumentOutOfRangeException.ThrowIfNegative(budget.Exploration);

        if (game.MoveCount(start) == 0)
        {
            throw new ArgumentException(GameOver, nameof(start));
        }

        var tree = new Tree<TGame, TPlayout, TEvaluation, TState, TScore>(game, playout, evaluation, start, budget, random);

        for (var round = 0; round < budget.Playouts; round++)
        {
            tree.PlayOnce();
        }

        return tree.MostPlayed();
    }

    private sealed class Tree<TGame, TPlayout, TEvaluation, TState, TScore>(
        TGame game, TPlayout playout, TEvaluation evaluation, TState start, MonteCarloBudget budget, Random random)
        where TGame : struct, IAlternatingGame<TState, TScore>
        where TPlayout : struct, IPlayoutPolicy<TState>
        where TEvaluation : struct, IStaticEvaluation<TState, TScore>
        where TScore : INumber<TScore>
    {
        private readonly Node _root = new(start, 0, 0, game.MoveCount(start), random);
        private readonly List<Node> _path = [];

        // One round: down the tree to a position it does not hold or that ends the game, a playout from
        // there, and the value added to every move on the way.
        public void PlayOnce()
        {
            _path.Clear();
            var node = _root;
            _path.Add(node);

            while (node.MoveCount > 0 && node.AllTried)
            {
                node = node.MostPromising(budget.Exploration);
                _path.Add(node);
            }

            if (node.MoveCount > 0)
            {
                node = Grow(node);
                _path.Add(node);
            }

            var value = ValueByPlayout(node.State);

            // The value is the side to move's at each node; the move into the node was the other side's.
            for (var depth = _path.Count - 1; depth >= 0; depth--)
            {
                value = _path[depth].Gain - value;
                _path[depth].Add(value);
            }
        }

        public MonteCarloMove MostPlayed()
        {
            var best = _root.Children[0];

            foreach (var child in _root.Children)
            {
                var isBetter = child.Playouts > best.Playouts || (child.Playouts == best.Playouts && child.Mean > best.Mean);
                best = isBetter ? child : best;
            }

            return new(best.Move, best.Mean, best.Playouts);
        }

        private Node Grow(Node node)
        {
            var move = node.NextUntried();
            var state = game.Next(node.State, move);
            var child = new Node(state, move, double.CreateChecked(game.Gain(node.State, move)), game.MoveCount(state), random);
            node.Children.Add(child);

            return child;
        }

        private double ValueByPlayout(TState state)
        {
            var value = 0.0;
            var side = 1.0;

            for (var ply = 0; ; ply++)
            {
                var moveCount = game.MoveCount(state);

                if (moveCount == 0)
                {
                    return value + (side * double.CreateChecked(game.ValueWhenOver(state)));
                }

                if (ply == budget.PlayoutPlies)
                {
                    return value + (side * double.CreateChecked(evaluation.Evaluate(state)));
                }

                var move = playout.Pick(state, moveCount, random);
                value += side * double.CreateChecked(game.Gain(state, move));
                state = game.Next(state, move);
                side = -side;
            }
        }

        // A position in the tree, the move into it and what the playouts through it were worth to the
        // player who made that move. Its own moves are tried in turn from a random one on, so that a
        // search cut short has no favorite among moves it never reached.
        private sealed class Node(TState state, int move, double gain, int moveCount, Random random)
        {
            private readonly int _firstTried = moveCount > 0 ? random.Next(moveCount) : 0;
            private double _total;

            public TState State { get; } = state;

            public int Move { get; } = move;

            public double Gain { get; } = gain;

            public int MoveCount { get; } = moveCount;

            public List<Node> Children { get; } = [];

            public int Playouts { get; private set; }

            public double Mean => _total / Playouts;

            public bool AllTried => Children.Count == MoveCount;

            public int NextUntried() => (_firstTried + Children.Count) % MoveCount;

            public void Add(double value)
            {
                _total += value;
                Playouts++;
            }

            public Node MostPromising(double exploration)
            {
                var spread = Math.Log(Playouts);
                var best = Children[0];
                var bestBound = double.NegativeInfinity;

                foreach (var child in Children)
                {
                    var bound = child.Mean + (exploration * Math.Sqrt(spread / child.Playouts));

                    if (bound > bestBound)
                    {
                        (best, bestBound) = (child, bound);
                    }
                }

                return best;
            }
        }
    }
}
