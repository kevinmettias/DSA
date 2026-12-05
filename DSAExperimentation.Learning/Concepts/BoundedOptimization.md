# Bounded optimization

## Definition

Find the complete state with the lowest objective over a finite space of partial states, without
evaluating the whole space: expand partial states best-bound-first, discard every state whose
admissible lower bound cannot beat the best complete solution found so far, and evaluate a complete
state only when its bound admits it. The library states it as `BranchAndBound.Search` over
`BranchAndBoundSteps` - complete, evaluate, bound, expand - with an optional initial solution
seeding the incumbent.

## Mathematical foundations

A partial state's bound must be admissible: no greater than the objective of any complete state it
can still reach. Then a popped state whose bound is at least the incumbent's objective cannot
contain a strictly better completion, and discarding its whole subtree is sound. A complete state's
own objective is a valid bound for itself, which is why evaluating a complete state whose bound
admitted it is safe. The incumbent is the minimum objective of the complete states reached so far;
starting it at the objective type's maximum makes the first pop's prune predicate vacuous until a
completion arrives, and seeding it with a complete solution makes the predicate sharp from the
start. The search is exhaustive over the states it visits and optimal whenever the bound is
admissible; its savings are the subtrees the bound rules out.

## Computational model

The objective is to optimize - minimize - not to enumerate. The state is the frontier of partial
states, each pushed with its bound, and the incumbent (best objective and its state). The
transitions are: pop the frontier's least bound; if it does not beat the incumbent, discard it; if
it is complete, evaluate it and lower the incumbent when it improves; otherwise expand it, pushing
each child with the child's bound. The evaluation policy is the bound's order on the heap, which is
what makes the search best-bound-first. Termination is an empty frontier; the result reports whether
any complete state was reached at all.

## Preconditions

The expansion relation must be finite: the engine keeps no visited set, because a branch-and-bound
node is a partial solution reached by one decision sequence - a decision tree, like backtracking's -
so a space that revisits a state is infinite here and needs a formulation with a guard. The bound
must be admissible for every state; an overestimate can prune the optimum away, silently. The
objective type must have a maximum (the unseeded incumbent's starting value) and a total order. An
initial solution, when supplied, must be a complete state; the engine refuses one that is not.

## Invariants

The incumbent is the least objective among complete states evaluated so far, and every complete
state evaluated was admitted by its bound, so no state with an objective below the incumbent has
been discarded. Every discarded state had a bound at least the incumbent's objective at that moment,
and the incumbent only decreases, so the discard remains valid for the rest of the search. Every
state in the frontier not yet popped carries an admissible bound, so the optimum, if one is
reachable, is never cut off before it is evaluated. The result's `Found` is true exactly when some
complete state was reached - from the seed or from the search.

## Derivation

Exhaustive evaluation tests every complete state: correct, and as expensive as the space is large.
The pruning premise is that a partial state knows something about its completions - an optimistic
estimate that never undersells them. Then the only complete states that matter are those whose
completions can beat the best already found, and a state whose estimate misses that threshold can be
abandoned with everything below it. Expanding the most promising state first finds good completions
early, which raises the threshold sooner and prunes more; that is what the best-bound-first order
buys. A caller's own complete solution, typically a greedy one, sharpens the threshold before the
first pop, which is why the engine lets it seed the incumbent.

## General implementation

`BranchAndBound.Search` seeds the incumbent from `InitialSolution` when the steps carry one,
validating that it is complete, pushes the start state with its bound, and loops: pop, prune by
bound against the incumbent, evaluate a complete state or expand a partial one. The frontier is the
library's `Heap` ordered by `ByPriorityOrder`, so the popped state is the one with the least bound
and ties are broken by the heap's own order. `BranchAndBoundSteps` groups the four open rules as
`BacktrackingSteps` groups a backtracking search's - delegates, not a closed-set witness, because
expansion and bounds are arbitrary caller logic - and `BranchAndBoundResult` reports `Found`, the
best `Objective` and its `Solution`.

## Specialization axes

The incumbent's source is the variation: the objective type's maximum, with the first completion
setting the threshold, or a caller's complete solution seeding it. The bound's tightness is the
caller's rule, not a configuration: a tighter admissible bound prunes more, a loose one approaches
the exhaustive enumeration it cannot be worse than. What stays fixed is the best-bound-first
frontier, the prune rule, the complete-state evaluation and the result shape; a maximization problem
is stated as its negative minimization.

## Failure conditions

An inadmissible bound prunes the optimum away with no error: the search returns a worse objective
confidently. An infinite or cyclic expansion relation loops forever, because no visited set catches
a repeated state. An initial solution that is not complete is refused with an exception. A score
type whose comparison disagrees with the caller's meaning of "better" inverts the search while still
terminating. Forgetting to expand only strictly smaller states - pushing a state identical to its
parent - also loops forever, the same finite-space violation in miniature.

## Deviations

`MemoizedRecurrence` computes the same optimum exactly, with no bound and no pruning, by evaluating
every distinct state once: the right reduction when the state space is small or the recurrence is
obvious, and the wrong one when the space is too large to enumerate. `ShortestPathRelaxation` is the
weighted-graph form, where the bound is structural - the accumulated distance - and the frontier's
order is final on settle; branch-and-bound needs no such guarantee, only admissibility. The
unseeded variation is the engine's default and the seeded one is the caller's improvement; a greedy
first solution is a natural seed but is never required.

## Complexity

With `N` states visited and `C` the cost of expanding one state, the search costs O(N (log N + C))
- one heap push and pop per edge into the frontier - and O(N) frontier memory in the worst case.
The number of states visited is at most the finite space's size and at least the states whose bounds
stay below the optimal objective; a tighter bound and a better seed both lower it, and no
admissible bound can raise it above the exhaustive count. The comparison and bound evaluations are
the caller's per-state cost.

## Interview derivation

The path from a statement to the concept is four questions. Is the answer an optimum over
combinations, with a space too large to enumerate? Can a partial state estimate, optimistically and
soundly, the best completion below it? Are the decisions independent enough that a partial solution
is a node of a finite tree? Can a cheap heuristic produce a complete solution to start from? The
answers fix the search: a frontier ordered by the estimate, an incumbent that shrinks, a prune rule
that abandons anything the incumbent already beats, and an optional seed. Say the admissibility
sentence and the prune rule's soundness - a bound at least the incumbent's objective cannot hide a
strict improvement - and the search is argued correct; the library adds only the heap ordering and
the steps bundle.
