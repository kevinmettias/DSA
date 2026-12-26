# DSA improvement worklist — programme records

This file holds detailed programme specifications and decision records moved from
[IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md) on 2026-12-21. The headings and item ids
are unchanged; the active ledger, owner queue and recorded objectives stay in
IMPROVEMENT-WORKLIST.md and the closed history stays in IMPROVEMENT-WORKLIST-HISTORY.md.

Navigation: [DOCUMENTS.md](DOCUMENTS.md) · [IMPROVEMENT-WORKLIST-REFERENCE.md](IMPROVEMENT-WORKLIST-REFERENCE.md).


### L12 phase 5: work items (written 2026-12-09; specified, not authorized)

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#l12-phase-5-work-items-written-2026-12-09-specified-not-authorized).

**Not started: phase 5 follows phase 4, which the owner's 2026-12-04 directive deferred with the
LeetCode tiers.** The review of 2026-12-09 asked for this specification now, "using the completed
families as evidence", with its prerequisites resolved before implementation. The prerequisites are
P5.0's three questions; every item after it waits for their answers and for the phase's authorization.

Phase 5 connects the three graphs §21.10 and §21.11 describe: the contract graph (capabilities,
refinements, the laws each adds), the implementation graph (general arms, their bound configurations
and dedicated rungs) and the experiment graph (configurations admitted to a comparison, their
workloads and their evidence). Today the first is declared in code and indexed
(`DSAExperimentation.Learning/Generated/relationships.tsv`: implements, requires, uses), while the
second and third are written out by hand, once per consumer:

- *A configuration is spelled out three to five times.* `QueueSmallestFreeAllocator<IntMinBinaryHeap>`
  appears in two law files and two benchmark classes; `SizeIndexedBestFitAllocator<SortedArraySet<long>>`
  and `QueueExpirySet<int, BucketedDeadlineQueue<int>>` each in a law file, a benchmark class and a
  per-class test; `FreeListArena` in five files.
- *Admitting one general arm touched eight files* (41d3fb03b): the arm and its tests, the law
  configurations, the benchmark arms and their harness test, the records, the index and the waivers.
- *Eleven law files list configurations by hand* (`*Laws.cs`, a nested class per configuration with
  its `Create`), and 67 strategy-swap classes list their arms by hand, a `[Benchmark]` method each.
- *Comparability lives apart from both:* `ArmAgreement.IncomparableAnswers` names the benchmarks whose
  arms differ by design, and a configuration's status (§21.10's seven) is recorded nowhere but prose.

- **P5.0 Prerequisites — ANSWERED 2026-12-10 by the owner.** Sequencing: yes, the library slice (P5.1 to P5.5)
  starts now, before phase 4. Home: a new `DSAExperimentation.Experiments` assembly, as recommended. Format: the
  owner asked for the most extendable, maintainable and flexible answer for the project's long-term goals, and the
  loop's answer, recorded as the decision, refines (a). Each family's declaration class holds one static factory
  method per configuration. The method's return type is the configuration's closed type (compiler-checked), its body
  the construction, which an attribute alone cannot hold (`new PriorityBalance(new Random(seed))`), and an attribute
  on it the name, rung, role, status and comparability. A source generator reads them through the semantic model,
  not as syntax, and emits the law-suite classes and benchmark arms. The Learning index exports the same
  declarations as rows (P5.4), so Study Lab and a later Rust reconstruction read data, not C#. (b) was declined
  because a table parsed as syntax loses the compiler's checks, and (c) because a TSV source holds types as strings
  no compiler sees; a TSV stays as the generated export. Phase 5's library slice is authorized.
  The original questions follow.
  - *Sequencing.* May phase 5's library slice (P5.1 to P5.5, strategy-swap families only) start
    before phase 4, whose LeetCode-tier work stays deferred? Phase 5's catalog half (one model behind
    `CatalogStrategy`'s reflection and the benchmark generator's Roslyn pass) and its repeat of P4.3's
    registration test stay behind phase 4 either way. Recommendation: yes for the library slice; it
    touches no LeetCode tier and no catalog file.
  - *Declaration format.* (a) Attributes on one declaration class per family, read by a source
    generator - the repository already declares scopes this way (`BenchmarkScopeGenerator`); (b) a
    static C# table the generator parses as syntax; (c) an external TSV. Recommendation: (a); the
    configurations are closed generic types the compiler checks, and an attribute keeps each beside
    its construction.
  - *Where declarations live.* Tests and Benchmarks both consume them and neither may see the other,
    so a declaration assembly referenced by both (it references `DSAExperimentation` only), with the
    generator emitting into each consumer. Recommendation: `DSAExperimentation.Experiments`.

- **P5.1 Configuration declarations — BUILT 2026-12-14** (ARCHITECTURE §17.10's decision log).
  - Built: `DSAExperimentation.Experiments` declares eight families' 59 configurations in the owner's format, one
    class per family carrying `[Family]` and one attributed factory method per configuration, read by
    `FamilyDeclarations`. `FamilyDeclarationsTests` and `FamilyDeclarationsBenchmarkTests` hold the declared sets
    equal to the law suites' configurations and the benchmark arms' constructions, baseline and comparability;
    six drift mutations are each caught by their intended test. `BoundedAllocator` is Admitted to the smallest-free
    family with its reason, since that family's law suite cannot configure it. The generator project is P5.2's: P5.1
    reads by reflection, outside every timed arm, so it needed none. Left to P5.4: how a family declares a
    configuration not built (possible, compatible, excluded), which has no factory method to carry a declaration.
  - Why: the evidence above; each family's configurations are one fact written in several places.
  - Change: one declaration per family naming the contract its configurations state
    (`ISmallestFreeAllocator`, `IContiguousAllocator` with its fit refinement, `IExpiringSet<int>`, ...),
    each configuration's name, closed type, construction, rung (§21.10's eight), role (dedicated,
    general, partially bound, problem-minimal), status with its reason when excluded, and whether its
    answers are comparable with the baseline's. Start with the allocation, arena, timed and cache
    families, whose arms map one to one onto configurations.
  - Territory: the new declaration assembly, its generator project, and the declarations of the
    families named. No library type changes.
  - Done when: every configuration of those families is declared once, and the declared set equals
    the set their law files and benchmark classes list today, checked by a test that reads both.
  - Must not: introduce runtime reflection or interface dispatch into any timed arm; change any
    configuration's construction; declare a configuration the current suites do not run.

- **P5.2 Law configurations generated — BUILT 2026-12-14** (ARCHITECTURE §17.10's decision log).
  - Built: `DSAExperimentation.Experiments.Generators` writes the eight families' 58 law configurations into the
    classes marked `[LawConfigurations]`, replacing every hand-written configuration class; the classes keep only
    the seeds, capacity, first number and scope a factory takes and the suite's `Create` does not supply, bound by
    name. Test names, fully qualified with their cases, and counts per configuration are unchanged (178 results
    before and after); a mutation of one arm fails exactly the configurations over it (two arms checked), and two
    generator mutations are caught by the build and by the generator's ten probe tests. Nomos issue N9 (below,
    "Nomos tooling issues") was found here and waived provisionally.
  - Change: the generator emits each family's nested configuration classes (`Laws.<Name>`, deriving
    the family's law suite, `Create` from the declaration) in place of the hand-written `*Laws.cs`.
  - Done when: each replaced family's test names are unchanged (fully qualified, so history compares),
    its test count per configuration is unchanged, and a mutation of one arm still fails exactly the
    configurations over that arm.
  - Must not: weaken or drop a law; generate a configuration whose status is excluded.

- **P5.3 Strategy-swap arms generated — BUILT 2026-12-18 (A/A pending)** (ARCHITECTURE §17.10's decision log).
  - Built: `DSAExperimentation.Experiments.Generators` writes the seven strategy-swap classes' 46 benchmark arms from
    their families' declarations, replacing every hand-written `[Benchmark]` method; each class is partial, carries
    `[ArmConfigurations(typeof(<family>))]` and marks one generic `[ArmTemplate]` method over its configuration, and
    keeps the workload and the values a factory takes. `FamilyAttribute` gains `Incomparable` for the contiguous
    allocator's first-fit/best-fit reason, and `ArmAgreement` retires its hand-written entry for that class.
    BenchmarkDotNet's flat case list is the same 46 names and `workload-fingerprints` is identical before and after;
    five mutations of the generator are each caught by the build or their intended tests; eighteen new probe tests
    cover the generator, writer, template, text, declaration reader and member binding. No new waiver. The
    hand-written-versus-generated A/A remains the phase's measurement pass and has not been run; the done-when's
    timing half is therefore open.
  - Change: for a family whose benchmark arms are one per configuration, the generator emits the arms
    from the declarations - each calling the family's consumer (`AllocationReadings`, `ExpiryReadings`,
    `ArenaReadings`, ...) with the concrete type, as the hand-written arms do - and the baseline arm and
    the comparability flag come from the declaration, retiring that family's `ArmAgreement` entry.
  - Done when: BenchmarkDotNet's case list for each replaced class is identical (names, parameters,
    baseline), and an A/A between the hand-written and generated builds over those classes is inside
    the A/A's own variability (§21.5) - the generation moved nothing it measures.
  - Must not: change what an arm's timed body calls; change a workload or its fingerprint.

- **P5.4 Status and coverage exported — BUILT 2026-12-18** (ARCHITECTURE §17.10's decision log).
  - Built: `DSAExperimentation.Learning` references the declarations assembly and exports every configuration's
    status, rung and role into `relationships.tsv` as `configuration status`, `configuration rung` and
    `configuration role` rows (177 rows for 59 configurations), adding `configuration measured run` and
    `configuration measurement standing` rows whenever a configuration is declared Measured and refusing a
    Measured claim that names neither. `ConfigurationAttribute` gains `MeasuredRun` and `MeasuredStanding`;
    `CoveragePage` generates `Generated/Coverage/README.md` with a per-family table over the review's seven
    levels and each configuration's closed type, role, rung, status and measurement evidence. Declaration and
    coverage tests hold the generated table to the declarations. At this build no configuration claimed Measured;
    the configurations of the classes runs 30 to 36 reproduced now declare it with their run, `Established` standing
    and metric (commits `4fd3d210f`, `9b857da28`, `412a3b9e7`; ARCHITECTURE §21.15).
  - Change: the Learning index reads the declarations and writes each configuration's status, rung and
    role into `relationships.tsv` and a per-family coverage table over the review's levels (family,
    contract, dimension, frontier, composition, experimental, discovery), replacing the hand-kept
    coverage prose.
  - Done when: the generated table agrees with the declarations, and a configuration whose status
    claims "measured" names the run that measured it and whether that run is exploratory or established
    under §21.5 (§21.14's table; §21.16 to §21.18 record what runs 30 to 32 established).
  - Completed 2026-12-23 (`c1e894a68`): P5.1 left it to this item how a family declares a configuration it has not built.
    `UnbuiltConfigurationAttribute` on the family's class names it with its status and reason, and the index and the
    coverage page show it. The six this ledger already recorded are declared.

- **P5.5 The registration law for the library — BUILT 2026-12-18.**
  - Built: `RegistrationLawTests` builds a fixture family, its suite and its marked law and benchmark holders from
    fixed sources, then builds the same sources with one added `[Configuration]` factory in the family declaration
    alone. Both generators run, the consumer is emitted and loaded, and the added configuration appears as a
    generated nested law class whose inherited fact invokes its factory and as an arm in BenchmarkDotNet's case
    list, with the baseline unchanged and the arm invoking its factory. Generated law configuration classes and
    arm methods carry `GeneratedCodeAttribute` naming their generator, and `FamilyDeclarationsTests` and
    `FamilyDeclarationsBenchmarkTests` require that marker on every real family's law configurations and arms, so
    a configuration needing a hand-written test or arm cannot pass as admitted. Existing test names, counts and
    benchmark cases are unchanged.
  - Change: a test admits a fixture configuration through a declaration alone and observes its law
    suite and its benchmark arm appear, with no other file edited.
  - Done when: that test passes, and the next configuration the library gains is admitted that way.
  - Must not: count a declaration that needs a hand-written test or arm as admitted.

- **P5.6 Core DSA families declared — BUILT 2026-12-18** (the review's High concern: experiment coverage
  remained concentrated in the eight mechanism families; its priority 1).
  - Built: sixty-nine core DSA families and 400 configurations were added to the declaration model, taking it to
    77 families and 456 configurations. Twenty-seven generate both law configurations and benchmark arms:
    `WindowAggregateConfigurations` (8), `OrderStatisticSetConfigurations` (5),
    `RangeAddRangeQueryConfigurations` (7), `CommonPrefixConfigurations` (5),
    `ParetoFrontierConfigurations` (2), `PropertyMapConfigurations` (6),
    `MultiPatternMatcherConfigurations` (6), `LowestCommonAncestorConfigurations` (6),
    `IntervalOverlapConfigurations` (8, the sum range tree and difference trees verified as well),
    `PointRectangleCountsConfigurations` (8, the fixed row Fenwick trees and square-root-block rows verified as
    well), `UnweightedRepresentationConfigurations` (5), `DequeConfigurations` (8, six benchmarked and two law
    only), `BoundedDequeConfigurations` (6), `BoundedQueueConfigurations` (5, two renamed to match their arm names)
    `CursorSequenceConfigurations` (3), `MaxXorSetConfigurations` (4), `XorMultisetConfigurations` (4),
    `PrefixMapConfigurations` (6), `RectangleQueryConfigurations` (10, with per-configuration refined law suites,
    the square-root-block rows and the accumulating sum segment tree rows added, the last law only),
    `OrderedSetConfigurations` (14, the red-black, order-statistic treap
    and sized composed configurations law only), `PredecessorsConfigurations` (4), `DisjointSetsConfigurations`
    (10, the admitted direct-over-DisjointSet baseline plus nine contract arms, with `Dedicated` generating the
    `ThroughTheContract` arm through `ArmName`), `KeyedDisjointSetsConfigurations` (10, seven law configurations
    plus three admitted benchmark combinations, with `IndexedHashQuickFind` generating the `IndexedQuickFind` arm),
    `RateLimitPolicyConfigurations` (3, the bucket and GCRA verified under `TokenBucketLimiterLawTests` and the
    sliding window admitted as incomparable by declaration), `SlidingWindowLimiterConfigurations` (5, under
    `SlidingWindowLimiterLawTests`), `QueueConfigurations` (11, with a direct-over-Queue baseline template) and
    `StackConfigurations` (10, with a direct-over-Stack baseline template), replacing hand-written configuration
    classes and arm methods and splitting the prefix-map contract from TrieTests, across twenty-seven benchmark
    classes. Eleven benchmark-only
    experiments also generate arms: `ReduceOrderConfigurations` (2), `TreeFoldEvaluationConfigurations` (2,
    balanced and skewed via `SecondBenchmark`), `FoldTierConfigurations` (3, balanced and skewed via
    `SecondBenchmark`), `VisitGuardConfigurations` (2), `ArrayTreeWalkConfigurations` (2),
    `BinaryTreeRepresentationConfigurations` (11, the binary-tree representation matrix cells),
    `WeightedRepresentationConfigurations` (4, the weighted representation matrix cells),
    `BinaryTreeFoldFormConfigurations` (6, the fold forms moved into the declarations assembly),
    `DecreaseKeyFrontierConfigurations` (5, the decrease-key frontier strategies), `HeapSiftConfigurations`
    (2, the heap-sift strategies), `MeldImplementationConfigurations` (8, the meld queue strategies),
    `ConnectedComponentsOrderConfigurations` (2, the connected-components traversal orders),
    `ShortestPathHeuristicConfigurations` (2, the Dijkstra and A* strategies),
    `GridShortestPathConfigurations` (2, the grid reference-node and value-vertex searches),
    `MergeSortSequenceConfigurations` (5, the merge-sort array and sequence strategies),
    `HammingValueDistanceConfigurations` (2, the Hamming reference-node and value-vertex searches),
    `HammingMutationSearchConfigurations` (2, the Hamming reference-search and value-vertex searches),
    `PointAddRangeQueryConfigurations` (7, the point-add range-query structures),
    `RetrogradeAnalysisConfigurations` (2, the retrograde solve strategies),
    `StateSpaceWalkConfigurations` (4, the state-space map and search strategies),
    `PointAddRectangleQueryConfigurations` (7, the dynamic rectangle benchmark cells),
    `ConnectFourSearchConfigurations` (4, the Connect Four search strategies),
    `GomokuSearchConfigurations` (2, the Gomoku forced-win strategies), `BitboardGameConfigurations` (2, the
    bitboard game forms), `KruskalPartitionConfigurations` (6, the Kruskal partition strategies),
    `BufferCapacityConfigurations` (2, the buffer-capacity churn strategies),
    `SubstringIndexBenchmarkConfigurations` (4, the substring-index query strategies),
    `RightToLeftBinaryTreeConstructionConfigurations` (6, the right-to-left construction strategies) and
    `RightToLeftBinaryTreeReadingsConfigurations` (7, the right-to-left right-side and reverse-in-order strategies,
    the array-view helpers moved into the declarations assembly), their configurations admitted with the reason
    that they have no generic law suite. `PriorityQueueConfigurations` (25),
    `CompleteTreeHeapConfigurations` (14), `MeldablePriorityQueueConfigurations` (16),
    `IndexedPriorityQueueConfigurations` (8), `WeightedSuccessorsConfigurations` (2),
    `MutableSequenceConfigurations` (4), `SubstringIndexConfigurations` (4, with a new substring-index law suite),
    `TrieKeyConfigurations` (6, with hook-based `TrieContractTests`), `RightToLeftBinaryTreeContractsConfigurations`
    (6, with hook-based `RightToLeftBinaryTreeContractTests`), `BinaryTreeOrderContractsConfigurations` (2, with
    hook-based `BinaryTreeOrderContractTests`), `TreeSuccessorContractsConfigurations` (11, with hook-based
    `TreeSuccessorsContractTests`), `DagSuccessorContractsConfigurations` (3, with hook-based
    `DagSuccessorsContractTests`) and `BitboardGameContractsConfigurations` (2, with hook-based
    `BitboardGameContractTests`) generate their law configurations from hand-written law files or new suites,
    leaving their benchmark classes hand-written where the arms are not one per configuration.
    `ConfigurationAttribute.LawSuiteArguments` supplies a multi-parameter suite's extra generic arguments after the
    factory's return type; `LawSuiteShape` and `LawConfigurationWriter` support and validate any suite arity and an
    abstract `Create` or `Build` method (through the suite's bases as well); a suite with no abstract creation
    method (the bitwise sets' static-abstract `Empty`) generates a closed configuration class alone; a
    configuration may name a refined `LawSuite`; `DeclaredFamily.States` matches open generic contract
    definitions; `ArmTemplate` substitutes extra type parameters from the same arguments; `FamilyAttribute` gains
    `SecondBenchmark` for a second workload class sharing the same configurations; `ConfigurationAttribute` gains
    `Template` to select a named `[ArmTemplate]` (generic or non-generic) on a benchmark class declaring several.
    `ArmTemplate(Prepared = true)` generates a field per configuration and a `PrepareDeclaredConfigurations` method
    building them once, with `FamilyAttribute.Preparation` naming the holder's fill method (`Filled`) that wraps
    each construction; this converts the seven use-only twins, `MaxXorSetQueryBenchmarks` and
    `GraphWalkBenchmarks` to generated arms, declared as their families' `SecondBenchmark`.
    `TrieContractTests` closes over a hooks type implementing `TrieKeyConfigurations.ITrieKeyHooks<TTrie, TKey,
    TLetter>` whose static methods draw keys and perform the trie operations, so its generated configurations
    override only `Create`; `RightToLeftBinaryTreeContractTests` closes over a hooks type implementing
    `RightToLeftBinaryTreeContractsConfigurations.IRightToLeftHooks<TTree, TVertex, TChildren, TSlots>` whose `Build`
    and `LabelOf` build each random tree, with generated configurations empty over the declared tree types;
    `BinaryTreeOrderContractTests` closes over
    `BinaryTreeOrderContractsConfigurations.IBinaryTreeOrderHooks<TSource, TVertex, TSlots>` supplying the search
    tree's source, root, node count and vertex values; `DagSuccessorsContractTests` and `TreeSuccessorsContractTests`
    close over hooks types supplying the witness and roots; `BitboardGameContractTests` closes over a hooks type
    supplying the game over a board.
    `ConfigurationAttribute.ArmName` overrides a benchmark arm's name where the historical
    arm name differs from the configuration's (`Dedicated` generating `ThroughTheContract`); the disjoint-sets
    benchmark now generates its direct-vs-contract arms, with `DirectOverDisjointSet` admitted as the
    outside-the-contract baseline.
    `PriorityQueueContractTests` and `IndexedPriorityQueueContractTests` close over `<TQueue, TOrder>`, and the
    indexed stamped-map configuration uses the public `DenseRangeVertices` instead of the tests' internal
    `ArrayVertices` fixture. The Learning index and coverage page are regenerated with all 456 configuration rows.
    Core, Learning, generator/declaration, migrated harness and compatibility tests pass; no benchmark timing run
    was made and P5.3's A/A remains pending.
  - Change: extend the declaration model to the core DSA specialization experiments:
    `DSAExperimentation.Experiments` declares the windows, ordered and order-statistic sets, range-add queries,
    common-prefix queries, substring indexes, rectangle queries, Pareto frontiers, property maps, multi-pattern
    matchers, lowest-common ancestors, interval collections, point-rectangle counters, unweighted and weighted
    graph representations, predecessor relations, disjoint sets, keyed disjoint sets, deques, bounded deques,
    bounded queues, queues, stacks, cursor sequences, mutable sequences, maximum-XOR sets, XOR multisets, prefix
    maps, fold tiers, array tree walks, visit guards, binary-tree fold forms, binary-tree and weighted
    representation matrix cells, decrease-key frontier, heap-sift and meld strategies, the trie-key hooks and the
    four heap contracts; `DSAExperimentation.Experiments.Generators` writes their law configurations and the
    fifty-six benchmark declarations' arms (twenty-seven law-and-benchmark and twenty-nine benchmark-only, the
    latter `ReduceOrderConfigurations`, `TreeFoldEvaluationConfigurations`, `FoldTierConfigurations`,
    `VisitGuardConfigurations`, `ArrayTreeWalkConfigurations`, `BinaryTreeRepresentationConfigurations`,
    `WeightedRepresentationConfigurations`, `BinaryTreeFoldFormConfigurations`,
    `DecreaseKeyFrontierConfigurations`, `HeapSiftConfigurations`, `MeldImplementationConfigurations`,
    `ConnectedComponentsOrderConfigurations`, `ShortestPathHeuristicConfigurations`,
    `GridShortestPathConfigurations`, `MergeSortSequenceConfigurations`, `HammingValueDistanceConfigurations`,
    `HammingMutationSearchConfigurations`, `PointAddRangeQueryConfigurations`, `RetrogradeAnalysisConfigurations`,
    `StateSpaceWalkConfigurations`, `PointAddRectangleQueryConfigurations`, `ConnectFourSearchConfigurations`,
    `GomokuSearchConfigurations`, `BitboardGameConfigurations`, `KruskalPartitionConfigurations`,
    `BufferCapacityConfigurations`, `SubstringIndexBenchmarkConfigurations`,
    `RightToLeftBinaryTreeConstructionConfigurations` and `RightToLeftBinaryTreeReadingsConfigurations`); the
    declarations tests and Learning export cover them.
  - Done when: the core families' law configurations and benchmark arms are produced from declarations and the
    generated-table, declaration, harness and learning checks pass. No priority-1 family area from the review
    remains open; P5.3's A/A measurement pass is the only remaining phase-5 follow-up.

Measurement: P5.3 changes the source of timed code, not its body, so its A/A is the phase's
measurement pass; nothing else in the phase is timed.

### L12 owner decisions of 2026-12-06: work items

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#l12-owner-decisions-of-2026-12-06-work-items).

The owner's answers to four owner-queue entries raised by the external reviews of 2f68b5bc and
fcd6508b, each specified here and authorized by that answer. They change no phase's order: phases 4
to 7 and the 2026-12-04 directive stand, and the research objectives the reviews raised stay
recorded, not authorized ("L12 recorded objectives").

- **O1 Fold `IIndexedSequence` into `IMutableRandomAccessSequence` — DONE (2026-12-06).** Verified:
  no source names `IIndexedSequence` outside the records of its history; `MergeSort`, its two
  witnesses, LC 912 and the tests name `IMutableRandomAccessSequence`; the build, every suite and
  the regenerated index pass.
  - Why: the owner's answer, and §21.9's rule that a refinement adds a capability, guarantee or
    restriction, which `IIndexedSequence` does not.
  - Change: `MergeSort` constrains on `IMutableRandomAccessSequence`; `ArrayIndexedSequence` and
    `DynamicArrayIndexedSequence` implement it directly and keep their names; every solution, test
    and benchmark naming `IIndexedSequence` retargets; `IIndexedSequence.cs` goes; §11.1 becomes the
    fold's record, its former reasoning moved to ARCHITECTURE-HISTORY.md; every other mention in
    ARCHITECTURE.md follows; the index is regenerated.
  - Done when: no source names `IIndexedSequence`; the build and every suite pass; the generated
    index and pages are fresh.
  - Must not: change `MergeSort`'s behaviour, or a witness's name or members.
- **O2 `BipartiteCheck` and `TopologicalSort` on the successor chain — DONE (2026-12-06).**
  Verified: neither file calls `GetChildren`; each runs one private body over `ISuccessors`, its
  static overloads forwarding through `StaticGraphSuccessors`, and each gains a public overload
  taking a successor value and a vertex universe; `BipartiteCheckSuccessorTests` (4) and
  `TopologicalSortSuccessorTests` (3) run them on integer vertices; every existing test passes
  unchanged. Corrected while implementing: the sort stays on the graph tier, not `IDagSuccessors`
  as first written here, because finding cycles at run time is what it is for (§15).
  - Why: the owner's answer, and §3.2's one-body rule.
  - Change: each gets one body over the successor chain (`ISuccessors` with the universe it
    needs), and every existing static overload forwards through `StaticGraphSuccessors`, as
    `ConnectedComponents` does.
  - Done when: neither file calls `GetChildren`; every existing test passes unchanged; a new test
    runs each on a successor-chain witness over value vertices.
  - Must not: remove or rename a public overload, or change an answer or its order.
- **O3 `IFoldEvaluationStrategy` on the successor chain — DONE (2026-12-06).** Verified: the
  interface's one member takes an `ITreeSuccessors` value and a root over `TVertex : notnull`;
  `RecursiveFoldEvaluation` and `IterativeFoldEvaluation` implement it in one body each and keep a
  reference-node `Evaluate` that forwards through `StaticTreeSuccessors`, so every existing caller
  compiles unchanged; `TreeFold`'s strategy overloads forward the same way;
  `FoldEvaluationStrategySuccessorTests` (3) folds through a successor witness of its own and
  matches the static path; every suite passes, the fold benchmarks' arms included. The two
  strategies stay `where TNode : class`, since the reference-node overload names `ITreeTopology`;
  a value-vertex strategy is not part of this item.
  - Why: as O2; the strategy interface is the fold family's last static-only surface.
  - Change: the strategy's member evaluates over an `ITreeSuccessors` value and a vertex root;
    `IterativeFoldEvaluation` and `RecursiveFoldEvaluation` implement it in one body each; callers
    holding a static witness forward through `StaticTreeSuccessors`.
  - Done when: no fold-family member constrains on `ITreeTopology` except an overload that
    forwards; every suite passes; the fold benchmarks' arms answer as before.
  - Must not: change a fold's result or combine order, or drop a reference-node entry point.
- **O4 `represents` in the concept index — DONE (2026-12-06), by the owner's second answer.**
  Starting it showed the first specification did not fit the index: curated relationships render
  only on concept and problem pages, and `relationships.tsv` holds only what the code states. The
  owner chose, from that and a curated alternative, the declaration in code: a library-owned
  `RepresentsAttribute`, `typeof` for the structure, a named interpretation, repeatable, internal
  witnesses kept internal, Declared evidence, the generated index as the one derived output, no
  run-time role, and no attribute for any other kind until a concrete need justifies one.
  Verified: `RepresentsAttribute` sits at `DataStructures/`'s root; the heap array's tree
  (`HeapArraySuccessors`), the Fenwick forests (both successor witnesses and both parent steps, for
  `FenwickTree` and `PrefixFenwickTree`) and the trie's tree and transition witnesses declare it;
  `DeclaredRelationships` writes one Declared row per declaration, the interpretation verbatim in
  the source, and refuses a declaration with no interpretation, a structure outside the library or
  a repeat; `RepresentsDeclarationsTests` (9) cover direction, interpretation, multiple
  declarations, the refusals and the internal witness; the index and pages are regenerated and
  fresh; every suite passes. Not in it: a `composes` row for `Heap` holding its `HeapArray`, which
  §21.4 assigns to composition analysis as Derived evidence, not to a declaration.
- **O5 Measure the static adapters — RECORDED (2026-12-06) for the next measurement pass.** A
  static witness through `StaticGraphSuccessors` and `StaticTreeSuccessors` against the same graph
  through a successor-chain witness, on a traversal and a fold, in two passes and an A/A (§21.5).
  It joins the next measurement pass (P3.4's, deferred by the 2026-12-04 directive) and does not run
  before it.
- **O6 Move the eight graph algorithms to the tier they require — DONE (2026-12-06).** Verified:
  the seven tree-tier types and their tests sit under `Graphs/Dags/Trees/` (`Folding/`, `Reducing/`,
  `Traversal/BreadthFirst/`), `TopologicalSort` and its four ready frontiers under `Graphs/TopologicalSort/`
  with its tests; namespaces follow; 15 solutions, the benchmarks and the tests that call them gained a
  `using` or the renamed namespace, `suppressions.json`'s one path and ARCHITECTURE.md's current
  paths and §13.3 rows follow; no signature or behaviour changed; the build and every suite pass, and
  the index and pages are regenerated.
  - Why: the owner's placement answer; §13's rule.
  - Change: `IFoldEvaluationStrategy`, `RecursiveFoldEvaluation`, `IterativeFoldEvaluation` and
    `TreeFoldRecursion` to `Relations/Graphs/Acyclic/Forests/Trees/Folding/` beside `TreeFold`;
    `IBinaryOrderStrategy` and `InOrderSlotReduceOrder` to `Relations/Graphs/Acyclic/Forests/Trees/Reducing/`;
    `LevelGroupedBreadthFirstTraversal` to `Relations/Graphs/Acyclic/Forests/Trees/Traversal/BreadthFirst/`;
    `Algorithms/Graphs/Dags/TopologicalSort/` (the sort and its ready frontiers) to
    `Relations/Graphs/Acyclic/Orderings/`. Namespaces follow the folders (§13.1); the moved types'
    own tests move with them; callers gain the `using` they need; `suppressions.json`, §13.3's rows
    and every current path in ARCHITECTURE.md follow, while history and ledger records keep the
    paths they were written with. Types that require nothing of a topology stay where they are
    (`ILevelGroupedHooks`, `FoldStack`, `IFoldAlgebra`), and `Reduce` and the traversals stay at the
    graph tier: their entry points at both tiers run one engine.
  - Done when: the build and every suite pass; the index and pages are regenerated and fresh; no
    type's behaviour or public signature changes, only its namespace.
  - Must not: split `Reduce` or a traversal, move a type that requires no topology, or rewrite a
    history record's paths.
- **O7 The constraint-placement test — DONE (2026-12-06).** Verified: `AlgorithmTierTests` in
  `DSAExperimentation.Tests/Architecture/` judges the 48 types under `Relations/Graphs/` whose
  constraints name a graph contract (floor 40), with no semantic precondition declared yet, and
  passes after O6. Moving `LevelGroupedBreadthFirstTraversal.cs` back to `Graphs/Traversal/BreadthFirst/`
  failed it with "sits at the graph tier but requires the tree tier", and moving `TopologicalSort.cs`
  back under `Graphs/Dags/` failed it with "sits at the DAG tier but requires the graph tier"; both
  files were restored byte-identically (same SHA-256). Every suite passes.
- **O8 Fold strategies over value vertices — DONE (2026-12-06).** Verified: `RecursiveFoldEvaluation
  <TVertex>` and `IterativeFoldEvaluation<TVertex>` take any `TVertex : notnull`, one body each over
  `ITreeSuccessors`; their own reference-node `Evaluate` overloads are gone and the reference-node
  convenience is `TreeFold`'s unchanged overloads; `TreeFold` gains two strategy overloads over a
  successor value and a vertex root; the five direct strategy calls in the strategy tests now pass
  the static witness through `StaticTreeSuccessors`. `ValueVertexFoldTests` folds 40 seeded random
  trees, each as `ParentArrayTree.Build`'s nodes and as `ParentArraySuccessors`' integer vertices, and
  each strategy gives the same height, size and combine order over both (order compared within a
  strategy, since recursion combines in post-order and the iterative strategy in reverse
  breadth-first order). Every suite passes; the index is regenerated.
  Removed API surface (recorded 2026-12-06 at the owner's request):
  `RecursiveFoldEvaluation<TNode>.Evaluate<TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra,
  TResult>(TNode root, TAlgebra algebra)` and the same member of `IterativeFoldEvaluation<TNode>`.
  Consumers checked across the solution: the five direct calls in `RecursiveFoldEvaluationTests` (2)
  and `IterativeFoldEvaluationTests` (3), rewritten; no library type, solution or benchmark called
  either, and the build would refuse any caller left. `TreeFold`'s reference-node strategy overloads
  are unchanged and give the same convenience with the null-root check in front.
  - Why: the owner's third answer of the day completes O3: `IFoldEvaluationStrategy<TVertex>` admits
    value vertices, its two implementations do not.
  - Change: `RecursiveFoldEvaluation<TVertex>` and `IterativeFoldEvaluation<TVertex>` take any
    `TVertex : notnull`, one body each over `ITreeSuccessors`. A type over a value vertex cannot name
    `ITreeTopology`, whose node is a class, so each strategy's own reference-node `Evaluate` goes;
    the reference-node convenience stays where callers meet it, `TreeFold`'s strategy overloads,
    which forward through `StaticTreeSuccessors`. `TreeFold` gains the matching strategy overloads
    over a successor value and a vertex root.
  - Done when: both strategies fold a value-vertex tree and the same tree as reference nodes to the
    same results, tested; every suite passes; the index is regenerated.
  - Must not: change a fold's result or combine order, or remove `TreeFold`'s reference-node
    overloads.
- **O9 One walk over the vertical slices — DONE (2026-12-06).** `VerticalSliceWalkTests` is retired
  and `SliceWalkTests` holds every fact it checked. Mapping, the retired walk's check first:
  - Koko's `MinEatingSpeedByPredicateSearch` has a Derived uses row to `MonotonePredicateSearch`;
    its one curated reduction takes the computed-feasibility variation; the concept's page has four
    variation groups - all three added to `AssertMonotoneBoundarySlice` (`AssertDerivedUse`,
    `SingleReduction`, `MonotoneVariationGroups`). The groups' slugs per variation were already
    covered by the exact `ApplicationLinesOf` comparison.
  - LC 104's `MaxDepthByTreeMetrics` has Derived uses rows to `TreeMetrics` and `TreeFold` and one
    reduction to the tree fold under the height variation - added to `AssertFoldSlice`.
  - The graph-to-DAG and DAG-to-tree records name `FoldTierBenchmarks` and
    `SkewedFoldTierBenchmarks` (already checked) and show under the heading `ConceptDocuments`
    gives them - the heading check added (`AssertSpecializationHeading`).
  - Every curated reduction of a fold slice problem appears on its concept's page under its
    variation - added as `AssertFoldCurationReachesThePages`, the direction the page-to-curation
    check did not cover.
  - Every blind list's entries equal its key's in title and URL, in order, with nothing after a
    list entry's link, and the all list is not empty - the slug and line-shape checks were already
    there; titles, the generated blind-page set (`StudyPageSet.BlindPages()`, each checked) and the
    all list's non-emptiness were added.
  - The walk reaches all twelve slice problems - added to `TheTwoSlices_AgreeEndToEnd`.
  Verified: both walks passed before the retirement; setting the expected group count to 5 failed
  the consolidated walk and restoring the file byte for byte passed it; the Learning suite passes
  with one walk instead of two.
  - Why: the owner's answer to the walk-test question.
  - Change: `VerticalSliceWalkTests`' checks move into `SliceWalkTests`, and the former is retired.
  - Done when: every assertion of both files is present in the one that stays, mapped one to one in
    this record; the Learning suite passes with the same facts checked.
  - Must not: drop or weaken an assertion.
- **O10 The exact-cover contracts, documented — DONE (2026-12-06).** Verified: `ExactCover`'s
  comment keeps the general definition, says it admits secondary-only rows, and names the four
  contracts a solver chooses among; `AlgorithmX`'s comment says it answers existence, one cover and
  primary-cover enumeration and not exhaustive enumeration, citing P2.161 and P2.162, and
  `CountCovers`' and `TrySearch`'s documentation say the covers are those reached through the
  primary columns; no code changed; the core suite passes.
  - Why: P2.168 Q1's answer.
  - Change: comments only. `ExactCover`/`IsCover` state the general definition; `AlgorithmX` states
    which contracts it answers (existence, one cover, primary-cover enumeration) and that it does
    not enumerate optional secondary-only extensions; the P2.161/P2.162 records are cited.
  - Done when: the comments say so and the core suite passes.
  - Must not: change either implementation.
- **O11 Complexity records for the curated vertical slices — DONE (2026-12-06).** Verified:
  `ComplexityRecord` (`DSAExperimentation.Learning/Model/`) carries the strategy by `typeof` and `nameof`,
  time with its bound's kind, auxiliary space, the variables' definitions, the assumptions, the
  composed operations' costs and an optional preparation; `ComplexityRecords` discovers the authored
  classes in the `Complexity` namespace, as the curated relationships are discovered.
  `MonotoneBoundaryComplexity` and `FoldComplexity` hold the 23 records, one per strategy of the 12
  slice problems, each derived from the strategy's code and the library contract it composes; one
  derivation sharpens the textbook bound - `IsBalancedByTopDownHeightCheck` stops at the first
  unbalanced node it reaches, so it costs O(n d), d the depth of the deepest node all of whose
  ancestors passed (log n when balanced, at most h). The problem pages render each record under its
  strategy. `ComplexityRecordsTests` (8) hold every slice strategy to exactly one record and every
  record to a slice problem, both bounds, assumptions and composed costs, and its own variables, used
  and defined exactly; changing one record's bound to an undefined variable failed the variable check
  naming it, and restoring the file byte for byte passed. The 12 problem pages are regenerated;
  the Learning (275) and core suites pass, and no other project references the learning project.
  - Why: P2.168 Q2's answer.
  - Change: an authored record per enrolled strategy of the two vertical slices' problems, in the
    Learning project: the strategy by resolvable identity (solution type and method, by `typeof`
    and `nameof`), time and auxiliary space, each variable's definition, the assumptions, the bound's
    kind (worst-case, expected or amortized), the composed operations' costs, and preparation apart
    from execution where they differ; rendered on the problem's page.
  - Done when: every strategy of those problems has a record, a test refuses an unresolvable
    strategy or a variable used without a definition, the pages are regenerated and fresh, and the
    Learning suite passes.
  - Must not: author records beyond the two slices' problems, or move the library's general
    complexity contracts into Learning.
- **P2.8f Keep each excluded dataset case's source record and reason — SPECIFIED (2026-12-06), DEFERRED
  with the LeetCode tiers by the 2026-12-04 directive.**
  - Why: P2.8b's answer: an excluded case keeps its source record and the reason it was excluded.
  - Change: the `dataset` command writes each dropped case - slug, reason, input and output as the
    source gives them - beside the snapshot's cases, and the upstream source is pinned to a revision
    recorded with them, so the exclusions are reviewable without the network and stable against
    upstream change.
  - Done when: the dropped cases and the pinned revision are in the snapshot, the catalog's tests
    read them, and a re-import against the pinned revision reproduces them.
  - Must not: widen the typed case representation, or import an excluded case as a judged one.
  - Why: the owner's placement answer authorizes it, apart from `DepthLayoutTests`.
  - Change: a test over every type under `Relations/Graphs/` that reads the topology tier each
    entry point's constraints require - type-level and method-level, a contract's tier being the
    depth of the folder that declares it, so a refined or inherited contract counts at its own
    depth - takes an entry point's requirement as the strongest tier among its constraints and the
    type's as the weakest among its non-private entry points, and fails when the folder is deeper
    or shallower than that. A semantic precondition no constraint can express is declared in the
    test's own table with its reason and overrides the computed tier; the test names placement, not
    correctness.
  - Done when: the test passes after O6; moving one of O6's types back fails it naming the type
    and both tiers; a sanity floor fails a sweep that judged too few types.
  - Must not: infer mathematical correctness, or merge with `DepthLayoutTests`.

### L12 arity research specification (written 2026-12-06 for the owner's review; not authorized)

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#l12-arity-research-specification-written-2026-12-06-for-the-owners-review-not-authorized).

The owner's third answer of 2026-12-06 asks for this specification before any arity work: arity as
the next substantial investigation, through binary trees, d-ary heaps, tries, grids and general
graphs, along eight dimensions - cardinality (exact, bounded, variable), configuration (compile
time, run time, per vertex), position (distinguished slots or compact enumeration), occupancy (full,
partial, sparse), labeling (positional, keyed, symbolic), direction (outgoing, incoming, both),
representation (stored, implicit, computed) and mutation (fixed or dynamic). The central question:
can these properties compose independently with topology and be exploited by algorithms without
unnecessary generality? A binary tree, a binary trie and a binary heap may share positional
capabilities without sharing their structural contracts. No universal arity abstraction is
introduced before the existing implementations are investigated and real reuse or specialization is
found. Nothing below is authorized until the owner answers; measurement stays deferred by the
2026-12-04 directive.

**What exists (survey of 2026-12-06, read-only, each claim checked against the code).** No library
identifier names an arity (`Arity`, `MaxChildren`, `Degree`); the bounds that exist are scattered.

| Consumer | Cardinality | Configuration | Position | Occupancy | Labeling | Direction | Representation | Mutation |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Binary tree (`BinaryTreeNode`, `BinaryTreeSlots`, `BinaryTreeForm`) | at most 2 | compile time (named `Left`/`Right`, two arrays) | slots; `BinaryTreeChildren` compacts (a right-only child at rank 0) | partial | symbolic (`ChildSide`) or positional | outgoing | stored | node and slots dynamic; form immutable |
| Binary heap (`Heap`, `HeapArraySlots`, `HeapArraySuccessors`) | at most 2 | compile time (`AlgorithmConstants.BranchingFactor = 2`) | slots by index arithmetic | complete | positional | both (index arithmetic) | implicit | push and pop |
| d-ary heap (`DaryHeap`, `DaryHeapIndex`, `ICompleteTreeIndex`) | d per interior node | witness by type argument, d an instance property: compile time for `BinaryHeapIndex`, run time (constructor, d at least 2) for `DaryHeapIndex` | slots by index arithmetic | complete | positional | both | implicit | push and pop |
| Word trie (`AlphabetSlots`, `HashedChildren`) | at most the alphabet's size (at most 64), or variable when hashed | compile time (`IAlphabet.Size`, static abstract); layout a second type argument (`ITrieLayout`) | dense layout slots, packed layout compact, both with a bitmask | sparse | symbolic (letter) or keyed (hashed) | outgoing | stored | insert only |
| Binary trie (`BinarySlots`, `BinaryTrieSlots`, `TwoFieldBitTrie`) | at most 2 | compile time (`BinaryDigits.Size`, an inline array) | slots | partial | symbolic (digit) | outgoing | stored | insert only |
| Grid (`Grid`, `GridChildren`, `GridNeighbors`) | at most the board's step count (4 or 8, at most 64) | run time, per board (`GridStep` tables) | compact (the i-th open step; the step's identity is dropped) | partial (passability) | rank, from symbolic steps | outgoing | computed from geometry | follows the board |
| General graph (`IChildren`, `ListChildren`, `OffsetChildren`, `IPredecessors`) | variable | per vertex | compact | - | rank | outgoing; incoming through `ReversedSuccessors` | stored | dynamic lists; fixed snapshots |
| Quad tree (`QuadTreeNode`) | exactly 4 or none | compile time (four named quadrants) | slots | full or none, not enforced | symbolic | outgoing | stored | init-only; no topology witness |
| Segment tree (`SegmentTreeSuccessors`, `SegmentRangeSplit`) | exactly 2 or none | compile time | compact over an arena; `IBinarySplit` slots | full or none | rank or positional | outgoing | stored table or computed midpoint | fixed |
| Fenwick forests (`Fenwick*TreeParent`, `Fenwick*TreeSuccessors`) | at most one parent; variable children | parent computed; update tree's size at run time | compact | - | rank | incoming (`IParentStep`); outgoing table inverted from it | computed parent, stored children | fixed |
| Linked lists (`LinkedSuccessorsChildren`, `DoublyLinkedPredecessors`) | at most 1 | compile time | - | partial | - | outgoing; the reverse links presented as successors | stored | dynamic |

**Findings.**
- **One positional capability, four structures, a binary bound held only in prose.** `IChildSlots`
  is implemented by the binary tree, the binary tree form, the heap array and the binary trie, and
  every implementer accepts slots 0 and 1 alone; the bound appears in the XML documentation, not in
  the signature. The four test presence differently (null, `Absent = -1`, `index < Count`, the
  store's lookup), only the binary tree's slots are writable (`IMutableChildSlots`), and only the
  binary tree and the form have an `IChildSlotsSource`, so the heap array's and the binary trie's
  slots reach `Reduce.Binary` nowhere in production code.
- **"Two" is stated seven ways:** `AlgorithmConstants.BranchingFactor`, `BinaryHeapIndex`'s property,
  `BinaryDigits.Size` and its inline array, a switch on 0 and 1 in four witnesses, `IBinarySplit`'s two
  out parameters, named members (`Left`/`Right`, `Zero`/`One`), and `ChildSide`.
- **The d-ary shape lives only in `DaryHeap`.** It has no successor or slot witness, so it reaches no
  general engine, where `Heap` reaches them through `HeapArraySuccessors`; and the heap array's
  witnesses are fixed at 2.
- **Composition already exists in one place:** the trie chooses its alphabet size and its layout
  (slots or compact) by two independent type arguments - position composed apart from cardinality.
- **The same mask-and-popcount compaction to rank is written three times** (`AlphabetSlots`,
  `GridChildren`, `CellChildren`), and the alphabet and the grid cap themselves at 64 independently.
- **Full-or-none arity is enforced once,** by `IBinarySplit`'s signature; the quad tree's four is not.
- **The parent direction is spelled five ways:** `IParentStep`, `ICompleteTreeIndex.Parent`,
  `HeapArrayIndex.Parent`, `IPredecessors` with `ReversedSuccessors`, and `DoublyLinkedPredecessors`,
  which presents the reverse links as an `ISuccessors`. No binary tree node stores its parent.
- **Run-time arity occurs twice:** the grid's step table per board and `DaryHeapIndex`.
- Found along the way, not arity work: `TrieTransitionStore`'s comment says a bit trie's digit store
  grows through it, but its constraint requires `char` letters, which the bit trie's `int` digits do
  not meet; the comment or the constraint is wrong.

**Research questions.**
- **RQ1 Position.** Is the slot capability's binary bound a law to state in the type, or an accident
  of its first consumers? Would a k-slot view serve the d-ary heap, a dense-layout trie and the quad
  tree without costing the binary consumers anything, and does a slot-reading algorithm (in-order,
  `BinaryCutFold`) mean anything beyond two slots?
- **RQ2 Configuration.** Compile-time arity (`IAlphabet.Size`'s static abstract form) against run-time
  arity (`DaryHeapIndex`, grid step tables): what each permits, and - when measurement reopens - what
  each costs.
- **RQ3 Representation.** Is the mask-and-popcount compaction one reusable view over a presence mask,
  or three cases that only look alike?
- **RQ4 Occupancy.** When a structure promises full-or-none arity (segment tree, quad tree, a full
  binary tree), should the promise be a contract an algorithm can rely on, as `IBinarySplit` is for
  `BinaryCutFold`?
- **RQ5 Labeling.** Positional slots, symbolic labels and keyed children against the automata's
  labeled transitions: one capability at different label types, or separate ones?
- **RQ6 Direction.** Can the five parent spellings meet in one tree-tier capability (`IParentStep`
  is the candidate), or do implicit, stored and computed parents need to stay apart?
- **RQ7 Mutation.** Read and write are already separate slot contracts; trie stores only add. Which
  algorithms need mutation through a positional capability at all?

**Proposed passes, each specified in full only after the owner's answer.**
- **AR1 The arity record.** Keep the survey above as a maintained table in ARCHITECTURE.md (§3 or a
  new subsection), each row naming its witnesses, so a later change cannot make it stale unnoticed;
  record each structure's arity facts in prose and in the concept index's existing relationships,
  with no new attribute (the owner's rule that metadata earns its place).
- **AR2 Candidate reuse, judged one at a time against evidence.** (a) RQ1: a k-slot generalization of
  the slot capability, prototyped beside the binary one for the d-ary heap and the quad tree, kept
  only if the binary consumers lose nothing; (b) successor and slot witnesses for `DaryHeap`, so the
  d-ary shape reaches the general engines as the binary heap does; (c) RQ3: the shared compaction;
  (d) RQ6: one parent capability; (e) RQ4: a topology witness and a full-or-none contract for the quad
  tree. Each is a separate item with its own done-when, territory and must-not.
- **AR3 Measurement.** Compile-time against run-time arity, and slots against compact enumeration,
  joined to the next measurement pass and run only when the owner reopens measurement.
- **AR4 The decision record.** What composes independently and what does not, with the evidence;
  only then the question of any shared arity abstraction.

**Must not:** introduce a universal arity interface before AR4; slow a binary consumer without a
measured reason; change the LeetCode tiers; run a benchmark while measurement is deferred.

**What the owner is asked to decide:** whether to authorize AR1, and which of AR2's candidates to
specify first (recommended order: (b), which completes an existing structure's reach to the general
engines with no new abstraction; then (a) and (e) together, since the quad tree is the first consumer
a k-slot view would serve; (c) and (d) after; AR3 waits for measurement).

**Answered 2026-12-06.** AR1 is authorized, as a maintained architectural reference the concept
index may later consume through its existing relationships, never a second metadata system. Its
model separates ten properties - branching bound (unbounded, bounded, exact), configured arity
(compile time, construction time, per vertex), occupied degree (the relationships actually
present), positional semantics (distinguished slots or compact enumeration), occupancy (full,
partial, sparse, full-or-none), labeling (positional, keyed, symbolic), direction (successor,
predecessor, both), representation (materialized, implicit, computed), ordering (unspecified,
positional, sorted) and mutability (fixed or maintained) - and keeps a vertex's degree apart from
the arity of a relation itself (four successors is not a relation among four objects). AR2 runs as
research priorities, not seven interfaces: (1) the d-ary heap's successor witness, (2) a general
positional-slot capability, (3) the mask-to-rank compaction, (4) parent relationships, (5)
full-or-none branching, (6) labeled transitions, (7) what a dedicated arity eliminates. AR2.1 - the
d-ary heap's implicit successor topology over binary, ternary and quaternary heaps, consumed by
the general engines while the dedicated heap stays - is to be specified for review, and
`IChildSlots` is not broadened: its documented domain is binary, and a binary view of a d-ary heap
is legitimate only when its branching factor is guaranteed to be two. AR2.2 investigates general
positional access after AR2.1, across binary trees, d-ary heaps, quad trees, octrees, tries and
grids, to find what they share rather than force an integer-slot abstraction. The other findings
are treated cautiously: duplicated constants are not duplicated concepts until their semantics
agree; the compactions merge only if bit width, ordering and numeric semantics agree; parent
access, predecessor enumeration and inverse transitions are not interchangeable by default. The
`TrieTransitionStore` comment is corrected separately, after confirming the contract. Each AR2
implementation follows review of its own specification; AR3 stays deferred; AR4 follows the
investigations and eventual measurements.

- **AR1 The arity record — DONE (2026-12-06).** ARCHITECTURE.md §3.4 holds the owner's ten
  properties with what an algorithm may rely on in each, the vertex-degree and relation-arity
  distinction, and the inventory: twelve rows, each naming its witnesses and giving all ten
  properties, the ordering column added to the survey from what the code states (letter order for
  the slot tries, the map's order when hashed, increasing position for the Fenwick children, the step
  table's order for grids). `ArityTableTests` holds every type the inventory's first column names to
  a type the library declares and every row to all ten columns filled; renaming `DaryHeapIndex` in the
  table failed it with that name, and restoring the document byte for byte passed. The concept index
  may read these facts later through its existing relationships; no attribute was added.
- **AR2.1 The d-ary heap's implicit successor topology — DONE (2026-12-06), approved by the owner
  the same day with further tests.** Verified: `DaryHeapSuccessors` computes a position's children
  from `TTree.FirstChild` and `BranchingFactor`, cut at the buffer's live count, as an
  `IndexRangeChildren` (`Relations/Graphs/`, a computed run - no existing view served: `OffsetChildren`
  slices a stored table); `DaryHeapVertices` is the dense universe; both are internal and `DaryHeap`
  hands them out through `Successors` and `Vertices`; the witness declares that it represents
  `DaryHeap` as a complete d-ary tree. Its lifetime is stated: live, so right after a push or a pop,
  and a walk that mutates while it runs is not defined. A position whose first child would pass
  int.MaxValue has none, found before the arithmetic overflows. `DaryHeapSuccessorsTests` (17) run
  at d = 2, 3 and 4 over both buffers: depth-first and breadth-first reduces visit every position once
  (breadth-first in array order), `TreeFold` gives a complete d-ary tree's size and height, every
  edge keeps the heap order, d = 2 matches `HeapArrayIndex`, and one witness taken before the first
  push follows six rounds of random pushes and pops; plus the owner's cases - empty and
  single-element heaps, a partial final level, d = 8 over five elements, positions near int.MaxValue
  through a buffer that only reports a count, and invalid branching factors. Shifting the first
  child by one failed 8 of the 17, and restoring the file byte for byte passed them. `IChildSlots`,
  `Heap` and the binary heap's witnesses are unchanged; §3.4's d-ary row records the witnesses.
  Comparative question recorded with it (owner, 2026-12-06): whether the binary heap too could use
  computed adjacency, as this witness does, instead of `HeapArraySuccessors`' table rebuilt after
  every pop - investigated without replacing the binary implementation, and measured only with AR3.
  The original specification follows.
  - Why: the owner's first AR2 priority. `DaryHeap` holds a complete d-ary tree in an array but
    exposes no topology, so no general engine reaches it, where the binary `Heap` reaches them
    through `HeapArraySuccessors` (§3.4). That witness snapshots a child table from the count at
    construction - `HeapByTopology` rebuilds it once per removal - and is fixed at two; the owner
    asks for relations computed over array indices, with no node or edge materialized.
  - Change:
    - A successor witness over a `DaryHeap`'s positions, `ITreeSuccessors<int, ...>`, holding the
      heap's `TTree` witness and a copy of its `TStorage` buffer. A position's children are
      computed, never stored: from `TTree.FirstChild(i)` for `TTree.BranchingFactor` positions,
      cut at the buffer's live `Count` (both buffer witnesses share their count across copies:
      `GrowableIndexedBuffer` through the heap array it wraps, `FixedIndexedBuffer` through a shared
      fill cell), so the witness agrees with the heap after every push and pop with no rebuild.
    - The children it returns: a contiguous run of positions, `[first, first + count)`, as an
      `IChildren<int>` that computes `Get(k) = first + k` - a general graph view that requires no
      topology, so it lives in `Relations/Graphs/` by the standing rule (§13), unless one of the
      existing views already serves; the item records which.
    - A dense vertex universe over `[0, Count)`, so whole-graph engines reach the heap as they reach
      the binary heap array (`HeapArrayVertices`).
    - Reach: the witness and universe are internal, as `HeapArraySuccessors` is, and `DaryHeap`
      gives them through an internal accessor; making them public is a separate owner decision.
    - The witness declares `[Represents(typeof(DaryHeap<,,,>), "complete d-ary tree")]` (§21.4).
    - `IChildSlots` is not touched: its domain is binary, and no binary slot view is offered over a
      d-ary heap, even at d = 2 - a binary view of one is a later decision, legitimate only where
      the branching factor is guaranteed to be two (`BinaryHeapIndex`).
    - `Heap`, `HeapArray`, `HeapArraySuccessors`, `HeapArraySlots` and `HeapByTopology` are
      unchanged: the dedicated heap stays.
  - The experiment (correctness only; measurement stays deferred): heaps built from seeded pushes
    and pops at d = 2 (`BinaryHeapIndex`), 3 and 4 (`DaryHeapIndex`), each over both buffers, read
    through the witness by the general engines:
    - a depth-first and a breadth-first traversal visit every position exactly once;
    - `TreeFold` gives the size and the height a complete d-ary tree of that count has;
    - every successor edge keeps the heap order, the law the structure promises;
    - at d = 2 the witness's children equal `HeapArrayIndex`'s for every position and count;
    - the witness agrees with the heap after further pushes and pops without being rebuilt.
  - Done when: the five checks pass at every branching factor and buffer; §3.4's d-ary row records
    the witness; the build and every suite pass; the index is regenerated.
  - Must not: broaden `IChildSlots` or give a d-ary heap a binary slot view; store a child table;
    change `Heap` or its witnesses; make the witness public; run a benchmark.
  - Proof: an off-by-one in the witness's first child fails the traversal and heap-order checks,
    and restoring the file byte for byte passes them.
  - Later, as its own item after this one is reviewed: the d-ary sift derived on the general walk
    beside `DaryHeap`'s own, as `HeapByTopology` derives the binary one - the "applicable
    maintenance operations" of the owner's answer - and its measurement with AR3.
- **AR2.2 General positional access — INVESTIGATED (2026-12-06), recorded for the owner's review.**
  The owner asked what binary trees, d-ary heaps, quad trees, octrees, tries and grids actually
  share in positional access, without forcing them into an integer-slot abstraction. Read from the
  code and §3.4's inventory; no code changed.
  - **What each means by a position, and who uses it.**
    - Binary tree: two positions, left and right (`ChildSide`), a child present or null. Positions are
      used for their order: in-order visits left, then the node, then right (`InOrderTraversal`,
      `InOrderSlotReduceOrder`); rotations rewire them (`IBinaryChildLinks`); `BinaryCutFold` needs
      both or neither.
    - d-ary heap: d positions at `FirstChild(i) + k`, present while below the count. They are the
      vertices' own identities - array indices - and the sift uses them only to compare and swap
      (`DaryHeap.HighestPriorityChild` loops the d of them). Nothing reads a position as a label.
    - Quad tree: four quadrants, all present or none. The quadrant is spatial: `QuadTreeGrid` places
      each child's region by which quadrant it is, so a bare index without the quadrant loses the
      meaning. The quad tree has no topology witness at all.
    - Octree: none in the repository. It would be the quad tree's three-dimensional form, eight
      octants with the same spatial meaning - a consumer to design for once one exists.
    - Trie: positions are the alphabet's letters, a slot per letter in the dense layout, presence in
      a mask. Consumers ask for the child of a letter and for children in letter order; the letter's
      numeric index (`IAlphabet`) is internal to the store.
    - Grid: positions are the board's steps, presence its passability. The children views compact
      them and drop which step a neighbour came from; no library algorithm needs that identity back.
  - **What they share:** a finite set of positions per vertex - two, four, eight, an alphabet, d or
    a board's steps, fixed at compile time or at construction - a presence test per position, and the
    child at a position. Above that they part: binary positions mean an order with the node between
    them, the quad tree's and the grid's mean geometry, the trie's mean letters, and the heap's mean
    nothing beyond the vertex they are.
  - **Findings.**
    - The d-ary heap needs no positional capability: its positions are its vertex identities, and the
      successor witness AR2.1 specifies gives everything its maintenance reads.
    - The binary consumers cannot move onto a k-position capability unchanged: in-order means two
      ordered positions with the node between them, and a k-ary in-order needs a decision about
      where the node falls among k children (a B-tree places keys between children). A k-position
      capability would sit beside `IChildSlots`, not generalize it, and `IChildSlots`' binary domain
      is better stated in its type than left to its documentation.
    - Where a position carries meaning, the meaning is a label - quadrant, letter, step, `ChildSide` -
      and the numeric index is each structure's internal machinery. Child-by-label is already a
      contract twice over: the trie's lettered store and the automata's labeled transition lookup.
      Labeled positions may belong with AR2's sixth priority, labeled transitions, rather than with a
      slot abstraction.
    - The quad tree's first need is not positional access but a topology witness and a full-or-none
      promise (AR2's fifth priority), since no general engine can reach it today.
  - **Options for the owner.**
    - (a) No general positional capability yet (recommended): keep `IChildSlots` binary and state
      its two positions in its type; give the d-ary heap its successors (AR2.1); give the quad tree a
      successor witness and its full-or-none promise, carrying the quadrant as a label; study
      symbolic positions with labeled transitions. Revisit a shared capability only if two of these
      consumers turn out to need the same position-reading algorithm.
    - (b) A labeled-position capability - a finite label domain, presence and child per label,
      labels in a stated order - prototyped for the quad tree and the trie's dense layout, with the
      binary tree's `ChildSide` as a third consumer.
    - (c) A k-integer-slot generalization of `IChildSlots`. Not recommended: no consumer found needs
      numeric positions past two - the heap's are identities and the rest are labels.
- **The owner's answer to AR2.1 and AR2.2 (2026-12-06).** AR2.1 is approved for implementation,
  with further correctness tests - empty and single-element heaps, partial final levels, a branching
  factor above the count, repeated growth and shrinkage through one witness, index arithmetic near
  its limits, invalid branching factors - and a stated lifetime: a live witness that stays right
  after mutations does not make a walk valid while mutations occur. Whether both heaps could use
  computed adjacency instead of the binary heap's rebuilt table is a comparative question; the
  binary implementation is not replaced. AR2.2 takes option (a), qualified: position, label, order,
  direction, occupancy and arity are distinct concepts that overlap without being interchangeable -
  a quad tree assigns quadrant labels to four positions, whose fixed arrangement allows direct
  indexing and specialized storage, while a trie has labeled transitions without a slot per label.
  Binary in-order is a specialized consumer of positional access, not evidence that general
  positional access is useless; spatial trees, B-trees, multidimensional grids and fixed-degree
  structures may bring other consumers. Authorized: state the binary-slot guarantee in its contract
  (specification first), complete AR2.1, specify a quad-tree topology witness, investigate
  positional access and labeled transitions together while keeping them distinct, and defer a
  general positional contract until a consumer requires one.
- **AR2.3 The binary slot contract made explicit — SPECIFIED (2026-12-06) for the owner's review.**
  - Why: the owner's answer asks that the existing binary-slot guarantee be stated in its contract.
    Today only `IChildSlots`' XML documentation says slots are 0 or 1; each of its four implementers
    (`BinaryTreeSlots`, `BinaryTreeFormSlots`, `HeapArraySlots`, `BinaryTrieSlots`) refuses other
    slots by a switch of its own, and `ChildSlotsChildren` and `InOrderSlotReduceOrder` spell 0 and 1
    as literals or local constants. The contracts are named in 22 files of the library and its tests
    (`IChildSlotsSource` in 13, among them the benchmarks' `BinaryTreeFormSlotsSource`).
  - Options:
    - (a) Name the guarantee in the type and give its positions names: `IBinaryChildSlots`,
      `IMutableBinaryChildSlots` and `IBinaryChildSlotsSource`, with the two positions and their
      count as constants on the read contract (`LeftSlot = 0`, `RightSlot = 1`, `SlotCount = 2`) that
      the implementers and consumers use in place of literals (recommended: the type then states what
      it promises, a reader never meets a general-sounding slot contract that accepts two values, and
      the binary family's own spellings of two become one; the rename is mechanical);
    - (b) the constants without the rename - smaller, but the name still reads general;
    - (c) a two-valued position type in place of the int slot, such as `ChildSide` moved up beside the
      contract - the strongest typing, but it makes a heap's and a binary trie's positions read as
      sides, merging position with label, which the owner keeps apart. Not recommended.
  - In every option: a contract test holding each implementer to accepting exactly slots 0 and 1 and
    refusing -1 and 2, so the guarantee is checked as well as stated.
  - Done when: the chosen option is in place, the contract test passes over every implementer, and
    every suite passes.
  - Must not: change a slot implementation's behaviour, generalize to k slots, or touch the LeetCode
    tiers.
  - **DONE (2026-12-07), option (a), on the owner's "address all that you can and implement".**
    `IChildSlots`, `IMutableChildSlots` and `IChildSlotsSource` are now `IBinaryChildSlots`,
    `IMutableBinaryChildSlots` and `IBinaryChildSlotsSource` (files moved, every library, test and
    benchmark reference renamed; history keeps the old names). The two positions and their count are
    `BinaryChildSlot.Left`, `.Right` and `.Count`, used by the four implementers' switches,
    `ChildSlotsChildren` and `InOrderSlotReduceOrder` in place of 0 and 1.
    `BinaryChildSlotsContractTests` holds `BinaryTreeSlots`, `BinaryTreeFormSlots`, `HeapArraySlots`
    and `BinaryTrieSlots` to accepting exactly the two slots and refusing -1, 2, `int.MaxValue` and
    `int.MinValue` with `ArgumentOutOfRangeException` (reading, presence, and `SetChildIn` for the
    writable view). No slot implementation's behaviour changed. Two deviations from the
    specification's letter, both forced:
    - The constants sit on a class of their own, not on the read contract: a generic interface's
      constants can be named only with its type arguments (`IBinaryChildSlots<int>.LeftSlot`), which
      every consumer would have to spell.
    - `BinaryChildSlot` is internal. As public constants of 0, 1 and 2 whose names share Left, Right,
      Slot or Child, §17.5's one-source rule (`SharedValueCopyTests`) made them the source of eighteen
      LeetCode-tier and benchmark constants. A few really are the same fact (heap-index arithmetic's
      two children: `FindElementsInAContaminatedBinaryTree`'s `ChildIndexMultiplier` and
      `RightChildOffset`, `CountGoodNodesInBinaryTreeBenchmarks.RightChildIndexOffset`, and the
      allowed `NumberOfWaysToReorderArrayToGetSameBST.BinaryChildCount`), most a different fact
      sharing a word (a game's left move, an interval's left end). Publishing them needs those
      constants read from the library or allowed, a LeetCode-tier change the owner has deferred.
      Every implementer and consumer today is in the library or its tests.
- **AR2.4 The quad tree's topology witness — SPECIFIED (2026-12-06) for the owner's review.**
  - Why: the owner authorized specifying it. The quad tree is the one structure in §3.4 that no
    general engine reaches.
  - What the code holds: `QuadTreeNode` is LeetCode's shape, a sealed record `(Val, IsLeaf)` with four
    init-only quadrants. Its full-or-none shape - an internal node has all four, a leaf none - is a
    convention its builders keep (both in the LeetCode tier) and `QuadTreeGrid.Fill` presumes. Its
    equality is a record's, structural.
  - Change:
    - A stateless successor witness over `QuadTreeNode` (the successor chain, where engines are
      written, §3.2), with a children view giving an internal node's four quadrants in the fixed order
      top-left, top-right, bottom-left, bottom-right, and a leaf's none. Because occupancy is
      full-or-none, a child's rank is its quadrant's position, so the compact view is positional with
      no further contract; the quadrant's label and its geometry stay the consumer's.
    - Its realization (§21.7): the tree tier is trusted, the caller's precondition as
      `BinaryTreeTopology`'s is. Full-or-none is checked where it is read: a node that is not a leaf
      but lacks a quadrant is refused, an O(1) test per visit that turns `QuadTreeGrid`'s presumption
      into a refusal (recommended; the alternative is to trust it too).
    - The witness declares that it represents `QuadTreeNode` as a full-or-none 4-ary tree.
  - The experiment (correctness only): quad trees built in the tests, folded by `TreeFold` and walked
    by the reduces. Size, height and leaf count match the construction, every node is visited once,
    and a fold summing each leaf's painted area equals the grid's area, cross-checked against
    `QuadTreeGrid.Materialize`, an independent consumer.
  - Identity, recorded for program B: structurally equal subtrees are one vertex to a hashed visited
    set or memo. A tree-tier walk keeps none, so it is unaffected. A DAG-tier fold would share results
    between equal subtrees - sound for a pure fold, in effect hash-consing - but would pay a
    structural comparison each time. The witness does not change equality.
  - Must not: change `QuadTreeNode`, its LeetCode builders or solutions; claim the tree tier as
    validated; introduce a general positional contract.
  - **DONE (2026-12-07), with full-or-none checked when read (the recommended realization).**
    `QuadTreeSuccessors` (stateless, public, `Graphs/Dags/Trees/Quad/`) is an
    `ITreeSuccessors<QuadTreeNode, QuadTreeChildren>`: an internal node's four quadrants in reading
    order, a leaf's none. `QuadTreeChildren`'s constructor is internal, so only the witness makes a
    non-empty view, after its O(1) check; the default view is empty. It declares
    `[Represents(typeof(QuadTreeNode), "full-or-none 4-ary tree")]`. The tree tier is trusted and its
    comment says so; equality is left as the record's, and the comment records the hash-consing
    observation for program B. `QuadTreeNode`, `QuadTreeGrid`'s code and the LeetCode tier are
    unchanged (`QuadTreeGrid`'s comment now names the witness that checks what it presumes).
    - Judgment call: the check refuses both halves of full-or-none - a non-leaf missing a quadrant,
      as specified, and a leaf holding one. The leaf half is the same promise read from the other
      side; a leaf with quadrants is one `QuadTreeGrid` would paint as a leaf while a walk counting
      children would see a subtree, and no builder makes one.
    - `QuadTreeSuccessorsTests` (12): 300 random grids of side 1 to 32 painted in random blocks, so
      leaves fall at every level; `TreeFold`'s size, height and leaf count equal what the
      construction recorded; the painted area two ways - a fold of each subtree's painted share and a
      depth-first reduce adding each painted leaf's cells at its depth - equals the grid's ones and
      `QuadTreeGrid.Materialize`'s; depth-first and breadth-first reduces enter every node once by
      reference. Also: quadrants in reading order (`Assert.Same`), leaves and the default view
      empty, a single-leaf tree, indices outside the four refused, each missing quadrant refused, a
      leaf holding a quadrant refused, a malformed node two levels down refused only by a walk that
      reaches it, and four equal leaves (record-equal) each entered.
- **Positional access and labeled transitions, investigated together (2026-12-06), keeping the
  owner's six concepts apart.**

  | Structure | Position | Label | Order | Direction | Occupancy | Arity |
  | --- | --- | --- | --- | --- | --- | --- |
  | Binary tree | two slots | `ChildSide`, naming the positions | left before right; in-order puts the node between | none | partial | at most 2 |
  | Quad tree | four, a fixed arrangement | quadrants, naming the positions and their regions | top-left, top-right, bottom-left, bottom-right | spatial, a half in each axis | full-or-none | exactly 4 or none |
  | d-ary heap | computed, `FirstChild` plus k | none | positional | none | complete | at most d |
  | Word trie | a slot per letter in the dense layout, none in the packed or hashed | the letters, on the transitions | letter order, or none when hashed | none | sparse | the alphabet's size |
  | Grid | the board's step table | `GridStep`, a direction vector | the table's order | spatial, the step's vector | partial (passability) | the step count |
  | Automaton | none | symbols, on the transitions | none | none | sparse | variable |

  - Position and label meet only where a label names a fixed position (binary and quad trees). A
    trie or an automaton has labels without positions; a heap has positions without labels; a grid's
    labels carry geometry, and its positions are table indices.
  - Occupancy decides whether a compact enumeration keeps positions. Where it is full or full-or-none
    (the quad tree, the heap's complete levels), a child's rank is its position. Where it is partial
    or sparse (a binary tree's right-only child, a grid's blocked steps), compaction drops the
    position, and only a consumer that needs it pays for keeping it.
  - So a positional capability earns its place exactly where occupancy is partial and a consumer
    reads the position: binary in-order today; a grid algorithm whose cost depends on the step taken,
    if one arrives. The quad tree needs none, given full-or-none; an octree would be the same. A
    labeled-transition capability serves the sparse labeled relations, the trie's and the automata's,
    and already exists twice over (the lettered store, the automata's lookup).
  - Recommendation: keep the general positional contract deferred, as the owner decided; give the
    quad tree its witness (AR2.4) with no positional contract; take up labeled transitions as AR2's
    sixth priority with the trie and the automata as its consumers.
- **RQ6 The parent direction, surveyed against `IParentStep` (2026-12-07, round 7; read-only).**
  There are seven spellings, not the five AR1 counted: it missed the union-find forest and the
  pre-order tour's table.

  | Spelling | Where | The parent is | A root | Read by | Tier |
  | --- | --- | --- | --- | --- | --- |
  | `IParentStep.TryParent` | `FenwickQueryTreeParent`, `FenwickUpdateTreeParent` | computed from the position | answers false | `ParentChain.Reduce`; `FenwickForestLayout`, which inverts it to children | forest |
  | `ICompleteTreeIndex.Parent` | `BinaryHeapIndex`, `DaryHeapIndex` | computed, (i - 1) / d | never asked: a precondition | `DaryHeap`'s sift-up | complete tree |
  | `HeapArrayIndex.Parent` (static) | the binary heap array | computed, (i - 1) / 2 | never asked | `Heap`'s sift-up; `HeapByTopology` (Algorithms) | complete tree |
  | `PreOrderTour.ParentOf` | a tour's table, built once | stored | `ParentArrayTree.NoParent` (-1) | `PreOrderLowestCommonAncestor` | tree |
  | `DisjointSetForest.GetParent`, walked by `DisjointSet.Find` | the union-find forest | stored, rewritten by linking and by path compression during `Find` | names itself | `DisjointSet`, `KeyedDisjointSet` | forest, mutated by reads |
  | `IPredecessors.Predecessors` | `ReversedSuccessors` | materialized from the forward relation, any number per vertex | an empty view | `BidirectionalDistance`, `RetrogradeAnalysis` | graph |
  | `DoublyLinkedPredecessors` | a doubly linked list | stored `Previous`, presented as successors | no successor | anything that walks an `ISuccessors` | graph (a caller can link a cycle) |

  - Three root conventions (false, a -1 sentinel, a self-parent) and two places where the root is
    never asked, because the reader's loop stops first. Only `IParentStep` states a contract; the
    heap's parent sits on a shape witness beside `FirstChild`, where sift-up already knows it is
    not at the root, so a `TryParent` there would add a test to a hot loop for no reader.
  - The union-find forest is the one parent relation its readers change: `Find` compresses the
    path it walks. `ParentChain` over it would be a `Find` without compression - a correct read,
    but not what its readers want.
  - `IPredecessors` and `DoublyLinkedPredecessors` are the graph tier's reverse relation;
    `IParentStep` is its forest restriction (at most one predecessor). They already meet by tier: an
    adapter presenting a parent step as a zero-or-one predecessor view would be mechanical, and no
    algorithm needs it.
  - Reachable as `IParentStep` with no design change: `PreOrderTour` (a parent unless `NoParent`),
    `ParentArraySuccessors`' validated array, and the heap indexes (a parent unless position 0). None
    has a reader that needs the general contract; `PreOrderLowestCommonAncestor` reads the tour's
    table directly.
  - **Options for the owner.**
    - (a) Keep them apart until a reader needs the general contract (recommended). They differ in
      what their readers rely on - root convention, mutation by reads, multiplicity, cost in a hot
      loop - and the one generic reader, `ParentChain`, serves the Fenwick forests. The reader to
      watch for is a generic ancestor query, such as a binary-lifting table or a path-to-root fold
      over any forest; it would read `IParentStep`, and the stored tree parents would then gain
      witnesses.
    - (b) Give `PreOrderTour`, `ParentArraySuccessors` and the heap indexes `IParentStep` witnesses
      now, beside their own reads: no behaviour change, but four witnesses with no reader (§13.7).
    - (c) One root convention for all - not recommended: the self-parent is the representation the
      union-find's `Find` and rank bookkeeping are written against, and the sentinel and the
      precondition each suit their readers; changing any buys no reader anything.
- **RQ5 Labeled transitions, surveyed (2026-12-07, round 7; read-only).** The capability exists:
  `ILabeledTransitionLookup<TState, TLabel>` (`TargetFrom`, the state a label leads to or null) and
  `ILabeledTransitionStore` over it (`GetOrAddTargetFrom`), in `Graphs/Automata/`, with
  `TState : class`.
  - Implemented by `TrieTransitionLookup`/`TrieTransitionStore` (any char-lettered trie store:
    `AlphabetSlots` in either layout, `HashedChildren`) and the internal
    `AhoCorasickTransitionLookup`/`AhoCorasickTransitionStore`.
  - Read generically only by tests: `LabeledTransitionLookupTests`' walker and
    `LabeledTransitionStoreTests`' builder. The structures' own walks do not go through it:
    `TrieWalk.Find` and `GetOrAddPath` call the store's `ChildFor`/`GetOrAddChildFor` directly, and
    `AhoCorasick` builds and matches over its own nodes.
  - Out of reach:
    - `SuffixAutomaton`: its states are indices into a list and its transitions a
      `HashMap<char, int>` per state, so `TState : class` - identity by reference - excludes it. Yet
      its private `TryWalk` (step each label, stop at the first missing transition) is the same loop
      as `TrieWalk.Find`: the one real duplication the contract could serve, and the one it cannot
      reach.
    - The bit tries (`BinarySlots`, `TwoFieldBitTrie`): integer digit labels; the trie adapters fix
      `char`. The contract is generic over the label, so an adapter is mechanical, but nothing would
      read it.
    - `SuffixTree`: an edge is labeled by a run of the text, so one transition consumes many
      characters (a path-compressed transition) - a different label shape, not a different label type.
    - No table-driven DFA exists; if one arrives, its states are indices too.
  - Kept distinct from positional access, as the owner asked: labels here name transitions with no
    slot per label (the hashed store and the suffix automaton keep only the labels present).
  - **Options for the owner.**
    - (a) A lookup over identity-by-value states - a `TryTargetFrom(state, label, out target)` form
      with `TState : notnull`, since a nullable return cannot say "none" for an `int` state - so the
      suffix automaton and any index-identified automaton reach it, and `TrieWalk.Find` and
      `SuffixAutomaton`'s walk become one walker. Recommended, as part of program B (identity and
      representation): it is the identity question - reference against index - in its first concrete
      case. Whether it replaces the current contract or sits beside it is the decision; replacing
      changes the two adapters and the two tests, nothing else.
    - (b) Keep the contract and adapt the bit tries now - mechanical, no reader.
    - (c) Route the structures' own walks through the contract - their hot paths; it waits for
      measurement, deferred.
    - (d) A path-compressed transition contract for the suffix tree and a future radix trie - wait
      for a second consumer.
- **RQ3 The mask compaction, surveyed (2026-12-07, round 7; read-only).** The "nine `PopCount`
  sites" are three operations, and only two of them compact:
  - *Count* (the mask's cardinality), nine places: `LetterSet.Count`, `AlphabetSlots.Count`,
    `GridChildren.Count`, `CellChildren.Count`, `Bitboard256.Count`, `BitboardGame` (twice),
    `OpenLinesEvaluation` (three). A single `PopCount` call each; nothing to share.
  - *Rank* (set bits below a position: a present child's slot in a packed array), three places:
    `PackedTrieLayout.PositionOf`, `CentreFirstColumns` (Algorithms), and `Bitboard256.CountBelow`,
    which adds a four-word layer over the one-word rank.
  - *Select* (the position of the k-th set bit: a child's letter or step from its rank), six places,
    each the same clear-the-lowest-bit loop and a trailing-zero count: `AlphabetSlots` (a child's
    letter by rank), `DenseTrieLayout.PositionOfRank`, `GridChildren.Get`, `CellChildren.Get`,
    `BitboardGame.NthSetBit`, and `Bitboard256.NthBit` - the only one with BMI2's `PDEP`, which finds
    the bit in one instruction where the processor has it.
  - So select is a real duplication: six copies of one word-level operation across two tiers
    (DataStructures four, Domain two), with a faster form in one of them; rank's three copies add
    the third tier, Algorithms. This is the second concrete case the dependency audit said would
    reopen placement: a helper every copy can read must live in Domain, as `Scan` does.
  - **Options for the owner.**
    - (a) A word-level rank and select in `Domain/Computing/Binary/`, beside `BitWidths` (a fact
      about machine words, as `BitWidths` is), read by every one-word rank and select above;
      `Bitboard256` keeps its four-word layer on top. Results are identical. Recommended, with `PDEP` included, the
      choice the library already made for `Bitboard256`; the speed change reaching the trie and
      grid children views is then measured when measurement reopens, and the plain loop is one line
      to restore if it loses. Settles the audit's second case by placement, not by changing the four
      areas.
    - (b) The same helper without `PDEP`, so no site's speed changes until measurement: removes the
      copies, defers the speed question.
    - (c) Leave the copies: each is three lines and correct; the duplication stays visible in this
      record.
- **A minimal state-transition contract - DONE (2026-12-07, round 7, G4), the review's "separate
  local transition, universe enumeration and bounded successor materialization".**
  - Survey: `IStateSpace` had four members, and its readers split cleanly. `StateSpaceSuccessors`
    read only `MaxSuccessors` and `WriteSuccessors`; `StateSpaceVertices` only `StateCount` and
    `StateAt`; `StateGraph` all four. The bound cannot come apart from the writing - it sizes the
    caller's buffer - so the review's three pieces are two plus `ISuccessors`, the transition with no
    bound, which already exists. Meanwhile the single contract made implementers state what no
    search reads: `PuzzleSlides.StateCount` throws from 13 cells, and `RaceCarCommands` (LeetCode
    tier) invents a position bound to have a count.
  - Change: `IStateTransitions` (the moves and their bound) and `IStateUniverse` (the numbering);
    `IStateSpace` now joins the two and declares nothing of its own. `StateSpaceSuccessors` asks for
    `IStateTransitions` and `StateSpaceVertices` for `IStateUniverse`; `StateGraph` keeps
    `IStateSpace`. No implementer changed - `LockTurns`, `PuzzleSlides` and `RaceCarCommands` still
    implement `IStateSpace` - so nothing in the LeetCode tier moved. Behaviour is unchanged.
  - Tests (`StateSpaceCapabilitiesTests`, 3): a space that states only its moves (double or add
    seven, modulo 1009) is walked breadth-first through `StateSpaceSuccessors` with a hashed visited
    set and reaches exactly what a hand-written breadth-first search reaches; its successors come in
    its own order; a space that only numbers five states is ranked through `StateSpaceVertices`.
  - Judgment call: implemented rather than only specified, because the split names exactly what the
    two adapters already read, as the vertex sink did, and settles no question beyond it. Left for
    the owner: whether `RaceCarCommands` should drop its invented bound and state only its moves (a
    LeetCode-tier change, deferred).
- **Workspace surfaces and lifecycle, surveyed (2026-12-07, round 7, G5; read-only; program C).**
  The review's three execution surfaces - convenience, reusable workspace, bounded execution - and a
  workspace's lifecycle, against what the library does today:
  - *Convenience* (the algorithm allocates its state per call) is the default almost everywhere:
    `SemiringPathSearch` (its best-value map, indexed heap and settled array, its comment says so),
    `DepthFirstSearch`'s explicit stack and visited set, `DenseDistanceMatrix`, `ShortestPath`'s public
    overloads (hashed maps made inside), `IterativeFoldEvaluation`.
  - *Reusable workspace* already exists in one shape - per-vertex state as property-map type
    arguments the caller supplies - and is public in two places: `Reduce.Graph`'s `TVisited`
    ("vertices walked by earlier calls, which this walk will not enter again") and the void
    `ZeroOneBreadthFirstDistances.From` overload's `TDistances`. It is internal or private
    elsewhere: `MemoizedFold` (internal) takes its memo map; `ShortestPath`'s `Explore` takes its three maps (distances,
    settled, predecessors) but only the allocating overloads are public; `StronglyConnectedComponents`,
    `BridgesAndArticulationPoints` and `TopologicalSort` take their index, low-link and in-degree maps
    the same way inside. `GraphEccentricity` is the one algorithm that reuses a workspace across runs
    itself: a stamped set cleared in O(1) between its V searches.
  - *Bounded execution* exists only as storage, never as an algorithm surface: `FixedIndexedBuffer`
    (the caller's array, fixed capacity) under `DaryHeap`; `DepthLimitedSearch`'s `stackalloc` for a
    position's moves under a limit; `ZipFoldAlgebra`'s pooled buffers.
  - *Lifecycle* is stated for one representation only: the stamped map's logical `Clear` and
    physical `ClearAndRelease` (round 6). Nowhere is it stated who resets a supplied map (caller or
    algorithm), what a map holds after a run that threw (partial state), or which results survive a
    reset; `Reduce.Graph`'s visited set is deliberately kept between calls, so "the algorithm clears
    at start" cannot be the rule everywhere.
  - **Options for the owner.**
    - (a) Make the property-map shape the workspace surface (recommended): publish the map-taking
      overloads where an algorithm's per-vertex state is all property maps - `ShortestPath` first,
      whose `Explore` already takes its three, then the connectivity algorithms - with one lifecycle
      rule stated once in ARCHITECTURE.md: a supplied map is the caller's; the algorithm presumes it
      empty unless its contract says it accumulates (as `Reduce.Graph`'s visited set does); after a
      run that throws, its contents are unspecified until cleared; a stamped map makes the reset
      O(1). It reuses what exists, and the allocating overloads stay as the convenience surface.
    - (b) A workspace object per algorithm (`DijkstraWorkspace` holding its maps and heap, with its
      own `Reset`): one value to pass and a lifecycle on one type, but a type per algorithm, and it
      hides the representation choice the property maps make visible.
    - (c) Bounded execution as its own surface: fixed-capacity overloads over caller arrays for the
      heaps and stacks inside algorithms (the `FixedIndexedBuffer` pattern) - after (a), since it
      needs the workspace rule first.
    - Not covered by any option yet: state that is not per-vertex (`SemiringPathSearch`'s indexed heap,
      a frontier queue), which (a) leaves allocating until a frontier workspace is designed.
- **Numeric realizations of min-plus, specified (2026-12-07, round 7, G6; program D).**
  - Today: one realization, `MinPlus<Element>` over any `INumber` with `IMinMaxValue`, whose zero
    is `Element.MaxValue` and whose `Multiply` saturates through `checked` and a caught
    `OverflowException`. Read by `AllPairsShortestPaths` (both overloads, through
    `AlgebraicPathClosure`) and by tests. `ShortestPath` and `BellmanFord` do not use it: each adds
    with `TWeight`'s own operator.
  - Two limits found and stated this round (comments made true and pinned by tests, no behaviour
    changed):
    - For a floating element, `checked` does nothing, so a sum past the maximum becomes positive
      infinity, not the zero: unreachability then has two values, and `AllPairsShortestPaths`'
      `ToDistances`, which tests equality with `MaxValue`, would report such a pair as reachable at
      distance infinity. Pinned in `SemiringLawTests`.
    - `ShortestPath`'s relaxation and `BellmanFord`'s add unchecked, so an integer path sum past the
      type wraps: in Dijkstra a sum past `int.MaxValue` is reported as a large negative distance,
      below every real one. Their non-negative-weight precondition was stated; this one was not.
      Pinned in `ShortestPathNumericLimitTests` (wrapping past the type, exact within it).
  - **Candidate realizations** (the owner's list), each a semiring witness beside `MinPlus`, none
    replacing it:
    - (a) Checked bounded (recommended first): `Multiply` reports an unrepresentable finite sum -
      throws `OverflowException` - instead of reading it as unreachable; zero stays `MaxValue`. The
      laws then hold exactly wherever it returns, negative operands included, and the one thing the
      current saturation misreads becomes a refusal. Cheapest: the current body minus the catch.
    - (b) Floating with infinity as its zero, for `IFloatingPointIeee754` elements: zero is
      positive infinity, `Multiply` is plain addition (IEEE already keeps infinity absorbing), and
      NaN is a stated precondition. Removes the two-value unreachability above.
    - (c) Exact signed values with a distinct infinity: an element pairing a finite value with an
      infinity flag, so every finite value is a real distance (the maximum included) - a wider
      element, so its cost waits for measurement.
    - (d) Non-negative saturating: what `MinPlus` already is on its stated domain; naming it as such
      (a domain check on construction or a doc-only distinction) is the owner's choice.
    - Wrapping arithmetic is the owner's "generally unsuitable", and the pinned Dijkstra limit shows
      why.
  - Separately for the owner: whether `ShortestPath` and `BellmanFord` should take their arithmetic
    from a semiring witness (so a checked realization reaches them) or keep `TWeight`'s operators
    with the limit stated. The owner's rule stands either way: non-negative weights are Dijkstra's
    restriction, not min-plus's.
- **The hashed tries' rank fetch moved onto `HashMap`'s live view - DONE (2026-12-07, round 7, G7).**
  - Survey: the Tries row named an allocation-free `HashMap` enumeration as what a hashed trie needs
    for its tree topology. Its topology already existed (`TrieChildren` and `TrieNodeChildren` read
    `ChildOfRank`), but both hashed stores, `HashedChildren` and `HashedNodeChildren`, answered
    `ChildOfRank` by walking `_children.Values` - a snapshot that copies every child on each call -
    so sweeping a node's children rank by rank, which is how a tree walk reads them, cost O(n^2)
    time and O(n^2) allocation per node.
  - Change: both walk `_children.LiveEntries` instead. The order is the same - the live view walks
    the snapshots' bucket-chain order, which `HashMapLiveEntriesTests` holds it to - so every rank
    names the same child as before; the fetch is still O(n) but copies nothing. Their comments say
    so. `Letters` and `Nodes` stay snapshots.
  - Tests (`HashedChildrenRankTests`, 2): each store's ranks name every child once (and
    `HashedNodeChildren`'s follow its `Nodes` snapshot's order), and 200 fetches stay within a 1 KiB
    allocation allowance. Load-bearing check: putting `HashedChildren` back on the snapshot walk
    fails the allocation test; restored byte-identically.
  - Not changed: the fetch stays O(n) per rank, so a full sweep is still O(n^2) time. A view that
    walks once for every rank needs a children contract other than indexed `Get` - a question for
    RQ5's labeled transitions, where the hashed trie is a consumer.
- **Round 7 close-out (2026-12-07): the review's gaps after "/loop continue to address all gaps".**
  Landed: RQ6's parent survey (seven spellings), RQ5's labeled-transition survey, RQ3's compaction
  survey (select written six times), the state space split into its moves and its numbering
  (implemented), the workspace survey, the numeric realizations specified with two limits stated
  and pinned (unchecked path sums in `ShortestPath` and `BellmanFord`; a floating `MinPlus` sum
  reaching infinity rather than its zero), and the hashed stores' rank fetch moved onto `HashMap`'s
  live view (implemented: it copied every child on each fetch). Every remaining gap now needs one of
  the owner's decisions, each recorded with options and a recommendation:
  - RQ6: keep the parent spellings apart until a generic ancestor query needs `IParentStep`.
  - RQ5: a `TryTargetFrom` lookup over states identified by value, so the suffix automaton reaches
    the labeled-transition contract - program B's first identity case.
  - RQ3: a word-level rank and select in `Domain/Computing/Binary/` with `PDEP`, settling the
    dependency audit's second case by placement.
  - Workspace: publish the property-map overloads as the workspace surface, `ShortestPath` first,
    with one lifecycle rule in ARCHITECTURE.md.
  - Numeric: a checked bounded min-plus first; whether `ShortestPath` and `BellmanFord` take their
    arithmetic from a semiring witness.
  - Deferred LeetCode-tier follow-ups this round adds: `RaceCarCommands` could state only its moves;
    `BinaryChildSlot` could become public (round 6).
  - Still deferred by the owner's rulings: measurement (AR3, O5, the heap's computed adjacency),
    the LeetCode tiers (P2.8f), and the evidence store.
  The loop that drove this round stops here: nothing further is implementable without a decision.
- **A checked min-plus realization - DONE (2026-12-07, round 8, H1), G6's recommended option (a).**
  `CheckedMinPlus<Element>` (`Operations/Semirings/`), for `IBinaryInteger`
  elements: the same minimum and addition as `MinPlus`, zero still `Element.MaxValue`, but a finite
  sum past either end of the type, or one landing exactly on the maximum, throws
  `OverflowException` instead of reading as unreachable. Every value it returns is exact, negative
  operands included; the laws hold wherever both sides return, and the review's counterexample
  throws on the grouping `MinPlus` answers wrongly. Integers only, since `checked` does nothing for a
  floating type (that realization, infinity as zero, is G6's option (b), not built).
  `MinPlus` is unchanged; ARCHITECTURE.md's Semirings row names both.
  - Tests: the semiring laws over the small signed values and over long values with the zero among
    them; each refusal (past the maximum, onto it, past the minimum) and the exact neighbours; the
    counterexample; `AlgebraicPathClosure` over random graphs agrees with `MinPlus` where sums fit,
    and refuses a two-edge path whose length the type cannot hold, where `MinPlus` reads it as
    unreachable. Load-bearing check: dropping the onto-the-maximum refusal fails a test; restored
    byte-identically.
  - Not done, the owner's: wiring `ShortestPath` or `BellmanFord` to a semiring witness so the
    checked realization reaches them (G6's separate question).
- **Word-level rank and select - DONE (2026-12-07, round 8, H2), RQ3's recommended option (a).**
  `RankSelect` (`Domain/Computing/Binary/`, beside `BitWidths`): `RankBelow(word, position)`, the
  set bits below a position, and `Select(word, rank)`, the position of the set bit of a given rank -
  BMI2's `PDEP` where the processor has it, the clear-the-lowest-bit loop otherwise (internal
  `SelectByClearing`), 64 when the word has no set bit of that rank. Read by all nine one-word sites:
  rank in `PackedTrieLayout.PositionOf`, `CentreFirstColumns` and `Bitboard256.CountBelow`'s word
  layer; select in `AlphabetSlots` (a child's letter by rank), `DenseTrieLayout.PositionOfRank`,
  `GridChildren.Get`, `CellChildren.Get`, `BitboardGame.NthSetBit` and `Bitboard256.NthBit`, whose
  `PDEP` arm moved into the helper. ARCHITECTURE.md's two `Computing/Binary/` rows name it.
  - Placement: Domain, as the dependency audit foresaw for this second case; the four areas and the
    dependency policy are unchanged.
  - Named `RankSelect`, the standard name for the pair; `WordBits`, the first draft, already meant
    "bits per word" inside `Bitboard256`.
  - Behaviour: identical answers within each caller's contract. One change outside a contract: the
    grid children views' `Get` now refuses a negative index with `IndexOutOfRangeException`, as it
    already refused an index at or past the count; before, the clearing loop skipped no bits for a
    negative index and returned the first child.
  - Speed: the trie layouts, the grid views and `BitboardGame` now select with `PDEP` where they
    looped; not measured (measurement deferred), and the loop is one line to restore if a pass shows
    it losing.
  - Tests (`RankSelectTests`, 2): rank at every position of 404 words (random densities and the edge
    words) against a bit-by-bit count; select at every rank against the set bits listed, 64 at the
    popcount, for both the deposit and the clearing forms. Load-bearing checks: an off-by-one in the
    deposit, then in the clearing loop, each fails a test; restored byte-identically.
  - Concurrent copies: while this item ran, the other session's games landed four more selects -
    `HexGame.Next`, `PentagoGame.Next`, `QuartoGame.NthClearBit` (a select over the complement) and
    `ReversiGame.Next`. They are left to that session, which has been told `RankSelect` exists; two
    (Hex, Pentago) keep the selected bit as a mask, so their out-of-range move would need a guard
    before the swap. Migrated by that session the same day (`d3e4ddc64`): all four read `RankSelect.Select`, Quarto's
    two clear-bit selects as `Select(~mask, ordinal)`, and Hex and Pentago guard the out-of-range move
    so it still places nothing (`1UL << 64` would be `1UL`); the games' tests, the 3x3 Hex, 4x4 Reversi
    and 2x2 Quarto solves among them, pass unchanged.
- **The reusable workspace surface and its lifecycle rule - DONE (2026-12-07, round 8, H3), G5's
  recommended option (a), `ShortestPath` first.**
  - `ShortestPath.Dijkstra`'s workspace overload: every piece of the search's state is the caller's -
    the frontier (an `IPriorityQueue`), the distances (`IVertexMap`), the settled set (`IVertexSet`)
    and the predecessors (`IVertexSink`, so a `DiscardingVertexSink` when no path is wanted). It runs
    the same `Explore` as the allocating overloads with the exhaustive goal, refuses a frontier that
    does not start empty (`ArgumentException`, as the frontier overloads already did), and returns
    nothing: the answer is in the caller's maps.
  - The lifecycle rule, stated once in ARCHITECTURE.md's property-map paragraph: a supplied map, set
    or frontier is the caller's; the algorithm presumes it empty unless its contract says it
    accumulates across calls (`Reduce.Graph`'s visited set does); on return what it filled holds the
    answer until cleared; after a call that throws every piece is unspecified until cleared; a reset
    costs what the representation's reset costs (O(1) stamped, O(n) `ClearAndRelease` or a dense
    array). The allocating overloads stay the convenience surface.
  - Correction to G5's survey: a caller-supplied frontier already existed - the frontier overloads
    of Dijkstra and A*, and A*'s `FrontierAndPredecessors` bundle (frontier and predecessor
    dictionary) - with the distances still allocated inside. The new overload is the first that
    leaves no per-call allocation in the engine.
  - Tests (`ShortestPathWorkspaceTests`, 2): one heap and three stamped maps, allocated once, serve
    a search from each of 30 vertices of a random graph, cleared in O(1) between searches; every
    search's distances equal the allocating overload's, every recorded predecessor lies on a
    shortest path, and the frontier ends empty. A frontier holding a candidate is refused.
    Load-bearing check: removing the emptiness guard fails the refusal test; restored
    byte-identically.
  - Left for later items of program C: the connectivity algorithms' and `SemiringPathSearch`'s
    workspaces (the latter's indexed heap is not a property map), and bounded execution (option (c)).
- **Labeled transitions over states identified by value - DONE (2026-12-07, round 8, H4), RQ5's
  recommended option (a), replacing rather than sitting beside the old contract.**
  - `ILabeledTransitionLookup<TState, TLabel>` now asks `TState : notnull` and answers
    `bool TryTargetFrom(state, label, out target)`; `ILabeledTransitionStore` follows (its
    `GetOrAddTargetFrom` is unchanged). The old `TState? TargetFrom` could not say "none" for an
    `int` state, which is what kept the suffix automaton out.
  - The four existing adapters (`TrieTransitionLookup`, `TrieTransitionStore`,
    `AhoCorasickTransitionLookup`, `AhoCorasickTransitionStore`) answer the Try form; their two
    tests moved with them. Nothing in the LeetCode tier or the benchmarks named the contract.
  - New: the internal `SuffixAutomatonTransitions` (a state is its index in the automaton's state
    list; it declares that it represents `SuffixAutomaton` as a labeled transition system), and
    `LabeledWalk.TryWalk`, the one label walk: from a start state, one transition per label,
    stopping at the first that leads nowhere. `SuffixAutomaton`'s private substring walk now goes
    through it, so the automaton's `HasSubstring` and `CountOccurrences` read the shared contract.
  - Judgment calls: replacing the contract rather than adding a second one beside it - two lookup
    contracts differing only in the state constraint would be the duplication RQ5 was about; and
    the trie's own key walk (`TrieWalk`) left as it is - it reads letters through its key type and
    sits on hot paths, the part RQ5's option (c) left for measurement.
  - Tests: the suffix automaton walked through `LabeledWalk` reaches every substring of
    "abracadabra" and agrees with `HasSubstring` on probes that are not substrings; the trie and
    Aho-Corasick walks and the stores' Try reads as before. Load-bearing check: an adapter that
    ignores its label fails four tests, the automaton's own among them; restored byte-identically.
- **Round 8 close-out (2026-12-07): round 7's recommendations implemented.** The owner restarted
  "/loop continue to address all gaps from the review" after round 7 closed with every gap waiting on
  a decision; read with the standing rule to implement the recommended option, this round built:
  - H1 `CheckedMinPlus`, the checked min-plus realization (G6 (a)).
  - H2 `RankSelect`, rank and select within a word, in Domain, read by nine sites (G3 / RQ3 (a)); the
    other session migrated its four concurrent copies the same day (`d3e4ddc64`), so no hand-written
    select remains.
  - H3 Dijkstra's workspace overload and the workspace lifecycle rule in ARCHITECTURE.md (G5 (a)).
  - H4 labeled transitions over states identified by value, with the suffix automaton's adapter and
    one label walk (G2 / RQ5 (a)).
  - Recommendations that were "wait" stayed waits: RQ6's parent spellings (until a generic ancestor
    query), RQ4's full-or-none contract and a path-compressed transition contract (until a consumer).
  - Still the owner's: whether `ShortestPath` and `BellmanFord` take their arithmetic from a semiring
    witness; the floating and exact-with-infinity min-plus realizations; workspaces for the
    connectivity algorithms and `SemiringPathSearch`, and bounded execution; routing the trie's key
    walk through `LabeledWalk` (measurement); the deferred LeetCode-tier follow-ups (`RaceCarCommands`'
    invented bound, publishing `BinaryChildSlot`); and everything deferred by ruling - measurement
    (AR3, O5, the heap's computed adjacency, the speed of `PDEP` in the tries and grids), the
    LeetCode tiers (P2.8f) and the evidence store.
  - One unidentified `DSAExperimentation.Tests` failure occurred in H1's full run and did not recur
    in five reruns of that build or in any later run.
  The loop stops here.
- **Round 9 (2026-12-07): "/loop go through implementing and resolving gaps" after round 8.** Read with
  the standing rule to implement the recommended option and, where none was recorded, the option that
  changes no existing contract. Still deferred by ruling and not taken up: measurement, the LeetCode
  tiers (P2.8f and round 6-8's tier follow-ups), the evidence store, and the waits (RQ6, RQ4, a
  path-compressed transition contract).
- **The floating and exact min-plus realizations - DONE (2026-12-07, round 9, I1), G6's options (b)
  and (c).** Both in `Operations/Semirings/`, beside `MinPlus` and `CheckedMinPlus`;
  neither replaces anything.
  - `FloatingMinPlus<Element>`, for `IFloatingPointIeee754` elements: zero is positive infinity, Add
    the minimum, Multiply plain addition, since IEEE already keeps +∞ absorbing. NaN and -∞ are stated
    preconditions, unchecked. The laws hold up to rounding, and exactly where every sum is exact. A
    finite sum that overflows reads as unreachable, now as the one zero.
  - `ExtendedMinPlus<TNumber>`, for `IBinaryInteger` numbers, over `AffinelyExtendedReal<TNumber>`:
    +∞ is the zero and reserves no value of the number type, so a path exactly as long as the type's
    maximum is a real distance (`MinPlus` reads it as unreachable, `CheckedMinPlus` refuses it). A
    finite sum past either end throws `OverflowException`. +∞ extends to +∞ even by -∞ (convex
    analysis' upper addition, which keeps the zero annihilating), and -∞ extends every other value to
    -∞. Over `BigInteger` no sum is refused. The first reader of `AffinelyExtendedReal`; its cost
    against `MinPlus` (a wider element) waits for measurement.
  - Correction to round 7's G6 survey: `AllPairsShortestPaths`' `ToDistances` never sees
    `MinPlus<double>`'s second infinity. The closure seeds every unreached cell with `MaxValue`, and
    Add keeps that over an infinite sum. The second value surfaces in `SemiringPathSearch`, which seeds
    nothing: under `MinPlus<double>`, a vertex whose only path overflows is reported reached at +∞.
    `MinPlus`' comment now says so, and `SemiringPathSearchTests` pins both readings.
  - Tests: the laws (floating over exact values with +∞; exact over small integers with both
    infinities, and over `BigInteger` at 10^30); the floating overflow reads as the zero; the exact
    maximum is a real distance; the infinities' conventions; the review's counterexample refused;
    each closure equals a Bellman-Ford reference on 40 random graphs; the exact closure keeps a path
    as long as `int.MaxValue`; the search test above. Load-bearing checks: `ExtendedMinPlus` with
    `&&` for `||` in its +∞ test fails four tests, and `FloatingMinPlus` with `double.MaxValue` as its
    zero fails three; both restored byte-identically.
  - Not done: G6's (d), naming `MinPlus`' non-negative saturating domain, stays the owner's choice;
    `AllPairsShortestPaths` keeps `MinPlus` (it takes no semiring).
  - Commit `3af8d8593`.
- **The connectivity algorithms' workspace overloads - DONE (2026-12-07, round 9, I2), G5's option
  (a) carried past `ShortestPath`.** Each algorithm's per-vertex state was already property maps,
  passed inside; each now has a public overload, over a vertex universe in the topology's own child
  order, that takes them from the caller:
  - `StronglyConnectedComponents.Tarjan(successors, vertices, discoveryIndex, lowLink, onStack)`: on
    return the maps hold every vertex's index and low-link, and the on-stack set is empty again.
  - `BridgesAndArticulationPoints.Find(successors, vertices, discoveryIndex, lowLink)`.
  - `TopologicalSort.TrySort(successors, vertices, frontier, inDegree, out ordering)`: a frontier
    holding nodes is refused, as the static frontier overload already did, and it ends every run
    empty, a refused cycle included. The refusal message became one constant for the two overloads.
  - `ConnectedComponents.Count(successors, vertices, visited)`: the one whose contract accumulates,
    as `Reduce.Graph`'s does - a vertex already in the set counts as walked, so its component is
    neither entered nor counted, and on return every vertex is in it. That is what the shared body
    always did; the overload states it.
  - What each run still allocates is its own, not per-vertex: Tarjan's component stack and lists,
    the bridge and articulation lists (and a set that removes duplicate articulation points), Kahn's
    distinct vertex list and ordering. ARCHITECTURE.md's workspace paragraph names the four
    overloads.
  - Tests (one class each, 7): one set of stamped maps over a shared universe serves 30-40 random
    graphs, cleared in O(1) between runs, and every result equals the hashed overload's in the same
    order (random DAGs and cyclic graphs for the sort, both verdicts present); the maps are left as
    stated; vertices already visited are neither counted nor entered; a non-empty frontier is
    refused. Load-bearing checks: removing the sort's emptiness guard fails the refusal test; dropping
    the Tarjan test's between-run clear of the discovery-index map fails it, so the overload uses the
    caller's map. Both restored byte-identically.
- **The semiring search's workspace, and bounded execution for both single-source searches - DONE
  (2026-12-07, round 9, I3), G5's option (a) for `SemiringPathSearch` and option (c).** Resolves
  G5's "not covered by any option yet" for the search's indexed heap.
  - `SemiringPathSearch.FromSource(weighted, vertices, source, frontier, best)` takes the caller's
    `IndexedHeap`, sized once for the universe, and its best-value map. The map doubles as the settled
    set: a vertex is settled exactly when it is popped, which is when its value is written. So the
    separate settled array is gone, and the search's whole state is the two pieces. A frontier holding
    keys, or one whose capacity is below the universe's count, is refused. The allocating overload runs
    the same body; its answers are unchanged, and its settled test now reads the map (an index lookup)
    where it read an array - unmeasured, and only tests read the search.
  - `IndexedHeap` gains `Capacity` and `Clear` (O(n) in the keys held). The workspace rule needs that
    reset after a search that throws: a `CheckedMinPlus` sum the type cannot hold leaves keys on the
    heap.
  - Bounded execution (option (c)) needed no new surface for these two searches. The semiring search's
    heap has its capacity fixed at construction. Dijkstra's workspace overload takes any
    `IPriorityQueue`, so a `DaryHeap` over a `FixedIndexedBuffer` of one slot per edge plus one bounds
    it: a search pushes once for the source and at most once per relaxation. With stamped maps, neither
    search allocates once warm. ARCHITECTURE.md's workspace paragraph says so.
  - Not covered: the stacks inside other algorithms (`DepthFirstSearch`'s explicit stack, Tarjan's
    component stack) and results that are lists, which a bounded surface would take as caller-supplied
    output sinks - program C's next question.
  - Tests (`SemiringPathSearchWorkspaceTests` 4, `ShortestPathWorkspaceTests` +1, `IndexedHeapTests`
    +1): one heap and one stamped map serve a search from each of 30 vertices with the allocating
    overload's values; once warm, 30 searches of each kind stay within a 1 KiB allocation allowance; a
    one-slot buffer refuses Dijkstra's second push (`InvalidOperationException`); a checked search that
    throws leaves a key on the heap, and once both pieces are cleared the same workspace answers the
    next search exactly; a holding or too-small frontier is refused; `Clear` empties a heap for every
    key's reuse. Load-bearing checks: removing the capacity refusal fails the refusal test; a `Clear`
    that forgets positions fails the clear test and the throw-then-clear test. Both restored
    byte-identically.
- **Bellman-Ford's algebra, and G6's separate question answered - DONE (2026-12-07, round 9, I4).**
  The question: whether `ShortestPath` and `BellmanFord` take their arithmetic from a semiring
  witness, so that a checked realization reaches them. No option was recorded, so this round took the
  one that changes no existing contract.
  - Answer: both keep their weight type's own operators, with the unchecked limit stated and pinned.
    The semiring reaches the same two problems through their algebraic forms instead.
    `SemiringPathSearch` was already Dijkstra over any selective semiring. The new
    `SemiringRelaxation.TryFromSource` (`Relations/Graphs/Paths/`) is Bellman-Ford over one: rounds
    of relaxation by Add and Multiply, the universe's count less one of them, ending early when a round
    improves nothing, then one more round whose improvement reports a cycle that improves a path
    (under min-plus, a negative cycle). So `CheckedMinPlus` and `ExtendedMinPlus` refuse the sums
    the numeric forms wrap, and `ExtendedMinPlus` over `BigInteger` holds every sum.
  - Why not change them: their signatures take `TWeight : INumber` with no witness, so a semiring
    parameter would change every public overload and every caller. Their loops are the measured hot
    paths, and measurement is deferred.
  - Tests (`SemiringRelaxationTests` 2, `ShortestPathNumericLimitTests` +2): over min-plus with
    negative edges, 60 random graphs give `BellmanFord`'s verdict, both verdicts occurring, and its
    distances whenever there is no negative cycle; over max-min it always converges to
    `SemiringPathSearch`'s widest values. On a path one past `int.MaxValue`, `ShortestPath` and
    `BellmanFord` report `int.MinValue` while both semiring forms over `CheckedMinPlus` throw. Within
    the type they agree, a negative edge included. Load-bearing checks: dropping the detection round
    fails the Bellman-Ford test; letting any candidate replace a known value fails three. Both
    restored byte-identically.
- **Round 9 close-out (2026-12-07): round 8's open gaps implemented where a recommendation, or a
  contract-preserving option, existed.**
  - I1 `FloatingMinPlus` and `ExtendedMinPlus`, G6's options (b) and (c), with round 7's survey
    corrected: the closure never sees `MinPlus<double>`'s second infinity; `SemiringPathSearch` does.
  - I2 the connectivity algorithms' workspace overloads: Tarjan, bridges, the topological sort and the
    component count (G5 (a)).
  - I3 the semiring search's workspace over a caller-sized indexed heap, `IndexedHeap.Clear`, and
    bounded execution shown for both single-source searches (G5 (a) and (c)).
  - I4 `SemiringRelaxation`, Bellman-Ford over a selective semiring. It answers G6's separate question:
    the numeric forms keep their operators, and the realizations reach both problems through the
    semiring forms.
  - Left, each a wait or the owner's:
    - G6's (d), naming `MinPlus`' non-negative saturating domain: the owner's choice; its comment
      already states the domain.
    - A bounded surface for the stacks inside other algorithms and for list results: it needs a
      caller-supplied output sink, and nothing asks for one yet.
    - RQ6, RQ4 and a path-compressed transition contract: waits for a consumer.
    - Every speed question, under the measurement ruling: the trie's key walk through `LabeledWalk`,
      `PDEP` in the tries and grids, `SemiringPathSearch`'s settled test reading its map, and
      `ExtendedMinPlus`' wider element against `MinPlus`.
    - The LeetCode tiers (`RaceCarCommands`' invented bound, publishing `BinaryChildSlot`, P2.8f) and
      the evidence store, deferred by ruling.
    - The L12 owner queue and the recorded objectives, each specified only with the owner's
      go-ahead.
  The loop stops here.

- **The review of cc92615f (2026-12-07), verified against the code.** An external review of the
  branch at `cc92615f`, 65 commits after `6e42a528`. Its progress table matches the ledger (rounds 6
  to 9). Its ten findings, each checked:
  1. *Quad-tree identity* - confirmed and pinned. `QuadTreeNode` is a record, so equal subtrees are
     equal values. The tree tier keeps no visited set and enters every occurrence
     (`EqualQuadrants_AreEachEntered`), but the same tree walked by `Reduce.Graph` with a default
     `HashVertexSet` enters two nodes for a root over four equal leaves, and five with a set built on
     `ReferenceEqualityComparer` (`EqualQuadrants_AtTheGraphTier_AreOneVertexUnderRecordEquality`, new).
     The tree tier and the graph tier disagree on what a vertex is unless the caller picks the
     identity, which today can be done only through the comparer of the `HashSet` or `Dictionary`
     behind a hashed property map. AR2.4 recorded the effect; the review rightly makes it program
     B's first case. `QuadTreeNode`'s equality is unchanged, as the review asks.
  2. *`FloatingMinPlus` closure* - confirmed and pinned. Its domain is finite values and +∞, but
     `Multiply(-1e308, -1e308)` is -∞, and -∞ extended by its zero is NaN. Its comment had said a
     finite overflow reads as unreachable, true only upward; it now states the downward case, and
     `FloatingMinPlus_DownwardOverflow_LeavesTheDomain` pins it as the stated limit. The fix is item
     6 below.
  3. *Indexed adjacency is quadratic for some stores* - confirmed; recorded at G7. `HashedChildren`
     and `HashedNodeChildren` fetch a child by rank in O(k), so a sweep of k children costs O(k^2)
     entries examined (136 for k = 16, against 16 for one enumeration). Item 2 below.
  4. *Property storage is graph-specific* - confirmed: `IVertexSet`, `IVertexMap` and `IVertexSink`
     sit in `Graphs/Properties/`, keyed by vertex, dense through `IDenseVertices`. Item 3.
  5. *Workspace guarantees differ* - confirmed. The workspace overloads make state reusable and the
     caller's, but not bounded: Tarjan's still recurses and builds its component lists, a growable
     heap can grow, and an element like `BigInteger` allocates in arithmetic. Item 5.
  6. *`SemiringRelaxation` owns its result* - confirmed: `TryFromSource` allocates the
     `DenseVertexMap` it returns. Item 5.
  7. *Numeric shortest paths keep overflow limits* - as recorded at G6: `ShortestPath` and
     `BellmanFord` add unchecked, stated and pinned; the realizations reach both problems through
     `SemiringPathSearch` and `SemiringRelaxation` (round 9). Item 6 compares them.
  8. *Minesweeper's counts are bounded longs* - confirmed, and not a limitation in any run that
     finishes: each part count rises by one per placement visited, so passing `long.MaxValue` takes
     some 9.2e18 visits. `PartCounts`' comment now states the bound.
  9. *Placement follows the dependency rule* - agreed; `RankSelect` is the audit's second case
     (round 8, H2). The review adds separating the bit operation from its hardware realization for
     XVPE; recorded for program H. No new tier.
  10. *Domain grows faster than the core* - the counts are the review's (Domain 295 to 382 files,
     Data Structures 321 to 334, Algorithms 165 to 187). Its recommendation, to slow new Domain models
     and mine the recent ones for shared abstractions (Lights Out's modular solver is its example of
     the right direction; Minesweeper's constrained model counting the next), is the owner's call.
  - **The six research items the review asks to have authorized, specified in its order.** Each
    for the owner's review; none is implemented.
    1. *Identity and equality (program B).*
       - Cases: the quad tree (record equality against occurrence); the generational arenas
         (`ArenaHandle`: index and generation, a stale handle a distinct identity); `IndexedHeap`
         (items named by an int index the caller assigns); the vertex property maps (hashed ones by
         `EqualityComparer<TVertex>.Default` unless the backing collection was built with another
         comparer; dense ones by `IDenseVertices.IndexOf`).
       - Question: should identity be a witness chosen where a structure is read - as order is a
         witness - rather than whatever the vertex type's `Equals` says?
       - Options: (a) an identity witness type argument on hashed property storage (structural,
         reference, or an occurrence path), so a graph-tier walk states which identity it walks
         under, the quad tree first; (b) keep comparers inside the backing collections and state
         each structure's identity in its comment and in §3.4's table; (c) an occurrence-based
         representation for the quad tree (a vertex is a path from the root). Recommended: (a),
         with (c) as the witness the quad tree needs. Its first test is the pinned case.
       - Must not: change `QuadTreeNode`'s equality or make it a class.
    - **Item 1, identity and equality - DONE (2026-12-07), option (a).** `IVertexIdentity<TVertex>`
      (`Graphs/Properties/`, static `Same` and `HashOf`) with two witnesses, `StructuralIdentity` (the
      vertex type's own equality, which the one-argument hashed forms keep) and `ReferenceIdentity`
      (each object its own vertex); the hashed storage takes one as a type argument,
      `HashVertexSet<TVertex, TIdentity>` and `HashVertexMap<TVertex, TValue, TIdentity>`, beside the
      unchanged one-argument forms, over a BCL collection whose comparer is the witness (an internal
      `IdentityComparer`). No constructor over an existing collection: one built with another comparer
      would contradict the witness the type names. `QuadTreeNode`'s equality is unchanged.
      ARCHITECTURE.md's Properties row and property-map paragraph name the witnesses.
      - The quad tree case now states its identity in the walk's type: a graph-tier walk over a root
        and four equal leaves enters two nodes under `StructuralIdentity` and five under
        `ReferenceIdentity`.
      - Option (c) not built, and why: reference identity is node identity, not occurrence identity. One
        leaf object hung in all four quadrants (a compressed quad tree's sharing) is one vertex by
        reference while the tree tier enters it four times; telling occurrences apart needs a vertex
        that carries its position. Pinned by `ASharedQuadrant_IsOneVertexByReference_AndFourOccurrencesToTheTreeTier`;
        it waits for a consumer that shares subtrees (a hash-consed quad DAG).
      - Option (c) built (2026-12-07, the owner's loop over the review: the recommendation named it):
        `QuadTreePath` and `QuadTreeOccurrence` (a node at a path, equal by path) with
        `QuadTreeOccurrenceSuccessors`/`QuadTreeOccurrenceChildren`, the tree of occurrences. A shared leaf
        is five occurrences to a graph-tier walk; hash-consed random quad trees are walked occurrence by
        occurrence, each leaf's path its painted square (`QuadTreeOccurrenceTests`, 9); five mutations
        killed (ARCHITECTURE.md's decision log).
      - Tests: the witness forms join the property-map model tests; `VertexIdentityTests` (3) over a
        record type - set membership, map values and hash consistency under each witness; the quad
        tree's two identity tests. Load-bearing check: reference identity falling back to `Equals`
        fails a test; restored byte-identically.
      - Not done, for later items: the generational arenas' and `IndexedHeap`'s identities are read in
        item 3, where general keyed storage meets them.
      - Done (2026-12-07): both identities stated (ARCHITECTURE.md's property-map paragraph); no contract,
        since an arena issues its own keys and `IndexedHeap`'s are dense ints. `ArenaHandleIdentityTests`
        (3) pins handles keying general property storage: state for a removed value never reaches the
        value reusing its slot, and a slot-only identity witness leaks it.
    2. *Access and enumeration (program B).*
       - Facts: `IChildren` is `Count` and `Get(index)` with no cost promise. The engines read
         children by index - the explicit-stack walks keep a resume index per frame, the folds copy
         into a span. Two stores pay O(k) per index; select-backed views (grids, alphabet slots) pay
         O(1). A cursor already exists ad hoc: `AlphabetSlotsEnumerator`, and `HashMapLiveEntries`
         underneath the hashed stores.
       - Options: (a) a cursor capability - start, advance, current - offered beside `IChildren`,
         read by the engines that sweep children in order, with indexed access kept for consumers
         that need a position (in-order slots, resumable frames); (b) the hashed stores cache an
         array of children per node (memory against time); (c) leave it, the cost stated.
         Recommended: (a) as an experiment on one engine (the breadth-first reduce) over the hashed
         trie, against the indexed form, correctness first. Whether it is faster waits for
         measurement.
       - Must not: drop `IChildren`, or slow an indexed consumer.
    - **Item 2, access and enumeration - DONE as the recommended experiment (2026-12-07), option (a),
      correctness half.** A cursor capability beside indexed access: `IChildCursor<TNode>` (one
      `TryNext`) and `ICursorChildren<TNode, TCursor> : IChildren<TNode>` (`Sweep()`, the children in
      the same order as their indexes), in `Graphs/`; the cursor may be a ref struct (`allows ref
      struct`). The hashed trie offers it: `HashedChildren.Sweep()` returns `HashedChildrenCursor`, a ref
      struct over the map's live view (adding or removing a child mid-sweep ends it), and
      `HashedTrieSuccessors` - the hashed trie's first successor witness - gives
      `HashedTrieChildren`, which answers both `Get` (the O(k) rank walk) and `Sweep` (one pass). One
      engine reads the cursor: `SweepReduce.BreadthFirst` (`Relations/Graphs/Acyclic/Forests/Trees/Reducing/`, tree
      tier, `Enter` with the early stop), entering the same nodes at the same depths in the same order
      as `Reduce.Tree`'s breadth-first order over the indexes, with k cursor steps per node where the
      indexed walk makes k fetches of O(k) each.
      - Indexed access stays the general contract and no existing engine changed; the cursor is the
        specialization an engine that only sweeps can take.
      - Tests (`SweepReduceTests`, 4): over 40 random hashed tries the sweep and the indexed walk enter
        identical (node, depth) sequences; a node's sweep gives its 26 children in rank order; adding a
        child mid-sweep ends it; an algebra that stops early stops the sweep at three. Load-bearing
        check: a wrong child depth in the engine fails the equivalence test; restored byte-identically.
      - Left: the speed comparison (measurement deferred); cursors for other views (linked successors,
        computed neighbourhoods) and depth-first engines, whose frames would hold a cursor instead of an
        index - a ref-struct cursor cannot be kept in a heap frame, so they need a cursor that is not
        one; and whether any engine should prefer the cursor automatically.
    3. *General property storage (programs B and C).*
       - Facts: the three vertex contracts are general in their members and graph-specific only in
         name and folder. The non-graph identity holders a general form would serve exist: the
         arenas (occupancy, generations), `IndexedHeap` (positions per item), the schedulers and
         ECS-style models the program names (not in the code yet).
       - Options: (a) general keyed contracts in a folder above `Graphs` (a value per key, a set of
         keys, a sink), with the vertex contracts extending them unchanged, so graph code keeps its
         names and a non-graph consumer reads the general ones; (b) move and rename the vertex
         contracts (churn across every graph algorithm); (c) wait for a non-graph consumer.
         Recommended: (a), entered through the first real non-graph consumer - an arena's occupancy
         read as a key set is the nearest.
       - Must not: rename the graph contracts or add a contract with no consumer.
    - **Item 3, general property storage - DONE (2026-12-07), option (a).** `IPropertySink`,
      `IPropertyMap` and `IPropertySet` in `Relations/Maps/` - the vertex
      contracts' members, moved up and keyed by any `TKey`. `IVertexSink`, `IVertexMap` and `IVertexSet`
      now extend them and declare nothing of their own, so every graph algorithm keeps its names and
      every witness (hashed, dense, stamped, packed, discarding) serves the general contracts unchanged.
      The first non-graph consumer: `Memoizer.Memoize<TState, TResult, TMemo>` over a caller's
      `IPropertyMap` - a dense map memoizes an int state space into an array, and a stamped one is
      reused across unrelated queries with an O(1) clear. The memo may hold earlier results of the same
      recurrence and accumulates, the one stated exception to the workspace rule's "starts empty".
      ARCHITECTURE.md gains the `Capabilities/Properties/` row.
      - Tests (`PropertyMapMemoTests`, 3): hashed, dense and stamped memos give the default memo's
        answer (C(22, 11) lattice paths); a memo kept across calls computes nothing it holds; a stamped
        memo cleared between queries recomputes from nothing. Load-bearing check: a memo run that never
        reads the memo fails a test; restored byte-identically.
      - Left: the arenas' and `IndexedHeap`'s keys reading the general contracts, and general names for
        the witnesses and for `IDenseVertices` - each when a non-graph consumer needs it.
    4. *Representation and ownership (programs B and C).*
       - Facts: buffers (`IIndexedBuffer`, `FixedIndexedBuffer`, `GrowableIndexedBuffer`), live views
         (`HashMapLiveEntries`), stable handles (`ArenaHandle`), packed layouts
         (`PackedDenseVertexSet`, the tries' layouts) exist. No sparse set exists.
       - Options: (a) investigate them together through one structure that touches all four: a
         sparse set over a dense universe (dense iteration over members, O(1) clear, caller-owned
         arrays) as an `IVertexSet` witness, which tests the buffer, view, handle and layout
         questions at once; (b) survey only. Recommended: (a).
    - **Item 4, representation and ownership - DONE (2026-12-07), option (a).** `SparseDenseVertexSet`
      (`Graphs/Properties/`), the sparse set of Briggs and Torczon over a dense universe, as one
      structure answering the four questions together: buffers - its two arrays may be the caller's,
      and need no clearing, since a member is recognized only by a sparse slot pointing into the packed
      prefix at a dense slot pointing back; views - its members read in dense order (`Count`,
      `MemberAt`) without scanning the universe, which the byte-per-vertex and bit-per-vertex sets
      cannot give; handles - a member's dense position is stable until a removal moves the last member
      into the hole, stated in its comment; layout - two ints per vertex, bought for O(1) clear with no
      generation and iteration over members only. It is an `IVertexSet` (so an `IPropertySet`), and
      copies share one set, the count behind a reference.
      - Tests: it joins the vertex-set model test; `SparseDenseVertexSetTests` (4): over arrays filled
        with garbage it answers as a set model through 3,000 random adds, removes and clears and lists
        exactly the model's members; a clear leaves both arrays untouched; copies share the set; a short
        array is refused. Load-bearing check: dropping the back-pointer test fails three tests; restored
        byte-identically.
      - Left: a stable-handle variant (removal by tombstone or by generation, as the arenas do) waits
        for a consumer that keeps positions across removals.
    5. *Workspace guarantees (program C).*
       - The review's five guarantees: reusable; fixed-capacity; allocation-free execution; bounded
         execution storage; caller-controlled storage. Examples: Dijkstra's workspace overload is
         reusable and caller-controlled, fixed-capacity only over a fixed heap, and allocation-free
         only for a non-allocating element; Tarjan's is reusable but recurses and allocates its
         result lists; `SemiringRelaxation` allocates its result map.
       - Options: (a) audit every algorithm that has a workspace form against the five and record a
         table in ARCHITECTURE.md beside the workspace rule, then add a workspace form for
         `SemiringRelaxation`'s result; (b) the audit alone. Recommended: (a). The table is what the
         Rust `no_std` port will read.
    - **Item 5, workspace guarantees, and finding 6 - DONE (2026-12-07), option (a).** ARCHITECTURE.md,
      after the workspace rule, now keeps the review's five guarantees apart - reusable, fixed-capacity,
      allocation-free execution, bounded execution storage, caller-controlled storage - and rates every
      workspace form against them in a table, with what each run still owns: Dijkstra's and the 0-1
      search's are bounded only over a fixed frontier; the semiring search and relaxation are fixed and
      allocation-free over a stamped map and a non-allocating element; the topological sort, Tarjan,
      bridges, the component count and `Reduce.Graph` still own their recursion, walk frontiers or
      result lists. It notes that the element matters as much as the storage (`BigInteger` allocates).
      - Finding 6: `SemiringRelaxation.TryFromSource` gains a workspace overload filling a caller's
        `IVertexMap`; the allocating overload now forwards to it with a fresh dense map. Rounds of
        relaxation keep no other state, so over a stamped map the run allocates nothing.
      - Tests (`SemiringRelaxationWorkspaceTests`, 2): one stamped map serves a relaxation from each
        of 24 vertices, every run's values and verdict equal to the allocating overload's; a hundred
        runs over it stay within a 1 KiB allocation allowance. Load-bearing check: a relaxation that
        never writes its improvement fails both suites' tests; restored byte-identically.
      - Left: bounded forms for the recursive and list-producing algorithms (they need caller-supplied
        output sinks and explicit stacks; nothing asks yet).
    6. *Numeric contract hardening (program D).*
       - `FloatingMinPlus`' downward overflow (finding 2). Options: (a) refuse it - `Multiply`
         throws when two finite operands sum to -∞, as `CheckedMinPlus` refuses an unrepresentable
         sum; (b) restrict the domain to non-negative path sums, which would exclude
         `SemiringRelaxation`'s negative weights; (c) give -∞ a meaning in an extended arithmetic.
         Recommended: (a), one test per extension, the domain then closed.
         **DONE (2026-12-07), option (a), taken ahead of items 3 to 5 as the review's second priority.**
         `FloatingMinPlus.Multiply` refuses a sum that overflows downward to -∞ with
         `OverflowException` (an -∞ operand the same way), so the domain - finite values and +∞ - is
         closed under both operations; NaN stays the caller's precondition. Its comment states the
         refusal, and the pinned limit became `FloatingMinPlus_DownwardOverflow_IsRefused` (double and
         float, an -∞ operand, a large negative sum that still fits answered). One test of the sum per
         extension, unmeasured. Load-bearing check: removing the refusal fails the test; restored
         byte-identically. The rest of item 6 (exact against approximate laws, the comparison) remains.
       **The rest of item 6 and finding 7 - DONE (2026-12-07).** Exact against approximate: `ISemiring`'s
       comment now says which laws each realization keeps exactly and which only up to rounding, and
       `FloatingMinPlus_OverRandomDoubles_KeepsEachLawExactlyOrUpToRounding` asserts each law the way it
       holds over 20,000 random triples - the selective laws, the identities, the zero and both
       distributive laws exactly (rounding is monotone, choosing only selects), Multiply's associativity
       within four units in the last place, and at least one triple where it misses exactly, so the
       test cannot pass by accident. The comparison (finding 7): `NumericRealizationComparisonTests`
       holds Dijkstra, Bellman-Ford and the semiring search and relaxation under the saturating and
       checked min-plus to identical distances over 20 random graphs, and shows on one two-edge path
       past `int.MaxValue` how they part - the numeric forms wrap to a negative distance, the saturating
       realization leaves the far vertex unreached, the checked one throws.
       - Exact laws against approximate behaviour: the law tests already use exact-sum domains for
         the floating witness; separate them explicitly - each witness's comment states which of its
         laws hold exactly, on what domain, and which only up to rounding, and the floating law tests
         gain a tolerance form over rounded sums. No marker type or attribute (the owner's rule that
         metadata earns its place).
       - Then the comparison the review asks for (finding 7): the numeric forms against the
         realizations on the same problems, correctness first.

- **Finding 10: a cross-domain generalization survey of the recent models (2026-12-07; read-only).**
  Where each new model's computation lives, and whether it reads shared machinery:
  - Reading general machinery already (the review's Lights Out pattern): Lights Out on
    `ModularLinearSystem` and `ResidueRingLinearSystem` (`Algorithms/LinearAlgebra/`); the cube on
    `StabilizerChain` (`Algorithms/PermutationGroups/`); the octal, hexadecimal and Grundy's games on
    `SpragueGrundy` and `RetrogradeAnalysis`; Tetris and the polyomino counts on `PolyformGrowth` and
    the polyomino equivalences; Hex on `DisjointSet`; Larger than Life on the lattice models
    (`Z^n`, the triangular grid); Mastermind and Bulls and Cows on a `CodeBreaker` with guess strategies,
    `KnuthMinimax` among them.
  - Computation written inside its game, where a general family would serve:
    1. *Minesweeper's inference* (`Transitions/Games/Minesweeper/MinesweeperClues.cs`):
       boolean variables under cardinality constraints, the constraint graph split into independent
       parts, each part's satisfying assignments counted by weight with backtracking and pruning, the
       parts' count vectors convolved, and conditional counts per variable. Every step is general - the
       parts are connected components, the convolution is a polynomial product, the counting is
       constrained model counting. Recommended: specify a cardinality-constraint counting family
       (variables, at-most/exactly-k constraints, a component split reading `ConnectedComponents`, a
       weighted count per part, a convolution) with Minesweeper as its first consumer, the exact-cover
       solvers (`AlgorithmX`, `DancingLinks`) as its nearest neighbours.
       - Done (2026-12-07, owner: "extract Minesweeper's model counting as a general family"):
         `BooleanCardinalityConstraint` (`Domain/Mathematics/Constraints/`; exactly, at most, at least,
         between, a member listed twice counted twice) and `CardinalityModelCounting`/`CardinalityModels`
         (`Relations/Constraints/`): parts by `DisjointSet` (a constraint is a hyperedge, so no
         adjacency for `ConnectedComponents` is built), per-part backtracking with bounds pruning and
         long counts by weight, prefix/suffix convolution, free variables completed by binomials when a
         total is asked. `MinesweeperClues` states the board as constraints and reads its answers
         off the counts, its tests unchanged. Brute-force agreement on 400 random systems; seven
         mutations killed (ARCHITECTURE.md's decision log).
    2. *Go's groups and liberties* (`Domain/Games/Go/GoBoard.cs`): a flood fill of its own (a `HashSet`
       and a list) for a stone's group, its liberties, the dead groups, and area scoring's empty regions.
       Each is a connected component of a colour on the board's grid - what the grid successor
       witnesses and `ConnectedComponents`/`Reduce.Graph` already compute. Recommended: express them
       through a grid successor witness filtered by colour, with the engine's visited set, when the Go
       model is next touched.
       - Done (2026-12-07, owner: "express Go's flood fill through the grid walks"): each color's points
         a `Grid` by `Grid.Where`, made once per color; groups by `Reduce.Graph`, dead groups and empty
         regions by `ConnectedComponents.ReduceEach` with value states, liberties and borders as open
         neighbors on another color's grid. Go tests unchanged; agreement with a plain flood fill on 300
         random boards; seven mutations killed (ARCHITECTURE.md's decision log).
    3. *Knuth's minimax for code breaking*: a partition-minimizing guess over a hypothesis set. The
       information-reduction step is general (twenty questions, adaptive testing); one consumer so far,
       so recorded, not specified.
  - The review's recommendation to slow new Domain models while these are mined is the owner's call;
    the other session builds the models.

### Program B continued: the owner's decisions after the review of cc92615f (2026-12-07)

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#program-b-continued-the-owners-decisions-after-the-review-of-cc92615f-2026-12-07).

The review's implementation work is complete enough to move from isolated corrections to the next
program: identity, representation, access and resource ownership. The owner's decisions:

- **Game models** - emphasis changed, not scope (recorded at L3).
- **Cursor access** - a first-class research direction of program B; item C1 below is authorized.
  What matters is suspending, retaining and resuming traversal state, and the distinction between
  an access capability and its cursor's storage lifetime, more than any C# mechanism.
- **Bounded recursive algorithms** - specification authorized; item C2 below. Recursion is one
  realization of state management, not a property of the algorithm.
- **`RankSelect`** - keep the portable and hardware realizations as they are. The layers are named
  for program H, with no dispatch framework in the prototype: the mathematical operation (rank and
  select), the algorithmic realization (clearing bits, `SelectByClearing`; binary subdivision), the
  hardware realization (population count, PDEP) and the selection (`Bmi2.X64.IsSupported`). A strategy
  surface is introduced only when a concrete experiment needs one.
- **Measurement** - the moratorium stays; item M below is prepared and not run.
- **Qualifications** - occurrence identity is the finite tree unfolded from shared subtrees, with no
  termination over cyclic relationships (a walk ends only at `QuadTreePath`'s depth-31 refusal) and
  a stated cost: three ints per occurrence, the path hashed instead of a reference
  (`QuadTreeOccurrence`'s comment). The model counter's longs are exact within their domain, not
  unrestricted; its per-part increments are now checked, so past the bound a run is refused rather
  than wrong, and a big-integer part count is recorded as the unrestricted strategy.
- **Development order from here:** (1) resumable access and cursors; (2) identity and addressing -
  scope, equality, resolution, invalidation, relocation; (3) storage and views - dense and sparse,
  contiguous and segmented, ownership and borrowing; (4) general property storage through
  meaningful non-graph consumers; (5) bounded execution - explicit stacks, reusable workspaces,
  output sinks, failure semantics; (6) associative and ordered structures - shared map capabilities,
  equality, hashing, ordering, indexing. Preserve existing implementations; no speculative universal
  contracts.

- **C1. Resumable access and cursors (program B; authorized 2026-12-07).**
  - Facts: `IChildren` is `Count` and `Get(index)` with no cost promise - indexed access, random
    access where `Get` is O(1). `ICursorChildren` (item 2) adds a sequential sweep whose cursor may be
    a ref struct, so it cannot live in a heap frame. `IBinaryChildSlots` is positional access. Nothing
    is resumable: `DepthFirstWalk` recurses on the call stack and re-reads a child by index after each
    return, O(k) per read over `HashedChildren`, so a hashed node of k children costs O(k^2) per visit;
    `DepthFirstSearch.Traverse` pushes successors rather than positions. No consumer needs
    bidirectional access yet.
  - Capabilities, as the owner lists them: indexed, sequential, resumable, bidirectional, random
    access, positional. Capability and storage lifetime are separate axes: a sequential cursor that
    is a ref struct is the same capability as one that is a plain value, with a shorter lifetime.
  - Options, all three to be built and compared for correctness (speed waits for item M):
    (a) a plain value-type cursor a frame can hold - the view and a position together;
    (b) a cursor state the representation resumes - the frame keeps only a small value (a position),
    and the view, re-read from the node, advances it: `Start()` and `TryNext(ref state, out child)`;
    (c) materialized adjacency - a node's children copied once into frame-owned storage, the reference
    strategy.
  - Recommended: (b) as the resumable capability, since the frame holds only the position and the
    representation keeps its meaning, with (a) as an adapter over it and (c) as a strategy over any
    `IChildren`. First consumer: an explicit-frame depth-first reduce (shared with C2) over the hashed
    trie, entering the same nodes at the same depths in the same order as `DepthFirstWalk`.
  - Must not: drop indexed access or the ref-struct cursor; box or heap-allocate per cursor.
  - **Built (2026-12-07), all three options on one engine, correctness half.** `HashMapPosition` and
    `HashMap.TryAdvance` (the live walk's state as a value, the enumerator now sharing the step);
    `IResumableChildren`, offered by `HashedTrieChildren`; `IFrameCursor` with `IndexedFrameCursor`,
    `ResumedFrameCursor` (b), `CarriedFrameCursor` (a) and `MaterializedFrameCursor` (c), in
    `Relations/Graphs/Cursors/`. The engine is C2's `BoundedReduce`. Every strategy enters and
    exits as the recursive walk over 40 random hashed tries; over a fixed buffer (b) and (a) allocate
    nothing per node and (c) does. Left: resumable views beyond the hashed trie (linked successors,
    computed neighbourhoods), bidirectional access (no consumer), and the speed comparison (item M).
- **C2. Bounded execution for recursive algorithms (program C; specification authorized
  2026-12-07).**
  - Facts: `DepthFirstWalk`, Tarjan (`StronglyConnectedComponents`) and `BridgesAndArticulationPoints`
    recurse on the C# stack, as deep as the graph. Tarjan also keeps a component stack - a BCL
    `Stack<TVertex>` named `CallStack`, though it is not the call stack - and builds `List<List<>>`
    output; bridges builds result lists. Per-vertex state is already caller-suppliable (round 9, I2).
  - Resources to control apart, as the owner lists them: execution frames (explicit capacity),
    per-vertex state (property storage), algorithm-specific stacks (their own capacity and lifetime),
    output (caller storage or sinks), exhaustion (explicit failure and partial-result semantics).
  - Options: (a) an explicit-stack strategy beside each recursive form: frames in a caller-supplied
    `IIndexedBuffer` with a stated capacity, each algorithm-specific stack supplied separately with
    its own capacity, output to a sink, and a run that reports exhaustion as an outcome value - which
    resource ran out - with the partial result defined (what has been emitted is final; the property
    maps are unspecified until cleared); (b) one workspace object bundling every resource.
    Recommended: (a). The owner's instruction rules out (b) as a default: Tarjan's frames and its
    component stack are different things.
  - First consumers, in order: the depth-first reduce (C1's engine), Tarjan, bridges.
  - Must not: replace or slow the recursive forms (they stay, a legitimate strategy); merge the DFS
    frames and Tarjan's component stack; throw where exhaustion can be reported.
  - **First consumer built (2026-12-07): the depth-first reduce.** `BoundedStack` (a caller's
    `IIndexedBuffer` with a stated capacity, `TryPush` refusing past it), `WalkFrame`, `RunOutcome`
    (`Completed`, `FramesExhausted`, `WorkStackExhausted`) and `BoundedRun`; `BoundedReduce.DepthFirstTree`
    and `DepthFirstGraph` over `BoundedDepthFirstWalk`. Partial result: the reduce so far, the open path
    on the stack, every entered node having had a frame. Tests `BoundedReduceTests` (8),
    `BoundedStackTests` (4), `HashMapPositionTests` (4); seven mutations killed. Next: Tarjan, then bridges.
  - **Tarjan and bridges built (2026-12-07).** `TarjanBounded` (frames and component stack as two
    `BoundedStack`s with their own capacities, `TarjanMaps`, a component-number sink; outcome names the
    stack that ran out; components written before a stop are whole) and `FindBounded` (`LowLinkFrame`,
    `LowLinkMaps`, bridges and articulation points into caller sets; everything written is true). Tests
    `TarjanBoundedTests` (6, one checking a run over fixed buffers and dense maps allocates nothing),
    `BridgesBoundedTests` (4); eleven mutations killed. C2's three named
    consumers are done; the workspace guarantees table rates them. Left: a bounded form of the other
    recursive engines (the folds, `CheckedFold`), each when a consumer needs it.
- **B2. Identity and addressing (program B, the owner's development order item 02; 2026-12-07).**
  - Survey, by the owner's five questions:
    - *Equality* - chosen where state is kept: `IVertexIdentity` witnesses (structural, reference),
      `QuadTreeOccurrence` (by path), a dense universe's index, `ArenaHandle`'s record equality.
    - *Resolution* - from a name to what it names: `GenerationalArena.TryGet`, `IDenseVertices.IndexOf`
      and `VertexAt`, `HashMap.TryGetValue`, `IndexedHeap`'s key to position.
    - *Invalidation* - when a name stops naming: a removed value's handle goes stale by generation; a
      live walk or `HashMapPosition` by the storage's version once a key changes; a stamped map's
      values by the epoch at `Clear`; a sparse set member's dense position when a removal moves the
      last member into its hole.
    - *Relocation* - a value moving while its name holds: `DenseGenerationalArena` moves the last value
      into a removed one's place and repoints its handle; `HashMap` regrowth moves entries (positions
      are invalidated rather than followed); `SparseDenseVertexSet`'s swap-remove.
    - *Scope* - the gap. A handle, a position or an index means something only in the structure that
      issued it, and nothing checks that: an `ArenaHandle` from one arena resolves in another of the
      same type, silently, to whatever holds that slot and generation; a `HashMapPosition` from one map
      walks another's storage, to a wrong entry or an index exception.
  - Options for scope: (a) the issuer stamps its names with its own scope - a per-instance id - and
    refuses a foreign one at resolution (4 bytes per name, one comparison per resolve); (b) a phantom
    type parameter per issuer type, which separates arenas of different declared types at compile
    time but not two instances of one type; (c) state scope as the caller's precondition.
    Recommended: (a) where a foreign name returns wrong data silently - arena handles and hash map
    positions - and (c) where the scope is already a type argument or the caller's own (dense indexes
    taken through a universe, `IndexedHeap`'s caller-assigned keys, occurrence paths within one tree).
  - Must not: change what a name resolves to inside its own issuer; make the default handle resolve.
  - **Built (2026-12-07), option (a) where recommended.** `ScopeIssuer` (`DataStructures/Capabilities/
    Identity/`); `ArenaHandle` gains `Scope`, stamped by the arena (also the dense arena, which composes
    it) and required at resolution; `HashMapPosition` carries its map's scope, assigned lazily on the
    map's first `StartPosition`, and `HashMap.TryAdvance` refuses a foreign or default position. Tests in
    `ArenaHandleIdentityTests` (+3) and `HashMapPositionTests` (+3); three mutations killed. Left:
    invalidation and relocation are surveyed and already handled where they occur; no further change is
    recommended until a consumer needs one (a relocating store whose names must follow, such as a
    compacting arena with external references).
- **B3. Storage and views (program B, the owner's development order item 03; 2026-12-07).**
  - Survey:
    - *Dense and sparse* - dense: `DenseVertexMap`/`Set` (a slot per universe vertex),
      `PackedDenseVertexSet` (a bit each), the stamped forms, `DenseGenerationalArena` (values packed);
      sparse: the hashed maps and sets, `SparseDenseVertexSet` (dense members over a sparse index),
      `GenerationalArena` (slots with holes).
    - *Contiguous* - `DynamicArray`, `HeapArray`, `FixedIndexedBuffer`, `GrowableIndexedBuffer`,
      `CircularBuffer` (a ring, its capacity a witness), `CursorSequence` (a gap buffer, two arrays).
    - *Segmented* - none. Every growable buffer doubles and copies, so growth relocates every element
      (B2's relocation) and a large buffer needs one contiguous block.
    - *Ownership and borrowing* - caller-owned arrays (`FixedIndexedBuffer`, `SparseDenseVertexSet`),
      caller-supplied workspaces under ARCHITECTURE's lifecycle rule, borrowed views (`HashMapLiveEntries`
      and spans, ref structs the compiler keeps on the stack), and struct witnesses whose copies share one
      storage. Borrowing is checked only where a ref struct carries it; elsewhere it is stated.
  - Options: (a) a segmented witness of `IIndexedBuffer` - fixed-size chunks allocated as the buffer
    grows, an index split into chunk and offset by shift and mask, growth adding a chunk and never moving
    an element - read by everything that takes a buffer (`DaryHeap`, `BoundedStack`); (b) survey only.
    Recommended: (a), the contract's third witness with a third growth law beside fixed and doubling.
  - Must not: change the existing buffers or what a consumer computes over them.
  - **Built (2026-12-07), option (a).** `SegmentedIndexedBuffer` and its storage in
    `Products/Sequences/Arrays/`; `SegmentedIndexedBufferTests` (10: a list model at three chunk
    sizes, growth moving nothing, chunk reuse and a non-allocating refill, `DaryHeap` and `BoundedStack`
    over it, the size bounds); four mutations killed. Left: whether its access cost matters (item M).
- **B4. General property storage through non-graph consumers (program B, item 04; 2026-12-07).**
  - Facts: the general contracts (`IPropertySink`, `IPropertyMap`, `IPropertySet`) serve every graph
    algorithm and one non-graph consumer, `Memoizer`; B2 added edge-keyed bridge sets and handle-keyed
    storage. `IndexedHeap` keeps per-key state - each key's heap position and priority - in arrays
    indexed by dense int keys, so its three users (`ShortestPath.DijkstraByDecreaseKey`,
    `MinimumSpanningTree`, `SemiringPathSearch`) need a dense universe and translate each vertex to an
    index first.
  - Options: (a) a keyed indexed heap whose per-key position and priority live in caller-chosen
    `IPropertyMap`s - hashed for any key type, dense over a universe, stamped for reuse - its keys in an
    `IIndexedBuffer`, beside `IndexedHeap`, which stays for dense int keys; (b) rewrite `IndexedHeap` in
    place (churn through three users); (c) leave it.
    Recommended: (a), a data structure whose per-key state is the general contracts' first non-graph,
    non-memo consumer; it holds the same law as `IndexedHeap` (each key once, its priority updated in
    place) and is held to it by a model test against `IndexedHeap`.
  - Must not: change `IndexedHeap` or its users; add a contract.
  - **Built (2026-12-07), option (a).** `KeyedIndexedHeap` beside `IndexedHeap`; `KeyedIndexedHeapTests`
    (4: a model run against `IndexedHeap` over hashed and dense maps, exact including ties; a decrease-key
    Dijkstra over string vertices against relaxation; the refusals and `Clear`; a non-empty buffer
    refused); five mutations killed. Left: moving a library user onto it (`DijkstraByDecreaseKey` over a
    non-dense universe) when one is wanted.
- **B6. Associative and ordered structures (program B, item 06; 2026-12-07; survey).**
  - Facts: five ordered sets - `BinarySearchTree`, `AvlTree`, `LeftLeaningRedBlackTree`, `Treap`,
    `OrderStatisticTreap` - each with `Insert` and `Has`, four with `TryDelete` (the left-leaning
    red-black tree has no deletion), one with order statistics (`Select`, `RankOf`); no contract
    names what they share, and each takes its order as a runtime `IComparer`, where the heaps take
    theirs as a static witness (`IHeapOrder`). The hashed map takes an `IEqualityComparer`; the tries
    state `IPrefixMap`; the property contracts are maps by key with no order. No map is ordered: the
    search trees hold values, not key-value pairs.
  - Questions for its specification, in order: (1) one ordered-set contract over the five, with a law
    suite (a sorted-set model) as the first consumer, and order statistics as its refinement; (2) the
    order as a static witness, as the heaps' is, beside the comparer forms; (3) an ordered map (keys
    with values) only when a consumer asks; (4) how the hashed and ordered capabilities relate to the
    property contracts (a key set is a property set; an ordered set adds order).
  - Recommended first step, revised (2026-12-07): no contract yet. Five witnesses share the members, but
    nothing in the library is written against them, so a contract now is the speculative kind the owner
    cautioned against; the shared law is held by a test instead. Done: `OrderedSetLawTests` (6: the four
    deletable sets and the left-leaning red-black tree against a sorted-set model, the order-statistic
    treap's `Select` and `RankOf` against the model's order; a mutated `RankOf` fails it). The contract,
    a static order witness and an ordered map wait for a consumer.
- **M. A targeted measurement pass (prepared 2026-12-07; not to be run until measurement reopens).**
  | Experiment | Question |
  | --- | --- |
  | Static topology adapters | Does the adapter disappear in compilation? |
  | D-ary heap adjacency | What does computed topology cost? |
  | Binary heap adjacency | Computed relationships against maintained tables |
  | Cursor traversal (item 2, C1) | Does removing repeated indexing speed a traversal? |
  | `RankSelect` | Portable clearing against PDEP |
  | Stamped property storage | Reset cost against memory and access overhead |
  | Reusable workspace | Which allocation and initialization costs are removed? |
  | Min-plus realizations | The cost of each numeric guarantee |
  Each keeps matched workloads, an explicit measurement scope, an A/A comparison, the correctness
  evidence beside the numbers, and inconclusive results recorded as such.

### Program S: strategy surfaces and the specialization frontier (owner, 2026-12-08)

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#program-s-strategy-surfaces-and-the-specialization-frontier-owner-2026-12-08).

The owner made strategy-surface development a cross-cutting L12 program beside A to H (ARCHITECTURE
§21.10): every program explores its dimensions as surfaces and what is gained when they are removed,
and phase 5's experiment infrastructure later discovers, tests and measures them. The owner's rulings:
- Interfaces: §21.9's two rules are widened. A named intersection that adds no member or law is
  justified as a substitution boundary or specialization target; maximize composability, not interface
  count; a structural guarantee is told apart from an injected policy.
- Every specialization record names the layer it replaces, the dimensions bound and still open, and the
  state, operations and abstractions removed; configurations carry a status (possible, compatible,
  implemented, admitted, verified, measured, excluded).
- Do not create every possible implementation or add parameters only to make a family configurable:
  each strategy is a meaningful computational, representational or experimental alternative.
- Measurements stay deferred; the architecture and correctness work does not wait for them.
- Order: first a read-only inventory of the main library; then the specialization frontiers of
  representative families - folds, heaps, range aggregation, associative structures.
- **S1. The inventory (read-only; started 2026-12-08).** For each area: the generic families and the
  dimensions their parameters open; closed configurations exercised; partially specialized and
  dedicated implementations; replacement contracts; experiments and specialization records; missing
  surfaces (coupled dimensions); missing frontier comparisons.
- **S1 findings (2026-12-08; four read-only surveys, their key claims spot-checked).** Rungs as §21.10
  numbers them: 1 runtime-composed, 2 statically composed, 3 partially bound, 4 closed, 5 partially
  specialized, 6 fully specialized, 7 problem-minimal, 8 hardware-specific.
  - *Folds, reduces and walks.* Generic families: `TreeFold` (representation and identity through a
    static or value witness, child order, evaluation recursive or iterative, algebra), `DagFold` and
    `CheckedFold` (memo by overload, recursive only), `Reduce.Tree/Graph` (order strategy, algebra with
    early stop, caller visited set), `Reduce.Binary`, `BoundedReduce` (frame cursor, caller frames),
    `SweepReduce`, `BinaryCutFold`, the traversals. Partially specialized: `TreeFoldRecursion` (memo
    removed), `InOrderReduceOrder` (representation and arity removed), `InOrderSlotReduceOrder`,
    `BinaryCutFold`. Dedicated: `InOrderTraversal`, `ParentChain`, `Memoizer`, hand-written problem arms.
    Contracts: `IFoldAlgebra`, `IFoldEvaluationStrategy`, `IReduceOrderStrategy`, `IFrameCursor`,
    `IChildOrder`, the successor suites; no shared suite for the fold engines or reduce orders.
    Experiments: fold tiers, recursive against iterative, binary fold forms, tree representations,
    reduce orders, visit guards; several without baseline rows. Records: graph to DAG fold, DAG to tree
    fold, tree fold to segment tree. Coupled: evaluation open only at the tree tier (`DagFold` overflowed
    on a 3,000-deep skewed tree); fold workspace always internal; cursor access tied to order and tier,
    and exclusive of `IChildOrder`; no library binary fold over slots; folds return the root only;
    `InOrderReduceOrder` ignores its successor and order arguments. Missing rungs: 1 everywhere; 5 for
    memo removal and in-order forms; 6 between `BinaryCutFold` and a tree fold over segment-tree
    witnesses; 7 for the DAG problems (no hand-memoized arm); 8.
  - *Heaps and priority queues.* Families: `DaryHeap` (order, shape, storage; arity compile-time only
    when binary), `KeyedIndexedHeap`, `BucketQueue`. `Heap` is written by hand, not a closed `DaryHeap`;
    `HeapByTopology` is the general derivation; `IndexedHeap` is `KeyedIndexedHeap`'s dense dedicated
    form; the linked heaps are dedicated and share no meld engine. `IPriorityQueue` has a shared suite,
    but `LeftistHeap`, `SkewHeap`, a quaternary `DaryHeap` and the segmented buffer are not in it. No
    contract names a decrease-key queue (`IndexedHeap` and `KeyedIndexedHeap` share none) or meld. One
    experiment: hand sift against the general walk (about 88x to 260x). Coupled: sifting cannot be
    swapped without the class; the general walk is welded to binary arity and `HeapArray`; the
    decrease-key frontier is hard-wired to `IndexedHeap` in Prim, decrease-key Dijkstra and the
    semiring search; every frontier parameter is `class`-constrained, excluding struct frontiers.
    Missing rungs: 1; 3 (arity, storage and map sweeps); 4 against `Heap` (correctness only); 5 (a
    dedicated sift over open storage); 6 except `Heap`; 7 (0-1 BFS and Dial unbenchmarked); 8. No
    specialization record for heaps.
  - *Range aggregation.* Families: `SegmentTree` (monoid, range action), `FenwickTree` (abelian group),
    `PrefixFenwickTree`, `RangeFenwickTree` (a product group), `SparseTable` (idempotent), `PrefixSums`,
    `MatrixPrefixSums`, `Scan`. **No dedicated rung exists:** `LazySegmentTree` was merged into
    `SegmentTree` (§13.10) and the hand-written Fenwick loops and two-tree range form were replaced
    (§13.13), so §21.10's own example, a dedicated sum segment tree beside the monoid tree configured
    for addition, has nothing to stand on. `IRangeQuery` is the one shared contract (`SparseTable` not in
    its suite; no update or prefix contract). `SparseTable` and `PrefixFenwickTree` have no consumers.
    Coupled: storage tied to decomposition; evaluation not swappable (no direct-arithmetic arm); update
    kinds tied to structures; no range-add point-query form; `DirectProduct` only for groups, so
    solutions keep parallel min and max trees; `GcdOperation` declared only a monoid. Missing rungs: 1;
    3 and 4 (no structure-against-structure comparisons beyond two); 6; 8.
  - *Associative and ordered.* Families: `HashMap` (equality as a runtime comparer; chaining, load
    factor, growth fixed), `Set` (over `HashMap`), `ParetoFrontier` (static dominance order), the tries
    (key reading, letter, child store, payload; alphabet and layout), the hashed and dense vertex maps
    (identity witness or universe). Dedicated against configured: `ArrayNodeTrie` against the prefix
    sets, `TwoFieldBitTrie` against `BitTrieSet`, `PooledCountedBitTrie` against the counted multiset,
    the dense vertex maps against the hashed. No shared contract: the five ordered sets (B6's law test
    instead), `IntervalSet` against `IntervalSearchTree`, `HashMap` and `Set` (no interface at all, not
    the property contracts). Coupled: the trees take a runtime `IComparer` and require `IComparable` -
    where heaps, windows, Pareto and identity use static witnesses; equality split between
    `IEqualityComparer` and `IVertexIdentity`; balance, augmentation and node layout fused per tree;
    trie stores tied to the node payload. Missing rungs: balancing policies never compared; no store or
    hash comparison as a strategy swap; no rung 1.
  - *State-space search.* `DepthLimitedSearch` opens cutoff, transposition, ordering and evaluation
    internally, but the public surface fixes three configurations; memo engines over `IRecurrence`
    (hashed, dense, any `IPropertyMap`, tabulations) have a differential suite; `Backtrack` and
    `BranchAndBound` take delegates only; Algorithm X fixes column choice and storage; symmetry
    reduction is absent from game search. No specialization records for search.
  - *Across the library.* (1) Rung 1 is absent everywhere and rung 8 nearly so (only `RankSelect`'s
    PDEP). (2) No configuration has a recorded status. (3) The Learning project's
    `SpecializationRecord` holds the two ends, the implementations and the evidence; it has no field
    for the replaced contract, and its prose aspects lack the bound and open dimensions §21.10 asks for;
    records exist for six concepts only (folds, range aggregation, monotone search), none for heaps,
    associative structures or search. (4) Substitution boundaries that the revised §21.9 now justifies
    and that are missing: an ordered set, an indexed (decrease-key) priority queue, meld, a map shared
    by `HashMap` and the property contracts, prefix and update contracts for range structures, an
    overlap contract for the two interval structures. (5) Order as a runtime comparer and as a static
    witness coexists without a comparison.
- **S2. The heap family's frontier (next; §21.10's worked example).** In order: (a) the shared
  `IPriorityQueue` suite configured for every implementation (both linked heaps, quaternary, segmented
  storage); (b) sifting as a surface - a maintenance witness swapped without changing storage, order or
  arity, with the current swap sift, a hole sift and the general walk over `DaryHeapSuccessors`; (c) an
  indexed priority queue contract that `IndexedHeap` and `KeyedIndexedHeap` satisfy; (d) a partially
  specialized binary heap (dedicated binary arithmetic, open storage and order) between a closed
  `DaryHeap` and `Heap`; (e) the configuration statuses and specialization records for the family.
  Then the range family (dedicated sum segment tree and hand-written Fenwick restored as rung-6 arms
  beside the general ones; `SparseTable` in the shared suite), the associative family (the ordered-set
  contract; a static order witness), and the folds (records with bound and open dimensions).
  - **S2 built (2026-12-08): (a) to (e).** (a) The `IPriorityQueue` suite covers both linked heaps, a
    quaternary shape, the segmented buffer, `ComposedHeap` and `BinaryHeap`. (b) `IHeapMaintenance` with
    `SwapSift`, `HoleSift` and `BottomUpSift`, swapped through `ComposedHeap` (all four dimensions open);
    the three leave the same array after every operation. (c) `IIndexedPriorityQueue`, satisfied by
    `IndexedHeap` and `KeyedIndexedHeap` under one contract suite; `SemiringPathSearch` written against it
    and a keying, with `FromSourceByKey` for vertices without a dense numbering. (d) `BinaryHeap`. (e) The
    rung table, configuration statuses and records in ARCHITECTURE.md's decision log. Tests:
    `HeapMaintenanceTests` (7), `IndexedPriorityQueueContractTests` (4 configurations, 12),
    `SemiringPathSearchByKeyTests` (3), and the suite's 15 new configurations; mutations killed (see the
    decision log). Left: rungs 1 and 8, the general walk as a maintenance, Prim and decrease-key Dijkstra
    onto the contract, meld, measurement.
  - **S3 built (2026-12-08): the range family's dedicated rung.** `SumSegmentTree` and `SumFenwickTree`
    beside the general trees; `IPointAssignRangeQuery` and `IPointAddRangeQuery` as their boundaries;
    `RangeFrontierContractTests` (point assignment over three structures, point addition over three, every
    range of a fixed sequence over seven - `SparseTable` under minimum only - the dedicated Fenwick build
    against the general one, argument refusals). Left: rungs 1, 5 and 8; `GcdOperation`'s under-declared
    laws; an update contract across assignment and accumulation; measurement.
  - **S4 built (2026-12-08): the ordered sets' contracts (B6 reopened).** `IOrderedSet`,
    `IRemovableOrderedSet`, `IOrderStatisticSet` in `Relations/Orders/OrderedSets/`; each tree
    declares its level and answers minimum and maximum through `SearchTreeExtremes`;
    `OrderedSetContractTests` replaces the delegate law test (renamed from `OrderedSetLawTests`). Left: a
    static order witness beside the runtime comparer, a general balanced-tree composition with balance and
    augmentation policies, and the folds' records (S5).
  - **S5 built (2026-12-08): the fold family's records and binary rung.** Every Learning specialization
    record now carries three more required aspects (the replaced contract, the dimensions bound and left
    open, the resource change), all six existing records updated; `BinarySlotFold` and
    `IBinarySlotFoldAlgebra` in `Relations/Graphs/Acyclic/Forests/Trees/Folding/`, the fold-form benchmark's slot arm
    running it, and the tree fold's record to the binary-tree fold (`TreeFold.ToBinaryTreeFold`).
    `BinarySlotFoldTests` (2). Left: an iterative DAG fold, caller-supplied fold workspace, cursor access
    in the folds, the missing records (S1's fold findings), and state-space search's frontier (S6).
  - **S6 built (2026-12-08): state-space search's surface.** `GameTreeSearch` (`Value`,
    `BestMoveByDeepening`) opens the depth-limited search's five axes to callers; the cutoff and table
    witnesses, `TableEntry` and `ScoreBound` are public (`CanAnswer`, `SearchWindow` and the engine
    internal); `PropertyMapTranspositionTable` puts a table on any `IPropertyMap`. `Negamax` and
    `AlphaBeta` stay as the partly bound configurations they were. The rung table and statuses are in
    ARCHITECTURE.md's decision log. `GameTreeSearchTests` (4; six mutations killed by it alone). Left:
    symmetry reduction as the table's identity, a bounded table's replacement policy, `Backtrack` and
    `BranchAndBound` with witnesses in place of delegates, Algorithm X's column choice and storage, and
    the program's cross-family follow-ons (rungs 1 and 8, a static order witness for the trees, Prim and
    decrease-key Dijkstra onto `IIndexedPriorityQueue`, meld, the general walk as a maintenance,
    `GcdOperation`'s laws, the folds' remaining records).
  - **S7 built (2026-12-08): the decrease-key frontier opened.** Prim, decrease-key Dijkstra and the
    semiring search's dense form each take any `IIndexedPriorityQueue` keyed by the universe's index; the
    closed forms delegate over a fresh `IndexedHeap`. `DecreaseKeyFrontierTests` (3), two facts in
    `PrimTests`, three in `SemiringPathSearchByKeyTests`; six mutations killed (ARCHITECTURE.md's decision
    log). The `class` frontier constraint S1 counted as coupling is kept, with its reason, and now also
    holds on the keyed form; it is lifted only if item M measures the shared instantiation as a cost.
    Left of the follow-ons: rungs 1 and 8, a static order witness for the trees, meld, the general walk
    as a maintenance, `GcdOperation`'s laws, the folds' remaining records.
  - **S8 built (2026-12-08): the gcd's laws.** `GcdOperation` declares `ICommutativeMonoid` and
    `IIdempotentMonoid` (over the non-negative integers, its domain); the law test and a sparse-table
    range-gcd test hold it; two mutations killed. The range-gcd solutions are not migrated (LeetCode tier
    deferred).
  - **S9 built (2026-12-08): the general walk as a maintenance, finishing S2 (b).** `WalkSift` in
    `Relations/Graphs/Acyclic/Forests/Trees/Heaps/`, swapped through `ComposedHeap` over any shape and storage;
    in `HeapMaintenanceTests` (the fourth sift, and `HeapByTopology` among the rungs) and the
    priority-queue suite (quaternary, by maximum); four mutations killed. Left of the follow-ons: rungs 1
    and 8, a static order witness for the trees, meld, the folds' remaining records (an iterative DAG
    fold, caller-supplied fold workspace, cursor access in the folds).
  - **S10 built (2026-12-08): the memoizing folds' iterative evaluation.** `FoldIteration` (internal) is
    `FoldRecursion` with an explicit frame stack, the same memo calls under any policy;
    `DagFold.FoldIteratively` (hashed, dense) and `CheckedFold.TryFoldIteratively` (hashed);
    `IterativeMemoizedFoldTests` (4); five mutations killed. Left of the follow-ons: rungs 1 and 8, a
    static order witness for the trees, meld, caller-supplied fold workspace, cursor access in the folds,
    the folds' remaining records (graph to tree reduce, recursive to bounded, indexed to cursor, reference
    to value identity).
  - **S11 built (2026-12-08): meld under one contract.** `IMeldablePriorityQueue<Element, TOrder, TSelf>`
    in `DataStructures/Capabilities/PriorityQueues/`; the three linked heaps satisfy it, `MergeWith`
    renamed `Meld`; `MeldablePriorityQueueContractTests` (four laws, six configurations). The contract
    found a defect: a leftist or skew heap merged with itself emptied itself; both now refuse, and the
    pairing heap refuses a null partner. Five mutations killed, both restored self-merges among them.
  - **Rungs 1 and 8 decided (2026-12-08):** rung 1 is an experiment arm by §21.2's rule ("dispatch
    measured, never library code") and enters each family with item M; rung 8 enters a family only when
    measurement shows the portable form leaves performance unused (`RankSelect`'s PDEP is the instance).
    Neither stays on the follow-on list. Left of the follow-ons: a static order witness for the trees,
    caller-supplied fold workspace, cursor access in the folds, the folds' remaining records.
  - **S12 built (2026-12-08): the search trees' order as a dimension.** `AvlTree<TValue, TComparer>`
    (`TComparer : struct, IComparer<TValue>`) is the engine; `NaturalOrderComparer` (static) and
    `RuntimeComparer` (any comparer object) in `Relations/Orders/OrderedSets/`; the one-argument
    `AvlTree` is the engine over `RuntimeComparer`, unchanged for callers. The AVL tree represents the
    family; the other four keep their comparers until item M. Verified in the ordered-set suite and
    `AvlTreeTests`; five mutations killed. Left of the follow-ons: caller-supplied fold workspace, cursor
    access in the folds, the folds' remaining records (each needs new Learning concepts at both ends).
  - **S13 built (2026-12-08): the folds' reusable workspace.** `FoldWorkspace<TResult>` (the result stack
    a fold borrows); `TreeFold.Fold` and `DagFold.Fold` (with a caller's memo) take it; the workspace
    table gains both rows. `FoldWorkspaceTests` (5); four mutations killed.
  - **Lint debt found (2026-12-08):** Program S's commits were landed without the code-standards sweep the
    implementation contract asks for. Running it over the files changed since 38c7d2fef found 173 findings
    on changed lines (library and tests); the next step brings the library's to zero or to waivers with
    reasons, and the cheap test ones with them.
  - **Lint debt cleared (2026-12-08):** library findings on Program S's changed lines are none (fixed, or
    waived in `suppressions.json` with reasons matching standing waivers); `QueueWorkspace` and
    `HeapChildren` remove the repeated refusals and the repeated child scan. The tests keep 48 advisory
    findings (undocumented nested configurations, long test methods), the kinds the older suites carry.
    The sweep's recipe: `check.exe` built from the standards repository into `F:/build`, every check of
    every applicable phase run over the changed files with `--include-tests --advisory --json`, findings
    kept on lines changed since the program's base. Left of the follow-ons: cursor access in the folds and
    the folds' remaining records (each needs new Learning concepts at both ends).
  - **S14 built (2026-12-08): the folds' access dimension.** `FoldIteration`'s frame is a frame cursor;
    `OrderedFrameCursor` keeps the ordered forms as they were; `TreeFold.FoldByCursor` folds a tree with
    any C1 cursor through `UnmemoizedFold`, one pass per vertex over a hashed trie's children. Three
    mutations killed. Two findings about the code standards for the owner: the coverage check wants a
    companion `FooTests` class naming each member as an underscore segment of a test's name, and judges
    coverage only over the whole tree, which it refuses in this repository because five files defeat
    its C# parser: `SweepReduce.cs`, `ICursorChildren.cs`, two solutions' helpers, and
    `BinaryTreeFoldForms.cs`, which did not parse before S5 either. A file-scoped sweep therefore judges
    coverage only against the test files it is given. Left of the follow-ons: the folds' remaining records
    (each needs new Learning concepts at both ends) and a DAG-tier cursor form when a consumer appears.
  - **Allocation tests steadied (2026-12-08):** two upper-bound allocation tests failed once each in the
    parallel suite and passed alone (`SemiringRelaxationWorkspaceTests`, `ZipFoldAlgebraTests`): a
    recompilation the tiered JIT charges to the thread lands in the measured window. Every allocation
    measurement in the tests now reads the least of three batches or passes - noise only adds bytes - as
    `BoundedReduceTests` and `TarjanBoundedTests` already did; the suite then passed three runs in a row.
  - **S15 built (2026-12-08): the heap family's Learning record.** Concepts `PriorityQueue` (three
    variations) and `BinaryHeap` in the frontier-exploration family's study order; the record
    `PriorityQueue.ToBinaryHeap` with its eleven aspects on the binary heap's page; the family's prose and
    every generated page refreshed (`index`, `pages`, `study`). Left of the follow-ons: an ordered-set
    concept and its order-statistic record, and the folds' four records (graph to tree reduce, recursive
    to bounded, indexed to cursor, reference to value identity), each needing concepts at both ends.
  - **S16 built (2026-12-08): the ordered sets' Learning record.** Concept `OrderedSet` (two variations) in
    the boundary-maintenance study order; the record `OrderedSet.ToLowerBoundSearch` (a set that stops
    changing becomes a sorted array searched by bisection), its eleven aspects on the lower-bound page. The
    order-statistic augmentation is recorded as a contract refinement, not a specialization. Left of the
    follow-ons: the folds' four records (graph to tree reduce, recursive to bounded, indexed to cursor,
    reference to value identity), each needing concepts at both ends, and the closest-nodes experiment's
    missing tree-descent arm for the measurement round.
  - **S17 (2026-12-08): the four remaining records, as implementation records.** Graph to tree reduce,
    recursive to bounded, indexed to cursor, and reference to value identity vary realization, not the
    computation, so they are recorded in ARCHITECTURE.md's decision log with §21.10's fields and their
    evidence, not as Learning concepts. Every record S1 found missing is now written. What remains of
    Program S is what the owner deferred: measurement (item M, which admits the experiment arms the
    records name) and the hardware rung.
  - **Owner review of 2026-12-08 (of `42d8a985`) and what it authorizes.** The owner separates Program S's
    authorized work being complete from the frontier being developed: S stays a continuous method, not a
    closed refactoring, with the heap family as its reference (not a decomposition imposed on unrelated
    families). Authorized next: (R1) correct the mathematical versus implementation distinctions in the
    Learning narratives; (R2) record the qualifications of the allocation tests and of lint coverage; (R3)
    record the Nomos tooling issues for Nomos's own track; (R4) specify the next composite-contract
    experiment; (R5) inventory the meaningful missing intermediate strategies, not every combination.
    Rulings: measurement stays deferred; no unnecessary compatibility layers; valid C# is not rewritten to
    suit an incomplete parser (two such rewrites, made and verified for the earlier "fix the five files"
    request, were discarded uncommitted); the 28 Program S waivers are retained provisionally - neither
    made permanent nor widened to families. The milestone the owner names: a fully configurable
    implementation, several independently partially specialized ones and a completely dedicated one all
    satisfying one narrowly defined composite contract without consumer changes.
  - **R1 built (2026-12-08): concept kept apart from realization.** The binary heap is defined as a
    heap-ordered complete binary tree, its level-order array named the usual realization; `Heap` is
    described as the most specialized heap along shape, storage and maintenance with the order still open -
    in its page, its type comment and the decision log's rung table, which had listed it as rung 6 (no
    library heap is rung 6; a dedicated minimum binary heap would be the first). The ordered set is defined
    by its contract and the comparison lower bound, with balanced search trees one family of realizations
    beside skip lists and B-trees; its record's removed state is named as the search trees'. Both family
    narratives follow. Generated pages refreshed; the library and Learning suites pass.
  - **R2 and R3 built (2026-12-08): the qualifications and the Nomos issues.** ARCHITECTURE §21.5 gains two
    rules: what an allocation test establishes (the owner's five verifications; the "allocates nothing"
    tests read the least of three warmed batches, the best observed steady state, which catches a steady
    per-run regression but cannot prove allocation-free execution, an intermittent allocation being able
    to hide in the least batch; the tiered-JIT cause is plausible, not established), and that a lint
    verdict over unread code is incomplete, not clean (repository-wide coverage is not established; a
    scoped coverage run attributes only against the tests it is given; passing suites stand in for
    neither). The twelve allocation measurements' comments say the same, the tests themselves unchanged.
    The "Allocation tests steadied" entry above states the JIT cause as fact; this entry supersedes it.
    The Nomos issues (N1 to N8) are recorded in their own section below, with the five files, minimal
    reproductions checked against grammar v0.23.5 and v0.24.0, and the prototyped remedy.
  - **R4 specified (2026-12-08) and built (2026-12-08, under the strategy-surfaces directive's loop,
    which authorizes developing the heap frontier and names the dedicated binary min-heap): the
    binary-heap composite contract.** Built as specified, with one addition the lint pass asked for:
    `QueueWorkspace.RequirePosition`, the shared refusal behind every `ElementAt`. Verification and the
    mutations are in ARCHITECTURE.md's decision log; three waivers with reasons (`HeapTreeSelection`'s
    private nested order, N6; a deliberate `null!` and a test-name prefix in its tests). The dedicated
    storage row R5 marks as a candidate is the next heap arm. The milestone the owner named, in the heap family: one narrowly defined composite contract
    that a fully configurable implementation, independently partially specialized ones and a completely
    dedicated one all satisfy, with one consumer written once against it and unchanged across all of them.
    - The contract. `ICompleteTreeHeap<Element, TOrder, TTree> : IPriorityQueue<Element, TOrder>` (new, in
      `DataStructures/Capabilities/PriorityQueues/`), `TTree : struct, ICompleteTreeIndex`, adds one member,
      `Element ElementAt(int position)` for `0 <= position < Count`, read-only, and two laws: the elements
      at positions `0 .. Count - 1` are exactly the held multiset (completeness), and for every position
      `p > 0`, `TOrder.HasPriority(ElementAt(p), ElementAt(default(TTree).Parent(p)))` is false (heap order over the
      shape's arithmetic), so `ElementAt(0)` is what `TryPeek` reads. It is a structural guarantee, not an
      injected policy (§21.10): the queue promises its own topology. It fixes no tie-breaking and no exact
      array, so the four sifts stay substitutable. **The narrow boundary is the closed instance
      `ICompleteTreeHeap<Element, TOrder, BinaryHeapIndex>`** - priority queue, binary topology and heap order.
      No named `IBinaryHeap` alias is added: C# cannot make `ComposedHeap<…, TTree, …>` implement it only
      when `TTree` is binary, so the alias would force adapters onto the generic arms, the compatibility
      layer the owner ruled out; the closed constructed interface is the same boundary with none.
    - The arms, each declaring the contract on its own type, no adapter: `ComposedHeap` (all four axes
      open; binary when configured over `BinaryHeapIndex`), `DaryHeap` (maintenance eliminated),
      `BinaryHeap` (shape and maintenance eliminated), `Heap` (shape, maintenance and storage eliminated;
      order open), and a new dedicated minimum binary heap over `int`, `IntMinBinaryHeap` (in
      `DataStructures/Graphs/Dags/Trees/Heaps/`): its own `int[]`, the shifts and the swap sift written in,
      and `<` in place of an order witness - every axis eliminated - declaring
      `ICompleteTreeHeap<int, MinHeapOrder<int>, BinaryHeapIndex>`: the contract names the order the heap
      realizes without the heap calling it. The rows R5 finds meaningful join later as further arms.
    - The consumer. `HeapTreeSelection.Best<THeap, Element, TOrder>(THeap heap, int k)` (new, beside
      `HeapSelection` in `Products/Sequences/Selection/`), constrained to the binary instance: the k
      elements the heap would release first, in that order, without changing it, in O(k log k), by a
      best-first walk of the heap's tree from position 0 with an auxiliary queue of (element, position)
      pairs ordered by `TOrder` on the element. It needs exactly what the composite adds - a heap-ordered
      binary topology readable in place - and nothing an arm could not provide. A quaternary `DaryHeap`
      does not satisfy the binary instance, so the compiler, not a test, shows the boundary is narrow.
    - Territory: the new contract, heap and consumer files; `ComposedHeap.cs`, `DaryHeap.cs`,
      `BinaryHeap.cs`, `Heap.cs` (the declaration and `ElementAt` only); new
      `DSAExperimentation.Tests/Relations/Graphs/Acyclic/Forests/Trees/Complete/Heaps/CompleteTreeHeapContractTests.cs`,
      `DSAExperimentation.Tests/Relations/Graphs/Acyclic/Forests/Trees/Complete/Heaps/IntMinBinaryHeapTests.cs`,
      `DSAExperimentation.Tests/Products/Sequences/Selection/HeapTreeSelectionTests.cs`; the dedicated heap
      added to `PriorityQueueCapabilityTests`' configurations; the heap rung table and configuration
      statuses in ARCHITECTURE.md's decision log; a specialization record from `Heap` to the dedicated heap
      (order eliminated) in the decision log, not as a Learning concept, since it varies realization; this
      item.
    - Done when: the contract suite holds every arm - `ComposedHeap` under each of its four sifts over two
      storages, `DaryHeap`, `BinaryHeap` over fixed and segmented storage, `Heap`, `IntMinBinaryHeap` - to
      both laws after every operation of seeded random push and pop scripts, and to `ElementAt(0)` matching
      `TryPeek`; `HeapTreeSelection` over every arm returns what sorting a copy of the model returns for
      every k from 0 to past `Count`, and leaves `ElementAt` at every position unchanged; the consumer's
      source is one method body with no arm-specific branch; the dedicated heap passes the existing
      `IPriorityQueue` suite and releases exactly what `Heap<int, MinHeapOrder<int>>` releases under random
      scripts; the build is clean and the seven suites pass; lint clean on changed lines or waived with
      reasons.
    - Must not: wrap or adapt any arm to fit; change `IPriorityQueue`, any heap's existing members or any
      existing consumer of the heaps; fix tie-breaking or a particular array in the contract; let
      `ElementAt` mutate or expose storage; add parameters to make a heap configurable; admit d-ary arms to
      this experiment; measure anything (item M admits the arms to the measurement round); touch the
      LeetCode tier.
    - Proof: mutations each killed, then restored byte-identically - the dedicated heap's sift comparing
      with `>` at one site; its `ElementAt` off by one; its pop leaving the last slot counted; the
      consumer's second child at `2p + 3`; the consumer pushing a child before popping its parent's entry;
      `BinaryHeap.ElementAt` reading through a stale count. A mutation that only reorders equal elements
      must survive the contract suite, showing it fixes no ties.
    - Follow-on in the binary-tree family: §21.10's right-to-left binary tree, a composite of
      `IBinaryChildSlotsSource` and an enumeration-order guarantee the structure promises, against
      `IChildOrder` as an injected policy - built 2026-12-08 (R5's last entry below).
  - **R5 (2026-12-08): the meaningful missing intermediate strategies, family by family.** Each candidate
    names the question it answers; exclusions name their reason (§21.10's configuration statuses). Nothing
    here is built; each candidate needs a specification and the owner's go-ahead, and none waits on
    measurement to be specified.
    - *Heaps*, the owner's table of eight rows:

      | Row | Status | Reason |
      | --- | --- | --- |
      | Fully composed | implemented | `ComposedHeap` |
      | Dedicated maintenance | implemented | `DaryHeap` |
      | Dedicated shape, maintenance open | excluded | the shape lives inside each sift: eliminating it with the maintenance still a witness means a second, binary-only maintenance surface for every sift - a parameter for configurability. `DaryHeap` bound to binary against `BinaryHeap` already isolates the shape once the sift is dedicated |
      | Dedicated storage, others open | excluded until item M (revised 2026-12-08) | first listed as a candidate (a contiguous-buffer refinement of `IIndexedBuffer` exposing a span, the sifts running over it). On designing it: every sift is written against `IIndexedBuffer`, so eliminating the storage with the maintenance left open needs a span-based maintenance surface - a second copy of each of the four sifts, the same coupling that excludes the shape row. It is justified only if measurement shows the storage witness defeats bounds-check elimination; `Heap` against `BinaryHeap` over a fixed buffer already isolates the storage once shape and sift are dedicated |
      | Dedicated ordering, others open | excluded | eliminating the order fixes the element type, so it cannot leave the composition's other axes open; `Heap<int, MinHeapOrder<int>>` against `IntMinBinaryHeap` isolates the order with every other axis equal |
      | `BinaryHeap` | implemented | |
      | `Heap` | implemented | rung 5, order open |
      | Dedicated minimum binary heap | specified (R4) | rung 6, the family's first; also the order-isolating pair above |

    - *Folds.* Candidate: a dedicated rung between `BinaryCutFold` and a tree fold over segment-tree
      witnesses (S1's missing rung 6), answering what the general fold costs on the range family's own
      shape. Waiting for a consumer: a DAG-tier cursor form (S14). Excluded here: a hand-memoized DAG arm
      (rung 7, LeetCode tier, deferred).
    - *Range aggregation.* Candidate, the most informative - **built 2026-12-08 as `BottomUpSegmentTree`
      (rung 5; ARCHITECTURE.md's decision log has the verification and mutations)**: an iterative bottom-up
      monoid segment tree (algebra open, point update, no range action). `SegmentTree` against `SumSegmentTree` changes the
      evaluation and the algebra at once; this arm separates them, answering the owner's question whether
      one dimension's specialization gives most of the benefit. Candidate: a range-add point-query form
      and an update contract across assignment and accumulation (S3's left list).
    - *Ordered sets and search trees.* Candidate: a realization that is not a tree (a skip list) under
      `IOrderedSet`'s suite, testing that the contract is realization-independent as R1's page now says -
      **built 2026-12-08 as `SkipList` (ARCHITECTURE.md's decision log)**.
      Candidate, larger: balance and augmentation as policies of one balanced-tree composition, against the
      dedicated trees (S4). Waiting for item M: the static order witness beyond `AvlTree` (S12).
    - *Associative storage.* Prerequisite: a map contract shared by `HashMap` and the property contracts
      (S1) - **built 2026-12-08: `HashMap.Clear` and the `HashMapVertexMap` witness under `IVertexMap`
      (ARCHITECTURE.md's decision log)**. Then candidates: open addressing beside chaining, and equality as a static witness beside the
      runtime comparer, each a realization behind the contract. **Open addressing built 2026-12-08
      (`ProbingVertexMap` over `ProbingTable`); the static equality witness already existed as
      `IVertexIdentity`, which the probing map and `HashVertexMap<…, TIdentity>` share, so it needed no
      new arm.**
    - *State-space search.* Candidates: symmetry reduction as the transposition table's identity;
      `Backtrack` and `BranchAndBound` with static witnesses in place of their delegates (today composed at
      run time, by delegate) - **built 2026-12-08: `IBacktrackingRules` and `IBranchAndBoundRules`, the
      engines generic over them, the delegate steps one configuration (ARCHITECTURE.md's decision log)**.
      Symmetry reduction, scoped the same day, is not an identity witness alone: `TableEntry` carries the
      best move and moves are numbered per position, so a symmetric table needs a game-specific witness
      mapping positions to a canonical one and moves through the same symmetry; it needs a specification
      naming the first game (an m,n,k board's dihedral group is the natural one) - **specified and built
      2026-12-10 as R7, below**; **a bounded table's
      replacement policy built 2026-12-08 (`BoundedTranspositionTable`, `ITableReplacement`,
      `AlwaysReplace`, `DeeperReplaces`; ARCHITECTURE.md's decision log)**. Algorithm X's column choice and storage
      wait for a consumer beyond exact cover.
    - *Strategy discovery and experiment generation* stay phase 5's.
  - **Study Lab's realization views (owner, 2026-12-08, eventually):** S17's implementation records, and the
    rung tables of the decision log, belong in the index's export beside the Learning records, so Study
    Lab can show an implementation-realization view even where no new concept is warranted. Recorded with
    the export objective (L12 recorded objectives); not built.
  - **Knowledge architecture (owner, 2026-12-08).** The owner's guidance on knowledge as data versus
    executable semantics, scoped by the owner to this repository and with no migration of concept identity:
    ARCHITECTURE §21.11 maps its four levels onto the concept pages, the concept index, the contracts and
    suites, and the library, and states what the repository does not own. Its one concrete gap here was
    the missing connection from a concept to the contract that states it: §21.4 gains a thirteenth kind,
    states, curated for the nine concepts whose statement is one interface (`ContractStatements`), and
    every such concept page gains a Contract section listing, from the code, the types implementing the
    contract and the contracts refining it. The verification link (which suite verifies which
    implementation) is not yet in the index: deriving it needs the suites' configurations read from the
    test assembly, which the learning project does not reference, and a curated list would be the parallel
    catalog the strategy-surfaces directive rules out.
  - **R5's remaining candidates, disposed of (2026-12-08, the directive's loop re-run).** After the bounded
    transposition table, what R5 left needs a decision rather than more building:
    - *An update contract across assignment and accumulation* - declined. Assignment and accumulation are
      different semantics (a range sum after an assignment and after an addition differ), and the directive
      holds that variations which change semantics are not held to one contract; the boundary they share,
      the range query, is `IRangeQuery`, which both refinements already declare.
    - *A range-add point-query form* - deferred to a consumer: `RangeFenwickTree` and `SegmentTree` with its
      range action already answer it as a range update and a one-element query, so a contract of its own
      waits for an algorithm written against exactly that capability.
    - *A dedicated rung between `BinaryCutFold` and a tree fold over segment-tree witnesses* - deferred to a
      consumer; nothing folds a segment tree through the general fold today, so the comparison has no arm.
    - *Symmetry reduction* - needs a specification naming the first game and its symmetry group (scoped
      under R5's state-space entry: positions and moves both map through the symmetry). **Specified and built
      2026-12-10 as R7, below.**
    - *Balance and augmentation as policies of one balanced-tree composition* - needs a design
      specification: the five trees fuse balance, augmentation and node layout differently, and the policy
      boundaries are the decision, not the implementation. **Specified and built 2026-12-10 as R6, below.**
    - *The directive's right-to-left binary tree* - first disposed of as realized by composition, with no
      named composite until something consumed one. **Reversed at the owner's correction (2026-12-08):**
      named interfaces are how implementations of one meaning are compared, so the composite is the
      strategy surface and needs no further consumer to justify it. Built: `IRightToLeftBinaryTree`
      (over `IBinaryTree` and `IRightToLeftTree`), its three arms - a positional graph with topology,
      arity and order open, a bounded tree with arity and order open, and the dedicated tree - with the
      two general arms' configurations as their adapters, `RightToLeftBinaryTreeViews` as the one
      consumer, and one contract suite run by all three (ARCHITECTURE.md's decision log, which replaces
      the earlier entry). Measurement deferred.
  - **An older strategy-surface conversation, checked against the repository (owner, 2026-12-08).** The
    owner passed on an earlier conversation's ideas in case some were never built. Most were: the eight
    rungs and the open, bound and eliminated dimensions (§21.10); specialization records with their kinds
    and the four ways a property is realized (§21.4); the height example as the fold tiers, `CheckedFold`
    to `DagFold` to `TreeFold` to `BinarySlotFold`, each with a StrategySwaps benchmark; §13.7's tier
    matrix over one form's witnesses. Built now, under the right-to-left binary tree (ARCHITECTURE.md's
    decision log): the DAG-derived arm (`PositionalDag`, `PositionalDagSuccessors`,
    `PositionalDagAsRightToLeftBinaryTree`, `TreeShapeCheck.RootOfAcyclic`), so the four derivation paths
    the conversation names - graph, DAG, tree, dedicated - each have an arm; `BinaryTreeDerivationMatrixTests`,
    the representation-by-algorithm matrix over those genuinely different representations; three benchmark
    classes separating construction from the two readings, against a problem-minimal baseline; a record per
    derivation path; and §21.10's rule that an implementation satisfies its contract, not the abstractions
    the contract was generalized through. Not built, with reasons: a separate experiments project (the
    experiment declarations and their discovery are phase 5's, and §21.10 runs surface work through the
    library meanwhile); the interview derivation procedure (the LeetCode tier is deferred, and each concept
    page's Derivation section already carries the reasoning); a trusted-input variant of each arm as a
    parameter (the problem-minimal baseline already measures trusted input, and a parameter only for
    configurability is ruled out); random and sparse tree shapes for the workloads (balanced and skewed
    bound depth; a third shape waits for a question it answers); and the complete tree's height without a
    traversal, `floor(log2 n) + 1`, which no consumer needs yet.
  - **Every data structure under the same treatment (owner, 2026-12-08).** The owner's direction after the
    right-to-left binary tree: a named contract should have many implementations - one built from the most
    general structure with the needed policies injected, others general up to the DAG, the tree or the
    family's own shape, and a hard-coded one - all held to one contract suite, read by one consumer, and
    compared by benchmarks. The right-to-left binary tree now has six (graph, DAG, tree, binary over the arena
    form, binary over linked nodes, dedicated), and its parents `IBinaryTree` and `IRightToLeftTree` have
    implementations of their own. An inventory of every public interface under `DataStructures/` and its
    implementers ranks the families still short of that, contract by contract:
    - *Disjoint sets* - **built 2026-12-08** (ARCHITECTURE.md's decision log): `IDisjointSets` with the
      reachability partition (graph-general), `UnionFindForest` under injected linking and compression
      (composed), `QuickFind` (dedicated, the other trade-off) and `DisjointSet` (hard-coded); the consumer
      `PartitionReadings`, the contract suite over seven configurations, the policies' height bounds as
      tests, and a benchmark class not yet run.
    - *Order statistics* - **built 2026-12-08** (ARCHITECTURE.md's decision log): `SortedArraySet`
      (contiguous) and `FenwickOrderStatisticSet` (value-domain specialized) beside the treap, one contract
      suite, the consumer `OrderStatisticReadings`, a benchmark class not yet run. Open: the
      balance-and-augmentation composition, still needing its design specification.
    - *Queues, stacks and deques* - **built 2026-12-08** (ARCHITECTURE.md's decision log): `DequeAsQueue`
      and `DequeAsStack` (general), `StackPairQueue` (composed from any two stacks), one contract suite per
      interface replacing six per-implementation capability files, the topological sort's frontiers as the
      consumer, and two benchmark classes not yet run; `BoundedDequeAsBoundedQueue` gives `IBoundedQueue` its
      general arm under a bounded-queue suite. `IBoundedDeque` keeps one implementation: it is the general
      structure of its family, as `IDeque` is of its own.
    - *Prefix sets and maps* - **built 2026-12-08** (ARCHITECTURE.md's decision log): the contracts moved to
      `Capabilities/Prefixes/`; `EdgeMapTrie` (graph-general storage), `SortedPrefixMap` (no tree),
      `PrefixClosureMap` (problem-minimal) beside the trie's three stores; `PrefixMapAsPrefixSet` for every
      map; the consumer `PrefixReadings`; a benchmark class not yet run.
    - *Graph capabilities* - `IWeightedSuccessors` **built 2026-12-08** (ARCHITECTURE.md's decision log): the
      weighted adjacency array (three private test copies made one) and the compressed weighted graph, with
      Kruskal's partition made a strategy so the disjoint-sets arms are measured inside it. `IPredecessors`
      **built 2026-12-08** once `BidirectionalDistance` read it: the compressed reverse runs, a symmetric relation's
      own successors and a scan beside `ReversedSuccessors`.
    - Already spanning the frontier, or policies rather than structures: priority queues (R4), range
      queries, substring indexes, vertex maps and sets, caches (`PolicyCache` to `LruCache`), and the policy
      interfaces (`IHeapOrder`, `IArity`, `IChildOrder`, `IAlphabet`), which are strategies a structure
      takes, not structures to be derived.
    - *Maps and sets* - found after the first inventory, which listed only interfaces: `HashMap` and `Set` stated
      no contract. **Built 2026-12-08**: `Set` states `IPropertySet`, `HashMap` reaches `IPropertyMap` through its adapter; `SortedArrayMap` and
      `AssociationList` join the hash, open-addressing and direct-addressing maps under one contract suite; the
      consumer `MapReadings`; a benchmark class not yet run.
    - *Structures with no contract at all* - a second inventory, of public classes and structs that name no
      interface (58, most of them views, enumerators, nodes, or graph representations reached through their
      witnesses), finds seven more families with no shared contract and real alternatives, ranked: substring
      equality (**built 2026-12-08** as the longest common prefix it follows from, `ICommonPrefixQueries`, with the
      suffix array's range minimum injected) (`RollingHash`, probabilistic, against `LongestCommonPrefixQueries`, exact, and a naive
      comparison); two-dimensional range sums (**built 2026-12-08** as `IRectangleQuery` and
      `IPointAddRectangleQuery`: `MatrixPrefixSums` and a 2-D Fenwick tree, dedicated, the rows composed both fixed
      and through an injected row type, and a scan); keyed disjoint sets (**built 2026-12-08** as `IKeyedDisjointSets`: `KeyedDisjointSet`, the indexed partition
      over any map and any disjoint sets, a dictionary-of-parents forest and member lists); interval overlap
      (**built 2026-12-08** as `IIntervalOverlaps`: `IntervalSet` and the interval search tree, coverage counts in
      any range-add structure, and a scanned list); multi-pattern matching (**built 2026-12-08** as
      `IMultiPatternMatcher`: the automaton, one search per pattern under any of three searches, length buckets
      under a rolling hash, and the naive comparison); the sliding-window extremum (**built 2026-12-08** as `IWindowAggregate`: the monotonic
      deque, two stacks under any monoid, a heap with lazy deletion and a scan; a sparse table answers fixed
      sequences, not windows that slide over a stream, so it is no arm); and spatial range queries (**built 2026-12-08** as `IPointRectangleCounts`: a k-d tree, grid
      buckets, counts in any point-add rectangle query and a list - all new, since the quad tree the inventory
      named builds LC 427's grid and indexes no points).
    - *Range additions* - found while building interval overlap, whose coverage arm needed a range-update
      contract to be general over: `RangeFenwickTree` and the lazy segment tree answered it with no boundary.
      **Built 2026-12-08** as `IRangeAddRangeQuery`, with the difference trees over any point-add structure, a
      dedicated sum range tree and a plain array.
    Disjoint sets first; each family lands as its own verified step.
    - *Contracts with too few arms* - a third inventory (2026-12-08), of every interface under `DataStructures/`
      counted by its implementing types, an implementer of a derived interface counting toward each interface it
      extends. Most with fewer than three are strategies a structure takes - algebras, orders, hooks, layouts,
      identities, capacities, state spaces - not structures to derive. The data-structure contracts short of arms,
      ranked by how far a new arm reaches:
      1. `IPointAddRangeQuery` (the Fenwick tree and the dedicated sum tree) - **built 2026-12-08**: any
         point-assign tree made to accumulate, square-root blocks and a plain array: the rectangle family's general rows,
         the range-add family's difference trees and, through them, the interval family's coverage all inject it,
         so each arm added here multiplies across three families. Candidates: the segment tree configured for
         point additions, square-root blocks, and a plain array.
      2. `IIndexedPriorityQueue` (the indexed heap and the keyed indexed heap) - **built 2026-12-08**: the tree heap
         over any shape and the scanned queue. Dijkstra and Prim consume it; an
         array scanned for the minimum, O(V) a pop and O(1) a decrease, is the dense-graph arm, and an indexed d-ary
         heap with its arity injected the general one.
      3. `IMaxXorSet` and `IXorMultiset` (two bit tries each) - **built 2026-12-08**, each with a sorted array and a
         scan; before, there was no scan and no sorted array to measure the tries
         against.
      4. `ILocatingSubstringIndex` (the suffix array and the suffix tree) - **built 2026-12-08** as
         `HashedTextIndex`, the text's rolling hashes answering every substring-index contract; before, there was no
         direct reading of the text.
      `IBoundedDeque` keeps one implementation as the general structure of its family, `IPredecessors` waits for a
      consumer, and `IDeque` and `IMutableRandomAccessSequence` were measured with the queue family; `IDeque`
      gained a two-stack, a block and a shifting arm on 2026-12-08, each a queue and a stack through the restrictions.
  - **R6 specified and built (2026-12-10): the balanced-tree composition, balance and augmentation as policies.** The general
    end ARCHITECTURE §21.15 finds missing for ordered sets and order statistics, which R5 left waiting for its policy
    boundaries. It falls under the owner's direction of 2026-12-08 above (every data structure under the same
    treatment: one implementation built from the most general structure with the needed policies injected, beside
    the dedicated ones, under one contract suite); the order-statistic entry in ARCHITECTURE.md's decision log names
    it as what would make the treap one configuration of a general augmented tree.
    - *What the five trees fuse.* Each writes search, insertion and deletion by hand around three choices: the balance
      state a node keeps and how a change below it is repaired (none; a height and AVL's single or double rotation; a
      random priority and the heap-order rotation, with deletion by merging the children; a color and the
      left-leaning fix-ups); the summary a node keeps of its subtree (none; a size in `OrderStatisticTreap`; a largest
      end in `IntervalSearchTree`); and the node class that holds both. `OrderStatisticTreap` repeats `Treap` line for
      line but for the size. `BinaryTreeRotations` is the only part already shared.
    - *The boundaries decided.*
      - Balance is a struct policy instance, `ISearchTreeBalance`, owning three things: the balance word of a fresh
        leaf (an `int`; the treap's instance holds its `Random`); the repair of a subtree one of whose children has
        just changed, returning the subtree's root; and the removal of a found node, returning the subtree that
        replaces it (AVL splices the successor and repairs the path; the treap merges the children by priority).
        Removal belongs to the policy because the strategies preserve different things: splicing a successor into a
        treap node's place keeps heap order, but pairs that value with a priority known to be smaller than its own,
        which the treap's expected-depth argument does not cover.
      - The rotation belongs to the engine, never the policy. A repair asks the engine's rotator, a struct witness
        passed into it, to rotate; the rotator rewires through `BinaryTreeRotations` and refreshes both nodes' balance
        words and summaries, the demoted node first. P2.43's discipline - every node a rotation rewires is refreshed
        at once - then lives in one place instead of being restated by each tree.
      - Augmentation is a static witness, `ISubtreeAugmentation<TValue, TSummary> : IMonoid<TSummary>`, adding
        `static abstract TSummary Lift(TValue value)`: a node's summary is `Combine(Combine(left, Lift(value)), right)`,
        with `Identity` for an absent child. It must be a monoid because a rotation regroups the in-order sequence
        without reordering it, so an associative summary survives it; commutativity is not needed.
        `ICountingAugmentation<TValue, TSummary>` refines it with `static abstract int CountOf(TSummary summary)`, the
        one reading rank and selection need, so a size can be one part of a richer summary.
      - The node layout is one reference class, `SearchTreeNode<TValue, TSummary>`: the value, two links, one `int`
        balance word and the summary. Every policy in scope keeps its state in that word. Layout as a dimension
        (pooled or index-linked nodes) is not opened here.
      - The order is S12's: `TComparer : struct, IComparer<TValue>`, `NaturalOrderComparer` or `RuntimeComparer`.
    - *The arms.* `ComposedSearchTree<TValue, TComparer, TBalance, TAugment, TSummary>` states `IRemovableOrderedSet`
      over any augmentation. `ComposedOrderStatisticTree` takes the same type arguments with `TAugment` counting,
      states `IOrderStatisticSet`, and adds `Select` and `RankOf` as descents reading `CountOf` over a
      `ComposedSearchTree` it holds: one engine and two entry points, neither re-implementing search, insertion or
      deletion. Policies: `NoBalance` (no repair: the unbalanced tree), `HeightBalance` (AVL) and `PriorityBalance`
      (the treap, over a caller's `Random`, one draw per value actually added, as `Treap` draws). Augmentations:
      `NoAugmentation` (an empty summary) and `SubtreeSize`. The suites run each balance with each augmentation under
      the removable contract, and `PriorityBalance` and `HeightBalance` with `SubtreeSize` under the order-statistic
      contract. The second is a combination no dedicated tree has: rank and selection with a guaranteed bound, not an
      expected one.
    - *Statuses (§21.10).* Excluded, with reasons: a red-black policy (the left-leaning tree repairs insertion bottom-up,
      but its deletion works top-down, outside a repair-on-the-way-up boundary, and the dedicated tree stays
      insert-only); a weight-balanced policy (its balance reads the size summary, which couples the two dimensions, and
      nothing asks for it); the interval tree (duplicate starts and a payload per interval make it no ordered set, and
      `IIntervalOverlaps` already holds it). Possible, not built: a product summary such as a size with a sum (no
      consumer). Measurement deferred.
    - Territory: the new types in `Relations/Graphs/Acyclic/Forests/Trees/Binary/Search/` (the two trees, the node,
      the rotator, the balance contract and its three policies, the two augmentation contracts and their two
      witnesses); new `DSAExperimentation.Tests/Relations/Graphs/Acyclic/Forests/Trees/Binary/Search/ComposedSearchTreeTests.cs`;
      the configurations added to `OrderedSetContractTests`' and `OrderStatisticSetContracts`' lists; the arms added to
      `OrderedSetImplementationBenchmarks` and `OrderStatisticImplementationBenchmarks` with their harness tests,
      verified and not run; the generated `relationships.tsv`; §13's row for `Binary/Search/`, the family's rung table
      and records in ARCHITECTURE.md's decision log, and §21.15's sentence naming this as the missing general end; this
      item.
    - Done when: every configuration passes its contract suite unchanged. After every step of seeded insert and delete
      scripts, an internal invariant walk finds the in-order sequence strictly increasing, every summary equal to its
      recomputation from its children, and the policy's own invariant: exact heights and balance within one for AVL,
      heap order on priorities for the treap. The AVL configuration's height equals `AvlTree.Height` after every step
      of the same script. A counting `Random` (its `Next` is virtual) shows the treap configurations draw one priority
      per value actually added. Sorted insertion of 4,096 values leaves the AVL configuration within the bound
      `AvlTree`'s tests use. The build is clean, the suites pass, and lint is clean on changed lines or waived with
      reasons.
    - Must not: change the five dedicated trees, their tests or the three ordered-set contracts; retire a dedicated
      tree or forward one to the composition (retiring is the owner's); put an interface call, a delegate or virtual
      dispatch in the engine (every policy is a struct type argument); let a policy perform a rotation itself; add a
      policy or summary the statuses exclude; measure anything; touch the LeetCode tier.
    - Proof: each mutation killed, then restored byte-identically - AVL's double rotation taken on the outer
      grandchild; the treap's repair comparing priorities with `>`; the rotator refreshing the promoted node before the
      demoted one; `SubtreeSize.Lift` returning 0; `RankOf` counting an equal member as below; the treap's merge
      putting the larger priority on top. One mutation must survive the contract suites and fall only to the height
      bound: every repair returning its node unchanged. Balance buys depth, not correctness, as the skip list's lanes
      do.
    - *Built (2026-12-10)* as specified; ARCHITECTURE.md's decision log ("the balanced-tree composition") has the
      verification, the mutations, the rung table and the records, §13 a row for `Search/Composed/`, and §21.15 the
      general end it adds. Where the build differs from the text above:
      - The test file is several. `ComposedSearchTreeTests` (two partial files) and `ComposedOrderStatisticTreeTests`
        hold the structural facts, and each policy, the rotator, the splice and both augmentations have their own
        tests, named for the member under test as §18 asks. That is 66 cases with the contract configurations.
      - The surviving mutation, `HeightBalance` never repairing, passes every contract suite. It falls to the three
        structural facts that read shape - the balance walk, the height match with `AvlTree`, the sorted-input bound -
        and to two of the policy's own repair tests, not to the height bound alone.
      - `Select` refuses (`InvalidOperationException`) when an augmentation's counts break `ICountingAugmentation`'s
        law and send the descent past a leaf. The text did not specify this case.
      - The order-statistic benchmark's composed treap runs over the treap's comparer object, so it differs from the
        baseline only in the composition. The composed AVL arm uses the struct comparer.
      - Lint is clean on changed lines with 14 waivers, each with its reason, listed in the decision log.
  - **R7 specified and built (2026-12-10): symmetry reduction as the transposition table's identity.** S6 left symmetry
    reduction open, and R5 scoped why it is more than an identity witness: `TableEntry` carries the best move, and moves
    are numbered per position, so a table shared by symmetric positions must map positions to a canonical one and the
    remembered move through the same symmetry. R5 named the first game: an m,n,k board under its dihedral group. It is
    specified so it can be built under the strategy-surfaces directive, as R4 and R6 were: a surface of an existing
    family (the transposition table, S6), no new semantics for any game.
    - *What the code fixes.* `BitboardGame` numbers move m as the m-th open choice, lowest bit first, so the image of a
      move under a symmetry is a different ordinal in the image position: the choice's cell maps to a cell, whose rank
      among the image's open choices is the image move. Mapping a move therefore needs the position it is played in.
      `DepthLimitedSearch` uses a remembered move only to order moves, so a wrong move map slows a search without
      changing a value: no value test can see it, and the law below must.
    - *The boundary.* `IPositionSymmetry<TState>`, a static witness in `Transitions/Games/` beside
      `ITranspositionTable`: `Order` (the group's size, symmetry 0 the identity), `Apply(state, symmetry)`,
      `Inverse(symmetry)`, `MapMove(state, move, symmetry)` (the move of `Apply(state, symmetry)` that is the image of
      `move` in `state`), and `Canonical(state, out symmetry)` (one representative of the state's orbit, and a symmetry
      taking the state to it). Laws: a group action (`Apply(s, 0) == s`; `Apply(Apply(s, g), Inverse(g)) == s`);
      canonical invariance (`Canonical(Apply(s, g))` is `Canonical(s)` for every g) and attainment
      (`Apply(s, symmetry) == Canonical(s, out symmetry)`); and move equivariance against the game,
      `game.Next(Apply(s, g), MapMove(s, m, g)) == Apply(game.Next(s, m), g)`. That last law, with the game's own
      invariance (`MoveCount`, terminal status and static evaluation unchanged by every g), is a property of a game and
      a group together, so the suite checks it per configured game, not per witness.
    - *The arm.* `SymmetricTranspositionTable<TState, TScore, TTable, TSymmetry> : ITranspositionTable`, over any table:
      `TryRecall` canonicalizes, recalls, and maps the remembered move back with the inverse symmetry; `Remember` maps
      the move into the canonical frame and stores under the canonical state. Depth, value and bound pass unchanged,
      which the game's invariance licenses. `-1`, no move, maps to itself.
    - *Witnesses.* In `Domain/Games/PositionalGames/InARow/`, each over an `IMnkShape`: `BoardSymmetries<TShape>`, the
      free-placement board's - the dihedral group of the square (eight) when columns equal rows, of the rectangle (four)
      otherwise - as per-shape cell permutation tables; and `GravityMirror<TShape>` (two), since gravity survives only
      the reflection across the vertical axis, (r, c) to (r, Columns - 1 - c). Every board numbers its cells row by row
      from the top left (`MnkGame`, `Gravity`), so one cell table serves both placements, and under gravity the choices
      are the top row's cells, which the mirror maps to top-row cells. A position maps both masks through the table
      and keeps `IsLost`.
    - *Statuses.* Possible, not specified: Reversi under the square's group, Gomoku past 64 cells (`InARowGame`), Go.
      Excluded for now: Hex, whose board symmetry exchanges the players' colours, outside a symmetry that fixes the
      mover. Measurement deferred (the table's size and the search's time are item M's).
    - Territory: the contract and the table in `Transitions/Games/`; the two witnesses in
      `Domain/Games/PositionalGames/InARow/`; new tests in `DSAExperimentation.Tests/Transitions/Games/`
      beside `GameTreeSearchTests` (the contract suite over the witnesses on seeded reachable positions, the per-game
      laws, the search's values); ARCHITECTURE.md's decision log and §13's rows; this item. No change to `TableEntry`,
      `ITranspositionTable`, `DepthLimitedSearch`, `GameTreeSearch` or any game.
    - Done when: the witnesses satisfy every law over seeded reachable positions of tic-tac-toe, a 4,4,4 board, a
      rectangular board and a small gravity board; `GameTreeSearch.Value` with the symmetric table equals the value with
      the plain table and with none on each (tic-tac-toe a draw); after a solve, a counting table the test supplies beneath
      the symmetric one holds no two entries that are images of each other, and fewer entries than the same counting
      table used plainly; the build is clean, the suites pass, lint is clean on changed lines or waived with reasons.
    - Must not: change the shared search or the table entry; assume a game's invariance without its test; give the
      table a symmetry the game does not have (gravity's vertical flip, a rectangle's quarter turn); measure.
    - Proof: each mutation killed, then restored byte-identically - `Apply` transposing a rectangle; `Inverse` returning
      its argument (killed on the square, whose quarter turns are not involutions; it survives the rectangle and the
      mirror, whose every element is one, which the record states); `Canonical` returning the state unchanged (killed by
      invariance, invisible to every value test); `MapMove` returning the move unchanged (killed by equivariance,
      invisible to every value test). The two invisible mutations are the reason the laws are tested apart from values.
    - *Built (2026-12-10)* as specified; ARCHITECTURE.md's decision log ("symmetry reduction as the transposition
      table's identity") has the verification and mutations, and §13 the new types. Where the build differs from the
      text above:
      - `IPositionSymmetry` sits in `Domain/Mathematics/GameTheory/`, beside `IAlternatingGame`, not in the search: its
        laws are partly the game's, and placing it in the search would have had `Domain/Games` read the search tier.
      - `Canonicalize` returns the canonical position with its symmetry as a pair, not through an out parameter.
      - A position fixed by some symmetries reaches its canonical position by more than one. The recalled move is
        then the remembered move's image under one of the symmetries taking the remembered position to the asking
        one, which is equally good; the table test states the law in that form.
      - The counts fall only from a symmetric start. From random openings, which have no symmetry, the symmetric table
        stores what a plain one does, so the 5 by 4 board's "fewer" check runs from a mirrored opening, and random
        openings check the values alone.
      - The tests are three classes: `PositionSymmetryLawTests` (five laws over five boards),
        `SymmetricTranspositionTableTests` and `SymmetricTableSearchTests`. That is 33 cases. Lint is clean with five
        waivers, each with its reason.
  - **R8 specified and built (2026-12-10): the general ends ARCHITECTURE §21.15 still lists as missing, family by family.** The
    frontier audit, as R6 left it, names five families with no general end: deques, the cursor sequence, substring
    indexes, property maps and rate limiting. The strategy-surfaces directive asks for a general implementation only
    where it is a meaningful alternative, never a parameter added for configurability, so each family is decided here,
    with its reason.
    - *Rate limiting - it already has one; the record is corrected.* `SlidingWindowLogLimiter<TLog>` keeps its admission
      moments in any `IBoundedQueue`, so the sliding-window policy's general end exists - the log over any bounded
      queue - with the two rings as its dedicated arms. The token-bucket policy has two representations of one law, the
      bucket and GCRA, not a composition of parts, so it has no general end to build. §21.15's list drops rate limiting.
    - *Deques - to build.* `TwoStackDeque<Element>` keeps its halves in two `List`s, while `StackPairQueue` composes the
      queue from any two `IStack`s. The deque over any stacks is the same composition one contract up, and the two-list
      deque becomes its eliminating rung. The split that refills an empty side needs only stack operations: pop the
      other side onto a spare stack, push the older half across, push the rest back - each element moving O(1) times
      amortized. Arm: `StackTripleDeque<Element, TStack>` (two halves and a spare, all injected), held to the `IDeque`
      contract suite (`DequeContracts`) and to the queue and stack suites through `DequeAsQueue` and `DequeAsStack`, in
      configurations over `Stack`, `LinkedStack` and a deque restricted to a stack; `DequeImplementationBenchmarks`
      gains it beside the two-list deque, harness-verified, not run.
    - *The cursor sequence - possible, not built.* `GetBeforeCursor` reads by index, so its halves need random access,
      not only a stack's end. A general form over any growable random-access sequence would offer `DynamicArray`
      against a segmented buffer, an alternative in storage alone, which item M would have to show matters before an
      arm is worth adding.
    - *Substring indexes - none meaningful.* The suffix array, the suffix tree and the hashed text are different
      algorithms over one text, not compositions of parts. The one composition that exists, the common-prefix queries
      over an injected range minimum, belongs to `ICommonPrefixQueries`, which already has it.
    - *Property maps - none beyond what exists.* The hashed, probing and dense maps already share the static identity
      witness `IVertexIdentity`. Their storages are each the map's own algorithm (chaining, open addressing, a direct
      array), so a storage parameter would add configurability without a new alternative.
    - Territory: `Products/Sequences/Deques/StackTripleDeque.cs`; its configurations in the deque, queue and stack
      contract suites; its arm in `DequeImplementationBenchmarks` and that class's harness; §21.15's sentence, §13's
      row for `Sequences/Deques/` and §17.10's decision log; this item.
    - Done when: the deque passes the three suites over each stack configuration; over a seeded script of pushes and
      pops at both ends, an instrumented stack shows each element moved a bounded number of times in total; the build
      is clean, the suites pass, lint is clean on changed lines or waived with reasons.
    - Must not: change `TwoStackDeque`, `StackPairQueue` or the contracts; add a cursor-sequence, substring-index or
      property-map arm; measure.
    - Proof: mutations killed and restored byte-identically - the split moving the newer half; the split leaving the
      spare's elements unrestored; a pop at an empty end taking the other end's element.
    - *Built (2026-12-10)* as specified; ARCHITECTURE.md's decision log ("the remaining general ends") has the
      verification and mutations, §21.15 the five decisions, and §13 the new deque. Where the build differs from the
      text above:
      - The third mutation, a pop at an empty front taking the back's top, passed every contract test. The deque suite
        peeks both ends after every step, and this deque's peeks refill an empty side, so under the suite a pop never
        meets one. `StackTripleDequePopTests` pops with no peeks against a list and kills it. The suite stays as it
        is, since it is right for deques that read in place, and the record names the limit.
      - The move bound is five pushes per operation over a 20,000-step script, counted through instrumented stacks.
      - The tests are `StackTripleDequeTests` (the refusals and the bound) and `StackTripleDequePopTests`, beside one
        configuration in each of the queue and stack suites and three in the deque suite. Lint is clean with four
        waivers, each with its reason.
  - **R9 specified and built (2026-12-10): permanent handles as an arena refinement.** The owner's answer to the
    arena-identity question in "L12 owner queue" was a hybrid; specified and built in one step, since the answer
    settled the design.
    - *Change.* `IGenerationalArena` keeps its two stated bounds. `IPermanentHandleArena<Element>` refines it with
      `Scope`, the caller's, and three laws: a handle never resolves once its value is removed; every handle carries
      `Scope`; and two arenas with one scope, fed one sequence of operations, issue one sequence of handles.
      `IRetiringGenerationRule` refines `IGenerationRule` with the law that a slot's generations strictly increase, and
      `RetiringGenerations` states it. `PermanentHandleArena<Element, TSlots, TGenerations>` is the general arena under
      a retiring rule and a caller's scope, holding `GenerationalArena` rather than re-implementing it. Its constraint
      admits only a retiring rule, and its one constructor takes the scope.
    - Territory: the three new types and `RetiringGenerations`' declaration in `Transitions/Allocation/Arenas/`;
      `IGenerationalArena`'s comment; one configuration in `GenerationalArenaLaws`; `PermanentHandleArenaTests`; the
      §13 row and §17.10's decision log; this item. `GenerationalArena.cs` does not change.
    - Done when: the arm passes the base arena laws and its own - scope on every handle, the default scope refused,
      no removed handle resolving over a seeded script whose rule spends a slot in two removals, generations at every
      slot rising, and a replay under one scope issuing one sequence; lint clean or waived with reasons.
    - Must not: change `GenerationalArena`, whose code run 34 measured; move the dedicated arenas onto the refinement;
      build a 64-bit generation.
    - *Built (2026-12-10).* As specified, with one finding. A wrapping mutation of `RetiringGenerations` passed the
      first permanence test: it wraps back to generation 1, far below a spent handle's, so no script short of 2^31
      reuses can watch an old handle match again. The test now also holds the cause, every slot's generations rising,
      and kills it. ARCHITECTURE.md's decision log has the verification and mutations.
- **A decision revisited under the revised rule:** B6 declined an ordered-set contract as speculative
  (2026-12-07). Under §21.9 as revised, a contract fixing the substitution boundary the five ordered
  sets share - and against which a general and a dedicated ordered set are compared - is justified.
  Reopened for S's associative family.

### Program T: sequences as rooted functional graphs (2026-12-21)

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#program-t-sequences-as-rooted-functional-graphs-2026-12-21).

Origin and decision record. The owner's review of 2026-12-21 asked whether the separation of sequences
and graphs is fundamental or a product of the design — linked lists being the example of a structure that
should satisfy both contracts — and whether separating data structures and algorithms as top-level folders
serves the repo's goals, with modularity, specialization and compile-time composition the driving factors.
The review (two passes; the second over the linked, Fenwick and permutation witnesses) settled five points,
which the items below realize:

- **"Sequence" is a derived concept, not a sibling of "graph".** A sequence is a rooted functional graph:
  a graph whose successor relation is unary (at most one successor) with a distinguished start. It is a
  refinement of graph, stated by composition, not a fourth foundation beside `Graphs/`.
- **Unary arity is a capability, not a topology tier.** §3.4 keeps arity as its own axis and §21.10
  distinguishes a structural guarantee from an injected policy. The fix is a functional-successor
  capability `ITrySuccessor<TVertex>` — the generalization of `IParentStep`, whose `TryParent` already has
  the right shape — not a new rung of the successor chain. Acyclicity stays orthogonal: the Fenwick steps
  need arity-one and acyclicity, two separate promises.
- **There is no missing sequence contract.** An indexed sequence and a linked sequence share no operation,
  so no single `ISequence` is added (§21.10: maximize composable capabilities, not interface count). The two
  sequence capabilities are `IRandomAccessSequence` (indexed access) and `ITrySuccessor` (successor access);
  "sequence" is the named composite the concept index states.
- **The DataStructures/Algorithms split is a tier rule, not a noun/verb metaphor.** The load-bearing part is
  the dependency direction (§17.2). §13.5 already names the real discriminator — hardwired to one
  representation against generic over a capability interface — and the reframe makes the sections say that
  rather than "structures against algorithms".
- **Partial and total functional relations split.** The linked forward link and the Fenwick parent step are
  partial (terminating at "no successor"); `Permutation.Apply` is total (bijective, always a successor). Only
  the partial pair share the new rung; forcing the permutation into a partial `TryNext` would be the no-op
  abstraction §21.10 forbids.
- **The adapter never becomes the hot path.** §13.11 measured `Next` behind a contract costing inlining
  budget; the contract is a zero-cost adapter over the field, never the field's access.

Order: the reframe is recorded first (T1), then the contract (T2), the walk family (T3), the layout
consequences (T4), and verification and measurement (T5). Each item is a commit.

- **T1. The reframe, recorded (no code).**
  - Change: rewrite §2 (the three axes) and §13.5 and §13.6 in ARCHITECTURE.md to state the five decisions
    above; add a §17.10 decision-log entry naming this programme. No renumbering.
  - Territory: ARCHITECTURE.md §2, §13.5, §13.6, §17.10 and this programme. No code.
  - Done when: the sections state "sequence = a rooted functional graph", unary arity as a capability, the
    partial/total split, and the two tiers as "capabilities and witnesses against generic engines"; a reader
    can derive from them alone why a linked list lives in `Sequences/Linked/` yet witnesses a graph contract;
    `SectionCitationTests` pass.
  - Must not: renumber a section; rename `DataStructures/` or `Algorithms/` folders or namespaces; delete or
    re-define the three axes (Representation, Topology, Operations) — the change re-describes how the axes map
    to folders, not the axes themselves.

- **T2. `ITrySuccessor`, the functional-successor capability.**
  - Change: introduce `ITrySuccessor<TVertex>` at `Relations/Graphs/` with
    `bool TryNext(TVertex vertex, out TVertex next)`, the at-most-one-successor capability, its termination
    law stated as a comment only. `IParentStep<TVertex>` (tree tier) refines it, adding the acyclicity law and
    no member. `FenwickUpdateTreeParent` and `FenwickQueryTreeParent` re-witness it. `LinkedSuccessors` gains
    a `TryNext` view over the same `Next` field, beside its `IChildren` view.
  - Territory: `Relations/Graphs/` (the new interface), `Relations/Graphs/Acyclic/Forests/IParentStep.cs`,
    `Relations/Graphs/Acyclic/Forests/Fenwick/FenwickUpdateTreeParent.cs` and `FenwickQueryTreeParent.cs`,
    `Products/Sequences/Linked/LinkedSuccessors.cs`. `LinkedSuccessorsChildren` does not change.
  - Done when: build green; the Fenwick steps and `LinkedSuccessors`' `TryNext` view satisfy `ITrySuccessor`;
    the existing Fenwick tests and `LinkedSuccessorsCycleTests` still pass; a tier test holds the contract at
    graph tier and `IParentStep` at tree tier.
  - Must not: route `Next`'s field access through the contract (§13.11 — the view is an adapter); change the
    Fenwick parent arithmetic; move `IParentStep` out of the tree tier; make `Permutation` implement
    `ITrySuccessor`.

- **T3. The walk family on `ITrySuccessor`.**
  - Change: generalize `ParentChain.Reduce` to run over any `ITrySuccessor`, staying where tier-1 Fenwick can
    read it; generalize `CycleDetection` (Floyd) off `LinkedNode` and onto `ITrySuccessor`, moving it to
    `Relations/Graphs/` as a tier-2 engine — its "no branch off the path" reasoning becomes the type
    guarantee, and the `LinkedNode` constraint goes.
  - Territory: `Relations/Graphs/Acyclic/Forests/ParentChain.cs`, `Relations/Graphs/` (the generalized
    `CycleDetection`), and the call sites that named `LinkedNode`.
  - Done when: `CycleDetection` has no `LinkedNode` constraint and runs over `LinkedSuccessors`' `TryNext` view;
    a cyclic linked list walked by Floyd reaches each node once (the existing cycle tests re-pointed and green);
    `ParentChain` and the Fenwick walks behave identically.
  - Must not: add a visited set to the acyclic arm; move `ParentChain` to a tier Fenwick cannot read (§17.2);
    keep a second `LinkedNode`-specific body of the walk.

- **T4. Layout consequences: the concept index, no folder renames.**
  - Change: record in the concept index (and its generated pages) that a linked configuration is a rooted
    functional graph — the forward link a unary successor relation, the node template a sequence identity.
    The linked topology witnesses stay in `Sequences/Linked/` beside the node they read. No `Sequences/` or
    `Graphs/` folder or namespace is renamed or moved.
  - Territory: the Learning project's concept declarations, the `-- index` and `-- pages` regeneration, and the
    generated pages that change.
  - Done when: the generated concept index names the relationship; `GeneratedPages_MatchTheCode` and the
    learning tests pass; only files `git diff --name-only` lists are committed (LF noise restored).
  - Must not: rename folders or namespaces; hand-edit generated Markdown or JSON; add a second copy of a type.

- **T5. Verify and measure.**
  - Change: one contract suite holds `LinkedSuccessors` and the two Fenwick parent steps to the same
    functional-successor laws (and the acyclic refinement's law); `AlgorithmTierTests` and `DepthLayoutTests`
    hold the new contract at its tier; an A/B (§21.5) proves the `TryNext` adapter over `Next` costs nothing —
    within A/A variability — else the adapter is reverted in favour of the field path.
  - Territory: the new contract-suite test, the tier-test entries, the A/B worktrees under `F:/build` (removed
    after), and the measurement record.
  - Done when: the suite passes over every witness and a mutation of each law is killed; the A/A and the A/B
    are inside variability, or the adapter is reverted; the tier tests pass.
  - Must not: leave the A/B worktrees or the lock behind; run BenchmarkDotNet while `F:/build/bdn-ab.lock`
    exists; claim a measurement without its run and standing (§21.5).

### Program U: the algebraic and categorical lattice (2026-12-22)

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#program-u-the-algebraic-and-categorical-lattice-2026-12-22).

Origin and decision record. The owner's directive of 2026-12-22: produce the main computational and
structural concepts of universal algebra, category theory, homological algebra and combinatorics as
composable contracts, the way DSA structures are already decomposed — a structure is a carrier (type)
plus operations plus laws, in a refinement and composition lattice, encoded as interfaces, witnesses
and engines. The machinery exists (Program T's `ITrySuccessor`, the F-algebra folds, Smith normal
form, Gauss-Jordan, Schreier-Sims); this programme fills the lattice. The tiering is the "Types and
categories" objective's: build the constructive fields as contracts and engines; encode a definitional
field (topos theory, higher categories, model theory, institution theory) only when it earns a
contract (§21.10), never as scaffolding.

- **U1. The ring, field and module lattice.**
  - Change: add `ISemigroup<T>` (an associative combine, no identity) and re-base `IMonoid<T>` on it
    (`IMonoid<T> : ISemigroup<T>`, no semantic change); add `IRing<T>` (an `IAbelianGroup<T>` under
    addition plus a multiplication monoid, with distributivity as the law joining them),
    `ICommutativeRing<T> : IRing<T>`, `IField<T> : ICommutativeRing<T>` (a multiplicative inverse for
    every nonzero), and `IModule<T, TScalar>` / `IVectorSpace<T, TScalar>` (an abelian group plus a
    scalar action, with its distributivity and unit laws). No `IMagma`: a magma has no law, so it
    earns no contract (§21.10).
  - Territory: `Domain/Mathematics/Algebra/` (`Rings/` and `Modules/` beneath it, mirroring the
    existing `Monoids/Groups/` depth), and the law suites. `IMonoid`/`IGroup`/`IAbelianGroup`/
    `ISemiring`/`ISelectiveSemiring` re-witness the parts they already satisfy.
  - Done when: each interface states its laws; the existing witnesses still satisfy their contracts;
    a law suite holds each new structure to its laws (associativity, distributivity, field inversion,
    module action) and a mutation of each law is killed.
  - Must not: change `IMonoid`/`IGroup`/`IAbelianGroup` semantics; build an engine (gcd,
    factorization, Gaussian elimination) here — those are later items over these contracts; add
    `IMagma`.

- **U2. Lattices and order-theoretic algebra.**
  - Change: add `ILattice<T>` (meet and join with the absorption laws), `IDistributiveLattice<T>`,
    `IBooleanAlgebra<T>` (complement with distributivity and double negation) and
    `IHeytingAlgebra<T>` (implication as the right adjoint of meet: `x ∧ y ≤ z ⟺ x ≤ y ⇒ z`).
  - Territory: a new `Domain/Mathematics/Algebra/Lattices/`. The name `Domain/Mathematics/Lattices/`
    is already the geometric lattice (`GridStep`/`GridDirections`), so the order-theoretic lattices
    live under `Algebra/`, not beside it.
  - Done when: the four interfaces state their laws; a law suite holds each (absorption,
    distributivity, complement, the Heyting adjunction) and a mutation of each law is killed.
  - Must not: rename or move the geometric `Lattices/` folder; conflate `ILattice` with the grid
    lattice.

- **U3. The categorical core.**
  - Change: add `ICategory<TObject, TMorphism>` (`Compose` and `Identity`, the associativity and unit
    laws) whose underlying graph is `ISuccessors`, stated by a witness and not by inheritance;
    `IFunctor<TSource, TTarget>` (`MapObject` and `MapMorphism`, preserving identity and composition);
    `INaturalTransformation`; `IAdjunction` (a pair of functors with unit and counit, the triangle
    laws). Provide the owner's bridges: a monoid is a one-object category (so `IMonoid` is already the
    one-object case), and a category's underlying relation is `ISuccessors` — the graph framework is
    the skeleton, and the category contracts sit over it.
  - Territory: a new `Domain/Mathematics/Categories/`, and the law suites. `Relations/Graphs/`
    does not change; the graph-to-category bridge is a witness in the new folder.
  - Done when: the interfaces state their laws; a one-object witness (a monoid as a category) satisfies
    `ICategory`; a law suite holds associativity, unit, functoriality and the adjunction triangle
    laws, each mutation killed.
  - Must not: make `ICategory` extend or re-wire `ISuccessors`; build limit, colimit or topos machinery
    here; rename `Relations/Graphs/`.

- **U4. Homological algebra over the module lattice.**
  - Change: add `IChainComplex<TModule>` (a sequence of boundary maps with the law
    `Boundary ∘ Boundary = 0`), and a homology engine over it that computes `ker/im` by the existing
    Smith normal form (`ResidueRingLinearSystem`), so a finite complex's homology is produced by an
    engine already in the library. `ISimplicialComplex` follows in a later item (a graph is its
    1-skeleton); the homology groups are the derived functors of Hom/⊗ — the model-category
    homotopy-invariant functors of abstract homotopy theory.
  - Territory: `Transformations/LinearMaps/ChainComplexes/` (or beside `Modules/`), the law suite, and the
    engine reusing `ResidueRingLinearSystem` — no new linear algebra.
  - Done when: a law suite holds `d² = 0` and a mutation of it is killed; the homology of a small known
    complex (a triangle, a cycle) is computed by the SNF engine and asserted against the known answer.
  - Must not: reimplement Smith normal form; build homotopy or simplicial complexes here; claim a
    homology group for an infinite complex.

- **U5. Error-correcting codes and entropy.**
  - Change: add `ILinearCode<TField, TSymbol>` (a vector subspace with the Hamming metric, minimum
    distance, encode and decode) over `IField`/`IPrimeModulus` — the finite field already exists — a
    Hamming-code witness, and the syndrome-decoding engine that reads the metric off the existing
    Hamming graph; `IEntropy` as a law-bearing function beside it.
  - Territory: `Domain/Mathematics/Codes/` (the contract) and `Algorithms/` (the decode engine), the
    §17.6 register split.
  - Done when: a law suite holds the subspace laws and the minimum-distance claim; a Hamming code
    corrects a single error against a known message; a mutation of each law is killed.
  - Must not: build continuous information theory (Shannon capacity, continuous channels); reimplement
    finite-field arithmetic (use `IPrimeModulus`).

- **U6. Discrete probability and Markov chains.**
  - Change: add `IDistribution<T>` (a normalized measure over a finite set, expectation, sampling),
    witnessed by the existing `AliasSampler`/`PrefixSumSampler` as sampling engines; a Markov chain as a
    transition matrix over `ISemiring` with stationary-distribution and absorption engines.
  - Territory: `Domain/Mathematics/Probability/` (the contract) and `Algorithms/` (the chain engines
    over `ISemiring`).
  - Done when: the distribution laws hold (normalization, additivity, expectation is linear); a chain's
    stationary distribution matches a known answer; a mutation killed.
  - Must not: build continuous probability (measure theory, Itô calculus); conflate a sampler (engine)
    with the distribution (contract).

- **U7. Finite Fourier and characters.**
  - Change: add the discrete Fourier transform and character table over a finite abelian group as an
    engine over `IAbelianGroup<T>` and `IField<T>`, with convolution via the DFT. Name it representation
    theory, not analysis.
  - Territory: `Transformations/LinearMaps/Fourier/` (the finite, algebraic half only).
  - Done when: the DFT inverts (`F ∘ F⁻¹ = identity`) on a known group and a convolution theorem holds;
    a mutation killed.
  - Must not: build continuous Fourier or name the folder "analysis"; claim results for non-abelian
    groups (that is representation theory proper, a later item).

- **U8. Unified order theory.**
  - Change: add `IPartialOrder<T>` (reflexive, antisymmetric, transitive), `ITotalOrder<T> :
    IPartialOrder<T>`, `IStrictOrder<T>`, `IGaloisConnection<T, U>` (a pair of monotone maps, adjoint:
    `f(x) ≤ y ⟺ x ≤ g(y)`), and the compositions `IReverseOrder`, `ILexicographicOrder`,
    `ICompositeOrder`. The existing `IHeapOrder`, `IWindowOrder`, `IParetoOrder` and
    `NaturalOrderComparer`/`RuntimeComparer` re-witness the orders they already state.
  - Territory: a new `Domain/Mathematics/Order/`, and the law suites. The existing orders and comparers
    gain only their new base, no semantic change.
  - Done when: each order states its laws; the existing witnesses still satisfy their contracts; a law
    suite holds reflexivity, antisymmetry, transitivity, totality and the Galois adjunction, each
    mutation killed.
  - Must not: change the existing order witnesses' semantics; build a full domain-theory treatment here
    (that is U9's fixed-point half); conflate a partial order with a total one.

- **U9. Complete lattices and least fixed points.**
  - Change: add `ICompleteLattice<T> : ILattice<T>` (every subset has a meet and a join) and
    `ILeastFixedPoint<T, TF>` (the least fixed point of a monotone map as `fix f = ⊔ fⁿ(⊥)`), the
    contract the repo's recursive engines already compute. Re-witness `Memoizer`, `Tabulation`,
    `RetrogradeAnalysis` and `SemiringPathSearch` as fixed-point engines over it — a named contract over
    the existing computation, no new body.
  - Territory: `Domain/Mathematics/Algebra/Lattices/` (the refinement) and `Algorithms/` (the
    fixed-point recognition), the law suites.
  - Done when: the least-fixed-point law holds on a small known domain (the iterates converge to the
    fixed point); the existing engines satisfy the contract without a second body; a mutation killed.
  - Must not: build Scott topology or denotational semantics (definitional); duplicate a fixed-point
    body that `Memoizer`/`Tabulation` already has; claim a least fixed point for a non-monotone map.

- **U10. Polynomial rings and factorization.**
  - Change: add `IUnivariatePolynomial<TField>` (a polynomial over `IField`/`IRing` with degree,
    coefficient access, add and multiply), and the factorization engine over a finite field
    (`IPrimeModulus`); the polynomial ring is itself an `ICommutativeRing` witness. The integer analog
    `PrimeFactorization` already exists, so this is its polynomial counterpart — the object both
    algebraic number theory and arithmetic geometry consume.
  - Territory: `Operations/Semirings/Rings/Polynomials/` (the contract) and `Algorithms/` (the
    factorization engine).
  - Done when: a law suite holds the polynomial-ring laws (associativity, distributivity, degree); a
    factorization over a small finite field matches the known factors and their multiplicities; a
    mutation killed.
  - Must not: build multivariate polynomials or Gröbner bases (a later programme); reimplement
    finite-field arithmetic.

- **U11. Dirichlet convolution as a ring.**
  - Change: add `ArithmeticFunction` (a finitely supported function ℕ⁺ → T) as an `ICommutativeRing`
    witness, with pointwise addition and Dirichlet convolution as multiplication; Möbius inversion
    (μ ∗ 1 = ε) as the unit-group law. This is the algebraic core of analytic number theory that stays
    inside the repo's line.
  - Territory: `Values/Numbers/Integers/ArithmeticFunctions/` (or beside `Rings/`), and the law suite.
  - Done when: the ring laws hold (convolution is associative and commutative, ε is the identity, μ
    inverts 1); a known convolution (the divisor function as 1 ∗ 1) matches; a mutation killed.
  - Must not: build zeta functions, Dirichlet series or asymptotic estimates (analytic, out of scope).

- **U12. Lie algebras.**
  - Change: add `ILieAlgebra<TField, TVector>` over `IVectorSpace<TField, TVector>` with a bilinear
    bracket, antisymmetry and the Jacobi identity as *checkable* laws (verified on a basis); the adjoint
    representation, the Killing form, and the finite structure theory (root systems, weights, the Weyl
    group, Dynkin diagrams) as the computable shadow — a Dynkin diagram is a graph, reusing the graph
    framework.
  - Territory: `Operations/Modules/LieAlgebras/` and the law suite.
  - Done when: a law suite checks antisymmetry and Jacobi on a small known algebra (sl₂, gl₂); a mutation
    of each law is killed; a Dynkin diagram of small rank is produced.
  - Must not: build the infinite-dimensional or representation-theory classification beyond Dynkin
    diagrams; conflate a Lie algebra with an associative algebra.

- **U13. Matrix Lie groups and the Lie correspondence.**
  - Change: add `IMatrixLieGroup<TField>` (a subgroup of GLₙ with its Lie algebra of structure constants)
    for the classical groups (GLₙ, SOₙ, SUₙ, Spₙ) as witnesses, and model the exponential map / Lie
    functor as the relationship between a matrix Lie group and its Lie algebra.
  - Territory: `Operations/Modules/LieAlgebras/` and the law suite; the abstract `ILieGroup` over
    `IManifold` stays in the analysis/continuous modeled list.
  - Done when: the classical groups' structure constants match the known Lie brackets; the
    exponential-map law holds on a small example; a mutation killed.
  - Must not: build the abstract Lie group (a smooth manifold with a group law) — that is modeled, not
    computed; claim results for exceptional groups beyond their Dynkin diagrams.

- **U14. The graph Laplacian and spectral graph theory.**
  - Change: add the graph Laplacian (degree minus adjacency) over any `ISuccessors` graph, its spectrum
    (eigenvalues), and the discrete heat/Poisson equation on a graph — the discrete shadow of PDE and
    harmonic analysis; the heat semigroup `e^(−tΔ)` and the diffusion equilibrium as a fixed point (U9).
  - Territory: `Relations/Graphs/` (the Laplacian is a graph operator) and the law suite.
  - Done when: the Laplacian of a small known graph (a path, a cycle) has the known eigenvalues; the
    discrete heat equation converges to the expected equilibrium; a mutation killed.
  - Must not: build continuous PDE or numerical methods (finite elements, finite differences — numerical
    analysis); reimplement the graph framework.

- **U15. Martingales and optional stopping.**
  - Change: add `IMartingale<TFilter, TValue>` (a process whose conditional expectation equals its
    current value, a *checkable* law over a finite filtration), and the optional-stopping engine for
    bounded stopping times; a finite martingale and a random-walk martingale as witnesses.
  - Territory: `Domain/Mathematics/Probability/` and the law suite.
  - Done when: a law suite checks the martingale property on a small known process; optional stopping
    matches the known expected value on a bounded stopping time; a mutation killed.
  - Must not: build continuous-time martingales, Itô calculus or the optional-sampling theorem in general
    (those are modeled, not computed); conflate a martingale with a Markov chain (a martingale need not
    be Markov).

- **U16. The Grothendieck group and group completion.**
  - Change: add `IGrothendieckGroup<TMonoid>` (the universal abelian group of formal differences of a
    commutative monoid, the universal property as a documented law) and the engine that completes a
    finitely generated commutative monoid; the Euler characteristic and K₀ (of modules and bundles) as its
    named witnesses — the same construction U1's `IAbelianGroup` already is.
  - Territory: `Operations/Monoids/Groups/` (or beside `Groups/`), and the law suite.
  - Done when: the group-completion laws hold (a monoid homomorphism to a group factors through it); the
    Euler characteristic of a small chain complex matches its alternating rank sum; a mutation killed.
  - Must not: build higher K-theory or Bott periodicity (modeled, not computed); reimplement the abelian
    group.

- **U17. The group algebra and the Wedderburn decomposition.**
  - Change: add `IGroupAlgebra<TField, TGroup>` (the ring `K[G]`, so a representation is an `IModule`
    over it) and the semisimple-decomposition engine (a finite-dimensional semisimple algebra → its
    direct sum of matrix rings → its irreducibles and representation ring).
  - Territory: `Operations/Modules/Algebras/` and the law suite; the representation ring is U16's
    group completion applied to the representation monoid, a witness rather than a new item.
  - Done when: the group-algebra laws hold (a group homomorphism, the module structure); the Wedderburn
    decomposition of a small semisimple algebra (the group algebra of S₃ over ℂ) yields its matrix-ring
    factors and irreducibles; a mutation killed.
  - Must not: build infinite-dimensional representation theory or geometric Langlands (modeled, not
    computed); reimplement U16's group completion.

- **U18. The Cayley graph and geometric group theory's finite core.**
  - Change: add the Cayley graph of a finitely presented group (vertices are group elements, edges
    right-multiplication by generators) as a graph over `ISuccessors`; the word problem as shortest path
    in it; the growth series; δ-hyperbolicity as a finite check.
  - Territory: `Relations/Graphs/` (the Cayley graph is a graph over a group) and the law suite.
  - Done when: the Cayley graph of a small group (S₃, a free group on two generators) has the expected
    structure; the word problem answers correctly; a mutation killed.
  - Must not: build quasi-isometry, CAT(0) or the ends of groups (modeled, not computed); reimplement the
    shortest-path engines.

- **U19. Clifford algebras and quadratic forms.**
  - Change: add `IQuadraticForm<TField, TVector>` (a bilinear form with the quadratic law) and
    `ICliffordAlgebra` (the universal algebra for a quadratic form, `v² = q(v)` as a checked law for
    finite-dimensional V); the finite multiplication-table engine; Spin(n) as a U13 witness, and the
    exterior algebra as Cl(V, 0).
  - Territory: `Operations/Modules/Algebras/` and the law suite.
  - Done when: the relation `v² = q(v)` holds on a small example; the multiplication table of Cl(ℝ², q)
    matches the known structure; a mutation killed.
  - Must not: build spin geometry or Dirac operators (modeled, not computed); reimplement the matrix Lie
    groups (U13).

- **U20. Information geometry's finite core and the information inequalities.**
  - Change: add the Fisher information matrix, KL divergence as a Bregman divergence of the
    log-partition function, exponential families, and the information inequalities — Shannon and
    Ingleton — as *checkable* linear inequalities over the entropy vector; the entropy region as a
    polyhedral computation. The continuous statistical manifold and dual flatness stay modeled.
  - Territory: `Domain/Mathematics/Probability/` and the law suite.
  - Done when: the KL divergence and Fisher matrix of a small known family match the known values; the
    Shannon and Ingleton inequalities hold on the entropy vector of a known distribution and a mutation
    of one is killed.
  - Must not: build the smooth statistical manifold or dually-flat connections (modeled, not computed);
    reimplement entropy (U5) or the distributions (U6).

- **U21. Convex analysis and linear programming.**
  - Change: add `IConvexSet`/`IConvexFunction` (convexity as a *checkable* law for piecewise-linear and
    quadratic cases), the Legendre–Fenchel conjugate as a U8 Galois connection, `ILinearProgram` with
    the exact simplex engine and strong duality as a checked law, and quadratic programming via the KKT
    system.
  - Territory: `Domain/Mathematics/Convexity/` (the contracts) and `Algorithms/` (the simplex and QP
    engines), the law suite.
  - Done when: convexity is checked on a small piecewise-linear or quadratic function and a mutation
    killed; the simplex engine solves a small LP and its dual to the same optimum (strong duality); a
    mutation killed.
  - Must not: build nonlinear programming or interior-point methods (numerical analysis); reimplement the
    Galois connection (U8) or the convex functions already in U11/U20.

- **U22. Mathematical statistics: experiments, estimation and admissibility.**
  - Change: add `IStatisticalExperiment` (a family of distributions plus a loss function),
    `IDecisionRule`, admissibility as the Pareto dominance order reusing `ParetoFrontier`, MLE and
    sufficiency and the likelihood-ratio test as finite engines, and the Cramér–Rao bound as a
    documented law over U20.
  - Territory: `Domain/Mathematics/Probability/` and the law suite.
  - Done when: the admissibility of a small set of decision rules matches the Pareto frontier; MLE and
    sufficiency agree with known answers on a small family; a mutation killed.
  - Must not: build asymptotic theory (consistency, asymptotic normality, the CLT — documented laws);
    reimplement `ParetoFrontier` or the distributions (U6).

- **U23. Classical game theory: normal-form games, Nash equilibrium, and the minimax theorem.**
  - Change: add `INormalFormGame` (payoff matrices), mixed-strategy Nash equilibrium as a U9 fixed
    point computed by support enumeration or Lemke–Howson, the minimax theorem as a *checkable* law (=
    U21's strong duality), dominance and iterated elimination via the Pareto order, and the Shapley
    value. The combinatorial half is already built; this adds the strategic half.
  - Territory: `Domain/Mathematics/GameTheory/` and the law suite, beside the existing combinatorial
    game contract.
  - Done when: a small normal-form game's Nash equilibrium matches the known answer; the minimax theorem
    holds on a zero-sum game (maximin = minimax); a mutation killed.
  - Must not: build mechanism design, auctions or repeated games (later); reimplement the combinatorial
    game engines (`SpragueGrundy`, negamax) or `ParetoFrontier`.

- **U24. Formal microeconomics: preferences, choice, and general equilibrium.**
  - Change: add `IPreference` (a preorder), `IUtility` (a monotone representation), the consumer and
    producer problems as U21 constrained optimization, the expenditure/profit functions as U21 convex
    conjugates, and the Walrasian equilibrium as a U9 fixed point — computed for finite exchange
    economies. The Envelope/Welfare/Arrow theorems as documented laws.
  - Territory: `Domain/Mathematics/Economics/` (or beside `GameTheory/`) and the law suite.
  - Done when: a small consumer problem's utility maximization matches the known demand; a finite exchange
    economy's Walrasian equilibrium clears the markets; a mutation killed.
  - Must not: build general non-convex equilibrium theory or infinite-dimensional economies
    (modeled/documented); reimplement the order (U8), convex conjugate (U21) or fixed point (U9)
    machinery.

- **U25. Algebraic automata theory: Kleene algebra, regular languages, and the Myhill–Nerode
  correspondence.**
  - Change: add `IRegularLanguage`/`IRegex`, the Kleene algebra as a star-semiring over U1, the DFA/NFA
    contract, determinization (subset construction) and minimization (partition refinement) engines, and
    the syntactic monoid (Myhill–Nerode). The existing string automata are witnesses; pushdown automata
    and CFL parsing follow; the Chomsky hierarchy stays a documented relationship.
  - Territory: `Relations/Graphs/Automata/` (the contracts, beside the existing suffix and
    Aho-Corasick automata) and the law suite.
  - Done when: a regular expression, its equivalent DFA and its minimized DFA agree on a small language;
    Kleene's theorem holds (regex = DFA = regular language); the syntactic monoid of a regular language
    is finite; a mutation killed.
  - Must not: build pushdown automata or CFL parsing here (follow-on); reimplement the existing string
    automata (Aho-Corasick, suffix automaton); claim decidability results (the Chomsky hierarchy is a
    documented relationship).

- **U26. Computability theory: Turing machines and the recursion theorem.**
  - Change: add `ITuringMachine` (a finite transition function, simulatable), the Church–Turing thesis as
    a documented law, the recursion theorem restated as U9's least-fixed-point law, the arithmetical
    hierarchy and its analytical, hyperarithmetical (via U34's computable ordinals) and Lévy levels as
    one definability chain over a U8 lattice, Kolmogorov complexity over U5, and the undecidability
    results (halting,
    Rice) as documented laws.
  - Territory: `Domain/Mathematics/Computability/` (the contracts) and the law suite; mostly modeled.
  - Done when: a small Turing machine's simulation matches its known behavior; the recursion theorem's
    fixed-point law holds on a small computable functional; a mutation killed.
  - Must not: build an engine for the undecidable (there is none by theorem — the halting and Rice
    results are documented laws, not computations); reimplement the fixed point (U9) or the lattice (U8)
    machinery.

- **U27. Computational complexity: reductions, NP-completeness, and the class hierarchy.**
  - Change: add `IReduction` (a checkable many-one reduction), `ICertificateVerifier` (NP membership),
    the class hierarchy as a U8 partial order, reductions-as-morphisms as a U3 category, and Cook–Levin /
    the hierarchy theorems / P vs NP as documented laws and open problems.
  - Territory: `Domain/Mathematics/Complexity/` (the contracts) and the law suite; the concrete half is
    the existing benchmark machinery.
  - Done when: a reduction between two small problems is verified correct (yes→yes, no→no); a
    certificate verifier accepts a valid witness and rejects an invalid one; a mutation killed.
  - Must not: build an engine for P vs NP (open by definition, documented); reimplement the order (U8) or
    category (U3) machinery; conflate the abstract hierarchy with the concrete benchmark measurement.

- **U28. Algebraic and combinatorial geometry: affine, projective, symplectic, and incidence structures.**
  - Change: add `IAffineSpace` (a set plus a free transitive vector-space action, affine
    transformations), `ISymplecticVectorSpace` (a nondegenerate alternating form, Darboux basis, Sp(2n)
    as a U13 witness), and `IProjectiveSpace`/`IIncidenceStructure` (checkable axioms, PG(n, q), finite
    projective planes and block designs, tying to U5 and U14).
  - Territory: `Domain/Mathematics/Geometry/` and the law suite; the smooth and continuous versions stay
    modeled.
  - Done when: an affine space's action laws hold; a symplectic vector space has a Darboux basis; a
    finite projective plane's incidence axioms are checked and a mutation killed.
  - Must not: build smooth symplectic manifolds or real/complex projective geometry (modeled, not
    computed); claim a decidability result for Diophantine existence (Hilbert's 10th is U26/U27);
    reimplement the quadratic form (U19) or the graph framework (U14).

- **U29. Computational and discrete geometry: Voronoi/Delaunay, polytopes, and lattices.**
  - Change: add Voronoi diagrams and Delaunay triangulations as planar graphs over the graph framework
    and U28's incidence structure; convex polytopes with the face lattice as a U8 poset and Euler's
    formula as a checked law; and geometry-of-numbers lattices as U1 discrete abelian groups. The convex
    hull, spatial indexes, polyominoes and the geometric lattice are already witnesses.
  - Territory: `Domain/Mathematics/Geometry/` and `Relations/Spaces/`, the law suite.
  - Done when: the Delaunay triangulation of a small point set is correct; a polytope's face lattice is a
    valid poset and Euler's formula holds; a mutation killed.
  - Must not: build continuous packings, coverings or the Kepler problem (modeled/documented);
    reimplement the convex hull, spatial indexes or polyominoes; conflate the geometry-of-numbers lattice
    with U2's order-theoretic lattice.

- **U30. The homotopy-theoretic shadow: h-levels, π₀, π₁.**
  - Change: add the truncation/h-level hierarchy as a U8 chain; π₀ reusing `ConnectedComponents`; π₁ of
    a finite complex as a computable engine; univalence recorded as the repo's own substitutability
    principle (a documented law); higher homotopy/∞-groupoids left in the modeled "later" list, and the
    stable range (Freudenthal suspension) named as the bridge to U16's Bott periodicity, where higher πₙ
    is computable.
  - Territory: `Domain/Mathematics/Homotopy/` (or beside `Algebra/`) and the law suite.
  - Done when: the h-level of a small type matches its known level; π₁ of a small complex (a circle)
    matches the known fundamental group; a mutation killed.
  - Must not: build higher homotopy groups, stable homotopy or ∞-groupoid theory (modeled, not computed);
    reimplement `ConnectedComponents`; claim a checkable law for univalence (it is an axiom, recorded as
    the substitutability principle, not verified).

- **U31. Algebraic logic: relation algebras, cylindric algebras, and the Lindenbaum–Tarski construction.**
  - Change: add the relation algebra as an explicit contract over the existing `ISuccessors`/
    `ReversedSuccessors`/reachability (composition, converse, identity with their laws); the cylindric
    algebra as a U2 Boolean algebra plus quantifiers (first-order logic's algebra); and the
    Lindenbaum–Tarski quotient as a U16 construction. Stone duality as a documented relationship.
  - Territory: `Domain/Mathematics/Algebra/Logic/` (or beside `Lattices/`) and the law suite.
  - Done when: the relation-algebra laws hold (composition associative, converse an involution) over a
    small relation; the cylindric algebra's quantifier axioms hold; a mutation killed.
  - Must not: build a proof assistant or a full first-order logic calculus (modeled/documented);
    reimplement U2's Boolean/Heyting algebras or the graph framework; claim decidability of first-order
    validity (undecidable, U26/U27).

- **U32. Model theory: finite structures, satisfaction, and quantifier elimination.**
  - Change: add `ISignature`/`IStructure`/`IFormula`/`ISatisfaction` (the model-theoretic vocabulary,
    naming what law suites already do), satisfaction as the explicit finite-model-checking engine, and
    quantifier elimination for a decidable theory (real closed fields or Presburger). The compactness /
    Löwenheim–Skolem / Morley theorems as documented laws; institution theory stays in the "later" note.
  - Territory: `Domain/Mathematics/ModelTheory/` and the law suite; the satisfaction engine is what the
    existing law suites compute.
  - Done when: a finite structure satisfies a known formula; quantifier elimination decides a small
    sentence in a decidable theory; a mutation killed.
  - Must not: build a proof assistant or a full first-order calculus (modeled/documented); claim
    decidability of an undecidable theory (U26/U27); reimplement the law-suite machinery.

- **U33. Proof theory: proof systems, cut elimination, and normalization.**
  - Change: add `IProofSystem`/`IProof`/`ISequent` (a proof is a finite tree of rule applications),
    proof checking as the decidable engine, cut elimination/normalization as a computable transformation
    over U9, and ordinal analysis over U26. Curry–Howard (proof = program) recorded as the repo's own
    foundation connection; soundness/completeness as the documented bridge to U32.
  - Territory: `Domain/Mathematics/ProofTheory/` and the law suite.
  - Done when: a valid proof tree is accepted and an invalid one rejected; cut elimination produces a
    cut-free proof of the same sequent; a mutation killed.
  - Must not: build a full proof assistant or automate first-order proof search (modeled/semi-decidable,
    U27/U32); reimplement the law-suite or fixed-point machinery; claim consistency of a theory
    (documented, Gentzen-style).

- **U34. Ordinal notation systems.**
  - Change: add Cantor normal form, the Veblen hierarchy, and fundamental sequences up to ε₀ and Γ₀,
    with decidable comparison and arithmetic, extending U26's `Ordinal`. Gentzen's consistency proof and
    the proof-theoretic ordinals of strong theories as documented laws.
  - Territory: `Domain/Mathematics/SetTheory/` (beside `Ordinal`) and the law suite.
  - Done when: the comparison and arithmetic of Cantor-normal-form notations up to ε₀ match known
    values; a fundamental sequence is correct; a mutation killed.
  - Must not: build the ordinal collapsing functions for large cardinals or the Bachmann–Howard notation
    beyond Γ₀ (later/modeled); reimplement U26's `Ordinal`; claim the consistency of a theory
    (documented).

- **U35. Provability logic: GL, Löb's axiom, and the fixed-point lemma.**
  - Change: add GL as a decidable modal logic (a Kripke decision procedure), Löb's axiom as the
    characteristic law, the Gödel diagonal/fixed-point lemma as a U9/U26 fixed point, and Solovay's
    theorem / Gödel's incompleteness as documented laws; the provability interpretation of intuitionistic
    logic linked to U2.
  - Territory: `Domain/Mathematics/Logic/Provability/` (or beside `Algebra/Logic/`) and the law suite.
  - Done when: GL's decision procedure accepts a valid formula and rejects an invalid one; Löb's axiom
    holds in the Kripke semantics; a mutation killed.
  - Must not: build a proof assistant or automate arithmetic proofs (U33/U27); reimplement the
    fixed-point machinery (U9/U26); claim the completeness of GL (Solovay, documented).

- **U36. Lawvere theories.**
  - Change: add `ILawvereTheory` (a finite-product category, operations plus equations as a checkable
    law), the model functor (re-witnessing U1's interfaces as models), and the monad correspondence to
    U3. The theory's equational logic is the engine; the free-model/monad is U3's territory.
  - Territory: `Domain/Mathematics/Categories/` (beside U3) and the law suite.
  - Done when: the equations of a small theory (groups, monoids) hold; the free model matches the known
    free group/monoid; a mutation killed.
  - Must not: build the full monad machinery here (U3's "later"); reimplement U1's interfaces; claim a
    theorem about the theory (documented).

- **U37. Fuzzy sets and many-valued logic.**
  - Change: add t-norms (min, product, Łukasiewicz) as monoids on a lattice (U1 + U8); MV-algebras as
    the algebraic semantics of Łukasiewicz logic (U2 + U31's sibling); fuzzy sets over a finite truth
    lattice. The continuous [0,1] stays modeled.
  - Territory: `Relations/Orders/Lattices/` (or beside `Lattices/`) and the law suite.
  - Done when: a t-norm's monoid laws hold over a finite truth lattice; an MV-algebra's laws hold; a
    mutation killed.
  - Must not: build fuzzy sets over the continuous [0,1] interval (modeled, not computed); reimplement
    U2's lattices or U1's monoids; conflate a t-norm with a t-conorm.

- **U38. Forcing and Boolean-valued models.**
  - Change: add the forcing poset (U8), the Boolean-valued semantics `⟦φ⟧` as a recursive computation
    over U2/U9, and the forcing relation `p ⊩ φ` as U32's Boolean-valued sibling. The forcing theorem and
    the independence results as documented laws.
  - Territory: `Domain/Mathematics/SetTheory/` (or a `Forcing/` folder) and the law suite.
  - Done when: the Boolean-valued semantics of a small formula matches its known value; the forcing
    relation holds on a small poset; a mutation killed.
  - Must not: build the generic filter or claim the independence results (the forcing theorem, CH/¬CH —
    documented); reimplement U2's Boolean algebras or U8's orders.

- **U39. Finite measure spaces.**
  - Change: add a field of sets (U2's Boolean algebra realized concretely) plus a finitely-additive
    measure (U1) with additivity as a *checkable* law, and the finite integral reusing U6's expectation.
    The σ-additive and Lebesgue content stays documented, as the modeled measure space already notes.
  - Territory: `Operations/Measures/` (or beside `Probability/`) and the law suite.
  - Done when: a finite field of sets is closed under the Boolean operations; a finitely-additive
    measure's additivity law holds; a mutation killed.
  - Must not: build σ-additivity, Lebesgue integration, or Radon–Nikodym (modeled/documented);
    reimplement U2's Boolean algebras or U6's expectation.

- **U40. Combinatorial species, cycle indices and generating functions.**
  - Change: add `CycleIndex` (the cycle index Z_G of a finite permutation group, collected through the
    existing `PermutationCycles.Of`, normalized by the group order, with `Evaluate` doing the power-sum
    specialization for Burnside/Pólya counting) and `SpeciesGeneratingFunctions` (exponential
    generating-function coefficients a_n / n! for labeled species, with `LinearOrders` and `Sets` as
    the first two presets).
  - Territory: `Domain/Mathematics/Combinatorics/` and the law suite.
  - Done when: S₃'s cycle index has the known cycle-type counts (1 for 1³, 3 for 1·2, 2 for 3) and
    evaluates at p_k = m to the multiset count binomial(m+2, 3); the EGF coefficients of linear orders
    and sets match [1,1,1,1] and [1,1,1/2,1/6]; a mutation killed.
  - Must not: build the full theory of species (substitution, differentiation, virtual species —
    modeled/documented) or a symbolic EGF engine; reimplement `PermutationCycles` or `Permutation`.

- **U41. Finite simplicial complexes and simplicial homology.**
  - Change: add `ISimplicialComplex` (a finite downward-closed family of nonempty sorted vertex faces)
    with `FiniteSimplicialComplex.FromMaximalFaces` as the witness, and `SimplicialChainComplex<TModulus>`
    / `SimplicialHomology.BettiNumbers<TModulus>` in `Algorithms/LinearAlgebra` — the adapter that turns
    faces by dimension into U4's `IChainComplex` and sends its boundary maps through `FiniteChainHomology`
    (Smith normal form), so a complex's Betti numbers come from an engine already in the library. A graph
    is the complex's 1-skeleton.
  - Territory: `Transformations/LinearMaps/ChainComplexes/` (the contract) and `Algorithms/LinearAlgebra/` (the
    adapter and engine), the law suite.
  - Done when: the boundary of a 2-simplex is a circle with Betti numbers [1,1] and the filled simplex a
    disk with [1,0,0], over several moduli; the downward closure of a single 2-face contains all seven
    nonempty faces; a mutation killed.
  - Must not: reimplement Smith normal form or `FiniteChainHomology`; build simplicial sets or
    Δ-complexes here (that is U47); claim homology of an infinite complex.

- **U42. Monads and finite-set monoidal category laws.**
  - Change: add `IMonoidalCategory<TObject, TMorphism> : ICategory` (a bifunctor tensor, a unit object
    and unitors) and `IMonad<TCarrier, TElement>` in Kleisli form (`Return`/`Bind` with the left-identity,
    right-identity and associativity laws); `OptionMonad` as the finite Maybe witness and
    `FiniteSetCategory` as the cartesian monoidal category of finite sets and total functions. The fold
    machinery already in the library is the monad/catamorphism half, named as the correspondence.
  - Territory: `Domain/Mathematics/Categories/` and the law suite.
  - Done when: `OptionMonad` satisfies the three monad laws on Some and None; `FiniteSetCategory`'s tensor
    is functorial (composing tensors equals tensoring composites) with unit 1; a mutation killed.
  - Must not: build the free monad, the Kleisli/Eilenberg–Moore category constructions or distributive
    laws (modeled/documented); reimplement U3's categories.

- **U43. Quadratic ideals and binary quadratic form class numbers.**
  - Change: add `QuadraticIdeal` (an integral ideal in Z[√-D] in canonical lattice form (a,b,c) with norm
    a·c and a membership test) and `QuadraticIntegerRing` (ideal arithmetic: `FromGenerators` canonicalizes
    a Z-lattice, `Multiply` multiplies two ideals, `Principal` makes a principal ideal, `IdealsUpToNorm`
    enumerates ideals closed under the ring); `QuadraticForm` and `BinaryQuadraticForms.ReducedPrimitiveForms`
    / `ClassNumber` for the reduced primitive positive-definite forms of a negative discriminant and their
    class number — the computable shadow of algebraic number theory's ideals and class groups, over
    U10/U11's rings.
  - Territory: `Operations/Semirings/Rings/Ideals/` and the law suite.
  - Done when: in Z[√-5] the ideals of norm ≤ 2 are O and P2 = (1,1,2), P2² = (2) is principal, and the
    norm is multiplicative on the enumerated ideals; the reduced forms of discriminant -20 are (1,0,5),
    (2,2,3) giving class number 2, and Z[i] has class number 1; a mutation killed.
  - Must not: build real quadratic fields, the ideal class group of an arbitrary number field, or the
    class-number formula (modeled/documented — class field theory stays in the definitional register);
    reimplement U10's polynomials or U11's convolution.

- **U44. Elliptic curves over finite fields.**
  - Change: add `EllipticPoint` (an affine point or the point at infinity) and `EllipticCurve` over F_p —
    y² = x³ + ax + b with a nonsingularity check (4a³ + 27b² ≠ 0), the chord/tangent `Add`, `Negate`,
    double-and-add `Multiply`, `Points` enumeration and `Order`. This is arithmetic geometry's computable
    shadow (the point group and point counting), building on U10/U11 and the finite fields.
  - Territory: `Operations/Monoids/Groups/EllipticCurves/` and the law suite.
  - Done when: y² = x³ - x over F_5 has 8 points including infinity; the group law is closed, commutative
    and associative on the whole small curve; doubling (2,1) gives (0,0) and 4·(2,1) is infinity; a
    mutation killed.
  - Must not: build the point-counting algorithms beyond exhaustive enumeration (Schoof, SEA —
    modeled/documented), the endomorphism ring, or the Mordell–Weil/ℓ-adic side (the Weil conjectures stay
    in the definitional register); reimplement the modular arithmetic.

Later in the programme, the definitional fields —
topos theory (finite limits and a subobject classifier), higher categories, abstract model theory and
institution theory, and the deep content of number theory and arithmetic geometry (class field theory,
the Weil conjectures, Langlands), Hopf algebras and quantum groups (`IHopfAlgebra` with the antipode law
over U42's monoidal categories, q-integers and q-binomial as the finite engine), the abstract Lie group
over `IManifold` with smoothness as a documented law, the ODE/PDE/SDE model contracts (`IVectorField`,
`IDifferentialOperator`, `IGenerator`) with their documented laws, whose exact or discrete engines are
U12/U13 (the matrix exponential), U14 (the graph Laplacian) and U6 (the Markov chain), C*-algebras (a
Banach `*`-algebra with the C*-identity) and von Neumann algebras, the representation ring (U16's group
completion applied to the representation monoid, a witness of U17), and the K-theory/index/homology
relationship — the Euler characteristic, the Fredholm index and the K₀ class are one alternating rank
sum, each the Grothendieck-group construction of U16 — modeled as contracts with documented laws and
their refinement relationships to the algebraic core, each earning its place by what it refines or
composes, with an engine only where a computation exists.

**U45–U50. The derived, ∞- and stabilized refinements of the algebraic core.**

Origin and decision record. The owner's note of 2026-12-22 (continuing the Program U note) named a set
of fields — derived geometry, higher topos theory, operad theory, the homotopy theories, higher algebra,
homological algebra — as *sources of concepts*, not as units: the owner's ruling is that the lattice is
organized by structural relationship — what refines, composes, represents or reduces to what — never by
subject or field. A field is provenance, like a citation; a concept's place is the relationship it bears
to the algebraic core, and the same concept turns up under many field names. The tiering rule still
disposes of each concept: an item only where a finite computation earns a contract (§21.10); otherwise a
documented relationship, recorded under the thread it belongs to, not the field it came from. U40–U44
precede this subsection with their full specifications.

- **U45. The dg-algebra and the derived functors Tor/Ext.**
  - Change: add `IDifferentialGradedAlgebra<TField>` (a graded `IRing` with a degree-−1 differential
    squaring to zero — U4's chain law one layer up) and the Tor/Ext derived-functor engines as the
    homology of the tensor/Hom complexes, computed by the existing Smith normal form; the model-category
    axioms (weak equivalences, fibrations, cofibrations, lifting) as a documented law, with a
    projective resolution of a small module as the finite witness. These are the derived functors of
    homological algebra; their model-category home is homotopical algebra, which stays modeled.
  - Territory: `Transformations/LinearMaps/ChainComplexes/` (the contracts) and `Algorithms/` (the Tor/Ext
    engines over `ResidueRingLinearSystem`), the law suite.
  - Done when: a dg-algebra's differential law is checked and a mutation killed; Tor/Ext of a small
    module pair matches the known answer; a projective resolution is a chain complex satisfying the
    lifting property on a small example.
  - Must not: build the full model-category structure or the derived category (modeled, not computed —
    the derived category is documented, its finite shadow is Tor/Ext); reimplement Smith normal form
    (U4).

- **U46. The operad and algebras over it.**
  - Change: add `IOperad` (a symmetric sequence with an equivariant composition of trees, the
    associative/unit/equivariance laws checked on finite examples), the free operad, and the
    associative, commutative and Lie operads as witnesses (the Lie operad reusing U12's Jacobi law); an
    algebra-over-an-operad as a witness over U1's monoids and U12's Lie algebras. The (∞,1)-operad is
    the definitional refinement, registered below.
  - Territory: `Operations/Operads/` (or beside `Categories/`) and the law suite.
  - Done when: the operad laws hold on a small finite operad; the associative operad's algebra is a
    monoid (its law suite re-uses U1's); a mutation killed.
  - Must not: build (∞,1)-operads or Koszul duality (modeled/documented — the Koszul dual is a named
    relationship, not an engine); reimplement U1's monoids or U12's Lie algebras.

- **U47. The simplicial set and the nerve.**
  - Change: add `ISimplicialSet` (a presheaf over the simplex category Δ: faces and degeneracies with
    the simplicial identities as checked laws) and the nerve functor from a small category (U3) to a
    simplicial set, whose chain complex is U4's/U41's; the Kan condition as a checked law on a finite
    example; geometric realization and the homotopy hypothesis stay the documented bridge to U30.
  - Territory: `Domain/Mathematics/Categories/` (the nerve) and a `Domain/Mathematics/Homotopy/` or
    `Algebra/Simplicial/` folder for the simplicial contract, the law suite.
  - Done when: the nerve of a small category satisfies the simplicial identities; a small simplicial
    set's chain complex has the expected homology (ties to U41); a mutation killed.
  - Must not: build geometric realization, Kan fibrations or the Quillen model structure on simplicial
    sets (modeled/documented); reimplement U3's categories or U41's complexes.

- **U48. The minimal model.**
  - Change: add the Sullivan/de Rham commutative dg-algebra of a simply-connected finite complex and
    the minimal-model engine, so the rational homotopy groups are computed as the indecomposable
    generators of the minimal model — the one place higher homotopy is finitely computable, over U4's
    chain complexes and U45's dg-algebras.
  - Territory: `Domain/Mathematics/Homotopy/` (or beside `Algebra/Homology/`) and the law suite.
  - Done when: the minimal model of a small complex (a sphere, a wedge) has the expected rational
    homotopy groups; a mutation killed.
  - Must not: build formality or the Quillen model-category proofs, or the homotopy Lie algebra beyond
    the minimal model (modeled/documented); reimplement U4's complexes or U45's dg-algebras.

- **U49. The persistence barcode and the discrete Morse matching.**
  - Change: add the filtered-chain-complex contract and the persistence engine (the barcode / interval
    decomposition computed by U4's Smith normal form on a filtration); discrete Morse theory as a
    Morse-matching engine over a finite cell complex (U41); graph/discrete homotopy's π₁ already U30.
    "Persistent homotopy" is persistent homology's higher analogue and stays registered as modeled
    beyond the barcode.
  - Territory: `Domain/Mathematics/Homotopy/` (or a `Persistence/` folder) and the law suite; the
    engine reuses `ResidueRingLinearSystem`.
  - Done when: the barcode of a small filtration matches the known intervals; a Morse matching collapses
    a small complex to the expected cell count with homology unchanged; a mutation killed.
  - Must not: build multiparameter or zigzag persistence (modeled/documented); reimplement Smith normal
    form (U4) or the cell complex (U41).

- **U50. The tangent complex and Hochschild cohomology.**
  - Change: add the Hochschild cohomology / tangent-complex engine (the first-order deformations of an
    associative algebra or a scheme germ), computed as Ext over U45; the obstruction theory and the
    Maurer–Cartan equation as documented laws; a first-order deformation of a small algebra as the
    finite witness. Derived deformation theory is the definitional refinement, registered below.
  - Territory: `Domain/Mathematics/Algebra/` (beside `Homology/`) and the law suite.
  - Done when: the first-order deformations of a small algebra match the known tangent dimension; the
    Maurer–Cartan law holds on a small example; a mutation killed.
  - Must not: build derived deformation theory, the governing dg-Lie algebra beyond first order, or
    formal moduli (modeled/documented); reimplement Tor/Ext (U45).

- **U51. Riemannian geometry — the metric, Levi-Civita connection and curvature as laws — partly done** (`77f97de2e`); the Weyl tensor is only the zero tensor in dimension two (see the worklist's Program W content audit).
  - Change: add `IRiemannianMetric` (a symmetric positive-definite 2-tensor on the `IManifold` the
    "Later" note names), the Levi-Civita connection as the unique connection that is torsion-free and
    metric-compatible (`∇g = 0`), the Christoffel-symbol formula as a documented identity, the
    Riemann/Ricci/Einstein/Weyl curvature tensors with their symmetry and Bianchi laws, and the geodesic
    equation `∇_γ′ γ′ = 0` as the definitional law the constant-curvature surfaces
    (`ConstantCurvatureSurface`, `EuclideanPlane`) already instantiate. This is the formula-bearing half of
    the manifold objective, the algebraic neighbour of U13's matrix Lie groups.
  - Territory: `Domain/Mathematics/Differential/` (the contracts and law suite), beside the existing
    `ModelContracts.cs`; the curvature tensors are derived witnesses over the metric, not new linear
    algebra.
  - Done when: the symmetry laws (`R_ijkl = −R_jikl = −R_ijlk` and `R_ijkl = R_klij`) and the algebraic
    Bianchi identity hold on a small concrete metric and a mutation of each is killed; the Levi-Civita
    connection is shown torsion-free and metric-compatible; the geodesic equation on a constant-curvature
    surface reduces to the known great-circle/straight-line law.
  - Must not: build numerical geodesic or curvature integration (geodesic flow, Ricci flow — modeled, not
    computed); reimplement the smooth-manifold atlas (that is the "Later" note's `IManifold`, modeled);
    claim results for Lorentzian or spin geometry (the physics-side relativity is out of scope).

- **U52. Fundamental physics as witnesses of the lattice — QM, GR, EM and the standard model — DONE** (`06c5a9b25`).
  - Change: add the four theories as *witnesses* over the lattice already built or planned, never new
    structures. QM — the state as a ray in a Hilbert space (`IVectorSpace` plus an inner-product law),
    observables as self-adjoint operators on a C*-algebra (U48), the Born rule as a probability law
    (U6/U39), entanglement as the tensor product (U42's monoidal structure); the constructive witness is
    spin-½ (the 2-dim irrep of SU(2) with the Pauli matrices), qubits and quantum gates. GR — spacetime as
    a pseudo-Riemannian manifold (U51 with Lorentzian signature), free-fall as the geodesic equation, and
    the Einstein equation relating U51's curvature to the stress-energy as a checked identity. EM — a U(1)
    gauge theory: a connection and curvature over the manifold (U51 with U13's Lie-group fiber), the field
    tensor as the curvature, gauge invariance as the symmetry law. SM — the gauge group SU(3)×SU(2)×U(1)
    (U13) with the particle content as its irreducible representations (U16/U17), the Higgs as a scalar
    field breaking the symmetry.
  - Territory: `Domain/Science/Physics/` holds the witnesses and facts ("the SM gauge group is
    SU(3)×SU(2)×U(1)", "a spin-½ particle is the 2-dim irrep of SU(2)", "spacetime is Lorentzian"); the
    structures stay in `Domain/Mathematics/` (U13/U16/U17/U48/U51), and the concept index records the
    §21.4 witnesses/represents edges ("the electron witnesses a representation of the gauge group").
  - Done when: the finite witnesses satisfy their structure's laws and a mutation is killed — the Pauli
    matrices square to the identity and anticommute; the Einstein tensor's divergence law holds on a small
    metric; the field tensor is invariant under a gauge shift; a small gauge group's particle irreps match
    its character table. The definitional parts — path integrals, renormalization, infinite-dimensional
    Hilbert space — are modeled, not computed.
  - Must not: build the numerical physics (Kerr geodesics, rigid-body, optics — W12's numerical wing);
    port xvpe's physics crates (applied and numerical, not structural); reimplement the lattice (these are
    witnesses over U13/U16/U17/U48/U51); define any mathematical structure in `Physics/` — the complex
    field, a vector space, a matrix algebra, an inner product or norm, a tensor product, a character
    table, or a connection are mathematical concepts that live in `Domain/Mathematics/` and are *witnessed*
    here, never re-named or re-implemented (the Pauli matrices and Minkowski metric are specific instances,
    the structures M₂(ℂ), ℂ² and the S₃ character table are not); state a physics fact as a documented law
    on a contract, never as a `string` member.

- **U53. Matroids and the background-free core of geometry — partly done** (`297004bfb`); the oriented matroid is missing (see the worklist's Program W content audit).
  - Change: add the combinatorial core that strips geometry of its metric, topological and coordinate
    assumptions. A matroid — a ground set with a rank/independence law, nothing else — is "linear
    dependence, forgetting the field"; a vector matroid reduces to U1's vector spaces (the dependence of a
    set of vectors), a graphic matroid reduces to the graph framework (the cycle structure), and the rank
    function is submodular (the convexity content). An oriented matroid adds orientation — the
    combinatorial "which side of a hyperplane" — capturing convex polytopes and hyperplane arrangements
    without coordinates. Incidence geometry — finite projective/affine planes as pure points plus lines
    plus incidence — are the witnesses that incidence needs no coordinates (the finite non-Desarguesian
    planes). Betweenness — Tarski's ternary order relation on a line — is the order-theoretic geometry, an
    instance of U8's orders.
  - Territory: `Domain/Mathematics/Geometry/` (or beside U28/U29), with the matroid, incidence and
    betweenness contracts and law suites; the vector and graphic matroids are witnesses over U1 and the
    graph framework, the rank function a submodular witness over the convexity content, and betweenness an
    order witness over U8.
  - Done when: a vector matroid's rank agrees with the vector space's dimension and a mutation that breaks
    the exchange axiom is killed; a graphic matroid's rank agrees with the spanning-tree size and a
    mutation that breaks the cycle axioms is killed; a finite projective plane satisfies its incidence
    laws and a mutation of a line axiom is killed; betweenness satisfies Tarski's order axioms and a
    mutation that breaks transitivity is killed.
  - Must not: reimplement the vector-space, graph, convexity, or order machinery (the matroid witnesses
    reduce to them); assume a field, metric, or topology in the matroid and incidence contracts (that is
    the point — the contracts state only incidence and dependence); build the full oriented-matroid theory
    or real/projective geometry (U28's side, modeled not computed).

- **U54. The boundary of geometry and topology — sheaves, locales, Finsler/conformal, and SDG — DONE** (`65246b7bd`).
  - Change: add the structures that push geometry and topology to their boundary, two "down" directions.
    Sheaves — the local-to-global law (a presheaf whose sections that agree on overlaps glue uniquely), the
    concrete engine of "a space is what its sheaves are", bridging topology and algebra and the abstract
    form of the existing `Surfaces/Gluings`. Locales — pointless topology: a frame is a complete lattice
    where meet distributes over join, a locale is that lattice as the space itself, and points are derived
    frame maps, reducing to U2/U9's lattice content. Finsler geometry — the metric as a norm
    (direction-dependent), the step between Riemannian (quadratic, U51) and no metric. Conformal geometry —
    the metric only up to scale (angles survive, lengths do not), the weakest metric-like structure.
    Synthetic differential geometry — infinitesimals as nilpotents, `d² = 0` as an axiom over a topos
    (U47), making U4's chain-complex law the foundation of differential geometry rather than a computation. Tropical geometry — algebraic geometry over the existing `ISelectiveSemiring` (the tropical max-plus semiring), where a tropical curve is a metric graph: a field that reduces to the semiring (U1) and graph content rather than adding structure.
  - Territory: `Domain/Mathematics/Geometry/` (Finsler, conformal, SDG) and `Relations/Spaces/`
    or beside `Categories/` (sheaves, locales), composing the lattice (U2/U9), topos (U47), chain-complex
    (U4) and Riemannian (U51) content; the sheaf gluing law witnesses the existing surface gluings.
  - Done when: a sheaf's sections glue uniquely on a small covering and a mutation that breaks the gluing
    law is killed; a locale's frame satisfies meet-distributes-over-join and a mutation that breaks the
    distributivity is killed; a Finsler norm's triangle law holds and a mutation that breaks it is killed; a
    conformal structure preserves angles and a mutation that breaks conformality is killed; the SDG nilpotent
    law holds and a mutation that makes it nonzero is killed.
  - Must not: reimplement the lattice, topos, chain-complex, or Riemannian machinery (these reduce to or
    compose them); assume a metric, topology, or points where the structure does not state one (that is the
    boundary being pushed); build the full topos-theoretic or higher-stack theory (the ∞-completion note's
    side, modeled not computed).

- **U55. Up-to-homotopy algebra — A∞/L∞, enriched categories, Morita, and TQFTs — DONE** (`5b4240fe0`).
  - Change: add the up-to-homotopy tier that weakens the strict algebra, the algebra analog of the
    geometry down-stack. A∞-algebras — associative only up to homotopy (the higher Massey products), the
    strip-away of U45's strict dg-algebra associativity. L∞-algebras — Lie only up to homotopy, the
    strip-away of U12's strict Jacobi identity. Enriched categories — a category whose homs live in a
    monoidal category (U42) rather than Set, "U3 over U42" and the bridge to higher categories. Morita
    theory — a bimodule, and the fact that two rings are Morita equivalent iff their module categories are
    equivalent, reducing to U1's modules and U3's category equivalence. TQFTs — a topological field theory
    is a symmetric monoidal functor from a cobordism category, a witness of U42's monoidal content and
    U52's physics.
  - Territory: `Domain/Mathematics/Algebra/` (A∞/L∞ beside Homology/U45) and
    `Domain/Mathematics/Categories/` (enriched, Morita, TQFT), composing the chain-complex (U4), Lie (U12),
    monoidal (U42), module (U1) and category (U3) content.
  - Done when: an A∞-algebra's higher associativity holds to the stated order and a mutation that breaks
    the first nontrivial homotopy is killed; an L∞-algebra's higher Jacobi holds to the stated order and a
    mutation is killed; an enriched category's composition is a morphism in the enriching category and a
    mutation that breaks enrichment is killed; Morita-equivalent rings have equivalent module categories on
    a small example; a TQFT's functor preserves the monoidal structure and a mutation that breaks it is
    killed.
  - Must not: reimplement the chain-complex, Lie, monoidal, module, or category machinery (these weaken or
    reduce to them); build the (∞,1)-forms (the ∞-completion note's side, modeled not computed); claim
    Morita or TQFT facts beyond the finite/computable witnesses.

- **U56. Higher dimensional algebra — 2-categories, bicategories, and double categories — DONE** (`1b22339c6`).
  - Change: add the dimension-up step, distinct from U55's weakness direction. A 2-category — objects,
    1-morphisms, and 2-morphisms with the interchange law; a bicategory — the weak form (associativity and
    identity only up to coherent isomorphism, the pentagonator); a double category — two kinds of
    1-morphisms (horizontal and vertical) plus 2-cells. The key reduction ties it to U42: a monoidal
    category is a one-object bicategory, so DSA's monoidal content is already a 2-categorical witness, made
    explicit here.
  - Territory: `Domain/Mathematics/Categories/` (beside U3 and U42), composing the category (U3) and
    monoidal (U42) content; the n-/ω-/∞-categorical ends stay in the ∞-completion note's modeled register.
  - Done when: a strict 2-category's interchange law holds and a mutation that breaks it is killed; a
    bicategory's pentagonator coherence holds and a mutation that breaks it is killed; a double category's
    horizontal and vertical compositions agree on a small example; the monoidal-category-as-one-object-
    bicategory correspondence is witnessed and a mutation that breaks it is killed.
  - Must not: reimplement the category or monoidal machinery (U3/U42 — these compose them); build the
    (∞,n)-categorical or ω-categorical forms (the ∞-completion note's side, modeled not computed); conflate
    the dimension direction (2-categories) with the weakness direction (U55's A∞/L∞).

The fields named here are sources of concepts, not units of the lattice: a concept's place is the
structural relationship it bears to the algebraic core — what it refines, composes, represents or
reduces to — and a field is only where the concept was found, like a citation. The relationships, not
the fields, are the organization (§21.4's kinds are the taxonomy). The higher content collapses onto a
few structural threads, each anchored in the lattice already; a field below is listed only as provenance
for the thread it feeds.

- **The chain-complex spine (U4/U41).** A chain complex is a graded module with d² = 0; homology is its
  ker/im, computed by Smith normal form. Provenance: homological algebra, algebraic topology, persistent
  homology, algebraic number theory.
- **The derived refinement (U45).** A dg-algebra is a chain complex with a compatible multiplication —
  the ring lattice (U1) enriched over the chain-complex spine; Tor/Ext are the derived functors of
  Hom/⊗. Provenance: homological algebra, derived geometry, derived algebraic geometry, derived
  noncommutative geometry, deformation theory (Hochschild cohomology as Ext).
- **The nerve thread (U47).** The nerve is a functor from a category (U3) to a simplicial set, whose
  chain complex is U4/U41 — one composition, category → simplicial set → chain complex → homology.
  Provenance: simplicial homotopy theory, higher category theory, algebraic topology.
- **The operad generalization (U46).** An operad generalizes the monoid and the Lawvere theory (U36): an
  algebra over the associative operad is a monoid, over the Lie operad a Lie algebra. Provenance: operad
  theory, universal algebra, categorical algebra.
- **The Grothendieck group (U16).** The universal abelian group of a commutative monoid; the Euler
  characteristic, K₀ and the Fredholm index are this one construction witnessed in different settings.
  Provenance: K-theory, index theory, homotopy theory (Bott periodicity is its stable form).
- **The ∞-completion (modeled).** The (∞,1)-category is the weak-Kan simplicial set (U47); the higher
  topos its refinement by finite limits and a subobject classifier; higher geometry its stack-as-presheaf
  reading; the (∞,1)-operad, (∞,1)-monad and (∞,1)-algebraic theory are the ∞-forms of U46, U42 and U36;
  higher algebra the ∞-form of U1. Each a documented refinement, no finite engine.
- **The stabilization (modeled).** Stable homotopy is the Freudenthal/Bott bridge from U30's π₀, π₁ to
  U16's K-theory; chromatic, p-adic, rational, equivariant, parameterized and proper homotopy are
  coefficient and group refinements of the same spine. Documented, not computed.
- **The geometric realization (modeled).** Geometric realization and the homotopy hypothesis bridge
  U47's simplicial sets to U30's spaces; geometric and synthetic homotopy type theory are the
  internal-language reading of that bridge, rooted in U30's univalence-as-substitutability. Documented.

The foundations and analysis fields are the same story inverted: each names concepts already placed in
the lattice by their relationships, never by the field, so each is a provenance note or an alias, not a
new unit. Type theory is the type-as-carrier vocabulary of the "Types and categories" objective, its
finite side U30's homotopy-type shadow and U36's Lawvere theories; categorical algebra is algebra over a
category, U1 joined to U3; real analysis is the completeness law on the ordered and normed line (the
`ExtendedReals` witness and the normed/Banach line); complex analysis's finite content is U7's
characters; operator and spectral theory are U14's graph-Laplacian spectrum and the C*/von Neumann
algebras; algebraic topology is the chain-complex and nerve threads' provenance; algebraic geometry is
U28's incidence and projective structures, U44's curves and U50's deformation, with universal algebraic
geometry and Diophantine geometry as its over-varieties and Diophantine side; set-theoretic topology is
the `Surfaces/` folder and U29's discrete geometry, differential topology the manifold objective plus
U49's Morse matching, and topological homotopy theory the geometric-realization thread's classical
reading; set theory is the `SetTheory/` folder's `Ordinal`/`Cardinal`/`Forcing` contracts with U34's
ordinal notations, the named axiom systems (ZFC, NBG, MK, TG, KP, Rieger–Bernays) being provenance for
that one contract chain, inner-model and large-cardinal content the part of U34 left modeled, and
constructive, algebraic and comparative set theory the topos and forcing threads; proof theory is U33's
cut elimination and normalization (structural proof theory its alias); model theory is U32's
satisfaction (stability theory its classification branch); recursion theory is U26's computability
(descriptive set theory its hierarchy); enumerative and algebraic combinatorics are U40's species and
cycle indices; geometric algebra is U19's Clifford algebra; geometric information theory is U20's
information geometry; stochastic analysis is the SDE/Itô contracts of the "Later" note. A field that
names no concept beyond an existing item is an alias, recorded as such in the concept index, never a
second unit.

### Program V: the layout's real primitives — contract, witness, interpretation, computation (2026-12-22)

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#program-v-the-layouts-real-primitives--contract-witness-interpretation-computation-2026-12-22).

Origin and decision record. The owner's review of 2026-12-22 (the same note that opened Program T and
Program U) asked whether the sequences/graphs, DataStructures/Algorithms and mathematics/algorithm
separations are fundamental or a product of the design, with modularity, specialization and
compile-time composition the driving factors — and whether a *type* ("types of types") is the more
interesting carrier than a noun like "set" or "category". Programs T and U already adopt the answer for
the first two separations: a structure is a carrier (type) plus operations plus laws, related to other
structures by *witness* adapters, never by a second copy or a subtype arrow; "sequence" is a derived
concept and unary arity a capability (T); the algebraic structures are a refinement/composition lattice
of interfaces, witnesses and engines (U). This programme records what that answer implies for the two
remaining questions — a type as a structural carrier, and the mathematics/algorithm boundary — and the
one concrete gap the review exposed in the lattice already built.

The review's conclusion. The layout's real primitives are four, not the two top-level nouns
`DataStructures/` and `Algorithms/`:

- **Contract** — an interface plus operations, laws and cost obligations; depth is strength of guarantee.
- **Witness / representation** — a type that satisfies a contract: storage identity plus the adapter
  structs that expose each capability. One storage witnesses several contracts (a linked node's forward
  link as `ITrySuccessor` and its traversal as a sequence; a group as the one-object category; a
  simplicial complex as a chain complex). This is already the model of `MonoidCategory`,
  `GraphPathCategory`, `ReversedSuccessors`, `SuccessorsAsPredecessors` and `LinkedSuccessors`.
- **Interpretation** — X-as-Y, a witness declared by `RepresentsAttribute` (§21.4), not a subtype arrow
  and not a folder nesting.
- **Computation** — a generic static over the weakest contract it needs, specialized where a stronger
  promise removes machinery.

A "type of type" is the same mechanism: C# types already carry structure — a contract is a kind over a
carrier, a witness is a type implementing it, a refinement is interface extension, a closed generic
instantiation is a compile-time configuration. No separate type-theoretic meta-layer is added.

Three consequences follow; V2 was an open decision and is now ruled (owner, 2026-12-22):

- **V1. The multiplicative role is missing from the algebra lattice.** `IRing`/`IField` carry
  multiplication as hardwired members (`Multiply`, `One`, `MultiplicativeInverse`), so a ring's
  multiplicative monoid and a field's nonzero multiplicative group are not witnesses of
  `IMonoid`/`IGroup`, and no monoid-generic engine (`Scan`, powers, folds) runs over them. The lattice
  is currently "additive abelian group plus hardwired multiplicative methods", not "additive group ×
  multiplicative monoid with a distributivity law".
- **V2. The mathematics contract/engine split across `Domain/Mathematics/` and `Algorithms/` is the
  flaky boundary the review named.** The same subjects sit in both trees and read both directions
  (`PrimeField` in Domain reads `Algorithms.NumberTheory`; `StabilizerChain` in Algorithms reads the
  Domain permutation folder; `NormalFormGames` in Domain reads `Algorithms.Convexity`). Program U's
  items currently prescribe the split — contract in `Domain/Mathematics/...`, engine in `Algorithms/`
  — so changing it re-routes an in-flight programme. Ruled (owner, 2026-12-22): the hybrid — one
  structural tree; a contract's role (capability or object) is declared, not foldered, and placement
  follows usage (§13.5). The structural plan records it in full.
- **V3. The architecture guards do not state the rule.** `DepthLayoutTests`/`AlgorithmTierTests` hold
  tier depth but not "no subject duplicated across tiers" or "no folder cycle across tiers at any
  granularity", so the two-tree split went unflagged.

Items:

- **V1. Multiplicative role adapters over the ring/field lattice.**
  - Change: add `MultiplicativeMonoid<T, TStructure>` and `MultiplicativeGroup<T, TStructure>` role
    adapters that re-present `IRing`'s `Multiply`/`One` (and `IField`'s `MultiplicativeInverse`) as
    `IMonoid<T>`/`IGroup<T>` witnesses, with `ICommutativeRing`/`IField` re-witnessing the commutative
    refinements. A ring is then the composition of its additive `IAbelianGroup` and its multiplicative
    monoid, with distributivity the checked law joining them — no member names change. The
    multiplicative group's inverse domain is the nonzero elements, stated by the witness as
    `PrimeField` states its own domain.
  - Territory: `Operations/Semirings/Rings/` and the law suite.
  - Done when: the multiplicative monoid of a field satisfies `IMonoid`'s laws and its nonzero
    multiplicative group `IGroup`'s; a monoid-generic engine (`Scan`) runs over a field's
    multiplication; a mutation of the distributivity law is killed.
  - Must not: rename `Multiply`/`One`/`MultiplicativeInverse` or change `IRing`/`IField` semantics;
    give a ring's multiplication an inverse it does not have; add a meta-"type of types" layer.

- **V2. The mathematics contract/engine boundary — ruled (owner, 2026-12-22): the hybrid.**
  - Decision: one structural tree; a contract is a contract whether it is `ISuccessors`, `IMonoid` or
    `ILinearCode`, and what distinguishes them is a declared *role*, not a folder and not a kind. The
    role and the placement, in the structural plan's terms:
    - a **Value witness** contract is a strategy-surface dimension (§21.10) — composable, a zero-cost
      struct witness — and files where it is used, tier 1 if tier 1 composes it;
    - a **Reference object** contract is the domain a computation runs in (a code, a distribution) — computed
      *over* by an engine, a virtual-dispatch interface fine there — and files beside its engine;
    - a **witness** hardwired to one representation files beside the contract it satisfies;
    - an **engine** files beside the weakest contract it computes over, dissolving the mirrored
      `Algorithms/X` subject folders;
    - an **engine** generic over a *DSA capability* stays in `Algorithms/` under the DSA shape it needs
      (the Cayley graph over `ISuccessors`, the graph Laplacian over `ISuccessors`).
  - Why: DataStructures already parameterizes over the math contracts (`FenwickTree` over
    `IAbelianGroup`, `SegmentTree` over `IMonoid`), so math contracts are already the DSA capability
    layer; the flaky part was only the contract/engine split and the subject filing. The three axes
    (§2) are DSA-shaped, and math's laws and DSA's topology are the same axis — the obligations a
    consumer may assume — so one placement rule serves both.
  - Re-routes: every Program U item that names a split territory ("`Domain/.../` (the contracts) and
    `Algorithms/` (the engines)") becomes "the contracts and the engines in one structural tree" — U5,
    U6, U9, U10, U21, U45, U50 and the rest. The engine lands beside the contract it requires.
  - Must not: file a contract by subject or field (the role is declared, the field is provenance); move
    a DSA-capability engine out of `Algorithms/`.

- **V3. Generalize the layout guards to state the rule.**
  - Change: extend `DepthLayoutTests`/`AlgorithmTierTests` so that (a) no subject or field name is a
    folder — contracts file by structural relationship (depth = composition, siblings independent),
    and no contract is duplicated across the `Domain/Mathematics/` and `Algorithms/` trees; (b) no
    folder reads itself back through another tier at any granularity; (c) every cross-structure
    relation is a declared witness, not an undeclared adapter. The assertions are written to hold the
    V2 rule.
  - Territory: the architecture test files under `DSAExperimentation.Tests`.
  - Done when: the guards pass on the current tree under the V2 ruling, and fail on a deliberately
    introduced duplicate subject, cross-tier folder cycle, or undeclared adapter.
  - Must not: change tier numbers or renumber sections; judge correctness instead of placement.

- **V4. Execute the boundary: the structural tree.**
  - Change: reword ARCHITECTURE §2, §13.3, §13.5 and §17.2 to state the V2 rule (the hybrid); file each
    math contract, witness and engine by role and structural relationship — an engine beside the
    contract it computes over (`FiniteChainHomology`/`SimplicialHomology`/`ModularLinearSystem`/
    `ResidueRingLinearSystem` beside `Homology/`; `ModularInverse`/`GcdOperation` beside the ring and
    field contracts; `StabilizerChain` beside the permutation groups; `SimplexSolver` beside
    `Convexity/`; `PolynomialFactorization` beside `Polynomials/`; `SyndromeDecoder` beside `Codes/`; the
    probability engines beside `Probability/`), fix the misplaced witnesses that compose an engine
    (`PrimeField`), and delete the mirrored `Algorithms/X` subject folders left empty.
  - Territory: the moved files, their test mirror folders, ARCHITECTURE §2/§13.3/§13.5/§17.2, and the
    Learning concept declarations affected by the moves.
  - Done when: no field name survives as a folder; V3's guards pass; the build and all suites stay
    green; the concept index is regenerated and consistent.
  - Must not: change tier numbers or section numbers; move a DSA-capability engine out of `Algorithms/`;
    file a contract by subject or field.

Order: V1 lands first (orthogonal to the boundary); V2 is the recorded rule; V4 applies it and V3's
guards hold the result — V3 and V4 land together, after V1.

**The structural organization of the repository — one contract for DSA and mathematics (owner, 2026-12-22; plan, not yet implemented; supersedes the field-organized move above).**

The field list is a list of *sources*, not units. The five rules below organize the whole repository —
`DataStructures/`, `Algorithms/` and the mathematics together — so the math/DSA split dissolves: a
capability is a capability, whether it is `ISuccessors` or `IMonoid`. `DataStructures/` already follows
the rules by shape (`Graphs/Dags/Trees` is a refinement chain); mathematics follows them by refinement
and composition. The rules are one set; they differ for DSA and mathematics only where a structural
requirement genuinely differs, and no such difference has appeared — both are "operations + laws +
cost" contracts (§8). The deeper relationship this makes visible: a data structure is a mathematical
structure — a carrier plus operations plus laws — and an algorithm is a morphism over one (a fold is a
catamorphism, a shortest-path search a computation in a weighted category). `IMonoid` and `ISuccessors`
are the same kind of entity, so they file together; "mathematics" is a provenance tag, not a third
subject beside data structures and algorithms. Seven rules:

1. **Depth = composition.** Deeper means more composed. A refinement is the special case "parent plus
   one more law or structure", so a refinement chain nests; a composition (a ring = additive abelian
   group × multiplicative monoid + distributivity) sits at the depth of its deepest part.
2. **Siblings = independent concerns.** Folders at the same depth are separate axes; they meet only
   through a deeper node that composes them.
3. **Contract → implementers.** A contract with several satisfying implementations puts the interface
   at one level and a folder for it holding the concrete implementers (the `PriorityQueues` /
   `MinHeapOrder` shape).
4. **Field = provenance.** A field name is a source tag in the concept index, never a folder.
   `DataStructures/`'s existing names (`Graphs`, `Trees`, `Heaps`) are structural shapes, not fields,
   so they stay; the math field names (`NumberTheory`, `Geometry`) go.
5. **One primary home per storage.** A concrete type satisfying several independent contracts files
   once, under its defining contract (tie-broken by the strongest guarantee); every other contract it
   satisfies is a witness/role adapter at that contract's node, declared by `RepresentsAttribute` —
   never a second placement.
6. **Empirical vs structural.** A property that is necessary (provable from the structure's axioms) is
   structural and files in the five primitives as a contract, witness, engine or law. A property that
   is contingent (measured, could be otherwise) is empirical and files in a separate empirical
   register. The link "the world is-as this structure" is a declared interpretation, never a folder.
7. **Tree is the primary spine; alternatives are declared relationships.** The folder tree carries
   refinement (depth) and composition (a deeper node) and one primary home per storage (rule 5). Every
   alternative implementation, representation, foundation and duality is a declared §21.10 relationship
   (`Refinement`, `Representation`, `Composition`, `Reduction`, `AlternativeImplementation`,
   `EquivalentTo`, `DualOf`), never a second folder and never a forced nesting.

Foundations are co-fundamental: sets, categories, types, and computation (λ-calculus, Turing machines,
grammars) ground one another, so none is primary. Each is a sibling root, linked by declared mutual
interpretations (`SetAsDiscreteCategory`, `CategoryAsSets`, `LambdaAsTuringMachine`), and the
Church–Turing thesis is a documented law (`EquivalentTo`). Rule 5's primary home does not apply among
the foundations — they form an equivalence cycle, which the tree refuses to draw and the concept index
does.

Worked example — the algebraic structures:

```text
Algebra/
  Semigroup/            ISemigroup
    Monoid/             IMonoid : ISemigroup         (+identity)
      Group/            IGroup : IMonoid             (+inverse)
        AbelianGroup/   IAbelianGroup : IGroup       (+commutative)
  Ring/                 IRing = AbelianGroup × Monoid + distributivity   ← composition
    CommutativeRing/    ICommutativeRing : IRing
      Field/            IField : ICommutativeRing    (+multiplicative inverse)
  Module/               IModule = AbelianGroup + scalar action
    VectorSpace/        IVectorSpace : IModule over a field
  Lattice/              ILattice
    DistributiveLattice/  IDistributiveLattice : ILattice
      BooleanAlgebra/     IBooleanAlgebra : IDistributiveLattice
      HeytingAlgebra/     IHeytingAlgebra : IDistributiveLattice
```

Filing recipe, per type:

- **Contract** → the lattice node (refinement/composition depth).
- **Witness** → the implementer folder of the contract it satisfies.
- **Engine** → beside the weakest contract it computes over (`GcdOperation` beside the integer
  contract, `ResidueRingLinearSystem` beside `IPrimeModulus`, `StabilizerChain` beside `Permutation`).
- **Fact** → beside the structure it describes (`Primes` beside the integer structure,
  `EuclideanPlane` beside the flat-space structure).
- **Field name** → a provenance tag in the concept index only.

Multi-contract storages (rule 5):

| Storage | Defining contract (home) | Other contracts (role adapters) |
| --- | --- | --- |
| `ℤ/nℤ` (`PrimeField`) | `IField` + finite → `Field/` | additive `IAbelianGroup`, nonzero `IGroup` via `AdditiveGroup`/`MultiplicativeGroup` (V1) |
| a Boolean algebra | `IBooleanAlgebra` → `BooleanAlgebra/` | the Boolean `IRing` role (a witness); `IDistributiveLattice` inherited by refinement |
| a simplicial complex | `ISimplicialSet` → `Simplicial/` | `IChainComplex` via `ChainComplexFromSimplicial` at `ChainComplex/` |
| a `Permutation` | the symmetric group's element → `SymmetricGroup/` | the bijection role (an interpretation) |
| `ℤ` | its Euclidean-domain contract | additive `IAbelianGroup`, multiplicative `IMonoid`, `ITotalOrder` — all adapters |

Each node therefore holds four registers: its contract (interface + laws), its direct implementers,
its engines, and its incoming role adapters (other storages re-presented as this contract).

Current content. Each current `Domain/Mathematics/<field>/` and `Algorithms/<field>/` folder dissolves
into the lattice by the recipe; no field name survives as a folder. The eleven `Algorithms/X` folders
(`NumberTheory`, `Geometry`, `LinearAlgebra`, `PermutationGroups`, `Convexity`, `Algebra`, `Codes`,
`Complexity`, `Computability`, `Probability`, `FixedPoints`) dissolve first — their files land at the
contract nodes, not in subject folders.

**Ruled (owner, 2026-12-22): the hybrid — one structural tree, declared roles.** A contract is a
contract, whether it is `ISuccessors`, `IMonoid` or `ILinearCode`; what distinguishes them is a
declared *role*, not a folder and not a kind:

- **Value witness** — a strategy-surface dimension (§21.10): the algebra/access/topology axis a generic
  template specializes over. Composable into other structures; its witness is a struct
  (`where TMonoid : struct, IMonoid<T>`) so the compiler erases it — the swap-in layer L6/L9 measure.
- **Reference object** — the domain a computation runs in (§21.2's semantic configuration, §17.6's
  world-fact): a code, a distribution, a chain complex. Computed *over* by an engine, not composed
  into a generic structure; a virtual-dispatch interface is fine there.

The role is declared (like `RepresentsAttribute`), never a folder nesting. Physical placement follows
usage (§13.5 — tier 1 if tier 1 composes it, tier 2/3 if only engines consume it); the zero-cost
discipline is enforced at the witness, where it already is today (`IHeapOrder`, `LinkedSuccessors`). A
guard extends the §21.10 completeness test: every declared dimension is a value-witness contract and
every value-witness contract is a declared dimension. This supersedes the earlier "capability-shaped
contracts join the capability layer" reading.

Confirmed (owner, 2026-12-22):

1. **Engine placement** — beside the contract it computes over; no parallel `Engines/` mirror.
2. **Composition depth** — a composition sits at the depth of its deepest part.
3. **Facts/world-knowledge** — structural facts (theorems, laws) file beside the structure they
   describe; empirical facts (constants, configurations, instantiation claims) stay in an empirical
   register (rule 6).
4. **Implementer shape** — the `PriorityQueues` sibling-witness shape: interface at one level, a
   folder of implementers within.

**Ruled (owner, 2026-12-22): placement by primary strategy-surface dimension.** The five primitives are not a
partition — they are projections of one categorical structure, and a structure can satisfy several at once (a
Boolean algebra is a lattice *and* an algebra; a topological group is a group *and* a space). Placement is decided
by the structure's declared strategy surface (§21.10), not by subject:

1. **Every contract a structure satisfies is a declared dimension** of its strategy surface — the same dimensions
   the DSA side already names (`IMonoid` = algebra, `IParentStep` = arity/topology, an access contract = access).
   `IBooleanAlgebra` declares an *order* dimension (`ILattice`) and an *algebra* dimension; a norm declares a
   *metric/quantity* dimension.
2. **The primary dimension names the primitive.** `IBooleanAlgebra` → Relation (its primary dimension is a
   complemented-distributive *lattice*); a norm → Measure (quantity), not Topology; a topological group's primary
   is Algebra/Group with Topology as a declared adapter.
3. **Every secondary dimension is a concept-index edge, not a second folder** — rule 5's "one primary home, the
   other axes as declared adapters," restated as strategy-surface dimensions; N21 makes the coincidence of declared
   dimensions and placement checkable.
4. **The surface test splits structure from computation.** A contract (has a surface) lives in a primitive, placed
   by its primary dimension; an engine (no surface — it computes *over* a contract) is not a structure and files in
   `Algorithms/` beside the weakest contract it computes over (§17.6c). `ConvexHull`, `Delaunay` and `SimplexSolver`
   have no surface to declare, so their presence under `Topology/` is the subject-filed residue this rule removes;
   the *structure* side of geometry (homotopy, sheaves, manifolds) stays because it declares a topology dimension.

Worked corrections to settle when V4 executes this (two real corrections, two non-issues): `Relation/IBooleanAlgebra.cs`
+ `IHeytingAlgebra.cs` are lattices first, so they stay in Relation and *declare* the secondary algebra dimension — a
`represents`/`composes` edge to the algebra lattice, not a move; `Topology/ConvexHull.cs` + `Delaunay.cs` +
`SimplexSolver.cs` are engines with no surface, so they move to `Algorithms/` beside the geometry contract they
compute over (§17.6c). `Topology/LpNorm.cs` + `AngleUnits.cs` and `Category/ITuringMachine.cs` +
`KolmogorovComplexity.cs` are not violations — the re-route annex files Metric under Topology (a norm is a metric,
not a probability measure) and Computation under Category (a machine is states-as-arrows), so they stay.

**Ruled (owner, 2026-12-22): folder organization — the spine is edges, composition nests, engines leave.** The
re-route annex gives each primitive a refinement→composition spine, but the spine is declared data, not folder
depth:

1. **The refinement spine stays in the interfaces and the concept index, not folders.** `Semigroup→Monoid→Group→…→
   Ring→Field` and `Metric→Manifold→Riemannian` are already one type-parameter relation in the code (`IMonoid :
   ISemigroup`, `IRing : IGroup`) plus `specializes`/`composes` edges in the concept index; re-filing them as nested
   folders adds depth without adding legibility (N55).
2. **Only composition earns a sub-folder** — a structure built by composing two others (a manifold = topology +
   smooth structure, a topological group = group + topology) nests at the depth of its deepest part, per N54. Pure
   refinement does not nest.
3. **Engines leave** — a computation over a contract has no surface and files in `Algorithms/` beside the weakest
   contract it computes over (N105, §17.6c); it never sits inside a structure primitive.

The result is a legible tree: five flat primitive roots, sub-folders only where composition earns them, the
refinement spine carried by the interfaces and the concept index, and the engines in `Algorithms/`.

**Ruled (owner, 2026-12-23): files and type names are structural, never subject-named.** The five primitive
roots are structural (carrier + relation / operations / measure / opens / arrows), but a *file* inside a primitive
is still named for what it is structurally, not for the academic subject it came from. Four axes decide every
name and every placement, and a subject name is none of them:

1. **Composition** — a structure built by composing two others nests at the depth of its deepest part (N54).
2. **Extension / refinement** — a structure that refines or extends another rides the interface inheritance and
   the concept-index `specializes`/`extends` edge; it does not force a folder or a subject-named file (N52/N55).
3. **Orthogonality** — independent axes are siblings; they meet only at the deeper node that composes them (N22).
4. **Responsibility** — a file holds one responsibility: one contract, one witness, one engine, or one
   interpretation. Its name is that primary type's name (the `file-name-matches-declared-type` / N57
   one-subject-per-file form); a file holding a grab-bag of one subject's assorted facts is the defect.

An academic subject name — `PhilosophicalLogics`, `QuantumFoundations`, `MonteCarlo`, `FormalOntology`,
`FiniteModelTheory`, `ArithmeticalHierarchy`, `ZeroKnowledge`, `SubstructuralLogic`, `ComputationalEpistemology` —
is provenance in the concept index, never a folder, a file name, or a type name. Its content files by role: the
deontic/doxastic/dynamic/temporal/counterfactual/conditional logics are Kripke-frame witnesses over
`Relation/KripkeSemantics`; the substructural spectrum is a monoidal-category witness (Algebra/Category); default
and defeasible logic is fixed-point semantics over `Relation/AscendingFixedPoint`; the fuzzy family is U37's
MV-algebra; stabilizer codes, Shor and teleportation are witnesses over the Algebra representation node (U52/U48);
Monte Carlo is a Measure sampler; Arrow's theorem is a `Relation/Preference` witness; formal ontology is a
formal-concept lattice over Relation; finite model theory is Relation/model theory; zero-knowledge and the
arithmetical hierarchy are Category/complexity witnesses. Each is a file named for its primary type beside the
contract it witnesses or computes over — not a subject folder.

**Refined (owner, 2026-12-23): a name stays when it is the name of the structure itself.** `TemporalLogic`,
`DynamicLogic` or `DescriptionLogic` names a language with its operators or its decision procedure, which is the
structure; `Finance`, `ModelTheory` or `BayesianEpistemology` names only the field the content came from, and goes.
`ProgramVLayoutTests` holds file and top-level type names in the mathematics tree to this, with the kept names
declared there.

**V4 follow-up corrections — executable (owner, 2026-12-22).** The placement ruling's two real corrections, with
the mechanism settled:

1. `Topology/ConvexHull.cs`, `Topology/Delaunay.cs`, `Topology/SimplexSolver.cs` → move to a new
   `Relations/Spaces/` folder (subject-named, matching `Relations/Maps/Assignments` and `Relations/Orders/Schedules`);
   update each file's namespace to `DSAExperimentation.Algorithms.Geometry`, the layout guards' paths, and any
   references. Pure re-location — no semantics change.
2. `Relation/IBooleanAlgebra.cs` + `Relation/IHeytingAlgebra.cs` → stay in Relation; add a `[Represents(...)]` (or a
   `// algebra-dimension:` header line) declaring the algebraic reading (a Boolean algebra as an idempotent
   commutative ring, a Heyting algebra as its intuitionistic variant). Declaration, not a move.

Both must keep the law suites and the full test run green — they are re-location + declaration only.

**V4 re-route annex — the five primitives and the field re-route table.**

The roots are the five genuinely-independent ways of adding structure to a carrier, named by the
primitive, not the field; every other subject is a refinement, composition or provenance under one of
them:

| Primitive | Shape | Spine (refinement → composition) |
| --- | --- | --- |
| `Relation/` | carrier + relation | PartialOrder→TotalOrder; Ordinal; GaloisConnection; fixed point; complete lattice |
| `Algebra/` | carrier + operations | Semigroup→Monoid→Group→AbelianGroup; Ring→Field; Module→VectorSpace; Lattice→Boolean/Heyting; Lie, Clifford, Hopf, Polynomial, Dirichlet, Grothendieck, chain complex, operad, A∞/L∞ |
| `Measure/` | carrier + measure | Measure→Distribution→Markov→Martingale; Entropy; StatisticalExperiment; InformationGeometry |
| `Topology/` | carrier + opens/geometry | Metric→Manifold→Riemannian; Affine→Projective; Symplectic; Incidence; Matroid; Polytope/Voronoi; SimplicialSet; Homotopy; Sheaf/Locale |
| `Category/` | objects + morphisms | Category→Functor→NatTrans→Adjunction; Monad; Lawvere theory; 2-category; enriched; species |

The former "kinds" that were not actually independent dissolve: **Computation** → Category (a machine
is states-with-transitions-as-arrows, a reduction an arrow between problems) plus Relation (the
complexity hierarchy is an order); **Logic** → Algebra (Boolean/Heyting/relation/cylindric algebras)
plus Relation (formula/satisfaction/proof/provability, the inference relation, the connectives an
Algebra adapter); **Order** was Relation specialized; **Space** was Topology.

Compositions get rule 5 applied — one primary home, the other axes as declared adapters, never copies:

| Composition | Primary home | Adapter(s) |
| --- | --- | --- |
| ordered group | Algebra/Group | Relation (the order) |
| topological group | Algebra/Group | Topology |
| Haar measure | Measure | Algebra (the group) |
| ℝ | Algebra/Field | Relation (order) + Topology (completeness) |
| convex set | Topology | Relation (the order) |
| normal-form game | Algebra (payoffs) | Relation (dominance) + Measure (mixed strategies) |

The U-item territories re-route as follows (the W items are already filed structurally, by
shape/computation, and need no re-route):

| Filed today under | Primary primitive + home | Adapters |
| --- | --- | --- |
| `Algebra/*` (U1, U2, U4, U7, U10–U13, U16, U17, U19, U31, U37, U43–U46, U50, U55) | **Algebra** — the node it refines (Dirichlet→Ring, Grothendieck→Group, NumberFields/Elliptic→Field, Harmonic→the character node) | a ring's multiplicative monoid (Algebra × Algebra) |
| `Order/` (U8), `Algebra/Lattices/` (U2, U9) | **Relation** — PartialOrder→TotalOrder; complete lattice | — |
| `Categories/` (U3, U36, U42, U47, U56) | **Category** | a category's underlying graph = Relation |
| `Homology/` (U4, U41, U45, U50) | **Algebra** — the chain-complex spine | — |
| `Homotopy/` (U30, U48, U49) | **Topology** — homotopy | Algebra (the chain-complex engine) |
| `Codes/` (U5) | **Algebra** — VectorSpace (`ILinearCode`) | Measure (entropy) |
| `Probability/` (U6, U15, U20, U22), `Measure/` (U39) | **Measure** | — |
| `Convexity/` (U21) | **Topology** | Relation |
| `GameTheory/` (U23) | **Algebra** (payoffs) | Relation + Measure |
| `Economics/` (U24) | **Relation** (preference) | Algebra (utility) + Topology (convex) |
| `Geometry/` (U28, U29, U53, U54), `Topology/`, `Differential/` (U51) | **Topology** — affine/projective/symplectic/incidence/matroid/polytope/manifold/Riemannian/locale | Algebra (the vector space it acts on) |
| `Science/Physics/` (U52) | structural part → **Algebra** (gauge/Lie groups, Hilbert space) + **Category** (TQFT); empirical part → the empirical register | the theory → a declared witness (interpretation) |
| `SetTheory/` (U34, U38) | **Relation** — Ordinal (well-order) | Algebra (cardinal arithmetic); forcing's Boolean side = Algebra |
| `ModelTheory/` (U32), `ProofTheory/` (U33), `Logic/Provability/` (U35) | **Relation** — satisfaction / inference / accessibility | Algebra (the signature's operations, the connectives) |
| `Combinatorics/` (U40, U53) | **Category** — species | Algebra (cycle index); matroid → Topology |
| `Computability/` (U26) | **Category** — machine (transitions = arrows) | — |
| `Complexity/` (U27) | **Category** — reduction (arrow between problems) | Relation (the hierarchy) |
| `Relations/Graphs/` (U14, U18), `Relations/Graphs/Automata/` (U25) | stay — DSA-capability engines / the existing automata | — |

Two notes the table forces:

- The role (Value witness vs Reference object) is declared per contract, never a second tree.
- `Science/Physics/` is the test case: pure provenance — its content lands as witnesses of the existing
  Algebra/Group/Representation nodes. Accepting it proves the rule.

**The empirical register.** The split physics and engineering force: a structure's *properties*
(provable, necessary) file in the five primitives; the world's *properties* (measured, contingent)
file in a separate empirical register. The gauge group SU(3)×SU(2)×U(1) is Algebra; "the world's
strong force is SU(3)" and α ≈ 1/137 are empirical. A truss is Relation/Topology; steel's modulus is
empirical. The theory is the declared interpretation linking them ("the world is-as this structure"),
never a folder.

Migration and acceptance. Mechanical and monotonic, one contract node at a time: rewrite the namespace
to the node's path (§13.1), move the file and its tests to the mirrored `DSAExperimentation.Tests/`
path (§18.1), update consuming `using`s, no body changes. V3's guards are generalized to assert the
five rules: depth = composition, siblings independent, one primary home per storage (a storage in two
nodes only as a declared adapter), field names absent from paths. Done when the build and all suites
stay green, the guards pass on the moved tree and fail on a deliberately reintroduced violation, and
`-- index`/`-- pages`/`-- export` are regenerated with fields recorded as provenance rather than
folders.

### Program W: the unentered algorithm families — flow and matching, probabilistic structures, persistence, approximation, online (2026-12-22)

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#program-w-the-unentered-algorithm-families--flow-and-matching-probabilistic-structures-persistence-approximation-online-2026-12-22).

Origin and decision record. Surveyed xvpe's `collections` and `algorithms` crate families
(`crates/foundations/data/collections/xvpe-collections-*` and `…/algorithms/xvpe-algorithms-*`)
against DSA's tree, at the owner's request, to see what is worth carrying over. The finding: on the
classical sequential side DSA is already the more complete library (heaps, tries, segment/Fenwick,
suffix structures, disjoint sets, DP, search and game-search are richer here than in xvpe), so the
valuable material is **whole families DSA has never entered**, not better versions of what it has.
Each family's worth is its capability/law decomposition, not its Rust: xvpe's idiom — a trait plus N
strategy impls per crate — maps onto DSA's capability-first checklist (§5), semantic-variation-as-
strategy versus implementation-variation-as-representation (§21.2), and placement by axis (§13), and
every port below is expressed that way rather than as a translation of a Rust trait. The gaps were
confirmed empty by name in the library before being recorded. The families, in priority order:

- **W1. Max-flow, min-cut and matching — DONE** (`08558a43e`).
  - Change: add `IMaxFlow` (operations: augment along a residual path, report the residual graph;
    laws: flow conservation at every internal node, the capacity bound, and the max-flow/min-cut
    duality); strategy surface with Dinic, Edmonds-Karp and push-relabel as semantic variation; a
    `MinCut` witness that *reduces to* max-flow (a §21.4 relationship, not a new contract). Add
    `IMatching` (bipartite Kuhn/Hopcroft-Karp, weighted Hungarian/Jonker-Volgenant, general blossom)
    and stable marriage (Gale-Shapley) with its own stability law.
  - Territory: `Relations/Graphs/Flow/` and `Relations/Graphs/Matching/` as engines over a
    capability; the residual graph reuses the existing adjacency/compressed representations, no new
    graph representation. The Fibonacci heap (W6) is this item's decrease-key dependency, delivered
    there, not here.
  - Done when: a law suite holds conservation and the capacity bound and kills a mutation of each;
    max-flow = min-cut on small known graphs; the strategies agree with one another on shared cases;
    stable marriage yields a stable matching and a mutation of stability is killed.
  - Must not: build general LP or multicommodity flow; invent a graph representation (reuse
    adjacency/compressed); claim polynomial guarantees a strategy does not meet.

- **W2. Probabilistic membership, cardinality, frequency and quantiles — partly done** (`dcdfe2046`, `0ccb7f68e`); the quantile sketches are one shared stand-in and the count sketch is missing (see the worklist's Program W content audit).
  - Change: add `IMembershipFilter` (law: no false negatives, bounded false-positive rate) with Bloom,
    counting Bloom and cuckoo filters; `ICardinalityEstimator` (HyperLogLog); `ICountMin`/`ICountSketch`
    frequency sketches; frequent-item strategies (Misra-Gries, space-saving); `IQuantileSketch`
    (t-digest, Greenwald-Khanna, KLL); reservoir sampling as a sampling engine beside `AliasSampler`.
    State each one's accuracy as a numeric bound — the §8 complexity law written as an error/probability
    contract, which is itself the learning payoff.
  - Territory: `Relations/Maps/` for the filters and sketches (a `DataStructures/
    Probabilistic/` family only if a second shape joins it, per §13's no-shape-owns rule);
    `Products/Sequences/Sampling/` for reservoir; `Capabilities/` for the contracts once two shapes
    answer them. `Domain/Computing/Hashing` supplies the hashing.
  - Done when: each filter's one-sided law holds on a small input and a mutation (a false negative, a
    violated bound) is killed; estimates land within the stated bounds on a seeded workload; a
    strategy-swap experiment records accuracy against space with the exact set/count as the reference
    (§21.3).
  - Must not: build cryptographic hashing (reuse the deterministic hashers); promise exactness (the
    contracts are approximate by definition); claim bounds beyond what the analysis proves.

- **W3. Persistent, structural-sharing structures — partly done** (`99352247f`); the RRB vector has no relaxed size tables or concatenation (see the worklist's Program W content audit).
  - Change: add a HAMT (hash array-mapped trie) and an RRB (relaxed-radix-balanced) vector, each over
    a path-copying representation whose law is "a prior version remains valid after an update"; an
    update returns a new version that shares unmodified subtrees with the old.
  - Territory: `Relations/Maps/` for the HAMT as a map; `Products/Sequences/` for the
    RRB vector, with the law suites. Immutability is the representation itself, not a bolted-on flag.
  - Done when: the persistence law holds (update a copy, assert the old version unchanged) and a
    mutation that breaks sharing is killed; the HAMT satisfies the existing map contract on
    lookup/insert/delete; the RRB satisfies `IRandomAccessSequence` with sub-linear slice/append.
  - Must not: add transient mutability escapes; reimplement `HashMap`/`DynamicArray` where the law
    allows composition; build a full persistent-queue/treap catalogue.

- **W4. Approximation and combinatorial optimization — DONE** (`de7d592fb`).
  - Change: add exact and FPTAS knapsack, greedy set cover with its `ln n` guarantee, 2-approximate
    vertex cover via maximal matching, bin-packing heuristics (first/best/next-fit), k-center, and TSP
    via MST-double and Christofides; each states its ratio guarantee as a law ("≤ α·OPT") and is
    validated against an exact offline oracle on small instances (Held-Karp for TSP, exhaustive for
    knapsack).
  - Territory: `Algorithms/` as engines over plain inputs; the problem models (knapsack, set cover,
    TSP) follow §21.1's general-model rule, in `Domain/Mathematics/` with their solvers in
    `Algorithms/`.
  - Done when: each approximation's ratio holds on a known instance and a mutation that breaks the
    bound is caught by the oracle comparison; the FPTAS-versus-exact knapsack pair is a benchmarked
    specialization-frontier experiment (§21.2).
  - Must not: build a general ILP solver; claim a ratio where the analysis is only asymptotic; conflate
    a problem model with a LeetCode formulation.

- **W5. Online algorithms and competitive analysis — partly done** (`e0ae906d3`); the online work-function algorithm is missing, only its offline optimum shipped (see the worklist's Program W content audit).
  - Change: add paging (Belady's optimal as the offline oracle; LRU/FIFO/LFU/marking), move-to-front
    list update, ski rental (break-even and randomized), k-server (double coverage, work function), the
    secretary problem, and multiplicative-weights experts; each states its competitive ratio as the
    law, computed against the offline optimum as the oracle.
  - Territory: `Algorithms/` over the existing sequence/list machinery; the offline optima are
    reference roles (§21.3), not production paths.
  - Done when: each strategy's competitive ratio is verified against the offline optimum on seeded
    request sequences and a mutation that worsens the ratio is caught; a strategy-swap experiment
    records ratio against cost.
  - Must not: build general adversarial/regret frameworks beyond MWU; reuse the concrete
    `Transitions/Retention/Caches` eviction strategies (see W9) — paging is the abstract optimum comparison, not
    the concrete cache.

- **W6. The classic structure gaps — partly done** (`1deda0c11`, `3aa7fac2a`); the R-tree is a BVH stand-in (see the worklist's Program W content audit).
  - Change: add the Fibonacci heap (decrease-key amortization stated as the law); a B-tree (node size
    and the IO-cost model as its reason to exist, §8); an R-tree and a BVH beside the existing
    kd-tree/quadtree; a succinct rank/select bit vector and the wavelet tree that *composes* it
    (§21.4); a rope (a balanced text buffer) and a hypergraph (hyperedges over arbitrary vertex sets)
    as the two structure/topology extensions the graph and text families do not yet have.
  - Territory: `DataStructures/Graphs/Dags/Trees/Heaps/` (Fibonacci); the B-tree under a search-tree
    family; R-tree/BVH under `Relations/Spaces/` or a spatial family; the succinct
    vector and wavelet tree under `Relations/Maps/Bitwise/` or `Sequences/`; the rope
    under `Products/Sequences/Text/`; the hypergraph under `Relations/Graphs/`.
  - Done when: Fibonacci's amortized bound is asserted by an operation-count-instrumented test, not a
    timer; each structure passes a law suite and a mutation is killed; the wavelet tree's rank/select
    and the R-tree/BVH queries match a dense baseline on small inputs.
  - Must not: import a library for any of these (they are the study); claim IO-cost laws the managed
    runtime cannot honor (state them as the model, per §8).

- **W7. The classic algorithm gaps — partly done** (`acce880aa`); Smith–Waterman and edit distance are missing and Hirschberg is score-only (see the worklist's Program W content audit).
  - Change: add the sequence-alignment family (Needleman-Wunsch global, Smith-Waterman local, and
    Hirschberg's linear-space variant) plus edit distance/Levenshtein — one DP recurrence specialized
    global, local and unit-cost — and matrix-chain multiplication; centrality (betweenness, closeness,
    PageRank) and transitive closure/reduction over the graph engines.
  - Territory: `Products/Sequences/` (alignment, matrix-chain) and `Relations/Graphs/` (centrality,
    closure), reusing the existing DP machinery and graph representations.
  - Done when: alignment/matrix-chain reproduce known DP answers; centrality and closure match a dense
    baseline on small graphs; a mutation of each recurrence or definition is killed.
  - Must not: expand centrality into full network-science metrics; reimplement the DP memo/tabulation
    machinery (reuse the `Search/DynamicProgramming` tier).

- **W8. Small sharp additions — DONE** (`f49968131`, `2309087fc`).
  - Change: add Boyer-Moore majority vote, Welford's online variance, and quickselect (median-of-medians
    as a second strategy); robin-hood hashing and a sparse set as *additional representations* of the
    existing map/set contracts (§21.2); weighted interval scheduling and EDF/Hu/Coffman-Graham/HEFT
    schedulers; grid jump-point search, `Theta*` and `D* Lite` extending the existing `Grids/` pathfinding;
    and Freivalds' matrix-product verification (a randomized O(n²) check) as a worked example of a
    probabilistic correctness argument.
  - Territory: `Products/Sequences/` (majority, Welford, quickselect), `Relations/Maps/`
    (robin-hood, sparse set as representation variants), a `Transitions/Scheduling/` family (a scheduler's
    rule hands out the next task the caller never named, §17.6b), and
    `Relations/Graphs/ShortestPaths/Grids/` (JPS, `Theta*`, `D* Lite`); `Algorithms/LinearAlgebra/`
    (Freivalds).
  - Done when: each new representation satisfies the existing contract suite unchanged; majority/
    Welford/quickselect match the reference on seeded data; JPS and `Theta*` agree with the existing grid
    A* on shared cases and `D* Lite` repairs correctly after a blocked cell; Freivalds rejects a
    deliberately corrupted product with high probability on a seeded matrix.
  - Must not: change an existing contract to admit a new representation (the representation conforms,
    not the contract); reimplement the grid A* engines.
  - Corrected 2026-12-25 (Program Y): jump-point search, `Theta*` and `D* Lite` were one breadth-first loop under
    three names. They are `JumpPointSearch`, `AnyAngleSearch` and `RepairedGridDistances` now.

- **W9. The shortest-path and spanning-tree strategy surfaces — DONE** (`c15e09657`).
  - Change: DSA holds one representative for several graph families, and this item adds the strategy
    surface: contraction hierarchies (a preprocessing shortcut hierarchy with an upward/Dijkstra query —
    the one genuinely new *structure* here); Johnson's all-pairs shortest paths (reweighting plus
    Dijkstra, beside the existing Floyd-Warshall); Yen's k-shortest paths (a new capability — enumerate
    paths in nondecreasing cost); `IDA*` (iterative-deepening `A*`, composing the existing
    `DepthLimitedSearch` and heuristic pieces); bidirectional `A*`/Dijkstra (weighted, beside the
    existing unweighted `BidirectionalDistance`); and Prim's and Boruvka's minimum spanning trees
    (beside the existing Kruskal `MinimumSpanningTree`).
  - Territory: `Relations/Graphs/ShortestPaths/` (contraction hierarchies, Johnson, Yen, bidirectional,
    `IDA*`) and `Relations/Graphs/MinimumSpanningTrees/` (Prim, Boruvka), reusing the existing
    `IEdges`/`IEdgeTopology`/heuristic contracts and the priority-queue and disjoint-set primitives.
  - Done when: each strategy agrees with its existing representative on shared cases; contraction
    hierarchies return the same distances as Dijkstra on a road-like graph and the asserted shortcut
    count holds; k-shortest enumerates in nondecreasing order and a mutation that misorders is killed;
    the three MST strategies agree on forest weight.
  - Must not: change the existing single-representative contracts to admit the new strategies (the
    strategies conform, not the contract); port the road-network preprocessing as a benchmark-only
    harness (the structure itself is the study).
  - Corrected 2026-12-25 (Program Y): the contraction hierarchy added its shortcuts and then searched the whole graph from
    the source. `ContractionHierarchy` climbs from both ends now.

- **W10. Allocation and storage primitives — buddy allocator, segregated free lists, slot map — DONE** (`244410d62`).
  - Change: extend the existing `Transitions/Allocation/` family (which already has first/best/
    smallest-fit contiguous allocators, free-list and generational arenas, and segment pools) with the
    two classic allocators it lacks — a buddy allocator (powers-of-two splitting with coalescing) and
    segregated free lists (per-size-class free lists, the jemalloc/mimalloc pattern) — and add a slot
    map (a flat dense array plus a sparse index plus a free list, giving O(1) swap-remove with
    generation-checked keys), distinct from the existing generational arena.
  - Territory: `Transitions/Allocation/` (buddy, segregated) and `Relations/Maps/` (slot
    map), with the law suites.
  - Done when: the buddy allocator allocates and coalesces correctly and a mutation breaking coalescing
    is killed; segregated free lists return each request from the right size class; the slot map's
    insert/remove/lookup pass a reuse-safety test (a stale generation-checked key is rejected).
  - Must not: reimplement the existing contiguous/generational allocators (these compose or sit beside
    them); claim allocator performance without a benchmark (the laws are correctness, §8 states the cost
    model).

- **W11. The concurrency wing — deferred pending an owner decision; cache eviction — DONE** (`8d6da5957`, opened by the owner 2026-12-24).
  - Change: record, not authorize, the lock-free family found in xvpe — Treiber stack, Michael-Scott
    queue, Chase-Lev work-stealing deque, hazard pointers/RCU, and Blelloch parallel scan — as a new
    wing DSA does not have. Opening it is a cross-cutting decision (C# `Interlocked`/volatile
    discipline, a concurrency test strategy such as stress/loom-style checks where deterministic replay
    does not apply), not a routine item. Separately, cache eviction by policies that remember keys they
    gave up: ARC, LIRS, 2Q, S3-FIFO, W-TinyLFU and CLOCK-Pro in `Transitions/Retention/Caches/`, with the segmented
    LRU and CLOCK they build on.
  - Territory: a new `DataStructures/Concurrent/` (or `Mechanisms/`) family and a concurrency test
    policy; unspecified until the owner rules. Eviction: `Transitions/Retention/Caches/` and
    `Relations/Maps/KeyedSegments.cs`.
  - Done when: the owner decides whether the concurrency wing opens and at what scope; until then that
    half is a placeholder, not work. Eviction, met: each policy gives up what a slow model of its paper
    gives up on every trace, hits no more often than the best possible choice (`CacheReadings.MostHits`),
    and names only keys the cache holds under any sets, reads and removals.
  - Must not: begin implementing before the decision; port xvpe's engine plumbing (backoff/clock/
    Disruptor strategies) — only the algorithmic core would be in scope.

- **W12. The numerical-analysis wing — DONE** (`900dc20ed`, `2ef9dba35`, `c8a50a7cf`, `15a14b718`, opened by the owner 2026-12-24).
  - Change: add the applied-math/numerical wing found in xvpe's `foundations/math/`
    crates — numerical linear algebra (SVD, eigen/Arnoldi, PCA), the FFT and DSP, splines and
    interpolation, numerical ODE/PDE (Runge-Kutta, finite-difference, sparse solvers), float root-finding,
    complex-analysis numerics, and statistics estimators. The rest of the mathematics is exact and
    structural (laws hold as identities); floating-point solvers carry no such law, so their tests claim
    what ARCHITECTURE §18.6 says they may. The formula-bearing structural half (Riemannian metric/connection/curvature) is
    recorded as U51, not here.
  - Territory: `Transformations/LinearMaps/`, `Transformations/RealFunctions/`, `Transitions/VectorFields/`,
    `Transformations/ComplexFunctions/`, `Products/Sequences/{Filtering,Statistics}/`,
    `Transformations/LinearMaps/Fourier/` and `Relations/Graphs/Laplacian/GridLaplacian.cs`. None is
    under `Mechanisms/`: these are computations, with no rule of their own that a caller observes.
  - Done when: every family named above is computed by an engine whose choices are type arguments, held to
    §18.6; the library's own numerical one-offs read those engines. Met. B-splines were already in
    `CurveSurfaces`.
  - Must not: port xvpe's engine plumbing (SIMD intrinsics, texture/color utilities); take over the
    boundary other items draw with this one's name, which is empirical data and whole simulations (CFD,
    device physics, lattice gauge theory, DSGE estimation) and stays outside; claim a speed.

- **W13. Symbolic logic — terms, unification, term rewriting, and SAT solving — partly done** (`a6d36b049`); CDCL is DPLL with a different branch order (see the worklist's Program W content audit).
  - Change: add the four-layer symbolic-logic stack found in xvpe's `foundations/logic/` crates. Terms
    (a term arena, symbol table, substitution and renaming) as the `DataStructures`-side representation;
    unification — Robinson's algorithm (most-general-unifier with the occurs check) and a union-find
    unification that composes the existing `DisjointSet`/`UnionFindForest`; term rewriting (rewrite
    rules, innermost normalization) with confluence/Church-Rosser and critical pairs as the laws; and a
    SAT solver — DPLL and CDCL (clause watching, unit propagation, conflict analysis) that is sound and
    complete, a `SAT` result carrying a model and an `UNSAT` result a refutation.
  - Territory: `Algorithms/Search/Satisfiability/` (SAT, beside exact cover), `Algorithms/` for
    unification and rewriting, and `DataStructures/` for the term arena; the abstract neighbours are
    U31–U35 (`Domain/Mathematics/Logic`), which stay abstract contracts and do not absorb these engines.
  - Done when: the unifier is most general and idempotent and a mutation breaking the occurs check is
    killed; union-find unification agrees with Robinson's on shared terms; a rewrite system's
    confluence/Church-Rosser law holds on a small example and a non-confluent mutation is killed; DPLL
    and CDCL agree on shared CNF inputs and a SAT/UNSAT mismatch is killed.
  - Must not: build SMT, resolution theorem proving, or a general theorem prover (modeled, not
    computed); reimplement `DisjointSet` (union-find unification composes it); move the abstract logic
    contracts out of U31–U35.

- **W14. Mechanisms: derived state — deterministic replay and change propagation — DONE** (`c7af64398`).
  - Change: add the two general derived-state mechanisms, each the §17.6b form of a rule the caller
    observes. Deterministic replay/rollback owns a checkpoint plus an input/event log, and on divergence
    restores the checkpoint and re-simulates — state is a fold (catamorphism) of the log, determinism
    the `Domain/Computing` fact that makes rebuilding exact. Change propagation owns a dirty set over a
    DAG of computations, and on an input change re-evaluates only the dirty dependents in topological
    order — the rule the caller observes is which nodes re-run and in what order. Each is defined from
    existing DSA/math: the log is a sequence, rebuilding is the graph fold, and propagation is
    topological sort (§15) over DAG reachability.
  - Territory: `Transitions/Histories/` and `Relations/Graphs/Acyclic/` (or one `Transitions/Histories/`
    family if they share a contract), composing `Products/Sequences`, the graph fold engines, and
    `Relations/Graphs/Acyclic/Orderings`; determinism as a `Domain/Computing` fact.
  - Done when: replay rebuilds a small deterministic computation from its log and a mutation that breaks
    determinism is caught; change propagation re-evaluates exactly the dirty nodes in a valid topological
    order and a mutation that skips a dependent or re-runs an unaffected node is killed.
  - Must not: build a game-netcode rollback system or a reactive UI framework (those are hosts); reimplement
    the fold or topological-sort engines (compose them); open the concurrency wing (W11) — these are
    single-threaded mechanisms.

- **W15. Storage-engine fundamentals: the log, the LSM tree, and columnar component storage — DONE** (`1927eb484`).
  - Change: add the first-principles storage layer. A write-ahead/event log (append-only; state is rebuilt
    by folding the log — W14's replay as durability). An LSM-tree key-value store: an in-memory sorted
    memtable, on-disk sorted runs (SSTables), and compaction by k-way merge (the existing
    `MergeSort`/`MeldReadings`), with a bloom filter (W2) for run lookup — a KV store composed entirely of
    DSA primitives already in the library. Columnar component storage as the ECS first-principles core,
    not the game architecture: an entity is a generational handle (the existing arenas), components live
    in structure-of-arrays columns, an archetype partitions entities by their component set, and a query
    is a join over the columns — the representation axis (§2) made a storage lesson.
  - Territory: `DataStructures/` for the LSM parts that hold what the caller stores (memtable, runs),
    `Transitions/Histories/` for the rules the caller observes (compaction dropping superseded versions, WAL
    truncation), and `DataStructures/`/`Mechanisms/` for the SoA/archetype store; all composing existing
    arenas, sorted structures, merge sort, and W2's bloom filter.
  - Done when: the LSM store's point lookups and range scans match an in-memory map on a seeded workload
    and a compaction that loses a live version is killed; the WAL rebuilds state after a simulated crash
    and a mutation that drops a record is killed; the SoA/archetype store answers component queries
    correctly and a handle-reuse-safety mutation is killed.
  - Must not: build a query language, transactions, or concurrency control (modeled, not computed); port
    xvpe's netcode or ECS framework (those are hosts, and the ECS core here is only the storage half);
    reimplement the arena/merge/bloom primitives.

- **W16. Convex collision geometry — GJK, EPA, MPR, and sweep-and-prune — partly done** (`c2d0c7a0c`); MPR is an alias of GJK/EPA and EPA returns no contact (see the worklist's Program W content audit).
  - Change: add the canonical convex-collision algorithms beside `ConvexHull`/`Delaunay`. GJK — the
    distance between two convex shapes is the distance from the origin to their Minkowski difference,
    found by simplex descent over a support function; EPA — the expanding-polytope refinement that turns
    GJK's overlapping answer into penetration depth and contact; MPR — Minkowski portal refinement as the
    strategy alternative; and sweep-and-prune — broad-phase culling by sorting interval endpoints. The
    support function is the capability each shape witnesses, so any convex shape that supplies it gets
    distance, intersection and penetration for free (§5 step 1).
  - Territory: `Relations/Spaces/` (beside `ConvexHull`/`Delaunay`), composing the existing convex-hull
    and linear-algebra primitives; no new `DataStructures/` representation (the simplex is scratch state).
  - Done when: GJK's distance matches a schoolbook exhaustive answer on small convex polytopes and a
    mutation that breaks the Minkowski-difference descent is killed; EPA's penetration depth and contact
    agree with a reference on shared cases; MPR agrees with GJK; sweep-and-prune reports the same overlaps
    as an O(n²) baseline.
  - Must not: build continuous collision detection (CCD), a physics solver, or port xvpe's collision
    pipeline (those are hosts); reimplement `ConvexHull` (compose it); claim a penetration depth where the
    shapes are not intersecting.

- **W17. Reclamation: mark-sweep, reference counting, and generational collection — partly done** (`05fa15fbb`); the generational collector marks the whole heap and has no remembered set (see the worklist's Program W content audit).
  - Change: add reclamation as the sibling of allocation — the mechanism that *takes back* what no
    reachable path still names, where allocation hands out identities. Mark-sweep: traverse the object
    graph from the roots (the existing graph reachability and traversal engines) and drop what the
    traversal did not reach. Reference counting: an object is dropped the moment its count reaches zero —
    acyclic-exact, conservative under cycles. Generational: partition objects by age on the law that most
    objects die young, collecting the nursery first — a performance law, not a correctness law. Each is
    "drops what no caller named" over the repo's own graph/sequence machinery, never the CLR's memory.
  - Territory: `Transitions/Allocation/` (or beside `Transitions/Allocation/`), composing
    `Relations/Graphs/Connectivity`/`Traversal` for reachability and `Products/Sequences` for the
    work lists; a modeled object graph, not real memory (§17.6c).
  - Done when: mark-sweep drops exactly the unreachable and a mutation that keeps a reachable object is
    killed; reference counting frees exactly the acyclic-dead and a cycle leak is asserted as the
    documented conservatism; generational reclaims the nursery without touching the old generation on a
    seeded workload.
  - Must not: touch the machine (no CLR GC roots, no finalizers — §17.6c); reimplement reachability
    (compose the graph engines); claim generational collection is correct without the young-objects-die
    law it assumes.

- **W18. Bioinformatics structures: the Burrows–Wheeler transform and FM-index, and de Bruijn assembly — DONE** (`724c5c73d`).
  - Change: add the two bioinformatics-motivated structures over the biology facts already in
    `Domain/Science`. The Burrows–Wheeler transform and its FM-index — a compressed full-text index that
    composes the existing rank/select (`Domain/Computing/Binary/RankSelect`) and the suffix-array
    machinery, with the LF-mapping as the law back-search runs on. The de Bruijn graph of a k-mer set —
    (k−1)-mers as nodes, k-mers as edges — with the Eulerian path/cycle algorithm that assembles a
    sequence from it (DSA has no Euler yet). An HMM/Viterbi gene-finder over the existing Markov chains is
    a secondary candidate, noted not itemized.
  - Territory: `Products/Sequences/Text/` (the BWT and FM-index, beside the suffix structures) and
    `Relations/Graphs/` or `Relations/Graphs/` (the de Bruijn graph and Euler), composing rank/select,
    the suffix array and the graph framework.
  - Done when: the FM-index's LF-mapping reconstructs a small sequence from its BWT and a mutation that
    breaks back-search is killed; the de Bruijn graph of a small read set carries the expected Eulerian
    walk and the assembled sequence matches; the Euler algorithm agrees with a hand-computed tour on a
    small graph.
  - Must not: build a read mapper or assembler (those are hosts); reimplement rank/select or the suffix
    array (compose them); conflate the BWT (a transform) with the FM-index (the search structure built on
    it).

- **W19. Information-theory engines: Huffman, arithmetic coding, and LZW — DONE** (`cb5f94d3d`).
  - Change: add the compression engines over the existing entropy fact (`Codes/ShannonEntropy`). Huffman
    coding — a greedy algorithm over a priority queue that builds the optimal prefix-free tree (the
    existing heap and binary-tree machinery); arithmetic coding — the interval-narrowing coder that
    reaches the entropy bound; LZW — the dictionary coder. The Kraft inequality — the lengths of a
    prefix-free code sum 2^(−length) to at most 1 — and the entropy lower bound — a code's expected
    length is at least the source's entropy — are the laws tying each engine to the entropy fact. The
    signal-side facts are the same kind of fact, noted not itemized: the Nyquist sampling theorem (a
    band-limited signal is determined by samples at twice its bandwidth), the modulation constellations
    (QAM/PSK as finite point sets whose demodulation is nearest-neighbor over the existing geometry), and
    the z-transform (a sequence as a formal power series, a filter as a rational function). The control
    side is the same, noted not itemized: a linear system `dx/dt = Ax + Bu` is controllable iff its
    controllability matrix has full rank and observable iff its observability matrix does — facts over a
    state-space model, the rank/eigenvalue engine deferred to W12; the Kalman filter (a predict/update
    algorithm over the Gaussian machinery) and signal-flow graphs (Mason's gain formula, a graph
    algorithm) are the two small algorithms. Signal theory's remaining facts: the time-frequency uncertainty principle (a signal cannot be localized in both, a law over the entropy content), compressed sensing (sparse recovery via L1 minimization, over the convexity/optimization content), wavelets (the multiresolution transform, mostly the numerical wing's side), and the Hilbert/analytic-signal decomposition. Communication theory's remaining facts: channel models (AWGN, BSC, BEC) as transition-matrix facts over the probability content; the matched filter as correlation's detector; detection (MAP/ML, Neyman–Pearson) as Bayes; and multiple access (CDMA's Walsh codes, OFDM's FFT) as the orthogonal-code and Fourier content.
  - Territory: `Transformations/Codes/` (the engines, beside `Codes/ShannonEntropy`), composing the heaps,
    binary trees and the entropy fact.
  - Done when: Huffman's tree is optimal and a mutation that skips the two smallest frequencies is killed;
    arithmetic coding decodes what it encodes and a mutation that breaks the interval narrowing is killed;
    LZW round-trips and a mutation that reuses a wrong code is killed; the Kraft inequality and the entropy
    lower bound hold on every produced code and a mutation of each is killed.
  - Must not: build a compression library or file formats (those are hosts); reimplement the heap or the
    entropy (compose them); claim arithmetic coding reaches the entropy bound without stating its
    finite-precision law.

- **W20. Compilers and OS: SSA/dominators, dataflow, disk scheduling, and deadlock detection — partly done** (`919f20fd4`); Lengauer–Tarjan is missing (see the worklist's Program W content audit).
  - Change: add the four OS/compiler threads as algorithms and mechanisms over existing machinery. SSA
    form and dominators — a dominator is the graph relation "d dominates n iff every path from entry to n
    passes through d", yielding the dominator tree (Lengauer–Tarjan), dominance frontiers, and φ-placement
    for SSA construction/destruction (a graph-algorithm family over the control-flow graph). Dataflow
    analysis — the monotone framework (reaching definitions, liveness) as a fixpoint over a semilattice, a
    composition of the existing `AscendingFixedPoint` and the lattice content (U2/U9), with transfer
    functions as monotone maps. Disk scheduling — SCAN/C-SCAN/LOOK, the elevator mechanism: a request
    queue run by a scan rule (a `Transitions/Scheduling/` policy, distinct from process scheduling).
    Deadlock detection — a cycle in a resource-allocation graph means deadlock, reducing to the existing
    `CycleDetection`.
  - Territory: `Relations/Graphs/` (dominators, SSA, and dataflow over the CFG), `Transitions/Scheduling/`
    (disk scheduling), and `Relations/Graphs/` (deadlock as a cycle-detection witness); all composing the
    graph framework, `AscendingFixedPoint`, and the lattice content.
  - Done when: the dominator tree and dominance frontiers agree with a hand-computed CFG and a mutation
    that misses a dominator is killed; a dataflow solution is the least fixed point on a small program and
    a mutation that breaks monotonicity is killed; SCAN/LOOK visit requests in the expected order and a
    mutation that breaks the scan is killed; a resource-allocation graph with a cycle reports deadlock and
    one without does not.
  - Must not: build a compiler front end or a full OS (those are hosts); reimplement the fixed-point,
    lattice, or cycle-detection machinery (compose them); conflate disk scheduling with process scheduling.

- **W21. Networking: consistent hashing, CRC, CIDR addressing, and sliding-window protocols — partly done** (`3d4e13ce0`); rendezvous hashing and Maglev are missing (see the worklist's Program W content audit).
  - Change: add the four networking threads over existing primitives. Consistent hashing — rendezvous and
    ring-based consistent hashing (Maglev as a variant) over `Domain/Computing/Hashing`: map keys to nodes
    so a node add/remove moves only ~1/n of the keys. CRC — the cyclic redundancy check as a polynomial
    code over GF(2), a witness of U5's linear codes computed by polynomial division. CIDR addressing — an
    IP address as 32 bits, a CIDR block as a prefix, a subnet mask as a contiguous run of ones: a
    `Domain/Computing/Paths`-style notation, not an engine. Sliding-window protocols — Go-Back-N and
    Selective Repeat as the mechanism (window + retransmission timer + ACK) composing the existing sliding
    window and `Timed/`.
  - Territory: `Algorithms/` (consistent hashing, CRC), a `Domain/Computing` notation (CIDR), and
    `Mechanisms/` (the sliding-window protocol), composing `Domain/Computing/Hashing`, the polynomials,
    U5's codes, and `Timed/`.
  - Done when: consistent hashing moves only the expected ~1/n keys on a node add/remove and a mutation
    that misplaces a key is killed; CRC detects a single-bit error and a mutation that changes the
    generator polynomial is killed; a CIDR block's range and containment agree with a hand-computed
    example; Go-Back-N/Selective Repeat deliver in order and a mutation that breaks the retransmission
    rule is killed.
  - Must not: build a network stack or a distributed system (those are hosts); reimplement the hashing,
    polynomial, code, sliding-window, or timing machinery (compose them); conflate the sliding-window
    protocol (a mechanism) with the sliding-window algorithm (a sequence view).

- **W22. Databases: join algorithms, MVCC, serializability, and join ordering — partly done** (`81bcad69f`); two-phase locking is missing (see the worklist's Program W content audit).
  - Change: add the query-processing and transaction side of databases, over the storage-engine half
    already in W15. Join algorithms — nested-loop, hash join, and merge join — composing the merge sort,
    `HashMap`, and iterators, with the join choice as a §8 cost law. MVCC — multiversion concurrency
    control as a mechanism (a version chain per key + a snapshot rule the caller observes). Serializability
    — a schedule is conflict-serializable iff its precedence graph is acyclic, reducing to the existing
    `CycleDetection` (the same witness as W20's deadlock), with two-phase locking as the sibling mechanism.
    Join ordering — the choice of join order is a DP over relations (join associativity, memoized),
    composing `Search/DynamicProgramming`.
  - Territory: `Algorithms/` (joins, join ordering), `Mechanisms/` (MVCC), and `Relations/Graphs/`
    (serializability as a cycle-detection witness), composing the sort, hash, DP, and cycle-detection
    machinery.
  - Done when: each join produces the same relation as a nested-loop baseline and a mutation that drops a
    matching pair is killed; MVCC reads a consistent snapshot and a mutation that leaks a later write is
    killed; a cyclic precedence graph reports non-serializable and an acyclic one serializable; join
    ordering matches a brute-force optimum on a small relation set and a mutation that misorders is killed.
  - Must not: build a SQL engine, a distributed database, or a query planner (those are hosts); reimplement
    the sort, hash, DP, or cycle-detection machinery (compose them); conflate MVCC (a mechanism) with the
    versioned store's data structure.

- **W23. Data engineering: external merge sort, columnar encodings, stream windowing, and roaring bitmaps — partly done** (`102b394d0`); event-time watermarks are missing (see the worklist's Program W content audit).
  - Change: add the four data-engineering threads over the primitives already recorded (W2's sketches,
    W15's storage, W22's joins, W14's change propagation). External merge sort — the external-memory
    k-way merge (run generation plus spill), a distinct algorithm from the in-memory `MergeSort`, with the
    external-memory cost as the new law. Columnar encodings — dictionary, run-length, delta, varint, and
    bit-packing: the structural encodings of columnar formats, distinct from W19's entropy coding and
    extending W15's columnar storage. Stream windowing — tumbling, sliding, and session windows over
    event-time with watermarks; session windows (a gap defines the boundary) are the distinct piece beside
    the existing `SlidingWindow`. Roaring bitmaps — the compressed runs/arrays/bitmap hybrid for columnar
    indexes, extending `Relations/Maps/Bitwise`.
  - Territory: `Transformations/Sorting/` (external merge sort), `Transformations/Codes/` or beside W19
    (columnar encodings), `Products/Sequences/` (stream windowing), and
    `Relations/Maps/Bitwise/` (roaring bitmaps), composing the merge, columnar, window, and
    bitwise machinery.
  - Done when: external merge sort matches an in-memory baseline's order and a mutation that breaks the
    run generation is killed; each columnar encoding round-trips and a mutation that corrupts a run or
    delta is killed; a session window splits on the expected gap and a mutation that misses a boundary is
    killed; a roaring bitmap answers membership and a mutation that breaks the hybrid layout is killed.
  - Must not: build a pipeline orchestrator, a streaming framework, or a columnar file format (those are
    hosts); reimplement the merge, bitwise, or window machinery (compose them); conflate columnar
    encodings (structural) with W19's entropy coding (statistical).

- **W24. Curve and surface mathematics — Bézier/de Casteljau, B-splines, barycentric coordinates, and implicit surfaces — DONE** (`cd6c2eac0`).
  - Change: add the curve/surface half of the math graphics runs on, beside `ConvexHull`/`Delaunay`/W16.
    Bézier curves — a control polygon plus the Bernstein basis, evaluated by de Casteljau (a
    linear-interpolation recurrence), with the convex-hull property tying the curve to its control
    polygon's hull; B-splines and subdivision surfaces (Catmull–Clark, Loop) — the mesh-refinement
    stencils; barycentric coordinates — a point in a simplex as a convex combination of its vertices, the
    linear algebra behind every triangle query; and implicit surfaces — signed distance functions (a
    surface as a scalar field's zero set) and marching cubes (the combinatorial grid extraction over
    `Grids`).
  - Territory: `Relations/Spaces/` (beside `ConvexHull`/`Delaunay`), composing the convex hull, the
    grids, and the polynomial (Bernstein) content; the homogeneous-coordinate form composes U28's
    projective geometry.
  - Done when: de Casteljau's curve lies in its control polygon's convex hull and a mutation that breaks
    the interpolation is killed; a subdivision surface refines a mesh by the stencil and a mutation that
    misapplies it is killed; barycentric coordinates sum to one and reproduce the vertices on the corners;
    marching cubes extracts the expected surface from a small scalar field and a mutation that breaks the
    case table is killed.
  - Must not: build a renderer or a mesh pipeline (those are hosts); reimplement `ConvexHull` or the grid
    (compose them); claim a Bézier/B-spline fact beyond the finite/computable witnesses.

Secondary candidates from the same survey, lower priority and not itemized: context-free parsing (CYK,
Earley) beside the existing regular-language automata (U25); graph coloring / register allocation
(Chaitin) as a canonical NP-hard problem; forward error correction (Reed-Solomon, and beyond it
fountain/LT/Raptor and LDPC codes) as a U5 extension; branch prediction (TAGE, PPM, gshare, perceptron,
tournament) as a `Domain/Computing/` family; BPE tokenization (byte-pair encoding) as a merge-pairs
algorithm; expression-evaluation strategies (tree-walk vs bytecode over an expression arena) as the
compiler counterpart of W13's term arena; and content-addressed storage (a Merkle-tree-adjacent store)
as an extension of `Domain/Computing/Hashing`.

Out of scope, by the same survey: xvpe's voxel, workflow, prediction (branch-predictor), and bulk
parallel crates are xvpe infrastructure rather than library DSA, and its engine-specific plumbing
(clock/backoff strategies, Disruptor, async work queues) is stripped from anything ported. Also out:
graph pattern matching/rewriting (subgraph isomorphism as a compiler pass, not a library family), the
DOT exporter (tooling, not DSA), and the remaining grid-pathfinding extensions (HPA, JPS+, 3D JPS, fast
marching, influence maps) beyond the JPS/`Theta*`/`D* Lite` already in W8. Dial's algorithm is already
covered by the existing bucket-queue machinery (`BucketQueue`/`PriorityBucketKey`), so it is not
recorded. Recommended first batch: W1 alone, since it is the largest missing classical family,
decomposes into capabilities that exercise §5/§8/§21 cleanly, and pulls W6's Fibonacci heap in as its
natural decrease-key dependency.

### Program Y: one compositional system (owner, 2026-12-24)

Active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md#program-y-one-compositional-system-owner-2026-12-24).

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

#### What this replaces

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

#### The tree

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

#### Words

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

#### Numbers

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

#### Putting parts together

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

#### Guarantees carried by types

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

#### Defects found on the way

Each was run on 2026-12-24 against the built library. Repaired in `07f150691`, each with a test that failed before, and
checked again from outside the repository: `FixedPoint.Zero` accepting 100 fractional bits; nine silent defaults; the
midpoint of the widest range in `BracketedRoot` and `AdaptiveQuadrature`; and the recursion as deep as the input in
`SkewHeap`, `KuhnMatching`, `HopcroftKarpMatching` and seven more.

Repaired in `68fcaa4e0`, each with a test that failed before:

- `BracketedRoot` took its allowance from the ends it was given and not from the bracket it had narrowed to. For `x - 3`
  between -1e100 and 1e100 it answered 0 with a width of 2.2e84 and said that it had converged.
- Five more defaults broke the rule their constructor checks, and nothing reported it: `GaussLegendreRule` integrated
  everything to 0, `DaryHeapIndex` had no children per node, `QuadraticIntegerRing` had `D` = 0, and `RoundSphereMetric`
  and `StaticSphereSpacetimeMetric` had a radius of 0.
- `PanelQuadrature` computed the width of the whole range, which overflows for the widest one.

Repaired in `1c93d470c`, with tests that failed before: the error of `AlgebraicPathClosure` over rounding numbers,
described under *Numbers*. It now refuses an edge that improves a path when extending rounds. The same commit repairs a
second one found beside it: `BellmanFord` and `SemiringRelaxation` reported a negative cycle over doubles in 20 graphs of
20 that have none. The first takes integers only, and the second can answer that it cannot tell. Nothing in the library
or the solutions had called any of the three that way.

#### The finished architecture document (2026-12-25)

The owner carried the discussion on, and it ended with a document (`DSA-Architecture-and-Design`, revision 2.0), 192
rules and a review of what they missed. It was written against `ee592022f`, before batches 1 to 4. This is what each
part of it changes here. Where each rule lives is on nomos's side, in `docs/corpus/nomos-dsa-architecture-rules.md`.

| What it asks | Decided |
| --- | --- |
| Five roots: Values, Products, Sums, Functions, Recursion | **Not taken over.** The eight roots of batch 4 stay. Relations, Operations, Transformations and Transitions would all move under Functions. Every path gets longer and no two things come closer, which the document's own rule on long chains argues against. Sums waits for the union types of C#. |
| A family graph in place of the tier matrix; a family owns contract, operations and versions | Done in batches 1 and 4. |
| A DAG must not claim unique ancestry | It still did, on the page of specialization matrices. **Repaired.** Each refinement now runs an instance that the general form takes and the special one refuses (`RefinementSeparations`). A sentence alone no longer passes. |
| A refinement keeps what its parent answers | Queue and Stack give operations up, so they are no refinements of Deque. They are now a **restriction**, a kind of its own: fewer operations and one more law. |
| At least one version really built from its parent, and usable steps between | Taken over. It is the outcome above, and proofs A to J show it. |
| Pilots: graph to tree, weighted step, range aggregation, numbers, meld, sorted views, two-stage specialization | The first four are proofs A, B, C and E. Meld is `MeldableHeap`. Open: the sorted view with a kept answer, and a specialization in two stages, below. |
| Generated strategies, where generics cannot express the special form | Taken over, but **no generator holds an algorithm**. The general form is run on formulas in the place of numbers, and what it did is written down as code. So there is one algorithm, and a test compares the written files with a new run. The first are transforms of 8 and 16 values, below. |
| Incremental computing as a dimension of its own, in all three projects | Taken over. *What is kept* and *when it is brought up to date* are declared since proof C, and batch 6 asks the same over a graph. |
| A record with producer, build and scope for every claim | Taken over for what a program writes. **Not by hand**: a record that somebody types drifts from the code as a sentence does (N146). A test run files it (nomos P548 and P614). |
| Reflection | xvpe builds it. Here only the first rule applies: a generated page is compared with the code, which the page tests do. |
| Other languages and proof assistants | C# stays the first language, and the base needs no other tool. A port lives outside of this repository and names the concept it is a port of. |

**Open work, largest first.** Each is one piece: design, code, suite and page together.

1. **A kept fold over a graph that changes.** Done: batch 6, "Built 2026-12-25 for folds over graphs".
2. **A specialization in two stages.** Done. The first stage fixes the two child slots (`IBinaryChildSlots`), the second
   the order (`SlotReduceOrder`, which takes the moment a vertex is entered). Each stage is used alone: a fold over slots
   needs no order, and exchanging left and right (`MirroredSlots`) needs no new walk. Two choices of slots and three of the
   moment give all six orders of a binary tree. Before, one was written out and the others went over lists of children.
   `InOrderTraversal` is that walk with hooks now, forwards and backwards, so the running sum of a search tree takes one
   walk where it took two. **Open:** a measurement against a walk written by hand, on a quiet machine.
3. **The first generated strategy.** Done. There were two transforms, one over complex numbers and one over finite
   groups. Now there is one contract, `IFourierTransform`, with a way by definition, one in place, and `SplitTransform`,
   whose parts are transforms again. `EightPointTransform` and `SixteenPointTransform` are what the split does with 8
   and 16 values: `specialize` ran it on formulas (`FormulaArithmetic`), and `StraightLineProgram` did each part that came
   out twice once. They have the 5 and 17 products of the textbook. All pass one suite, exactly over residues. **Open:**
   a measurement against `HalvingInPlace` on a quiet machine, and which of them `FastFourierTransform` then uses.
4. **A projection for each joined fold.** Done (`ZipFoldProjectionTests`). Each half of `ZipFoldAlgebra` is compared with
   its own walk over random trees. The halves share one walk and so its failure: where one overflows, the other has no
   answer either. The type says so now.

#### Batch 1: take down the walls

Replace the tier matrix with one check for cycles between families, and rewrite §2, §17.2 and §17.6b to match. No
file moves.

Done when both former exceptions pass without a list; a planted cycle between two families fails; and a planted
use of the benchmarks from the library still fails.

Done 2026-12-24 in `07a0d35a6`. The matrix, the allow-list and its companion test are gone; `LayeringTests` keeps
one cycle check over the families. The one rule kept beside it, that nothing reads a mechanism, went the same day:
the owner allowed algorithms and domain code to use `Mechanisms/`, as long as no two parts end up depending on each
other, and a planted loop through `Transitions/Retention/Caches` fails like any other. For the other four families the question
is open, and a test holds them back until it is answered. A planted read from `Products/Sequences/Searching` back into `Relations/Orders/Intervals` is
named from both ends and fails. The planted use of the benchmarks turned out to be refused by MSBuild itself, as a
circular project reference, so the test now holds the boundary it really guards: the library references no project
and no package, so every name it can write is its own. The matrix and both exceptions are recorded in
ARCHITECTURE-HISTORY.md §17.2.

#### Batch 2: prove each idea first

Ten proofs, A to J. The first six test the approach itself. G to J test the general systems that the owner decided for
on 2026-12-24, and each starts from code here that already does its work by hand. New code goes straight into the new
tree. Existing dedicated versions stay and pass the same law suites.

**A. From a graph to a binary tree.** One type for each step, taking the step before it and adding one condition:
graph, acyclic, at most one parent, one root, at most two children, named positions, right child first. Today
`PositionalDagAsRightToLeftBinaryTree` takes the last five steps at once; it stays, as a partly specialized
version.

Done when:
- the 4,096 loop-free directed graphs on four labelled vertices reduce to 543, 125, 64 and 60 as the conditions
  are added (checked independently on 2026-12-24);
- a vertex with two parents passes as a DAG and fails as a forest;
- a tree with three children is usable before the limit of two is applied;
- a parent that counts its calls shows that each step uses the one before it.

Done 2026-12-24. The chain is `PositionalGraph`, `PositionalDag`, then five new types in the new tree under
`Relations/Graphs/Acyclic/Forests/`: `PositionalForest` (at most one parent), `Trees/PositionalRootedTree` (one
root), `Trees/PositionalBinaryTree` (no third child), `Trees/Binary/PositionalSidedBinaryTree` (the two children
named left and right) and `Trees/Binary/PositionalRightToLeftBinaryTree`, which checks nothing and binds the
order. Batch 4 put each of the five in a `Positional/` folder beside the shape it proves. The arity step is with the
trees rather than in `Binary/`, because `Binary/` is the folder for two *named* positions, which is the step after it.
Every count is produced by a Python enumeration written apart from
the code: 4,096 → 543 → 125 → 64 → 60 as the conditions are added, and over the same 64 trees with their edges
placed at positions drawn from 0, 1 and 2, the 1,320 placements the graph allows reduce to 1,296 with no third
child and 336 that use the two sides alone, which is 4! × 14. The step from a forest to a rooted tree takes
`IParentStep`, so a counting parent step with no graph behind it stands in for the forest and shows one question
per vertex and no edge read. `PositionalDagAsRightToLeftBinaryTree` stays and agrees with the chain on all 60
trees, vertex by vertex.

**B. One weighted step.** `y[v]` combines `x[u] ⊗ w(u,v)` over the edges into `v`, for any semiring. Graph search,
matrix application and Markov chains supply the edges and the algebra. `MarkovChains.Step` becomes a caller, and
only the Markov chain requires each row to add up to one. Today it asks for every pair of states even when almost
none are connected.

Done when:
- dense and sparse versions agree on exact inputs, including two edges between the same vertices;
- on a chain of `V` states, the sparse version reads a number of edges proportional to `V`, not `V²`;
- `Rational` can be used as the number, and gives exact answers;
- from (1/2, 1/4, 1/4), with edges 0→1 twice at 1/4, 0→2 at 1/2, 1→2 at 1 and 2→2 at 1, one step gives
  (0, 1/4, 3/4).

Done 2026-12-24. `Relations/Graphs/WeightedStep` is the step. A weighted relation runs from a set of sources to a
set of targets, which need not be the same set, so `IWeightMatrix` counts the two apart and a square relation is
the special case: `ArrayWeights` over a rectangular array is a relation between two sets of different sizes. The
step has two directions, because the edges can only be read forwards while the value may be read from either end
of one, and the direction is a part of the step (`IStepDirection`, since 2026-12-25; until then every reading was
written twice): `AlongEdges` extends each source's value by the edge's weight and gathers what arrives at each
target, and `AgainstEdges` extends the edge's weight by the target's value and keeps the total at the source - in
that order, which matters wherever `Multiply` does not commute. Where it commutes, the second is the first over the
relation read backwards, which the agreement test checks by transposing each of its tables. `IntoEveryPair` and its
two companions read a table through `DenseWeights` and `MatrixRow`, which present an `IWeightMatrix` as the
edges of a graph; the sparse reading needs no new type, because `WeightedAdjacencyArray` already is one list of
weighted out-edges per vertex. `UnitWeights` and `UnitEdges` present a graph with no weights as the weighted graph
whose every edge weighs `One`, so counting ways is the same step.

Ten call sites became callers, seven of them copies of the loop that the plan's own words - "matrix application"
- had not yet reached. The two that reach furthest are `DenseMap.Apply` and `SparseMatrix.Apply`, through which
every Krylov method and every vector field in the repository reads its matrix. The other eight are
`MarkovChains.Step` over a private `ChainMatrix`; the silent closure inside
`WeightedTransducer.Weigh`; `WeightedAutomaton.Evaluate`, which now groups its transitions by symbol when the
automaton is made and takes one step per symbol over that symbol's edges instead of one pass over every edge per
symbol; `KalmanFilter.Times` and `Freivalds`' `Apply`, both rectangular pulls, the second over whole numbers read
as the wider type its sums are taken in; `MathematicalChemistry.Image` and `MolecularVibrations.Move`, which carry
a point by a symmetry operation; and `SubshiftOfFiniteType.StepBack`, a sparse pull over edges of weight `One`
counting how many words each block begins. Each sums in the same order as the loop it replaces, so the
floating-point results are unchanged bit for bit. `WeightedAutomaton` is the one exception, and it is worth
knowing: it now adds in the order of the source states rather than the order the transitions were given, so with
doubles the last digit of a result can differ; exact types are unaffected.

`MarkovChains.Step`, `After` and `AbsorptionProbability` each gained a second form taking any weighted
successors, so a chain that can list the transitions out of a state iterates without being asked about every
pair, which the plan's complaint was about. `SemiringRelaxation` and `SemiringPathSearch` are not callers and
should not be: they improve a value in place under a selective semiring and read what the same round has already
improved, which is a different computation that happens to use the same edges. They do already supply those edges
through `IWeightedSuccessors`, which is the contract the step took rather than inventing another.

`Rational` reaches the step through `RingSemiring`, a new adapter in `Algebra/Rings/` saying what was true and
unusable before: every ring is a semiring, with the group's `Identity` as the `Zero` that annihilates. It is held
to the semiring laws over five fractions in `SemiringLawTests`.

The four conditions are met in `WeightedStepTests`: the recorded example gives (0, 1/4, 3/4) with both parallel
edges counted; the two readings agree on all 19,683 weighted graphs on three vertices with weights 0, 1/2 and 1,
and a table is shown to hold only the *sum* of two parallel edges, which is why the sparse reading is not the
dense one with its zeroes left out; on a path of 64 states the counting edge view is asked about 63 edges and the
counting table about 4,096 pairs, and the same path through `MarkovChains.After` reads 3 x 63 transitions for
three steps; and five steps of [[1/2, 1/2], [1/4, 3/4]] from (1, 0) give exactly 171/512, which is the closed form
1/3 + (2/3)(1/4)^5 and not a second run of the step. A rectangular relation of three sources and two targets is
pushed and read back with values worked out by hand, and reading it the wrong way round is refused. Two planted
mistakes - accumulating replaced by overwriting, and a row one entry short - fail 11 of the 16 tests over the step
and its callers.

Taking the step made one thing plain about `ILinearMap` that had been left to each caller: the step writes one
answer per entry of the span it is given, so a map handed a shorter image than it has rows would have answered
about fewer rows without saying so, and a longer one would have read past the vector. The contract now says what
it always meant - as many entries in as there are columns, as many out as there are rows - and `MapShape.Require`
is the one check all three maps make, so no two of them can disagree about what a wrong-sized workspace is. Every
caller in the repository already passed exactly sized spans, so nothing but a mistake is refused.

Eleven further whole-matrix loops were found and ten of them converted, which needed two things the step had
not got. A table written as an array of rows is what most of the repository holds, so `JaggedWeights` reads one,
and a table written as a single list row after row, as the electroweak generators are, is `StridedWeights`;
between them and `ArrayWeights` the three shapes C# has for a table are one relation, which their test shows by
reading the same rectangular table through all three. Neither shape can say for itself what a matrix must be, so
both check it when they are made: a row of the wrong length, a null row, or a list that is not one weight per
pair is refused there rather than by whichever index later runs past its row.

The second thing is that *adding into what the answer holds* is the step, and `Over` and `Back` are that step
begun from `Zero` - which is why they clear the answer first. `AddOver` and `AddBack` begin from what is there,
each source's total continuing in the answer's own entry, so `A·state + B·input` is two readings into one answer
that associate exactly as the single loop over both matrices did, with no joined vector to build and no second
vector to add afterwards. `StateSpaceModel`'s four products are now four such readings, and
`GraphLaplacian.HeatStep`, `ReplicatorDynamics.Step`, `MatrixDifferentialOperator.Apply`, both of
`StandardModel.SquaredMasses` - the vacuum carried by each generator, and the energies that generators take each
other to - and the first direction of `BlahutArimoto`'s channel update are the rest. Each sums in the order its
own loop did.

One is left, with a reason worth keeping: `BlahutArimoto`'s second direction computes
`source[from] * fits[from][symbol] / totals[from]`, and a relation whose weight is `fits[from][symbol] /
totals[from]` would have the step multiply the source's value by that quotient instead of dividing the product
by the total. Over doubles those are not the same number in the last digit, and the loop is inside a convergence
test, so converting it would move where the algorithm stops. It needs the division expressed as part of the
algebra, not as part of the relation. The triangular solve in `SchurDecomposition` and the partial sums in
`LinearSystem` are *not* this step either, and stay as they are: they read a value the same pass is still
computing. `Freivalds` keeps a view of its own, because it reads 32-bit entries as the wider number its sums are
taken in, which is not what `JaggedWeights` does.

One measurement is owed on a quiet machine: `ConjugateGradient` over `SparseMatrix` before and after, since the
step is now its inner loop. The reading was taken on a busy machine and is not worth recording.

**C. From recomputing to keeping results.** Direct fold, prefix sums, Fenwick tree, segment tree and sparse table
become versions of one question that differ in what they keep. *What is kept* becomes declared strategy
dimensions - two, not one, because it is two questions. How much is kept: nothing, an answer once it has been
asked for, some answers, every answer ahead. When a kept result is brought up to date: with the change, at the
next query that needs it, or never, the old version kept beside the new one. The seven settings this plan first
listed ran the two together, so a Fenwick tree and a lazy segment tree looked like different settings when they
differ only in the second question. The fold itself is separated from what it combines.

Done when:
- after any sequence of updates, each version that supports updates answers as a rebuilt one does;
- joining strings, where order matters, works in the versions that need only a monoid, and the types refuse it in
  those that need an inverse or idempotence.

Done 2026-12-24. The audit found the family's weakest version missing and its weakest algebra unreachable. Every
member kept something - prefix sums keep every prefix, the sparse table every power-of-two window, a Fenwick tree
one total per low-bit range, blocks one per block, a segment tree a tree of partial combinations - and the
nearest thing to keeping nothing, `PointAddArray`, demands `ICommutativeMonoid`, because accumulating into a
position out of order is what its `Add` means. So no version of the family could be named over an operation that
merely combines: the ladder `IMonoid` heads had, below the segment tree, nothing to stand on.

`FoldedRange` is that version: the values alone, every query folded when it is asked for, every update one
write, and a bare `IMonoid`. `Concatenation` is the witness that shows what the bound is worth - joining strings
is associative with the empty string as identity, does not commute, has no inverse and is not idempotent, so
`PrefixSums`, `FenwickTree` and `SparseTable` cannot be named over it at all. The refusal is the compiler's,
which is the strongest form it can take, and `FoldedRange` and both segment trees accept it.

The fold is separated from what it combines on both sides. `RangeReadings` is written against `IRangeQuery` and
nothing else: `OverWindows` and `FirstWindowWhere` never call `Combine`, because a window's combined value
arrives already combined, so a reading names neither the algebra nor what the structure keeps. The same two
readings run over the folded range, the prefix sums, both segment trees, both Fenwick trees, the blocks and the
plain array, and over the sparse table under an idempotent operation.

What is kept is now a declared dimension rather than a thing read off the storage: `StrategyDimension.Retention`,
declared on the ten templates of the two sequence range-query families and selected by each of their fourteen
configurations - the values alone, low-bit block totals, values and block totals, difference prefixes in two
trees, totals kept with updates kept late, the backing tree's combinations. The rectangle families state it
when their templates are next revised; there retention and storage still say the same thing, and a dimension
that repeats another carries nothing.

`RetainedUpdatesTests` is the acceptance: thirteen elements, which is neither a power of two nor a multiple of a
block size, forty updates from a stated seed, and after every one of them all 91 ranges compared against a
`FoldedRange` rebuilt from the values as they now are - 3,640 answers for each of the fourteen updatable
versions. Three mistakes planted proved the comparison rather than the arithmetic: a dropped block total failed
the accumulating versions; a window read one element short failed four readings; and the fold reversed failed
both string tests and no numeric one, which is the whole reason the string witness is there - addition commutes,
so a reversed fold is invisible to it. All three files were restored and compared byte for byte.

Amended 2026-12-24, on review. Two gaps were closed. The retention dimension's values were free text, one per
structure, so hardly any two structures could share one and the dimension could not say that two versions keep
results in the same way - a Fenwick tree's totals and a sqrt block's are the same setting under two names. The
settings are now closed sets - and two of them, because what is kept is two questions. The plan's seven ran them
together: a Fenwick tree bound *keep some* and a lazy segment tree *update late*, though both keep some and
differ only in when they bring it up to date. `RetentionSettings` is how much (keep nothing, remember on request,
keep some, compute ahead) and `RefreshSettings` is when (update in place, update late, keep old versions). Each
template binds one of each, a template that keeps nothing marks the second not applicable, the per-structure
wording stays beside both as the explanation, and the declarations name the constants rather than repeating the
words, so a rename cannot miss one. `EveryRealizationOfAKeepingDimension_IsOneOfItsSettings` keeps both closed.

Three settings are realized by no structure in these two families, and the reason differs. *Compute ahead* exists
and is in no declared family: `PrefixSums` and `SparseTable` answer the same `IRangeQuery` as `FoldedRange` and
neither declared family holds that contract. *Keep old versions* is the same case, `PersistentHashMap`.
*Remember on request* is genuinely open - a memoized computation is the structure that would bind it, and
comparing one with a range structure is what the dimension is for.

The second gap was in the refusal. The done-when says the types refuse joining strings where an inverse or
idempotence is needed; that was true but nothing held it, and loosening `SparseTable` to `IMonoid` compiles
cleanly. `RangeAlgebraDemandsTests` reads the constraint each version declares on its operation and asks whether
`Concatenation` satisfies it. The loosening was planted: the build stayed clean and this test was the only thing
that failed.

**D. One merge for three heaps.** `LeftistHeap`, `SkewHeap` and `RandomizedMeldableHeap` each contain the same
merge. They differ in which child they descend into (right, or a coin toss) and in the repair afterwards (swap by
rank, always swap, none). One shared merge takes those two choices.

Done when:
- each composed heap gives the same results and the same tree shape as its dedicated class for the same
  operations and seed;
- the skew heap still stores no rank;
- melding still empties the other heap and refuses the heap itself.

Done 2026-12-24. The merge is `TreeMeld.Merge`, under
`Relations/Graphs/Acyclic/Forests/Trees/Binary/Heaps/`, and the two choices are one interface: `IMeldChoice`
answers `DescendsRight` and then `Repair`. `RankedMeld` descends right and swaps when the left rank is the
smaller, `SwappedMeld` descends right and always swaps, `CoinMeld` descends by a flip and repairs nothing.
`MeldableHeap` is the heap composed over a node type and one of those choices; it is the whole of each of the
three, and the merge is written once.

The choice is an instance, not a static abstraction, because the coin keeps its own state: a heap composed with
it draws from one sequence, as the randomized heap does. `CoinMeld` re-seeds itself when its state is zero,
because a struct's field initializers do not run for `default(T)` and xorshift leaves zero as zero - every flip
would then land on the same side.

The rank lives in the node rather than the heap: `IMeldNode` declares a value and two children, `IRankedMeldNode`
one rank more. A heap composed with the rank repair cannot be named over a node without a rank, and a skew heap
composed over the plain node has nowhere to keep one. That is what "the skew heap still stores no rank" means
here, and `TheSkewHeapsNode_HasNoRankToStore` reads the two node types' members back to say so.

Each composed heap is held to its dedicated class on the tree, not on the elements released: releasing in order
is what any correct heap does and tells two procedures apart not at all. `HeapShape.Of` writes a tree out, the
three dedicated heaps each expose one `Shape()` line over it, and `TheSameOperations` compares the text after
every push, every pop, the meld and every release. All three match exactly, over fifteen pushes, three pops, a
meld of seven and the drain.

Two mistakes planted in the merge and in the choices proved the comparison bites rather than the order: the rank
condition relaxed to `<=` and the coin's bit inverted failed the leftist and the coin heaps and nothing else; the
repair dropped and the descent recorded on the other side failed all three, the meld laws and the release order.
Both files were restored and compared byte for byte.

Two decisions decide the tree when the priorities are distinct, and that is what the merge takes. A third
difference is left where the contract leaves it. On two elements of equal priority the composed heap keeps the one
already there above, because its push merges the new node as the second tree and the merge asks for strict
priority, while the dedicated skew and randomized heaps merge it as the first. `IPriorityQueue` fixes the order
of the priorities released and leaves the order within one of them to each implementation, so both are allowed -
and the comparisons above use distinct elements.

`HeapShape` sat in `DataStructures/Graphs/Dags/Trees/Heaps/` rather than beside the merge, because the dedicated
heaps lived there and `DataStructures` must not read `Relations`. Batch 4 moved both beside the merge.

Changed 2026-12-25. The four heaps still wrote the queue around the merge themselves: the root, the count, push, peek,
pop and meld. That is now `MeldedTree` over an `ITreeMeld`, for the pairing heap as well, and each class keeps only its
merge. The nodes are the classes `MeldNode` and `RankedMeldNode` over the shared `BinaryNode`; the two node interfaces
named above are gone. Every push now merges the new node second, so on equal priorities all of them keep the element
already there above, and the difference described above between the composed and the dedicated heaps no longer exists.
A test for that found a defect both leftist heaps shared, which comparing them with each other could not show: a new
node's rank was 0 where a node without children has rank 1, so an only child could stay on the right.
`TheRankRepair_KeepsEveryNodeLeftist` now reads the ranks themselves.

**E. Numbers from parts.** An integer of any size is built from an indexed sequence of machine words. `Rational` is
built from any integer type that states the needed laws, instead of only `BigInteger`. Both then go into proof B. A
fixed-point number is built from its storage and scale, and its operations from rounding and overflow, beside the
versions written by hand. The laws of addition and multiplication get their two strengths.

Done when:
- the integer agrees with `BigInteger` around every word boundary and on generated values;
- `Rational` over 8-bit integers is tried on all 65,280 pairs with a nonzero denominator, and each gives the right value
  in lowest terms or is refused;
- the same chain computed with fractions and with doubles agrees within a stated error;
- a structure that needs exact addition does not compile with the rounding witness for `double`;
- on 0.1, 0.2, 0.3, 0.7 and 1.1 the exact law fails for `double` and the rounding law holds. Its bound: two ways to group
  a sum of n terms differ by at most 2γ times the sum of their sizes, where γ = (n−1)u ∕ (1−(n−1)u) and u is half the
  spacing at 1;
- the composed fixed-point numbers give the same results as the ones written by hand, for at least two roundings and two
  ways to overflow, and no call is left in the compiled code;
- the depth of each composition is recorded.

The laws are done, 2026-12-24 (`22e67ca36` and the commits around it), and so are the integer from words, the fraction
over any integer and the chain computed in both, 2026-12-25. Open, and put after the first family moves: the fixed-point
number from parts.

`WordInteger<TWords>` is a sign and an indexed sequence of words, and where the words are kept is its one choice: an array
of any length, or four words inside the value, which refuse what needs more. `Fraction<TInteger, Integer>` needs a ring
that divides with a remainder (`IEuclideanRing`) and an order, and nothing else. C#'s own integers get there through
`CheckedInteger`, which refuses what does not fit, so the 8-bit fractions are right or refused on every pair: 192 of the
65,280 are refused, and in each of them one part would be 128. `Rational` stays as the version written over `BigInteger`.
Both new numbers are rings, so `RingSemiring` takes them into the weighted step and the Markov chain as they are. The
deepest composition is four types: words, integer, fraction, semiring.

There are three rungs and not two: the operation alone, its laws up to a stated error, and its laws exactly
(ARCHITECTURE-EXAMPLES.md §11.4). The exact contracts derive from the rounded ones and answer 0 for the error, so
everything that takes a rounded law takes an exact one. Each operation of a semiring states its own error, because
min-plus chooses exactly and extends with rounding. The tests use 0.1, 0.2, 0.3, 0.7 and 1.1 and compare with the
fraction each double stands for. `LawStrengthTests` tries the structures with a witness of each strength, where making
the closed type fails as the compiler would, and finds by reflection whatever else accepts less than an exact law.

Trying the strengths out showed three things the plan did not have:
- Few structures need the exact laws. A tree, a scan, a window of two stacks and a Markov chain only regroup. What
  subtracts, or compares two results to decide something, needs them.
- Exact is not one law but a set, and a structure can need one that an exact algebra lacks: `LexicographicProduct`
  needs a step to keep different values different, and max-min does not.
- A contract with no rounded form forces its users to ask for more than they need. A commutative monoid, a field, a
  vector space and a C*-algebra have none yet. Two structures ask for too much because of it (`PointAddArray`,
  `SqrtBlocks`), and four types claim an exact law over doubles that is false; `ExactLawClaimTests` lists those.

**F. One guarantee, obtained several ways.** Binary search needs sorted input. It can be checked on every call, checked
once and kept in a type, created by sorting, maintained through every change, or promised by the caller. LeetCode
problems usually promise it, so their shortest solution and the library's can share the search.

Done when:
- all five use the same search;
- an unsorted sequence cannot become a sorted view, and a change to the data cannot leave a view that still claims it;
- the cost of establishing the guarantee is measured apart from the cost of searching.

Done 2026-12-24, except the measurement. The five ways now reach one bisection. The divergence the audit found
was not in the search but beside it: `SortedArraySet` and `SortedArrayMap`, the arms that maintain the order
through every change, answered with `List<T>.BinarySearch` - the framework's bisection - so the family had two
searches for one guarantee. Both now take the lower bound from `BinarySearch` over their members in place, by
`ListIndexedSequence`, and keep the complement convention their callers read.

The question "is this sorted?" has one answer, `SortedOrder.IsSorted`, and it sits beside the search rather than
beside the types that carry it. The first placement put it on `SortedRun`, which made `Products/Sequences/Searching`
and `Products/Sequences/Sorted` each read the other; `Families_FormNoCycleOfFolders` refused it, and the
guard was right. Sortedness is the search's precondition, so it belongs where the search is, and the sorted types
read it as they already read the search.

`SortedRun` holds the guarantee in a type: no public constructor, so a sequence becomes a run only by passing the
check or by being sorted, and `Find` and `LowerBound` read it by the order it was checked against, so no caller
can search a run by an order it never promised. It copies what it is given, which is the half of the done-when a
type alone cannot keep - a view over the caller's array would be a claim about data the caller can still write
to. `default(SortedRun<Element>)` is the empty run, which is sorted under every order, so the one instance a
struct cannot refuse forges nothing.

The general form is there beside it, as the owner's answer on large changes asks: `Verified<TValue, TProperty>` is
a value and a property it has been checked for, as two type parameters, and `IValueProperty` states the property
as a static witness. `BinarySearch.Find` takes one, so the type has a use in the library and not only in a proof,
and `SortedByTheirOwnOrder` is the property - which is as far as the general type reaches, because `Holds` reads
the value alone and a comparer arrives at run time. `VerifiedTests` states the other limit rather than hiding it:
the general type checks and does not copy, so a write through the caller's array outlives the check, where the
same write cannot reach the run. Both live in families the library may read - `Verified` under `Values/`
and the property beside the search. When this was placed, `NoFamily_ReadsAMechanism` meant that a type under
`Mechanisms/` could be reached by the tests alone. Algorithms may use one now (batch 1), so batch 4 decides where
`Verified` belongs on its own merits.

Owed on a quiet machine, beside the `ConjugateGradient` timing: the cost of establishing the guarantee measured
apart from the cost of searching - the check on every call, the check once, the sort, and the maintained order,
against the promise that costs nothing.

A small addition that follows: `SortedBy<TOrder>`, which names the order in the type. `Verified` can then also hold a
sequence sorted by an order of the caller's choice, as long as that order is known when the code is written. `Verified`
does not copy, so it promises only what its caller keeps true.

**G. Folds made from a description of the shape.** The library has 29 families of formulas and terms, such as `HmType`,
`ModalFormula` and `PolyTerm`, and about 59 recursive functions over them, each written by hand (counted from text, so
approximate). C# cannot take "any container" as a type parameter, so one fold for all of them cannot simply be written.
Each shape is described once, and its map, fold and unfold are generated from that, with the generators the experiments
already use.

The description also says which part binds a name, and over which other part. The discussion does not mention this.
Without it a generated fold gives wrong free variables: `x` is free in `x` and not in `λx. x`. `SimplyTypedLambda`,
`DependentTypes` and `SystemF` each have a `FreeVariables` and a `Substitute` of their own, and each `FreeVariables` ends
in an arm that answers "none" for a case it does not know. None is missing today.

Done when:
- `FreeVariables` and `Substitute` are written once and serve all three, and agree with the present versions on every
  term up to a stated size, including terms where a name would be captured;
- a case added to one family without a description fails the build;
- the laws of map and fold are tested on the generated code, and a planted wrong child order fails them;
- a term nested 100,000 deep does not stop the process;
- a map followed by a fold runs in one pass and gives the same answer.

Done 2026-12-25. The library has a generator of its own, `DSAExperimentation.Generators`, and a family is described by
its declaration and four marks (ARCHITECTURE.md §13.14). Ten families are described: `LambdaTerm`, `DependentTerm`,
`PolyType`, `PolyTerm`, `HmType`, `HmTerm`, `BooleanFormula`, `ModalFormula`, `DynamicFormula` and `Concept`. `Term`
states the same contract by hand. Free names and substitution are written once, in `TermNames`, and so is equality up to
bound names, which `DependentTypeChecker` had by itself. The families and their readers lost 342 lines.

The tests hold the one version to the three old ones on every term up to five nodes, four for the dependent terms. The
old ones live on in the tests, as the reference.

What the plan did not have:
- A normal form is not a fold. It works from the top down, and a fold would normalize parts that are then thrown away.
  `TermRecursion.Unfold` is for those, and `Normalize`, `Resolve` and the renaming in System F use it.
- `LayeringTests` refused the generator, since it refused every project reference. A generator gives the library no name
  to write, so the test now lets through a reference that is an analyzer and does not pass its assembly on.
- The generated `==`, `GetHashCode` and `ToString` of a record still recurse, and so do the type checkers' `Infer`
  methods. A very deep term can be folded, changed and compared by `TermNames`, and not by `==`.

Left as they are: Presburger's formulas, whose rewriting simplifies as it rejoins the parts and is not a plain fold;
`ArithmeticExpression` and `ExpressionNode`, which proof H replaces; and the other families, such as `FiniteFormula`,
`PropositionalFormula`, `LinearFormula` and `SimpleType`, which keep the recursions they had.

**H. One formula, several readings.** `HighLevelSynthesis` turns an `ArithmeticExpression` into gates, and
`ExpressionEvaluator` has a second formula type of its own that it runs and compiles to instructions. One description
takes the place of both.

Done when:
- one formula is evaluated, turned into gates, compiled, differentiated and given a cost, and no reading knows of
  another;
- it is evaluated over whole numbers, fractions and doubles by choosing the number type of proof E;
- the gates and the evaluation agree on every input of a small width;
- the derivative agrees with the one `DualNumber` gives;
- a reading that lacks a case does not compile.

Done 2026-12-25 (ARCHITECTURE.md §13.15). `ArithmeticExpression` is the one description, with quotients as well, and
`ExpressionNode` is gone. Its readings are `Evaluation`, `StackProgram`, `Differentiation`, `Pricing` and
`HighLevelSynthesis`, and a test reads from the source that none names another.

What the plan did not have:
- Proof E gives number types with a ring or a field, and a formula needs a quotient and the integers written in it too.
  `IArithmetic` is that contract, with a witness for a ring that divides with a remainder and one for a field.
- The gates compute on words that go around, and the library had no number type for those. `WrappedInteger` is one, so
  the gates and the evaluation are compared as they are: every formula of one operation on every input of four bits,
  and of two on every input of three.

**I. Rewriting by laws.** `RewriteSystem` applies whatever rules it is given and takes them on trust. Here each rule
names the law it rests on, and the law has the strength of proof E.

Done when:
- a formula over whole numbers and the same formula over doubles get different sets of rules, and regrouping a sum of
  doubles is refused unless the caller accepts the stated error;
- every rewrite is checked by evaluating both sides over fractions;
- of several equal formulas the cheapest is chosen by a cost that was measured, and the choice says which measurement it
  used;
- a planted false rule, x − x → 1, is caught.

Done 2026-12-25 (ARCHITECTURE.md §13.15). Numbers say of each `ArithmeticLaw` whether they keep it exactly, up to a
stated error or not at all. `ArithmeticRules.KeptBy` gives the rules for one kind of numbers, and `ArithmeticRewriter`
refuses any other. `Cheapest` compares the formulas that the rules reach and says how it chose.

What changed on the way:
- Evaluating both sides over fractions became a proof. Two formulas that agree on a grid with one point more than the
  degree in each input are one fraction, and each rule is checked that way when it is made.
- Equal values are not enough. x → x·y / y has the same value wherever both sides have one, and no value where y is 0.
  A rule that brings in a new divisor is refused.
- Fractions cannot tell whether a rule names the right law, because they keep all of them. The tests try each rule over
  three-bit words and over integers, where a rule holds exactly when its law is kept.
- `RewriteSystem`, and the matching under it, now works on any family of terms and not only on `Term`.

Left open: the cost of a formula over doubles in time, which needs a quiet machine; the gates are a measured cost that
does not. The search keeps every formula whole, so a sum of more than five or six terms has more ways to be written than
the limit allows. The answer says when that happened.

**J. Reading and changing one part of a nested value.** Describe the place once and get reading, replacing and undoing
from it. Records in the library are changed with `with`, and changing a part deep inside takes one `with` for each
level.

Done when:
- the three laws hold on generated values: reading what was just put gives it back, putting back what was read changes
  nothing, and putting twice equals putting once;
- places compose, and a place that may be absent says so in its type;
- proof G's description gives the places of a shape, and one real change to a nested value in the library uses them.

Done 2026-12-25 (ARCHITECTURE.md §13.16). `Place` and `OptionalPlace` are in `Products/Places/`, and the generator of
proof G writes a place for every case and every parameter of a family. System F's renaming of a type variable goes
through them: the cases with a type written in them are listed once, and finding the type variables in use reads
through the same list, where it was a reading with five methods.

Undoing is by place and not by keeping the earlier value. The undo puts one part back, and a change made elsewhere since
then stays.

With this one the ten proofs are done, apart from the timings that wait for a quiet machine.

#### Batch 3: make nomos see it

- One graph of relationships, compared with the code. DSA already declares 13 kinds (`RelationshipKind`). Missing
  are *provides*, *establishes*, *preserves*, *keeps results of*, *maintains* and *verified by*. The compiler
  supplies the observed side: calls, type arguments and construction.
- Rules N147 to N172, tried first on the proofs, each with a case that must fail.
- Each law records how strongly it is supported: stated, tried on examples, tried on generated cases, tried on
  every case of a finite domain, proved, or refuted. This extends N113.

#### Batch 4: move one family at a time

A family moves as soon as its composed version works. It does not wait for the other proofs, for batch 3, for the 918
types without a contract or for the open roots of other families. A family declares the contracts of its own types when it
moves, and a root is settled by the first family that needs it. Every family gets the full description along the thirteen dimensions: nomos reads what the code shows, a model
drafts the rest, and nomos compares the draft with the code (*Where AI fits*). Nobody keeps it up by hand. Look for a
shared mechanism in each family first, starting with: stacks, queues and deques; array lists; linked lists; binary
heaps; search trees; hash tables; caches; disjoint sets; tries; graph traversal; shortest paths; sorting; dynamic
programming; and spatial partitions.

Done for a family when nothing depends on its old paths, the generated pages are fresh and the full gate passes.

**Heaps and priority queues, moved 2026-12-25.** `DataStructures/Graphs/Dags/Trees/Heaps/` and
`DataStructures/Capabilities/PriorityQueues/` are gone. What a priority queue answers lives in
`Relations/Orders/PriorityQueues/`, with the queues built from no tree. Each heap lives under the shape its elements are
kept in, below `Relations/Graphs/Acyclic/Forests/`: several trees (`Heaps/`), one tree of any arity (`Trees/Heaps/`),
linked binary nodes (`Trees/Binary/Heaps/`), and the complete tree packed into an array (`Trees/Complete/Heaps/`). The
complete tree itself is one folder up, in `Trees/Complete/`, because it holds before any order is asked of it.

The move showed one thing filed by its first user rather than by what it is. `HeapArray` is a growable buffer that knows
of no tree, and `Sequences/Arrays/` builds `GrowableIndexedBuffer` from it, so keeping it with the heaps closed a cycle of
folders. It is with the arrays now, and what makes it a tree - `HeapArraySuccessors`, `HeapArraySlots`,
`HeapArrayVertices` - is with the complete trees.

It showed a second one. The chain of proof C, from `PositionalForest` down, checks its first step with the topological sort,
and the sort reads the priority queues. Beside the plain shapes the chain made every tree depend on that sort, and the
heaps with it, so each step is in a `Positional/` folder under its shape now.

The composed heaps were there before the move: `ComposedHeap` over order, shape, storage and maintenance, and
`MeldableHeap` over a node and a meld choice (proof D). The heaps written by hand stay beside them.

**Graphs, trees and the orders kept in them, moved 2026-12-25.** `DataStructures/Graphs/`, `Algorithms/Graphs/`, the
capability folders `OrderedSets`, `Ancestry`, `Partitions`, `Flow` and `Matching`, and the xor sets of
`DataStructures/Associative/Bitwise/` are gone: about 980 files, two thirds of them structures and a third computations.

- **A structure is under the shape it is built from.** `Relations/Graphs/` is any graph, `Acyclic/` adds that there is no
  cycle, `Acyclic/Forests/` adds one parent at most, and `Acyclic/Forests/Trees/` adds the one root. So `Dags/Trees/`
  became three steps. Fenwick trees and disjoint sets are forests, because they hold a parent step and no single root.
  Under `Trees/` are `Binary/`, `Bounded/`, `Quad/`, `Complete/` and `Tries/`, and under `Binary/` the search trees with
  their balanced and augmented refinements and the segment trees.
- **A computation is with the contract it establishes, or else the weakest it asks for.** Traversals, shortest paths,
  reductions and flow ask for a graph; one fold asks for an acyclic one; metrics and paths ask for a tree. Topological
  sorting takes any graph and is under `Acyclic/`, because an order of all the vertices is what shows there is no cycle.
  `TreeShapeCheck` is under `Trees/` for the same reason. `AlgorithmTierTests` holds every static class here to this and
  lists those two with their reasons.
- **Contracts that several shapes answer** are in `Relations/Orders/` (ordered sets, bit-pattern sets, priority queues)
  and `Relations/Equivalences/`.

What the move showed:

- **Deadlock detection searched for a cycle by itself.** It asks `TopologicalSort.TrySort` now. It was one of four
  unrelated analyses in `CompilerAnalyses.cs`, named after the course they came from; each is with its contract now.
- **Two pairs of files were split only by the old line between structures and algorithms:** the heaps that sift by a walk
  (`HeapByTopology`, `WalkSift`) and the right-to-left views of a binary tree. They are with their structures.
- **`IHeapOrder` read the heaps** for the sake of one link in a comment, which closed a cycle of folders. A question
  names no answer.

The composed version this family was missing is the interval tree: `ComposedIntervalOverlaps` is the composed search tree
ordered by start, with the largest end as its summary and any balance. Under the priority balance it is the hand-written
`IntervalSearchTree` node for node, which a test checks, and both pass the same law suite. How the two compare in time is
not measured; that waits for a quiet machine.

**Folds stay with the graphs for now.** `IFoldAlgebra` and its engines are in `Folding/` under the shape they ask for.
Proof G makes `Recursion/`; if its fold over an arbitrary shape uses these engines, they move there with it.

**Sequences, maps and the questions asked of them, moved 2026-12-25.** `DataStructures/` is gone, and with it
`Algorithms/Sequences/`, `Algorithms/Ranges/`, `Algorithms/Associative/`, `Algorithms/Partitions/` and
`Algorithms/Prefixes/`: 506 files.

- **A sequence is a product indexed by its positions.** Everything that holds one is under `Products/Sequences/`: arrays,
  linked lists, circular buffers, deques with their stacks and queues, cursors, sorted arrays and text, and beside them
  what is computed over a sequence and changes nothing in it - searching, selection, scans, sliding windows, patterns.
- **Sorting is a transformation.** It rearranges a sequence, so it is in `Transformations/Sorting/`.
- **A question about a combined value is an operation's.** The range-query and window contracts are in
  `Operations/Aggregation/`, and hold no implementation. Each answer is under its shape: prefix sums and square-root
  blocks with the sequences, Fenwick trees with the forests, segment trees with the binary trees.
- **A map is a relation with one value for each key.** `Relations/Maps/` has the hash table, the scanned and sorted maps,
  alphabets and the probabilistic sets. Intervals, prefixes, frontiers and ordered sets are orders and are in
  `Relations/Orders/`; points and rectangles are in `Relations/Spaces/`.
- **What is built from no shape is a value:** the shared constants, `Verified` and the scope identities, in `Values/`.

What the move showed:

- **The satisfiability solver was filed inside term rewriting.** `CnfSat` works on clauses and reads no term, but shared
  a file with `RewriteSystem`. It has its own file now, beside the circuit encoding that calls it.
- **`CompressedCoordinates` and `SuffixTree` were placed by the old line between structures and algorithms**, and their
  comments argued for it. Both are with their shape, and the arguments are gone.
- **An alias in `SuffixTree` worked around a folder named like its type.** The folder has another name now, and the alias
  is gone.

**Numbers and their algebra, moved 2026-12-25.** `Domain/Mathematics/Algebra/` keeps no monoid, semiring, ring, field,
modulus or number. What an operation promises is in `Operations/`: monoids and groups, then semirings, rings, fields and
residues, each folder adding a law to the one around it. The numbers are in `Values/Numbers/`, from integers made of words
to complex numbers, with their notation. The permutations are in `Transformations/`, beside the sorts.

These were written several times and are written once now:

| What | Times before | Where it is now |
| --- | --- | --- |
| The remainder that is never negative | 19 | `LeastResidue` |
| Combining n copies of a value | 10: four by doubling, six one at a time | `RepeatedCombination` |
| The greatest common divisor | 4: one public, three private | `GreatestCommonDivisor`, and `EuclideanAlgorithm` for any ring that divides |
| Euclid's algorithm with Bézout's coefficients | 2 | `EuclideanAlgorithm.WithCoefficients` |
| The inverse modulo a number | 3: one public, two private | `ModularInverse` |

**Gaussian elimination, written once 2026-12-25.** It was written eight times: for any field, for residues, for a system,
an inverse, a determinant, a rank and a factorization of rounded numbers, and for the rank of a matroid. The loops differed
in two things, and both are type arguments of `GaussianElimination` now: the arithmetic (`IEliminationArithmetic`) and the rule
that chooses the next row (`IPivotRule`). Every caller keeps its own rule about what counts as 0, because each has its
reason.

- **One answer was wrong.** The inverse of a metric tensor called every pivot below 1e-12 a 0, whatever the size of the other
  entries, and refused a sphere of radius 1e-7 as singular. It calls `LinearSystem.Inverse` now, which compares with the matrix.
- **What stays apart.** A modulus that is not prime has residues without an inverse, and so do the integers.
  `ResidueRingLinearSystem` and `AbelianInvariants` diagonalize instead, by Bézout's coefficients: another algorithm, still
  written twice.

**Searching a graph, written once 2026-12-25.** Shortest, widest and cheapest paths, the fewest steps, arrival times and
Prim's tree were ten loops in ten files. Four more were private copies in files of strategies. All of them take an open
vertex, look along its edges and keep the better ways. `GraphSearch` is that loop, and a search is what it passes in: which
open vertex comes next, what one more edge does to a way, and what ends it.

- **Everything reached from here, once.** Nineteen loops in fifteen files had a queue or a stack and a set of what was seen: the
  states of an automaton, the images of a weight, the objects a collector keeps, the resting places of a piece. Eighteen call
  `ReachableVertices` now, and the rank of a graphic matroid counts the unions of a disjoint set instead.
- **Five names said more than the code did.** On a board, A*, jump points, any-angle paths and the repaired distances were
  one breadth-first loop. The contraction hierarchy searched the whole graph. Each is the algorithm it is named for now,
  checked against flooding, clipping or relaxation written out in its test.
- **One answer was wrong.** The shortest simple paths were priced by the first of several edges between two vertices, not
  by the lightest.
- **What stays apart.** A loop that carries something else along an edge keeps its own: colours and turns that must agree,
  the residual edge of a flow, a coset that is merged on the way. So do the tree and region walks, whose frames are
  measured, and the walk engines, which come next.
- **Timings owed.** Dijkstra, A*, decrease-key, Prim, the semiring search and the arrival times on a grid go through the
  shared loop unmeasured. An older note put `GridEarliestArrival` at 5 to 11% for a call that is not inlined.

**A matrix product, written once 2026-12-25.** Proof B made the step of a weighted relation one engine. The step after it was
still written by hand in twelve places: two relations one after the other, which is what a matrix product is.
`WeightedComposition` is that, made of the step's own inner loop, and it takes relations and not tables, so a list of edges, a
table and a compressed matrix can each stand on either side.

- **What a matrix is made of is not what it does.** `MatrixProduct` gives the composition for entries in two dimensions, as rows
  or row after row, over any semiring. Circuits, quantum channels, gate synthesis, the measurement of a verifier, linear
  systems, chain complexes, matrix modules and maps between finite spaces call it.
- **What follows from being a ring is not written for matrices.** `MatrixRing` is the ring of square matrices, so powers
  (`RepeatedCombination`) count walks, and matrices of matrices are the same type again. `CommutatorAlgebra` was for matrices
  and is the bracket of any ring now.
- **Three more matrices are computed when read.** `TensorWeights` puts two relations side by side and replaces three written-out
  tensor products. `CommutingEquations` are the equations of the maps that commute with an operator, which Morita equivalence and
  the Weyl pair each built by hand. `RealForm` is a complex matrix as a real one, so complex rank needs no elimination of its own.
- **A triangle is solved in one place.** `TriangularSystem` works from the first row or from the last, over any relation and any
  arithmetic, and what stands on the diagonal is a parameter (`IDiagonal`): stored beside the matrix, 1, or the gap to an
  eigenvalue. Eleven solves in six files were written by hand. The other triangle is the same matrix read with
  `TransposedWeights`, which also replaces four transposed copies.
- **What stays apart.** A solver that updates a block in place, such as a factorization, is not a product into a new matrix.
  `RiemannianCurvature`, whose sums over an index stood apart as well, goes through the shared product since its metrics were
  rewritten. A band of three diagonals is solved without a table.
- **Timing owed.** `RealMatrix.Product` skips a factor of 0 and goes through the shared loop, and the factorizations solve through
  `TriangularSystem`, both unmeasured.

**Families whose members were copies, 2026-12-25.** A family can have many configurations and still be one mechanism written
out several times. A search for loops that two library files share found that in searches, trees, queues and everything timed.
What is special is now what is general with one part swapped, wherever the parts allow it.

- **Halving a range is one step.** `SearchRange` holds the positions still open and narrows them by an answer. Thirteen
  searches had their own low, high and middle. They keep their own loops: the step is a value, so the question asked in each
  round stays a direct call.
- **A search tree is a node, a way down and a way to relink.** `BinaryNode` is the node. `SearchTreeDescent` finds, ranks and
  selects in every tree. `LeftLeaningLinks` and `PriorityLinks` insert and remove for the plain and the order-statistic form
  alike, and what a tree keeps below each node is a parameter (`ISearchNodeKind`). `LeftLeaningRedBlackTree` could only insert,
  and can remove now, because its order-statistic form could.
- **An indexed heap is a heap.** The heap sits on a buffer that records where each key is as entries are written
  (`KeyedEntries`), so any tree shape and any sift serve. Two indexed heaps with sifts of their own are gone. `IndexedHeap`
  stays as the dense version written by hand.
- **An ordered set is an indexed queue** (`OrderedSetAsIndexedQueue`), so Dijkstra's frontier can be any balanced tree or a
  skip list.
- **An expiring set is an indexed queue** whose priorities are the moments its keys lapse at (`IndexedExpirySet`). A deadline
  queue cannot move an item, so what waits in one skips the turns of keys that moved on; that is one body now
  (`TimedEntries`), where two caches and a set each had it. `DeadlineQueue` is `PriorityDeadlineQueue` over the heap.
- **Time only moves on**, and `ForwardTime` says so for twelve structures that each checked it.
- **A melding heap is a merge.** `MeldedTree` is the queue around it for the pairing, leftist, skew, randomized and composed
  heaps. The merges written by hand stay.
- **A dual is the same thing in the opposite order.** The greatest fixed point is the least one in `OppositeLattice`. The
  arithmetical and the polynomial hierarchy were one file under two names, and are one type (`AlternationClass`) over what
  quantifiers are put in front of (`IAlternationBase`).
- **A law of a relation is asked of the relation.** `RelationLaws` answers reflexive, symmetric, transitive and what is made of
  them for any weighted relation over truth values. Frames, forcing, provability and mereology each had their own loops.
- **One loop each** for the inverse of an arrangement (`Permutation.PlacesOf`, eight copies), a polynomial's value
  (`HornerRule`, six, two of them for real coefficients at a complex point), every choice of items (`Subsequences`, three),
  the number of inversions, and a moved bit mask. Karger's cuts use the library's disjoint sets.
- **A cache ranks its entries.** Least recently used, least frequently used and first in, first out differ in what an entry is
  ranked by (`IUseRanking`), so `RankedEvictionPolicy` and `ScanCache` are one body for all of them.
- **A game on heaps is its moves.** `HeapGrundyTable` fills the table for any `IHeapMoves`. The octal games and the
  take-and-break games were two copies.
- **A sketch is its reading.** Count-min and count sketch add in the same way and read differently (`ISketchReading`).
  Misra-Gries and space-saving keep the same counters and differ in what happens when all are in use (`IFullCounters`).
- **One algebra of finite sums, 2026-12-25.** Nine types were a dictionary from things to coefficients with a hand-written
  product: polynomials in several variables twice, Laurent polynomials, functions under Dirichlet's convolution, words with
  coefficients, group algebras of two groups, blades, and the elements of a minimal model. Each is `FormalSum` now, and its
  product is what the product of the things gives (`MonoidAlgebra`). Changing the things, their product or the ring changes
  the algebra, so polynomials over any ring, Gröbner bases over any field under any monomial order, and the Hopf algebra of
  every group came without code of their own. An operad's operations with coefficients are the same step (`LinearOperad`).
- **Where the algebra stops.** A Clifford algebra multiplies blades with a sign and a square, so its product gives a factor
  beside the thing. `ExtendBilinearly` takes that factor, which is why it is the primitive and not the monoid. `Polynomial`
  stays apart with its coefficients in an array, and is compared with the sums over whole numbers.
- **Convolution is one step** (`Convolution`), whether it multiplies polynomials, counts models by size, finds the law of a sum of
  draws or joins two linear systems. As a monoid it can be folded, scanned and raised to a power, so counting models takes the
  other parts' product from `ExceptSelf`, and the law of n draws is `RepeatedCombination`.
- **Everything that changes at once is one loop** (`SynchronousSteps`): the Life boards, Markov chains, PageRank and mesh smoothing
  give it a step. Elementary automata can now run for many generations as well, and a page without links costs PageRank one
  addition and no longer a pass over all pages.
- **The exterior algebra on two generators was a table.** `KoszulComplex` takes any list of numbers and uses `CliffordAlgebra`
  with zero squares, so its homology is known in advance and tested.
- **What sharing found.** A leaf of the leftist heap had rank 0 and not 1, so a single child could stay on the right. The
  left-leaning tree reddened its root before a removal for no effect.
- **What stays apart.** `ExpiringSet` knows that every life is of one length, so a plain queue holds them in order. The
  smallest-first dense heap and the merges by hand are the versions the composed ones are compared with.
- **Timing owed.** `BinarySearch` on `SearchRange`, the shared descents and links, `DaryHeap`, `ComposedIndexedHeap`, the melding
  heaps and the caches, each against the code before.

**What makes a special case, read from the compiled code, 2026-12-25.** The 22 records of how two ideas are related were
backed by one check, that the two sides use a common part. Two unrelated types can use a common part, so that says little.

- **A type parameter with a contract is a place for a part.** Whoever puts a type of its own choice there makes a special case.
  The Library pages list this for the whole library ("What is made by giving a general computation its parts"), and nobody has
  to write it down.
- **Each kind of evidence is counted apart:** somebody wrote the relation down, the sides share a part, one side is built from
  the other, it chooses a part that the other leaves open, one test runs both, times were kept, a program wrote one side out
  from the other. None of them stands for another. That two versions agree does not make one a case of the other.
- **What a test runs is read from the compiled tests**, through its calls, its tables of versions and the classes that fill in
  an abstract test. A comment that mentions a type does not count, and neither does asking for its name. Five records had no test
  that ran two of their versions, and have one now.
- **A type that a program wrote is listed with the type it was written from** (`WrittenOut`), because it calls nothing of it.
- **Learning is built after the tests now**, because it reads them. A test that does not compile stops the generator.

**How a problem is solved from the library, read from the compiled code, 2026-12-25.** The review asked for roles on all 2,250
strategies, of which 94 had one, and for a page that shows a problem as a chain of steps down to the general computation. Most of
that is a fact of the code, so it is read and not written:

- **A strategy is made in one of four ways:** from a general computation whose parts it chooses, with the library, from what a
  program wrote out, or by hand. `StrategyMaking` reads this for every strategy, so none is without an answer.
- **The role `Composed` is gone.** It said by hand, on 47 strategies, what the code says for all of them. The roles that are left
  say what a strategy is for, which only a person knows. One written by hand in a curated problem still has to carry a role.
- **A problem's page follows each strategy down.** The minutes to reach all by Dijkstra are `ShortestPath.Dijkstra`, which is
  `ShortestPath.Explore` with a heap, which is `GraphSearch.Run` with the sum of the weights. Each step names the part it chooses.
- **It names the problems that are one part away.** The maximum depth and the diameter of a tree are the same fold with
  another algebra. What kind of number or vertex the part is about is no difference.
- **`ProblemsByComputation.md` turns this around:** each general computation with the problems that come from it, by the part they
  choose, the most used first. The problems with only strategies by hand are counted there, and are the work that is left.
- **Limit.** A part that is passed as a function has no type to read, so such a strategy counts as made with the library.

**A loop is in the library once, checked 2026-12-25.** The rule that a computation has one place was kept by reading. A search
for loops that say the same thing under other names found what reading had missed:

- **The lists of a vertex's neighbours were built by hand in ten files.** `NeighborLists` builds them, along the edges, against
  them or both ways. Closeness built them again for every vertex, and does it once now.
- **Four questions were a cycle test:** deadlock, a preference that goes round, a Morse matching, and the topological order that
  answers it. They ask `TopologicalSort.HasCycle`.
- **Four structures summed a stretch of their values with their own loop.** `Scan.Total` does it, in order and with no law asked,
  so it serves values whose combination is not associative too.
- **The approximate tour had its own Prim, and the closure of an ontology a loop for every rule.** The tour asks
  `MinimumSpanningTree`. The ontology says what each fact leads to and repeats until nothing is new.
- **`CopiedLoopsTests` keeps it so.** It compares the shape of every loop in the library with every other, with names left out. Two
  places may be alike on purpose, and are listed with the reason: the row queries, whose type is fixed so that a call is direct,
  the two directions of the dancing links, and the two walks of the counted trie.
- **Limit.** It sees loops of 28 tokens and more that are nearly in the same order. The same idea written another way is for
  the page of what is derived from what to show.

**The computations, the mechanisms and the mathematics, moved 2026-12-25.** `Algorithms/`, `Mechanisms/` and
`Domain/Mathematics/` are gone, 1,765 files in one step, because the mathematics of space and the computations over it
read each other. The library's families are now the seven roots of the tree and `Domain/`. The numbers and what combines
them moved in the commit before, with proof E.

- **Orders, graphs and spaces are relations.** `Relations/Orders/` has the lattices, fixed points, ordinals and
  preferences; `Relations/Structures/` the finite structures a formula is read in; `Relations/Graphs/` the Kripke frames,
  automata, categories, proofs and typed terms, each at the kind of graph it is; `Relations/Constraints/` what a
  constraint solver searches; `Relations/Spaces/` lattices of points, norms, convex sets, manifolds, complexes and forms.
- **Modules and measures are operations.** An algebra, a Lie algebra and a representation are modules with one more
  product. A distribution is a measure whose whole is 1, so entropy, estimates and tests are under `Operations/Measures/`.
- **A linear map is a transformation**, and so are the Fourier transform, elimination, a quantum channel and a code.
- **What has a state and a next state is a transition:** machines, chains, decision processes, protocols, games between
  players, and the five mechanisms, which are allocation, histories, rate limiters, retention and scheduling.
- **What says something about the world went to `Domain/`:** physics, economics, chemistry and media.

What the move showed:

- **Twelve files were named for a subject and held several unrelated types**, such as `ClassicLearning` and
  `NetworkingAlgorithms`. Each type has its own file now, with the shape it is built from.
- **`OnlineStatistics` repeated `RunningMoments`.** Its other two methods are `MajorityVote` and `Quickselect`.
- **`ILieAlgebra` declared a class of matrices beside the contract**, which was the only cycle between two families.
- **The rule about mechanisms names their folders now.** Being a transition is not enough to be a mechanism: a walk on a
  graph's machine is a transition, and any family may read it. The five folders are the ones whose rule the caller sees.
- **Fourteen methods of economics and physics wrote their own loop for something general.** The rule that a fact about
  the world computes no algorithm read them for the first time. Two golden-section searches are one `GoldenSection`, the
  option price is a `BernsteinPolynomial` as a Bézier curve is, the normal distribution is `StandardNormal`, the lists of
  bundles, plans and basis elements are `BoundedTuples`, and the Ising model and the partition function are members of
  `ExponentialFamily`. The rest call `Scan`, `HeapSelection`, `FiniteDifferences` and `RealMatrix`.

#### Batch 5: domains, views and measurement

- **Domains add only their own laws.** Start with quantities and units: adding metres to seconds does not compile,
  and energy and torque stay different although their units agree. Then one flow network shared by electrical,
  thermal and hydraulic models. Assumptions and measured values are kept apart from laws.

  Quantities, units and laws done 2026-12-25 (ARCHITECTURE.md §13.17). A kind of quantity is one line that says how it
  follows from others, and the second generator of the library writes its arithmetic. The 19 files of formulas over bare
  numbers became one file for each law. What had stood in several of them is stated once: the share that a decay leaves
  stood in seven, and the orbital speed, the rest energy and the constants each in two or three. A decay in a
  compartment and the neuron's voltage are now stepped exactly and not by Euler's rule. Ten functions that only
  multiplied or divided two kinds are gone, because the operator between the kinds says the same.

  The flow network done 2026-12-25. `PotentialNetwork` finds the potentials of a graph whose branches conduct, over any
  numbers and by any elimination. `FlowNetwork` gives it units, and the compiler refuses a network whose flow is not its
  conductance times its difference. It is one type for walls, pipes, springs and circuits, those with coils, capacitors
  and ideal amplifiers included. The nodal analysis, the amplifier network and the quadratic placement each had their own
  equations; the first two are gone and the third asks the network.
- **Coordinate systems and identities get types** where two could be confused. A probability gets one too: 29 checks
  that a number lies between 0 and 1 are spread over 17 files.

  The numbers from 0 to 1 done 2026-12-25. `UnitInterval` checks a number once. It is named after the set and not after
  probability, because degrees of truth, shares and places on a curve are the same numbers with the same products,
  complements and mixtures. 25 files use it instead of checking for themselves, and fourteen of the old checks let
  "not a number" pass.

  The places of a board done 2026-12-25. A place (`GridCell`), a move (`GridStep`) and an extent (`GridSize`) are three
  types with the operations that make sense: a place and a move give a place, two places give a move, and two places
  have no sum. The searches, the routes and the motion planner take them. A judged solution keeps its own pairs of
  numbers, because it may not lean on the library, and turns them into cells where it calls it. Points of the plane, the
  steps of the triangular lattice and the wires of a circuit are open.
- **The formulas of the domains use proof H's description**, starting with those that already have two uses, such as
  evaluating and differentiating.
- **A type for each state of a lifecycle**, wherever the library has one: opened and closed, building and built. C#
  cannot stop a caller from keeping the object in its old state, so the old one refuses to be used and a test shows it.

  Four done 2026-12-25. `MvccStore` is touched only through an `OpenTransaction`, where a number stood for one before.
  `TwoPhaseLockTable` gives a growing transaction that takes locks and a releasing one that gives them back. A prover of
  a colouring can be asked to open only once it has committed. A node of a `ComputationGraph` is made from nodes that
  exist and has its value at once, so the check for a cycle and the state "not computed yet" are gone.
- Split `StrategyDimensionDeclarations.cs` (7,152 lines) by family and generate the combined list. Done 2026-12-25: each
  of the 79 families declares its dimensions in a file beside its configurations, and the list gathers those files by
  itself.
- Time construction, traversal, conversion and output separately in the tree benchmarks.
- Generate the views named under *The tree*.

#### Batch 6: derivations that run, and results that follow a change

From the owner's discussion of 2026-12-25 about recursive strategies, refined where it looked only one step ahead.

- **A special case is built once from its general case.** The learning pages say which mechanism specializes which. That
  claim now has to be shown in code: the special case is the general one with one part exchanged.

  Done 2026-12-25. Of twenty such pairs nine shared nothing before, and none is apart now. A fold is a recurrence over its
  vertices (`FoldRecurrence`) and a recurrence is a fold over its states (`RecurrenceFold`). Shortest walks are a
  recurrence over the edges left (`ShortestWalk`). Exhaustive search is branch and bound without a bound
  (`ExhaustiveSearch`), and exact covers come from plain backtracking (`CoverBacktracking`). Components come from uniting
  the ends of edges (`EdgeUnions`), and strongly connected ones from contracting cycles (`CycleContraction`). A binary fold
  is a tree fold over slots (`SlotTreeFold`), a suffix tree starts as a plain trie (`SuffixTrie`), and backward induction
  is a deeper and deeper search (`IterativeDeepening`). The dedicated versions stay, because they are faster, and tests
  hold them against the derivation. Two guards refuse a new pair that shares nothing or is not compared.
- **A special program is worked out from the general one, and both stay.** From the discussion's part on deriving programs
  (2026-12-25, evening): composing and generating are two ways to the same strategy, and either can stand in the other.

  Done 2026-12-25 for folds. The library's own general fold is run at a vertex about which nothing is known. Whether a
  place is taken is a question, and the fold is run once for each way the answers can fall (`OracleDecisionTree`). What it
  gives is a formula, and a question goes when a law of the algebra makes both of its answers one formula. The generator
  tries the laws from the weakest up and names the one it needed. So `FoldRecurrence` becomes `TwoSlotFoldRecurrence`
  (two places, any algebra), `BinaryPathSum` (any semiring) and `WrittenOutPathSums`, which are the programs a person
  writes for size, height, nearest leaf, diameter and greatest path sum. Those five are one sum over paths in different
  semirings, and LeetCode 104, 111, 124 and 543 each hold it composed and written out beside the version by hand. The steps
  are on a generated page, [folds of a binary tree](DSAExperimentation.Learning/Generated/Derivations/BinaryTreeFolds.md).

  Where this differs from the discussion: its generator holds templates of the algorithm, and this one holds none. Its two
  contracts, step and plan, are one here (`IRecurrence`), because an evaluator is itself a recurrence; `LayeredRecurrence`
  puts any mix of general, written-out and remembering ones on top of each other, and tests try every mix three deep.

  Done 2026-12-25 for stretches with a given sum. `StretchSum` is one sum over the places before each place: the keys say
  which stretches are looked for, the worth what one adds, the semiring whether they are counted or the longest is found,
  and the earlier places are listed or summed up by key. A step can be taken back, so the same sum runs down a tree.
  LeetCode 437, 523, 560 and 1124 hold it beside the versions by hand; 325, 525, 930, 974 and 1248 are left to do.

  Done 2026-12-25 for walks along a line, which is a table that keeps only what it still needs. `WalkSumRecurrence` adds up
  the walks of any graph without cycles, in any semiring, with a weight on each edge. Over `LineOfSteps` it is LeetCode 70,
  91, 198, 509, 746 and 1137, and `LineWalks` works it out place after place. The generator runs that recurrence at the
  first places and reads off the loop: `ShortStepWalks` for a longest step of two or three and any weights, and
  `WrittenOutWalks` with everything fixed. Whether the first places need formulas of their own follows from one question,
  whether a weight would be asked for a step from before the beginning. The steps are on a generated page,
  [walks along a line](DSAExperimentation.Learning/Generated/Derivations/WalksAlongALine.md).
  A line may also list its steps in place of taking every step up to a longest one: `LineOfListedSteps` holds LeetCode 322
  and 377, and 139 where a word is a step that must also match the text.

  Done 2026-12-25 for a fold that needs another fold's results. `AssistedFold` has three ways to it, each worked out of the
  one before: `Afresh` folds the help again at every vertex, `InPairs` hands it up beside the result, and `KeptAside` leaves
  a total in one place while the helps travel. LeetCode 110, 124, 543 and 1373 are read through it, and `LinearExtensions`
  counts the orders of a tree for 1569 and 1916.

  Done 2026-12-25 for results that are known without work. `ShortcutRecurrence` tries what is known first and leaves the
  rest to the recurrence, at every state again. What is known can be an earlier run's results, a plain case or a theorem.
  `PerfectPathSums` is the theorem: below a vertex of a complete tree whose two outer sides are equally long, the sum over
  all paths follows from the height, in any semiring. So the vertices of a complete tree are counted in O(log² n), and
  LeetCode 919 keeps one number in place of a queue of nodes. In LeetCode 558 the plain case is a side of one colour.

  Where this differs from the discussion: it attached a stored count to a certified tree, with a certificate that can go
  stale when the tree changes. Here the shortcut reads the tree as it is, so nothing can go stale, and it works below every
  vertex and not at the root only. The equal weights are said by the type. That the tree is complete is the caller's to know,
  and a test shows the wrong answer that a tree without this gives.

  Next, in this order:
  - *The same walks over other graphs.* A line with a given set of steps (139, 279, 322, 377, 983) and a grid (62, 63, 64,
    120, 931) are the same recurrence with other edges, and a longest step that is not known before the run.
  - *The same generator for programs of a fixed size:* comparison sorts of a given length, small matrices and heaps of a
    given arity.
  - *One part of a result kept aside.* The interview form of 124 and 543 keeps the best path in a variable outside the
    recursion. That is a step from the pair, and it is allowed because keeping the greatest does not depend on the order.
- **A result follows a change of its input.** The original computation stays the definition. What keeps its result up to
  date is a strategy that can be exchanged, checked against the original and valued by measurement.

  Built 2026-12-25 for folds over graphs without cycles. `EditableDag` is a graph whose rows can be edited; it refuses a
  cycle and then has changed nothing. `MaintainedFold` keeps the results, and two parts of it are exchanged freely: which
  vertices are repaired (`PushInOrder` all that a change reaches, `PullOnDemand` only what is asked for) and what is done
  at one of them (`RecombineChildren` for any algebra, `AddDifferences` for a commutative group, `KeepChildTree` for a
  monoid). `RecomputedFold` folds afresh and is what all six pairs are compared with. `ComputationGraph` is now one of
  them with a formula at each vertex. Learning has the concept as "Maintained fold"; a segment tree is its special case.

  Where the discussion's version looked only one step ahead: it checked the whole graph for cycles at each edit (here
  only the places between the two ends of a new edge, `ShiftedOrder`); it copied whole columns to make an edit atomic
  (here the edit itself is undone); it always repaired everything at once; and it gave a vertex two children at most.
  Counting the unfinished children of each vertex, the usual third way to order the repairs, was looked at and left out:
  the counts have to be set up over everything a change could reach, which gives up the saving of a change that ends
  early.

  Open: the timings (`FoldMaintenanceBenchmarks`) wait for a quiet machine. Keeping results of recurrences, whose states
  are found on the way, is the next larger step and not this one.
- **One derivative, stated by the function itself.** Metrics, Lagrangians and brackets state a function once, and its
  derivative follows from it.

  Built 2026-12-25. Eight places wrote differences of their own, with five different steps, and a metric stated its
  derivatives beside its components, so the two could contradict each other. Now `ISmoothFunction` is a function stated once
  over any `ISmoothNumber`. Over `RealNumber` it gives its value and over `DualNumber` its derivative as well; a dual number
  over dual numbers gives the second. `PartialDerivative` and `PoissonBracket` are such functions again, so they nest:
  Jacobi's identity can be evaluated. A metric states its components and nothing else. `MetricAtPoint` works out the
  connection, the curvature and the divergence of Einstein's tensor, each as the same class one infinitesimal deeper.

  Metrics are now put together as well. `FlatMetric` covers the space of Euclid and Minkowski's spacetime, `ProductMetric` a
  static spacetime, the polar plane and the sphere, and with time and distance in front the space around a star. That this
  one holds no matter comes out of its curvature. A `YangMills` potential is one `U1Connection` along each generator, and
  only the commutator is its own.

  What it changed: tolerances of 1e-3 to 1e-5 became 1e-9, and tests now compare to 13 digits instead of 4 or 5.
  `FiniteDifferences` stays for functions known only by their values, such as the best value of a problem.

  Its cost: C# has no generic lambda, so a function that is no `SmoothFormula` needs a small type of its own.
- **A contract stays open.** The discussion asks for a provider from outside for every dimension that is said to be
  open, because an algorithm could know its own implementations and no others while every test passes. 142 contracts had
  none. Writing 142 examples would show 142 cases. `OpenContractTests` shows all of them, also those nobody has written:
  no code of the library asks which implementation it was given. It found one that did. `Polynomial` promised to add any
  `IUnivariatePolynomial` and refused all but its own; it reads the coefficients through the contract now.

  Two proposals beside it need nothing new. *Which strategy was entered* is open only where code chooses at run time.
  Here a strategy is a type argument, so what was passed is what runs. `RankSelect` does choose, by processor, and its
  tests compare both ways. *Every case exactly once* is what `PositionalTreeChainTests` already does: its counts of
  graphs, forests and trees come from formulas and from a second enumeration.

#### How progress is counted

Four counts, never merged into one score: steps built from their parent; steps usable on their own; parts swapped
in a test; and composed versions compared with a dedicated one. The number of configurations does not count.

#### Where AI fits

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

#### Where each proposed rule went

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

#### What the owner decided about the large changes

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
