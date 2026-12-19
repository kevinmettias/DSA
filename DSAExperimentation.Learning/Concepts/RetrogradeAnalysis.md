# Retrograde analysis

## Definition

Value every position of a finite game graph by backward induction from the positions its rules decide.
A position with a move to one the opponent loses is a win; a position whose every move leads to one
the opponent wins is a loss; whatever remains after the saturation is a draw. The library's engine is
`RetrogradeAnalysis`, over the `IGameGraph` rules, returning every position's `GameOutcome` and the
length of best play from it in a `SolvedGame`.

## Mathematical foundations

On a finite graph every play either ends at a decided position or cycles forever, and the value of a
position is the outcome of best play from it: a win if the mover can move to a loss for the opponent,
a loss if every move gives the opponent a win, a draw otherwise - neither player can force an end, so
best play repeats forever. The classification is the least fixed point of these rules starting from
the decided positions, computed by saturation; it exists because the graph is finite, and a cycle
contributes a draw only when no member of it is ever decided. The breadth-first order of the
saturation also yields best play's length: a win is decided one move beyond the quickest losing
successor and a loss one move beyond the slowest winning one, so the last position decided along a
line is where best play ends.

## Computational model

The objective is to find - every position's outcome, exactly, not an estimate. The state is each
position's remaining move count (the moves not yet known to lead to a win for the opponent), its
outcome when decided, and its best-play length. The transitions go backward along the game's moves:
when a successor is decided a loss, its predecessor is immediately a win; when a successor is decided
a win, the predecessor's remaining count drops, and reaching zero makes it a loss. The evaluation
policy is the game's rules for terminal positions and the backward propagation for the rest.
Termination is saturation: no remaining count reaches zero and no predecessor is freshly won, and
every undecided position is a draw.

## Preconditions

The game's position graph must be finite and every position must be reachable from the game's
enumerated positions, or a position outside the enumeration is silently absent from the table. The
game's moves must be given from each position, and the analysis lays their reverse out itself, since
the game states no predecessor relation. The rules must decide their terminal positions - a graph with
no terminal position is entirely draws only if every play indeed cycles, which the saturation then
reports, but a mistake in the terminal rule makes the whole table wrong with no error. The position
identity is the game's, so two positions the game considers equal are the same node of the graph.

## Invariants

A position is decided exactly once: as a win when one of its moves reached a decided loss, as a loss
when its every move reached a decided win, or as a draw when the saturation ends without deciding it.
The remaining move counts are never negative, and a loss is decided exactly when the last undecided move is
known to lead to a win for the opponent. The best-play length is one more than the deciding successor's,
and it is minimal for a win and maximal for a loss by the breadth-first order. The predecessor layout is
exact: every move occurs once in the reversed lists, so no position is decided twice or missed.

## Derivation

The forward recursion cannot value a game whose positions cycle: memoizing a position that is its own
eventual dependency never terminates, and the stack overflows. The backward move is to decide the
positions the rules already fix, then propagate: a predecessor of a decided loss is an immediate win,
and a predecessor of a decided win loses one of its remaining chances. The propagation is breadth-first
because a position is decided only after the move that decides it is known, and that order gives the
lengths for free. Whatever the saturation never decides is, by the finite graph, exactly the positions
from which play can continue forever - the draws.

## General implementation

`RetrogradeAnalysis` first lays out every position's predecessors from the game's moves in two flat
arrays - every position's run of predecessors end to end, and where each run starts - so working back
needs no relation the game does not state. It then maintains each position's remaining move count,
decides the terminal positions from the rules, and processes a queue: for each decided position, walk
its predecessors, mark a freshly won one immediately, and decrement a predecessor's remaining count,
deciding it a loss when the count reaches zero. The queue's order is breadth-first, so a position's
length is its deciding successor's plus one, and undecided positions at the end are draws. The result
is a `SolvedGame`: every position's outcome and the length of best play from it.

## Specialization axes

The analysis is stated for the finite game graph alone; a caller varies the game's positions and
moves, the outcome vocabulary (win, loss or draw), and the length's scale. It composes with the
forward search as the other answer to the same question - the full table when the graph is finite and
the search when it is not. What stays fixed is the saturation: the backward propagation, the finite
graph and the exact outcomes.

## Failure conditions

An enumeration that omits positions makes them absent from the table and, worse, can cut a move path
so a decided position's predecessor never sees it, misclassifying with no error. A terminal rule that
decides nothing makes every position a draw; one that decides wrongly makes the whole table wrong.
Treating the best-play length as defined for draws reads a value the saturation never assigned.
Feeding the analysis a game whose positions are only partially ordered by the enumeration - moves
between positions in one direction only - is fine, but the caller's position numbering must be total,
or equal positions split into different nodes with inconsistent outcomes.

## Deviations

`Negamax` and `AlphaBeta` search forward from one position with a memo or a depth limit; they are the
right form when the game graph is too large or unbounded, and they cannot survive a cycle. `SpragueGrundy`
is the impartial case's value, a nimber rather than an outcome, and it too recurses forward with the
same cycle limitation. The analysis is the solved-game configuration of adversarial search: a game
small enough to table entirely, valued once before play, with the outcome and the length read from a
dictionary afterwards.

## Complexity

With `P` positions and `M` moves among them: laying out the predecessors is O(M), the saturation
visits each position once and each predecessor once, so O(P + M) time, and space O(P + M) for the
outcome, count and length arrays and the reversed layout. The forward search over the same graph, by
contrast, can be exponential without its memo. The table answers every later query - a position's
outcome and length - in O(1).

## Interview derivation

The path from a statement to the concept is four questions. Is the position graph finite, so every
position can be tabled? Does play decide positions by the rules, so a backward start exists? Can play
cycle, so the forward recursion cannot be used? Are outcomes and best-play lengths wanted for every
position, not just one start? Finite and decided fix retrograde analysis: enumerate the predecessors,
decide the terminals, propagate wins from losses and count down the moves into wins, and let the
saturation call the rest draws. Say why the breadth-first order yields best-play lengths and why the
undecided positions are exactly the eternal ones; those two sentences are the argument an
interviewer is asking for.

## Specialization: Adversarial search to Retrograde analysis

### The guarantee added

The game's position graph is finite and every position is enumerated, so the whole game can be
valued before play: the rules' terminals are decided first, and a saturation backward from them
classifies every position as a win, a loss or a draw and gives the best-play length from it.

### The state and operations removed

The forward recursion from one start position and its memo, the depth limit and static evaluation
of a search over an unbounded game, and alpha-beta's window, move ordering, cutoff rule and
transposition replacement all leave. The caller no longer names a start position: a reversed move
layout, per-position remaining-move counts and a breadth-first queue replace them.

### The proof obligation

The game graph must be finite and every position must be reachable from the game's enumerated
positions; the game must list the moves from each position, and its rules must decide the terminal
positions correctly. Position identity must be total, so equal positions are one node. The engine
never checks these preconditions.

### What fails when the guarantee is false

An enumeration that omits a position silently leaves it out of the table and can cut a move path so
its predecessors never see it, misclassifying them. A terminal rule that decides nothing makes every
position a draw, and one that decides wrongly makes the whole table wrong. A best-play length read
for a draw reads a value the saturation never assigned.

### The complexity changed

Forward search can be exponential without its memo and cannot survive a cycle in the game graph;
retrograde analysis lays out P predecessors from M moves in O(M), then decides each position and
each predecessor once in O(P + M) time and O(P + M) space. Every later query answers in O(1),
where the forward search pays its search cost per query.

### The specialization mechanism

A capability added - a finite, enumerated game graph valued backward from decided terminals - and
an algorithm replaced: forward recursion with memoization or depth-limited pruning becomes a
breadth-first saturation over the reversed move relation.

### How each property is realized

At run time for the saturation, the remaining-move counts and the length propagation; by the
caller's game rules for the terminal decisions, through the static `IGameGraph` witness and the
game's position type. The finite-graph and full-enumeration guarantees are the caller's
precondition, never checked.

### The abstractions eliminated

The forward search's recursion and memo, the depth limit and static evaluation, the pruning window,
move ordering, cutoff rule and transposition-table replacement machinery, and the start-position
parameter; what remains is the game's moves and the rules' terminal decisions.

### The replaced contract

Adversarial search's value from one start position by a forward recursion: for a finite, fully
enumerated game whose terminals its rules decide, retrograde analysis answers every position's
outcome and best-play length, agreeing with the exhaustive forward value on the positions it can
reach and classifying the cyclic draws the forward recursion cannot survive.

### The dimensions bound and left open

Bound: the game graph to finite and fully enumerated, the valuation to exact exhaustive outcomes,
and the loop to backward saturation. Left open: the game's position type and move generation, the
position identity, the outcome vocabulary and the length's scale, and the predecessor layout (flat
arrays or a reversed-successor view). Eliminated: the forward search policy, depth limit, pruning
window and start position.

### The resource change

Space O(P + M) for the outcome, remaining-count, length arrays and reversed predecessor layout,
against O(P) memo plus the call stack of a forward search over only its reachable positions.
Time is O(P + M) once, against exponential forward search on a cyclic or large game, and later
queries cost O(1) instead of a search.
