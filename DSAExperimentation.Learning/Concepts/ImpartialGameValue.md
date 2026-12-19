# Impartial game value

## Definition

Value a position of an impartial game - one where both players have the same moves, so the only
difference is whose turn it is - by a Grundy number: the minimum excludant of the numbers of the
positions its moves reach. The player to move wins under normal play exactly when the number is not
zero. When independent games are played side by side, the number of the sum is the exclusive or of
the parts', so a position's number is its whole value. The library's engine is `SpragueGrundy` over
`Memoizer`, with the mex computed through the domain's `MinimumExcludant`.

## Mathematical foundations

The minimum excludant of a set of natural numbers is the least natural number not in it; mex is its
classical notation. The Grundy number `g(p)` of a position satisfies `g(p) = mex{g(p') : p -> p'}` for
the positions its moves reach - so a terminal position has number 0, and every number less than
`g(p)` is reachable in one move while `g(p)` itself is not. Two theorems make it a value: a position
is a win for the mover under normal play exactly when `g(p)` is not zero, and the number of a sum of
independent games is the exclusive or of the parts' numbers. The first is immediate from the mex
recurrence - zero means every move reaches a nonzero number, nonzero means a move reaches zero - and
the second is the Sprague-Grundy theorem: the nim-sum's zero set is exactly the losing positions of
the combined play.

## Computational model

The objective is to find - the number, which tells who wins and how independent games combine. The
state is the position and the memo map from position to number. The transition computes a position's
number: gather its moves' numbers, and take the mex. The evaluation policy is `MinimumExcludant`,
which marks the used numbers and scans for the least unmarked; the library gathers small option sets
on the stack. Termination is a terminal position (mex of the empty set is zero) or a memoized earlier
number. A position's number is found once, so a position reached by two move orders costs nothing the
second time.

## Preconditions

The game's rules must be impartial - the same moves from the mover's and the opponent's point of
view - and under normal play, where the last mover wins; misère play has its own theory and is not
this number. The position graph must be acyclic for the forward recursion: a cycle among positions
overflows the stack, as `Memoizer`'s law says, and the number of a cyclic impartial game needs the
backward analysis instead. The move enumeration must be complete, since the mex is defined by every
option's number. The number's range must fit the integer type it is stored in; for a game with
positions of bounded out-degree this is automatic.

## Invariants

Every stored number is the mex of its moves' numbers, so a position's options' numbers are known
when it is computed. A position with number zero has no move to a zero position; a position with a
nonzero number has a move to a zero one. The memo's key is the position, so all its value-relevant
state is in the key. The numbers of independent games combine by exclusive or, so a position's number
is a complete invariant of its value under normal play and of its value in any sum with independent
games.

## Derivation

Who wins from a position can be decided recursively: the mover wins when some move reaches a position
the opponent loses. That is a predicate, not a number, and it does not compose across separate games.
Refine it: consider the positions whose moves reach the set of known losing positions; the mover wins
from any position that can reach a loss, so the losing positions are exactly those whose every move
reaches a winning one. Assigning each position the least number not among its moves' numbers yields
both the win predicate (zero or not) and the composition rule: the nim-sum of independent parts is
zero exactly when every part is zero, so the xor of the numbers decides the sum. The mex is what makes
the numbers of all small values reachable and the position's own value not.

## General implementation

`SpragueGrundy.Number` memoizes an `ExcludedOptions` recurrence over the game: each position's number
is the mex of its moves' numbers. The mex itself is the domain's `MinimumExcludant`, which marks the
used values and scans for the least unused; for positions with few options the numbers are gathered on
the stack, so the common case allocates nothing. The game is a struct type parameter, so each game's
moves and terminal rule compile into its own search, and the memo is the same `Memoizer` the negamax
search uses.

## Specialization axes

The game's own rules are the variation - the moves and the terminal positions - and so is what the
caller asks of the number: a win/lose verdict (zero or not), the sum of several games' numbers
(exclusive or), or a move that reaches the zero position. The library states one engine for all of
them. What stays fixed is the mex recurrence, the memo and the impartial, normal-play setting; a
partizan game or misère play is outside the contract and needs a different value.

## Failure conditions

A game that can return to the same position overflows the forward recursion - the memo cannot value a
circular dependency - and needs the backward analysis. A partizan game valued by this mex is
meaningless: the opponent's moves are not the mover's, so the number does not describe either side's
options. Misère play changes the terminal rule and with it the values; applying the normal-play zero
test there is silently wrong. Omitting a move from the enumeration makes the mex too small, which
turns a winning position into a losing one without an error.

## Deviations

`Negamax` and `AlphaBeta` search partizan games where the players' moves differ; the negamax value of
an impartial game under normal play collapses to the sign of this number, and the Grundy number is
strictly more information. `RetrogradeAnalysis` values a finite impartial game graph too, but as an
outcome per position rather than a number, and without the composition rule that a sum of games needs.
A nim game is the arithmetic model: each heap's size is its Grundy number, and the xor decides the
whole game - the base case the theorem generalizes to any impartial game.

## Complexity

With `P` distinct positions and `O` options per position: each position's number is computed once
over its options - gathering them is O(O), the mex is O(O) with a marking array - so the whole
computation is O(P · O) time and O(P) space for the memo. The mex's marking array is bounded by the
largest number, O(O). A sum of `k` independent games adds `k` numbers by exclusive or in O(k); the
recursion's depth is the game's longest play.

## Interview derivation

The path from a statement to the concept is four questions. Are both players' options the same, so the
game is impartial? Is it normal play, where the mover with no move loses? Can positions repeat, so
the memoized forward recursion would cycle? Is the question who wins, or how several independent games
combine? Impartial and normal against a finite acyclic graph fix the Grundy number: mex the moves'
numbers, value each position once, and test zero. Say the two theorems - nonzero means a move to zero,
and the xor composes independent games - because those are the whole value, and the library adds only
the memoized mex and the struct parameter that compiles each game into its own search.

## Specialization: Adversarial search to Impartial game value

### The guarantee added

Both players share the same moves from every position and play is normal - the mover with no move
loses. Under that restriction a position's value is a Grundy number, the minimum excludant of its
options' numbers: it is zero exactly when the mover loses, and the exclusive or of independent
games' numbers is the value of their sum.

### The state and operations removed

The partizan distinction between the mover's and opponent's moves and the score-maximizing negation
of negamax and alpha-beta leave, together with alpha-beta's window, move ordering, cutoff rule and
transposition replacement. The value is a nimber computed by a memoized mex recurrence over each
position's option numbers, not a score propagated by minimax.

### The proof obligation

The game's rules must be impartial - the same moves from either player's viewpoint - and under
normal play; the position graph must be acyclic for the forward recursion; move enumeration must be
complete; and the Grundy number must fit the integer type storing it. The engine checks none of
these; a cyclic finite impartial graph needs `RetrogradeAnalysis` instead.

### What fails when the guarantee is false

A game whose play can return to a position overflows the forward recursion, because the memo cannot
value a circular dependency. A partizan game valued by mex is meaningless - the opponent's moves
are not the mover's - and misère play changes the terminal rule so the normal-play zero test is
silently wrong. Omitting a move makes the mex too small, turning a winning position into a losing
one without an error.

### The complexity changed

With P distinct positions and O options per position, computing the Grundy numbers costs O(P · O)
time - the mex is O(O) with its marking array - and O(P) space for the memo; the recursion's depth
is the game's longest play. A sum of k independent games costs O(k) exclusive-or operations, where
a forward search of the combined game would multiply the position spaces. Exhaustive negamax may
traverse exponentially many lines of play; with its memo it visits each position once, as this does.

### The specialization mechanism

A capability added - impartial normal-play rules - and an algorithm replaced: minimax's score and
negation on partizan moves become the mex recurrence over option numbers through `Memoizer`.

### How each property is realized

At run time for the memoized mex, the option gathering and the marking-array scan; by a static
policy for the game type, whose moves compile into its own `SpragueGrundy` instantiation. The
impartiality, normal-play and acyclicity conditions are the caller's preconditions, never checked,
and the exclusive-or composition of independent games is the caller's operation on the numbers.

### The abstractions eliminated

The partizan two-player move distinction, the score value and its max-and-negate propagation, the
alpha-beta window, move ordering, cutoff rule and transposition-table replacement; what remains is
the game's option enumeration and the mex recurrence.

### The replaced contract

Adversarial search's value of the most the mover can force from one game: for an impartial game
under normal play on an acyclic graph, the Grundy number's nonzero test answers the same win/loss
outcome, and its exclusive or also answers the value of a sum of independent games, which the
general score value does not state.

### The dimensions bound and left open

Bound: the game to impartial normal play, the value to a Grundy number, and the recursion to a
memoized mex over an acyclic move relation. Left open: the game's position type and move
enumeration, its identity, the integer type and what the caller asks of the number - a verdict, a
sum or a winning move. Eliminated: partizan move sets, score minimax and alpha-beta pruning.

### The resource change

O(P) memo entries and a mex marking array bounded by the largest number, O(O) per position, with
the small-option case gathered on the stack so the common case allocates nothing; no alpha-beta
transposition table, depth limit or static evaluation state. A sum adds only O(k) exclusive ors.
