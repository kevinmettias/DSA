# What this repository asks of nomos

Checks and repairs that DSA asks nomos for, N1 to N172. nomos builds them on its own board, and cites them by these
numbers, so a number is never used twice. An entry goes when nomos has built it and this repository runs it. What the
rules of the finished discussion became is on nomos's side, in its `docs/corpus/nomos-dsa-architecture-rules.md`.

Read one entry, not the file: `grep -n -A30 '^- \*\*N135\.' NOMOS-REQUESTS.md`.

Navigation: [DOCUMENTS.md](DOCUMENTS.md) · open work: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md).

## Nomos tooling issues, for Nomos's own track (recorded 2026-12-08)

Found while linting Program S and recorded at the owner's direction for Nomos's separate development
(the standards repository keeps its own work ledger, which this repository does not edit). DSA keeps its
valid C# as it is; each issue is Nomos's to fix. Observed with Nomos at `8747db1c`, `check.exe` built from
`./cmd/check`; DSA targets net10.0, whose default language version is C# 14.

- **N1. The C# grammar cannot read current C#, so five DSA files are unread.** Nomos parses C# with
  `github.com/tree-sitter/tree-sitter-c-sharp` v0.23.5 and refuses any tree with an ERROR node
  (`csharpsource.Parse_CSharp`). Three constructs fail, each valid C#:

  | Construct (language version) | DSA file and line | v0.23.5 | v0.24.0 |
  | --- | --- | --- | --- |
  | `allows ref struct` anti-constraint (C# 13) | `Relations/Graphs/ICursorChildren.cs:11`, `Relations/Graphs/Acyclic/Forests/Trees/Reducing/SweepReduce.cs:27`, `Benchmarks/StrategySwaps/BinaryTreeFoldForms.cs:63, 162, 180` | ERROR at `allows` | ERROR at `allows` |
  | null-conditional assignment, `a?.Next = b` (C# 14) | `LeetCode.Solutions/FlattenAMultilevelDoublyLinkedList/MultilevelListNotation.cs:53` | ERROR | reads |
  | list-pattern slice with a subpattern, `[x, .. var rest]` (C# 11) | `LeetCode.Solutions/ParseLispExpression/ParseLispExpressionPromise.cs:174`, `Relations/Graphs/Acyclic/Forests/Trees/Proofs/DefaultLogic.cs` (added 2026-12-23) | ERROR, MISSING | reads |

  Minimal reproductions, each checked against both grammar versions:

      interface ICursor { }
      interface IView<TCursor> where TCursor : ICursor, allows ref struct { }
      interface IAlone<TCursor> where TCursor : allows ref struct { }

      class Node { public Node? Next; }
      static class A { static void M(Node? a, Node b) { a?.Next = b; } }

      static class B { static string M(string s) => s is ['-', .. var rest] ? rest : s; }

  The anti-constraint is load-bearing, not incidental: `HashedChildrenCursor` and the fold-form views
  `Heights` and `Sizes` are ref structs used as those type arguments, so removing it does not compile. A
  remedy, prototyped outside both repositories: upgrade to v0.24.0 for the second and third constructs, and
  for the first blank `, allows ref struct` to spaces of the same length before parsing, as
  `primary_Branch` already blanks inactive preprocessor branches; with the grammar at v0.23.5 that made all
  three DSA files parse, offsets unchanged. The standalone form (`where T : allows ref struct`) still
  fails under that blanking and needs its own rule or grammar support.
- **N2. Parse failure is not coverage failure, and the whole-tree refusal is right.** `check-test-coverage`
  over the tree reports `could not read` for the five files and `REFUSING TO JUDGE`, exit 2 - an explicit
  incomplete result, which DSA records as "repository-wide coverage not established" (ARCHITECTURE §21.5),
  not as a coverage defect in those files.
- **N3. A scoped coverage run gives findings without saying its corpus is partial.** Given a directory and
  its tests (for example the heaps and their tests: 38 files judged, 55 findings), the check attributes only
  against the test files passed and prints no notice that the rest of the tree was not consulted - the very
  inference the whole-tree refusal declines to make. It should say that the corpus is partial, or refuse
  in the same way.
- **N4. A per-file check with one unreadable file in a batch exits 0 with an empty findings array.** For
  example `check-function-size --json` over `ICursorChildren.cs` and `IChildCursor.cs`, strict mode: exit 0,
  stdout `[]`, the skipped file reported only on stderr ("1 file(s) failed to parse"). A consumer of the
  JSON or the exit code reads that as clean. When every file fails, the check does say `LOOKED AT NOTHING`
  and exit 2; a partly read batch should be marked incomplete in the machine-readable result too.
- **N5. Constructor names are counted as a shared prefix.** `check-responsibility-extraction` counts a class
  and its constructors as declarations sharing a name prefix, so any class with two constructors trips it.
  Waived per file with that reason (`BinarySearchTree`, `LeftLeaningRedBlackTree`, `OrderStatisticTreap`,
  `SegmentTree`, `FenwickTree`, `SumFenwickTree`, `SumSegmentTree`).
- **N6. Effective accessibility ignores an enclosing private type.** `check-test-coverage` treats public
  members of a private nested class (`Walk.Top` and `Walk.Push` in `FoldIteration`) as public promises,
  though nothing outside the file can reach them. Waived for `FoldIteration.cs`.
- **N7. A guarded `default!` in a `Try` method is not understood.** `check-presumption` flags the `out`
  value a `TryGetMinimum`, `TryGetMaximum`, `TryPeek` or `TryPop` writes when it returns false - the BCL's
  `TryGetValue` contract - and a `ChildIn(slot)!` read only under `HasChildIn(slot)`. Waived for the five
  ordered sets, `BinaryHeap`, `ComposedHeap` and `BinarySlotFold`.
- **N8. A cursor that is mutable by contract looks like an accidentally mutable value object.**
  `check-mutable-struct` flags `OrderedFrameCursor`, a struct whose `TryNext` advances it in place because
  `IFrameCursor` requires that (C1). It should tell a value type that implements a cursor or enumerator
  contract from one that only happens to be mutable. Waived for `OrderedFrameCursor.cs`.
- **N9. A comment inside a constants-only type counts as a member.** `check-constant-placement` exempts a type
  whose members are all constants (`Is_Constants_Holder`, set when `Other_Member_Count` is 0), but the C# front
  end counts every named child of the type's body (`csharp_Nature_Members`), and tree-sitter's `comment` nodes
  are named. So a constants holder whose constants carry `///` documentation is judged a type "about something
  else" and told to move its constants to a type of their own - the type they are in. Minimal reproduction:
  `internal static class C { /// <summary>A.</summary>
  public const string A = "a"; }` is reported, and
  the same class without the comment is not. Observed at Nomos `8747db1c` on `LawGeneratorConstants`
  (phase 5's P5.2); waived for that file. Remedy: skip `comment` nodes when counting members.

- **N10. `check-dependency-direction` cannot see intra-assembly namespace layering — the C# unit is the
  assembly, not a namespace prefix (requested 2026-12-22).** DSA's tier rule (ARCHITECTURE §17.2:
  `DataStructures/` must not read `Algorithms/`) is inside one assembly, `DSAExperimentation.csproj`, so the
  check — whose C# unit is the assembly — judges DSA as 4 units (the 4 `.csproj` files) and reports no
  intra-assembly edge. DSA enforces the rule itself in `Architecture/LayeringTests.cs`,
  `Tier5WitnessTests.cs` and `RepositoryFiles.cs`. The generalization: a namespace-prefix unit resolution in
  the C# language strategy (`language-strategies/csharplang`), so a repository declares its `tiers` as
  namespace prefixes (`…DataStructures`, `…Algorithms`) and an upward `using` or type reference inside one
  assembly is reported. The check's own "tiers are declared, never guessed" design already fits; only the
  unit granularity is missing. Caveat a port to DSA must respect: the rule is not purely path-based — §13.5
  sanctions upward references (a type composing an `Algorithms/` engine moves up to it; `Associative/Intervals`
  reads `Products/Sequences/Searching`), so a `tiers` block needs the same escape DSA's own tests already
  use, `suppressions.json` or a declared sanctioned-upward-edge list.

- **N11. No check ties a C# namespace to its folder path (requested 2026-12-22).** DSA's rule that namespaces
  mirror the physical path (ARCHITECTURE §13.1) is enforced by reading the repository as text in
  `RepositoryFiles.cs`. It is general, mechanical and near-zero-config for any C# repository that follows the
  convention, and Nomos has no check for it. A `check-namespace-mirrors-path` (parse each type's namespace,
  compare it to its path under a declared root) would let DSA drop the bespoke text reader and let other
  repositories opt in.

- **N12. No check detects a contract answered by more than one shape — the fact that moves a shape-owned
  contract into `Capabilities/` (requested 2026-12-22).** DSA's `Capabilities/` folder is defined emergently
  ("a question several shapes answer, since no one shape owns it", ARCHITECTURE §13) and it moves when a second
  implementation arrives: `IPrefixMap`/`IPrefixSet` left `Tries/` for `Capabilities/Prefixes/` the moment a
  tree-less implementation existed. A `check-cross-shape-capability` would declare regions in `standards.json`
  (the shape folders against the capability region) and flag an interface declared inside one shape folder that
  is implemented by types in a different shape, or in two or more: it is a capability, not a shape-owned
  contract. It would have caught the prefix case before the manual move, and it surfaces the map fragmentation
  (`IVertexMap : IPropertyMap` across `Graphs/Properties` to `Capabilities/Properties`) as a cross-boundary
  edge. It is the mechanical form of "no one shape owns it".

- **N13. No check enforces "a folder is a contract, a subfolder refines it" (requested 2026-12-22).** DSA's rule
  that a type must not implement or derive a contract declared in a folder beneath its own (ARCHITECTURE §13's
  `DepthLayoutTests`) is hand-rolled as a test. A `check-depth-refinement` (a type in folder `F` must not
  implement an interface declared in a subfolder of `F`) is general and mechanical, opt-in via declared regions,
  like `check-cross-shape-capability` and `check-sibling-symmetry`.

- **N14. No check requires a capability interface to state its law (requested 2026-12-22).** The repo's contracts
  are members plus laws, and §21.10 says an interface earns its place when it adds a law — but Nomos judges only
  placement and dependency, never the law, so a vacuous contract (a binary operation with no law, the `IMagma`
  Program U's U1 forbids) would pass every check. A `check-contract-law-statement` (advisory): every interface
  must carry a doc comment stating its law, and an empty interface — a refinement tier such as `IDagTopology`,
  or a phantom witness — must name the law it adds. It is the mechanical form of "no law, no contract", and the
  one check that reads prose rather than structure.

The structural-organization ruling (Program V, 2026-12-22) adds seven more, N15–N21, each the mechanical
form of one of its rules. They share N10–N14's generalization principle: the check is the concept
(language-agnostic, per-language strategies), and everything repository-specific — the Value-witness/Reference-object
roles, the empirical register, the subject and field vocabularies, the tier prefixes — is declared, never
guessed, so the same checks serve xvpe and its ecosystem.

- **N15. No check requires a value witness to be a struct — the zero-cost rule (requested 2026-12-22).**
  The hybrid splits contracts into Value witness (composable, zero-cost) and Reference object (computed-over), but nothing
  enforces the zero-cost half: a value-witness contract implemented by a class silently reintroduces virtual
  dispatch in a hot loop (§8, L5's trie). A `check-witness-struct`: a type implementing a declared value-witness
  contract must be a struct (C#) / a zero-sized or `#[repr(transparent)]` type (Rust), never a class that
  boxes. Which contracts are value-witness is declared, not hardcoded.
- **N16. No check separates empirical facts from structural properties (requested 2026-12-22).** Rule 6 files a
  *contingent* property (measured, could be otherwise) in a separate empirical register and a *necessary*
  property (provable) with the structure, but nothing enforces the boundary: structural code could hardcode a
  measured constant, or the empirical register could be read by the primitives. A `check-empirical-separation`
  (a layer-direction check between the declared empirical register and the structural trees, plus "no measured
  constant in structural code"): the world's properties — constants, configurations, instantiation claims —
  live only in the empirical register. It is the config/data-vs-logic split, declared per repository.
- **N17. No check enforces one primary home per subject (requested 2026-12-22).** N12 catches a contract answered
  across shapes, but not a *subject* split across two top-level trees — `NumberTheory` under both
  `Domain/Mathematics/` and `Algorithms/`, the flaky division the plan dissolves. A `check-primary-home` (or
  `check-no-duplicate-subject`): a declared subject may appear in exactly one tree, and a second placement of
  the same storage is a violation. The subject vocabulary is declared per repository.
- **N18. No check requires a cross-structure re-presentation to be declared (requested 2026-12-22).** Rule 7 makes
  the folder tree the primary spine and every alternative — an alternative implementation, representation,
  foundation, duality — a declared relationship, but nothing requires the declaration, so a raw adaptation or a
  forced inheritance can stand in for `SetAsDiscreteCategory` or a role adapter. A `check-alternative-declared`:
  a type that re-presents another type as a different contract must do so through a declared witness (attribute
  or naming convention), never a raw adaptation or an inheritance used to fake a cross-cutting relation.
- **N19. No check forbids a field or subject name as a folder, file or type name (requested 2026-12-22; extended
  2026-12-23).** Rule 4 makes a field name provenance (a concept-index source tag), never a folder, and the
  2026-12-23 structural-naming ruling extends the same to a file name and a type name. Nothing stops
  `NumberTheory/` or `Geometry/` from being recreated as a folder, and nothing stops `PhilosophicalLogics.cs`
  or `QuantumFoundations` from being recreated as a file or type name — the syllabus-shaped tree the plan
  dissolves. A `check-field-provenance`: a folder name, a file name, or a type name must not be a declared
  field/subject name; field provenance goes in attributes/concept-index metadata, not paths, file names, or
  type names. The field/subject vocabulary is declared per repository. It is the name-grain form of the
  responsibility axis — a file or type is named for its structural role (a contract, a witness, an engine or an
  interpretation), never the subject it came from.
- **N20. No check requires a cost dependency to be stated (requested 2026-12-22).** §8's "performance independence
  is the dangerous one" says a type whose complexity guarantee depends on a representation's cost must say so
  (as `Heap` cross-references `HeapArray`'s O(1)), but nothing enforces it. A `check-cost-dependency` (advisory,
  doc-comment): a type whose documented complexity names another type's cost must carry that cross-reference.
  It generalizes unchanged.
- **N21. No check ties a declared strategy-surface dimension to a value-witness contract (requested 2026-12-22).** The
  hybrid's guard is "every declared dimension is a value-witness contract, and every value-witness contract is a
  declared dimension", but the two declarations are independent, so a composable contract can silently slip out
  of the specialization machinery. A `check-dimension-completeness`: the strategy-surface declarations and the
  declared value-witness contracts must coincide.

- **N22. No check enforces sibling independence — rule 2 (requested 2026-12-22).** Declared peer folders must not
  depend on each other's subject except through a declared composition or witness, but nothing stops a sibling
  from reading another sibling's subject directly. A `check-sibling-independence` (a dependency-direction check
  among a declared peer group): siblings are separate axes that meet only through a deeper node that composes
  them. It is the precise form of the `check-sibling-symmetry` note in O6.
- **N23. No check enforces contract-implementer co-location — rule 3 (requested 2026-12-22).** N12/N13 check the
  negative placement (a contract answered across shapes is a capability; a type must not implement a subfolder's
  contract), but not the positive one: an interface and its implementations must co-locate, the interface at one
  level and a folder for it holding the implementers (the `PriorityQueues`/`MinHeapOrder` shape). A
  `check-contract-co-location`: a type's implementations live beside the interface they satisfy.
- **N24. No check forbids composing a reference-object contract into a generic structure — the hybrid's reverse (requested
  2026-12-22).** N15 checks that a value witness is a struct; the other direction is unenforced — a declared
  reference-object contract (computed-over, virtual-dispatch fine) must not be a type parameter of a hot generic structure,
  where it would dispatch in a loop. A `check-object-not-composed`: a declared reference-object contract must not appear as
  a type argument to a generic structure/template. Composed-into and computed-over are not interchangeable.
- **N25. No check requires a witness to be a value — functional design (requested 2026-12-22).** N15 says struct,
  but not stateless-and-immutable: a witness with mutable fields or reference-identity semantics is a value
  pretending to be a holder. A `check-value-witness`: a witness/representation must be an immutable value type
  with value equality. It is the functional-design property xvpe's goal needs most (the Rust `Copy`/no-`Cell`
  discipline).
- **N26. No check enforces composition over inheritance (requested 2026-12-22).** N18 says a cross-structure
  re-presentation must be declared; this is broader — a cross-cutting relation must use a witness (composition),
  not inheritance, with inheritance reserved for genuine refinement along the spine. A
  `check-composition-over-inheritance`: a type must not subclass to fake a cross-cutting relation. It is the Rust
  `trait`-vs-newtype idiom made into a lint, and generalizes cleanest of the set.

- **N27. No check requires a value-witness type parameter to be constrained as a struct — the precise zero-cost rule
  (requested 2026-12-22).** N15 says the witness is a struct, but the mechanism that actually erases the call is
  the generic structure constraining its type parameter `where T : struct, IValueWitness<T>`; without the
  constraint the JIT can still box. A `check-struct-witness-constraint`: a value-witness contract used as a generic
  type parameter must be constrained as a struct (C#) / a value generic (Rust).
- **N28. No check enforces interface segregation — one contract, one capability (requested 2026-12-22).** A
  contract is a single capability with a single law, but nothing stops a grab-bag interface of unrelated members
  (no one law to state). A `check-interface-segregation`: a contract's members must be tied by a single stated law;
  a grab-bag is a violation. The Interface Segregation Principle as a lint, generalizes unchanged.
- **N29. No check requires a contract to state its cost obligation (requested 2026-12-22).** §21.10 says a contract
  is operations + laws + cost obligations, but N14 checks the law only. A `check-cost-obligation`: a contract's doc
  comment must state its cost obligation (the complexity a consumer may assume), completing N14 (law) and N20
  (cross-type cost dependency).

- **N30. No check requires a contract's laws to be mutation-tested (requested 2026-12-22).** N14 checks that a
  contract states its law; nothing checks that the law is tested. DSA's discipline is "a mutation of each law is
  killed", and a law suite is the test that asserts each law and fails when one is mutated. A `check-law-suite`:
  every contract with laws has a law suite that mutation-tests them. It is the mechanical form of "laws are
  tested, not just stated", and generalizes to property-based invariant tests.

Two more are worth naming but may be too semantic for a lint:

- `check-relationship-declared` — every cross-structure relationship (Refinement, Composition, Representation,
  EquivalentTo, DualOf) must be declared in the concept index, not just implied by the code. The deep form of
  rule 7, but it requires inferring relationships from code; DSA's Learning project already holds a completeness
  test for it.
- `check-empirical-constant-locality` — the "no measured constant in structural code" half of N16, split out so a
  magic-number scan can run even without the full layer check.

Nomos's Rust strategy (for xvpe) will want the same checks in their Rust forms — `check-repr-transparent` (a
zero-cost wrapper is `#[repr(transparent)]`, the Rust form of N15/N27), `check-unsafe-scoped` (unsafe is scoped
and documented), and `check-no-boxing` (a zero-cost abstraction does not box where a ZST or newtype suffices) —
recorded here so the xvpe port does not re-derive them.

The purity/effect axis (for xvpe's subsystems, graphics and UI, and any stateful domain — requested
2026-12-22). The structural checks above were developed for pure, stateless content; stateful domains add a
second axis. The principle that carries purity into them — split every system into a pure structural core
(state carrier + transition morphism + invariant law) and an injected effectful shell (the machine: IO, GPU,
clock, randomness, FFI); the transition is pure, the effect is injected — is §17.6c, §21.5's determinism kinds
and §21.8's portability tiers, generalized from prose into checks:

- **N31. No check requires effects to be injected (requested 2026-12-22).** A computation's pure decision logic
  must not hardcode the machine — IO, GPU, clock, randomness, FFI; the effect is injected as a parameter or
  capability. A `check-effect-injection`: a pure function must not reach the machine; the shell is passed in.
  This is §17.6c's "nothing below the harness touches the machine", generalized to every effectful domain.
- **N32. No check requires a stateful type to state its invariant (requested 2026-12-22).** A pure contract's law
  is an equation; a stateful type's law is an invariant — a predicate holding at all times over its mutable
  state. A `check-state-invariant`: a type with mutable state must state the invariant its operations preserve.
  It is the stateful analog of N14.
- **N33. No check requires a lifecycle law to be stated (requested 2026-12-22).** A type with a lifecycle (init,
  dispose, acquire, release) has laws the pure content never needed — no use-before-init, no use-after-dispose.
  A `check-lifecycle-law`: a type with a lifecycle states and enforces its lifecycle law. Resource safety as a
  stated law.
- **N34. No check requires determinism to be declared (requested 2026-12-22).** A computation can be deterministic
  in result, solution, event order or representation (§21.5), but nothing says which it claims. A
  `check-determinism-declared`: a computation declares its determinism kind, never assumed.
- **N35. No check requires an effect to state its law (requested 2026-12-22).** A pure operation's law is
  associativity or distributivity; an effect's law is idempotence, transactionality or repeatability. A
  `check-effect-law`: an effect or transition states which of these it satisfies.
- **N36. No check requires impurity to be localized (requested 2026-12-22).** Impure operations (unsafe, IO,
  mutation, FFI) must be localized to a declared boundary, not scattered through the pure core. A
  `check-impurity-localized`: impure operations live at a declared shell; it is the general form of the Rust
  `check-unsafe-scoped` noted above.
- **N37. No check separates command from query (requested 2026-12-22).** A stateful system's pure half — the
  query/decision, a function of state — must be separated from its impure half — the command/effect, a mutation
  or side effect. A `check-command-query-separated`: the transition is pure, the effect is injected.

The three levels — same function, different algorithms; same structure, different representations; different
foundations, mutual grounding — extend to stateful contexts with one nuance: in a pure context the "same" is an
equation, in a stateful context it is observable behavior plus invariant (N32), the internal state free to
differ. Three checks:

- **N38. No check requires alternative algorithms to declare their shared contract (requested 2026-12-22).** A set
  of algorithms computing the same function — a scheduler's strategies, a compressor's variants — must declare the
  contract they all satisfy and be recorded as `AlternativeImplementation`, never silently duplicated. A
  `check-alternative-algorithm`: same observable result and invariant, the internal state free to differ.
- **N39. No check requires alternative representations to declare their shared structure (requested 2026-12-22).**
  A structure with several representations — a scene graph as tree/array/BVH, a widget as
  retained/immediate/declarative, a buffer as ring/block-list/arena — must declare the one contract they witness
  (the `Representation` kind), not parallel unlinked types. A `check-alternative-representation`: one structure,
  several witnesses, declared.
- **N40. No check requires a model of state, effect or concurrency to be co-fundamental (requested 2026-12-22).**
  The stateful "foundations" are the models of state (mutable ↔ immutable+persistence ↔ state-as-value), effect
  (direct ↔ value ↔ monad ↔ actor-message ↔ event-stream), concurrency (thread+mutex ↔ actor ↔ CSP ↔ STM ↔
  dataflow) and rendering (retained ↔ immediate ↔ declarative ↔ ECS), and they ground one another, so none is
  primary. A `check-model-equivalence`: a model is a co-fundamental root, and its grounding to another model is a
  declared equivalence (`EquivalentTo`, a witness like `MutableAsPersistent`), never a forced hierarchy and never
  a re-implementation.

- **N41. No check requires a specialization to declare its rung (requested 2026-12-22).** §21.10's eight-rung
  frontier (runtime-composed → static → bound → closed → specialized → problem-minimal → hardware-specific)
  assigns each template and each configuration a rung, and a template's rung need not equal its configuration's,
  but nothing requires either to declare it. A `check-rung-declared`: a type that specializes must say which rung
  it stands on. It generalizes to "a specialization declares how far it is specialized".
- **N42. No check requires a template to declare its dimensions (requested 2026-12-22).** A template declares which
  dimensions — identity, topology, arity, child order, storage, balance, access, algebra, workspace, execution —
  it leaves open, binds or eliminates ("binding is not eliminating"), but nothing checks that it declares them, so
  a silently bound dimension goes unflagged. A `check-dimension-declared`: a template states its own
  open/bound/eliminated state per dimension. It is distinct from N21, which checks the set of dimensions against
  the set of value-witness contracts; this checks each template's declaration.
- **N43. No check requires a configuration to link to its template (requested 2026-12-22).** Contract, template,
  configuration, specialization and experiment are five different entities, and a closed configuration must name
  its template and select a realization for every open or bound dimension, but nothing checks the link, so a
  configuration can silently diverge. A `check-configuration-links-template`: a configuration names its template
  and realizes its dimensions.
- **N44. No check requires a specialization to be declared (requested 2026-12-22).** §21.10's frontier is a graph,
  not a ladder: a specialized form must be linked to its general form, declaring which dimensions it binds or
  eliminates, but a silent copy of a general form with a dimension bound is the classic un-declared specialization.
  A `check-specialization-declared`: a specialized form links to its general form and declares what it bound. It
  is the strategy-surface form of N38/N39, and the one that generalizes cleanest — "a specialization is declared,
  not a silent copy" — to xvpe's generic-versus-specialized Rust impls.
- **N45. No check requires a refinement to add a law (requested 2026-12-22).** N14 covers the empty-interface case
  ("name the law it adds"); the non-empty case is unlit — a refinement (interface extension) must add a law or an
  operation, not just re-declare members. A `check-refinement-adds-law`: a refinement adds a law or operation; a
  phantom tier that only re-declares is the same defect N14 catches for empty interfaces.

- **N46. No check requires the specialization matrix's cells to be recorded (requested 2026-12-22).** §21.10 records
  representation and algorithm specialization as independent axes in a matrix whose legal cells are each configured
  or recorded "not yet configured", but nothing checks the matrix, so a silent unrecorded cell goes unflagged. A
  `check-matrix-completeness`: every legal cell of a declared representation×algorithm matrix is recorded.
- **N47. No check forbids a no-op dimension (requested 2026-12-22).** §21.10 says no library type is made to
  implement common dimension interfaces — a dedicated structure declares a dimension "not applicable" rather than
  exposing a no-op policy. A `check-no-op-dimension`: a type that implements a dimension interface with all no-op
  members is a violation; "not applicable" is declared, not implemented.
- **N48. No check requires an experiment to declare its arms and hypothesis (requested 2026-12-22).** §21.10's fifth
  entity — the experiment — declares its arms, its hypothesis and its measurement scope (§21.5's P0.6), but nothing
  checks the declaration, so an un-declared experiment passes silently. A `check-experiment-declared`: an
  experiment states its arms, hypothesis and what it measures.

- **N49. No check requires a strategy surface to expose one dimension (requested 2026-12-22).** §21.10 says a
  strategy surface is how one of the dimensions — topology, arity, identity, representation, access, algebra,
  workspace, execution — is exposed, combined and investigated, but nothing stops a surface from bundling several
  axes, which defeats the "independently configurable dimensions" goal. A `check-strategy-surface-scope`: a declared
  strategy surface references exactly one dimension. It is the strategy-surface form of N28's one-capability rule.

- **N50. No check enforces placement by the minimum required contract (requested 2026-12-22).** DSA's
  `AlgorithmTierTests` enforces "an algorithm's folder names the minimum topology guarantee its computation
  requires, read off its generic constraints", hand-rolled as a test because the topology tiers (graph/DAG/tree) are
  DSA-specific. A `check-placement-by-requirement`: a declared per-repo tier vocabulary, and a computation must sit
  at the weakest tier its signature's constraints require, with a declared-precondition escape for what no
  constraint can express. The principle generalizes; the vocabulary is declared, never guessed.
- **N51. No check forbids a witness in the harness (requested 2026-12-22).** DSA's `Tier5WitnessTests` enforces "a
  type implementing a library contract is library code, and a copy sitting in a test or benchmark folder is the
  duplication the tiers exist to remove", hand-rolled because tier 5 is DSA's harness tier. A
  `check-no-witness-in-harness`: a type implementing a declared library contract must not sit in a declared
  test/benchmark/harness region — the same witness written twice because a test and a benchmark cannot see each
  other's copy. The region vocabulary is declared, never guessed.

- **N52. No check detects or declares a derivation — specialization, generalization, or extension (requested
  2026-12-22).** A structure or algorithm that is another with one dimension bound or eliminated (specialization),
  relaxed or opened (generalization), or added (extension) must name the base type and the dimension changed, and
  must not silently re-implement the base's logic. Declaration follows the marker convention (`// specialization-of:
  <Type>`, `// generalization-of: <Type>`, `// extension-of: <Type>`); detection is a structural comparison — two
  types sharing a template shape that differ in a bound dimension — and is the hard half, so a first cut judges only
  declared derivations and a later cut adds the detector. It is the mechanized form of DSA's L5 question ("isn't a
  trie just a specialized tree?") and the umbrella over N38 (AlternativeImplementation), N39 (Representation), N44
  (specialization) and N45 (refinement).

- **N53. No check enforces a repository's declared folder tree (requested 2026-12-22).** The folder rules already
  named (N11 namespace-mirrors-path, N13 depth-refinement, N17 one-primary-home, N19 field-not-a-folder, N23
  contract-co-location) are written as generic conventions, but a repository's folder structure is intent, not
  convention. A `check-declared-tree`: a repository declares its tree — a grammar of allowed paths by
  tier/shape/subject, the depth each level may hold, and the named exceptions — and every file's path is judged
  against that declaration; the placement rules read the declared tree rather than hardcoding one. It is the same
  "declared, never guessed" principle at the file level that `nomos-cap-architecture` already holds at the crate
  level.

- **N54. No check judges whether a folder's depth is earned — each level a refinement or composition, never length
  (requested 2026-12-22).** The folder rules judge organization and even size, but none asks whether a path's depth
  is structurally justified; a tree grows deep "for organization" and no check flags it, and a length threshold is
  the wrong heuristic. A `check-depth-earned`: each folder level is a declared refinement (the subfolder's contract
  strengthens the parent's) or composition (the subfolder combines two parents), read off the declared tree (N53);
  a level that is neither is fake depth. It is the folder-structure form of the structural plan's rule 1 ("deeper
  = more composed"), and the positive complement of N13's negative ("a type must not implement a contract from
  beneath its folder").

- **N55. The tree reveals composition density and extension — a learning map, not just a correct layout (requested
  2026-12-22).** A learning repository's folder tree must make the structural relationships legible, not merely
  correct: a composed structure sits at the depth of its deepest part with its parts visible (composition density
  reads off the depth), and an extension sits visibly linked to its base (the derivation chain reads off the
  neighborhood). Read off the declared tree (N53) and the declared derivations (N52), the check flags a tree that
  is correct but hides its structure — a ring buried in a flat subject folder, a lazy variant filed far from its
  base. Correctness is N53/N54; legibility is N55.
- **N56. No check requires the knowledge model to be complete and legible (requested 2026-12-22).** The folder tree
  is the map a learner navigates; the concept index (§21.4) is the map a tool reads, and it must be as legible —
  every structure's relationships (Refinement, Composition, Representation, EquivalentTo, DualOf) are recorded, so
  the machine-readable graph and the folder tree tell the same story. A `check-concept-index-completeness`: a
  structure with a declared refinement, composition, representation or equivalence relationship must record it in
  the concept index, and a recorded relationship must resolve to real types. Legible for a learner (N55) and
  legible for a tool (N56) are two sides of the same learning-repository purpose.

- **N57. A file holds one subject, so the declared tree can place it — file-splitting as the prerequisite of tree
  organization (requested 2026-12-22).** The declared-tree and legibility rules (N53, N55) assume a file maps to one
  tree position; a file holding multiple types that belong at different positions cannot be placed, and the tree's
  legibility breaks at that file. A `check-one-subject-per-file`: a file holds one primary subject, and types that
  belong to different tree positions are split into their own files. The existing `check-one-public-type` is the
  partial substrate; the new part is that the split is judged *against the declared tree* — a file holding two
  types is fine when they share a position, and a defect only when they do not — so file-splitting and tree
  organization become one rule, not two.

- **N58. No check requires a benchmark result to be a distribution, not a single number (requested 2026-12-22).**
  A recorded result carries variance and percentiles, never one point. A `check-benchmark-distribution`: a benchmark
  documents its variance, latency distribution and percentiles beside the mean (Go: `no-single-run-benchmarks`,
  `variance-reported-with-every-mean-median`, `latency-distribution-reported-not-just-mean`).
- **N59. No check requires statistical significance or effect size (requested 2026-12-22).** A benchmark that
  claims a difference must report the significance *and* the effect size; "it changed" without either is noise. A
  `check-benchmark-significance` (Go: `statistical-significance-required`, `effect-size-reported-alongside-significance`).
- **N60. No check requires strategy-swap benchmarks to share one workload (requested 2026-12-22).** §21.2's
  strategy-swap experiment must hold the workload fixed across strategies, or the comparison is meaningless. A
  `check-benchmark-same-workload` (Go: `strategies-use-the-same-workloads`).
- **N61. No check requires an optimization claim to cite benchmark evidence (requested 2026-12-22).** A change or
  doc claiming a performance win must cite the benchmark that measured it — no optimization claim without evidence.
  A `check-optimization-evidence` (Go: `no-optimization-claim-without-evidence`).
- **N62. No check requires benchmark metadata and environment to be recorded (requested 2026-12-22).** A recorded
  result carries environment, hardware, toolchain and workload — the evidence lifecycle's provenance. A
  `check-benchmark-metadata` (Go: `environment-documented`, `run-metadata`).
- **N63. No check requires a benchmark decision record to record supersession (requested 2026-12-22).** A
  superseded benchmark decision records the reason and its toolchain/hardware revisit trigger. A
  `check-benchmark-supersession` (Go: `supersession-records-the-reason`, `revisit-at-toolchain-bumps`).
- **N64. No check requires a decision record's required fields (requested 2026-12-22).** An architecture decision
  record carries context, decision, rationale, alternatives and consequences; a bare conclusion is not a record. A
  `check-decision-record-fields` (Go: `decision-record-fields`).
- **N65. No check requires real alternatives to be recorded (requested 2026-12-22).** A decision record lists the
  alternatives actually considered, not a straw man. A `check-real-alternatives` (Go: `real-alternatives`).
- **N66. No check requires history-that-constrains to be recorded (requested 2026-12-22).** A rule's record states
  what *still* constrains the design, not only what changed. A `check-history-that-constrains` (Go:
  `history-that-still-constrains-the-design`).
- **N67. No check forbids context-free edits (requested 2026-12-22).** A change to a documented decision updates or
  cross-references its record; missing or stale context is part of the work. A `check-no-context-free-edits` (Go:
  `no-context-free-edits`, `missing-or-stale-context-is-part-of-the-work`).
- **N68. No check requires rationale depth (requested 2026-12-22).** A decision states *why*, not just *what*. A
  `check-rationale-depth` (Go: `rationale-depth`).
- **N69. No check requires a law suite's kill-rate to be measured (requested 2026-12-22).** A mutation-tested law
  suite reports its kill-rate; one that kills nothing is blind, not clean. A `check-law-suite-kill-rate` (Go:
  `kill-rate-is-the-oracle-strength-meter`). This extends N30 from "the law is tested" to "the tests are measured".
- **N70. No check requires a surviving mutant to become a focused test (requested 2026-12-22).** A mutation that
  survives the suite becomes a focused regression test or a recorded known-gap. A `check-surviving-mutant` (Go:
  `a-surviving-mutant-becomes-a-focused-test`).
- **N71. No check requires tests to be order-independent (requested 2026-12-22).** No test depends on another's
  execution order. A `check-test-order-independence` (Go: `tests-are-order-independent`).
- **N72. No check requires reproducible failures (requested 2026-12-22).** A failing test reproduces
  deterministically or is quarantined with an address. A `check-reproducible-failures` (Go: `reproducible-failures`,
  `a-flake-is-quarantined-with-an-address`).
- **N73. No check requires a unit test per logic unit (requested 2026-12-22).** A type with logic ships a
  companion test covering its contract. A `check-unit-test-per-logic-unit` (Go: `unit-test-per-logic-unit`,
  `public-type-test-coverage`).
- **N74. No check requires structure checks to carry regression tests (requested 2026-12-22).** A layout/architecture
  guard has a test that fails exactly when the rule would. A `check-structure-check-regression` (Go:
  `structure-checks-carry-regression-tests`).
- **N75. No check requires a duration or ordering from a monotonic clock (requested 2026-12-22).** A measured
  duration or ordering uses a monotonic clock, not wall time — refines N34. A `check-monotonic-clock` (Go:
  `a-duration-or-an-ordering-comes-from-a-monotonic-clock`).
- **N76. No check requires reproducibility-path randomness to be seeded and owned (requested 2026-12-22).**
  Randomness on a reproducible path comes from a seeded, owned generator — refines N34. A `check-seeded-randomness`
  (Go: `randomness-on-a-reproducible-path-is-seeded-and-owned`).
- **N77. No check requires a serialized format to be a versioned contract (requested 2026-12-22).** A durable or
  cross-boundary format is a versioned contract, not a language-native dump. A `check-versioned-format` (Go:
  `a-serialized-format-is-a-versioned-contract`, `a-durable-format-is-not-language-native`).
- **N78. No check requires unknown fields to survive decode→reencode (requested 2026-12-22).** A serialized format
  preserves unknown fields across a decode-reencode. A `check-format-roundtrip` (Go:
  `unknown-fields-survive-a-decode-reencode`).
- **N79. No check forbids single-metric decisions (requested 2026-12-22).** A selection or decision rests on more
  than one metric. A `check-no-single-metric` (Go: `no-single-metric-decisions`).
- **N80. No check requires crossovers to be identified (requested 2026-12-22).** When two strategies trade off, the
  benchmark reports the crossover point. A `check-crossover-identified` (Go: `crossovers-identified`).
- **N81. No check requires a default selection to cite its benchmark (requested 2026-12-22).** The chosen default
  strategy cites the benchmark that chose it. A `check-default-selection-evidence` (Go:
  `default-selection-cites-benchmark-evidence`).
- **N82. No check requires measuring before optimizing (requested 2026-12-22).** An optimization names the measured
  bottleneck on the critical path. A `check-measure-before-optimize` (Go: `measure-before-optimizing`,
  `optimize-the-measured-bottleneck-on-the-critical-path`).
- **N83. No check requires benchmarks to be registered (requested 2026-12-22).** Every bench file is registered and
  its entry name mirrors its path. A `check-bench-registration` (Go: `bench-files-are-registered`,
  `bench-entry-names-mirror-paths`).
- **N84. No check forbids asymmetric reporting (requested 2026-12-22).** A benchmark reports regressions *and*
  improvements, not only wins. A `check-no-asymmetric-reporting` (Go: `no-asymmetric-reporting`).
- **N85. No check requires adversarial and boundary workloads (requested 2026-12-22).** A suite includes adversarial
  and boundary-stress inputs, not only happy-path scenes. A `check-adversarial-workloads` (Go:
  `adversarial-workloads-included`, `boundary-stress-workloads`).
- **N86. No check requires regime sweeps (requested 2026-12-22).** A benchmark sweeps workload size, contention and
  locality — not a single point. A `check-regime-sweeps` (Go: `workload-size-sweeps`, `contention-regime-sweeps`,
  `locality-regime-sweeps`).
- **N87. No check requires outliers to be reported (requested 2026-12-22).** A result reports outlier patterns
  rather than silently averaging over them. A `check-outliers-reported` (Go: `outliers-reported`,
  `outlier-pattern-investigation`).
- **N88. No check requires per-configuration baselines (requested 2026-12-22).** Baselines are stored per
  configuration and updated only for intentional regressions. A `check-baseline-discipline` (Go:
  `baselines-stored-per-configuration`, `baseline-updates-for-intentional-regressions`).
- **N89. No check forbids cross-test shared mutable state (requested 2026-12-22).** Tests own their state; no
  shared mutable static. A `check-no-shared-test-state` (Go: `no-cross-test-shared-mutable-state`).
- **N90. No check requires state-determinism tests (requested 2026-12-22).** A stateful structure is tested for
  deterministic state transitions. A `check-state-determinism` (Go: `state-determinism-tests`).
- **N91. No check requires an integration suite per surface (requested 2026-12-22).** Every integration surface
  ships a suite. A `check-integration-suite` (Go: `no-integration-surface-without-a-suite`).
- **N92. No check lets fuzzing substitute for focused tests (requested 2026-12-22).** Fuzzing supplements, never
  replaces, contract-focused tests. A `check-fuzzing-not-a-substitute` (Go:
  `fuzzing-does-not-substitute-for-focused-tests`).
- **N93. No check requires tests for pure-data units (requested 2026-12-22).** A pure-data type (no logic) is exempt
  from companion-test coverage. A `check-pure-data-exemption` (Go: `pure-data-units-are-exempt`).
- **N94. No check requires adversarial input testing (requested 2026-12-22).** An engine is tested against
  adversarial inputs, not only valid ones. A `check-adversarial-inputs` (Go: `adversarial-input-testing`).
- **N95. No check requires file-level rationale (requested 2026-12-22).** A function's rationale lives in the file
  doc, not only at the decision record. A `check-file-rationale` (Go:
  `function-level-rationale-lives-in-the-file-doc`).
- **N96. No check requires explicit inapplicability (requested 2026-12-22).** A doc states when a rule or decision
  does *not* apply, not only when it does. A `check-explicit-inapplicability` (Go: `explicit-inapplicability`).
- **N97. No check requires hot-path risk escalation (requested 2026-12-22).** A hot-path design change is flagged
  and escalated in the record. A `check-hot-path-escalation` (Go: `hot-path-risk-escalation`).
- **N98. No check lets a declared data contract drift (requested 2026-12-22).** A declared data contract is kept in
  sync with its consumers. A `check-data-contract-kept` (Go: `a-declared-data-contract-is-kept`).
- **N99. No check lets a failure cross as success (requested 2026-12-22).** A failure result is never returned in
  the success shape. A `check-failure-not-success` (Go: `a-failure-is-not-returned-as-a-success`).
- **N100. No check lets a boundary payload over-carry (requested 2026-12-22).** A boundary payload carries only what
  its consumer reads. A `check-minimal-boundary-payload` (Go:
  `a-boundary-payload-carries-only-what-its-consumer-reads`).
- **N101. No check lets a serialized collection cross bare (requested 2026-12-22).** A serialized collection crosses
  as an object, not a bare array. A `check-collection-as-object` (Go:
  `a-serialized-collection-is-an-object-not-a-bare-array`).
- **N102. No check lets an at-least-once effect hide its guarantee (requested 2026-12-22).** An at-least-once effect
  is idempotent or declares its guarantee. A `check-at-least-once-guarantee` (Go:
  `an-at-least-once-effect-is-idempotent-or-declares-its-guarantee`).
- **N103. No check lets stable output derive from unordered iteration (requested 2026-12-22).** A stable serialized
  output is not built from an unordered collection's iteration. A `check-stable-output` (Go:
  `a-stable-output-is-not-built-from-unordered-iteration`).

- **N104. No check enforces placement by the primary strategy-surface dimension (requested 2026-12-22).** N17 checks
  that a subject has one home and N21 that dimensions and contracts coincide, but neither checks that the home
  matches the *primary* dimension — `IBooleanAlgebra`/`IHeytingAlgebra` are lattices first (Relation), yet nothing
  stops them filing under Algebra. A `check-primary-dimension-placement`: a structure satisfying several declared
  dimensions files under the primitive its primary dimension names, and every secondary dimension is a
  concept-index edge, never a second folder. The worked example: `Relation/IBooleanAlgebra.cs` declares an order
  dimension (`ILattice`) and an algebra dimension, so its primary dimension names Relation.
  **Replaced (Program Y, 2026-12-24):** N149 decides the home. That secondary dimensions are recorded and get no second folder stays.
- **N105. No check enforces the surface test — a structure primitive holds contracts, not engines (requested
  2026-12-22).** N50 puts an engine at the weakest contract it computes over, but nothing forbids the inverse: an
  engine sitting inside a structure primitive. `ConvexHull`/`Delaunay`/`SimplexSolver` compute over geometry yet sit
  in `Topology/` beside the spaces they operate on. A `check-surface-test` (or `check-no-engine-in-structure`): a
  type either declares a strategy surface (a contract, placed by its primary dimension in a primitive) or it is a
  computation over a contract (an engine, filed in `Algorithms/` beside the weakest contract it requires).
  `Homotopy` and `SheavesAndLocales` stay because they declare a topology dimension.
  **Withdrawn (Program Y, 2026-12-24):** a computation lives with the contract it establishes, so an engine beside its structure is no defect.

- **N106. No check forbids string-keyed strategy/config dispatch (requested 2026-12-22).** A `match`/dictionary
  keyed by a string literal (a game id, a strategy name) couples the string to behavior; a closed enum is exhaustive
  and refactor-safe. A `check-closed-string-dispatch`: fires on a string-literal dispatch or a `HashMap<&str, _>`
  strategy table; silent on a typed enum dispatch. The sa-mod-manager "closed for dispatch, open for identity" lesson.
  done_when: it flags the sa-mod-manager's pre-typed `TargetStrategy::from_label` shape and is silent on a typed
  `PlacementStrategy` enum.
- **N107. No check lets domain behavior come from a compiled flag instead of declared data (requested 2026-12-22).**
  A compiled `match game_id { … }` or `if is_gta_sa { … }` hardcodes a domain behavior that should be package/toml
  data. A `check-compiled-domain-flag`: fires on a compiled identity-to-behavior match; silent when the behavior
  resolves from declared package data. The sa-mod-manager "declared, not compiled" lesson. done_when: it flags the
  `GameAdapterId` closed-enum dispatch and is silent on the package-driven `PlacementStrategy` resolution.
- **N108. No check lets a workspace dependency be unconditional instead of feature-gated (requested 2026-12-22).** An
  unconditional workspace dependency forces an optional subsystem into the core build; an optional `dep:` binding
  keeps the generic core buildable without it. A `check-default-feature-workspace`: fires on an unconditional
  workspace dependency; silent on `optional = true` / `dep:` bindings. done_when: it flags a non-generic unconditional
  dependency and is silent on a feature-gated one.
- **N109. No check lets a guard entry be ambiguous or empty instead of flagged (requested 2026-12-22).** A rule that
  judged zero units (unsupported/unparseable inputs) is blind, not clean, and a guard entry that maps an unknown id to
  "pass" hides the gap. A `check-ambiguity-guard-entry`: a zero-judged rule reports "blind", and an unknown guard id is
  refused rather than defaulted. done_when: it flags a rule with zero judged units and refuses an unknown guard id.

- **N110. Rule-engine self-checks — "providers classify, rules judge" (engine, requested 2026-12-22).** Nomos applied to itself: a rule reads cross-language facts through a capability (never the parser directly), its `required_fact` is load-bearing (an undeclared read is a violation), a fact used by two or more rules is one provider (not duplicated), a provider payload carries no verdict/severity, a rule implements exactly one judgment, and a gate with zero applicable rules reports "blind". done_when: a meta-check flags a parser-direct read, a provider verdict field, a duplicated shared computation, or a silently-empty gate.
- **N111. Profiles and reach — hardcoding is a last resort, not a first choice (engine, requested 2026-12-22).** A rule's severity/applicability/threshold/vocabulary resolve from the active profile; a hardcoded value is only a last-resort default a repository can override, and when that default is what a run actually judged against (a value nobody declared), it is named once per run beside the claim, never silently substituted (OD-RULES-011 v3: a rule's parameters are a fact a repository declares, not a constant it compiles with). nomos ships a default (general) profile and the owner's in-house profile, the in-house rules a named profile never the default; a rule declares `general` or a profile name, and a profile rule cannot ship in the default; a language capability is registered, never selected through a central switch. done_when: a hardcoded value that no declaration can override, or that is silently substituted without being named beside the claim, is flagged; a repository-specific constant — a file path, a line number, a type name, or a repo name — baked into a rule's source outside a declared-parameter read and outside `tests/` is flagged (it can never be overridden and does not scale); and a profile rule in the default profile is refused.
- **N112. Epistemic separation (engine, requested 2026-12-22).** A canonical-model fact carries its status — observed / inferred / desirable / policy / enforceable — and declared intent is compared against observed reality only through evidence; a rule must not promote "I observed X" to "X is enforceable" without a declared promotion step. done_when: a fact is status-tagged, and a rule reading "observed" as "enforceable" is caught.
- **N113. Typed evidence and coverage (engine, requested 2026-12-22).** `ModelObservation` is type-level distinct from `MechanicallyVerifiedEvidence` (a model reading never masquerades as mechanical verification); the coverage vocabulary separates "considered and adds nothing" from "never determined" (zero ≠ absence); an evidence package is complete relative to a declared scope, not a global guarantee. done_when: a model observation cannot be passed as mechanical verification, and a coverage report names which of the two zero cases it means.
- **N114. Authorization, not evidence (engine, requested 2026-12-22).** Only deterministic policy mints effect-specific authorization proofs from durable accepted records; a reviewer or model produces evidence and never self-authorizes; a decision declares automatic / review / manual authority; constraints vs preferences vs authority are three distinct axes; a decision's effect is verified at its destination; "passing a structural contract" means eligible-for-review, not approved. done_when: an authorization proof type cannot be manufactured by a rule or reviewer, and a "pass" is reported as eligible-for-review.
- **N115. Persistent analysis, not caching (engine, requested 2026-12-22).** A rule's result is `R = F(I, C, A)` — it retains input identities/revisions, method version, assumptions and validity dependencies, and a "no violation" result records the completeness assumption it rests on; a change declares Requires/Invalidates/Conflicts/Enables/Overlaps/Independent; pending changes are first-class; decisions are globally informed, locally executed; a transformation declares preserves/invalidates/effects/obligations; a writer does not publish data it cannot preserve. done_when: a cached result without its validity dependencies is refused, and a change without its dependency relations is flagged.
- **N116. Relation and identity (engine, requested 2026-12-22).** Only relationships whose algebra permits it enter transitive closure (similarity and refinement never silently become equivalence); identity is closed and referenced, equivalence separately proven (group ≠ identify ≠ compose). done_when: a transitive-closure step over a non-transitive relation is flagged, and an identity/equivalence conflation is caught.
- **N117. Determinism and evaluation (engine, requested 2026-12-22).** A determinism claim names its dimensions (value/state/order/numerical/scheduling/replay/cross-platform) and proof status (verified-under-assumptions / known-violation / unproven); detector/metric/criterion/policy/obligation stay distinct; hard invariants are not overridable by a configurable policy. done_when: a bare "deterministic" claim is flagged, and an invariant a policy can override is caught.
- **N118. Contracts and declarations (engine, requested 2026-12-22).** A contract declares its invariants + required capabilities + observable effects + provided guarantees (not just a law); negative architecture decisions (must-not-depend / must-stay-optional / must-not-generalize) are declared; each domain declares its own semantic theory (no universal IR); a generalized abstraction declares its supported subset; a cross-domain abstraction justifies itself experimentally. done_when: a contract stating only its law is flagged, and an undeclared negative constraint is caught.
- **N119. Applicability and lifecycle (engine, requested 2026-12-22).** A rule declares why it does not apply (unsupported / declined / not-applicable, never a bare on/off); a rule declares its lifecycle stage (understand/design/plan/execute/verify/improve/observe); an agent's territory is mechanically bounded; a workflow selects whole phases (no implicit merge); unsupported inputs ≠ clean results; a rule is promoted only with applicability/evidence/exceptions/enforcement-level/counterexamples. done_when: a bare on/off rule is flagged, and a rule reporting "clean" without parsing its inputs is caught.

- **N120. Constraint conflict — contradictory rules and unsatisfiable sets escalate, not fail (engine, requested 2026-12-22).** A rule's verdict is a hard invariant or a soft preference; two hard rules can demand opposite results, and a hard-constraint set can have no joint solution. A `check-constraint-conflict`: classify each verdict hard or soft; a hard-vs-hard contradiction (jointly unsatisfiable) is reported as one conflict — not two per-rule findings — and escalated; a soft-vs-hard or soft-vs-soft conflict is resolved by the deterministic policy (hard wins, soft yields by declared priority) with no escalation. Gate on cost-of-being-wrong, not cadence: only the named crossings escalate (a destructive fold, a live-conflict, a supersession, conflicting evidence, or a reviewer-reported uncertainty). done_when: two hard rules with contradictory verdicts yield a single conflict report, and a soft conflict resolves through the policy without a human decision.

- **N121. Rule customization — exposed logic is copyable, features are internal (engine, requested 2026-12-22).** A rule capturing a non-formally-verifiable property will not be perfect; a user hitting a detection/enforcement issue must not open a PR to nomos. A `check-rule-customization-boundary`: a rule's exposed logic (thresholds, matching patterns, case conventions, vocabularies — the declared values) is copyable and modifiable per-repo — the owner injects rules (ARC-RULE-002), and a user copies the rule package and edits its declared logic, never a provider; the features the rule reads (architecture mapping, feature detection, subsystem detection — the capabilities/providers) are internal to nomos/xvpe and not user-changeable. A rule's declaration is the single source (ARC-RULE-001); the UI/CLI exposes the declared logic for viewing and modification. done_when: a user can copy a rule and override its declared logic without touching a capability, and a rule that hardcodes a feature's behaviour instead of reading it from a provider is flagged.

- **N122. Argument validation is extracted, and a guard names the parameter it judges (requested 2026-12-23; refined 2026-12-23).** A method's argument guards — `ArgumentOutOfRangeException.ThrowIfNegative` / `ThrowIfNegativeOrZero` / `ThrowIfGreaterThan`, `ArgumentException.ThrowIfNullOrEmpty`, `ArgumentNullException.ThrowIfNull` — are preconditions, not the method's work, so they live in their own named validation method (`Validate…` / `ThrowIf…`) rather than opening the business method. A guard names the parameter it judges: each named parameter's guard throws for *that* parameter, and a compound guard over two or more named parameters that collapses to one exception naming one of them (`if (learningRate < 0 || decay < 0) throw new ArgumentOutOfRangeException(nameof(learningRate))`) misattributes the failure — `decay` is reported as `learningRate` — which is a defect, not just an unextracted guard. Batching one guard over several inputs into one collection-taking call (a declared helper over `ReadOnlySpan<T>` / `IEnumerable<T>` / `params`) is correct only for a value that is *already* a homogeneous collection, whose own index or collection name identifies the offender; distinct named scalar parameters and distinct named fields keep separate guards, so the exception names the one that failed — batching named scalars would reproduce the misattribution by erasing the names. A `check-validation-extracted`: (a) a method that is not itself a `Validate*`/`ThrowIf*` helper and whose body opens with argument-guard calls reports "extract the guards into a validation method"; (b) a compound guard over two or more named parameters throwing one exception that names one of them reports "each parameter's guard must throw for its own parameter"; (c) a guard over a homogeneous collection value batches into one collection-taking call. It composes with `parameter-count` (the existing check, default 4 value parameters): a method past that limit collapses to a parameter-object struct/record that groups the inputs and carries its own `Validate()` method, whose named fields each throw for themselves — the struct is the validation's home, so the two checks drive the same refactor rather than fight. C#-specific (the BCL `ThrowIf*` surface); the Rust form is the same principle over `assert!`/`Result` preconditions. done_when: the compound `learningRate < 0 || decay < 0` guard in `SynapticModels.HebbianUpdate` that throws `nameof(learningRate)` is reported and rewrites to a `ValidateNonNegativeRates(learningRate, decay)` whose two guards each name their own parameter; the six guards opening `NeuronModels.SirModel.Step` (now a fixture: DSA replaced it by `RateNetworks.Epidemic` on 2026-12-25) are reported and rewrite to a `Validate…` method whose named parameters each throw for themselves (not one array call that erases the names); a guard over an already-collection-typed value batches into one call.

- **N123. Bit operations are encapsulated in a function that names their semantic intent (requested 2026-12-23).** A bitwise operation (`&`, `|`, `^`, `~`, `<<`, `>>`) against a numeric literal mask or shift, inline in a method whose name does not already state the bit's intent, is a magic-bit smell — the reader must decode the literal to know the meaning (`value & 0xFFFF`, `value >> 16`, `(assignment >> index) & 1`, `(remaining & 127) | 128`). A `check-bit-intent`: such an operation reports "encapsulate the bit operation in a function that names its semantic intent" (`Low16`/`High16`, `BitOf`, `IsSet`, `EncodeContinuationByte`). Exempt: an operation already inside a named helper whose name is the intent (`BitOf` in `BitPatternRuns`, `RankSelectBitVector`'s `(word >> bit) & 1`, `IsPowerOfTwo`'s `x & (x - 1)`) — it is its own named intent — and an operation against a named flag or mask constant, whose name already carries the intent. done_when: the inline `(assignment >> index) & 1` in `AtpgAndFloorplanning` and `(remaining & 127) | 128` in `ColumnarEncodings` are reported, and each rewrites to a named helper that passes clean.

- **N124. A bounds/range predicate is a named function, not an inline comparison (requested 2026-12-23).** A compound range check — `x < lo || x > hi`, `x >= lo && x <= hi`, a value tested against a declared limit constant — inline in a method is an unnamed-predicate smell: the reader must parse the comparison to know the intent. A `check-named-predicate`: a comparison of one value against a declared limit constant, or a compound lower-and-upper bound, reports "encapsulate the range predicate in a function that names its semantic intent" (`FractionalBitsInRange`, `IsValidIndex`, `InRange`). It is the boolean cousin of N122: N122 extracts the *guard* (the `Throw…`), this rule names the *predicate* (the `bool`) the guard's condition delegates to — `if (!FractionalBitsInRange(x)) throw …` rather than `if (x < 0 || x > MaxFractionalBits) throw …`. Exempt: a single trivial comparison whose intent is obvious from its operands and context (`i < length`, `count == 0`); the rule targets the compound bound and the comparison against a named limit, not the loop counter. done_when: the inline `fractionalBits < 0 || fractionalBits > MaxFractionalBits` in `FixedPoint.RequireFractionalBits` is reported, and the method rewrites to `if (!FractionalBitsInRange(fractionalBits)) throw …` with a named `FractionalBitsInRange` predicate that passes clean.

- **N125. A loop or branch body that computes a nameable result is a named function (requested 2026-12-23).** A loop body or branch body whose logic is one self-contained operation — one result (or one mutable accumulator passed by `ref`), a bounded input set, no cross-cutting reads and writes of many surrounding locals — should be extracted into a named method stating the intent, rather than an inline block. A `check-extract-block`: such a body reports "encapsulate the loop/branch body in a function that names its operation", but **only when the extraction is clean** — a small pure input set and one result — and it does not fire when extracting would break the surrounding data flow or the architecture it connects to (the carve-out the owner stated: extract "if it can so cleanly without ruining the architecture"). It generalizes the existing `non-trivial-dispatch-arm-bodies-are-extracted` (which covers only `switch`/`match` arms) to `if`-branches and loop bodies; `cyclomatic-complexity` still measures the complexity this rule reduces. done_when: the loop body in `BooleanCircuit.EvaluateWithFault` that computes one gate's value (`gate.Kind switch { … }` with the fault override) is reported, and it rewrites to a named `EvaluateGate`/`GateValue` helper over `(gate, values, faultGate, stuckValue, index)` that passes clean — while a loop whose body cannot extract cleanly is left alone.

- **N126. A structure that naturally satisfies a contract it does not declare is surfaced — the missed-witness rule (requested 2026-12-23).** A type whose public members structurally match an existing contract's members (same names and signatures) but does not declare `: IContract` (C#) / `impl Trait` (Rust), and no `Represents`/witness adapter declares the relationship, is a candidate missed witness — the structure already performs the contract's operations, and declaring the witness would let existing engines run over it. A `check-missed-witness` has two tiers: **(a) deterministic** — structural member conformance of each type against every declared contract surfaces the candidate (a pure signature match); **(b) model-judged** — the *natural-fit* confirmation, the "without bending it unnaturally" half: the member names and doc-comments align with the contract's law and roles, so the fit is real rather than a same-name coincidence; a match that would bend the contract unnaturally is not a fit. The output is a **candidate**, never an auto-applied edit, and a surfaced candidate is an opportunity, not a defect. It is the inverse of N56 (which checks a *declared* relationship is recorded in the concept index): this rule finds the relationship not yet declared. The worked precedent is V1's multiplicative role: a ring's hardwired `Multiply`/`One` already satisfied `IMonoid`, and the missed witness was surfaced before `MultiplicativeMonoid` declared it. done_when: a type whose members structurally satisfy a declared contract but declare no witness for it is surfaced as a candidate (with the matching contract named), a same-name coincidence that does not fit the law is rejected by the model-judged tier, and a genuinely fitting pair is offered — never rewritten.

- **N127. A read-only surface does not leak a mutable collection (requested 2026-12-23).** A public static field or property whose declared type is a read-only interface (`IReadOnlyList<T>`, `IReadOnlyCollection<T>`, `IReadOnlyDictionary<K,V>`, `IEnumerable<T>`) but whose implementation is a mutable collection (a raw `T[]`, `List<T>`, `Dictionary<K,V>`) is a mutability leak: a caller can cast the interface back to the concrete type and mutate the value, corrupting a fact the type declared immutable. A `check-readonly-surface`: such a member reports "back the read-only surface with an immutable store, not a mutable collection behind an interface" — declare the backing as `ImmutableArray<T>` / `ReadOnlyCollection<T>` (`Array.AsReadOnly`) / `FrozenDictionary<K,V>`, or return a defensive copy. C#-specific (the cast-back hole; Rust's `&[T]`/`&T` has no such cast). done_when: `ChemicalElements.All` returning the private `ChemicalElement[] Table` through `IReadOnlyList<ChemicalElement>` is flagged, and the `Array.AsReadOnly` fix passes clean; a `IReadOnlyDictionary` over a raw `Dictionary` is likewise flagged.

- **N128. A position-keyed fact table is pinned by its identity law, and a table from an external authority carries its provenance (requested 2026-12-23).** A static collection whose entries carry a key (an identity field such as `AtomicNumber`) and which is read by position (an index accessor `Table[i - 1]`) or by that key (`FirstOrDefault` over `Symbol`), must be pinned by a test asserting the identity law — key = position + offset for every entry, and the key↔lookup bijection (each key resolves back to the entry that carries it) — so a hand-typed entry that drifts (a wrong symbol or name with the right number) cannot ship; the hand-typed table is the defect, and the pinning test is the minimum. The stronger form, for a table that mirrors an external authority (the periodic table, OEIS, LMFDB, the Atlas of Finite Groups), is the repo's existing corpus rule: written only by a sync tool that records the source and revision, never hand-typed. A `check-fact-table-pinned`: a static collection of records with an identity field is flagged as unpinned until a test asserts the key↔position law and the key uniqueness; a table whose header/provenance names an external authority is flagged as hand-typed until a sync tool wrote it. done_when: `ChemicalElements.Table` (118 entries, each carrying `AtomicNumber`) is flagged as unpinned until a test asserts Z = index + 1, symbol and name uniqueness, and the symbol↔Z bijection; and the fixed `ChemistryTests.Elements_ArePinnedByTheirIdentityLaw` passes clean. It is the data-table form of N14 ("a fact states its law") and of N23/N57 (declared identity agrees with structural position).

- **N129. A domain value whose illegal state is meaningless everywhere is a type, not a validated primitive — make illegal states unrepresentable (requested 2026-12-23).** The functional-language discipline, stated as the complement of N122/N124: N122 extracts the *guard* and N124 names the *predicate*, but neither asks whether the value should be a *type*. Two conditions, both required, make a validated primitive a domain type: **(1) the invariant is a law of the value's own domain, not a precondition of one call or a relation between arguments** — an atomic number is 1..118 everywhere, a probability is [0,1] everywhere, a percent is [0,100] everywhere; a divisor being non-zero, two `FixedPoint`s sharing a format, or SIR's six non-negative rates summing below one are *call* or *relational* preconditions, not a value's own law; **(2) the value travels** — it appears in two or more signatures or is validated at two or more sites, so the wrapper amortizes its cost and moves the judgment to one place. The line that keeps this rule from over-firing: **wrap a value whose valid states are a contiguous range and whose identity is independent of its representation; do not wrap a value whose validity is membership in a lookup set and whose identity *is* its text form.** An atomic number is the first; a chemical symbol or element name is the second — "is this a valid symbol" means "is it in the 118", which is exactly what the lookup computes, so a `ChemicalSymbol` type would only move the membership check into a constructor and force a redundant parse-then-lookup; the open `string` key with a nullable return is the honest shape (N130). A `check-domain-type`: a primitive (`int`, `double`, `string`) repeatedly guarded by the same range/format invariant across call sites (or appearing as a parameter of ≥2 public methods with that invariant in its doc) reports "make the value a `readonly struct` newtype whose constructor is the single judgment point" (`AtomicNumber`, `Probability`, `Percent` — the repo already types the notation quantities in `Algebra/Notation` and the modulus contracts `IModulus`/`IPrimeModulus`). done_when: `ByAtomicNumber(int)` with the inline `1..118` range guard is flagged and rewrites to `ByAtomicNumber(AtomicNumber)` where `AtomicNumber` is a `readonly struct` whose `From`/`TryFrom` validates once, so the lookup cannot fail; the SIR `Step` guards (six non-negative rates, one call, relational) are *not* flagged — they stay N122's extract-and-batch guards; a probability that appears in one method's precondition is likewise not flagged; `BySymbol(string)` / `ByName(string)` over the open membership set are likewise *not* flagged as should-be-typed.
  **Corrected (Program Y, 2026-12-24):** this rule also covers two values with a law together, such as low ≤ high, when the pair travels. It reports a wrapper that adds no law, operation or meaning. The 29 checks that a number lies between 0 and 1, spread over 17 files, are its largest case. A chunk size of 0 in xvpe's `Parallel_Reduce`, which never ends, is another.

- **N130. A lookup keyed by a closed domain type is total — a nullable return on a closed-domain key is a smell (requested 2026-12-23).** The functional-language law behind N129, stated for the read side: a method whose parameter is a validated domain type (a `readonly struct` newtype whose constructor has already rejected every invalid state) is a *total* function — every input it can receive has an answer — so a nullable return (`ChemicalElement?`) whose null arm is reachable only for states the type forbids is redundant: it re-signals a miss the type already made unrepresentable. The converse is the open-domain case, and it is correct, not flagged: a lookup over an open primitive key (`string` symbol or name) is genuinely partial, and its nullable return is the honest signal of "unknown". A `check-total-lookup`: a method taking a closed-domain-type parameter and returning `T?` reports "drop the nullable — the key type guarantees the lookup cannot miss"; a lookup over an open primitive key is not flagged. done_when: `ByAtomicNumber(AtomicNumber)` returning `ChemicalElement?` is flagged and rewrites to a non-nullable `ChemicalElement`; `BySymbol(string)` and `ByName(string)` returning `ChemicalElement?` are not flagged.
  **Corrected (Program Y, 2026-12-24):** this rule asks for a non-nullable result only when both hold: the lookup covers every legal key, and N157 holds for the key type. As written it produced `ByAtomicNumber(AtomicNumber)`, which fails on `default`. A key can also be legal and gone, as an identity is after its entity is removed.

- **N131. A fact table's alternate access paths are derived indices over one store, never hand-maintained parallel collections (requested 2026-12-23).** When a fact table is read by more than one key — an isotope table filtered by element, by radioactivity, or by half-life; an element table by symbol, name and number — the additional access paths are computed projections from the one primary store (a lookup/partition/filter engine), never hand-maintained parallel collections that must be kept in sync. Two collections that must agree is a drift hazard: the data-table form of the "one primary home, other axes as declared adapters" rule (Program V rule 5), and of N128's single-store pinning raised to the index level. A `check-derived-index`: a second static collection whose entries are also present in a first, where a change to one obliges a change to the other, reports "derive the second view from the first store instead of copying it" (`IsotopesByElement` beside `Isotopes`, a symbol→element map beside the element array). done_when: a hand-maintained `IsotopesByElement` array beside an `Isotopes` array is flagged and replaced by a `ByElement(AtomicNumber)` projection over the single store; a genuinely independent second table (no shared entries) is not flagged. It composes with N130: a derived index keyed by a closed domain type (`ByElement(AtomicNumber)`) is total, one keyed by a membership set (`ByIsotope(AtomicNumber, MassNumber)`) is partial.

- **N132. Near-duplicate methods collapse into one parameterized method, but only when the merge is lossless (requested 2026-12-23).** A set of methods whose bodies are structurally identical up to a parameter or a literal constant — the same operations and shape, differing only in one argument, one bound, or one name — is a duplicated-method smell; merge them into one method parameterized over the difference, provided the merge preserves the utility of each (the owner's caveat: "semantically combined while still preserving the utility of both"). A `check-merge-methods` has two tiers: **(a) deterministic** — two or more methods whose bodies are identical modulo a bound literal or an unused parameter are surfaced as merge candidates, scanned **across the whole solution, not just within one class**, so a private helper re-implemented identically in two classes (each class writing its own `ValidateNonNegativeRates`, its own "sum to one" invariant) is one duplication reported once; the BCL `ArgumentOutOfRangeException.ThrowIf*` family is the shared, name-preserving primitive already — its `[CallerArgumentExpression]` parameter name is the mechanism that associates the input with its parameter name for free, so a per-class helper that merely *delegates* to it is a thin grouping (N122), not a duplication, and is not flagged; a per-class helper that *re-implements* the check itself is a duplication and is; **(b) model-judged** — the losslessness call: the merge is accepted only when every caller still gets what it needs — overload resolution, type safety, and named-failure reporting — and rejected when the merge would erase a load-bearing distinction. The N122 naming clause is the worked example of a rejected merge: `ValidateNonNegativeRates(learningRate, decay)` and `ValidateNonNegativeRate(learningRate)` are *not* merged into `ValidateNonNegative(params double[] rates)`, because `learningRate` and `decay` are distinct named quantities and the exception must name the one that failed — the array erases the name; a genuinely homogeneous collection (a `double[] rates` where the index, not a name, identifies the offender) *is* the mergeable case. It is the merge-direction counterpart of N125 (extract a block when clean): N125 splits what is too large, N132 collapses what is duplicated — together they hold the right level of abstraction. done_when: two methods identical up to a parameter or constant are surfaced as merge candidates (across classes); a pair whose merge would erase a load-bearing name or overload is rejected; a per-class helper that re-implements a check the BCL `ThrowIf*` already provides is flagged, while one that delegates to the BCL is not; and the two `SynapticModels` validation methods are confirmed as the *rejected* case (names preserved, no array merge).

- **N133. A computation shared across fields is one structure with the fields as witnesses, not duplicated field-named code (requested 2026-12-23).** N132 merges *identical* bodies; it does not catch the repo's core rule — "organize by structural relationship, not subject/field" — when the same mathematical structure is re-implemented under different field names with different spellings: the first-order linear ODE / exponential decay appears as `OneCompartmentStep` (Engineering/ProcessModels), `RemainingNuclei` (NuclearEngineering), `BodRemaining` (EnvironmentalEngineering), Beer-Lambert attenuation, and the leaky integrate-and-fire neuron — one structure, five field homes. A `check-shared-structure` has two tiers: **(a) deterministic** — methods across field-named files whose bodies are the same elementary form (linear-in-a-state variable with an exponential or step update, a closed-form `Math.Exp`/`Math.Log`/`Math.Pow`, a ratio) are surfaced as candidate shared structures; **(b) model-judged** — the same-structure call: the candidates are confirmed to be one mathematical structure up to renaming, constant substitution, or a step-vs-closed-form equivalence (2^(−t/τ) ≡ e^(−t·ln2/τ)), and re-homed to one contract in the math tree with the fields as strategy arms/witnesses — the strategy surface the fields already target — not left as duplicated field-named code. It is the domain-content form of N110's shared-computation rule (which covers rule providers), the inverse of N126 (a re-implementation of an existing structure is a missed witness of it), and the strategy-surface half of what makes the Science formulas valuable at all. done_when: `OneCompartmentStep`, `RemainingNuclei`, `BodRemaining` and the Beer-Lambert attenuation are surfaced as one shared first-order-decay structure and re-homed to a single decay contract with the biomedical/nuclear/environmental/optics instances as witnesses or strategy arms; a pair that only coincidentally shares an elementary form is not flagged. DSA's own case is settled since 2026-12-25: `Domain/Science/Laws/ExponentialDecay` is the one law, and the five functions named here are gone, so the check needs a fixture that has them.

- **N134. A layer's fact is supplied by its default provider, never re-implemented — provider inversion as a rule (requested 2026-12-23).** Each layer has a declared default provider — syntax = tree-sitter, semantics = Roslyn (C#) / rust-analyzer (Rust), build = MSBuild/cargo, lint = clippy/cargo-deny — and the default is the *established* tool, never an in-house re-implementation of what it already solves; nomos orchestrates over these libraries, it does not re-solve their problems. A `check-provider-inversion` reads a declared default-provider table (per layer, the tool and the capability it supplies): (a) a rule/model crate that links a language tool directly — depends on a tree-sitter/Roslyn/clippy crate, or shells out to a tool — instead of reading the capability contract is flagged; the provider boundary is the one place a tool is invoked (ARC-CSHARP-001 decision 7); (b) a module that re-computes a fact a declared provider already produces — re-parsing names, re-resolving types, re-running a lint — is flagged; read the fact, never re-derive it; (c) a repository that re-implements a whole layer an established tool already covers is flagged unless it declares the gap no tool fills. The same rule nomos runs on itself: nomos's own tree must read every language fact through a provider, never by linking the tool. done_when: the existing `nomos.cap.syntax.items` split across two crates (`nomos-cap-syntax` and `nomos-rules`) is flagged; a rule crate linking Roslyn directly is flagged and rewired through the capability contract; and a declared default-provider table (syntax/semantic/build/lint) is the single source the rule reads.
- **N135. The Go checker cannot read a `naming` object in `standards.json` (observed 2026-12-23).** Since `ae208d2dc` DSA declares `naming.function` as an object with `exported` and `unexported` cases. `check.exe` built from `8747db1c` then stops with exit 2 on every check, with and without `--advisory`: `standards.json: … cannot unmarshal object into Go struct field Limits.naming of type naming.Case`. Until it reads the format, lint DSA with the file as it was at `ae208d2dc~1`, and never discard the checker's stderr: a sweep that does reads this as no findings.
- **N136. `check-tuple-return` takes a tuple in a pattern match for a returned pair (observed 2026-12-23).** `(a, b) is ('A', 'U') or ('G', 'C')` in an expression-bodied `bool` method is reported as "returns an unnamed pair". The tuple is the operand of `is`; the method returns a `bool`.

The review of the project boundaries and of what the tests rest on (owner, 2026-12-24) adds ten more, N137 to N146. The counts were measured in DSA that morning, just after `50c0c3b72`. They were read from syntax by type name, so each says about how large the problem is and none is a list of findings.

- **N137. A judge does not reach what it judges (requested 2026-12-24).** An expected value that the subject's own code helped to compute is wrong whenever the subject is. A `check-judge-independence`: from each assertion, follow the expected side and the actual side through the reference graph, and report the assertion when one side reaches the other's implementation or both reach one implementation that is not in the trusted base (N138). Four kinds of judge pass: a value written in the test, an answer recorded from an outside source, a law stated over the subject alone (`f(f(x)) == x`), and an independent implementation. A judge that must share code with one subject passes when the same run also judges a subject that shares none, as LC 2699's answer check does: it calls the library's Dijkstra, and it also judges the hand-written strategy. Evidence: of 6,930 `Assert.Equal` calls in the library's tests, 475 take the expected value from a library call; 231 tests have no other kind of `Assert.Equal`; and of the 102 comparisons between two different library types, 22 share code (`CodeSpace` judges `CodeBreaker`, which calls it). done_when: that pair is reported, `Negamax` judging `AlphaBeta` is not, and a planted fault in code that both sides of a reported pair share leaves the test green.
- **N138. The judging path has a declared trusted base (requested 2026-12-24).** The more the harness and the learning program are built from the library, the more a library fault can hide itself. A `check-trusted-base`: a region that judges (comparison, answer reading, freshness checks) declares what it may reach, and anything else it reaches is reported with the path to it. The rest of the same project may use the library freely. Evidence: DSA's `CatalogJudge` and `AnswerGraphText` use only the base class library, and nothing holds them to it. It is `BaselineTrace` (ARCHITECTURE §17.5) pointed at the judge instead of at the baseline. done_when: a library call added to `CatalogJudge` is reported, and the node types `NotationReader` builds answers from are declared and pass.
- **N139. A run reports what no outside answer reaches (requested 2026-12-24).** A library's own tests repeat its author's understanding; an answer from elsewhere does not. A `check-outside-answers`, a report and never a gate: from the recorded answers a repository declares (LeetCode's outputs, LMFDB's values, published tables), follow the code they judge and list the public types that none reaches, by folder. Evidence: LeetCode's recorded outputs judge 2,242 of 2,250 strategies, and those strategies reach 456 of 2,473 public types and 5 types in `Mechanisms/`. done_when: the report names the folders with no outside answer, and importing one table for a folder removes from the list exactly the types it reaches.
- **N140. A part that has alternatives is a slot, at every level (requested 2026-12-24).** This is the recursive strategy pattern as a rule: a strategy's own parts are strategies in turn. A `check-hidden-choice`: code that builds or calls one implementer of a contract, where the contract has several implementers and is already a type parameter elsewhere, is reported unless (a) an overload offers that part as a type parameter and this one supplies the default, or (b) the type is declared as a specialization that fixes the part (§21.10's bound or eliminated). It applies again to the part chosen. It does not ask for a slot where only one implementer exists, which §21.9 forbids. Evidence: about 120 places in 94 files fix such a part and 43 supply a stated default; 38 of the 120 are in `Relations/Graphs/`. The count includes some `Queue` and `Stack` that are the base class library's. done_when: `BreadthFirstDistances` building `HashVertexSet` is reported or its specialization is declared, and a default supplied by an overload is not reported.
- **N141. An expensive result is derived once (requested 2026-12-24).** A `check-repeated-derivation`: when several entry points (commands, test projects) each compute the same expensive result in a process of their own, the result is stored under a fingerprint of its inputs and read by all of them, and one test recomputes it. Evidence: `index`, `pages`, `problems`, `study` and `export` each run every strategy over every catalog case again. For `problems`, running the strategies took 80.6 s on three threads and writing the 1,106 pages took 5.7 s. done_when: the page commands read stored verdicts, a changed solution re-runs only its own cases, and a stored verdict that no longer matches its inputs is refused rather than used.
- **N142. A project reference says what the project is for (requested 2026-12-24).** A `check-project-role`: each project declares its role (library, harness, tests, program, generator, data), and four references are reported: tests that reference other tests, a library or program that references a program for its code, a reference that only one file or folder of the project needs, and a list of friend assemblies longer than declared. Each means that something lives in the wrong project. Evidence: `LeetCode.Solutions.Tests` references all of `DSAExperimentation.Tests` for three files that use its contract suites; `DSAExperimentation.Tests` references `LeetCode.Catalog` for one file, `RepositoryCompilation`; `Learning` references the benchmark program, partly for `LibraryReach`; `DSAExperimentation.LeetCode` has eight friends. done_when: those four are reported, and a program's tests referencing that program are not.
- **N143. Code that only its own tests reach is reported (requested 2026-12-24).** A test keeps such code alive and hides that nothing uses it. A `check-reached-only-by-tests`: an internal type or member whose every reference is in a test is reported. In a library whose purpose is the code itself, a public type is not. Evidence: `LeetCodeAnswers` states six comparison rules, and only `LeetCodeAnswersTests` calls them; the harness judges with `CatalogJudge`. done_when: `LeetCodeAnswers` is reported, and a public library type with no caller is not.
- **N144. A stored fact that follows from another is computed (requested 2026-12-24).** N131 says this of a table's access paths; this is the same rule for constants and lists. A `check-derivable-fact`: a constant that a stated rule computes from a symbol beside it, or a list equal to the keys of another record, is reported. Evidence: `CuratedProblemApplications` spells 1,093 source paths, and every one follows from its solution's type name; `CuratedProblems` lists the same 1,093 types that file already has. Together with `ProblemSpecialization` these are 22,792 lines, 60% of the learning project, and each file changed in at least 100 commits in two weeks. done_when: both are reported, and a path that does not follow from its type is not.
- **N145. A mechanism does not fix a value type it never uses (requested 2026-12-24).** A `check-needless-value-type`: a type that stores and passes values of a concrete type, and applies none of that type's operations to them, is reported as able to take any type. Evidence: `ComputationGraph` in `Relations/Graphs/Acyclic/` holds only `double`, and does nothing with it but keep it and hand it on. So the learning program, whose pages are what such a graph is for, cannot use it. done_when: `ComputationGraph` is reported, and a type that adds or compares its values is not.
- **N146. A claim kept only as text is reported (requested 2026-12-24).** A sentence that states a theorem is not code: nothing computes it and no test can fail because of it, yet its file can be named as evidence. A `check-text-only-claim`: a type whose every member is a constant text, and which no code reads, is reported, and so is an evidence entry whose file holds nothing else. Evidence, at `7b0cbac2a`: 26 types hold only constant text, nothing reads 14 of them, and all 14 state theorems, `ForcingTheorems` and `WeilTheorems` among them. The list of them in this file was made by reading and has nine. [COVERAGE-OUTLINES.json](COVERAGE-OUTLINES.json) named four files that hold only such a type. `23ee21f79` corrected the entries and removed or replaced nine of the types; five remain. done_when: on `7b0cbac2a` the 14 types and the four evidence entries are reported, and a type of message texts that code reads is not.

Program Y (owner, 2026-12-24) adds eighteen more, N147 to N164, and corrects N129 and N130. It withdraws N105 and replaces the placement half of N104 with N149. The counts were read from declarations at `b96620fdf`, so they say about how large each problem is.

- **N147. A structure built from a parent uses the parent (requested 2026-12-24).** A type can name its parent and still do the parent's work itself. A `check-derivation-used`: a type declared as built from another calls or constructs it, does not repeat its checks, and adds one condition or operation; a type that adds several says so and is recorded as partly specialized. Extends N52, which only asks for the parent's name. No real type is known yet that keeps its parent and never uses it, so the first case is planted. `PositionalDagAsRightToLeftBinaryTree` calls its parent and must pass. `LeftistHeap`, `SkewHeap` and `RandomizedMeldableHeap` declare no parent, although each carries the same merge: that is the work of Program Y and not a finding of this rule. done_when: a test parent that counts its calls shows a stored but unused parent is reported, and each step of Program Y's first proof passes.
- **N148. What is declared is compared with what the code does (requested 2026-12-24).** A `check-declared-against-observed`: every declared relationship is looked up in the calls, type arguments and constructions the compiler reports. Declared but not found, and found but not declared, are two different findings, and a use the compiler cannot resolve is reported as unread rather than clean. Evidence: `StrategyDimensionDeclarations` checks its 7,152 lines against each other and not against the code. A sentence such as "a DAG has unique ancestry" is prose and stays outside this rule. done_when: a declaration that names a type its signature does not have is reported, a use nobody declared is reported apart from it, and `QueueInSkewHeap`, whose declaration is true, passes.
- **N149. A type lives where what defines it lives (requested 2026-12-24).** A `check-home-follows-definition`: a type sits at or below the folder of the shape it is built from; one built from no shape sits at or below the contract it implements; a type with several candidates declares which one is its home. A contract that several shapes answer is filed apart from them, as §13.3 rules. Only the home is judged, never who may use the type. Replaces N105 and the placement half of N104, and agrees with N12. Evidence: of 635 public types that implement exactly one contract for others to use, 460 sit with it. Of the other 175, 110 implement a contract in `Capabilities/`, and 65 are the first to look at; 918 name no contract and are reported as undeclared, not as misplaced. done_when: `AvlTree` passes where it is and is reported when it is moved into a folder of neither its shape nor its contract, and the 65 are judged one by one.
- **N150. A computation does not look up what it could list (requested 2026-12-24).** A `check-cost-follows-access`: code that asks a lookup for every pair is reported: against the caller where the same data can list its neighbours, and once against the contract where the contract has no way to list them; a test counts the reads and holds them to the declared cost. Evidence: `MarkovChains.Step` asks for all `V²` transitions of a chain that has about `V`, and `IMarkovChain` offers a transition between two states and no list of neighbours. done_when: `IMarkovChain` is reported, and the shared weighted step passes with reads proportional to vertices plus edges.
- **N151. A kept result equals a rebuilt one (requested 2026-12-24).** A `check-kept-equals-rebuilt`: every type that stores results derived from its input and updates them has a test that compares it, after generated sequences of updates, with a fresh build. done_when: a Fenwick tree with one wrong update step fails, and a type with no such test is reported.
- **N152. A law the text requires is in the constraint (requested 2026-12-24).** A `check-stated-requirement`: where a comment or summary says a computation needs a law, the type constraint asks for it, or the summary states it as a condition on the input. A model may find the sentence; the comparison with the constraint is made on the code. Evidence: `AlgebraicPathClosure` said it needs idempotent addition and accepted any semiring, so `[1]` under counting became 2. In xvpe, `Parallel_Prefix_Sum` asks for addition and also relies on order not mattering: it adds each block's offset on the right. done_when: that version is reported, and the corrected one passes.
- **N153. Overlapping input and output is decided (requested 2026-12-24).** A `check-overlap-decided`: an operation that takes an input span and an output span of one element type decides overlap in its code: it asks whether the two overlap and refuses what it cannot handle, or hands both to a member that does. A test covers both. A sentence about overlap is not enough. Evidence: `Scan.Exclusive` over its own input gave 0, 0, 0, 0 instead of 0, 2, 5, 9. done_when: that version is reported, and the corrected one passes.
- **N154. Interchangeable things say how they differ (requested 2026-12-24).** A `check-difference-kind`: members of a strategy family declare whether they differ in model, approximation or implementation, and the tests match. Implementations must give equal answers, approximations agree within a stated error, and models each satisfy their own laws. done_when: an approximation compared for exact equality is reported, and so is an implementation compared with a tolerance and no stated reason.
- **N155. A drafted declaration counts once it is confirmed (engine, requested 2026-12-24).** nomos hands a missing declaration to a coding agent as a task, and records who drafted the answer and which check confirmed it. An unconfirmed draft satisfies no rule, and a confirmation lapses when the code it rests on changes. Without this, a model that writes the statement and a rule that reads it agree with each other and prove nothing. done_when: a false draft is refused by the check, a true one is accepted with its confirmation recorded, and editing the code makes it unconfirmed again.
- **N156. A judged finding is marked as judged (engine, requested 2026-12-24).** A question code cannot answer goes to a model under nomos's OD-ANALYSIS-023. The finding shows the agreement among its answers, never blocks (the stricter of nomos's two records on this holds), is not judged by the model that wrote the declaration, and moves from review to advice only on people's labels. done_when: a judged finding cannot be set to block, a judge that is also the drafter is refused, and an answer without enough agreement is reported as not judged.
- **N157. Every way to make a value keeps its promise (requested 2026-12-24).** A `check-construction-complete`: what one way to make the type refuses, every other way refuses too: constructors, factories, conversions, reading from a file, and the default value that C# makes without calling a constructor. The default must be a legal value, or using it must fail with a clear message. Evidence: before `07f150691`, `FixedPoint.FromRaw(1, 100)` was refused and `FixedPoint.Zero(100)` was not, and nine public structs had a silent default that their constructors refuse, among them `AtomicNumber`, whose default was 0. Five more were still silent at `10b304080`, among them `GaussLegendreRule`, whose default integrates everything to 0. done_when: the nine and `FixedPoint.Zero` are reported at `52f84bb22` and the five at `10b304080`, and each passes after its repair, and `Rational`, whose default is 0/1, passes.
- **N158. A guarantee in a type is used (requested 2026-12-24).** A `check-guarantee-used`: a check of something the parameter's type already guarantees is reported, and so is a checked value that is unpacked and handed on as a plain number. A check is never called unnecessary unless N157 holds for the type. No real case is known, so the first is planted; the rule joins the run only when DSA or xvpe has one. done_when: a second check for sortedness on a sorted view is reported, and the same check on a plain array is not.
- **N159. A computation asks for the weakest number it needs (requested 2026-12-24).** A `check-weakest-number`: a constraint on a number type is compared with the operations the code uses, and the unused part is reported. Where a called contract demands the stronger type, that contract is reported and not its caller. Evidence: `PlusTimes` uses 0, 1, + and × and demands `INumber`, which keeps `Rational` out; 23 of 59 files look the same. A constraint that stands for a law, and not for an operation the code uses, says so and passes: C# has no other way to accept only number types that never round. done_when: `PlusTimes` at `e722418a8` is reported, the corrected version passes with its reason, and `Rational` can be used in the same sums and products, through `RingSemiring`.
- **N160. Arithmetic says what happens at its limits (requested 2026-12-24).** A `check-arithmetic-limits`: a conversion that fails is not replaced by a constant, and a result along the way does not overflow when the answer itself fits. That a number type documents its overflow is not checked, because a rule that only confirms a sentence proves nothing. Values that are only nearly equal are never equal for `Equals`, a dictionary key or a sort. Evidence: before `07f150691`, `BracketedRoot` blamed the function when halving its range overflowed; xvpe's `Rational::From_I64` turns 128 into 0 when it is stored in 8 bits; xvpe's `ClosedInterval::Midpoint` is infinite for the widest interval. done_when: all three are reported, and corrected versions pass.
- **N161. Two parts that may run at once do not hold the same memory (Rust, requested 2026-12-24).** A `check-parallel-ownership`: two closures given to an operation that may run them together do not each make a writable view of the same range. A comment saying they write to different places is not enough; the range is split first. Evidence: xvpe's `filter.rs` and `partition.rs` each give both closures the whole output. done_when: both are reported, and a version that splits the output first passes.
- **N162. Recursion has a limit that code or a test shows (requested 2026-12-24).** A `check-recursion-depth`: a function that calls itself, directly or through another, shows what limits its depth: the range is halved each time, a counter runs down, or a declared limit has a test that runs at that size. Otherwise it keeps its own stack. A depth that can equal the size of the input is reported. C# cannot catch a stack overflow, so the whole process stops. Evidence: about 280 functions in 181 files of the library call their own name (read from text, overloads and constructors included, so the true number is lower). At `52f84bb22` `SkewHeap` stops the process after 40,001 ordinary pushes, and `KuhnMatching` and `HopcroftKarpMatching` at 20,000 vertices on each side; `07f150691` turned them and seven others into loops. done_when: those three are reported at `52f84bb22`, `LeftistHeap`, whose merge depth is logarithmic, passes with its declared limit and the test for it, and a test runs each repaired one on input ten times as deep as the input that stops it today.
- **N163. What a component reaches on the machine is reported for each build (requested 2026-12-24).** A `check-machine-reach`: for each build configuration, list the clock, threads, files, sockets, devices, window and randomness a component reaches, including through the dependencies that configuration really selects. A component that declares fewer is reported, and so is one that says it is portable and is never built for that target. What is passed in is listed apart from what is taken from the surroundings. This extends N31, which looks at one function at a time. Evidence: xvpe's `xvpe-world` depends on the thread pool and `xvpe-diagram-editor` on egui and a hosted clock, and only the folder they are in says anything about it. done_when: both are reported with the path of dependencies that leads there, and a component that takes a clock as a parameter passes.
- **N164. A check is replaced only by one that refuses at least as much (requested 2026-12-24).** A `check-replacement-covers`: before a check is removed in favour of another, both run on the same code and on the old one's failing cases. Whatever only the old one refuses is listed, and each entry needs a person's reason. Evidence: xvpe's tier order may give way to N163, and DSA's tier matrix to a check for cycles between families. Measured on 2026-12-24: xvpe's six engine tiers refuse 15 directions of dependency, and N163 accounts for three of them. The rest need a declared purpose, so that general code does not depend on code for one product (drafted and confirmed under N155), and a written order of the families, which N10's check reads. done_when: a replacement that misses one planted case is refused, and one that covers all of them passes.

The owner's review of `Cardinal` (2026-12-24) adds four more, N165 to N168. `Cardinal` keeps a finite count and a beth index as two fields, though a cardinal is one quantity. The counts were read from text at `3cb851696`, so they say about how large each problem is.

- **N165. One value is kept as one quantity (requested 2026-12-24).** A `check-alternating-fields`: a type is reported when two signs hold together. Its constructors and factories fill its fields in turn, each leaving at a constant what another one fills; and its members ask which case holds before they read one of them. One sign alone is not enough. The remedy is the first of these that fits: (a) an existing type already holds all the cases in one order or structure, so keep that one value; (b) the cases are any type with a few points added, so write that once as a type of its own and build the others from it; (c) the cases share no quantity, so make them a closed set (N167). The rule reports the two signs and the candidate that N168 finds. Which remedy fits is drafted by a model and confirmed under N155, and a stated reason to keep the fields passes. A type whose shape a file format or an outside interface fixes also passes. It extends N129, which asks when a plain number deserves a type. Evidence: `Cardinal`, whose every value is a position in the order 0, 1, 2, … ℶ0, ℶ1, … and so an `Ordinal`: 11,718 comparisons with that version gave no difference. `AffinelyExtendedReal` and `ProjectivelyExtendedReal` each write "a number type with ends added" for themselves, which is (b). In Rust, xvpe's `TreeOutcome` holds `toggled` and `selected` and never both, and its `DatedDocument` holds an instant or a refusal. done_when: those five are reported; `Bitboard256`, `QubitOperations` and `LinearTerm` pass, which fill their fields in turn but use them all; and xvpe's `ResponseDocument` and `ExitOutcomeDocument` pass, whose shape is a file's.
- **N166. A member answers for every value of its type (requested 2026-12-24).** A `check-partial-member`: a property, or a method without arguments, that throws for some legal values of its type is reported. It gets a form that says whether there is an answer (`TryGetCount`), or it moves to a narrower type on which there always is one. Failing only for a default that no constructor allows is N157's repair and passes. Evidence: six such properties in five files: `Cardinal.Count` and `BethIndex`; `GluedTriangles.Genus`, which only a closed surface in one piece has; `RootSystem.HighestRoot`, which only a connected system has; and `NextVictim` in two eviction policies, which an empty cache has not. done_when: the six are reported, and `HalfLife.TotalSeconds`, which fails only for the default, passes.
- **N167. The cases of a value are closed, and a new case fails the build (requested 2026-12-24).** A `check-cases-closed`: a base type whose derived types are its cases either cannot be derived from outside, or declares that others may add cases. A choice over a closed set names every case, and a last arm that catches the rest and throws is reported with the cases it hides. The compiler cannot list the cases of an open base, so nomos does. When DSA moves to C# 15, a `union` gives the same from the compiler, with one limit: its default holds nothing and a choice over that throws, so N157 applies. Evidence: of 29 `abstract record` families in the library, 3 are closed by a private constructor. 39 of 119 `switch` expressions end in an arm that throws, about 18 of them over such a family. done_when: a case added to a copy of `HmTerm` is reported at every `switch` that lacks it, one of the three closed families passes, and a family declared open is asked only for its last arm.
- **N168. One order is written once (requested 2026-12-24).** A `check-same-comparison`: comparisons of two types that have the same structure once names are removed are reported together, unless one is built from the other or both from a shared part. A comparison of a single field passes. The report is also the candidate for N165: a type whose order repeats another's may be a position in it. Evidence: of the library's nine `CompareTo` bodies, three are one body, "first by the part, then inside it": `Ordinal`, `Cardinal` and `AffinelyExtendedReal`. The library has `LexicographicOrder` for this and none of the three uses it. done_when: the three are reported together; `AtomicNumber`, `MassNumber` and `HalfLife` pass; and `Cardinal` leaves the group once it is built from `Ordinal`.

The compiler tests of 2026-12-24 for Program Y add four more, N169 to N172.

- **N169. A law is claimed at the strength it has, and its test can fail (requested 2026-12-24).** A `check-law-strength`. A type that claims an exact law for an element type whose operation rounds is reported; it says "up to rounding" in its type, or it stops accepting such elements. And a test of a law is run on its own values with rounding watched: when nothing rounds for a type that can round, the test cannot show the difference and is reported. A third sign is a loop that reads values it has already changed and asks only for a rounding law: it states a condition of its own. It extends N152, which asks that the law is in the constraint, and N30, which asks that a broken law is caught. Evidence: `Addition`, `PlusTimes` and `MaxTimes` accept any `INumber`, `double` among them, and say "up to rounding" only in comments. `SemiringLawTests` tries `PlusTimes<double>` on -1.5, 0, 0.25, 1 and 6, where none of the 125 triples can fail; on 0.1, 0.2, 0.3, 0.7 and 1.1, 59 do. `AlgebraicPathClosure` over `FloatingMinPlus<double>` is off by 3.8 at 40 points whose distances are all below 10. done_when: `PlusTimes<double>`, that test and that closure are reported at `e722418a8`, `PlusTimes<long>` passes, and a rounding witness tested against a stated bound on values that round passes.
- **N170. A decision that two parts share is made once (requested 2026-12-24).** A `check-shared-decision`: a composition that takes the same decision for two of its parts, such as an order, a rounding or a way to compare, is reported unless one is derived from the other or a test shows that they may differ. Given two different ones, the parts disagree and the answer is wrong without an error. It extends N168, which finds the same order written twice. No real case is known yet, so the first is planted: a path search that takes its queue's order beside its semiring. done_when: the planted search is reported, `SemiringPathSearch`, which derives the order through `SemiringOrder`, passes, and so does an operation whose two inputs may be sorted differently and whose test says so.
- **N171. A composition stays within what the compiler merges (requested 2026-12-24).** A `check-merge-depth`: a composition nested deeper than the compiler turns into one piece of code is reported with its depth, and so is a strategy without state that is a class and is called inside a loop. The limits are measured for each compiler version and kept as data, with the program that measures them. It extends N15 and N27, which ask for a struct and know nothing of depth or loops. Evidence: .NET 10 merged 20 nested struct strategies and left calls at 21, and merged no class at any depth. Rust merged 32 and left a call at 64. The deepest nesting of types in the library is 5, and 79 constraints ask for a class; the first run sorts those into objects with state and strategies without. done_when: a planted composition of 21 is reported for .NET 10 and one of 20 passes, a class without state called in a loop is reported, and an object with state is not.
- **N172. A choice made while running is made once (requested 2026-12-24).** A `check-choice-in-loop`: a loop that asks on every pass for a setting that cannot change during the loop, in order to pick between implementations, is reported. The choice moves in front of the loop and picks from a short list of named compositions. A list that multiplies out every combination of settings is reported too, with its size. No real case has been looked for yet, so the first is planted. done_when: the planted loop is reported, the same loop with its choice in front passes, and a choice that depends on the item passes.

The waivers behind N5 to N9 are provisional (owner, 2026-12-08): they keep their expiry, are not made permanent and are not widened to families; each is removed when Nomos's rule understands the case. Not a Nomos defect but a gap in the tooling around it: no built `check.exe` ships, and the personal sweep
wrappers have no source, so a session builds `check.exe` itself (recorded in the Program S lint entries).

## Where each proposed rule went

The discussion proposes 620 rules and its companion document 30 more. This table gives each of the 650 one home, so that
none is lost and none is built twice. 36 numbers are used for two different rules, so none of the numbers is adopted.
Each home was chosen from the one-line text of the rule. Whoever builds an N-rule reads its sources again, and may
move one.

| Home | Rules | Meaning |
| --- | --- | --- |
| N1–N146 | 272 | An N-rule that existed before this discussion covers it |
| N147–N164 | 198 | One of the eighteen rules this discussion added |
| T | 13 | The compiler or an established tool checks it; nomos runs the tool |
| J | 27 | Code cannot answer it. A judged question under N156 |
| M | 21 | Measured and reported. It becomes a rule when a repository sets a limit |
| W | 110 | About one pattern. It applies where a repository says it uses the pattern, and is built when the first one does |
| P | 9 | A statement, not a rule. It is in the text above |

`REC@1263` is the family REC that starts at line 1263 of the discussion, because some names are used twice. Numbers are
the rule numbers within the family.

| Subject | Family | Homes |
| --- | --- | --- |
| Strategies, families, specialization, references | RSC@373 | 1 → N38; 2–3 → N140; 4 → J; 5 → N140; 6 → N145; 7 → N154; 8 → N27; 9 → N140; 10 → N22; 11 → N140; 12 → N30; 13–14 → N49 |
| Strategies, families, specialization, references | FAM@633 | 1 → N38; 2 → N154; 3 → N116 |
| Strategies, families, specialization, references | REF@636 | 1 → N154; 2 → J; 3 → N154 |
| Strategies, families, specialization, references | CTT@641 | 1–2 → N30; 3 → N73 |
| Strategies, families, specialization, references | DIF@644 | 1 → N60; 2–3 → N154 |
| Strategies, families, specialization, references | FUS@519 | 1 → N154; 2 → N140; 3 → N161; 4 → N61; 5 → N60 |
| Strategies, families, specialization, references | SPC@524 | 1 → N145; 2 → N44; 3 → N122; 4 → N41 |
| Strategies, families, specialization, references | SPC@4155 | 1 → N46; 2–3 → N41; 4 → N44; 5 → N30; 6 → N60; 7 → N47; 8 → M; 9 → N152 |
| Strategies, families, specialization, references | REF@4130 | 1 → N52; 2 → N45; 3–5 → N147; 6 → N30; 7 → N158; 8 → N32 |
| Strategies, families, specialization, references | REAL@7624 | 1 → N38; 2 → N46; 3 → N148; 4 → N44; 5 → N30; 6–7 → N154; 8 → N60; 9 → N152; 10 → N154 |
| Strategies, families, specialization, references | NREP@10256 | 1 → N14; 2 → N140; 3 → N154; 4 → N30; 5 → N154; 6–7 → N85; 8 → N79 |
| Policies, mechanisms, roles | POL@409 | 1–2 → N140; 3 → N28; 4 → N118; 5 → N28; 6 → N73 |
| Policies, mechanisms, roles | POL@8458 | 1–2 → N140; 3 → N118; 4 → N36; 5 → N30; 6 → N157; 7 → N44; 8 → N73 |
| Policies, mechanisms, roles | MEC@4143 | 1 → N132; 2 → N133; 3 → N140; 4 → N50; 5 → N145; 6 → N157; 7 → N32 |
| Policies, mechanisms, roles | MECH@8445 | 1 → P; 2–4 → N148; 5 → N32; 6 → J; 7 → N163; 8 → N155 |
| Contracts, generic code, too much abstraction | CAP@462 | 1 → N19; 2 → N28; 3 → N14; 4–5 → N28; 6 → N45 |
| Contracts, generic code, too much abstraction | ISP@470 | 1–4 → N28 |
| Contracts, generic code, too much abstraction | GEN@493 | 1 → N159; 2 → J; 3 → N47; 4–5 → J |
| Contracts, generic code, too much abstraction | BRG@488 | 1 → N49; 2 → N46; 3 → N154 |
| Contracts, generic code, too much abstraction | TER@500 | 1 → N27; 2 → N14; 3 → N140; 4 → M; 5 → N61 |
| Contracts, generic code, too much abstraction | ABS@671 | 1–3 → J; 4 → N47; 5 → N49; 6 → P; 7 → N45; 8 → N145; 9 → N126 |
| Contracts, generic code, too much abstraction | TCOST@11513 | 1 → N129; 2 → M; 3 → N158; 4 → N61; 5 → J; 6 → N61; 7 → M; 8 → P |
| Laws, functions, folds, rewriting | ALG@937 | 1 → N152; 2 → N159; 3 → N30; 4–7 → N152; 8 → N160; 9 → N146; 10 → N154 |
| Laws, functions, folds, rewriting | ALG@4169 | 1 → N149; 2–3 → N159; 4 → N14; 5 → N145; 6 → N150; 7 → N160; 8 → N154 |
| Laws, functions, folds, rewriting | FUN@1116 | 1 → T; 2 → N36; 3 → N31; 4 → T; 5 → N35; 6 → M; 7 → N154; 8 → N162 |
| Laws, functions, folds, rewriting | REC@1263 | 1 → N140; 2 → N162; 3 → N30; 4–5 → N162; 6 → N154; 7 → N152; 8 → N35 |
| Laws, functions, folds, rewriting | CAT@1376 | 1 → N30 |
| Laws, functions, folds, rewriting | FTR@1377 | 1–2 → N30 |
| Laws, functions, folds, rewriting | APP@1379 | 1 → N30; 2 → N35 |
| Laws, functions, folds, rewriting | MND@1381 | 1 → N30; 2 → N35 |
| Laws, functions, folds, rewriting | NAT@1383 | 1 → N30 |
| Laws, functions, folds, rewriting | CTX@1384 | 1 → W |
| Laws, functions, folds, rewriting | EQN@1734 | 1 → N152; 2 → N154; 3 → N160; 4–5 → W; 6 → N61; 7 → N64; 8 → W |
| Laws, functions, folds, rewriting | TRN@2644 | 1–2 → N152; 3 → N154; 4 → N161; 5 → N162; 6–7 → N154; 8 → N44 |
| Laws, functions, folds, rewriting | INT@1630 | 1 → N140; 2 → N154; 3 → N39; 4 → N77; 5 → N152; 6–7 → W |
| Laws, functions, folds, rewriting | OPT@1539 | 1–3 → W |
| Laws, functions, folds, rewriting | ZIP@1542 | 1 → W |
| Laws, functions, folds, rewriting | PST@1537 | 1 → N30; 2 → N127 |
| Laws, functions, folds, rewriting | FCS@1534 | 1 → N36; 2 → N32; 3 → N90 |
| Data types, guarantees, lifecycles | ADT@1039 | 1–2 → N129; 3 → J; 4 → T; 5 → N39; 6–7 → N129 |
| Data types, guarantees, lifecycles | TST@508 | 1 → N129; 2 → N122; 3 → N157; 4 → N158; 5 → T |
| Data types, guarantees, lifecycles | TYPE@11461 | 1 → N129; 2 → J; 3–7 → N129; 8 → N158 |
| Data types, guarantees, lifecycles | INV@11474 | 1 → N14; 2–4 → N157; 5 → N32; 6 → N127; 7 → N157; 8 → N113; 9 → N158; 10 → N157 |
| Data types, guarantees, lifecycles | VAL@11489 | 1–5 → N158; 6 → N122; 7 → N130; 8 → N158 |
| Data types, guarantees, lifecycles | STATE@11502 | 1–2 → J; 3 → N129; 4 → N32; 5 → T; 6 → N99 |
| Data types, guarantees, lifecycles | BLD@626 | 1–2 → N157 |
| Numbers | NUM@10204 | 1 → N159; 2 → N145; 3 → N14; 4 → N39; 5 → N160; 6–8 → N159 |
| Numbers | ARITH@10217 | 1–4 → N160; 5–6 → N152; 7–8 → N160 |
| Numbers | CONV@10230 | 1–3 → N160; 4 → N129; 5 → N160; 6 → N157; 7 → N160; 8 → N98 |
| Numbers | PREC@10243 | 1–2 → N154; 3 → N160; 4 → N162; 5 → N154; 6 → N62; 7 → N154; 8 → N34 |
| Numbers | NEXP@10552 | 1 → N160; 2 → N46; 3 → N140; 4 → N154; 5–6 → N85; 7 → N157; 8 → N79; 9 → N44; 10 → N154 |
| The tree and its foundations | TREE@5630 | 1 → N17; 2–3 → N13; 4 → N49; 5 → N133; 6 → N147; 7 → N44; 8 → N45; 9 → N148; 10 → N149; 11 → N39; 12 → N116; 13 → N18; 14 → N57; 15 → N149; 16 → N148 |
| The tree and its foundations | PRIM@6613 | 1 → J; 2 → N52; 3 → N148; 4 → N18; 5 → P; 6 → N52 |
| The tree and its foundations | REC@6624 | 1–2 → N147; 3 → P; 4–5 → N147; 6 → N140; 7 → P; 8 → N44 |
| The tree and its foundations | ORG@6637 | 1–2 → J; 3 → N13; 4 → N149; 5 → P; 6 → N149; 7 → N17; 8 → N56 |
| The tree and its foundations | CROSS@6650 | 1 → N133; 2 → N154; 3 → N18; 4 → P; 5 → N56; 6 → N148 |
| Domains, units, formulas, models | SEM@7572 | 1 → N52; 2–3 → N45; 4 → N49; 5 → N145; 6 → N154; 7 → J; 8 → N149 |
| Domains, units, formulas, models | DOM@7585 | 1 → N118; 2 → N45; 3 → N133; 4 → N128; 5 → N145; 6 → N56; 7–8 → N155 |
| Domains, units, formulas, models | DIM@7598 | 1–3 → N129; 4 → N160; 5–7 → N129; 8 → N154 |
| Domains, units, formulas, models | FORM@7611 | 1 → J; 2 → N133; 3 → N152; 4 → N160; 5 → N44; 6–7 → W; 8 → N133 |
| Domains, units, formulas, models | MODEL@8484 | 1–4 → N155; 5 → N154; 6 → N146; 7–8 → N155; 9 → N113; 10 → N154 |
| Benchmarks, instruments, replay, faults | BMK@649 | 1 → N62; 2–3 → N60; 4 → N88; 5 → N60; 6 → N154; 7 → N59 |
| Benchmarks, instruments, replay, faults | INS@656 | 1 → W; 2 → N154; 3 → N60 |
| Benchmarks, instruments, replay, faults | RPL@661 | 1 → N76; 2 → N77 |
| Benchmarks, instruments, replay, faults | FLT@663 | 1–3 → W |
| Resources, effects, platform, composition root | EFF@1441 | 1 → N31; 2 → N36; 3 → T; 4 → N163; 5 → N35; 6 → N34; 7 → N33; 8 → M |
| Resources, effects, platform, composition root | ENV@9296 | 1–5 → N163; 6 → N76; 7 → N33; 8–9 → N163; 10 → T |
| Resources, effects, platform, composition root | ARCH@9339 | 1 → N163; 2 → N148; 3 → N142; 4 → N163; 5 → N31; 6 → N163; 7 → N22; 8 → N164 |
| Resources, effects, platform, composition root | DIP@477 | 1 → N10; 2 → N134; 3 → N10; 4 → N31; 5 → N22 |
| Resources, effects, platform, composition root | ADP@484 | 1 → N134; 2 → N163; 3 → N160; 4 → J |
| Resources, effects, platform, composition root | CRT@597 | 1–2 → N163; 3 → N31; 4 → T; 5 → J; 6 → N163 |
| Resources, effects, platform, composition root | RES@605 | 1 → N163; 2 → N33; 3 → N99; 4 → N33; 5–6 → N163 |
| Resources, effects, platform, composition root | NSD@613 | 1 → T; 2 → N108; 3–4 → N163; 5 → N31; 6 → N163; 7–8 → T |
| Resources, effects, platform, composition root | DIN@624 | 1 → T; 2 → N31 |
| Resources, effects, platform, composition root | FAC@625 | 1 → T; 2 → W |
| Resources, effects, platform, composition root | CFG@627 | 1 → N157; 2 → J |
| Resources, effects, platform, composition root | PAD@628 | 1 → N10; 2 → N163 |
| Subsystems, presentation, interaction, state run over time | SYS@9283 | 1 → N148; 2 → N118; 3 → P; 4–5 → N163; 6 → N140; 7 → N10; 8 → N44 |
| Subsystems, presentation, interaction, state run over time | PROJ@9313 | 1 → J; 2 → N142; 3 → N163; 4 → J; 5 → N140; 6–7 → J; 8 → N163 |
| Subsystems, presentation, interaction, state run over time | INT@9326 | 1 → W; 2 → N163; 3 → W; 4 → N32; 5–6 → W; 7 → N163; 8 → W |
| Subsystems, presentation, interaction, state run over time | OPM@8471 | 1–3 → N32; 4 → N33; 5 → N31; 6 → N90; 7 → N154; 8 → J |
| Compiled code and memory layout | MON@530 | 1–6 → M |
| Compiled code and memory layout | DOD@539 | 1–5 → M |
| Compiled code and memory layout | PEV@546 | 1–2 → M |
| Compiled code and memory layout | HCP@547 | 1–2 → M |
| Named patterns | PIP@417 | 1–5 → W; 6 → N154; 7 → W |
| Named patterns | DFG@426 | 1–6 → W; 7 → N151; 8 → W |
| Named patterns | INC@553 | 1–3 → N151 |
| Named patterns | CMP@436, DEC@442, ARN@548, POLR@549, BAT@550, FLY@551, LAZ@552, FSM@557, HSM@558, CMD@559, EVS@560, OBS@561, PUB@562, RED@563, MEM@564, BHT@565, PRC@570, FRK@571, SCG@572, STL@573, ACT@574, REA@575, PRO@576, BKP@577, STC@578, SWR@579, RCU@580, PAR@581, SHD@582 | all → W |
| Not in a named family | Review of DSA, line 3528 (rules without numbers) | 1 → N152; 2 → N30; 3 → N160; 4 → N153; 5 → N116; 6 → N148; 7 → N154; 8 → N45; 9 → N88; 10 → N60; 11 → N148; 12 → N20; 13 → N113; 14 → N116 |
| Not in a named family | Companion document, UNI | 1 → N17; 2 → N149; 3 → N18; 4 → N22; 5 → N51; 6 → N133 |
| Not in a named family | Companion document, DER | 1 → N45; 2 → N30; 3–5 → N147; 6 → N158; 7 → N147; 8 → N148 |
| Not in a named family | Companion document, CAP | 1–2 → N152; 3–4 → N18; 5 → N160; 6 → N151; 7 → N150; 8 → N28 |
| Not in a named family | Companion document, STR | 1 → N44; 2 → N46; 3 → N140; 4 → N30; 5 → N44; 6 → N60; 7 → N116; 8 → N113 |

N-rules by how many proposals they absorb: N154 38, N163 29, N160 22, N129 20, N140 20, N30 20, N152 18, N148 13, N157 13, N147 12, N158 12, N44 12, N28 10, N32 10, N60 10, N155 9, N45 9, N145 8, N159 8, N31 8, N133 7, N149 7, N14 6, N162 6, N18 6, N49 6, N116 5, N151 5, N33 5, N35 5, N46 5, N61 5, N10 4, N113 4, N118 4, N22 4, N36 4, N39 4, N52 4, N85 4, N122 3, N13 3, N17 3, N38 3, N41 3, N47 3, N56 3, N73 3, N127 2, N134 2, N142 2, N146 2, N150 2, N161 2, N27 2, N34 2, N62 2, N76 2, N77 2, N79 2, N88 2, N90 2, N99 2, N108 1, N126 1, N128 1, N130 1, N132 1, N153 1, N164 1, N19 1, N20 1, N50 1, N51 1, N57 1, N59 1, N64 1, N98 1.
