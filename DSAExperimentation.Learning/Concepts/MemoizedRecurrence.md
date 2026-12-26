# Memoized recurrence

## Definition

Define each state's result by a recurrence over its sub-states' results, and evaluate it once per
state by remembering what has been computed: the first time a state is asked for, its recurrence runs
and the result is stored; every later ask reads the store. The library's engine is `Memoizer` over
`IRecurrence`, for states of any caller type with a dictionary cache, and `DenseMemoizer`, for the
states a declared integer range enumerates, with arrays indexed by state.

## Mathematical foundations

The recurrence describes a computation over a directed graph of states: a state's result depends on
its sub-states' results. Optimal substructure is the property that the answer really is built that
way; overlapping subproblems are the property that the same sub-state is reached along many paths, so
the naive recursion's cost is the number of paths rather than the number of states. When the state
graph is acyclic - the sub-state relation is well-founded - memoization is the dynamic evaluation of
the graph: each state's result is computed once, and the total cost is one recurrence application per
distinct state. A cycle among states means the recurrence has no well-founded value at all, which is
what the recursion's stack overflow reports.

## Computational model

The objective is to optimize - or to count or answer - with the answer built from sub-states' answers.
The state is the current state and the cache of computed results. The transition evaluates a state:
the recurrence reads its sub-states through the same evaluation, each returned from the cache or
computed on demand, and combines them into the state's result, which is then stored. The evaluation
policy is the cache lookup per sub-state. Termination is a base state whose recurrence reads no
sub-states, or a cache hit on a state already computed; the top-level call returns the start state's
result.

## Preconditions

The state graph must be well-founded for the state being evaluated: every state is computable from
states that do not depend on it, or the recursion overflows the stack with no diagnostic - the states
are never checked. The recurrence must be total over the reachable states, since a state the
recurrence reaches without a base or a decomposition has no value. `DenseMemoizer` additionally
requires its states to lie in 0 to stateCount - 1: a state outside the range throws
`IndexOutOfRangeException` on the array access, and the caller declares the range as part of the
contract. `Tabulation` requires a dependency to point to a lower integer state, and checks it: the
fill order makes a forward read observable, so the run throws instead of returning a default a
demand-driven cache would never have reached. The state must be a complete key for its result - two states that compare equal must have
equal results, and a state mutated after being keyed breaks the cache.

## Invariants

Every cached result equals the recurrence applied to the cached results of its sub-states. A state's
result is stored only after its recurrence returns, so a state never observes a partial value of
another. Each state's recurrence runs at most once: the first run stores, and every later ask is a
hit. The evaluation's depth is the longest path of the reachable state graph, and the cache's size is
the number of distinct states reached - for the dictionary - or the declared range's size, for the
dense arrays.

## Derivation

The direct recursion writes the recurrence literally, and correctness follows from the well-founded
order. Its cost follows the paths, not the states: a state reached by `p` paths is evaluated `p`
times, which is where the exponential blow-up of Fibonacci-shaped and edit-distance-shaped recurrences
comes from. The reuse is that a state's result depends only on the state, so the second, third and
following evaluations of a state return the same answer - a cache keyed by state turns every repeat
into a lookup. The cache's representation is then a workload question: a dictionary pays per state
reached and nothing for the range's untouched part; an array indexed by state pays for the whole
range up front and then a bare index per lookup, saving time and memory when the states reached fill
their range and wasting both when they are a sparse few in a huge one.

## General implementation

`Memoizer.Memoize` runs an `IRecurrence<TState, TResult>` from a start state, keyed by
`EqualityComparer<TState>.Default`, with a dictionary built per call and discarded when the call
returns: the cache is scratch state, not a structure the caller owns. The recurrence receives the run
itself, which is how a sub-state's result is obtained - through the same memo - so a recurrence is
written as a recurrence and not as a traversal. `DenseMemoizer.Memoize` runs the same interface over
`int` states with two arrays, one of results and one of computed flags, and the run hands itself down
exactly as `MemoizedRecurrence` does, so a recurrence written for the dictionary cache runs on the dense cache
unchanged. `Tabulation.Fill` runs it over an integer range in ascending order, handing the recurrence a run
that reads the filled table instead of recursing, so the same recurrence is evaluated with a constant
stack.

The memo is one of three ways to know a result without working it out. `ShortcutRecurrence` looks a state
up in what is known and leaves the others to the recurrence, and it does not ask where the knowledge comes
from: from an earlier run, from one case of the problem whose answer is plain, or from a theorem. In a
complete tree whose vertices all weigh the same, the part below a vertex is perfect when its two outer sides
are equally long, and the sum over its paths then follows from the height (`PerfectPathSums`). Counting such
a tree this way looks at one way down in place of every vertex: O(log² n) for O(n). The recurrence stays the
definition, and the known result has to be the one it would have given. Where a theorem needs a condition that the
type cannot say, such as a tree being complete, the caller answers for it.

## Specialization axes

Two axes. The cache's representation is the variation: a dictionary for arbitrary states valued when
reached, or arrays for the states of a dense integer range. The state and result types are the
recurrence's own, so the state-space shape - a bitmask, an index pair, a remaining budget - selects
which cache representation fits and what a state's identity costs. What stays fixed is the
once-per-state evaluation, the store-after-return order and the well-foundedness precondition; the
cache changes the per-state cost, never the value.

## Failure conditions

A cyclic recurrence overflows the stack; memoization cannot value a circular dependency, and the
failure names the recursion rather than the cycle. A state outside `DenseMemoizer`'s range throws an
array out-of-range exception at the exact lookup. A dictionary cache over a huge, sparsely reached
range pays for the reachable states alone - fine - while a dense cache over the same pays for the
whole range up front, the trade that chooses wrongly wastes memory and time both. A state keyed on
mutable data that changes after insertion is a hash key whose equality moved; the cache returns
answers for a state that no longer exists. A recurrence that is not total for a reachable state
returns whatever the default of its result type is, silently.

## Deviations

Bottom-up tabulation - filling the table in ascending order instead of recursing from the asked-for
state - is stated as `Tabulation.Fill`: the same recurrence with no call frame however deep its
dependency chain, every state in the range computed, and a forward read reported rather than answered.
Rolling tabulation states the rolling-array strategy: `RollingTabulation.Fill` keeps only the last
window of results and reports a read that reaches outside it, so memory is the window's rather than
the range's. Greedy algorithms are the other answer to an optimization: they take the locally best
choice and never look back, correct only when an exchange argument proves the choice safe, and the
library states no greedy contract because there is no one shape to compile. Shortest-path relaxation
is the state-space optimization seen as a weighted search - the states are positions, the transitions
edges, the optimum a least cost - and its settle-once rule is the same "once computed, final"
argument in a different mechanism. The game searches' memo is this engine: `Negamax` and
`SpragueGrundy` recur through `Memoizer` exactly as a DP does.

## Complexity

With `S` distinct states reached and `W` the per-state recurrence's work: memoized evaluation costs
O(S · W) time - one recurrence application per state - and O(S) space for the dictionary cache; the
naive recursion costs O(paths) time, which is exponential when the paths multiply. `DenseMemoizer`
costs O(range) space up front and O(1) per lookup against the dictionary's expected O(1) lookup and
per-entry allocation: its measured advantage is small ranges filled densely (1.1 to 2.6 times faster
and a fraction of the allocation in the library's own benchmark) and its large-range advantage is
memory (38 MB against 324 MB for a 2^22-state mask range), while a sparse reach in a large range
loses to the dictionary's per-reach payment.

## Interview derivation

The path from a statement to the concept is four questions. Is the answer for one state built from
answers for smaller states, so a recurrence exists? Do sub-states recur across different paths, so
the direct recursion repeats work? Is the dependency well-founded, so the evaluation terminates?
Which states are reached - few of a huge space, or most of a small dense one? The answers fix the
engine: a recurrence, a cache keyed by state, and a dictionary or an array chosen by the reach's
density. Say the optimal-substructure sentence and the overlapping-subproblems sentence; those are
the two properties that make the recurrence valid and the cache worth its space, and the library adds
only the run type that hands the memo to the recurrence and the dense cache's arrays.

## Specialization: DAG fold to Memoized recurrence

### The guarantee added

Mathematically, a state's result is a function of its sub-states' results over the dependency graph
the recurrence defines, which is a DAG when the recurrence is well-founded. Memoized evaluation
presents that DAG dependency evaluation through a recurrence interpreter and a cache: every reached
state is combined once from its sub-states' results and remembered. The relationship is conceptual,
not implementation composition: `Memoizer` and the other recurrence engines write their own
interpreter and memo storage and do not reuse `DagFold`. What can be built is the other direction.
`FoldRecurrence` states any fold as a recurrence, so every recurrence engine evaluates it, and
`RecurrenceFold` is the memoized one; `DagFold`'s own walk is checked against it.

### The state and operations removed

Relative to the explicit DAG fold representation, the explicit topology witness, its child-order
enumeration and the fold algebra leave; the recurrence supplies its dependencies by evaluating
sub-states through the run the engine hands it, and the cache keyed by state replaces the fold's memo
over graph vertices. In the implementation, the recurrence engine keeps its own run, recursion and
dictionary or array cache rather than calling `DagFold`.

### The proof obligation

The recurrence's state graph must be well-founded for the states evaluated; the recurrence must be
total over reachable states; and a state must be a complete, unchanging key for its result under the
default equality comparer. `DenseMemoizer` additionally requires states in its declared integer
range, and `Tabulation` checks that dependencies point to lower states. Acyclicity and key
completeness are the caller's preconditions, never checked.

### What fails when the guarantee is false

A cyclic recurrence overflows the call stack, since the memo cannot value a circular dependency. A
non-total recurrence returns its result type's default for a state it cannot decompose, silently; a
state mutated after keying makes the cache answer for a state that no longer exists. A state outside
`DenseMemoizer`'s range throws an out-of-range exception, and a forward dependency in `Tabulation` is
reported rather than answered.

### The complexity changed

A DAG fold costs O(V + E) time over V vertices and E edges with O(V) memo and an explicit graph to
walk. The memoized recurrence costs O(S · W) time for S distinct states reached and W work per
state's recurrence, with O(S) dictionary cache space (or the declared range for the dense cache),
and no edge storage; the naive recursion costs O(paths), exponential where sub-states recur.
Tabulation removes the recursion depth, and rolling tabulation keeps only a window.

### The specialization mechanism

A representation: the memoized recurrence presents DAG dependency evaluation through a recurrence
and cache. Each state is a node, each sub-state call an edge, and the cache the evaluation's memo;
the recurrence representation generalizes the fold's static topology and child order into a run
passed to the recurrence, at the cost of the acyclicity guarantee becoming a run-time precondition.

The implementation relationship is distinct from the mathematical one. `Memoizer` has its own
recurrence interpreter and memo storage rather than composing `DagFold`; the original rationale was
that the fold engine walked a static topology witness with no channel to the call's input, while the
recurrence's sub-states are arbitrary caller logic. The contextual successor witnesses added later
weaken part of that rationale, since a successor walk can now carry runtime context, so a suitable
generalized fold engine could implement certain recurrences. Demand-driven recurrences may still
need child dependencies that cannot be enumerated before evaluation, so the separate interpreter
remains a deliberate implementation choice under review, not a claim that code composition is
impossible.

### How each property is realized

At run time by the cache lookup for each sub-state and the store after the recurrence returns; by
static type parameters for the state and result types; and by the cache's representation, a
dictionary for arbitrary states or arrays for a dense integer range, with ascending tabulation and
rolling window as alternative evaluation orders. Acyclicity and key completeness are the caller's
preconditions.

### The abstractions eliminated

The explicit DAG topology witness with its acyclicity guarantee, child-order enumeration, fold
algebra and graph-shaped memo, plus recursion where tabulation is chosen and the full range's
storage where a rolling window suffices; what remains is the recurrence object and the run's cache.

### The replaced contract

A DAG fold over an explicit topology and child order computes every node's result from its children
under a fold algebra. The memoized recurrence answers a start state's result over the sub-state
dependency graph its recurrence defines, agreeing with the fold where the dependency graph is
explicit and acyclic, while supporting input-dependent states and demand-driven reach instead of a
compile-time topology promise. The two are not one implementation: `Memoizer` does not call
`DagFold`, and a generalized fold engine able to carry dynamic context could cover only the
recurrences whose dependencies it can enumerate before evaluation.

### The dimensions bound and left open

Bound: the computation to once-per-state evaluation of a recurrence over its sub-state dependency
graph. Left open: the state and result types, the recurrence's shape, the cache representation
(dictionary or dense arrays), the evaluation order (demand-driven, ascending tabulation or rolling
window) and recursion depth. Eliminated: the explicit topology witness, child enumeration, fold
algebra and graph-shaped memo.

### The resource change

O(S) cache entries allocated per run - dictionary entries for reached states or the declared range's
arrays - with O(depth) recursion frames for the demand-driven forms, O(S · W) time, and rolling
tabulation keeping only the window's memory; no explicit graph or edge storage is built.
