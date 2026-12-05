# Adversarial search

## Definition

Value a position of a two-player alternating game as the most the player to move can force. Each
position's value is the mover's, so one recursion serves both players: it takes the best, over the
mover's moves, of the move's gain minus the value the opponent can force from the position it leaves,
and the two players' views are one negation apart. Terminal positions are valued by the rules. The
library's engine is `Negamax` over `Memoizer`; its depth-limited and window-pruned configurations are
`DepthLimitedSearch` and `AlphaBeta`, over the contracts `IAlternatingGame`, `IStaticEvaluation`,
`IMoveOrdering`, `ICutoffRule` and a transposition table.

## Mathematical foundations

Let `v(p)` be the value of position `p` to the player to move, with the game's own value scale as
`TScore`. The game's rules define the terminal values and the moves; the recurrence is
`v(p) = max over moves m of (gain(m) - v(p'))` where `p'` is the position `m` leaves and `v(p')` is the
opponent's value - subtracting it is the negation, since the opponent's gain is the mover's loss. For a
zero-sum game with no gains this is `max(-v(p'))`, the classic negamax. The recurrence is well defined
when the game graph is acyclic: every move strictly decreases the remaining game. When positions recur
- a stone game where one then two stones reaches the position two stones reached - the recurrence is a
memoized computation over a DAG of distinct positions, and a cycle among positions has no well-founded
value at all, which is why a game that can repeat needs retrograde analysis instead.

## Computational model

The objective is to optimize - to find the value, not a trace of the search. The state is the
position and, for the memoized form, the map from position to value. The transition evaluates a
position: a terminal answers its rule's value, otherwise each move's gain less the recursion's value
of the position it leaves, maximized. The evaluation policy is the game's move enumeration, the
move-ordering witness (which changes how much is searched, never the value), the static evaluation at
a depth limit, and the cutoff rule that ends a branch. Termination is a terminal position, a cutoff
or depth limit, or a memoized earlier evaluation.

## Preconditions

The game's position graph must be acyclic for the forward recursion; a cycle among positions
overflows the stack, as `Memoizer`'s law says, and no check catches it. The static evaluation used at
a depth limit must be in the game's value scale and consistent with the terminal values, or the
search mixes incomparable numbers. The move ordering must be a permutation of the game's moves: it
changes the search's cost, never its value. A transposition table's entries must be keyed by
everything the value depends on - a position that differs from another by more than its key is a
wrong entry. The game's rules must be deterministic and alternating: one player to move per position.

## Invariants

Every memoized value equals the recurrence applied to the position: the best over its moves, gains
included, of the negation of the successor's value. The recursion's depth is the longest path the
search takes from the root, which an acyclic game bounds. In the depth-limited form, every leaf of the
search is a terminal position, the depth limit, or a cutoff, and its value is the rules', the static
evaluation's, or a proven bound - a cutoff value is never used as an exact value for its parent, which
is what keeps window pruning exact. The move-ordering invariant is ordering only: the positions
searched may differ between orders, the value never does.

## Derivation

Valuing every position by the rules directly is exponential in the game's remaining moves. Two
observations improve it. First, positions recur along different move orders, so memoizing turns the
recursion from a tree into a DAG walk, valuing each distinct position once - exact when the graph is
acyclic. Second, a game too large to value every position is searched only to a depth, with a static
evaluation standing in for the positions beyond: the value is now an estimate, which is the price of
bounded work. Window pruning is the third observation: at a node the mover's value only needs to
exceed what their opponent has already secured elsewhere to be irrelevant, so a search can stop
exploring the mover's remaining moves once the window closes - and with the best move first, about the
square root of the positions remain. The value is unchanged because a cutoff only fires when the
answer is already decided.

## General implementation

`Negamax.Value` memoizes a `BestReply` recurrence over the game: each position's value is its
terminal value or the maximum of a move's gain less the value of the position it leaves.
`Negamax.ValueToDepth` runs the same recursion to a fixed depth through `DepthLimitedSearch`, which
applies the game's `ICutoffRule` and `IStaticEvaluation` at the limit and never returns a cutoff's
bound as an exact value. `AlphaBeta.Value` adds the search window: the recursion tracks `alpha` and
`beta` and stops a move whose result cannot change the answer, so it looks at roughly the square root
of `ValueToDepth`'s positions while finding the same value; iterative deepening searches each depth in
turn and keeps a `TranspositionTable`, so later passes try the positions' best moves first, and
`MoveNumberOrder` is the witness the caller reduces to enumerating moves in their natural order.

## Specialization axes

Three choices vary. The value's source: terminal rules alone (exact), or a static evaluation beyond a
depth limit (an estimate). The pruning: plain negamax, or the alpha-beta window, with the move
ordering that makes the pruning pay and the transposition table that remembers earlier passes. The
game's shape: an acyclic game the forward recursion values, a finite graph the backward analysis
values in full, or an impartial game whose value is a nimber. What stays fixed is the mover's value,
the negation between turns and the equivalence of every pruning to the unpruned value.

## Failure conditions

A game with a cycle among positions overflows the forward recursion's stack; the memoizer cannot
value a circular dependency, and no error explains it. A static evaluation outside the value scale, or
one that contradicts the terminal values, makes the depth-limited search's answers mix incomparable
numbers. A transposition table keyed by less than the value depends on returns a wrong value for a
position that differs off-key. A cutoff that is allowed to return its bound as an exact value corrupts
the parent's maximum, which is the difference between a correct window and a greedy one. Move ordering
that drops or duplicates moves changes the value, since the ordering's contract is a permutation.

## Deviations

`RetrogradeAnalysis` does not search forward at all: it values every position of a finite game graph
backward from the decided ones, handles cycles, and reports best play's length - the different cost
profile a solvable game wants. `SpragueGrundy` changes the value itself: in an impartial game the
negamax value collapses to a Grundy number, and a sum of games combines by exclusive or rather than
by addition. Minimax and negamax are the same recurrence in different clothes - minimizing the
opponent's score and maximizing the negation of it - and the library states one form. Branch and bound
over an optimization space, rather than a game, is the same window idea without an adversary, and the
library does not state it.

## Complexity

With `B` the branching factor and `D` the depth: plain negamax with memoization is O(P + E) over `P`
distinct positions and `E` moves among them - linear in the game's position graph - and without it
O(B^D). Depth-limited search is O(B^d) for depth `d`, with the static evaluation's cost per leaf.
Alpha-beta with perfect ordering is O(B^(d/2)), a square root of the search; in practice the ordering
is the witness's, and the transposition table removes the duplicate positions. Space is O(P) for the
memo and O(d) for the recursion; the window-pruned form's is the same, since it is the same recursion
with a narrower view.

## Interview derivation

The path from a statement to the concept is four questions. Does the state alternate between players
with opposing objectives, so one value can be the mover's and negated between turns? Is the position
graph acyclic, so a memoized forward recursion terminates? Does the game fit in memory, so every
position can be valued, or must the search be cut at a depth with an estimate beyond it? Can the moves
be ordered well enough that a window prunes the rest? The answers fix the loop: the recurrence, the
memo or depth limit, and the window with its ordering. Say why one recursion serves both players -
every value is the mover's, so the opponent's is negated - and why a cutoff is only safe when it
cannot change the answer; those sentences are the interview's proof sketch, and the library adds only
the struct parameters that compile each game, evaluation and ordering into its own search.
