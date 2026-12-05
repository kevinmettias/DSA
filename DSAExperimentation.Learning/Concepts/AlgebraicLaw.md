# Algebraic law

## Definition

The laws an operation must keep for data structures to combine partial results: an associative
combine with an identity, optionally an inverse for every element, a combine that gives the same
result in either order, a combine that leaves equal operands unchanged, and an action that
distributes over the combine. The library states each strength as its own interface - `IMonoid`,
`IGroup`, `ICommutativeMonoid`, `IIdempotentMonoid`, `IAbelianGroup`, `IIntegerModule` - and each
range structure constrains on exactly the law its own arithmetic needs, with `Addition`,
`BitwiseXor`, `Minimum`, `Maximum` and `DirectProduct` as the witnesses that realize them.

## Mathematical foundations

Associativity lets a fold be regrouped, which is what combining stored partial aggregates is; the
identity gives the empty aggregate; an inverse lets a prefix contribution be removed - a range as a
difference of totals; commutativity lets operands be reordered, which a structure's bit arithmetic
or hill-climbing walk does; idempotence makes a duplicated contribution harmless, which licenses the
sparse table's overlapping blocks; and an action distributing over the combine lets a lazy tree
describe a range update without touching every leaf. Each law is independent of the others: the
permutations combined by composition form a group that does not commute, `Minimum` and `Maximum`
form an idempotent commutative monoid with no inverse, and `BitwiseXor` an abelian group.
`DirectProduct` lifts two abelian groups to the pair's algebra because every law holds of a pair
exactly when it holds of both components.

## Computational model

The objective is to state - a contract, not an algorithm: this concept is the law a computation
rests on, and its "evaluation policy" is the operation the law describes. Its state is the algebra's
type, chosen at compile time as a struct witness; its transitions are the witness's combine, inverse
and scale, called by the consumer that constrained on it. There is no termination question, because
nothing runs here: the law is verified by the structure's own contract suites and by the arguments
in each witness's documentation, and a structure that needs more than the law states does not
compile against it.

## Preconditions

The witness must actually keep the law it declares. Associativity in particular is unenforced, the
same unchecked shape as a sorted sequence's order: an operation that does not associate still builds
and answers, and silently returns a different value when the structure regroups - which every tree
does. `IIntegerModule` adds a complexity obligation: its `Scale` must be cheap, real multiplication
rather than repeated doubling, or a range-update structure's advertised cost degrades silently. And
the action of a lazy structure must distribute over its combine, or a pending update applied to a
combined value disagrees with applying it leaf by leaf.

## Invariants

A structure constrains on the weakest law its operations need, and the compiler enforces exactly
that: `SegmentTree` asks for a monoid, `FenwickTree` and `PrefixSums` for an abelian group,
`SparseTable` for an idempotent monoid, `RangeFenwickTree` for an integer module. A witness that
does not satisfy a stronger law is refused at the type level - `Minimum` and `Maximum` never
implement a group, because they have no inverse, so a Fenwick tree over either does not compile.
Every witness's documentation states which operations exist and which law each one keeps.

## Derivation

Designing an aggregate structure starts from the question "what does it do with values": combining
only needs a monoid; removing a stored prefix needs an inverse, so a group; walking prefixes in
either order needs commutativity; overlapping two blocks needs idempotence; describing a range
update without visiting leaves needs an action that distributes. Each answer moves the required
contract one step along the chain, and the structure is written once against the weakest contract
that suffices, so every stronger witness also serves it. The laws' order is not a hierarchy of
capability but of assumption: an abelian group is a narrower class than a monoid, and a range query
that only combines should ask for the broader class.

## General implementation

`IMonoid<Element>` states `Combine` and `Identity`; `IGroup` adds `Invert`; `ICommutativeMonoid`,
`IIdempotentMonoid` and `IAbelianGroup` add only their laws by deriving from the weaker interfaces;
`IIntegerModule` adds `Scale`, the integer multiple of an element. All members are static abstract,
so each witness's operations inline into its consumer per element type. `Addition` is the integer
module over numbers; `BitwiseXor` the abelian group over integers; `Minimum` and `Maximum` the
idempotent commutative monoids over comparable elements; `DirectProduct` combines two abelian groups
component by component, which the range Fenwick tree uses to carry a difference and its weighted
term through one walk.

## Specialization axes

The axis is the law's strength, and it is chosen by what the consumer must do: combine partials
(monoid), remove a prefix (group), reorder while combining (commutative), duplicate a contribution
harmlessly (idempotent), describe a range update as one action (distributive action). The element
type is the caller's - an addition over `int` or `long` as overflow requires - and a product lifts
two laws to pairs. What stays fixed is that the law is about the operation's algebra alone: nothing
here states an order, an equality or a representation.

## Failure conditions

An operation that declares a law it does not keep compiles and produces silently wrong answers: a
non-associative combine changes value when a structure regroups, an inverse that is not true spoils
every range computed as a difference, an action that does not distribute makes a lazy update
disagree with its leaves. A consumer constraining on a law stronger than it needs excludes witnesses
that would have served it - the reason the chain separates commutative monoids from abelian groups.
Assuming idempotence for an operation that lacks it double-counts an overlap. A `Scale` with
logarithmic cost degrades a range-update structure quietly, which the module's own documentation
states and nothing checks.

## Deviations

Ordering a sequence is not an algebraic law: a comparer supplies a total order, and structures like
the binary search or the binary heap constrain on that instead, because comparison does not combine
values. The constraint rules are predicates over a run, checked by strategies, and share this
concept's weakest-law discipline without being algebras. A monoid whose combine promises only an
associative operation is not enough for a structure that reorders its operands; the commutative
refinement is the contract such a structure states, and `Minimum` deliberately implements it rather
than an abelian group.

## Complexity

The laws themselves cost nothing at run time: a struct witness's operations compile into the
consumer, and constraining on a law adds no dispatch. What the law's strength buys is algorithmic:
an inverse turns an O(log n) range query into two prefix reads, commutativity lets a bit arithmetic
walk build a prefix in O(log n), and idempotence turns a sparse table's query into two block reads
after O(n log n) preparation.

## Interview derivation

The path from a statement to the concept is three questions. What must the structure do with the
stored values - combine partials, remove a prefix, reorder operands, tolerate a duplicated block,
apply one update to a range? Which of those imposes a law beyond associativity and an identity? Does
the element type actually satisfy that law, and is the witness's extra member cheap? The answers fix
the contract: a monoid for combining, a group for differences, a commutative refinement for reordered
walks, idempotence for overlaps, a distributive action for lazy updates. Say which law the structure
needs and which it does not; that sentence is the design argument, and every stronger witness then
serves the weaker contract.
