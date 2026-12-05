# Constraint rule

## Definition

A rule over a run of values, stated once and checked by a strategy chosen for the workload. The
library states two: all-different, no two values equal, and the multiplicity limit, no value
occurring more often than a limit - which contains all-different as its limit-one case. A rule is a
predicate, not a search: a caller asks whether a run satisfies it, and the library's six strategy
structs answer the question under different capability requirements.

## Mathematical foundations

"Equal" is the element's own equality, `EqualityComparer<TElement>.Default`, so the rule's contract
asks nothing of the element type and a value with equality but no order - a grid coordinate, a
record - is still checked. The run is a multiset over that equality: all-different says no class has
multiplicity above one, and the limit rule says none is above the limit. A strategy may impose a
stronger law of its own: sorting places equal values side by side only when the element's ordering
agrees with its equality - `CompareTo` zero exactly when `Equals` holds - and hashing counts a value
rightly only when its hash agrees with its equality. Those are strategies' requirements, not the
rule's, and a strategy that met neither would still be checking the same predicate.

## Computational model

The objective is to decide - a predicate's verdict, not an enumeration or an optimization. The state
is the strategy's own: none for pairwise comparison, one array for the sort, one table for the hash.
The transitions examine the run in the strategy's order and stop at the first violation or at the
run's end. The evaluation policy is the element's equality, its ordering, or its hash, whichever the
strategy requires. Termination is the first violation (the answer is false) or the exhausted run
(the answer is true); a run shorter than two always satisfies all-different, and an empty run always
satisfies the limit.

## Preconditions

The element's equality must be the intended one: a mutable record whose equality or hash moves after
the run is built makes every strategy's verdict suspect, and the hashed one reads the moved hash. The
sorted strategy needs an ordering consistent with equality, and the hashed one a hash consistent with
it; neither consistency is checked, and either violation returns a wrong verdict silently. The hashed
strategies additionally require a non-nullable element, because a dictionary key cannot be null. A
negative limit is refused by the limit rule rather than treated as zero.

## Invariants

Every strategy decides the same predicate: the tests hold each strategy to the pairwise one on every
input shape, so a disagreement is a defect rather than a configuration's property. The rule's edge
cases hold for every strategy: a run shorter than two satisfies all-different, an empty run satisfies
every limit, and the limit-one all-different answer is identical to the all-different rule's. A
strategy's extra law, when it holds, leaves the verdict unchanged; when it does not, the verdict is
the strategy's error, never the rule's.

## Derivation

The rule is a universal statement over pairs, so the direct check compares every pair: correct under
equality alone, O(n²) time and no allocation. Two observations reduce the work when the element
offers more. Sorting orders equal values adjacently, so one pass over neighbours finds a repeat in
O(n log n) comparisons and one copied array - correct whenever the ordering agrees with equality.
Hashing groups equal values without order, so counting each value finds a repeat in expected O(n) and
one table - correct whenever the hash agrees with equality. The rule's statement does not choose
among them; the run's length and the element's capabilities do, which is why the same rule ships
with three strategies.

## General implementation

`IAllDifferent<TElement>` and `IMaximumMultiplicity<TElement>` state the two rules with a static
abstract `Holds`, so each strategy is a struct witness and its comparison, ordering or hash call is
inlined per element type. The all-different rule has `PairwiseAllDifferent`,
`SortedAllDifferent` (an `IComparable` element) and `HashedAllDifferent` (an
`IEquatable`, non-nullable element); the limit rule the same three, with the limit beside the run.
Equality is `EqualityComparer<TElement>.Default` throughout, the limit rule refuses a negative limit,
and the sorted and hashed strategies state their consistency laws in their own documentation.

## Specialization axes

Three axes. The rule: all-different, or the multiplicity limit with its bound, all-different being
the bound at one. The strategy's capability: equality alone for the pairwise check, an ordering
consistent with equality for the sorted one, a hash consistent with equality for the hashed one. The
run's shape: short runs favor the pairwise check's no-allocation work, long runs the sorted or hashed
strategy's better asymptotics. What stays fixed is the rule's meaning under the element's equality
and the verdict every strategy must return.

## Failure conditions

An ordering or hash inconsistent with the element's equality returns a wrong verdict with no error -
the sorted strategy can miss a repeat, the hashed one count two equal values apart. An element whose
equality or hash changes after the run is built makes the hashed strategies unreliable, the standard
mutable-key hazard. A negative limit is refused rather than read as zero. A large run through the
pairwise strategy is quadratic in time but constant in space, which is a workload mistake rather than
a defect. A caller treating all-different as a distinct rule from the limit-one limit duplicates a
statement the library already contains.

## Deviations

`ExactCoverSearch` checks constraints as a matrix and searches for a row set; its constraints are
structural - columns met once - while these rules decide a whole run in one verdict. Backtracking's
legality tests are per-choice checks inside a search, where these rules answer whether a completed
run is acceptable. A caller hand-writing a hash set or a sort-then-scan loop is realizing a strategy
the library already states; the specialization axis is which capability the element offers, not a new
rule.

## Complexity

For a run of n values: the pairwise check costs O(n²) comparisons under equality and O(1) extra
space; the sorted check O(n log n) comparisons and O(n) for the copy; the hashed check expected O(n)
hash operations and O(n) table space. All-different and the limit rule cost the same per strategy,
the limit adding only a counter per value. A run shorter than two is O(1) for every strategy.

## Interview derivation

The path from a statement to the concept is four questions. Is the question a verdict over a run of
values rather than a search for an assignment? Is "equal" the element's natural equality - and can
the run be long? What does the element offer beyond equality: an ordering, a hash, or neither? Do
the strategies need to agree with a bound as well - is this all-different, or a general multiplicity
limit? The answers fix the rule and the strategy: pairwise under equality alone, sorted when an
ordering is consistent, hashed when a hash is. Say that the rule is stated over equality and that a
strategy's ordering or hash is its own requirement; those two sentences are the argument, and
all-different's place as the limit-one case follows.
