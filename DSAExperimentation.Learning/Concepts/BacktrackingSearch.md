# Backtracking search

## Definition

Find assignments that satisfy a set of constraints by extending a partial assignment: take the state,
offer the choices that keep it legal, choose one, explore deeper, and unchoose it before trying the
next. The state is one shared mutable object, not an immutable snapshot per node; the recursion's
unwinding is what supplies the moment to undo. The library's primitive is `Backtrack` -
`TrySearch` stops at the first solution the callback accepts, `Search` runs every path - over the
`BacktrackingSteps` triple of `IsSolution`, `Candidates`, `Choose` and `Unchoose`.

## Mathematical foundations

A backtracking search walks the decision tree whose nodes are partial assignments and whose edges are
the choices that extend one. A solution is a node the caller's `IsSolution` accepts; the search's job
is to find one or enumerate all. Legality is a property of the partial assignment, so a choice that
breaks it can prune a whole subtree - the search never descends into a descendant of an illegal
choice, because every descendant extends it. The tree can still be exponential: with branching
factor `b` and depth `d`, the search is O(b^d) worst case, and every pruning rule's value is the
subtrees it removes. The decision tree is not a graph: each node has exactly one choice sequence from
the root, so a node can never be reached twice, and no visited set is meaningful.

## Computational model

The objective is to find - one solution or every solution - not to optimize. The state is the shared
mutable assignment, itself the search's position in the tree. The transitions are `Choose`, which
records a candidate choice in the state, and `Unchoose`, which removes it and restores every field
`Candidates` and `IsSolution` read. The evaluation policy is the caller's `Candidates`, which yields
the legal extensions of the current state, and `IsSolution`, which tests a state. Termination is the
exhausted candidate sequence at every level; a solution is reported before its descendants are tried,
and the search continues past it unless the callback asks to stop.

## Preconditions

`Unchoose` must be `Choose`'s exact inverse: it restores every field `IsSolution` and `Candidates`
read, not just the convenient ones. The candidates must eventually stop offering legal choices along
every path - typically by construction, because each choice strictly shrinks the remaining set or a
bounded depth caps the recursion - or the search runs forever with no error. The state must be a
reference type (`TState : class`), which the library enforces rather than documents: the mutations
made inside `Choose` reach the recursive calls only if the state aliases, and a struct copy would
silently discard them. A lazily iterated `Candidates` re-reads the state on each step, which is
correct only if the state is legal at every point the iterator is advanced.

## Invariants

At every node, the state is a partial assignment that the caller's constraints accept: `Choose` only
takes a candidate `Candidates` offered, and `Candidates` only offers legal extensions. The state
outside a recursive call is the state the call received, because every `Choose` is matched by an
`Unchoose` before the search moves to the next candidate, and the match holds even when the deeper
search stopped early. The search's position in the decision tree - the choice sequence - is exactly
the state, so no separate stack of choices is kept. A solution's state is still the partial
assignment at the moment it was accepted, because the callback copies what it needs before the
matching `Unchoose` runs.

## Derivation

Enumerating assignments by brute force tries every total assignment and tests each: O(b^d)
assignments tested and no reuse. Backtracking's premise is that legality is monotone under extension:
if a partial assignment is illegal, every extension is too, so the search can stop extending it. That
gives the recursive shape - test, then for each legal extension recurse - and makes the partial
assignment the state. Two structural observations fix the library's form. First, on a decision tree
there is no cross-branch revisit, so an explicit-stack walk with a visited set is the wrong primitive;
the call stack suffices and its unwinding is exactly the undo point. Second, for a shared mutable
state the walk must not follow `DepthFirstSearch`'s immutable snapshot per node, because the state a
solution is accepted with must be readable while it is still live and undone afterward.

## General implementation

`Backtrack.TrySearch` tests `IsSolution` at the current state and hands the state to `OnSolution`;
if the callback returns true the search stops and `TrySearch` returns true, and otherwise it iterates
`Candidates`, calling `Choose`, recursing and then `Unchoose` for each, propagating a stop. `Search`
is the same loop with a never-stopping callback, so an exhaustive enumeration cannot be truncated by
an accidental return value. `BacktrackingSteps` bundles the four delegates, and `Candidates` may be a
lazy iterator: because every choice is undone before the next, the iterator may re-read the state
between advances. The state's type parameter is constrained to a class so that the aliasing law is a
compile-time fact.

## Specialization axes

Two things vary, and both are computations rather than policies. The goal: the first accepted
solution, which stops the search, or every solution, which runs it to the end. The constraint model:
the caller's `IsSolution`/`Candidates` pair arbitrary constraints, while a model stated as an exact
cover - every primary column exactly once - specializes the pair into a matrix and gains the sparsest
column as a branch bound, which the exact-cover concept states. What stays fixed is the loop, the
undo law and the tree-without-guard shape.

## Failure conditions

An `Unchoose` that does not restore everything `Candidates` reads silently corrupts the search: later
branches see residues of earlier ones and misses or invents solutions. A callback that returns what
it means to keep - a `true` from `Search`'s callback cannot stop it, and a `false` from `TrySearch`'s
continues - produces a truncated enumeration with no error. An infinite branching relation, or one
where legality never fails, exhausts the recursion depth or the time with no diagnostic. A state
mutated outside `Choose`/`Unchoose` - by the callback's own side effects - breaks the undo match, with
the same silent corruption. A lazy `Candidates` iterator captured over a state that later mutates
reads the mutated state, which is why the undo must happen before the iterator advances.

## Deviations

`DepthFirstSearch` is the different traversal primitive: it walks a successor relation with a visited
guard, which a decision tree neither needs nor can use - its nodes are not revisited, and its shared
mutable state cannot ride through a function from node to successors. The iterative walkers'
explicit stacks have no "subtree finished" event, which is the undo point the recursive form gets
from the call stack. Exact cover's Algorithm X is this concept with the constraint check specialized
into the dancing-links matrix and the candidate choice replaced by the sparsest column's rows; the
propagation idea of an earlier failure (forward checking, arc consistency) is a pruning policy the
library does not state as a contract here - the caller's `Candidates` is where such pruning is
expressed.

## Complexity

With branching factor `b` and depth `d`, worst-case O(b^d) nodes and O(d) recursion, plus the state's
size - which is where the caller's pruning pays: every candidate a `Candidates` withholds removes its
whole subtree. The per-node work is `IsSolution` plus one `Candidates` step plus a `Choose` and
`Unchoose` pair; the library adds no allocation of its own beyond the recursion's frames. Enumerating
every solution costs the same as exploring the tree once; stopping at the first solution can cost as
little as one root-to-solution path.

## Interview derivation

The path from a statement to the concept is four questions. Is the answer an assignment built by
extensions, and is legality a property of partial assignments - so an illegal partial extension can be
pruned with all its extensions? Can a correct partial assignment be recognized before it is total? Is
one solution asked for, or every one? Is the state best shared and mutated, or copied per branch? The
answers fix the loop: recurse over legal extensions, test the solution at each node, undo the choice
after the subtree, and carry the stop signal in a bool. Say the undo law aloud - the matching
restoration of every field the checks read - and the finite-branching precondition; those are the two
sentences an interviewer is asking for. The library's primitive adds only the delegate bundle and the
class constraint that turns the aliasing law into a compile-time one.
