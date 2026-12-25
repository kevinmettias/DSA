using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Adjacency;

namespace DSAExperimentation.Transitions.Games;

// Values every position of a finite game graph by retrograde analysis: backward induction from the
// positions its rules decide. A position with a move to a position its opponent loses is a win. A
// position whose every move leads to a position its opponent wins is a loss, found by counting
// down each position's moves not yet known to lead to such a win. Whatever is never decided is a
// draw: neither player can force an end from it, so best play goes round a cycle for ever. Negamax
// and SpragueGrundy recurse forward from one position and overflow the stack on a cycle; this
// visits every position once and works back along every move once, so a cycle costs it nothing.
// IterativeDeepening reaches the same outcomes by running Negamax under a move limit, and is what
// this one's answers are checked against.
//
// Working back needs each position's predecessors, which the game does not give, so its moves are
// reversed first, as any graph's edges are: CompressedPredecessors lays them end to end in one
// array, and ReversedSuccessors keeps a list per position. A caller whose game can say which
// positions lead to one hands those over instead, and nothing is reversed. Positions are then
// worked back from in the order they were decided, which is breadth-first, so each is decided one
// move further from the end than the position that decides it: a win one move beyond its quickest
// losing successor, a loss one beyond its slowest winning one, the last to be decided. That is the
// length of best play SolvedGame reports.
/// <summary>
/// Values every position of a finite game graph as a win, a loss or a draw by retrograde analysis.
/// </summary>
public static class RetrogradeAnalysis
{
    /// <summary>
    /// Values every position of a game as a win, a loss or a draw for the player to move.
    /// </summary>
    /// <param name="game">The game's rules, carrying the problem's input.</param>
    /// <returns>
    /// Every position's outcome, and how many moves best play lasts from it, by the game's
    /// numbering.
    /// </returns>
    public static SolvedGame Solve<TGame, TPosition>(TGame game)
        where TGame : struct, IGameGraph<TPosition>
        => Solve<TGame, TPosition, CompressedPredecessors, OffsetChildren>(
            game,
            CompressedPredecessors.Of<NumberedMoves<TGame, TPosition>, NumberedMoveChildren<TGame, TPosition>>(
                new(game), game.PositionCount));

    /// <summary>
    /// Values every position of a game as a win, a loss or a draw, taking each position's
    /// predecessors from <see cref="ReversedSuccessors{TVertex, TSuccessors, TChildren, TVertices}"/>, a list per position.
    /// </summary>
    /// <param name="game">The game's rules, carrying the problem's input.</param>
    /// <typeparam name="TGame">The game's rules.</typeparam>
    /// <typeparam name="TPosition">A position, with the player to move implied.</typeparam>
    /// <returns>
    /// Every position's outcome, and how many moves best play lasts from it, by the game's
    /// numbering.
    /// </returns>
    public static SolvedGame SolveByPredecessors<TGame, TPosition>(TGame game)
        where TGame : struct, IGameGraph<TPosition>
        => Solve<
            TGame, TPosition,
            ReversedSuccessors<int, NumberedMoves<TGame, TPosition>, NumberedMoveChildren<TGame, TPosition>, DenseRangeVertices>,
            ListChildren<int>>(
            game, new(new NumberedMoves<TGame, TPosition>(game), new DenseRangeVertices(game.PositionCount)));

    /// <summary>
    /// Values every position of a game as a win, a loss or a draw, given which positions lead to each.
    /// </summary>
    /// <param name="game">The game's rules, carrying the problem's input.</param>
    /// <param name="predecessors">
    /// For each position's number, the numbers of the positions with a move to it, one for each such move.
    /// </param>
    /// <typeparam name="TGame">The game's rules.</typeparam>
    /// <typeparam name="TPosition">A position, with the player to move implied.</typeparam>
    /// <typeparam name="TPredecessors">The game's moves, reversed.</typeparam>
    /// <typeparam name="TParents">The predecessors of one position.</typeparam>
    /// <returns>
    /// Every position's outcome, and how many moves best play lasts from it, by the game's
    /// numbering.
    /// </returns>
    public static SolvedGame Solve<TGame, TPosition, TPredecessors, TParents>(TGame game, TPredecessors predecessors)
        where TGame : struct, IGameGraph<TPosition>
        where TPredecessors : struct, IPredecessors<int, TParents>
        where TParents : struct, IChildren<int>
        => new BackwardInduction<TGame, TPosition, TPredecessors, TParents>(game, predecessors).Run();

    // One analysis: the positions decided by the rules, and each decided position worked back from
    // in the order it was decided.
    private sealed class BackwardInduction<TGame, TPosition, TPredecessors, TParents>(TGame game, TPredecessors predecessors)
        where TGame : struct, IGameGraph<TPosition>
        where TPredecessors : struct, IPredecessors<int, TParents>
        where TParents : struct, IChildren<int>
    {
        // For each position, how many of its moves are not yet known to lead to a position the
        // opponent wins; at first, all of them.
        private readonly int[] _undecidedMoves = new int[game.PositionCount];

        private readonly GameOutcome[] _outcomes = new GameOutcome[game.PositionCount];
        private readonly int[] _movesToEnd = new int[game.PositionCount];

        // The decided positions in the order they were decided, which is the order they are worked
        // back from; each position is decided at most once, so one slot per position is enough.
        private readonly int[] _decided = new int[game.PositionCount];

        private int _decidedCount;

        public SolvedGame Run()
        {
            DecideByRules();
            WorkBack();

            return new SolvedGame(_outcomes, _movesToEnd);
        }

        // The positions with no move left take the outcome their rules give. A drawn one settles
        // no predecessor, since a move to it is a way to draw, so it is left as every position
        // starts, and only wins and losses are worked back from.
        private void DecideByRules()
        {
            for (var index = 0; index < _undecidedMoves.Length; index++)
            {
                var position = game.PositionAt(index);
                _undecidedMoves[index] = game.MoveCount(position);

                if (_undecidedMoves[index] > 0)
                {
                    continue;
                }

                var outcome = game.OutcomeWhenOver(position);

                if (outcome != GameOutcome.Draw)
                {
                    Decide(index, outcome, movesToEnd: 0);
                }
            }
        }

        // Each decided position, in the order decided, settles what it can of its predecessors. A
        // position decided on the way joins the end of the order, so the walk goes on until every
        // decided position has been worked back from.
        private void WorkBack()
        {
            for (var cursor = 0; cursor < _decidedCount; cursor++)
            {
                SettlePredecessorsOf(_decided[cursor]);
            }
        }

        // The predecessors a decided position settles take the outcome opposite its own, a loss
        // making them wins and a win making them losses, one move further from the end.
        private void SettlePredecessorsOf(int position)
        {
            var outcome = _outcomes[position];
            var isLoss = outcome == GameOutcome.Loss;
            var settledOutcome = isLoss ? GameOutcome.Win : GameOutcome.Loss;
            var settledMovesToEnd = _movesToEnd[position] + 1;
            var parents = predecessors.Predecessors(position);

            for (var slot = 0; slot < parents.Count; slot++)
            {
                var predecessor = parents.Get(slot);

                if (TrySettle(predecessor, outcome))
                {
                    Decide(predecessor, settledOutcome, settledMovesToEnd);
                }
            }
        }

        // Counts a move from a predecessor still undecided to a position with this outcome, and
        // reports whether that settles the predecessor: a move to a loss always does, and a move to
        // a win does once it is the last of the predecessor's moves left undecided.
        private bool TrySettle(int predecessor, GameOutcome successorOutcome)
        {
            if (_outcomes[predecessor] != GameOutcome.Draw)
            {
                return false;
            }

            if (successorOutcome == GameOutcome.Loss)
            {
                return true;
            }

            _undecidedMoves[predecessor]--;

            return _undecidedMoves[predecessor] == 0;
        }

        // Records a position's outcome and length of best play, and appends it to the order.
        private void Decide(int index, GameOutcome outcome, int movesToEnd)
        {
            _outcomes[index] = outcome;
            _movesToEnd[index] = movesToEnd;
            _decided[_decidedCount++] = index;
        }
    }
}
