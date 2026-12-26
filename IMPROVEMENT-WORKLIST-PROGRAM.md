# The programme in progress

One programme at a time has its design here: what it is for, what was decided, and what is open. A batch that is finished
is cut down to one line, and its rules go to [ARCHITECTURE.md](ARCHITECTURE.md). Open work outside of the programme is in
[IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md).

Navigation: [DOCUMENTS.md](DOCUMENTS.md).

## Program Y: one compositional system (owner, 2026-12-24)

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md).

**The outcome.** Mathematics, data structures and algorithms stop being separate parts of the library. Every
structure is defined by what sets it apart from its parent, and at least one version of it is really built from
that parent. More specialized versions stand beside it and pass the same tests. The folder tree shows what is
built from what, and nomos checks that the tree and the declarations are true.

Origin: the owner's discussion of the recursive strategy pattern, reviewed against `ee592022f`. The owner's own
words in it set the direction: a structure's definition holds only its distinguishing properties; one strategy is
recursive and several others are specialized to different degrees; most mathematics is interfaces; the split
between mathematics, data structures and algorithms goes against the goal; and domain fields add only their own
laws. Two more parts were added the same day: number types are built from parts like any other structure, and types
carry guarantees so that nothing is checked twice. xvpe's share is its program
`docs/plans/programs/compositional-structure`, and nomos's is on nomos's board.

### What this replaces

| Earlier ruling | Now |
| --- | --- |
| §17.2: which of DataStructures, Algorithms, Domain and Mechanisms may read which | Any family may read any other. No cycle between families. |
| `LayeringTests`: two named exceptions, for `IntervalSet` and `PositionalDag` | Both are ordinary uses, and the exception list goes. |
| §13.3: `DataStructures/` and `Algorithms/` are two trees with the same nesting | One tree with that nesting. The rest of the ruling of 2026-12-05 stays: a structure lives under the shape it is defined by, and a question that several shapes answer is filed apart from them. |
| Program V, folder organization: "pure refinement does not nest", five flat primitive roots, engines in `Algorithms/` | Refinement nests, under the seven roots below. A computation lives with its contract. |
| N105: no engine inside a structure | Withdrawn. |
| N104: placement by the primary dimension | Placement by what a type is built from, and by its contract when it is built from no shape (N149). Its other roles are recorded, not foldered. |

These stay as they are: one home for each type; names that say what a thing is and never its field; Value-witness
and Reference-object roles; no slot where only one implementation exists (§21.9); nothing below the harness
touches the machine (§17.6c); and the boundaries between the library and the solutions, tests, benchmarks,
experiments and learning program.

### The tree

```text
Values/            identity, quantities with units
  Numbers/         integers → rationals → reals, and how each is stored
Products/          positions, arity, pairs, indexed sequences
Relations/
  Orders/          orders → lattices; what an ordered set and a priority queue must answer
  Equivalences/    partitions, disjoint sets
  Graphs/          adjacency, weights, labels
    Acyclic/       the DAG contract, topological sort, ready frontiers
      Forests/     at most one parent
        Trees/     exactly one root
          Binary/  two named child positions → search trees, segment trees
  Spaces/          distance, neighbourhoods, incidence
Operations/
  Monoids/         → Groups/
  Semirings/       → Rings/ → Fields/
  Modules/
  Aggregation/     reduction, scan; what a range query must answer
Transformations/   permutations → sorting, linear maps
Transitions/       state machines, retention, allocation, scheduling
Recursion/         shapes, folds, unfolds, evaluation
```

1. **A structure lives under the shape it is built from** (§13.3, owner ruling 2026-12-05, unchanged). `AvlTree` is a
   binary search tree that adds balance, so it lives there. `FenwickTree` lives with the forests it is made of. The
   contract that several shapes answer lives with the question: `IRemovableOrderedSet` in `Orders/`, the range-query
   contracts in `Aggregation/`. A type built from no shape lives with the contract it implements. A contract that a
   type implements about its own values does not decide its home: `Rational` is a field, and lives with the numbers.
   Which structures can replace each other is a generated view, because one folder cannot show both.
2. **A computation lives with the contract it establishes**, or else with the weakest contract it requires.
   `TopologicalSort` establishes acyclicity, so it lives in `Acyclic/`.
3. **A refinement gets a folder once it has implementations of its own.** Until then it is a file beside its
   parent. This keeps paths short, and it holds for numbers too: no folder is made for a format nobody has written.
4. **Every other way to find something is a generated view**: by structure, field, capability, composition and
   problem. A view never decides who may use what.

`Domain/` keeps games, language, science, devices, media and computing, because facts about the world are a real
boundary. Batch 5 reduces it to those facts and laws.

Measured at `b96620fdf` by reading declarations, so approximate. Outside those domain folders the library has
2,161 public types, and 329 of them are contracts. 680 types implement a contract, and 659 of those implement
exactly one. Leaving out 24 that describe their own values, 460 sit at or below that contract. Of the other 175, 110
implement a contract filed in `Capabilities/` and are where rule 1 wants them if their shape is right. The remaining
65 are the ones to look at first. 202 static classes name a contract. **918 types and static classes name none**, so
these rules cannot place them until someone says what they are. Drafting that is the first job for AI (below).

Settled by batch 4 (2026-12-25), as first proposed: a measure gives a combined value to parts, so probability is in
`Operations/Measures/`; topology is in `Relations/Spaces/`; and a category is a graph whose arrows compose, so
categories are in `Relations/Graphs/Categories/`.

### Words

- **Strategy**: one interchangeable way to supply something. **Policy**: a decision a computation leaves open.
  Both are roles within one composition. An ordering is a policy inside a heap, and the heap is a strategy inside
  a scheduler.
- **Mechanism** is never used alone. *Shared mechanism*: the common procedure of a family. *Operational
  mechanism*: state run by a rule of its own (§17.6b). *Modelled mechanism*: a part of the world being described.
- Interchangeable things differ in one of three ways, and each says which:

| Difference | Example | What a test may expect |
| --- | --- | --- |
| Model | Newtonian and relativistic motion | Each satisfies its own laws |
| Approximation | two step sizes of an integrator | Agreement within a stated error |
| Implementation | dense and sparse storage | The same answer |

### Numbers

- **A computation asks only for the operations and laws it uses.** `PlusTimes` uses 0, 1, + and ×, but demands all of
  C#'s `INumber`. `Rational`, `Complex`, `DualNumber` and `FixedPoint` do not provide that, so the library's own exact
  numbers cannot be used in its own algebra of sums and products. In 23 of the 59 files that take an `INumber`, the
  code never compares, divides, or asks for anything beyond 0 and 1 (read from text, so approximate). Use C#'s own
  small operator interfaces where they say enough, and add contracts only for laws.
- **Having an operation is not having its laws, and a law has a strength.** In 32-bit floating point,
  16,777,216 + 1 − 16,777,216 is 0 or 1 depending on which part is done first. So a law is stated for an operation on a
  type, and holds exactly or up to rounding with a stated bound. Today `Addition<double>` and `PlusTimes<double>` claim
  the exact laws in their types and say "up to rounding" only in a comment. A generic struct in C# cannot claim a law
  for `int` and withhold it for `double`, so the exact and the rounding witness are two types, as `MinPlus` and
  `FloatingMinPlus` already are. Each structure asks for the strength it needs. Keeping results by subtracting needs
  exact laws; adding up a list from left to right needs none.
- **A rounding law covers one chain of operations, not a loop that feeds its results back in.** `AlgebraicPathClosure`
  over `FloatingMinPlus<double>` shows it, on weights where some cycles cost exactly 0 and none is negative, so its
  stated condition holds. With true distances below 10 its largest error was 1.1e-9 at 20 points, 3.8 at 40 and 1.3e10 at
  60. So a loop of that kind states a condition of its own for rounding types. Here it is that no single edge improves a
  path, and the error then stays near 1e-16. A test for a negative cycle also needs exact numbers: with doubles, a cycle
  that costs 0 can come out just below it.
- **A law test uses values that could break the law.** `SemiringLawTests` tries `PlusTimes<double>` on -1.5, 0, 0.25, 1
  and 6. Nothing rounds, so none of the 125 triples can fail. On 0.1, 0.2, 0.3, 0.7 and 1.1, 59 of the 125 break a law.
- **Each decision in arithmetic is a part of its own, on the operation and not on the number.** How a value is stored
  and its scale belong to the value. Rounding, overflow, division by zero, the type of the running total and multiplying
  and adding in one step belong to the operation. Two parts of a program can then round differently and still exchange
  values. C#'s own operator interfaces are the small traits here. Each decision starts with at least two settings, so
  §21.9 needs no exception.
- **A number type says what happens at its limits**: overflow, rounding and division by zero. A conversion says what
  it keeps: the exact value, a rounded one, a limited one, or a refusal.
- **The running total may have another type than the items.** A sum of small integers needs a wider total.
- **Each computation picks its own number type.** The library has no single one. An index stays an `int`.

The full split costs nothing. In a fixed-point dot product, scale, rounding and overflow as three separate struct parts
compile to 128 bytes against 128 by hand (round down, wrap around), and to 377 against 371 (round to the nearest, stop at
the limit), with no call left in either. This ends the rule of 2026-12-06 that a framework for arithmetic policies waits
until a proof needs one: proof E needs it.

### Putting parts together

- **Nesting has a limit.** The .NET 10 compiler merged 20 struct strategies nested in each other into one piece of code.
  At 21 it left calls. A strategy that is a class was never merged, not even one level deep. The deepest nesting of
  types in the library today is 5. A strategy that runs inside a loop is therefore a struct, and each proof records how
  deep its composition is.
- **A decision that two parts share is made once.** The other part derives it. `SemiringPathSearch` does this: the order
  of its queue comes from the semiring through `SemiringOrder`. Two parts that each take the order can be given
  different ones, and the answer is then wrong without an error.
- **An order known when the code is written is a type parameter.** 25 files take an `IComparer` while running. That form
  stays for an order that is known only then.
- **A choice made while running is made once, before the loop**, from a short list of named compositions that are
  already compiled. Compiling every combination is not possible: five, four and five settings already make 100.

These figures come from small programs built for the test on 2026-12-24. They count bytes and calls, not time.

### Guarantees carried by types

Establish a guarantee at the first point where it can be established, keep it in a type for as long as it is true, and
let everything after rely on it. §21.7's three ways of holding one stay: the representation cannot break it, a check
established it, or the caller promises it.

| Make a type when | Keep an ordinary check when |
| --- | --- |
| Two meanings can be confused: units, identities, coordinate systems | It relates the arguments of one call |
| The value has a law of its own and is used in several places | Something outside can change it: an open file, an index into a list that shrinks |
| The check is expensive and its result stays true: sorted, acyclic | It is only known while running, such as the size of a loaded matrix; one checked type then holds it |
| Two values have a law together, such as low ≤ high, and travel together | It is one of many independent yes-or-no states |

Too far looks like this: a type for each combination of properties, a wrapper that adds no law or meaning, or a
measured growth in generated code. Then share one plain computation underneath and keep the types at the edges.

**One value is one quantity.** A type that keeps one value as two fields, of which only one ever counts, is rebuilt
(N165). `Cardinal` is the first case: a finite count or a beth index becomes one position in the order of sizes, an
`Ordinal`. Where the cases share no quantity, as in a formula, they are a closed set of cases (N167).

Two traps:
- **C# makes a struct without calling its constructor**, as `default` and in every new array. Fourteen public
  structs had a default value that their own constructors refuse and nothing reported. Nine were repaired in `07f150691`
  in two ways: the value is stored less its smallest, so the default is the smallest legal one, as `Rational` does with
  its denominator; or using the default says that nothing was set. The other five were repaired in `68fcaa4e0`.
- **A valid input does not make every operation on it safe.** The midpoint of the widest range of doubles overflows if
  it is computed from the width.

### The finished architecture document (2026-12-25)

The owner carried the discussion on, and it ended with a document (`DSA-Architecture-and-Design`, revision 2.0), 192
rules and a review of what they missed. It was written against `ee592022f`, before batches 1 to 4. This is what each
part of it changes here. Where each rule lives is on nomos's side, in `docs/corpus/nomos-dsa-architecture-rules.md`.

| What it asks | Decided |
| --- | --- |
| Five roots: Values, Products, Sums, Functions, Recursion | **Not taken over.** The eight roots of batch 4 stay. Relations, Operations, Transformations and Transitions would all move under Functions. Every path gets longer and no two things come closer, which the document's own rule on long chains argues against. Sums waits for the union types of C#. |
| A family graph in place of the tier matrix; a family owns contract, operations and versions | Done in batches 1 and 4. |
| A DAG must not claim unique ancestry | It still did, on the page of specialization matrices. **Repaired.** Each refinement now runs an instance that the general form takes and the special one refuses (`RefinementSeparations`). A sentence alone no longer passes. |
| A refinement keeps what its parent answers | Queue and Stack give operations up, so they are no refinements of Deque. They are now a **restriction**, a kind of its own: fewer operations and one more law. |
| At least one version really built from its parent, and usable steps between | Taken over. It is the outcome above, and proofs A to J showed it. |
| Pilots: graph to tree, weighted step, range aggregation, numbers, meld, sorted views, two-stage specialization | The first four are proofs A, B, C and E. Meld is `MeldableHeap`. Open: the sorted view with a kept answer, below. A specialization in two stages is done. |
| Generated strategies, where generics cannot express the special form | Taken over, but **no generator holds an algorithm**. The general form is run on formulas in the place of numbers, and what it did is written down as code. So there is one algorithm, and a test compares the written files with a new run. The first are transforms of 8 and 16 values |
| Incremental computing as a dimension of its own, in all three projects | Taken over. *What is kept* and *when it is brought up to date* are declared since proof C, and batch 6 asks the same over a graph. |
| A record with producer, build and scope for every claim | Taken over for what a program writes. **Not by hand**: a record that somebody types drifts from the code as a sentence does (N146). A test run files it (nomos P548 and P614). |
| Reflection | xvpe builds it. Here only the first rule applies: a generated page is compared with the code, which the page tests do. |
| Other languages and proof assistants | C# stays the first language, and the base needs no other tool. A port lives outside of this repository and names the concept it is a port of. |

### What is done

Batches 1, 2 and 4 are finished, and most of 5 and 6. The rules they led to are in
[ARCHITECTURE.md](ARCHITECTURE.md), and the full record of each is in git (*Archive* in [DOCUMENTS.md](DOCUMENTS.md)).

| Batch | What it did |
| --- | --- |
| 1. Take down the walls | One check for cycles between families in place of the tier matrix. |
| 2. Prove each idea first | Ten proofs, A to J. Each named type is in the library, with the dedicated version beside it. |
| 4. Move one family at a time | Every family is in the new tree. A loop is in the library once, and what makes a special case is read from the compiled code. |
| 5. Domains, views and measurement | Quantities, units and laws (§13.17); one flow network; `UnitInterval`; places, moves and extents of a board; four lifecycles with a type for each state; strategy dimensions declared by family. |
| 6. Derivations that run | Each special case built once from its general case; folds of a binary tree, stretches with a given sum, walks along a line and assisted folds worked out from the general form; results known without work; kept folds over a graph that changes; one derivative; contracts open to an outside provider. |

### What is open

**Batch 3, make nomos see it.** This one is nomos's to build.

- One graph of relationships, compared with the code. DSA already declares 13 kinds (`RelationshipKind`). Missing
  are *provides*, *establishes*, *preserves*, *keeps results of*, *maintains* and *verified by*. The compiler
  supplies the observed side: calls, type arguments and construction.
- Rules N147 to N172, tried first on the proofs, each with a case that must fail.
- Each law records how strongly it is supported: stated, tried on examples, tried on generated cases, tried on
  every case of a finite domain, proved, or refuted. This extends N113.

**Batch 5.**

- **Types for places where two could be confused:** points of the plane, the steps of the triangular lattice and the wires
  of a circuit.
- **The formulas of the domains use proof H's description,** starting with those that already have two uses, such as
  evaluating and differentiating.
- **A type for each state of a lifecycle,** wherever the library has one: opened and closed, building and built. C# cannot
  stop a caller from keeping the object in its old state, so the old one refuses to be used and a test shows it.
- **Generate the views** named under *The tree*.
- **Tree benchmarks** time construction, traversal, conversion and output separately.

**Batch 6.** A special program is worked out from the general one, and both stay.

- **The same walks over other graphs.** A line with a given set of steps is left for 279 and 983 (139, 322 and 377 are
  done), then a grid (62, 63, 64, 120, 931), and a longest step that is not known before the run.
- **Stretches with a given sum** (`StretchSum`) for 325, 525, 930, 974 and 1248.
- **The same generator for programs of a fixed size:** comparison sorts of a given length, small matrices, and heaps of a
  given arity.
- **Keep the results of recurrences** whose states are found on the way. This is the next larger step after the kept fold.

The timings these batches owe are with the others, under *Measurements* in
[IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#measurements).

### How progress is counted

Four counts, never merged into one score: steps built from their parent; steps usable on their own; parts swapped
in a test; and composed versions compared with a dedicated one. The number of configurations does not count.

### Where AI fits

A rule that asks for a statement is worth having when something compares the statement with the code. Otherwise it
always passes. Every such rule works in three steps:

1. **Draft.** nomos reports what is missing. The coding agent working on the repository writes it in a
   form that names real types, never as a comment. Whether that is typed code or a file beside the code is decided
   in `P545` on nomos's board.
2. **Check.** nomos compares the draft with calls, type arguments, tests or a swapped part. A draft that nothing
   confirms is reported as unconfirmed and satisfies no rule. A confirmation lapses when the code it rests on
   changes.
3. **Judge.** What code cannot show, such as whether a name fits or an abstraction earns its place, goes to a
   model under nomos's record OD-ANALYSIS-023: five independent answers, at least four agreeing, reported for
   review and never blocking. The judge is not the model that wrote the draft.

A person approves anything that loosens a rule. A kind of judgement may move up from *review* to *advice* only
after people have marked at least 40 of its findings, and it agreed with them at least 90% of the time.

What exists in nomos: the model connections, consent for what may be sent to a model, and one judged check
(whether names show where code lives). What is missing: marking findings right or wrong
(`P245-A-FINDING-CANNOT-BE-LABELLED-AND-NO-LABEL-IS-READ`, ready to start) and the drafting step (N155).

### What the owner decided about the large changes

The review had recommended smaller versions of seven proposals. On 2026-12-24 the owner answered: "What I don't agree
with is your rejection of the large architectural changes", and then: "I largely agree with direction the discussion I
had I just wanted you to help find potential problems be and ChatGPT didn't catch and refine the implementation plan or
ways to improve it". So the plan follows the discussion, and the problems found that day are worked into the sections
above. The numbers are the ones the owner was given, and xvpe's program uses the same ones.

| # | The discussion proposes | Now | What was added |
| --- | --- | --- | --- |
| 1 | Dissolve xvpe's tiers | Yes, in xvpe's step 5 | The new check asks three questions: what a crate reaches, what it is for, and where its family stands. Machine resources alone account for 3 of the 15 directions the tiers refuse |
| 2 | Rename xvpe's `mechanisms/` to `operational/` | Not needed. Step 5 empties the folder | |
| 3 | About forty small number traits, and one type parameter for each arithmetic decision | Yes, proof E | Laws have a strength, and the decisions sit on the operation and not on the number |
| 4 | A general `Refined<T, Property>` type, and types for lifecycle states everywhere | Yes. The first is `Verified<TValue, TProperty>` from proof F, the second is in batch 5 | `Verified` checks and does not copy |
| 5 | Describe every component along thirteen dimensions | Yes, batch 4 | Drafted and compared with the code, never kept up by hand |
| 6 | Build the 110 rules about one pattern | Start with the patterns the code already uses, found from its structure. The others follow when code uses them | |
| 7 | Formulas as data, automatic rewriting and a category theory framework | Yes, proofs G to J | Shapes say where names are bound, and a rewrite respects the strength of its law |

One departure from the discussion follows from the folder tree the owner approved: there is no top level of values, products, sums,
functions and recursion. About 87% of the general library would sit under functions, so that level would tell a reader
nothing.
