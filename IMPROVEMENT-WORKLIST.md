# DSA improvement worklist

Prioritised from three read-only surveys of this repository (2026-10-01), then re-cut on
2026-10-03 against an external review of the testing and benchmarking layers. Every figure below
was measured on the tree, and where the review's count and the measurement differ, both are given.
Items are closed by the commits they name; what is still open says so.

---

## Open work ledger (2026-11-05)

Everything the owner has asked for that is not finished. It comes from a sweep of every request in
the working session that began on 2026-10-04 (typed messages, answers to questions, approved plans),
each checked against git. An item keeps its id until a commit closes it; close one by naming the
commit beside it, as the rest of this file does.

### Requested, in progress or not started

- **L1. Time units, English's number words and the per cent — DONE** (`c632570f`, `bffe4166`,
  `efa9abb8`). Opted into on 2026-11-02, written by another session, finished at the owner's request
  on 2026-11-05: probes 39 of 39 caught, no arm moved in an A/B, and ARCHITECTURE records them.
- **L2. The Domain TODO plan.** The owner's 47 TODOs in 14 Domain files, 2026-11-05: "i wouldnt
  drop these but i would organize them properly. not everything needs a problem that uses it, the
  problems are just the inspiration." A value fixed for a configuration is a constant (the owner's
  ruling of 2026-11-04). Done: B1 (`9727ac52`), B2 (`1330a351`), B3 (`08214dd8`), B4 (`d8a7dac8`),
  B5 (`8c4422bb`), B6 (`82fc8b68`, `a0b6d432`), B7 (`79134545`) and B8 (`5448d55a`). Left:
  - **B2, chess in Betza notation — DONE** (`1330a351`). LC 999's DirectRayWalk reads 22-28% slower
    on tier-1 code identical but for one field offset, and LC 1222 21-23% faster; neither has a
    code cause.
  - **B3, positional games — DONE** (`08214dd8`). Pentago, Quarto and strong play (alpha-beta,
    pattern evaluation) are L3's.
  - **B4, Latin squares — DONE** (`d8a7dac8`). A 4 × 4 grid is a test fixture, not a preset.
  - **B5, language — DONE** (`8c4422bb`). Open for the owner: digraphs beyond the plan's six (wh,
    gh, kn, wr, the vowel digraphs), accents other than Received Pronunciation (General American
    needs rhoticity), clicks, implosives and ejectives, and whether ñ is a letter of its own
    (collation).
  - **B6, numbers — DONE** in two commits: the mathematics, IEEE doubles, Roman numerals, digit
    groupings and the primes' facts (`82fc8b68`), then English number names composed in any scale,
    with LC 273's composer arm (`a0b6d432`). Not built: binary16 and binary32 as presets of one
    IEEE format witness. No covered problem reads the Roman numerals (LC 12 and 13 are not covered).
  - **B7, calendars — DONE** (`79134545`). English month and weekday names wait for LC 1185 or 1507;
    CalendarMonth/CalendarMonths and DnaBase/DnaBases both draw check-tree-legibility, unwaived.
  - **B8, metrics — DONE** (`5448d55a`), but for the A* heuristics, which keep their own `Math.Abs`:
    every form of reading the presets grew their tier-1 code (ManhattanHeuristic.Estimate 54 to
    60-68 bytes), so their tests hold them to the presets instead. GridDirections' TODO on other
    lattices stays for B9.
  - **B9, other lattices.** Hex and triangular tilings, Z^n, and Life on them; a plan of its own.
  - O8 below is this plan's open question.
- **L3. The games program.** 2026-11-02: "we should also include, go, checkers, connect 4, dominos,
  quatro, pentago, hex, reversi, five in a row, and other popular games that are a matter of logic,
  combinatorics, geometry, information or abstract strategy. also other games that arent purely
  logical or mathematical, but highly so, like rubik cube, tetris, etc. and like always generalized
  them as much as possible and make use of composition, generics and functional design." Planned
  with L5 and approved on 2026-11-05: the two interleave, games with no LeetCode problem get strong
  play of their own beyond the generic solvers, and game states are functional unless measured
  slower than make/unmake. The plan folds in L2's B3, B4 and B9.
  - Foundations first. Done (`0b7cf7f0`): the game contract (Domain/Mathematics/GameTheory),
    memoized negamax and Sprague-Grundy (Algorithms/GameSearch), with Nim Game, Stone Game III
    and Divisor Game adopting them; then (`bf24d183`) Stone Game I, II, IV, VII and VIII, Predict
    the Winner and Can I Win, while Stone Game V, VI and IX, Chalkboard XOR and Sum Game were
    judged not to fit (ARCHITECTURE §17.10). Retrograde analysis values games that cycle
    (`01384577`), with Cat and Mouse II adopting it; players and turns came with B3 (`08214dd8`).
    Alpha-beta with a transposition table and iterative deepening, and Connect Four's strong play
    on bit masks (`9dee5e01`); positions stay functional, the search measuring level with
    make/unmake (moves alone about 10% slower). Gomoku's strong play on a 256-bit board
    (`a032d25f`): five in a row by shifts behind the layer BitboardGame meets (IBitboardGame),
    standard gomoku's exactly five as an overline rule, victory by continuous fours, and the
    open-lines evaluation counted by shifts with the threats tried first. Permutation groups
    (`7237b9a0`): IGroup in the algebra chain, Domain/Mathematics/Groups (Permutation,
    PermutationCycles, SymmetricGroup<TDegree>), the sliding puzzle's parity law over the tiles'
    permutation and LC 765's cycle arm; they feed the Rubik cube. Polyominoes (`11dce4d6`):
    polyforms on any planar lattice, their fixed, one-sided and free orientations, tetrominoes and
    pentominoes as presets, growth's counts held to OEIS, and tilings as D8's exact cover
    (`c4c67b4d`); they feed Tetris. Left: lines and runs beyond B3's m,n,k lines, victory by
    continuous threats, and a forward-pruning axis that would let alpha-beta skip Gomoku's far
    cells (a change to the shared search, for the owner).
    Cat and Mouse I (LC 913) is not covered.
  - Then the families: k in a row (Connect Four's and Gomoku's rules are done, `08214dd8`, and
    their strong play, `9dee5e01` and `a032d25f`; Pentago and Quarto are left), capture (Go,
    Reversi, checkers), connection (Hex, on union-find), dominoes, Tetris, the Rubik cube
    n × n × n, Nim, Mastermind, Minesweeper and Lights Out.
- **L4. Element algebra into Domain/Mathematics — DONE** (`a78f0815`). Opted into on 2026-11-02:
  the group laws are mathematics, so they moved to Domain/Mathematics/Algebra under the
  mathematics' names, the owner's ruling of 2026-11-05 (IMonoid, IAbelianGroup, IIntegerModule;
  Addition, Minimum, Maximum, BitwiseXor).
- **L5. Compile-time composition of the data structures.** 2026-11-02: "isnt a trie just a
  specialized tree? same with suffictree, LazySegmenttree, fenwichtree, countedbittrie, segmenttree?
  can suffixarray, suffixtree, and suffixautomaton share code? ... shouldnt a singlylinkedlist be a
  constained doublylinkedlist?" 2026-11-03: "the idea is to make this compile time composable, so a
  data structure doesnt need logic it doesnt need at runtime, but can still show what each ds adds
  or removes compared to another one." The trie is done (`11b250e5` to `dc589c3d`). Planned with L3
  and approved on 2026-11-05. Left:
  - the trie family: BitTrie as the one trie over bits with no payload — DONE (`f034152b`), its
    key and node payload axes; LC 2932 runs on TwoFieldBitTrie, the flat bit set as a specialized
    strategy behind the max-XOR set contract (the owner's L6 choice, 2026-11-06), since its
    caller ran out of JIT inlining budget over the unified trie. CountedBitTrie — DONE
    (`9013b12b`): the one trie's count payload (CountedBitTrieNode over BinarySlots, its walks
    shared with BitTrie through TrieWalk's stepped walk and MaxXorWalk), with the pooled layout
    kept as PooledCountedBitTrie behind the XOR multiset contract (IXorMultiset), which all four
    users take: 40-byte object nodes allocated 14-64% more than 12-byte array slots in every one
    and ran 10-30% slower at LC 1803's and LC 2935's larger sizes (§13.9). SuffixTree as a
    compressed layout — DONE (`1c4934e7`): path compression is the one trie's axis (an edge-label
    witness and a walk beside the one-letter walk, which keeps its own code), and the suffix tree
    its configuration over a text, its queries at 1,000 letters 5-16% faster. Open for the
    owner: a compressed word trie (a radix tree, which needs edge splits on insert), a slot store
    for the suffix tree, and a lazy store for its leaves' empty maps;
  - the index-space trees: LazySegmentTree as SegmentTree with propagation a witness that
    compiles out is DONE (`dcdfa62d`, §13.10); the range Fenwick tree is the point tree over a
    product group, its two implicit trees named as step functions (`99374aaf`, §13.13). No segment
    tree, Fenwick tree or heap gets a topology witness: their nodes are indexes (§13.9's first
    test); §21.9 revises this once phase 2's value vertices exist. Open for the owner: LC 2528, 3515 and 3943 read single points only, so a range-add,
    point-query configuration would cut their queries to a quarter (a strategy change);
  - the substring indexes — DONE (`39d2a3d2`): contracts split by capability over the three
    structures, LCP queries beside the suffix array, the tree-to-array conversion, and AhoCorasick
    kept apart as their dual (§13.12);
  - linked lists — DONE (`70eb6c40`): one node, each configuration adding its own links, and
    CycleDetection on the forward link. The plan's struct links and Previous extension member were
    measured out (§13.11): they cost inline budget in LC 146's arm.
- **L6. A contract for every specialized layer.** 2026-11-03: a hand-written specialized structure
  "must create a interface or contract for exactly the layer it wants to swap in for and what
  invariantes that layer guarantees", with one contract suite and a strategy benchmark against the
  modular template. Done for LC 208's trie (`5bb34a09`), LC 2932's bit set (`f034152b`) and the
  counted bit trie's pooled layout (`9013b12b`). Left: find the other hand-written structures in
  the solutions and give each its layer's contract.
- **L7. The most general form, beyond what is done.** 2026-11-02: "do the most general form for a
  die, and do the same for other things too." Done: dice, keypads, path notations, locks, Life and
  Sudoku's names. Left: a compass rose of N points (4 and 8 as presets), Java-package path notation,
  the most general form of the Mechanisms (Cache, ExpiringSet, SmallestFreeAllocator; its axes and
  the limits found on 2026-12-02 are in L12's recorded objectives and D12-D14), Life on any
  neighbourhood and boundary (with B9), and LC 497 adopting PrefixSumSampler.
- **L8. One source per fact, the follow-up sweeps — DONE** (approved 2026-11-03). Batch 1, a
  commit per subject: the keypad (LC 17, `48cfc621`), folder paths (LC 1233, `3e410476`, whose
  pairwise baseline no longer builds a string per pair), Zuma (LC 488, `183a831b`), dice (LC
  2318, `b4b6ef07`), gcd's identity (`cf41ab8b`, now Domain/Mathematics/NumberTheory/CommonDivisors)
  and the two players (LC 1275, 1728 and 3847, `c5fa7e2b`). Of the inspect list,
  MaximumNumberOfTasks, StampingTheSequence, SubsequencesWithAUniqueMiddleModeI, DecodeWays and
  DeleteDuplicateFolders hold no copy of a fact. Batch 2, landed 2026-11-07, a commit per subject:
  geometry (`c8a294b5`: LC 2971 and 3899 ask EuclideanPolygons, LC 1610 reads
  AngleUnits.DegreesPerRadian; LC 976's and LC 3024's baselines keep their triangle inequalities,
  which grew their hot code, and tests hold them to EuclideanPolygons), Sudoku (`42b7ba5b`: LC 36's
  and LC 37's baselines read CanPlace, SudokuDigits' ends and the empty cell), LC 2156's letter
  number (`48712e22`, EnglishLetters.NumberOf), LC 43's zero (`520b4c41`, DecimalDigits.Zero), LC
  773's slides (`b1d9571a`, `SlidingPuzzle<TwoByThreeBoard>`), the harness's 26s (`94332bde`, 52
  files read EnglishLetters.Size) and SharedValueCopyTests widened to the benchmark harness
  (`c38cf0d3`, where a power of ten counts as a copy only with a word in common). Their A/B is
  partial: F: filled during the first pass, so geometry has two passes and the rest one, each
  recorded in its commit. Not done: the digit idiom `c - '0'` and `'0' + d` in some thirty
  solutions, a sweep of its own; applying the harness's power-of-ten rule to the solutions too,
  which would retire about a dozen AllowedCopies entries (for the owner).
- **L9. The fastest C# on LeetCode, and alternative strategies.** 2026-11-03: "we want not just
  the expected answer but the optimal answer, that would get the 100% tile mark ... if there are
  multiple different implementations that maybe use different algorithms or data structures that
  make for an interest comparison and experiement, then do that too." The fetch tool is built; this
  waits on O1.
- **L10. LeetCode integration without manual adding** (a future feature, recorded 2026-11-05, not
  yet approved to build). Every new problem would flow into the catalog, and its solutions would
  still compose the library and swap strategies. Proposed pipeline: the weekly sync discovers new
  questions (today it only refreshes the ~1,110 it tracks); a scaffold writes each new question's
  folder and signature, and flags its promises and answer checks rather than guessing them;
  LeetCode's fastest C# (L9) becomes the baseline, so the question enrolls at once; then a gated,
  scheduled agent composes library strategies from a capability index, and a gap report turns a
  missing primitive into a library proposal for the owner.
- **L11. Catalog enrollment — DONE** (another session's area) 2026-11-06: every one of the 1,105
  solutions is enrolled, 95 of them design questions run through call scripts and 125 with a reach (a
  case limit); ARCHITECTURE 17.13 records how each one that took more than its attribute got in.
- **L12. Generality, specialization and experiments.** Approved by the owner on 2026-12-02, after
  an external review of the repository's design for learning DSA in generality and this session's
  answer to it. The decisions are §21; this item tracks the work in §21.6's order, each phase
  starting from a working example. The prerequisites are done: L8 closed in the ledger
  (`45071027`), and a gate that builds and tests HEAD plus exactly a change without copying the
  repository (`~/.claude/tools/dotnet-gate`, in place or in a temporary git worktree). A second
  review the same day, of `7e94a1bb`, revised phase 0 and asked for phase 1 and the learning side
  to be specified and recorded before any implementation starts. That is done here and in §21.4,
  §21.5 and §21.7.
  - Phase 0, correctness and measurement integrity: six items, a commit each, specified for the
    implementation phase under "L12 phase 0: work items" below.
    - P0.1 per-strategy reach: adding a slower strategy cannot reduce another strategy's coverage;
      a reach states budget only, a wrong answer is reported as a defect, and a comparison keeps
      its own workload limit in the benchmark tier;
    - P0.2 per-strategy input rewriting: every call gets the input state it needs, with no needless
      copy; the declaration comes from the code, and the probe is evidence for it;
    - P0.3 verification reporting: each case judged, differential, execution-only, skipped (with its
      reason) or failed, by the question's answer semantics and over the strategies eligible for
      it; a strategy is excused from a named test only when the catalog judged it;
    - P0.4 baselines per comparison: stable, independent of declaration order, named by `nameof`;
    - P0.5 benchmark scopes: each report says which preparation, validation, execution and output
      costs it includes, placed from what the code calls;
    - P0.6 what a measurement records: the workload's specification and a fingerprint of the
      workload actually built, runtime and machine, and a difference inside the A/A's variability
      reported as inconclusive.
  - Phase 1, the concept index and the study views: seven items (twelve passes) specified under "L12
    phase 1: work items" below, authorized 2026-12-03 once the loop's phase-0 audit was recorded,
    completed the same day, and closed by the phase-1 audit (below).
  - Phase 2, the additive graph contract redesign; phase 3, binary-tree specialization
    experiments, whose contract suites state their laws and metamorphic properties (§21.5); phase
    4, LC 104 on them; phase 5, library experiment declarations and their generation (their format
    left open until phase 3); phase 6, alternative reductions and stateful problems, with the
    design questions' hand-written replays moved onto the catalog's call scripts; phase 7, the
    families. Each is specified like phase 0 before it starts.
  - Recorded, not yet specified or authorized: the families' open questions, the algebra and
    computation extensions, the testing objectives and the learning work beyond phase 1, under "L12
    recorded objectives" below; and, recorded 2026-12-03, the repository's purpose as the C#
    prototype for XVPE's replacement libraries, the cross-language axis, determinism and
    reproducibility, the memory, workspace and portability axes, the comparison metadata an
    experiment states, and the four replacement-acceptance gates (§21.8). None opens a phase or
    changes phase 0's territory.

### Deferred loose ends

- **D1.** Lattice phases 4 and 5: 11 benchmarks were never measured (RottingOranges,
  ShortestPathInBinaryMatrix, SpiralMatrix I-IV, SwimInRisingWater, UniquePathsIII, ZeroOneMatrix,
  WalkingRobotSimulation, RobotBoundedInCircle).
- **D2.** The grid commit's two rows with no cause found (`c37fe537`): LC 2577 and LC 3341 4-5%
  slower at 20 × 20, and BricksFallingWhenHit 8-9% slower at 60.
- **D3.** LC 773 reads 1-3% slower since `7408f14b` (§17.10): an A/A pass and the disassembly, or
  close it as noise.
- **D4.** The one trie's `Count`: a write through `TrieNode.HasValue`'s public setter leaves it
  stale. Give the trie a node-level write that keeps it, or document that it counts `Set` keys only.
- **D5.** Engine conversions: retry BalancedBinaryTree and BinaryTreeMaximumPathSum on the span
  fold.
- **D6.** Benchmark comments that contradict their data — **DONE except the baseline** (`fa7daad7`).
  NimGame's sizes are now 21 and 1,000, a win and a loss; VShapedDiagonalGridWorkloads' comment says
  its draw is uniform; LinkedListRandomNode's comment names its two regimes; NumberOfProvinces'
  draw gives a city two neighbours at every size, so its workloads form 7 and 25 provinces instead
  of one each; LC 336's brute force stops at 2,000 words and the other two arms run to LeetCode's
  5,000. Left: re-record baseline.tsv on an idle machine.
- **D7.** The 64 solution comments that placed a type "rather than at the tier's root" — **DONE**
  (`fa7daad7`). Each names the library tier its type would go to, or keeps the tier's root with
  today's reason where the type is LeetCode's own interface. ColorNode (LC 1591) is exactly
  `AdjacencyNode` and should become an alias (§13.3), a solution change with an A/B.
- **D8.** Exact cover as an `Algorithms/` engine — **DONE** (`c4c67b4d`). Knuth's Algorithm X
  over flat dancing links (`Algorithms/ExactCover`), the problem and its rule in
  `Domain/Mathematics/Combinatorics/ExactCovers`. Sudoku of any grid (`SudokuCover<TGrid>`) and
  the n-queens puzzle (`NQueensCover`, diagonals secondary) reduce to it, and LC 37, 51 and 52
  each gained an exact-cover strategy (LC 37's runs in 20 us against the specialized recursion's
  216). Left for the owner: reusing the links across solves (LC 37's 57 KB a call), Knuth's
  organ-pipe column order for n-queens, and polyomino tilings (L3).
- **D9.** Linked List Random Node's benchmark at 200 nodes is bimodal per process: three A/B passes
  on 2026-11-07 read each build near 3.8 us in some processes and 8 us in others (-52%, +108%,
  -53%), the build before the change included, though its workload is seeded. Until its cause is
  found, that row is unmeasurable; the seeded Random's virtual implementation under dynamic PGO is
  the guess. It is the kind of workload-identity question L12's phase 0 is for.
- **D10.** `ZipFoldAlgebra.Combine` allocates two arrays at every node it combines
  (`DSAExperimentation/Algorithms/Folding/ZipFoldAlgebra.cs`, `childrenA` and `childrenB`), the
  per-node allocation the other folds were built to avoid. `TreeMetrics` uses it, and through it LC
  104's `MaxDepthByTreeMetrics`, so phase 3's fold comparisons would carry the cost. Confirmed by
  two reviews on 2026-12-02. Keep the product algebra and change only how it runs. The fix is a
  specialization-frontier experiment (§21.2) comparing five ways of running it: the materialized
  projections of today, projected child views read without copying, incremental combination where
  the algebras allow it, a binary fold combining two child results directly, and a hand-fused
  product algebra. It is to be specified with phase 3 or the computation family in L12's recorded
  objectives.
- **D11.** `IReduceAlgebra` exposes `Enter` and `Exit`, but `BreadthFirstWalk` calls only `Enter`.
  This is by design and documented on both: breadth-first search has no subtree-completion moment.
  The gap is in the contract, so it limits what the contract can express rather than being a bug:
  an algebra that depends on `Exit` satisfies the interface and still gives wrong results under
  breadth-first evaluation. Do not make breadth-first search call `Exit`. The fix belongs to the
  traversal and reduction redesign, for example by separating the event capabilities so that a
  breadth-first strategy accepts only algebras that need no `Exit`, and is to be specified with
  the computation family.
- **D12.** `ExpiringSet` (`DSAExperimentation/Mechanisms/ExpiringSet/ExpiringSet.cs`), found by a
  review on 2026-12-02. Two limits of the library contract, neither a defect under LeetCode's
  guarantees:
  - Overflow, a correctness limit outside LeetCode's bounds. `StartLife` computes
    `now + _timeToLive` in unchecked `int`. Once `now > int.MaxValue - timeToLive` the expiry wraps
    negative, so a key just set or renewed counts as already expired, and the queue's expiry order
    breaks. LC 1797 bounds both times at 10^8, so the sum stays under 2·10^8. The general contract
    must state and enforce its time domain, or widen the arithmetic.
  - Retained records, a space-management concern. Every `Set` and successful `TryRenew` enqueues a
    record, and only `CountAlive` dequeues. Renewals with no count between them therefore grow the
    queue by one record each, however few keys are alive. LC 1797's limit of 2,000 calls caps it
    there.
- **D13.** `SmallestFreeAllocator`
  (`DSAExperimentation/Mechanisms/SmallestFreeAllocator/SmallestFreeAllocator.cs`) has no
  exhaustion rule. `Allocate` returns `_nextFresh++`, unchecked. After `int.MaxValue - first + 1`
  allocations with no release, the counter wraps, and the next allocation returns `int.MinValue`, a
  number `IsIssued` then disowns, so `TryRelease` refuses it. That cannot happen under LeetCode
  (LC 1845: n at most 10^5; LC 2336: at most 1,000 calls). The general contract needs a rule: refuse
  past a bound, or widen the identifier.
- **D14.** Seat Reservation Manager (LC 1845): `CreateBySmallestFreeAllocator(seatCount)` never uses
  `seatCount`. With every seat reserved, `Reserve` would return `seatCount + 1` rather than refusing.
  LeetCode guarantees a free seat at every `reserve`, so the strategy is correct for the question.
  The gap is a missing capability, a bounded resource universe (L12's recorded objectives,
  Mechanisms), not a solution bug to patch locally.
- **D15.** `BinaryTreeNode`'s `Left` and `Right` are public setters, so a caller can share a node or
  make a cycle, while `BinaryTreeTopology` implements `ITreeTopology`, whose guarantee is acyclicity
  and unique ancestry. Phase 2's explicit invariant assurance decides how the guarantee is kept: a
  construction that ensures it, or a contract test over what each caller builds.
- **D16-D34, benchmark workloads built over hash tables.** P0.6-W3's two-process fingerprint found
  sixteen hand-written benchmark classes whose prepared state differs between processes, and phase 2's
  arm passes added D32 to D34 beside them. D35 is not one of these classes: it is the owner queue's
  dense-value slot item, so later classes in this block continue at D36. They share
  one cause: the setup holds a hash table - this repository's `Set` or `HashMap`, or a `HammingGraph`,
  `StateGraph` or design system built over one - and a hash table's internal bucket layout, and the
  order `HashMapStorage.SnapshotEntries` walks it in, follow hash codes that .NET seeds afresh in
  every process. String and `ValueTuple` keys both hash with that seed. For a table read only by key
  the timed code never sees the layout, so the difference is inert; for a graph built by iterating
  `HashMap.Values` (HammingGraph, StateGraph, the lock, race-car and sliding-puzzle graphs) the
  vertex and neighbour order is the workload itself, and two runs of the same arm then traverse
  different orders. Each class is listed in `WorkloadFingerprintTests.KnownProcessDependent` until a
  fix removes it: an entry below marked DONE records that removal, and the register at HEAD holds
  the rest. The fix direction is per class: order the build (a sorted or
  insertion-ordered walk) so the workload is process-independent, or decide that an inert table's
  layout is outside the workload's identity and stop walking it. The parameter sets measured to
  differ:
  - **D16.** Concatenated Words (`ConcatenatedWordsBenchmarks`), `Length` 6 and 30, from its
    `Set<string>`.
  - **D17.** Design Movie Rental System (`DesignMovieRentalSystemBenchmarks`), `ShopsForTargetMovie`
    50 and 500, from the `HashMap`s in its binary-search-tree system.
  - **D18.** Encode and Decode Tiny URL (`EncodeAndDecodeTinyURLBenchmarks`), `Length` 200 and 5,000,
    from `CodecByHashMap`.
  - **D19.** Escape a Large Maze (`EscapeALargeMazeBenchmarks`), `BlockedCount` 50 and 200, from its
    `HashSet<(int Row, int Col)>`.
  - **D20.** Maximum Area Rectangle With Point Constraints I
    (`MaximumAreaRectangleWithPointConstraintsIBenchmarks`), `GridSide` 2 and 3, from its
    `Set<(int X, int Y)>`.
  - **D21.** Minimum Genetic Mutation (`MinimumGeneticMutationBenchmarks`), `GeneCount` 3 and 10,
    from its `HammingGraph` — **DONE** (P2.9: the `Set<string>` and the `HammingGraph` take
    `ProcessIndependentStringComparer`).
  - **D22.** Open the Lock (`OpenTheLockBenchmarks`), `DeadendCount` 50 and 500, from its
    `StateGraph` lock graph.
  - **D23.** Prefix and Suffix Search (`PrefixAndSuffixSearchBenchmarks`), `WordCount` 200 and 2,000,
    from its `HashMap<string, int>` index.
  - **D24.** Race Car (`RaceCarBenchmarks`), `Target` 6 and 25, from its `StateGraph` command graph.
  - **D25.** Selling Pieces of Wood (`SellingPiecesOfWoodBenchmarks`), `size` 4, 6, 20 and 80, from
    its `Dictionary<int, HashMap<(int Height, int Width), int>>`.
  - **D26.** Sliding Puzzle (`SlidingPuzzleBenchmarks`), both start states, from its `StateGraph`.
  - **D27.** Time Based Key-Value Store (`TimeBasedKeyValueStoreBenchmarks`), `Length` 200 and 5,000,
    from the `HashMap<string, History>` system.
  - **D28.** Tweet Counts Per Frequency (`TweetCountsPerFrequencyBenchmarks`), `TweetCount` 2,000 and
    9,999, from the `HashMap`-grouped system.
  - **D29.** Walking Robot Simulation (`WalkingRobotSimulationBenchmarks`), `ObstacleCount` 50 and
    2,000, from its `Set<(int X, int Y)>` (`WalkingRobotSimulationBenchmarks.cs:24`, built at
    `:57-67`), not the Hamming graph an earlier record named. It stays in this block's remainder
    with D16-D20 and D22-D28: its fix needs a process-independent tuple comparer, which P2.9 does
    not add.
  - **D30.** Word Ladder (`WordLadderBenchmarks`), `WordCount` 200 and 2,000, from its
    `HammingGraph` — **DONE** (P2.9: the `Set<string>` and the `HammingGraph` take
    `ProcessIndependentStringComparer`).
  - **D31.** Word Ladder II (`WordLadderIIBenchmarks`), `WordCount` 50 and 300, from its
    `HammingGraph` — **DONE** (P2.9: the `Set<string>` and the `HammingGraph` take
    `ProcessIndependentStringComparer`).
  - **D32.** Hamming value distance (`HammingValueDistanceBenchmarks`), the phase-2 Hamming arm's
    graph walk, `WordCount` 200 and 2,000, from its `HammingGraph` and the `HammingValueGraph` built
    over its neighbour lists — **DONE** (P2.9: the `HammingGraph` takes
    `ProcessIndependentStringComparer`, so its neighbour order, which the value graph is built
    over, is a function of the values).
  - **D33.** Hamming mutation search (`HammingMutationSearchBenchmarks`), the phase-2 Hamming arm's
    generated-mutation search, `WordCount` 200 and 2,000, from its `Set<string>` of allowed words and
    the `HammingValues` universe built over them — **DONE** (P2.9: the `Set<string>` takes
    `ProcessIndependentStringComparer`, and the universe ranks values in their given order).
  - **D34.** The state-space walk (`StateSpaceWalkBenchmarks`), no parameters, from its
    `StateGraph` lock graph and `StateSpaceVertices` rank table — **DONE** (P2.9: the `StateGraph`
    and the `StateSpaceVertices` take `ProcessIndependentStringComparer`).

### Waiting on the owner

- **O1.** The LeetCode session cookie, for L9 and for the Run-endpoint case importer.
- **O2.** The GitHub setting "Allow GitHub Actions to create and approve pull requests", which the
  weekly catalog sync's pull request needs.
- **O3.** Keep the catalog's hand-sized `[Params]` workloads, or generate them (recommended: keep).
- **O4.** Delete SparseArrayChildren, which nothing has used since `fc25146a`?
- **O5.** Make CircularBuffer abstract, and split IntervalSet by bound (both low priority).
- **O6.** nomos: commit X81 in code-standards, declare `peer_groups` for check-sibling-symmetry, and
  a nomos step in CI.
- **O7.** A grid-specialized distance array for multi-source breadth-first search (`FromAll`).
- **O8.** What the empty TODOs in EuclideanPlane.cs and EuclideanPolygons.cs mean.
- **O9.** BenchmarkClass: a class-size waiver of its own, or a split of its static index; and a
  sixth check-literals family for the ~40 problem-statement constants in the solutions, or paying
  them down.
- **O10.** Deferred by the owner, not waiting: geometry beyond the exact cases, "general where exact
  for now... fully general when we have everything else stablized".
- **O11.** Six catalog questions whose statements leave the order unsaid were enrolled as `AnyOrder`
  on 2026-11-05, from what LeetCode's judge is known to accept (Word Search II, Majority Element II,
  Expression Add Operators, Concatenated Words, Palindrome Pairs, Word Ladder II; every strategy is
  right in some order). Confirming it means submitting reordered answers under the owner's account,
  which needs O1 and the owner's say-so: the submit approval of 2026-11-03 was for runtime charts.
- **O12. — DONE** 2026-11-05. The catalog corrects an output it imports from a hand-kept file per
  question (`Snapshot/Corrections`, ARCHITECTURE 17.13), each correction saying why and what was run
  to know it; Maximum Product of the Length of Two Palindromic Substrings is enrolled on it.

### L12 phase 0: work items (written 2026-12-02 for the implementation phase)

Six items, in this order, a commit each (§21.5, §21.6). Each states why, what changes, the territory
it may touch, when it is done, the commands that prove it, what it must not be read as, and the
mutation proof it owes. **Stop and report** instead of improvising when an item is ambiguous,
contradicts §21 or a ruling recorded here, needs a file outside its territory, or a measurement
says something the item did not expect. Revised the same day after a second review: a reach states
budget only, mutation declarations come from the code, differential checks follow the question's
answer semantics, scopes are never guessed, and a workload is fingerprinted as it is actually built.

Rules for every item:

- **Gate**: `dotnet-gate -repo F:/repos/DSA -paths <file> [-replacements <json>] -logs F:/build/<item>/gate`
  (`~/.claude/tools/dotnet-gate`): HEAD plus exactly the change, every test project, PASS. In place
  when the tree holds only the change, else a temporary git worktree; re-gate after any edit.
  **Since 2026-12-03 (owner):** an item builds and runs the tests its change touches, and runs the
  full gate itself only when the change is broad enough (the harness, the generator, many files)
  that moving on without it would be uncomfortable. The loop's lander gates the whole repository
  after every landing, and reverts a landing that fails.
- **Lint**: every C# phase of code-standards over the folders the item changed, kept to changed lines:
  `nomos-check-sweep -exe <cs>/check.exe -cwd <cs> -phase <cs>/gates/phases/csharp/<phase>.json
  -target F:/repos/DSA/<folder> -flag --include-tests -flag --advisory -list-findings` for each phase
  that applies to this repository, the outputs concatenated and read by `diff-scoped-findings -repo
  F:/repos/DSA`; then read the full lists for the files the item touched, since a class-level finding
  sits on a line the item may not have changed. No new finding on a changed line, none new on a
  touched class.
- **Commit** with `private-index-commit` (explicit paths; shared documents as replacements on the
  HEAD blob), the message saying what changed and how it was checked. No attribution of any kind,
  no amending, no push. ARCHITECTURE.md and this ledger change in the item's own commit.
- **Measure** by §21.5 whenever an item changes timed code: `bdn-ab` over git worktrees under
  `F:/build`, always with `-lock F:/build/bdn-ab.lock` (its default lock sits beside the before
  worktree, so sessions would not see each other's runs), two passes and an A/A; a difference inside
  the A/A's variability is inconclusive. Remove the worktrees afterwards. **Since 2026-12-03
  (owner):** no measurement while an area is still being refactored. An item that changes timed code
  adds its benchmark classes to its phase's "measurement pending" list in this ledger. One
  measurement pass at the phase's end, before its audit, measures them together, two passes and an
  A/A, against the commit before the phase. A performance claim still needs that evidence (§21.5);
  only its timing moves.
- **Scratch** goes under `F:/build/<item>/` and is deleted when the item lands. A probe written to
  measure something is never committed. The harness is internal to its test projects, so a probe
  is a temporary test in `DSAExperimentation.LeetCode.Solutions.Tests`, run with `dotnet test
  --no-build`, a filter and environment variables; never widen the harness's visibility for it.

- **P0.1 Per-strategy reach — DONE.** `LeetCodeQuestionAttribute.Reach` limited every strategy of a question
  to the cases its slowest strategy finished, so one slow strategy cut every other strategy's
  correctness coverage (125 questions carried one). §21.5 keeps three facts apart: applicability
  (whether a strategy's assumptions hold, §21.3's restricted role, not this item), correctness
  (whether its answer is right) and budget (whether running it is practical). A reach states budget
  only.
  - Change: a `LeetCodeReachAttribute(Type reach)` in `DSAExperimentation.LeetCode`, on one overload
    of a strategy's name (the one the catalog binds), naming a reach type whose `IsWithin` takes that
    overload's inputs; at most one per strategy, a second refused by name. `Reach` leaves
    `LeetCodeQuestionAttribute`. A strategy's own correctness run (`CatalogStrategy.Columns`, so
    `CatalogCaseTests`) applies only its own reach. `CatalogColumns.For(solution, types)`, which every
    generated arm calls, keeps its signature and means the comparison: the cases within the reach of
    every strategy of the solution, each reach evaluated over its own strategy's inputs, so every
    compared arm still answers the same cases. A comparison may also keep a workload limit of its
    own. That is a measurement decision, so it lives in the benchmark tier (§17.7):
    `[assembly: CatalogComparisonReach(typeof(<Solution>), typeof(<Reach>))]`, at most one per
    solution, in a new `DSAExperimentation.Benchmarks/Catalog/CatalogComparisons.cs`, which holds
    every per-comparison decision (P0.4 adds the baselines). The generator emits a new
    `CatalogColumns.ForComparison(solution, comparisonReach, types)` for a solution that file names,
    applying the comparison reach after the strategies' own, and `For` for every other solution.
  - Migration, measured. The probe runs every strategy of each of the 125 questions on every case
    the question's reach excludes, and classes each run:
    - **over budget**: longer than 250 ms in the Debug build the tests run, a stack overflow, or an
      `OutOfMemoryException`;
    - **defect**: finished inside the budget with an answer `CatalogJudge` refuses, or threw any
      other exception. With no recorded output, the answer is held to the other strategies that
      finished the case by `CatalogJudge.AgreementTextOf` (not for a question with an answer check),
      and a disagreement counts as a possible defect;
    - **fine**: everything else.
    A strategy over budget on any excluded case gets the question's reach type; one that is fine on
    every excluded case gets none. When no strategy of a question needs the reach any more, it moves
    to `CatalogComparisons.cs` instead of onto a strategy, so the generated comparison's workload
    does not change in this item, and the commit lists the question with its measured times;
    widening that comparison is a separate decision. A defect is never a reason for a reach. Once a
    strategy runs without its old reach, its own correctness run includes the case, so stop before
    committing and report every defect: question, strategy, case and answer. The owner decides each
    one, as a fix (an item of its own) or as a restricted strategy whose domain is declared.
  - Probe isolation: one process runs one strategy of one question, starting at a case index an
    environment variable names, on a thread of 1 MB stack. It writes each case's index to a progress
    file before running it and the outcome after. A driver script under `F:/build/P0.1/` runs it.
    When a case passes 2 s, the driver kills the process and records that case as over budget. When
    the process dies otherwise (a stack overflow ends it), the driver records the case in progress
    as over budget. Either way it restarts the process at the next case. No abandoned computation
    outlives its case, and no strategy's failure stops another's measurement.
  - Territory: `DSAExperimentation.LeetCode/LeetCodeQuestionAttribute.cs` and a new
    `LeetCodeReachAttribute.cs` beside it; `DSAExperimentation.LeetCode.Harness/CatalogColumns.cs`
    and `CatalogStrategy.cs`; `DSAExperimentation.LeetCode.Harness.Tests/**`;
    `DSAExperimentation.Benchmarks/Catalog/CatalogComparisons.cs` and its attribute's file there;
    `DSAExperimentation.Benchmarks.Generators/CatalogBenchmarkGenerator.cs` and
    `CatalogBenchmarkWriter.cs`, for choosing between `For` and `ForComparison` only;
    `DSAExperimentation.Benchmarks.Tests/Generators/**`; in the 125 solution files, the attribute
    line and the new reach lines only; comments in the reach types that say they limit every
    strategy; §17.13's paragraph on reaches; this item.
  - Done when:
    - no solution sets `Reach =`, and each `[LeetCodeReach(...)]` sits on a strategy the probe
      measured over budget or refusing outside a declared domain (W5);
    - the commit lists every question with its over-budget and freed strategies, and the questions
      whose reach moved to `CatalogComparisons.cs`;
    - harness tests show that:
      1. a strategy with no reach answers cases beyond another strategy's reach;
      2. the comparison drops a case beyond any strategy's reach;
      3. a strategy's own run drops cases beyond its own reach;
      4. adding a second, reach-limited strategy leaves the first strategy's own case list identical;
      5. two reaches on one strategy are refused;
      6. a comparison reach limits the generated comparison and no strategy's own run;
    - for every one of the 125 questions, the comparison's case set equals the old question reach's
      set, checked by a probe and stated in the commit;
    - the Solutions.Tests run time before and after is in the commit message;
    - gate PASS; lint clean.
  - Must not:
    - keep a question-level reach, for compatibility or as a default for all strategies;
    - give a strategy a reach it was not measured to need, including to preserve a workload;
    - change any reach type's bound or `IsWithin`;
    - measure in Release, or loosen the 250 ms rule;
    - add a reach to hide a wrong answer;
    - change a generated arm beyond choosing `For` or `ForComparison`;
    - commit the probe or its driver.
  - Proof: with (4) in place, putting the reach back on the fast strategy of one migrated question
    must fail a test or the commit's comparison check, then be restored byte for byte.
  - **Amended 2026-12-02 after the first run.** A headless run that day measured 48 of the 262
    strategies (about 23 of the 125 questions), then stopped on nine failures in three questions and
    committed nothing. Its draft of the change is saved outside the repository
    (`F:/build/P0.1/evidence/stopped-P0.1.patch` and its untracked files). The owner ruled:
    - **Measure everything first.** The next run is measurement only and commits nothing. It
      measures every strategy on every case its question's reach excludes, under the isolation
      above, before stopping for decisions. Each failure is recorded on its own, as one of five
      kinds:
      - a wrong answer;
      - an exception;
      - a timeout (over budget);
      - an invalid catalog input: a case that breaks a constraint the statement states, quoted;
      - an unsupported input domain: an input the implementation cannot represent.
      It reports the affected questions, the distinct cases and the strategy-case failures. The owner
      resolves them all before the implementation run, which then applies the saved draft and the
      migration.
    - **The kinds stay separate, and no reach conceals a failure.** An invalid catalog input gets a
      promise stating the problem's constraint. A correctness defect gets a fix item of its own,
      outside P0.1's territory, with a regression test. A restricted implementation domain is
      declared and enforced. Only a budget limit is a reach. P1.8 gives a strategy a declared
      domain apart from its reach, so applicability, correctness, budget and verification status
      become separate facts about a strategy (§21.3, §21.5); phase 0 adds no interim framework for
      them.
    - **The evidence stays in the repository.** The ledger records decisions; the measurements
      behind them go in a machine-readable file that the implementation commit adds,
      `DSAExperimentation.Benchmarks/strategy-reach.tsv` beside `baseline.tsv` (added to P0.1's
      territory). It has one row per strategy and excluded case:
      - the question's slug and the case index;
      - the strategy;
      - the input's characteristics, each input's length or magnitude;
      - the outcome, one of the five kinds above or fine;
      - the elapsed time, or for a timeout the threshold it passed (`>2000 ms`), never the threshold
        recorded as a time;
      - the verification status: judged against a recorded output or answer check, differential, or
        unjudged;
      - the restriction the row supports: budget, applicability, invalid input, defect or none.
      A header names the runtime, OS, CPU, the commit measured and the date. Where the measurement
      run's records lack a case's time or input characteristics, the implementation run measures
      that case again. A timing establishes budget eligibility on the measured machine, not a limit
      of the strategy, so a later optimization can revisit a restriction against it. The file feeds
      phase 1's index (P1.2) rather than a metadata system of its own.
    - **Agreement can question a recorded answer, never overrule it.** When every eligible strategy
      agrees against a recorded output, the case is investigated on its own as an inconsistent
      recorded answer. Agreement alone changes nothing, since strategies can share a wrong
      assumption. A correction goes through `Snapshot/Corrections`, saying what was run to know it
      (§17.13).
  - Findings of the first run, each an item of its own:
    - **P0.1-F1, invalid catalog inputs.** Cat and Mouse II (LC 1728) cases 12 and 46 are
      non-rectangular grids (rows of 5, 5 and 6 cells, and of 7, 7, 7, 8 and 8), which LeetCode's
      rows-by-cols grid excludes. Both strategies throw `IndexOutOfRangeException` on them. Fix: a
      promise that the grid is rectangular.
    - **P0.1-F2, correctness defect.** Cat and Mouse II's `CanMouseWinByMemoizedRecursion` answers
      true on case 31, a valid 5 × 6 grid (`["######","#M...#","#.#F#.","#.....","######"]`,
      catJump 2, mouseJump 3) whose recorded answer is false. Fix item: find and correct the cause,
      and keep case 31 as a regression test. Retrograde analysis answers false and serves as a
      reference, but agreement with it is not proof. **Corrected by P0.1-W3: this is not a
      correctness defect.** The grid is not valid: it has no `C`, which the statement's "There is
      only one of each character 'C', 'M', and 'F' in grid" excludes, and the same constraint
      found five more such cases (5, 14, 29, 45 and 51), so case 31 is one of six invalid catalog
      inputs of this question that the promise now drops. The recursions' true is the right answer
      for the literal board they built (Cat on `Locate`'s default origin cell, unable to move), and
      retrograde's false comes from the absent mark's numbering colliding with Mouse's cell; the
      recorded false is not a rule's verdict either.
    - **P0.1-F3, correctness defect.** Closest Subsequence Sum (LC 1755)'s
      `MinAbsoluteDifferenceByBruteForceSubsets` enumerates subsets with an `int` mask. Both the
      bound `1 << nums.Length` and the bit test `1 << i` in `SumOfMask` wrap once the length reaches
      32, because C# masks the shift count to five bits, so on 32 to 40 numbers it checks a few
      subsets and quickly returns a wrong answer (cases 5, 16, 17 and 23). Fix item: make the whole
      enumeration correct within LeetCode's bounds (n at most 40, each number within 10^7, goal
      within 10^9), with a 64-bit mask, bound and bit test. The sums (within 4·10^8) and their
      distance from goal (within 1.4·10^9) fit an `int`, which the fix states. The strategy is then
      right on every valid input and over budget on the large ones, so its reach becomes a budget
      limit.
    - **P0.1-F4, restricted implementation domain.** Count K-Reducible Numbers Less Than N
      (LC 3352)'s `CountKReducibleNumbersByBruteForce` reads its binary string with
      `Convert.ToInt64`, which throws `OverflowException` past 63 bits (case 6). The brute-force
      algorithm applies to any integer; this `long` implementation does not. For compatibility its
      reach stays for now, recorded here as an implementation-domain restriction, not a budget
      limit. The domain is to be declared and enforced, as a declaration separate from reach once
      phase 1 gives strategies one.
  - **The complete measurement (2026-12-02/03).** Every one of the 262 strategies of the 125
    questions, 8,982 strategy-case runs, is recorded in
    `DSAExperimentation.Benchmarks/strategy-reach.tsv` (P0.1-W6a): 8,872 rows, one per strategy and
    catalog case its question's reach excludes and the promise keeps, 6,218 fine, 2,596 over budget
    and 58 refused by a declared domain. After the fixes below and W6a's remeasurement, 121 of the
    256 strategies with an eligible excluded case pass every one and 135 need a limit (134 by
    budget, and Rectangle Overlap's unit-grid scan for its declared domain); 14 questions need no
    strategy reach. The first count taken from the concurrent run (123 freed, 133 over budget)
    predates the fixes and is superseded by that file.
    - Invalid catalog inputs: 43 cases of 7 questions, as the probe's exception and constraint checks
      found them. P0.1-W3's check of Cat and Mouse II's one-of-each constraint found five more
      (5, 14, 29, 45, 51) that it had classified fine or over budget, since a missing mark does not
      throw.
    - Wrong answers on 61 cases of 8 questions: the five subset brute forces below, Cat and Mouse
      II's two recursions (their two failures are one case, 31, which P0.1-W3 has since shown to be
      an invalid input rather than a wrong answer), Ugly Number III's binary search and Fresh
      Donuts' all-permutations strategy.
    - One exception on valid input: Rectangle Overlap.
    - One unsupported domain: Count K-Reducible Numbers, 26 cases.
    - Over budget: 2,344 cases of 111 questions.
    Each finding keeps its own treatment, which phase 1's strategy index inherits:
    - an invalid catalog input gets a problem-level promise;
    - an incorrect computation is a correctness defect;
    - a numeric representation limit is the strategy's applicability;
    - excessive time is the strategy's budget reach;
    - preserving a historical workload is a comparison-level limit.
  - **Before P0.1 lands**, in this order, each a commit of its own under phase 0's rules. A strategy
    freed of its reach runs every case in its own correctness run, so a finding left open would fail
    the moment P0.1 lands.
    - **P0.1-W1, seven catalog promises — DONE** (`8a19b675`). A promise for each of Cat and Mouse II,
      Find All Good Strings, Maximum AND Sum of Array, Maximum Genetic Difference Query, Minimum
      Height Trees, Open the Lock and Ugly Number III, excluding exactly the 43 cases measured
      invalid. None has a promise today.
      - Each `<Problem>Promise.IsKeptBy` states the constraint as the statement words it, quoted
        from the question's `Snapshot/Questions/<slug>.json`, and follows the 144 existing promises.
      - Verify every excluded case against that constraint before excluding it. A constraint that is
        only implied, never stated, stops the item for the owner.
      - Cases are never deleted: the catalog keeps them, and each promise's test pins which catalog
        cases it drops and why, by index.
      - Territory: the seven problems' folders (the new promise and the attribute line) and their
        test folders, and this item.
      - Done when: each promise's test drops exactly its measured cases and keeps one valid case;
        no recorded output and no strategy changes; gate PASS; lint clean.
      - Proof: weakening any promise's condition must fail its own test.
    - **P0.1-W2, the subset-mask defect — DONE** (`a252d999`). The subset brute forces of Closest Subsequence Sum
      (P0.1-F3), Count the Number of Square-Free Subsets, Find Polygon with the Largest Perimeter,
      Longest Binary Subsequence Less Than or Equal to K and Chalkboard XOR Game enumerate with
      `int` masks (`1 << n` and `1 << i`), which wrap at 32 elements.
      - Make all of the enumeration arithmetic correct: an unsigned 64-bit loop counter, bound and
        bit test (`1UL << n`, valid to 63 elements; `1L << 63` is negative and not a bound), and
        every intermediate checked against the question's numeric bounds.
      - Past 63 elements, which several questions allow, the strategy refuses explicitly. That is
        its declared domain, enforced; its budget reach, stricter, keeps such inputs out of its runs.
      - Reuse a library subset primitive only where the strategy's role allows (§17.5; a
        hand-written baseline stays hand-written). None exists today.
      - Regression tests at 31, 32 and 33 elements and at 63 and 64.
      - The timed loops change, so the benchmark arms are measured by §21.5.
      - Wider subset enumeration (an arbitrary-width bitset, recursive include and exclude,
        iterative backtracking) is an investigation in L12's recorded objectives, not this item.
    - **P0.1-W3, Cat and Mouse II's recursions, a correctness investigation — DONE** (`b6e4a49a`). Both `CanMouseWinByMemoizedRecursion` and
      `CanMouseWinByExhaustiveRecursion` answer true on case 31, where the recorded answer and
      retrograde analysis say false. That suggests a shared wrong assumption.
      - Establish why: the state representation, cycle handling, termination and turn rules, or
        memoization semantics.
      - Gather independent evidence of the right answer beyond agreement with retrograde analysis,
        such as a derivation of case 31's game.
      - Then implement the fix the cause justifies, with case 31 as a regression test, and record
        the explanation as study material on cyclic game graphs.
      - Stop and report if the fix would change the game's semantics or cannot be made sound.
      - Outcome: case 31 is an invalid catalog input, not a correctness defect. Its grid has no
        `C`, and the statement states "There is only one of each character 'C', 'M', and 'F' in
        grid", so the case stands outside the problem's domain and neither answer is a verdict on
        its game. Checking that constraint against the catalog found six cases breaking it - 5 and
        29 have no food, 31 and 45 no cat, 14 only a cat, and 51 only the food - where the five
        besides 31 had been classified fine or over budget, since a missing mark does not throw.
        Both recursions read a missing mark as `Locate`'s default, the origin cell (0, 0), so in
        case 31 Cat cannot move and Mouse reaches the food in two jumps, and their true is right
        for the board they built. Retrograde analysis numbers floor cells in row order and leaves a
        wall at zero, and (1, 1), the first floor cell, is Mouse's own, so its false comes from
        starting with Cat on Mouse. `CatAndMouseIIPromise` now states the one-of-each constraint
        beside rectangularity, its test pins cases 5, 12, 14, 29, 31, 45, 46 and 51 as dropped, and
        the explanation is in ARCHITECTURE §17.10. P0.1-F2, whose premise was that the grid is
        valid, is corrected below.
    - **P0.1-W4, two investigations — DONE** (`5f003e39`, `af02e730`). Ugly Number III's
      `NthUglyNumberByBinarySearch` on cases 12 and 124, and Fresh Donuts'
      `MaxHappyGroupsByAllPermutations` on case 56. Each may be a defect, an invalid input or an
      inconsistent recorded answer. Establish which with independent evidence, and report before
      any fix. **Reported 2026-12-03, and the owner ruled: both outcomes then landed as W4a and
      W4b, below.**
      - Ugly Number III cases 12 and 124 are invalid inputs with inconsistent recorded answers.
        Their true answers, 2,207,652,973 and 4,125,000,000, were confirmed by an arbitrary-precision
        inclusion-exclusion and by the counting rule against direct enumeration. Both break the
        statement's "It is guaranteed that the result will be in range [1, 2 * 10^9]", and the
        recorded 2,000,000,000 is a clamp. The binary search is right inside the guarantee: its
        `long` result matches both values, and only the `int` cast wraps.
      - Fresh Donuts case 56 (batch size 5, ten groups of 10^9, valid) is a correctness defect. The
        all-permutations strategy's `CountHappy` sums into an `int`, which wraps after three groups,
        so it answers 3 where 10 is right and recorded.
    - **P0.1-W4a, Ugly Number III's result guarantee — DONE** (`5f003e39`). Extend `UglyNumberIIIPromise`
      with the guarantee, checked from the inputs: the count of ugly numbers up to 2·10^9 must reach
      n. Compute it without overflow. The promise's test pins cases 12 and 124 beside the eight
      W1 found. The recorded outputs are not corrected: the true answers lie outside the guarantee
      and outside LeetCode's `int` return. Stop and report if the guarantee drops other catalog
      cases.
      - Outcome: `IsKeptBy` checks the statement's "It is guaranteed that the result will be in range
        [1, 2 * 10^9]" after the product bound, by counting the ugly numbers at or below 2 * 10^9
        with the problem's own inclusion-exclusion rule (`MultiplesOfThreeFactors`) in `long`, and
        keeping the input when that count reaches n. The rule's pairwise and three-way LCMs stay
        inside `long` under the product bound, and its three terms of up to 2 * 10^9 sum past `int`.
        The test pins cases 12 and 124 beside W1's eight; the guarantee drops no other catalog case
        (its test reads all 131), and no recorded output, strategy or reach changes. The true
        answers 2,207,652,973 and 4,125,000,000 stay recorded as the clamp 2,000,000,000, since both
        lie outside the guarantee and outside LeetCode's `int` return.
    - **P0.1-W4b, Fresh Donuts' accumulator — DONE** (`af02e730`). Make `CountHappy` exact for every valid
      input, by summing in `long` or keeping the sum modulo the batch size, and check the question's
      other strategies for the same wrap. Case 56 becomes a regression test. Its timed loop
      changes, so it is measured by §21.5.
      - Outcome: `CountHappy` tracks the running total modulo `batchSize`, which alone decides
        whether the next group is happy. The residue stays below `batchSize`, so `residue + size`
        fits an `int` under the statement's `batchSize <= 9` (at most 10^9 + 8), and the count is
        exact for every input the statement permits. The memoized recurrence needed no change: it
        counts each size's remainder in an `int[batchSize]`, and its result and memo values are
        happy-group counts of at most 30, far inside `int`. Catalog case 56 (batch size 5, ten
        groups of 10^9) is a regression test for both strategies, and the class's whole run is 8
        tests. Measured by §21.5 with bdn-ab over the question's benchmark class: the serial
        residue costs the all-permutations arm about 40% (at 6 groups 5.25-5.43 us became
        7.14-7.63 us; at 9 groups 3.83-4.66 ms became 5.45-5.56 ms), against an A/A whose
        identical-code spread was 0-1%. The other exact forms measured were worse: a `long` total
        read +57-64%, a sum of the sizes' remainders +88%, and a reduce-before-overflow hybrid
        +126-166%, so the residue is the cheapest exact accumulator.
    - **P0.1-W5, restricted implementation domains — DONE** (`160cd8cc`). Rectangle Overlap's unit-grid scan overflows on valid coordinates up to 10^9. Count
      K-Reducible Numbers' brute force throws on 19 strings past 63 bits and silently reads 7 as
      negative numbers.
      - Each declares its supported domain and enforces it with an explicit refusal, never a wrong
        answer.
      - Each keeps a budget reach of its own, recorded separately, since its 63-bit or large
        coordinate cases also run past budget.
      - Both strategies stay, as restricted-domain experiments with educational value. The unit-grid
        scan, interval intersection and direct coordinate comparison show a progression.
      - Outcome: RectangleOverlapSolution's unit-grid scan declares a bounding box with positive
        sides and at most int.MaxValue unit cells, the largest grid an int index and a bool[] can
        address; `CellCount` refuses the rest with ArgumentOutOfRangeException, so case 35's
        2 * 10^9-by-2 * 10^9 box, which threw OverflowException, now refuses by name rather than
        indexing a wrapped grid. CountKReducibleNumbersLessThanNSolution's brute force declares at
        most 63 binary digits, the largest non-negative value a long holds; `ParseBinaryDigits`
        refuses longer strings, so the 7 64-digit cases that read as negative n and returned 0 and
        the 19 longer ones that threw OverflowException all refuse now. The 9,000,000-cell and
        length-8 bounds stay as the separate budget reaches. Both strategies stay.
    - **P0.1-W6, P0.1 itself — DONE.** Once W1 to W5 are resolved, remeasure the affected strategies,
      then apply the saved draft, the migration, the evidence file and the comparison limits for the
      14 questions.
      - Split 2026-12-03 (recorded in "L12 loop decisions"): the evidence has to be measured while
        the question-level reach is still in the code, and the landing rewrites about 135 files and
        owes a full gate, so the item lands in two commits, the evidence first.
      - **P0.1-W6a, the reach evidence — DONE.** The nine strategies whose code P0.1-W2, W4b and W5
        changed are remeasured, over every catalog case their question's reach excludes and the
        promise keeps, and `DSAExperimentation.Benchmarks/strategy-reach.tsv` records every row: for
        the 256 strategies of the 122 of the 125 questions that have an eligible excluded case, the
        question's slug and the case index, the strategy, each input's length or magnitude, the
        outcome, the elapsed time (or `>2000 ms` for a case the driver killed at two seconds), the
        verification status and the restriction the row supports. The header names the two commits
        measured, the runtime, OS, CPU and date.
        - Outcome: 8,872 rows: 6,218 fine, 2,596 over budget and 58 refused by a declared domain,
          with no wrong answer and no unexpected exception. 135 strategies need a reach (134 over
          budget, and Rectangle Overlap's unit-grid scan by its declared domain alone, its six
          excluded cases now refusing in under 2 ms instead of overflowing); the other 121 of the 256
          strategies with an eligible excluded case are freed on every one, the six strategies of the
          three questions below with no eligible excluded case carry none, and 14 questions need no
          strategy reach. The nine
          remeasured strategies, each over its eligible excluded cases at `af02e730`: Chalkboard XOR
          Game's brute force 17 over and 1 domain refusal of 56, its memoized recursion 5 over and 1
          of 56; Closest Subsequence Sum's brute force 24 over of 55; Count K-Reducible's brute force
          2 over and 26 refusals of 28; Square-Free Subsets' brute force 23 over and 2 refusals of
          25; Find Polygon's brute force 9 over of 68; Longest Binary Subsequence's subset
          enumeration 38 over and 22 refusals of 60; Fresh Donuts' all-permutations 13 fine and 79
          over of 92; Rectangle Overlap's unit-grid scan 6 refusals of 6. Three questions
          (Count Almost Equal Pairs II, Count Increasing Quadruplets, Permutation Sequence) keep
          every case within their reach after the promises, so they have no eligible excluded case
          and no row; they belong among the 14 comparison reaches.
      - **P0.1-W6b, the landing — DONE.** Apply the saved draft
        (`F:/build/P0.1/evidence/stopped-P0.1.patch` beside its `untracked/` files) adapted to this
        HEAD: `LeetCodeReachAttribute` on the bound overload of each strategy the evidence marks,
        `Reach` off `LeetCodeQuestionAttribute`, `For`, `ForComparison` and `ForStrategy` in
        `CatalogColumns`, the generator's comparison reach, and the harness and generator tests; add
        the `CatalogComparisonReach` entries for the questions no strategy needs a reach for; rewrite
        the reach types' comments and §17.13. A strategy needs the reach when any eligible excluded
        row is over budget or an enforced domain refusal (applicability); a question whose strategies
        have only fine rows keeps its cases as a comparison reach instead. Then the set-equality
        probe over the 125 questions, the Solutions.Tests times, gate, lint, and the per-question
        over-budget and freed list in the commit.
        - Outcome: the saved draft's harness changes applied to this HEAD (P0.4 had since added the
          baseline table, so the generator reads the comparison reach from `CatalogComparisons.cs`
          beside it, with `DSACAT002` refusing a duplicate entry and an entry naming no comparison).
          `LeetCodeReachAttribute` sits on the catalog-bound overload of exactly the 135 strategies
          whose evidence rows are `budget` or `applicability`, and no other: `[LeetCodeReach]`
          occurrences in solutions 135, question-level `Reach =` occurrences 0. The other 121 of the
          256 strategies with an eligible excluded case carry none and run every promised case in
          their own correctness run. Fourteen questions need no strategy reach: the eleven whose every
          eligible excluded row is `fine` (Count Sorted Vowel Strings, Count Subtrees With Max Distance
          Between Cities, Digit Operations to Make Two Integers Equal, Find the Count of Good
          Integers, Matchsticks to Square, Minimum Height Trees, Minimum Number of Days to Eat N
          Oranges, Number of Sets of K Non-Overlapping Line Segments, Open the Lock, Smallest Integer
          Divisible by K, The Number of Beautiful Subsets) and the three with no eligible excluded
          case (Count Almost Equal Pairs II, Count Increasing Quadruplets, Permutation Sequence); each
          keeps its cases as a `CatalogComparisonReach` in `CatalogComparisons.cs` (14 entries), so
          every generated comparison times exactly the case set its question-level reach timed.
        - The probe (a temporary test in Solutions.Tests, deleted before the commit) found all 125
          reach-typed questions by the reach type's name, checked all 262 strategies' `Reach` against
          the evidence file, and compared all 125 comparisons' case sets with the old question-level
          reach's set: 135 needing strategies, 262 checked, 125 sets equal, no mismatch.
        - The full Solutions.Tests project, Debug: 12,125 passed, 0 failed, in 1 m 21 s
          standalone, and 43 s inside the full gate. The same base's peer gate log
          (`F:/build/loop/scratch/w4/gate/test-DSAExperimentation.LeetCode.Solutions.Tests.log`,
          12,125 passed, 0 failed) took 1 m. All three readings pass the same 12,125 tests; the
          suite's wall-clock on this shared machine varies by more than the freed strategies' extra
          cases cost, so no timing difference is claimed beyond the counts. The count is unchanged
          because a strategy's tests are one row either way.
        - No timed loop changed: the benchmark comparisons' case sets are identical (probe), and the
          reach types' bounds and `IsWithin` are unchanged, so nothing is added to the phase's
          measurement list.
        - The landing gate then found two generated arm-agreement tests, FindTheShortestSuperstringCatalog
          and BeautifulArrayCatalog, reading an arm's answers against its strategy's own columns rather
          than the cases its comparison timed; `39c75fc2` builds those cases from the comparison's
          columns and the two pass, so the item's landing is the fix-forward rather than the W6b commit
          alone.
      - **Outcome (closure, w5 2026-12-03).** W6a landed `065e2bb4` and W6b `3214e811` with the fix
        `39c75fc2`; W6's work is the two halves and both are done. Re-checked against the code at
        `39c75fc2`: `strategy-reach.tsv` holds 8,872 data rows over 122 questions, 6,218 fine, 2,596
        over-budget and 58 unsupported-input-domain, matching W6a's outcome; 134 distinct strategies
        carry a budget row and Rectangle Overlap's unit-grid scan is the only applicability-only one,
        so 135 need a reach; `[LeetCodeReach(` appears 135 times in 111 solution files and no solution
        sets `Reach =`; `CatalogComparisons.cs` holds 14 `CatalogComparisonReach` entries beside the
        1,088 baselines. Each of the six harness behaviors has a named test:
        - a strategy with no reach answers cases beyond another strategy's reach:
          `ForStrategy_StrategyWithNoReach_KeepsACaseBeyondAnotherStrategysReach` and
          `Columns_StrategyWithNoReach_KeepsACaseBeyondAnotherStrategysReach`;
        - the comparison drops a case beyond any strategy's reach:
          `For_Comparison_KeepsExactlyTheCasesWithinEveryStrategysReach`;
        - a strategy's own run drops cases beyond its own reach:
          `ForStrategy_StrategyCarryingAReach_KeepsExactlyItsOwnReach` and
          `Columns_StrategyCarryingAReach_KeepsExactlyItsOwnReach`;
        - a second, reach-limited strategy leaves the first's own case list identical:
          `Columns_FirstStrategyAlone_KeepsTheSameCasesAsWithASecondReachLimitedStrategy`;
        - two reaches on one strategy are refused: `Of_StrategyCarryingTwoReaches_ThrowsNamingIt`;
        - a comparison reach limits the generated comparison and no strategy's own run:
          `ForComparison_ComparisonReach_KeepsExactlyItsOwnCases`.
        No benchmark class joined the phase's measurement list, so the phase 0 measurement pass has
        only `P0.6-W1`'s A/A of three classes to run.
      - **Conflict resolution (w1 2026-12-03).** A later pass's re-landing, `8d47df1e` (based on
        `56ee2183`, which predates P0.2, P0.3 and P0.6-W3), conflicted because W6b had already
        landed at `3214e811` with `39c75fc2`, and both are ancestors of HEAD. HEAD carries the item
        in full: `[LeetCodeReach(` appears 135 times across 111 solution files, no solution sets the
        question-level `Reach =`, `CatalogComparisons.cs` holds the 14 `CatalogComparisonReach`
        entries, the generator's and probes' tests are byte-identical to the re-landing's, and all
        eight named harness tests are present. The only differences `8d47df1e` would bring are an
        alternative arm-answer alignment (reading `ICatalogBenchmarks.CasesOf` through the harness,
        where `39c75fc2` rebuilds the same comparison columns in `CatalogArmAnswers`), a cosmetic
        inline of the generator's `ComparisonReachOf` helper (HEAD's 501-line file is within the
        gate's limit, the branch tip having landed and gated), older comments, and the stale base's
        removal of P0.3's `CatalogVerification`, which must not be applied. No code change: redoing
        would revert a landed, audited fix.

- **P0.2 Per-strategy input rewriting — DONE.** `RewritesInput` makes the generated benchmark copy every
  arm's inputs before each iteration when perhaps one strategy of the question rewrites them
  (36 questions set it).
  - Change: a `RewritesInputAttribute` on one overload of the strategies that rewrite their inputs,
    replacing the question flag. It declares that the strategy may leave its inputs changed. That
    is a statement about the code: a probe supports it and cannot prove the opposite, since a
    strategy that changed no catalog input may still write through one on an input no case
    exercises. The generator copies an arm's inputs (its `[IterationSetup(Target = ...)]`) only for
    an arm whose strategy carries the attribute, or for every arm of a question answered in place
    (`AnswersInPlace` stays on the question: it is the problem's shape). The class keeps
    `[InvocationCount(CopiesPerIteration, 1)]` when any arm copies, since BenchmarkDotNet sets it per
    class. A new permanent check in `CatalogCaseTests` holds a strategy that neither carries the
    attribute nor answers in place to leaving every input as it was read. Each input is compared by
    its `AnswerNotation` text, or by its fields where it has no notation of its own. A node-shaped
    input (list, tree or graph nodes) is also compared by a walk that records every reachable
    node's identity and links, stopping at a node already seen,
    so a strategy that relinks nodes and restores their values is still caught. A failure names the
    strategy, the case and the input.
  - Migration, measured and read. For the 36 questions, a probe runs each strategy on every case
    and compares each input before and after, by the same comparison as the check. A strategy that
    changed an input carries the attribute. So does a strategy the probe saw change nothing whose
    code stores into an input without restoring it on every path: an element of an input array or
    span, a field of an input object, a node's link. The commit lists these under "declared from
    the code", each with its line. A strategy whose code cannot be placed either way is listed as
    unsure; with more than five unsure, stop and report.
  - Territory: `DSAExperimentation.LeetCode/LeetCodeQuestionAttribute.cs` and a new attribute file
    beside it; `DSAExperimentation.Benchmarks.Generators/CatalogBenchmarkGenerator.cs`,
    `CatalogBenchmarkWriter.cs`, `CatalogScriptWriter.cs`, `StrategyShape.cs`, `ScriptShape.cs`;
    `DSAExperimentation.Benchmarks.Tests/Generators/**`; `DSAExperimentation.LeetCode.Harness/**`;
    `DSAExperimentation.LeetCode.Solutions.Tests/CatalogCaseTests.cs`; the 36 solution files' attribute
    lines and new attribute lines only; §17.13's paragraph on copying; this item.
  - Done when:
    - no solution sets `RewritesInput =`;
    - the attribute sits on exactly the strategies measured to rewrite or declared from the code;
    - a generator test shows that a class with one rewriting arm and one plain arm emits an
      `[IterationSetup]` for the rewriting arm alone;
    - the input check passes for every strategy, and a harness test shows it catching a strategy
      that relinks a list's nodes and restores their values;
    - the Solutions.Tests time before and after is in the commit (if the check adds more than 20 s,
      it compares the first 20 cases of each strategy and says so);
    - the timed loop of every arm is unchanged;
    - gate PASS; lint clean.
  - Must not:
    - mark every strategy of a question to be safe;
    - leave a strategy whose code writes through its input undeclared because no case showed it;
    - copy inside the timed loop;
    - stop copying for in-place questions;
    - change `CopiesPerIteration`.
  - Proof: removing the attribute from one strategy measured to rewrite must fail the input check.
  - Outcome (2026-12-03): the question attribute no longer carries the flag; `[RewritesInput]` sits
    on the one overload the catalog binds, and the generator copies per arm. Of the 68 strategies
    in the 36 questions that set the old flag, 51 leave an input changed and 17 do not; the 17
    array-rebuild arms - each a linked-list question's rebuild-from-values arm - read their columns
    once in `[GlobalSetup]` now. The probe ran every strategy of every enrolled solution on every
    catalog case, 2,238 strategy rows: besides those 51 it found both factories of Find Elements in
    a Contaminated Binary Tree (which recover values by writing the input tree). Intersection of Two
    Linked Lists' join, among the 51, replaces listB's tail with listA's equal-valued nodes, a
    change the value text alone cannot see. All 53 are declared, and each was measured; none is
    declared from the code alone, though the code reading confirms each one. Every one of the 36
    questions keeps at least one copying arm, so its class still fixes an iteration at 16 calls;
    Find Elements in a Contaminated Binary Tree's class begins copying for its two factories, and
    its answers are unchanged, since its recovery is idempotent. A mixed class emits an
    `[IterationSetup(Target = ...)]` for its rewriting arm alone and still sets `[InvocationCount]`
    for the class (BenchmarkDotNet sets it per class); an arm with no copy reads its cases once.
    The input check catches a relink that restores the values, and every one of the 2,238 catalog
    rows passes it. Its proof was run: removing the attribute from RotateList's
    RotateRightByPointerRewire failed that question's row (the rebuild arm beside it still passed),
    and the file was restored byte for byte. Solutions.Tests: 52 s before, 68 s after (12,125 tests
    each), 16 s under the item's 20 s threshold, so every case is still compared.

- **P0.3 Verification reporting — DONE.** `CatalogJudge` skips a case with no recorded output, and
  nothing says how much of a strategy's run was judged; `LeetCodeStrategyCoverageTests` exempted a
  strategy from a named test because the catalog runs it, whatever the run proved.
  - Change: a verdict per strategy per case, computed in the harness. A strategy is **eligible** for
    a case when the case is within its own reach (P0.1) and keeps the question's promise. Each
    eligible run gets exactly one verdict:
    - **judged**: a recorded output, or the question's answer check over a recorded output,
      accepted it.
    - **differential**: no recorded output, the question has no answer check, and the answer agrees
      with every other eligible strategy that finished the case without throwing, by
      `CatalogJudge.AgreementTextOf` (the order rule and the tolerance). It is computed only for
      cases with no recorded output; other strategies' answers are read only there.
    - **execution-only**: no recorded output and nothing meaningful to compare with, either because
      no other eligible strategy finished the case or because the question has an answer check. A
      question with an answer check lets several answers stand (randomized questions all do), so
      two different answers can both be right, and two equal "refused" texts from
      `CatalogAnswerCheck.VerdictTextOf` prove nothing.
    - **skipped**, with its reason: the promise, or the strategy's own reach.
    - **failed**: refused by the recorded output or the check, threw, or disagreed. When eligible
      strategies' agreement texts differ on a case with no oracle, every one of them fails on it,
      and the test output names each group of strategies that agreed, since nothing says which
      group is right.
    A design question's verdicts follow the same rules over a script's answer, its outputs call by
    call. `CatalogCaseTests` fails on any failed case and writes each strategy's counts to its test
    output. A catalog strategy is exempt from a named test in `LeetCodeStrategyCoverageTests` only
    when at least one of its cases is judged. A randomized question's answer check judges one
    sample. Whether its strategies draw from the right distribution is a statistical test (L12's
    recorded objectives), not this item.
  - Territory: `DSAExperimentation.LeetCode.Harness/**` (a new verdict type beside `CatalogJudge`),
    `DSAExperimentation.LeetCode.Harness.Tests/**`,
    `DSAExperimentation.LeetCode.Solutions.Tests/CatalogCaseTests.cs` and
    `LeetCodeStrategyCoverageTests.cs`, §17.13 and §18's paragraphs on what the catalog checks, this
    item.
  - Done when:
    - every case of every enrolled strategy lands in exactly one class, and a test holds the counts
      to the case total;
    - harness tests cover each class with a probe solution, including a question with an answer
      check and an unrecorded case (execution-only) and a strategy ineligible for a case (skipped,
      and not compared);
    - the commit gives the corpus's totals per class;
    - any strategy the new coverage rule leaves needing a named test is listed in the commit and
      given one; the item stops and reports when there are more than ten;
    - the item stops and reports when more than ten cases that pass today become failed;
    - gate PASS; lint clean.
  - Must not:
    - count agreement as judged;
    - count equal verdict texts of an answer check as agreement;
    - count a case no strategy could judge as passed;
    - compare a strategy with one not eligible for the case;
    - drop the per-strategy rows;
    - change any recorded output or answer check.
  - Proof: a strategy made to answer one unjudged case differently must turn that case from
    differential to failed.
  - Outcome: `CatalogVerdict` and `CatalogVerification` in the harness. A solution is run once per
    process; each eligible strategy-case run is judged, differential, execution-only or failed, and
    each ineligible case is skipped with its reason (the promise or the strategy's own reach). Only
    eligible strategies are compared, and only where a case records no output and the question has
    no answer check. `CatalogCaseTests` asserts no failed verdict, that every strategy's counts sum
    to its case total, and the input-rewrite rule, and writes each strategy's counts to its output;
    a corpus fact sums them: **Judged 146,266; Differential 1,407; ExecutionOnly 275; Skipped
    10,755; Failed 0**, 158,703 strategy-cases. `LeetCodeStrategyCoverageTests` excuses a strategy
    only when at least one case was judged. Two solutions needed named tests under the rule (the
    item stops at ten): DesignSQL's two factories and DesignHashSet's two factories, each added
    against the published examples. No case that passed today became failed. Harness tests 163 pass,
    including seven verdict tests on Move Zeroes (dataset cases record no output) and Wiggle Sort II
    (an answer check with unrecorded cases); Solutions.Tests 12,134 pass, 0 failed. Proof:
    `MoveZeroesDisagreeingProbeSolution.MoveByWrongOnOne` answers `[2]` on the unrecorded `[1]`
    case, and the test finds that case failed for both groups. §17.13 and §18.5 state the verdicts
    and the judged-evidence rule.

- **P0.4 Baselines per comparison — DONE.** A generated class makes the solution's first-declared strategy
  its baseline, so reordering two methods changes every ratio its benchmark reports.
  - Change: a `CatalogBaselineAttribute(Type solution, string strategy)` the Benchmarks project
    applies at assembly level, one per generated comparison of two or more arms, in
    `DSAExperimentation.Benchmarks/Catalog/CatalogComparisons.cs` beside P0.1's comparison reaches:
    the baseline is a measurement decision and stays in the benchmark tier (§17.7). The strategy is
    named with `nameof(<Solution>.<Strategy>)`, never a string literal, so a rename breaks the build.
    The table is seeded with each solution's current first-declared strategy, so no baseline
    changes. The generator reads it; a comparison of two or more arms with no entry, or an entry
    naming no arm, is a generator error beside DSACAT001. Hand-written benchmark classes keep their
    own `Baseline = true` marks.
  - Territory: `DSAExperimentation.Benchmarks/Catalog/**`, `DSAExperimentation.Benchmarks.Generators/**`,
    `DSAExperimentation.Benchmarks.Tests/Generators/**`, §17.13's paragraph on the baseline, this item.
  - Done when:
    - every generated class's baseline equals its first-declared strategy at the commit before (a
      test or probe states it);
    - a generator test shows that swapping two strategies' declaration order leaves the baseline in
      place;
    - the missing-entry and wrong-entry errors each have a test;
    - every entry uses `nameof`;
    - gate PASS; lint clean.
  - Must not:
    - derive the baseline from declaration order, a role or a name pattern;
    - put it on `LeetCodeQuestionAttribute` or on a strategy;
    - change any current baseline.
  - Proof: deleting one table entry must fail the build with the new error.
  - Outcome: `CatalogBaselineAttribute` in `DSAExperimentation.Benchmarks/Catalog/CatalogBaselineAttribute.cs`,
    with its 1,088 assembly-level entries in `CatalogComparisons.cs`, one per generated comparison of
    two or more arms, seeded from the arm each generated class marked `Baseline = true` at `af02e730`,
    so no baseline changed. A probe over all 1,105 generated classes at that commit found the baseline
    equal to the first-declared strategy in every one; the 17 one-arm classes need no entry, and their
    sole arm stays the baseline. The generator reads the table, marks the named arm, and reports
    `DSACAT002` for a comparison of two or more arms with no entry, an entry naming no arm, or two
    entries for one solution; both writers take the baseline's name instead of `arms[0]`. A source test
    holds every entry to `nameof`, and the baseline's own tests sit in
    `CatalogBenchmarkGeneratorBaselineTests.cs`; the 1,120-line table (its 1,088 baselines and 14
    comparison reaches) is one document, so
    `suppressions.json` waives `check-file-size` for it rather than splitting one source of truth.
    §17.13 records the rule. Proof: deleting one entry failed the build with `DSACAT002`, then was
    restored byte for byte. Gate PASS; lint clean on changed lines.

- **P0.5 Benchmark scopes — DONE.** Nothing states which costs a benchmark times. The difference decided the
  Online Stock Span regression of 2026-11-07, whose baseline silently began timing the streaming
  object (`b3a180f7`).
  - Change: a scope vocabulary in the Benchmarks project, flags over **preparation** (building the
    strategy's own structures from its inputs), **validation**, **execution** and **output** (writing
    the answer in its returned form), with notation parsing and workload generation always outside;
    a `Scope` column in every report. Generated classes state theirs (preparation, execution and
    output: the strategy is called with LeetCode's inputs, read in `[GlobalSetup]`). The 16
    `StrategySwaps` classes (19 files, three of them helpers) are labeled by hand. The 1,105
    hand-written problem classes are
    classified at build time from what each arm calls, as follows:
    - an arm calling a strategy's LeetCode-shaped overload: preparation, execution, output;
    - an arm calling an overload or a nested algorithm that takes structures built in
      `[GlobalSetup]`: execution and output;
    - an arm calling a factory and replaying calls on its object: preparation, execution and output
      over the object's lifetime.
    The classifier places an arm only from what its body calls (its syntax or IL), never from a
    class, method or parameter name. An arm whose calls do not settle its scope is not placed: it
    carries an explicit attribute instead. A test lists any arm with no scope.
  - Territory: `DSAExperimentation.Benchmarks/**` (columns, the attribute and any explicit labels),
    `DSAExperimentation.Benchmarks.Generators/**`, `DSAExperimentation.Benchmarks.Tests/**`, §17.7 and
    §17.13's paragraphs on what a benchmark times, this item.
  - Done when:
    - every benchmark arm in the project reports a scope;
    - the classifier's counts per scope and the explicitly labeled arms are in the commit;
    - one hand-written arm of each kind is tested;
    - gate PASS; lint clean.
    If more than 100 arms need explicit labels, stop and report before labeling them.
  - Must not:
    - change what any arm times;
    - guess a scope the classifier cannot establish, or infer one from a name;
    - drop the column from a report.
  - Proof: re-pointing one classified arm at a prepared overload must change its reported scope.
  - Outcome: `BenchmarkScope` (the flags), `[BenchmarkScope]` and `ScopeColumn` in
    `DSAExperimentation.Benchmarks`, the column registered in `BenchmarkConfig`. `BenchmarkScopeGenerator`
    writes `BenchmarkScopes.g.cs` at build time from `BenchmarkScopeClassifier`, which reads each arm's
    syntax only - its own invocations, a method of its own class followed with the arguments the arm
    passes it, and the provenance of every argument whose type LeetCode's notation cannot fill - never a
    name. All 4,511 arms report a scope. The 2,237 arms of the 1,105 generated catalog classes state
    preparation, execution and output themselves (`GeneratorText.ScopeMark`), because no generator sees
    another's output. The classifier places 2,214 hand-written arms: 1,982 preparation, execution and
    output, 232 execution and output. 60 arms state their own: the 16 strategy-swap classes' 37 arms by
    hand as the item requires (28 execution and output, 9 preparation, execution and output), and the 23
    problem arms the classifier could not settle (22 preparation, execution and output;
    `MaximumGoodSubtreeScoreBenchmarks.BitmaskTreeFold` execution and output). An arm measured at several
    parameter values reports the union of their scopes, so SubstringIndex's `Build` construction is not
    unreported. `BenchmarkScopeTests` fails on any arm neither stated nor placed, holds one arm of each of
    the classifier's placeable kinds to its scope, and holds the vocabulary's order. Proof: re-pointing
    `OpenTheLockBenchmarks.MutationQueueBfs` from its prepared `Set<string>` overload to the
    LeetCode-shaped `IEnumerable<string>` one (its `string[]` built in `[GlobalSetup]`) changed its table
    entry from 12 (execution and output) to 13 (preparation, execution and output), then was restored byte
    for byte. §17.7 and §17.13 record the rule; `suppressions.json` waives five lint findings:
    `check-records-for-data` on the attribute (C# records may not inherit `Attribute`),
    `check-primary-constructor` on the classifier (a primary constructor re-opens
    `check-vertical-organization`'s ordering for the same types), `check-class-size` on the generator (one
    static class whose clusters share no field only because it has none), `check-function-size` on `Classify`
    (its four early returns are one rule), and `check-test-data` on the placement theory (a closed
    enumeration read by one assertion). Gate PASS; lint clean on changed lines.

- **P0.6 What a measurement records — DONE (split 2026-12-03 into P0.6-W1, P0.6-W2 and
  P0.6-W3).** §21.5 asks every performance claim for workload identity, runtime and machine,
  variability and an A/A judgment, and `bdn-ab` judges a change only against the run's own error.
  The item held three mechanisms that land in different places — a Go tool, a report column and a
  cross-process test — each with a proof of its own, and its "an A/A run of three classes" check is
  a measurement, which the owner's ruling of 2026-12-03 places in the phase's measurement pass. Its
  scope is carried unchanged by the three parts below, in this order, a commit each.

- **P0.6-W1 The report's A/A judgment and environment block — DONE (2026-12-03).**
  - Change: `bdn-ab report` (`~/.claude/tools/bdn-ab`, Go) takes an A/A run (`-aa <dir>`) and marks
    a row **inconclusive** when its change lies within the A/A's change for the same class,
    parameters and arm. An arm the A/A did not measure is judged against that class's widest A/A
    change, and its row says `class-wide A/A`, never silently. A class the A/A did not measure at
    all is **unjudged**. The report prints the runtime, SDK, OS and CPU from BenchmarkDotNet's log
    header once, and passes through a `Scope` column when a log carries one (P0.5 is what puts it
    there; this item only prints it).
  - Territory: `~/.claude/tools/bdn-ab/**` (its README included), this item.
  - Done when:
    - `bdn-ab` tests cover inconclusive, conclusive, class-wide and unjudged rows and the
      environment block;
    - a probe A/A directory whose recorded change is shrunk below a row's change flips that row from
      inconclusive to conclusive;
    - in phase 0's measurement pass, an A/A run of three classes reports every row inconclusive;
    - `go vet` and `go test` clean, and the rebuilt `bdn-ab.exe` is committed beside its source as
      the tool's README requires.
  - Must not:
    - call a row a regression or an improvement when it is inconclusive or unjudged;
    - hide the run's own error column;
    - change any benchmark's workload.
  - Proof: an A/A directory whose recorded change is shrunk below a row's change must flip that row
    from inconclusive to conclusive.

- **P0.6-W2 The Workload column: the specification — DONE (2026-12-03).**
  - Change: what builds the workload, in a `Workload` column in the Benchmarks project. A generated
    class's is its catalog snapshot — the question's slug and its snapshot case count, read from the
    solution type's `LeetCodeQuestionAttribute` and `LeetCodeCatalog.Cases`, never from a run. A
    hand-written class's is its `[Params]` values and the `const` fields declared on the class, in
    declaration order and with their declared values; which constant is a "seed" is not a fact a
    name can settle, so every constant the class declares is part of its specification. The column
    is a provider in a file of its own under `DSAExperimentation.Benchmarks/`, added by one line in
    `BenchmarkConfig`, so P0.5's `Scope` column lands beside it without a merge fight. The
    specification it writes reads the benchmark type and its parameters only; the fingerprint
    P0.6-W3 adds beside it runs the class's own setup, never an arm. Neither adds anything inside a
    timed method.
  - Territory: `DSAExperimentation.Benchmarks/**`, `DSAExperimentation.Benchmarks.Tests/**`, §21.5 if
    a detail changes, this item.
  - Done when:
    - the `Workload` column shows on a generated and a hand-written class;
    - a test pins one generated class's text (slug and snapshot case count) and one hand-written
      class's (its `[Params]` and constants), and a class that declares no constant shows only its
      parameters;
    - gate PASS; lint clean.
  - Must not:
    - change any benchmark's workload or what an arm times;
    - require a change to `DSAExperimentation.Benchmarks.Generators`;
    - take a workload's identity from a class or method name.
  - Proof: two probe classes identical but for one constant's value must show different `Workload`
    texts, with their arms and the build unchanged.

- **P0.6-W3 The Workload column: the realized fingerprint — DONE (2026-12-03).**
  - Change: a hash of the logical input the timed code actually receives, carried in the `Workload`
    column beside the specification. For a generated class it is the kept cases' input texts in
    column order: the column instantiates the class, runs its own `[GlobalSetup]` in the report
    process and hashes what `ICatalogBenchmarks.CasesOf` returns, which is deterministic from the
    committed catalog and so needs no generator change. For a hand-written class it is a structural
    hash of the benchmark instance's fields after `[GlobalSetup]`: arrays and collections element by
    element in enumeration order, other objects field by field, each object once (identity-memoized),
    and delegates by their method. BenchmarkDotNet runs `[GlobalSetup]` in a child process that a
    report column cannot see into, so a new `WorkloadFingerprintTests` in
    `DSAExperimentation.Benchmarks.Tests` computes the hand-written fingerprints in two separate
    child processes, each over every hand-written class and `[Params]` combination and written to a
    file, and compares them. A class whose fingerprints differ between the processes builds a
    different workload in each, as D9 and LC 3001's tuple `HashSet` order did. The test fails for
    such a class unless it is on the test's list of known cases, and the list starts with the classes
    found, each recorded in this ledger as a D item. A class whose fields the hash cannot walk is
    listed with its reason.
  - Territory: `DSAExperimentation.Benchmarks/**` (the column and whatever entry the child processes
    use), `DSAExperimentation.Benchmarks.Tests/**`, §21.5 if a detail changes, this item and the D
    items it adds.
  - Done when:
    - the `Workload` column shows a fingerprint on a generated and a hand-written class;
    - `WorkloadFingerprintTests` passes, with its known list stated in the commit; if it runs longer
      than five minutes, stop and report;
    - gate PASS; lint clean.
  - Must not:
    - treat equal specifications as equal workloads;
    - change any benchmark's workload;
    - skip a class the hash cannot walk silently: it is listed with its reason.
  - Proof: a probe class that orders its draw by a `HashSet<(int, int)>` must show two fingerprints,
    and the test must refuse it until it is listed.
  - Outcome: `WorkloadColumn` appends `; fingerprint <16 hex>` after the specification it already
    stated. The hash is FNV-1a over a canonical token stream (`WorkloadHash`), written out because
    `HashCode` is seeded per process. A generated catalog class's fingerprint hashes its kept cases'
    input texts in column order, read after the column runs that class's own `[GlobalSetup]` and
    `ICatalogBenchmarks.CasesOf`, so the generator was not touched. A hand-written class's is
    `FingerprintWalk` over the prepared instance - arrays by rank, dimensions and elements in
    row-major order, other collections element by element in enumeration order, other objects field
    by field, every object once and later mentions by the identity its first visit was given,
    delegates by their method - with each type's reflected field plan cached. The walk is iterative,
    so a chain deeper than the call stack terminates; a setup that throws or fields the walk cannot
    read state `error:<type>` or `unwalkable:<type>` rather than taking the report down, and a
    fingerprint is cached per type, arm and parameter set because a column is asked for a case once
    per export.
    - `WorkloadFingerprintsCommand` (`workload-fingerprints <file>`, a verb beside `baseline` and
      `inlining`) writes one line per distinct preparation - the class, its parameters, the
      `[GlobalSetup]` methods those parameters run, and the fingerprint - flushed as it is written
      so a hang names the class it hung on. Two arms prepared by the same setups share a line, which
      is this item's "class and `[Params]` combination" and keeps a pass inside its five-minute
      bound.
    - `WorkloadFingerprintTests` runs the verb in two separate processes at once and compares them.
      It found sixteen classes that build different workloads in each process (D16-D31, every one a
      hash table whose bucket layout, or whose bucket-chain walk, follows per-process hash codes; for
      a graph built by iterating `HashMap.Values` the neighbour order is the workload itself), each
      now on the test's known list; no class was unwalkable and none failed to build. Two full
      passes took 2.0 minutes in the passing run (2.8 minutes with the other changed classes beside
      it).
    - Proof: a probe class ordering its draw by `HashSet<(int, int)>` tuples produced two
      fingerprints and was refused until listed; listing it made the test pass; it was then removed.
      Build, the 25 changed tests and lint are green; no `check-test-coverage` waiver was needed
      because the whole-corpus testing sweep attributes every new member to its named test (four
      `check-literals` waivers cover the tests' fixture values, which say only themselves). No timed
      code changed, so nothing joins the phase's measurement list.

### L12 phase 0 measurement (2026-12-03)

Phase 0's measurement pass ran `P0.6-W1`'s one pending check: an A/A run of three benchmark classes,
judged against itself, reports every row inconclusive. `bdn-ab run -aa` ran this HEAD (`5c922f0b`),
built Release, on the same worktree on both sides: one generated class, `TwoSumCatalogBenchmarks`
(the `two-sum` catalog's 61 cases, two arms), and two hand-written ones, `TwoSumBenchmarks`
(`Length` 200 and 5,000, two arms) and `GameOfLifeBenchmarks` (`Size` 5 and 25, two arms), with
`-filter '*.{class}Benchmarks.*'` and `-lock F:/build/bdn-ab.lock`. `bdn-ab report -aa <run> <run>`
then judged the run against its own logs.
- Environment (the report's block, read from `GameOfLife-before.log`): runtime .NET 10.0.13
  (10.0.1326.50504), X64 RyuJIT AVX2; SDK .NET SDK 10.0.402; OS Windows 11 (10.0.26300.10075);
  CPU `Unknown processor`, the log's header naming no model on this machine.
- Result: all five rows the report prints — one per non-baseline arm and parameter set, each class's
  baseline arm being the reference with no change of its own — carry `inconclusive`. Identical code
  read apart by -4%, +117%, +70%, +18% and +16% across them (two rows `noisy?`, three `within
  error`): that is the variability an A/A exists to record, and every row's change is exactly its
  own A/A change. Row matching held on real logs for both workload kinds — each row paired by
  class, parameters and arm, none fell back to `class-wide A/A` and none was `unjudged`.
- The same report carries the phase's other columns on real logs: every row has a `Scope`
  (`Preparation+Execution+Output`, P0.5) and a `Workload` in both of `P0.6-W2`/`P0.6-W3`'s shapes —
  the hand-written `Size=5; const RandomSeed=289, LiveCellExclusiveBound=2; fingerprint
  2c9221816ea437ee` and `Length=200; const Seed=1; fingerprint 5ebebf4ff978d8c3`, and the generated
  `catalog two-sum (61 cases); fingerprint 7d6ff63e937f79c2`.
- Reproduce: `bdn-ab run -before <this HEAD> -aa -out <dir> -project
  DSAExperimentation.Benchmarks -filter '*.{class}Benchmarks.*' -lock F:/build/bdn-ab.lock -build
  TwoSumCatalog TwoSum GameOfLife`, then `bdn-ab report -aa <dir> <dir>`. The run took about twelve
  minutes on this shared machine; the scratch logs were removed, and this record is the evidence.
- No performance claim is made: phase 0 changed no timed loop that was not already measured when it
  landed (`P0.1-W4b` at `af02e730`), and `P0.1-W6b` added none, so nothing is judged against a change.
### L12 phase 0 audit (2026-12-03)

Run by the loop's audit pass at `8b323ed3`, with the phase's measurement pass still to run (claim
`measure-phase-0`). Each item is checked against its "Done when" lines in the code, tests and
records at HEAD. The audit reran, in Debug: the harness tests over `CatalogColumnsTests`,
`CatalogStrategyTests` and `CatalogVerificationTests` (46 pass), `BenchmarkScopeTests`,
`WorkloadColumnTests` and `WorkloadFingerprintsCommandTests` (15 pass), the two-process
`WorkloadFingerprintTests` (3 pass, 1 m 52 s) and `CatalogBenchmarkGeneratorBaselineTests` (7 pass).
It did not rerun the full gate: the driver gates every landing in full, so HEAD is the tip of
landings that each passed it. `bdn-ab`'s Go tests were not rerun either (the sandbox refuses
executing Go outside the repository); P0.6-W1's commit records gofmt, vet and test clean.

- P0.1 and W1-W6b — HELD. 135 `[LeetCodeReach(` on 111 solution files, no question-level
  `Reach =`; `strategy-reach.tsv` holds 8,872 rows over 122 questions (6,218 fine, 2,596 over
  budget, 58 declared-domain; 135 distinct question-strategy pairs marked budget or applicability,
  134 with a budget row and Rectangle Overlap's unit-grid scan applicability-only);
  `CatalogComparisons.cs` holds 14 comparison reaches and 1,088 baselines; `For`, `ForComparison`
  and `ForStrategy` exist, and the eight named harness tests pass.
- P0.1-W1 and W4a — HELD: each of the seven promises, and UglyNumberIII's guarantee, has a test
  pinning its dropped cases (43 in W1, plus cases 12 and 124).
- P0.1-W2 — HELD: the five brute forces use an unsigned 64-bit counter, bound and bit test, and
  their tests cover 31, 32, 33, 63 and 64 elements.
- P0.1-W3 — HELD: the one-of-each promise, its eight pinned cases and §17.10's explanation.
- P0.1-W4b — HELD: the residue accumulator; catalog case 56 is a regression test, though hand-copied
  rather than read from the catalog by index.
- P0.1-W5 — HELD: both domains refuse explicitly, and both strategies and their separate budget
  reaches exist.
- P0.2 — HELD except one done-when. No solution sets `RewritesInput =`; 53 `[RewritesInput]` sit on
  37 solutions; the per-arm `[IterationSetup]` and class-level `[InvocationCount]` are generated; the
  input check (notation text, fields where a value has none, node identity) and the
  relink-and-restore test exist. The done-when "the Solutions.Tests time before and after is in the
  commit" does not hold of the landed commit, which reports one run (59 s); the 52 s to 68 s pair
  lives in the outcome above, from the item's first run.
- P0.3 — HELD. Every eligible run gets one verdict; the seven verdict tests pass; the coverage rule
  needs a judged case; DesignSQL's and DesignHashSet's named tests exist; the corpus totals are
  recorded. A design question's strategies being always eligible is the recorded decision of
  2026-12-03.
- P0.4 — HELD. 1,088 `nameof` baselines and 14 comparison reaches; DSACAT002 refuses a missing or
  wrong entry (the duplicate-entry refusal has no test); the declaration-order swap test passes. The
  corpus probe's equality statement is in the commit.
- P0.5 — HELD. 2,274 hand-written arms (2,237 problem and 37 strategy-swap) and 60 self-stated arms
  are read from source; the classifier's 2,214 and the generated 2,237 are build-time facts whose
  arithmetic closes (2,237 + 2,214 + 60 = 4,511); the six scope tests pass; the five waivers exist.
- P0.6-W1 — HELD except its measurement-pass A/A, which the phase's measurement pass runs. The four
  judgments, the environment block, the Scope passthrough and the flip test are in `report_test.go`;
  `bdn-ab.exe` sits beside the source, newer than it; the tool is not a git repository, so the
  commit records it.
- P0.6-W2 — HELD. The Workload column, its own provider file, its registration and its tests.
- P0.6-W3 — HELD. The fingerprint appends after the specification; FNV-1a over a canonical token
  stream; the fingerprint walk's rules; the `workload-fingerprints` verb; the two-process test with
  its sixteen known classes (now D16-D31) passes in 1 m 52 s here.

What the audit found and fixed, in this commit:

- The deferred list used `D15` twice: the BinaryTreeNode mutability item and the first of P0.6-W3's
  sixteen workload classes. The sixteen are renumbered `D16`-`D31`, and the two references to
  `D15-D30` beside them are updated; the node item keeps `D15`, which P2.5's specifications and the
  owner queue cite.
- P0.1's done-when said each reach sits on a strategy measured "over budget"; W5 gave Rectangle
  Overlap's unit-grid scan a reach for its declared domain alone. The sentence now says "over budget
  or refusing outside a declared domain".
- P0.1-W6a's outcome said "the other 127 are freed on every eligible excluded case"; 127 is
  262 - 135, and six of those strategies belong to the three questions with no eligible excluded
  case, so 121 are freed. Corrected.
- P0.2's comparison sentence named only `AnswerNotation`; the check also reads fields where a value
  has no notation. Corrected.
- P0.3's "other strategies run only there" restricted the run, not the comparison; every strategy
  runs and only its answers are read for the differential verdict. Corrected.
- P0.4's outcome called `CatalogComparisons.cs` "the 1,101-line table"; P0.1-W6b's 14 reaches took it
  to 1,120 lines. Corrected.
- P0.6-W2's outcome said the column "runs no setup and no arm"; W3's fingerprint runs the class's
  own setup, never an arm. Corrected.
- §21.5 carried a union merge's orphaned insertion (a fragment starting "a draw ordered by a
  per-process hash." and two duplicated sentences); it is one bullet again.
- `suppressions.json`'s `check-test-coverage` reason for `WorkloadColumn.cs` cited three test names
  W3 renamed; it names the current ones.

Not rerun, and why: the full gate (the driver's landing gate covers HEAD); P0.1-W6b's 125-question
set-equality probe (temporary and never committed, as the rules require, and the saved draft still
references the removed `question.Reach`); the Solutions.Tests run; the Go tests. Two guards are
recorded without a test: the generator's DSACAT002 for a duplicate or unmatched comparison reach,
and P0.2's row count. No new item is opened: each gap is a record corrected in place or a guard the
item did not ask to be tested.

Phase 0 closes when the phase's measurement pass records P0.6-W1's three-class A/A; phase 1 opens
then (§21.6).

### L12 phase 1: work items (written 2026-12-02; authorized once the loop's audit of phase 0 is recorded)

Twelve items, a commit each, in this order: P1.1 to P1.3, P1.4-W1, P1.4-W2, P1.5-W1, P1.5-W2, P1.6,
then P1.8-W1, P1.8-W2, P1.8-W3, then P1.7, under phase 0's rules (gate, lint, commit, measure,
scratch, stop and report). All twelve are DONE as of 2026-12-03, and the phase-1 audit recorded
below on 2026-12-03 closes the phase. P1.4 is split on 2026-12-03 into W1, whose record model needs only P1.1
and may run beside P1.2 and P1.3, and W2, which follows P1.3 and W1. P1.5 is split on 2026-12-03 (see
"L12 loop decisions") into W1, the corpus-wide page generator and the families page, and W2, the
authored prose of the five slice concepts: each is a pass of its own, and the prose changes the pages
the generator's freshness test holds, so W1 runs before W2. P1.8 is split on 2026-12-03 (see "L12
loop decisions") into W1, the domain attribute and the seven restricted strategies, W2, the harness's
eligibility and not-applicable verdict, and W3, the concept page's domain entry: each lands in a
different project and is proved apart, and W2 and W3 read the declarations the part before adds, so
they run in that order. **They start only after phase 0's audit is recorded and its findings
are reconciled with them**. Since the owner's ruling of 2026-12-03 (see "L12 continuous
operation"), the loop's own audit pass does this rather than a separate design session; phase 0
finishing alone does not authorize them. They build the
concept index (§21.4) and the study views (§21.7) in a new project, `DSAExperimentation.Learning`
(a console program), with its tests in `DSAExperimentation.Learning.Tests`. It references the
library, `DSAExperimentation.LeetCode`, the solutions, the catalog and the benchmarks, and nothing
references it, so the library carries no learning metadata at all and the solutions carry only
strategy roles (P1.3). Derived relationships cover the whole corpus. Curated relationships,
specialization records and authored pages cover two vertical slices, monotone boundary search and
the graph, DAG and tree folds, and grow family by family afterwards. **All twelve items are DONE as
of 2026-12-03, P1.7 last; the phase-1 audit remains the loop's separate pass and does not stand in
for this line.**

- **P1.1 The relationship model — DONE (2026-12-03).** Nothing in the repository says what relates to what, beyond the
  benchmark categories `LibraryCategoryDiscoverer` reads from the IL.
  - Change: the new projects, added to `DSA.slnx`. The solutions and benchmarks projects grant the
    learning project `InternalsVisibleTo`. Its model:
    - `Concept`: the base of a concept type. A concept is a sealed class in
      `DSAExperimentation.Learning/Concepts/` with an authored `<Name>.md` beside it, and its
      identity is the type, so a relationship names it with `typeof`. A concept carries its title,
      its families (one or more of §21.4's eleven) and its variations: named static members such as
      `MonotoneBoundarySearch.ComputedFeasibility`, each a title and one line saying what changes
      from the general structure.
    - `Relationship`: from, kind (§21.4's twelve), to, evidence class (§21.4's five) and source (the
      file, analysis or measurement it came from). An end is a concept type, a library type, a
      strategy (its solution type and `nameof` its method), a question (its solution type) or a
      Domain model, so that problem-to-problem relationships and Domain reductions (§21.4) have
      ends.
    - Potential applicability is a Proposed relationship and is never stored as `uses` or
      `implements`.
  - Territory: the two new projects; `DSA.slnx`; one `InternalsVisibleTo` line in each of the
    solutions' and benchmarks' project files; the architecture tests' project lists, one entry each,
    if they must name the new project; §21.4 and §21.7 if a detail changes; this item.
  - Done when:
    - tests over a probe concept construct every relationship kind and evidence class;
    - a concept with no `.md` fails a test;
    - a variation belongs to exactly one concept;
    - gate PASS; lint clean.
  - Must not:
    - put concept metadata on library types;
    - write explanations in C# strings or attributes (prose lives in the `.md`);
    - keep a hand-written list of strategies, which are discovered (§21.2).
  - Proof: deleting a probe concept's `.md` must fail the test.
  - Outcome: `DSAExperimentation.Learning` (a console program whose only verb, until P1.2, is to
    refuse an unknown command) and `DSAExperimentation.Learning.Tests`, both in `DSA.slnx`; the
    solutions and benchmarks projects grant the learning project their internals. The model sits in
    `Learning/Model/`: `Concept` (an abstract record carrying an abstract title and families),
    `ConceptFamily` (the eleven), `Variation`, `ConceptSet` (a concept is a sealed `Concept`, a
    variation a static `Variation` property declared on it), `ConceptDocuments` (the `<Name>.md`
    beside the class), `Relationship` (a statement, its evidence class and its source),
    `RelationshipStatement` (from, kind, to), `RelationshipEnd` (the five kinds, each factory
    refusing a type outside its tier), `RelationshipKind` (the twelve), `EvidenceClass` (the five)
    and `RelationshipEndKind`. Concepts are sealed records so the repository's records-for-data
    check is met with identity still the type; the probe concept in `Learning.Tests/Concepts/` is
    what the rules are proved over until P1.3 adds the slices. 39 tests pass. The proof held:
    moving `ProbeConcept.md` aside failed `EveryConceptUnderTest_HasAuthoredMarkdownBesideIt` and
    `WithoutDocument_AConceptWithItsMarkdown_IsNotReported`, and restoring it by the same move
    returned both to green. Lint: every C# phase over both new folders reports no live finding;
    `check-test-coverage` needs a tree holding source and tests, and over one it reports zero for
    both projects (the two solution files its C# front end cannot read - `MultilevelListNotation.cs`
    and `ParseLispExpressionPromise.cs` - were set aside for that measurement and restored
    byte-identically). `suppressions.json` gains one `check-literals` glob for the tests, classified
    by line. Gate PASS.

- **P1.2 The derived index — DONE (2026-12-03).** The facts the code already states, gathered for the whole corpus.
  - Change: `dotnet run --project DSAExperimentation.Learning -- index` writes
    `DSAExperimentation.Learning/Generated/relationships.tsv`, one sorted row per relationship
    (from, kind, to, evidence, source), committed. Its sources:
    - **Declared**: the interfaces library types implement and the generic constraints of library
      algorithms (`requires`); the arms each benchmark class compares (`benchmarked against`), for
      generated, hand-written and `StrategySwaps` classes alike.
    - **Derived**: each enrolled strategy's IL reach into library types (`uses`), followed through
      the solution tier as `LibraryCategoryDiscoverer` follows it, by reusing `MethodReferences`
      rather than writing a second IL reader.
    - **Measured**: a `benchmarked against` row that `DSAExperimentation.Benchmarks/baseline.tsv`
      holds a measurement for, with its date.
    - **Verified**: a strategy with judged cases (P0.3) `implements` its question. No library
      relationship is Verified until a contract suite names its type (phase 3).
    A test regenerates the file and fails when it differs, naming the command that refreshes it
    (§21.4: freshness is checked apart from correctness).
  - Territory: `DSAExperimentation.Learning/**`, `DSAExperimentation.Learning.Tests/**`; in
    `DSAExperimentation.Benchmarks`, only what is needed to let the learning project call
    `MethodReferences` and the reach walk; this item.
  - Done when:
    - every enrolled strategy has a `uses` row or a row saying it uses nothing from the library;
    - the commit gives the counts per kind and evidence class;
    - spot checks hold, as tests: Koko Eating Bananas' strategies use `MonotonePredicateSearch`, and
      LC 104's composed strategy uses `TreeFold`;
    - the freshness test passes;
    - every row names its ends by stable identities (a type's full name; a strategy as its type and
      method), which the later versioned export keys on;
    - gate PASS; lint clean.
  - Must not:
    - edit `Generated/` by hand;
    - infer `reduces to`, `eliminates` or any other semantic relationship from code, since those
      are curated;
    - present Derived evidence as Verified.
  - Proof: removing one strategy's library call must change its rows and fail the freshness test
    until the file is regenerated.
  - Outcome: `DSAExperimentation.Learning` gains `Repository` (the ARCHITECTURE.md root walk, which
    `TestRepository` now shares) and `Index/`: `GeneratedIndex` (composes the rows, renders the file
    and runs the per-solution half in parallel), `DeclaredRelationships` (library interfaces and
    generic constraints), `BenchmarkArms` (each arm against its class's declared baseline),
    `BaselineMeasurements` (`baseline.tsv`'s captured date and measured arms), `MeasuredRelationships`,
    `UsesRelationships` (the `LibraryReach` walk, started at each strategy), `VerifiedRelationships`
    (P0.3's judged cases), `EnrolledStrategies`, `StrategyIdentity`, `TypeIdentity`, `IndexRow`,
    `IndexEnds` and `RelationshipKindText`. `dotnet run --project DSAExperimentation.Learning --
    index` writes `DSAExperimentation.Learning/Generated/relationships.tsv`: 12,643 rows over 2,237
    enrolled strategies - uses/derived 7,508, implements/verified 2,229, benchmarked-against/declared
    2,285, requires/declared 311, implements/declared 302, benchmarked-against/measured 8.
    `LibraryReach` and `LibraryTiers` are extracted from `LibraryCategoryDiscoverer`, which now reads
    the one walk; the harness grants the learning project its internals and `CatalogStrategy.Method`
    exposes the strategy's own method. 77 learning tests pass, including the freshness comparison
    (naming the refresh command and the first differing line), the two spot checks (Koko's
    `MinEatingSpeedByPredicateSearch` uses `MonotonePredicateSearch`; LC 104's `MaxDepthByTreeMetrics`
    uses `TreeFold`), one uses row for every enrolled strategy, and every end resolving to a type or
    method; 15 reach, tier, discoverer and IL-reader benchmarks tests pass. The proof held: replacing
    Koko's predicate-search body with the manual bisection removed its two uses rows and
    `GeneratedIndex_MatchesTheCode` failed naming line 6490 and the refresh command; restoring the
    saved file and rebuilding returned all 77 to green. Lint: every C# phase over the four touched
    projects reports no live finding on a line this item changed; the two solution files
    `check-test-coverage` cannot parse were set aside and restored byte-identically for that check,
    which then reports none in the new code. `suppressions.json` gains one `check-primary-constructor`
    entry (a private constructor must follow the properties `check-vertical-organization` orders),
    one `check-scope-discipline` entry (the walk's process-wide IL memo), one `check-nested-call` glob
    for `DSAExperimentation.Learning.Tests/**` (the eight assertion-argument sites whose local-variable
    remedy would rewrite each expression-bodied test into a block, which `check-expression-bodies`
    forbids) and one `check-literals` entry for `LibraryTiersTests.cs` (the asserted tier-relative
    namespace), each with its measured reason.
    The full Benchmarks.Tests (12,717) and Learning.Tests (77) suites pass on the pass's own tree;
    the landing gate runs every project in full.

- **P1.3 Curated relationships and strategy roles, for the two slices — DONE (2026-12-03).**
  - Change:
    - Curated relationships in `DSAExperimentation.Learning/Relationships/<Family>.cs`, every end
      named with `typeof` or `nameof`: refines, composes, represents, reduces to (a strategy to a
      concept, with the variation it takes), requires (also from a strategy, naming the concepts it
      needs beyond the one it reduces to), eliminates, alternative to, equivalent to, dual of, and
      Proposed potential applicability.
    - Strategy roles (§21.3) as a flags attribute in `DSAExperimentation.LeetCode`
      (`[StrategyRoles(StrategyRole.Reference | StrategyRole.Interview)]`) on the strategies of the
      slice problems.
    - The slices:
      - Monotone boundary search: its variations explicit sorted sequence (LC 35, LC 34), implicit
        numeric range (LC 69, LC 278), computed feasibility (LC 875, LC 1011) and composed
        feasibility (LC 410).
      - The folds: graph fold (`CheckedFold`), DAG fold, tree fold and binary-tree fold as concepts
        with their refinements, over LC 104, 110, 111, 124 and 543.
      Other problems the derived index shows using these engines are listed on the pages but not
      curated.
  - Territory: `DSAExperimentation.Learning/**`, `DSAExperimentation.Learning.Tests/**`, a new
    attribute file in `DSAExperimentation.LeetCode`, the slice problems' solution files (attribute
    lines only), this item.
  - Done when:
    - every strategy of every slice problem has roles and a `reduces to` with a variation;
    - a test checks that each variation used belongs to the concept it is used with;
    - gate PASS; lint clean.
  - Must not:
    - curate outside the slices;
    - assign `Restricted`, which P1.8 does once strategies have declared domains;
    - derive a role from a name;
    - state a Proposed relationship as `uses` or `implements`.
  - Proof: a `reduces to` naming another concept's variation must fail the test.
  - Outcome: `Concepts/` holds `MonotoneBoundarySearch` (four variations: explicit sorted sequence,
    implicit numeric range, computed feasibility and composed feasibility) and the four fold concepts
    `GraphFold`, `DagFold`, `TreeFold` and `BinaryTreeFold` (three and five variations), each with its
    authored `.md`. The refinements are curated: `DagFold` refines `GraphFold`, `TreeFold` refines
    `DagFold` and `BinaryTreeFold` refines `TreeFold`. `Relationships/BoundaryMaintenance.cs` and
    `Relationships/RecursiveDecomposition.cs` hold 26 `Declared` relationships - 14 monotone
    reductions, 9 fold reductions and the 3 refinements - every end a `typeof` or `nameof`, and
    `Relationship` now carries the variation a reduction takes (a fourth constructor parameter, inside
    the limit) while `CuratedRelationships` discovers the two family files. `StrategyRole` and
    `StrategyRolesAttribute` in `DSAExperimentation.LeetCode` put one role on each of the 23 strategies
    of the 12 slice problems: 6 `Reference`, 7 `Interview`, 10 `Composed`, none `Restricted`. 51
    learning tests pass (39 before; the 12 new ones check the variation's concept, every slice
    strategy's role and reduction, that nothing is curated outside the slices, and the fold chain).
    The proof held on the final tree: giving Koko Eating Bananas' predicate-search reduction
    `TreeFold.HeightMeasure` failed `EveryReductionWithAVariation_TakesOneOfTheConceptsOwnVariations`;
    restoring `MonotoneBoundarySearch.ComputedFeasibility` returned all 51 to green. Lint: every C#
    phase's checks over `DSAExperimentation.Learning`, `DSAExperimentation.Learning.Tests`,
    `DSAExperimentation.LeetCode` and `DSAExperimentation.LeetCode.Solutions`, with
    `check-test-coverage` (which needs source and tests in one tree) run over the whole tree. The two
    solution files whose C# front end cannot read were set aside for that corpus run and the other
    corpus-sensitive checks and restored byte-identically (their sha256 unchanged). `diff-scoped-
    findings` puts 0 of the Solutions project's 236 live findings on a changed line, including 0 of
    the 2 pre-existing findings on `BalancedBinaryTreeSolution.cs` (vertical organization and
    conditional expression); no advisory finding on a new file counts, and the corpus
    `check-test-coverage` run reports none in any file the item added or changed. Gate PASS.
    This redo on 2026-12-03 restates the same tree on the current tip after the lander reported a
    conflict outside the shared ledger files; the code files are unchanged byte for byte (checked by
    sha1 against their blobs), and with P1.4-W1's fifteen specialization tests the merged tree runs
    66 learning tests, all passing. The redo's own `diff-scoped-findings` read puts 0 of the merged
    Solutions project's 235 live findings on a changed line, and its only findings on a changed line
    are the two advisory `name-semantics` rows on the new stateless test classes.

- **P1.4 Specialization records, for the two slices — DONE (split 2026-12-03 into P1.4-W1 and
  P1.4-W2).** The item holds two things that land in different places and are proved apart: the
  model's record of a specialization with the rule pairing it to its heading, and the two slices'
  records with their prose. The first needs only P1.1's concepts; the second needs the slice
  concepts P1.3 creates, which do not exist until P1.3 lands. Its scope is carried unchanged by the
  two parts below, a commit each; W1 runs as soon as P1.1 is DONE, W2 after P1.3 and W1.

- **P1.4-W1 The specialization record and its heading pairing — DONE (2026-12-03).**
  - Why: a record that says why one implementation differs from another needs a typed shape - its
    two concept ends, the implementations on each side and its evidence - and a rule binding it to
    the prose that argues it. P1.4's records cannot be written until P1.3 defines the slice
    concepts; the shape and the rule can, and P1.1's convention of proving the model's rules over a
    probe concept is how they are proved before the slices exist.
  - Change:
    - `SpecializationRecord`, a sealed record in `Learning/Model/`: `From` and `To`, each a concept
      end built with `RelationshipEnd.Concept(typeof ...)` and refused unless its kind is Concept;
      `FromImplementations` and `ToImplementations`, the implementations on each side, each a
      `RelationshipEnd` (a library type, or a strategy named by `typeof` and the `nameof` of its
      method); and `Evidence`, a `Type` naming the contract test class or benchmark class the record
      rests on, refused unless it is a class. No prose field: the eight aspects of ARCHITECTURE.md
      §21.4's record (the guarantee added, the state and operations removed, the proof obligation,
      what fails when the guarantee is false, the complexity changed, the kind of specialization,
      how each property is realized, and the abstractions eliminated) live in Markdown.
    - The heading rule in `ConceptDocuments`, one source for the check and for P1.5's writer: a
      record from concept F to concept T carries the heading `Specialization: <F.Title> to <T.Title>`
      in T's document, and the eight aspects are its subsections.
    - Discovery in `ConceptSet`, as for variations: a record is a static property of type
      `SpecializationRecord` declared on a concept type and found by reflection, never a hand list.
    - A pairing check that, over a concept set and a documents directory, reports both directions:
      every discovered record whose `To` is a concept in the set and has no heading in its document,
      and every specialization heading in a document that no record claims.
    - Tests over probe concepts (P1.1's `ProbeConcept`, or a second probe, with a document in the
      tests' own directory): a declared record pairs with its heading; a deleted heading and an
      orphan heading each fail; a non-concept end, an implementation that is neither a library type
      nor a strategy, and evidence that is not a class are refused at construction.
  - Territory: `DSAExperimentation.Learning/**`, `DSAExperimentation.Learning.Tests/**`, this item.
  - Done when:
    - `SpecializationRecord` carries its two concept ends, its implementations and its evidence, and
      refuses a non-concept end, an implementation outside the two kinds, and evidence that is not
      a class;
    - `ConceptSet` discovers a probe concept's declared records with no hand list;
    - the probe record pairs with its heading, and both an orphan heading and a deleted heading
      fail the pairing check;
    - gate PASS; lint clean.
  - Must not:
    - write the eight aspects as C# strings or attributes;
    - keep a hand-written list of records, concepts or headings;
    - let the check and a future writer read different heading formats.
  - Proof: deleting the probe record's heading must fail the pairing test, and restoring it must
    return the test to green.
  - Outcome: `Learning/Model/SpecializationRecord` (a sealed record carrying the two concept ends,
    the implementations on each side and the evidence class; each refused unless it is of the kind
    the record claims) and `Learning/Model/SpecializationImplementations` (the two implementation
    lists as one constructor argument, so the record keeps four parameters). `ConceptDocuments`
    gains the one heading format - `Specialization: <From.Title> to <To.Title>` - that both the
    check and P1.5's writer read, and `SpecializationFindings`, the pairing check in both
    directions over a concept set and a documents directory. `ConceptSet.SpecializationRecordsOf`
    discovers the static `SpecializationRecord` properties a concept declares, as `VariationsOf`
    does. A second probe, `SpecializedProbeConcept`, carries the heading `ProbeConcept`'s probe
    record pairs with; the eight aspects are its subsections in Markdown, and no C# field repeats
    them. 54 tests pass (15 new). The proof held: deleting the `## Specialization:` line of
    `SpecializedProbeConcept.md` failed
    `SpecializationFindings_TheProbeRecordsHeadingPairsWithItsDocument`, and writing the file back
    returned all 54 to green, byte-identical (`cmp`). Lint: the C# phases' checks, swept over the
    whole worktree, report no live finding on a changed line (`diff-scoped-findings`: 0 of 1207);
    `check-test-coverage` is configuration-blind over one folder, which is why the sweep targets
    the worktree that holds both learning projects. No timed code changed, so nothing joins phase
    1's measurement list.

- **P1.4-W2 The two slices' specialization records — DONE (2026-12-03).**
  - Why: the records and the prose that argues each are what the concept pages show; they can be
    written only once P1.3 has created the slice concepts whose ends they name.
  - Change:
    - Records for the folds, each with its heading in the `to` concept's document: graph fold to DAG
      fold (acyclicity: removes cycle detection and the visiting state), and DAG fold to tree fold
      (unique ancestry: removes the memo). The implementations are `CheckedFold` on the graph end,
      `DagFold` on the DAG end and `TreeFold` on the tree end, named by `typeof`. A tree-fold to
      binary-tree-fold record is written only if a dedicated binary-tree fold implementation exists;
      none does today, so it is not written and this item records why.
    - Records for monotone boundary search, each with its heading in the `to` concept's document:
      first-true over a monotone predicate to a lower bound over a sorted array, and first-true over
      a monotone predicate to an answer search over an integer range with a feasibility test, whose
      proof obligation is that feasibility is monotone. The implementations are the library types
      that realize each end (`MonotonePredicateSearch`, `BinarySearch` and the computed-feasibility
      search beside it), named by `typeof` from the code.
    - Every end is a concept of the slice. Where the slice has modelled an end as a variation rather
      than a concept, W2 adds its concept in `Learning/Concepts/` - a sealed `Concept` in the
      variation's family with a Markdown document beside it and no variations of its own - and
      records the choice in "L12 loop decisions". The problems stay grouped under P1.3's variations;
      the record links the general concept to the specialization concept.
    - Each record's document carries the eight aspects of §21.4 as subsections: the guarantee added,
      the state and operations removed, the proof obligation, what fails when the guarantee is false,
      the complexity changed, the kind of specialization, how each property is realized, and the
      abstractions eliminated.
    - `FoldTierBenchmarks` and `SkewedFoldTierBenchmarks` are the fold records' evidence; each
      monotone record's evidence is the existing benchmark class that compares its implementations,
      named by `typeof` after it is found in the Benchmarks project.
    - Applicable problems are not written down: they are derived from the problems whose strategies
      use the `to` side.
  - Territory: `DSAExperimentation.Learning/**`, `DSAExperimentation.Learning.Tests/**`, this item.
  - Done when:
    - the records above exist, each with its heading in its `to` concept's document;
    - the pairing test over the learning project's real concepts passes, both ways;
    - each piece of evidence names an existing class;
    - gate PASS; lint clean.
  - Must not:
    - write a record for an implementation the repository lacks (that is a Proposed relationship);
    - claim a complexity change that the implementations do not show;
    - link evidence that does not exist;
    - write the applicable problems down by hand.
  - Proof: deleting a real record's heading must fail the pairing test, and restoring it must return
    the test to green.
  - Outcome: `Concepts/GraphFold` declares `ToDagFold` (graph fold to DAG fold, implementations
    `CheckedFold` to `DagFold`, evidence `FoldTierBenchmarks`) and `Concepts/DagFold` declares
    `ToTreeFold` (DAG fold to tree fold, implementations `DagFold` to `TreeFold`, evidence
    `SkewedFoldTierBenchmarks`); each heading and its eight subsections sit in the `to` concept's
    `.md` (`DagFold.md`, `TreeFold.md`). `Concepts/MonotoneBoundarySearch` declares
    `ToLowerBoundSearch` (implementations `MonotonePredicateSearch` to `BinarySearch`, evidence
    `SearchInsertPositionBenchmarks`) and `ToAnswerSearch` (implementations `BinarySearch` to
    `MonotonePredicateSearch`, evidence `KokoEatingBananasBenchmarks`), whose `to` concepts are the
    new `Concepts/LowerBoundSearch` and `Concepts/AnswerSearch` - sealed `Concept`s in
    `BoundaryMaintenance`, no variations, each with a document carrying the heading and the eight
    subsections. No tree-fold-to-binary-tree-fold record is written: `BinaryTreeFold` is reached
    through `TreeFold` with `BinaryTreeTopology` as the topology, and no dedicated binary-tree fold
    implementation exists, so such a record would name an implementation the repository lacks. The
    library implementation ends are named fully-qualified because the learning concepts `DagFold` and
    `TreeFold` shadow the library types of the same names inside the learning namespace. Two tests
    join `ConceptDocumentsTests`: `SpecializationFindings` over the learning project's real concepts
    both ways, and the eight-subsections check over each real record's `to` document. 106 learning
    tests pass (2 new). The proof held: deleting `TreeFold.md`'s
    `## Specialization: DAG fold to Tree fold` heading failed
    `SpecializationFindings_TheLearningProjectsRecordsPairWithTheirDocuments`, and writing the heading
    back returned all 106 to green. This re-commits the item on the current tip after the landing
    gate reported a conflict; the code is the same tree. No timed code changed, so nothing joins
    phase 1's measurement list.

- **P1.5-W1 The page generator — DONE (2026-12-03).**
  - Why: P1.1's model, P1.2's derived index, P1.3's curated relationships and strategy roles and
    P1.4's specialization records are facts with no page to read them on, and §21.4 makes the
    generated concept page, its authored sections first and its generated ones after, the index's
    unit of reading. P1.5 is split (see "L12 loop decisions"): this part is the generator and the
    families page; P1.5-W2 writes the slice concepts' authored prose.
  - Change: `dotnet run --project DSAExperimentation.Learning -- pages` writes
    `DSAExperimentation.Learning/Generated/Concepts/<Name>.md` for every concept of the learning
    project's `ConceptSet`, discovered by type and never listed by hand, and `Generated/README.md`.
    - Each page carries §21.4's twelve authored sections in its order - definition, mathematical
      foundations, computational model (objective, state, transitions, evaluation policy,
      termination), preconditions, invariants, derivation, general implementation, specialization
      axes, failure conditions, deviations, complexity, interview derivation - read from the
      concept's authored `.md` beside it (P1.1's `ConceptDocuments`) and rendered under its
      heading. A section the `.md` does not carry is written as "not written yet" rather than
      failing. The twelve titles and the marker are declared once, in one place.
    - Then the generated sections, in §21.4's order: related concepts by relationship kind and
      evidence class, where a Proposed relationship is named Proposed and never shown as an
      implemented one; specialization records (P1.4), each under its heading; implementations (the
      types the derived index names for the concept); experiments, each `benchmarked against` row
      with the Measured row and date the derived index holds for it, and a statement that it has
      none where it does not; and the problems that apply the concept, grouped by the
      variation each takes of it. Each problem names its constraints and its complexity under
      them, its strategies with their roles (P1.3) and their per-verdict counts (P0.3), and each
      strategy's further required concepts (P1.3).
    - `Generated/README.md` lists the eleven families (§21.4, P1.1's `ConceptFamily`), each with
      its concepts; a concept appears under every family it declares.
    - Freshness is tested as in P1.2: a test regenerates the pages and fails when a committed file
      differs, naming the command that refreshes it, so freshness is checked apart from
      correctness. The renderer is tested over a fixture concept in `Learning.Tests` whose `.md`
      omits some sections, so the "not written yet" rule is proved without a slice concept lacking
      prose.
  - Territory: `DSAExperimentation.Learning/**` (the `pages` command, the renderer, `Generated/`),
    `DSAExperimentation.Learning.Tests/**`, this item.
  - Done when:
    - `pages` writes a page for every concept and `Generated/README.md`, committed, and the
      freshness test passes;
    - a page's authored sections appear in §21.4's order and an absent one renders "not written
      yet" (the fixture test);
    - a relationship of each evidence class renders under its class, and a Proposed one is not
      rendered as implemented;
    - a specialization record renders with its heading, and an experiment without a Measured row
      says so rather than stating a measurement;
    - every problem application on a page names at least one strategy with its role and its
      verdict counts, and each strategy's required concepts where it has any;
    - gate PASS; lint clean.
  - Must not:
    - hand-edit `Generated/`;
    - write a generated section with no source, or render a Proposed relationship as implemented;
    - render an authored section from C# instead of the concept's `.md`, or keep the twelve titles
      in more than one place;
    - fail a page because an authored section is missing;
    - keep a hand-written list of concepts, families or strategies.
  - Proof: changing one slice strategy's roles must change its concept's page and fail the
    freshness test until `pages` is run; restore the roles byte for byte and run `pages` to
    restore the page.
  - Outcome: `dotnet run --project DSAExperimentation.Learning -- pages` writes
    `Generated/Concepts/<Name>.md` for the seven concepts `ConceptSet` discovers (AnswerSearch,
    BinaryTreeFold, DagFold, GraphFold, LowerBoundSearch, MonotoneBoundarySearch, TreeFold) and
    `Generated/README.md` listing the eleven families. `ConceptSections` declares the twelve
    authored titles and the `##` marker once and reads each section's prose from the concept's
    `.md` (`BodyUnder` also reads a specialization record's prose); `ConceptPageRenderer` writes a
    `ConceptPage` that `ConceptPageBuilder` gathers, so a fixture in `Learning.Tests`
    (`PageFixtureConcept`, two of the twelve sections present) proves the writer's rules: the
    authored order with absent sections written "not written yet", a relationship of each evidence
    class under its name with a Proposed one named Proposed, a specialization record under its
    heading with its prose, an experiment with and without a measured row, and a problem whose
    strategies carry roles, five verdict counts and required concepts where any.
    `ConceptApplications` reads the problems from the curated reductions grouped by variation
    (P1.6 reuses it); implementations are the library types the records name, each with the count of
    enrolled strategies the derived index shows reaching it; experiments are the `benchmarked
    against` rows whose class is a record's evidence, with `baseline.tsv`'s captured date or "no
    measured row". 138 learning tests pass, including the freshness test that regenerates every page
    and names the command. The proof held: changing Search Insert Position's
    `SearchInsertByBinarySearchLowerBound` role from Composed to Interview failed
    `GeneratedPages_MatchTheCode`; restoring the role byte for byte and rebuilding returned it to
    green, and `pages` rewrote the committed pages unchanged. Lint: every C# phase over
    `DSAExperimentation.Learning` and `DSAExperimentation.Learning.Tests` reports no live finding;
    `check-test-coverage`, which needs source and tests in one tree, was run over the whole tree
    with the two files its C# front end cannot read (`MultilevelListNotation.cs`,
    `ParseLispExpressionPromise.cs`) set aside and restored byte-identically (sha256 unchanged), and
    reports none on any file this item added or changed. `suppressions.json` gains two
    `check-literals` globs (the page writer's Markdown and the section split's separators) and two
    `check-tree-legibility` entries (a singular record against its plural set and writer). Gate PASS.

- **P1.5-W2 The authored sections of the slice concepts — DONE (2026-12-03).**
  - Why: §21.4 puts a page's authored sections first, and P1.5-W1 renders them as "not written
    yet" until they exist. The two vertical slices are phase 1's proof, so their concepts' prose
    is the phase's content deliverable, and every claim must be checkable against the code or a
    standard source; the phase-1 audit reviews them for mathematical correctness before the phase
    closes.
  - Change: write the twelve sections of §21.4 in each of the five slice concepts' `.md` beside its
    class (P1.3: monotone boundary search, the graph fold, the DAG fold, the tree fold and the
    binary-tree fold), each stating a fact rather than restating a generated section; the less
    obvious sections read as follows:
    - the mathematical foundations name what the method rests on - a monotone predicate's first
      true index is the lower bound the statement asks for, and a fold is governed by its monoid's
      associativity and identity;
    - the computational model names the objective (find, count, optimize or enumerate), the state,
      the transitions, the evaluation policy and termination;
    - the invariants are §21.7's - a fold's node value is a function of its descendants' values,
      and a binary search's range always retains the first true while the predicate flips once;
    - the deviations say where an application departs from the general structure and whether the
      limit is mathematical or the library's, such as LC 124's maximum path sum carrying a
      running best beside the folded value;
    - the complexity states the general cost and each application's cost under the problem's
      constraints, and the interview derivation gives the path from a problem statement to the
      concept.
    Then regenerate `Generated/` with `pages`.
  - Territory: the five slice concepts' `.md` under `DSAExperimentation.Learning/Concepts/`,
    `DSAExperimentation.Learning/Generated/**` (regenerated), `DSAExperimentation.Learning.Tests/**`,
    this item.
  - Done when:
    - each of the five slice concepts' `.md` carries all twelve sections, non-empty, under §21.4's
      headings, and a test holds every slice concept to it;
    - every claim is checkable: each complexity statement names the operation and the constraints
      it holds under, and each mathematical statement names the theorem or definition it rests on;
    - the pages are regenerated and the freshness test passes;
    - gate PASS; lint clean.
  - Must not:
    - duplicate a generated section's content in prose;
    - make a claim the code or a standard source does not support;
    - edit a generated page by hand;
    - write prose in C#.
  - Proof: removing one section from one slice concept's `.md` must fail the all-sections test;
    restore it byte for byte and rerun `pages`.
  - Outcome: the five slice concepts' `.md` - `MonotoneBoundarySearch`, `GraphFold`, `DagFold`,
    `TreeFold` and `BinaryTreeFold` - carry all twelve of §21.4's authored sections under the titles
    `ConceptSections` declares, each with content rather than a placeholder; the two specialization
    records' headings and eight subsections in `DagFold.md` and `TreeFold.md` are preserved. The prose
    states facts that the generated sections do not: definitions and the theorems each rest on
    (monotonicity and transitivity of the order for the boundary, well-foundedness and structural
    induction plus the monoid laws for the folds), the objective/state/transition/termination model,
    the preconditions and §21.7's structural and algorithmic invariants (the boundary stays in the
    remaining interval; a fold's node value is a function of its descendants'), the derivation from a
    linear scan and from the memoized graph tier, the library method each tier runs, the axes without
    restating the records, the failure modes (a non-monotone predicate, a false acyclicity or unique
    ancestry, a non-pure algebra, the compacted binary child view, marker collisions), the deviations
    with their limit named (Newton's iteration, LC 34's two boundaries, LC 111's early-stopping
    reduce, LC 124's running best beside the folded gain, the reference strategies), each
    application's cost under its catalog constraints, and an interview derivation. `Generated/` is
    regenerated: the five pages no longer render "not written yet", and `AnswerSearch.md` and
    `LowerBoundSearch.md` keep their placeholders because the item names the five slice concepts and
    P1.4-W2's two specialization concepts are not among them.
    `SliceConceptSectionsTests` derives the slice concepts from the curated relationships (the
    reduction targets, then the refinement closure around them) rather than a hand list, pins the
    five, and holds every one to all twelve non-empty sections; 140 learning tests pass. The proof
    held: deleting BinaryTreeFold's `## Interview derivation` section failed
    `EverySliceConcept_CarriesAllTwelveAuthoredSections`, and restoring the file byte for byte
    (sha256 `d660bd55...30f15d`) and rerunning `pages` returned all 140 to green. Lint: every C#
    phase over `DSAExperimentation.Learning` and `DSAExperimentation.Learning.Tests` reports no live
    finding (the one new finding, a `check-class-size` cluster split on the new test class, was fixed
    by making the helper call explicit); `check-test-coverage` needs source and tests in one tree, so
    the testing phase ran over the whole tree with the two files its C# front end cannot read
    (`MultilevelListNotation.cs`, `ParseLispExpressionPromise.cs`) set aside and restored
    byte-identically (their sha256 unchanged), and reports no finding in `Learning.Tests`;
    `check-duplicate-constant` over the whole tree reports only pre-existing findings outside the
    changed files. The change is docs plus one test file, so this pass ran the touched project's
    build and tests rather than the full gate; the loop's lander gates the whole repository on
    every landing.

- **P1.6 Study views — DONE (2026-12-03; `f0336635`, `bf5a2e25`).** The `study` command writes the concept-first paths, the
  blind practice lists with their keys, and the progress summary; three families carry a
  `FamilyDefinition` with its authored prose; `Practice/log.tsv` is added with its header row only.
  The family-definition, blind-entry, key-order and progress-summarizer tests hold the rules, and the
  freshness test covers every study page but `progress.md`. Re-verified at HEAD on 2026-12-03:
  `DSAExperimentation.Learning.Tests` builds and passes 198 of 198.
  - Why: the concept index answers "what serves this problem" only for a reader who already knows
    which concept to look up. §21.7's study views turn the index outward: a concept-first path
    orders a family's concepts for study, a blind list withholds every label so recognition is
    practised rather than recalled, and the owner's practice log is summarized by §21.7's measures
    rather than by a count of problems solved. P1.5-W1's pages are the unit of reading; this item
    is the unit of practice over them.
  - Change: `dotnet run --project DSAExperimentation.Learning -- study` writes the pages below and
    nothing else; `Generated/` stays generated, and no page is hand-edited.
    - **A family's curated definition.** A family with concepts needs the definition its study
      order comes from. `Learning/Model/` gains an abstract `FamilyDefinition` record carrying an
      abstract `ConceptFamily`, title and `StudyOrder`; `Learning/Families/<Name>.cs` declares a
      sealed record deriving from it, its `StudyOrder` an explicit `IReadOnlyList<Type>` of concept
      types, and `<Name>.md` beside it authors the family's definition in prose. Discovery is by
      reflection, as `ConceptSet` discovers concepts and variations; there is no hand list. A
      definition is required for every family at least one concept declares, and must name exactly
      that family's concepts, each once: a missing definition, a concept missing from its family's
      order, a concept of another family in it, and a duplicate each fail a test. The family's file
      name element is its `ConceptFamily` name in kebab-case, produced by one helper used for every
      family page.
    - **Concept-first paths**, `Generated/Study/path-<family>.md` for every family with a
      definition: its concepts in `StudyOrder`, each with its variations (`ConceptSet`) and its
      problems grouped by variation, read from the same problem-application model P1.5-W1 renders
      the concept pages from, not derived a second time.
    - **Blind practice lists**, `Generated/Study/blind-<family>.md` for every family with a
      definition and `Generated/Study/blind-all.md` across all of them: the problems of those
      concepts, deduplicated by title slug, each entry one line carrying only LeetCode's title and
      its URL - no difficulty, concept, variation, strategy or family. The order is a fixed-seed
      shuffle: ascending FNV-1a 64-bit over the UTF-8 bytes of `<seed>:<titleSlug>`, ties by slug
      ordinal, with one seed constant in one place, so the order is a fact across processes and
      runs (`HashCode` and `string.GetHashCode` are seeded per process and are not used). The file
      name is the navigator's label, not page content: the page body names nothing. The key sits
      apart, `blind-<family>-key.md` and `blind-all-key.md`, listing the same problems in the same
      order with the concept, the variation and the family each takes.
    - **Progress**, `Generated/Study/progress.md`, summarizing `Learning/Practice/log.tsv` per
      concept and family. The item adds the log with its header row only, tab-separated: `date`,
      `problem`, `minutes_to_name`, `model`, `model_correct`, `solved_unaided`, `minutes_to_solve`,
      `invariant`. One row is one attempt: the date as `yyyy-MM-dd`; the problem's title slug;
      whole non-negative minutes to name the model, empty when none was named; `model`, the simple
      name of the concept the attempt named; `model_correct` and `solved_unaided`, `yes` or `no`;
      whole non-negative minutes to solve, empty when not solved unaided; and `invariant`, the
      invariant the attempt stated, empty when none. A row's concept is the one its `model` names
      and its family that concept's, so an attempt counts under every family its concept declares;
      a `model` naming no concept is reported on the page as an unrecognized count with its line
      number, never silently grouped or dropped, and does not fail the command. For each concept
      and family the page states the number of attempts and, each over the non-empty values it is
      drawn from, the median minutes to name, the share whose model was right, the share solved
      unaided, the median minutes to solve and the share that stated an invariant. It states in
      one line that §21.7's complexity-and-alternatives and transfer measures have no column in
      this log and are not shown, rather than inventing them. It never ranks or measures progress
      by problem count.
  - Territory: `DSAExperimentation.Learning/**` (the `study` command and renderer, `Families/`,
    the family-definition model, `Practice/log.tsv` with its header only, `Generated/Study/**`),
    `DSAExperimentation.Learning.Tests/**`, this item. P1.5-W1's `Generated/README.md` and concept
    pages are unchanged: the README is an index and the study path is the curriculum, so neither
    is made to agree with the other's order.
  - Done when:
    - `study` writes the `path-*`, `blind-*`, `blind-*-key` and `progress` pages, committed; a
      freshness test regenerates every study page except `progress.md` and fails on any difference,
      naming `study` as the command that refreshes them;
    - the family-definition tests hold every family with concepts to a definition naming exactly
      its concepts once, with an authored `.md` beside it;
    - a blind page carries each problem's title and URL and no concept, variation, strategy or
      family name: the test checks each entry is exactly one `- [<title>](<url>)` line whose
      title and URL are the catalog's for that slug, so any added label fails it;
    - a test checks each list's problem set equals its key's, entry for entry in the same order;
    - the progress summarizer is tested over a sample log in the tests: medians and shares over the
      non-empty values, an unrecognized model reported, and no measure drawn from a column the log
      lacks; the committed `progress.md` is the empty-log summary and is not freshness-tested,
      since the owner's log changes without running a command;
    - gate PASS; lint clean.
  - Must not:
    - label a blind page in its body;
    - generate or edit the owner's log, or hand-edit `Generated/`;
    - rank or measure progress by problem count;
    - derive a family's study order from a name, a count or the relationship graph rather than the
      family's definition;
    - let anything but the progress renderer read `Practice/log.tsv` (§21.8's interim note);
    - keep a hand-written list of families, concepts, problems or strategies.
  - Proof: putting a concept's name on one blind entry must fail the blind-page test; remove it and
    rerun `study` to restore the page. Removing one concept from a family definition's
    `StudyOrder` must fail the definition test; restore it byte for byte.

- **P1.8-W1 The domain attribute and the seven restricted strategies — DONE.**
  - Why: phase 0 kept each restricted implementation's refusals under a reach, because no
    applicability verdict existed (loop decision of 2026-12-03 on W2's and W5's bounds). §21.5 makes
    applicability a fact apart from budget. The ruling the owner approved on 2026-12-03 needs an item
    that carries it: a restricted strategy's domain lies inside the problem's (D_strategy ⊆
    D_problem), and the strategy is never silently presented as a full solution. P0.1-W6a's evidence
    marks 58 strategy-case rows refused by a declared domain: 52 belong to strategies whose budget
    reach is stricter still (the subset-mask strategies and Count K-Reducible's brute force), and 6
    are Rectangle Overlap's unit-grid scan, the evidence's one strategy whose only ground for a reach
    was a domain refusal. This part declares the domains and their bounds; the harness that reads
    them is P1.8-W2 and the page that states them is P1.8-W3.
  - Change:
    - A `LeetCodeDomainAttribute(Type domain)` in
      `DSAExperimentation.LeetCode/LeetCodeDomainAttribute.cs`, beside `RewritesInputAttribute` and
      P0.1's `LeetCodeReachAttribute`, on one overload of a strategy's name - the one the catalog
      binds - and naming a static class whose `IsInDomain` takes that overload's inputs, as a
      promise's `IsKeptBy` and a reach's `IsWithin` do. At most one per strategy; `AllowMultiple =
      false` refuses a second at compile time, naming the attribute. It names no prose: the bound is
      stated once in the code the predicate and the strategy's refusal both read, and explained in
      the problem's comment and on the concept page.
    - One source for the bound. Each restricted strategy refuses past a bound its code declares;
      the domain's `IsInDomain` and the refusal must read that same declaration - a bound constant
      and, where the check is more than one comparison, one `internal static` predicate in the
      solution class that both call - never two copies. Where the refusal throws, its message is the
      domain type's one `Reason` text, so the guarantee, the exception message and the catalog's
      verdict cannot drift apart (the recorded decision of 2026-12-03); the predicate mirrors the
      refusal, it does not replace it. A test holds each domain predicate and its strategy's own
      refusal to agreeing over a spread of inputs around the bound.
    - `StrategyRole.Restricted` (P1.3's flags attribute) is set on every strategy that carries a
      domain and on no other: the two mask recursions of Chalkboard XOR Game and the subset brute
      forces of Count the Number of Square-Free Subsets, Find Polygon with the Largest Perimeter and
      Longest Binary Subsequence Less Than or Equal to K (P0.1-W2), Count K-Reducible Numbers Less
      Than N's brute force and Rectangle Overlap's unit-grid scan (P0.1-W5). Closest Subsequence
      Sum's mask brute force declares none: its 63-element bound exceeds LC 1755's own bound of 40,
      so it refuses no problem input and is not restricted within the problem's domain.
    - P1.3's ban on assigning `Restricted` ends with this item. Its slice-scoped guard
      (`NoSliceStrategy_CarriesTheRestrictedRole`) still holds, because none of the seven is a slice
      strategy; the guard stays and its message loses its reference to P1.8 in P1.8-W3, where the
      learning project is in territory.
  - Territory: `DSAExperimentation.LeetCode/LeetCodeDomainAttribute.cs`; the seven strategies'
    solution folders (their domain type's file, the attribute and `StrategyRoles` lines, the bound,
    the refusal and the comments); their `DSAExperimentation.LeetCode.Solutions.Tests` folders where
    a test reads the refusal; §17.13's paragraph on the statements made on a strategy; this item.
    `DSAExperimentation.LeetCode`'s `InternalsVisibleTo` for the learning project already exists
    (P1.3), so no project file changes, and every reach is unchanged in this part: the one reach
    removal is P1.8-W2, where the harness reads the domain.
  - Done when:
    - each of the seven strategies carries one `[LeetCodeDomain]` and `StrategyRole.Restricted`,
      and its `IsInDomain` reads the same declaration as its refusal;
    - a test holds each strategy's domain predicate and its own refusal to agreeing over inputs
      around the bound;
    - the attribute's `AllowMultiple = false` is stated, so a second domain on one strategy is a
      compile-time error naming it;
    - Closest Subsequence Sum's mask brute force carries no domain and no `Restricted`;
    - no reach changes in this part;
    - the commit lists, per strategy, its domain's bound and the test that holds the pair;
    - gate PASS; lint clean.
  - Must not:
    - change a problem's semantics or a recorded output;
    - declare a domain to hide a defect (a wrong answer inside the problem's constraints stays a
      defect, §21.5);
    - state a domain wider than the strategy's code guarantees or narrower than its refusal;
    - give a strategy a domain the problem's own constraints cannot reach (Closest Subsequence
      Sum's 63-element mask bound), which would label a complete solution restricted;
    - put a domain on the question or make it a default for every strategy;
    - write the domain's explanation as a C# string on the attribute;
    - remove a reach, retire the slice guard, or edit the harness in this part.
  - Proof: shift one mask strategy's domain predicate by one around its bound (accepting 64
    elements while the refusal still reads 63): the agreement test must fail, then the predicate is
    restored byte for byte.
  - Outcome: `LeetCodeDomainAttribute` in `DSAExperimentation.LeetCode` (`AllowMultiple = false`).
    Seven strategies carry one `[LeetCodeDomain]` and `StrategyRole.Restricted`, and each domain's
    `IsInDomain` and its strategy's refusal read one declaration:
    - Chalkboard XOR Game's `CanAliceWinByBruteForceRecursion` and `CanAliceWinByMemoizedRecursion`:
      63 elements (`ChalkboardXorGameDomainTests`);
    - Count the Number of Square-Free Subsets' `CountByBruteForce`: 63 elements
      (`CountTheNumberOfSquareFreeSubsetsDomainTests`);
    - Find Polygon with the Largest Perimeter's `LargestPerimeterByBruteForceSubsets`: 63
      (`FindPolygonWithTheLargestPerimeterDomainTests`);
    - Longest Binary Subsequence Less Than or Equal to K's `LongestSubsequenceBySubsetEnumeration`:
      63 characters (`LongestBinarySubsequenceLessThanOrEqualToKDomainTests`);
    - Count K-Reducible Numbers Less Than N's `CountKReducibleNumbersByBruteForce`: 63 binary digits
      (`CountKReducibleNumbersLessThanNDomainTests`);
    - Rectangle Overlap's `IsOverlappingByUnitGridIntersectionScan`: int.MaxValue unit cells through
      `IsBoxRepresentable`, which `CellCount` and the domain both read
      (`RectangleOverlapDomainTests`).
    Closest Subsequence Sum's mask brute force carries no domain and no `Restricted` role: its
    63-element bound exceeds LC 1755's own 40, so it refuses no problem input. No reach changed; each
    agreement test checks both sides of its bound. Build clean; Solutions.Tests 12,146 pass;
    Learning.Tests 198 pass; gate PASS; lint clean on changed lines.

- **P1.8-W2 The catalog's domain eligibility and not-applicable verdict — DONE.**
  - Why: W1 declares each restricted strategy's domain, but nothing reads it yet: the harness still
    runs a strategy past its domain and reports the refusal as a failure, or excludes the case
    through the reach as a budget skip. §21.5 makes applicability a verdict of its own, so a case the
    strategy's domain refuses is not applicable - neither a skip (the promise and the reach are not
    its ground) nor a failure - and it is never judged, executed or compared. This part reads W1's
    declarations in the harness and records the verdict, and removes the one reach that only a
    domain refusal justified, since the domain now keeps those cases out.
  - Change:
    - The harness reads the domain in three places, by the mechanism P0.1 gave reaches:
      - `CatalogStrategy` exposes the domain predicate over a case, with the case read into the
        strategy's own parameter types, as it does the reach; its eligibility is the promise, then
        the domain, then the reach.
      - `CatalogColumns.ForStrategy` (a strategy's own run) leaves out a case its own domain
        refuses; `CatalogColumns.For` and `ForComparison` (the comparison every generated arm
        calls) leave out a case any compared strategy's domain refuses, as they leave out one
        beyond any strategy's reach, so every compared arm still answers the same cases. No
        generated arm and no generator changes; a comparison's case set must not change in this
        item (below).
      - P0.3's verdict run gives a case that the strategy's domain refuses its own class: **not
        applicable**, naming the domain type, in the shape P0.3 gives a skipped case's reason and
        counted in the strategy's per-verdict totals. It is neither a skip (the promise and the
        reach are not its ground) nor a failure, and it is never judged, executed or compared; a
        differential verdict never holds another strategy to one not applicable for the case. The
        eligibility order is promise, then domain, then reach: a case the problem's promise drops is
        skipped for its promise; a case the domain refuses is not applicable even where the budget
        reach would also exclude it, so the 58 rows the evidence marks applicability are reported as
        such; a case inside the domain and beyond the reach is skipped for its budget, because the
        run would not have executed it. §21.5's list of verdicts gains not applicable.
    - The reaches P0.1-W6 gave a strategy only because its eligible cases included a domain refusal
      are removed, and the domain takes over keeping those cases out of the strategy's own run.
      That is the evidence's one applicability-only reach, Rectangle Overlap's unit-grid scan (6
      refusals, no over-budget row). Its reach type and the unit test that tests that type alone
      leave with it: no strategy names it any more, the test covers only the deleted predicate, and
      the evidence's 6 excluded rows are all refusals, so every case the removed reach kept out is
      one the domain refuses. A strategy whose eligible cases include an over-budget case keeps its
      budget reach unchanged, with the domain declared beside it: the other 134 reaches of W6a stay,
      and for the mask strategies and Count K-Reducible's brute force the reach is the stricter
      limit.
    - The learning project's `ConceptApplications` names the new verdict in its word table, so the
      page that reads every `CatalogVerdictKind` keeps rendering once the enum member exists; the
      page's own domain entry is P1.8-W3.
  - Territory: `DSAExperimentation.LeetCode.Harness/CatalogStrategy.cs`, `CatalogColumns.cs`,
    `CatalogVerdict.cs`, `CatalogVerification.cs` and their neighbours;
    `DSAExperimentation.LeetCode.Harness.Tests/**`;
    `DSAExperimentation.LeetCode.Solutions.Tests/CatalogCaseTests.cs` and
    `LeetCodeStrategyCoverageTests.cs`;
    `DSAExperimentation.LeetCode.Solutions/RectangleOverlap/RectangleOverlapReach.cs` and
    `DSAExperimentation.LeetCode.Solutions.Tests/RectangleOverlap/RectangleOverlapReachTests.cs`
    (both deleted), beside the scan's solution folder for the reach line's removal;
    `DSAExperimentation.Learning/Model/ConceptApplications.cs` only for the word table's new entry;
    §17.13's paragraphs on reaches and on statements made on a strategy; §21.5's verdict list and
    applicability bullet; this item. `DSAExperimentation.Benchmarks/Catalog/CatalogComparisons.cs`
    and the generator are outside it: no comparison reach and no generated arm changes.
  - Done when:
    - no strategy carries a reach whose only ground was a domain refusal (only Rectangle Overlap's
      unit-grid scan loses one); every remaining reach's excluded cases include an over-budget row;
    - `RectangleOverlapReach` and its test are gone, and the scan's own run is the catalog's cases
      less the six its domain refuses, with the count in the commit;
    - harness tests show that:
      1. a case outside a probe strategy's domain is not applicable, counted, and not failed;
      2. a case inside the domain and beyond the reach is skipped for its reach, and a case the
         domain refuses is not applicable even where the reach would also exclude it;
      3. a case outside one strategy's domain is ineligible for the comparison and for every
         differential check, while the other strategies' own runs still include it;
      4. every comparison's case set is unchanged, question by question;
      5. a second domain on one strategy is refused by name (the attribute's `AllowMultiple = false`,
         pinned by a reflection test);
      6. a strategy all of whose cases are not applicable is not exempt from a named test by
         P0.3's rule, which needs a judged case;
    - the commit lists, per strategy, the cases the catalog reports not applicable, the reach
      removed, and the comparison sets checked; and the Solutions.Tests run time before and after if
      it changes;
    - gate PASS; lint clean.
  - Must not:
    - change a problem's semantics or a recorded output;
    - remove a budget reach, change a reach's bound or `IsWithin`, or give a strategy a reach it was
      not measured to need;
    - keep a case in a comparison that one compared arm cannot answer;
    - count a not-applicable case as judged, executed, skipped for budget or passed;
    - change the learning project beyond the word table's one entry.
  - Proof: with the tests in place, remove Rectangle Overlap unit-grid scan's `[LeetCodeDomain]`
    while its code still refuses case 35 by name; its own run must report that case as failed (the
    refusal surfacing) and the comparison's case set must change, then restore the declaration and
    the reach's absence byte for byte and show the not-applicable count and the comparison set
    return.
  - Outcome: `CatalogStrategy` reads `LeetCodeDomainAttribute` beside the reach (`Domain`,
    `IsInDomain`, and an `IsEligibleFor` that is promise, then domain, then reach).
    `CatalogColumns.ForStrategy` takes the strategy's domain beside its reach, and `For` and
    `ForComparison` leave out a case any compared strategy's domain refuses.
    `CatalogVerdictKind.NotApplicable` and `CatalogVerdict.NotApplicable` name the domain type in the
    case's verdict, counted in the strategy's totals; it is never judged, executed or compared, and
    `Differential` holds no strategy to one not applicable for the case. The seven restricted
    strategies report 58 not-applicable strategy-case rows, P0.1-W6a's count: Chalkboard XOR Game's
    brute force 1 and memoized recursion 1, Count K-Reducible's brute force 26, Square-Free Subsets'
    brute force 2, Find Polygon's brute force 0, Longest Binary Subsequence's subset enumeration 22,
    Rectangle Overlap's unit-grid scan 6. `RectangleOverlapReach` and its test are deleted with the
    scan's reach attribute: its own run is 91 of the 99 catalog cases (2 refused by the promise, 6 by
    its domain), the same 91 the removed 9,000,000-cell reach kept once the promise applied, and its
    comparison is the same 91 cases. `ConceptApplications`' word table names "not applicable", and
    the three concept pages that list slice strategies are regenerated with its 0 column. Checked:
    Harness.Tests 180 pass; Solutions.Tests 12,145 pass in 34 s (12,146 in 34 s before; the two
    deleted reach tests and the added pin account for the count, the timing is unchanged, and no
    generated arm's case set changed, so no measurement is owed); Learning.Tests 198 pass; a harness
    test holds every enrolled solution's comparison set equal to the pre-change rule (promise and
    reaches, with the removed reach restated in the test); lint leaves 0 of 124 findings on a changed
    line across every C# phase over the changed folders and 0 of 45 on the whole-tree
    duplicate-constant check (the testing phase's test-coverage and the sealed-classes and
    composition-over-inheritance checks cannot judge this repository; see the loop decision of this
    date); the proof removed the scan's `[LeetCodeDomain]`, saw case 35 fail with its refusal and the
    comparison grow by six, then restored the declaration byte for byte and saw the sixth verdict and
    the comparison return.

- **P1.8-W3 The concept page's domain entry — DONE (2026-12-03).**
  - Why: W2 makes the catalog report a restricted strategy's refused cases as not applicable, but a
    reader of a concept page sees only the strategy's roles and verdict counts: nothing on the page
    says the strategy is restricted or names what it cannot answer. §21.4's page is the index's unit
    of reading, so the limit belongs there, while what the limit means stays prose in the concept's
    `.md`. P1.3's temporary ban becomes a guard on the slices alone, since the seven restricted
    strategies are not slice strategies and are not added to the slices by this item.
  - Change:
    - The learning model reads the domain beside the roles it already reads (P1.1's `Concept` and
      P1.3's roles): the strategy set reads a strategy's domain type through W1's
      `LeetCodeDomainAttribute`, and a restricted strategy's entry on a concept page names its
      domain type and the cases the catalog reports not applicable for it. The prose that explains
      the limit stays in the concept's `.md`.
    - The page text is proved over a fixture strategy entry carrying a domain, as P1.5-W1's page
      writer is proved over a fixture concept, and the domain reading over a real restricted
      strategy. No new curation is added: the pages list the two slices' problems, none of which is
      restricted, so a real restricted entry appears only when a later authoring item curates those
      problems.
    - `CuratedRelationshipsTests.NoSliceStrategy_CarriesTheRestrictedRole` keeps its slice-scoped
      guard and loses the message's reference to P1.8: a future slice strategy carrying `Restricted`
      is still caught.
  - Territory: `DSAExperimentation.Learning/**` (the model's domain entry, the page text and the
    renderer) and `DSAExperimentation.Learning.Tests/**`; §21.4's list of what a problem's page
    entry shows; §21.3 if a detail changes; this item.
  - Done when:
    - the model reads a real restricted strategy's domain through W1's attribute, by a test;
    - a fixture restricted strategy's page entry names its domain type and its not-applicable case
      count, and a non-restricted entry names no domain;
    - the freshness test passes;
    - the slice guard still passes and its message no longer names P1.8;
    - the commit names the page text it changed and the real strategy whose domain the model reads;
    - gate PASS; lint clean.
  - Must not:
    - hand-edit a generated page;
    - write the domain's explanation as a C# string beyond the type's name and the counts;
    - present a restricted strategy as a full solution;
    - curate beyond the slices or add a slice problem to a concept's page.
  - Proof: removing the domain entry from the page model (or the renderer's domain text) must fail
    the fixture test that names a restricted strategy's domain; restore it byte for byte and the
    fixture test and the freshness test return green.
  - Outcome: the learning model reads a restricted strategy's domain beside the roles it reads.
    `StrategySet.DomainOf` returns the type a strategy's `LeetCodeDomainAttribute` names (null when
    it declares none), and `StrategyApplication` carries it as its index identity;
    `ConceptApplications` fills it from the code, so a curated page states it without new curation.
    `ConceptPageRenderer` appends `— domain <type> (N not applicable)` to a restricted strategy's
    entry only, the count read from the same verdict counts the line already states, so a
    non-restricted entry names no domain; the prose explaining the limit stays the concept's
    Markdown. Proved over the fixture page's `RestrictedFixtureStrategy` (domain
    `Example.RestrictedDomain`, 4 not applicable) and a real restricted strategy, Rectangle Overlap's
    `IsOverlappingByUnitGridIntersectionScan`, whose domain `RectangleOverlapDomain` the model reads
    by test. None of the seven restricted strategies is curated, so every generated page stays
    byte-identical and the freshness test passes. `NoSliceStrategy_CarriesTheRestrictedRole` keeps its
    slice scope and now reports "no slice strategy may be restricted", without naming P1.8.
    Learning.Tests 203 pass (198 before; +5). Proof: removing the renderer's domain block and its helper
    failed `ARestrictedStrategy_NamesItsDomainTypeAndNotApplicableCount` on `Example.RestrictedDomain`;
    restoring both byte for byte returned the fixture and freshness tests to green. Gate PASS (eight
    test projects, 30,325 tests). Lint: 0 new findings on a changed line across the C# phases over the
    two changed folders; the `duplicate-constant` `LineFeed` finding and `check-test-coverage`'s
    single-folder findings sit on unchanged lines or are the not-applicable check the 2026-12-03
    decision records.

- **P1.7 Vertical-slice verification — DONE (2026-12-03).**
  - Why: phase 1's two slices are its proof, and pages that each look right can still disagree
    with one another: a strategy's derived use, its curated reduction, the variation it takes, the
    concept page that lists it, the specialization record that names its implementation and the
    blind list that hides it are six statements about one fact, and P1.2 to P1.6 each proves only
    its own. This item walks both slices end to end in both directions over the committed model
    and pages, so a break anywhere in that chain fails one test. Nothing else in the phase checks
    that the slices compose.
  - Change: no new mechanism; one walk test in `DSAExperimentation.Learning.Tests`, reading the
    model `index`, `pages` and `study` build and the pages they write.
    - Monotone boundary search: from LC 875 Koko Eating Bananas' computed-feasibility strategy -
      its derived `uses` row naming `MonotonePredicateSearch` and its curated `reduces to` naming
      `MonotoneBoundarySearch` with the `ComputedFeasibility` variation - to the concept, and back
      from the concept to every slice problem (LC 35, 34, 69, 278, 875, 1011 and 410), each under
      the variation it takes.
    - The folds: from LC 104 Maximum Depth of Binary Tree's composed strategy, whose reach runs
      through `TreeMetrics.Height` into `TreeFold`, to the tree-fold concept and its specialization
      records - the DAG-fold-to-tree-fold and graph-fold-to-DAG-fold records - and to their
      evidence, `FoldTierBenchmarks` (and `SkewedFoldTierBenchmarks` where a record names it); and
      back from the fold concepts to LC 104, 110, 111, 124 and 543 under their variations.
    - Every blind list and its key: the list's problems are exactly the key's, in the same order,
      and the list carries only title and URL.
  - Territory: `DSAExperimentation.Learning.Tests/**`, this item.
  - Done when:
    - the walk test passes over the real concepts, relationships, records and pages;
    - the commit lists what the two slices could not express, as input to phases 3 and 5 and the
      reconciliation - at least every fact the index has no kind, end or evidence class for, and
      every page entry a slice needed but the model could not state;
    - this ledger's phase 1 line records its items done; the phase-1 audit remains the loop's
      separate pass, which reviews the phase before it closes, and this item does not stand in
      for it;
    - gate PASS; lint clean.
  - Must not:
    - curate beyond the slices to make the walk richer;
    - read a fact twice where the learning project's model already holds it, or parse a page the
      generator writes for a fact the model states.
  - Proof: removing one slice problem's `reduces to` (LC 875's, from the curated relationships)
    must fail the walk test, and restoring it must return the test to green.
  - Outcome: one walk test, `VerticalSliceWalkTests.TheTwoSlices_WalkFromTheCodeToThePagesAndBack`,
    walks the derived index (`GeneratedIndex.Rows`), the built concept-page models
    (`ConceptPageBuilder`), the curated reductions, the specialization records and the committed
    blind pages. Per the loop's P1.7 decision it reads the model for each fact and parses only the
    committed blind pages, for list-to-key agreement. LC 875's `MinEatingSpeedByPredicateSearch`
    has its derived `uses` row naming `MonotonePredicateSearch` and its curated reduction to
    `MonotoneBoundarySearch` under `ComputedFeasibility`; the page's model holds the seven slice
    problems exactly under the four variations. LC 104's `MaxDepthByTreeMetrics` reaches
    `TreeMetrics` and `TreeFold` by its IL and reduces to `TreeFold` under `HeightMeasure`; the
    graph-to-DAG and DAG-to-tree records appear on the tree fold's page model with
    `FoldTierBenchmarks` and `SkewedFoldTierBenchmarks`, and the five fold problems appear under
    their variations on the tiers they reduce to. The walk covers all twelve slice problems.
    Proof: removing LC 875's curated reduction failed the walk test; restored byte for byte, it and
    the full suite pass (Learning.Tests 204, one more than 203 before the walk). Lint clean on
    changed lines.
  - What the slices could not express (input to phases 3 and 5 and the reconciliation):
    - no library-member end: derived rows name `TreeMetrics` and `TreeFold`, not
      `TreeMetrics.Height`, which the walk text uses; a strategy's reach into a library member
      has no kind, end or evidence class of its own;
    - no benchmark-class end: a specialization record's evidence is a type
      (`FoldTierBenchmarks`), while the index's benchmark ends are arms (class.method); the
      record's evidence is reachable only through its arms' `benchmarked against` rows;
    - no family end or membership kind: a blind key states Family / Concept / Variation, and a
      family is carried by the concept's `Families`, not by a relationship the index holds;
    - no study-order kind: `FamilyDefinition.StudyOrder` is authored sequencing, and the index
      has no prerequisite or ordering relationship to state it;
    - page entries the index cannot state: a problem's constraints and a strategy's verdict
      counts are catalog and harness facts the model composes, not relationship rows, and the
      page's title and URL come from the catalog;
    - observation, not a gap: the dependency-evaluation family's blind list is empty because its
      two concepts (graph and DAG fold) serve no strategy directly; the problems sit at the tree
      tiers, under recursive decomposition.
  - Outcome: `SliceWalkTests.TheTwoSlices_AgreeEndToEnd` walks both slices over the model
    `GeneratedIndex.Rows()`, `ConceptPageBuilder` and the study pages build. The monotone slice: the
    computed-feasibility strategies whose derived reach names `MonotonePredicateSearch` reduce to
    `MonotoneBoundarySearch` through that variation, LC 875's is listed on the concept's page under
    it, and the page's seven problems (LC 35, 34, 69, 278, 875, 1011 and 410) each take the variation
    the slice states. The folds slice: LC 104's height strategies reach `TreeMetrics` and `TreeFold`,
    reduce to `TreeFold` through `HeightMeasure`, and name the `DAG fold to Tree fold` record, whose
    evidence is `SkewedFoldTierBenchmarks` and whose implementation `TreeFold` the index reaches; the
    refinement chain tree-DAG-graph carries the `Graph fold to DAG fold` record with
    `FoldTierBenchmarks`'s benchmarked-against rows in the index; and the fold pages run back to
    LC 104, 110, 111, 124 and 543 under their variations. Every blind list's entries are its key's in
    the same order and carry only the title and URL; the boundary-maintenance list holds the seven
    monotone problems and the recursive-decomposition list the five fold problems. Learning.Tests
    204 pass (203 before; +1). Proof: removing LC 875's two `reduces to` entries from
    `BoundaryMaintenanceRelationships` failed the walk at `SliceWalkTests.cs:76` (`Sequence contains
    no matching element`); restoring the file byte for byte (the worktree file's sha1 equals the HEAD
    blob's content) and rebuilding returned the walk to green. Lint: all C# checks over
    `DSAExperimentation.Learning.Tests` report 0 live findings; the `boolean-predicate` finding on the
    first draft's `Reaches` was fixed by naming it `HasReachTo`. The lander gates the landing in full.
  - What the two slices could not express, as input to phases 3 and 5 and the reconciliation:
    - the index has no producer for a curated fact: `reduces to` and `refines` have a kind and no row,
      because `GeneratedIndex.Rows` unions declarations, benchmark baselines, measurements, reach and
      verification only, and no evidence or source spelling names an authored curation;
    - an `IndexRow`'s ends are identity strings with no end kind, so a type, a question (a solution
      type's full name) and a strategy (a type and method) are told apart only out of band;
    - no member-level end exists, so `TreeMetrics.Height` is reachable only as the type `TreeMetrics`
      beside the reduction, never as the member the strategy calls;
    - a `Variation` is not a relationship end, so "reduces through variation X" lives only in the
      curated `Relationship` and cannot be an index row;
    - a `SpecializationRecord` is not a relationship: its evidence is a benchmark class, not an index
      row or a comparison, so the page joins it to the arm rows by class name and the record names no
      arms;
    - no model fact maps a problem's catalog slug to its solution type (the harness's internal
      `CatalogColumns` does), so the walk names problems by slug and resolves a strategy over
      `SliceProblems` and `StrategySet`;
    - the blind list's hiding is a rendering rule with no model field: one `BlindEntry` list feeds both
      pages and only the key writes the applications, so the walk reads the written pages;
    - no relationship kind states a family's study concepts or their order; that fact lives in
      `FamilyDefinition.StudyOrder`, apart from the index.

### L12 phase 1 audit (2026-12-03)

Run by the loop's audit pass, reading the landed tip `58c4d792`: the worktree applied P1.7's two
commits' ledger diff (verified: `git diff 58c4d792 -- IMPROVEMENT-WORKLIST.md` is empty) and the walk
test byte for byte (12,547 bytes, the blob's size), because the driver resets a worktree only at pass
start. Each item is checked against its "Done when" lines in the code, tests and records at that tip.
The audit reran, in Debug: `DSAExperimentation.Learning.Tests` (204 pass, the walk included, 14 s),
the six domain test classes in `Solutions.Tests` (12 pass), the `index` command (the regenerated
`relationships.tsv` is byte-identical to the committed file: 3,132,113 bytes, no line differs), and
P1.7's mutation proof (below). It did not rerun
the full gate, `Solutions.Tests` in full or the harness suite: the driver gates every landing in full,
and the items' commits record their own runs.

- P1.1 — HELD. Both projects are in `DSA.slnx`; the solutions' and benchmarks' project files each
  grant the learning project their internals, and `SectionCitationTests` names both; `Model/` holds
  the concept, family, variation, relationship, end, kind, evidence and document types;
  `ConceptDocumentsTests` reports a concept with no `.md`, the probe concepts construct every kind
  and evidence class, and a variation belongs to one concept.
- P1.2 — HELD. The index is 12,643 rows beside five comment lines: uses/Derived 7,508,
  benchmarked-against/Declared 2,285, implements/Verified 2,229, requires/Declared 311,
  implements/Declared 302, benchmarked-against/Measured 8 — the item's counts — and a fresh `index`
  reproduces the file byte for byte. The two spot checks (Koko's predicate search uses
  `MonotonePredicateSearch`; LC 104's tree-metrics strategy uses `TreeFold`), one `uses` row per
  enrolled strategy and the ends' resolution pass, and the freshness test compares the committed
  file. The three Benchmarks-project files the item touched (`LibraryReach`, `LibraryTiers`,
  `LibraryCategoryDiscoverer`) are discovery helpers, not timed arms, so no measurement is owed.
- P1.3 — HELD. 26 curated relationships (14 in `BoundaryMaintenance.cs`, 9 in
  `RecursiveDecomposition.cs`, 3 refinements), every end a `typeof`/`nameof`; the 23 strategies of the
  twelve slice problems carry 6 `Reference`, 7 `Interview` and 10 `Composed` roles and no
  `Restricted`; the slice-scoped guard passes.
- P1.4-W1 — HELD. `SpecializationRecord` carries its two concept ends, its implementations and its
  evidence, refusing a non-concept end, an implementation outside the two kinds and evidence that is
  not a class; `ConceptSet.SpecializationRecordsOf` discovers records with no hand list; the pairing
  check reports a deleted and an orphan heading, over the probe and over the real concepts.
- P1.4-W2 — HELD. The four records pair with their headings in `DagFold.md`, `TreeFold.md`,
  `AnswerSearch.md` and `LowerBoundSearch.md`; each `to` document carries the eight subsections; the
  four evidence classes exist (`FoldTierBenchmarks`, `SkewedFoldTierBenchmarks`,
  `SearchInsertPositionBenchmarks`, `KokoEatingBananasBenchmarks`); no tree-to-binary record is
  written, for the reason the item records.
- P1.5-W1 — HELD. `pages` writes the seven concepts' pages and `Generated/README.md`; the twelve
  authored titles and their marker are declared once; the fixture proves the authored order, the
  "not written yet" rule, a relationship of each evidence class with Proposed named Proposed, a
  record with its heading, an experiment with and without a measured row, and an application's
  roles and verdict counts; the freshness test passes.
- P1.5-W2 — HELD except one claim, corrected in this commit. The five slice concepts, derived from
  the curated relationships and closed under the refinements, carry all twelve sections non-empty.
  The audit's mathematical review confirmed the definitions, the theorems named (monotonicity and
  transitivity for the boundary; well-foundedness, structural induction and the monoid laws for the
  folds), the recurrences, the marker arguments (the balanced `-1`, the max-path-sum seed below the
  constraint floor) and the code claims checked by reading it (`FirstTrue` answering `high + 1`,
  `LastTrue` stepping back from the first failing candidate, the range validation and its
  `ArgumentOutOfRangeException`, `UpperBound`'s test, `Reduce.Tree` with `StopsEarly` for Minimum
  Depth, `TreeMetrics`' four metrics, `ZipFoldAlgebra`, `BinaryTreeChildren`'s compaction,
  `MemoizedFold.Aborted => false`, `IntegerSquareRoot`'s 46,341 cap). One claim was false: the
  boundary concept's Complexity section gave both sorted-sequence problems `n <= 10^4`, but the
  catalog's LC 34 bound is `0 <= nums.length <= 10^5` - the same page's problems section states it
  correctly. The `.md` now names each problem's own bound, and `pages` regenerated the one page.
- P1.6 — HELD. `study` writes the three families' paths, every blind list with its key, and
  `progress.md`; each family definition names exactly its concepts once; the blind-entry, key-order,
  definition and progress tests pass; `log.tsv` is header-only; `progress.md` is the empty-log
  summary and is not freshness-tested, as the item states.
- P1.8-W1 — HELD. Seven strategies carry one `[LeetCodeDomain]` and `StrategyRole.Restricted` -
  Chalkboard XOR Game's two, Square-Free Subsets', Find Polygon's, Longest Binary Subsequence's,
  Count K-Reducible's and Rectangle Overlap's - and Closest Subsequence Sum's mask brute force carries
  neither; the seven domain test classes pass (12 tests); no reach changed.
- P1.8-W2 — HELD. `CatalogStrategy` reads the domain beside the reach and eligibility is promise,
  then domain, then reach; `CatalogColumns` leaves a domain-refused case out of the strategy's own
  run and of any comparison holding that strategy; `CatalogVerdictKind.NotApplicable` exists and the
  differential holds no strategy to it; `RectangleOverlapReach.cs` and its test are gone; the item's
  commit records the 58 not-applicable rows and the 91-case own run.
- P1.8-W3 — HELD. `StrategySet.DomainOf` reads the attribute by test, `ConceptPageRenderer` appends
  the domain type and not-applicable count to a restricted entry only, the fixture proves the text,
  the real Rectangle Overlap scan's domain is read, and the slice guard's message names no P1.8.
- P1.7 — HELD. The walk test passes here (204 in the suite). Its proof was rerun: removing LC 875's
  `MinEatingSpeedByPredicateSearch` `reduces to` failed `VerticalSliceWalkTests` at the walk's
  single-reduction `Single`, and restoring the five lines byte for byte returned the test and the
  suite to green. The walk reads the model and parses only the committed blind pages, covers all
  twelve slice problems, and the gaps the slices could not express are recorded for phases 3 and 5.

What the audit found and fixed, in this commit:

- `MonotoneBoundarySearch.md`'s Complexity claim (LC 34's bound), as above, and its regenerated page.
- `README.md`'s layout table lacked the two Learning rows that P1.1's and P1.2's loop decisions
  deferred to this audit; it also lacked `DSAExperimentation.LeetCode` and
  `DSAExperimentation.LeetCode.Tests`, both in `DSA.slnx` and both named in §13. All four rows are
  added.

Reconciled with phase 2's specification: none of the findings changes a phase-2 item. The two slice
gaps that name the index's missing ends (a library member, a benchmark class) and the missing family
and study-order kinds belong to phases 3 and 5, whose items do not exist yet; P2.1's rename and
P2.2 to P2.7's additive contracts are unaffected. Phase 1 closes with this record, and phase 2 opens
(§21.6). A second audit pass at the same tip recorded its own per-item check and four further prose
corrections in the section below; both passes agree on every item's verdict.

### L12 phase 1 audit, second pass (2026-12-03)

Run by the loop's second audit pass at `58c4d792` (`b220a06f`), beside the pass whose record is the
section above (`79861920`): that pass corrected `MonotoneBoundarySearch.md`'s LC 34 bound and added the
four `README.md` layout rows, and this one re-audited every item at the same tip with its own proofs
(P1.1's instead of P1.7's) and found four prose claims of P1.5-W2 that the code does not support, so
the two sections together are phase 1's audit. No phase-1 measurement is pending: no item changed
timed code (each says so in its outcome), and the "Measurement pending" list holds only phase 2's
classes. Each item is checked against its "Done when" lines in the code, tests and records at
HEAD. The audit reran, in Debug: `DSAExperimentation.Learning.Tests`
(204 of 204, 16 s), `DSAExperimentation.LeetCode.Harness.Tests` (180 of 180, 7 s), and the six
strategy-domain agreement test classes in `DSAExperimentation.LeetCode.Solutions.Tests`
(`--filter FullyQualifiedName~DomainTests`, 12 pass). It reran P1.1's proof: deleting
`DSAExperimentation.Learning.Tests/Concepts/ProbeConcept.md` failed
`EveryConceptUnderTest_HasAuthoredMarkdownBesideIt` and three document tests beside it, and writing
the file back byte-identically (394 bytes, CRLF, `git diff` empty) returned all 11
`ConceptDocumentsTests` to green. It did not rerun the full gate: the driver gates every landing in
full, so `58c4d792` is the tip of landings that each passed it. Lint was not rerun: the pass's own
changes are Markdown and the ledger, and every item's commit records its sweep.

- P1.1 (`f8c744fb`) - HELD. `RelationshipTests` constructs every one of the twelve kinds and five
  evidence classes over the probe and refuses a Proposed `Uses`/`Implements`;
  `EveryVariation_BelongsToTheConceptThatDeclaresIt` holds each variation to the concept that
  declares it, and `EveryVariation_TitleIsDeclaredOnceOnItsConcept` to one declaration; the document
  test and its proof are above.
- P1.2 (`e3ee0623`) - HELD. `Generated/relationships.tsv` holds 12,643 rows under five header lines,
  summing exactly to the recorded counts: uses/derived 7,508, implements/verified 2,229,
  benchmarked-against/declared 2,285, requires/declared 311, implements/declared 302,
  benchmarked-against/measured 8. `EveryEnrolledStrategy_AppearsWithWhatItReaches`, both spot checks
  (Koko's `MinEatingSpeedByPredicateSearch` to `MonotonePredicateSearch`; LC 104's
  `MaxDepthByTreeMetrics` to `TreeFold`), `EveryRow_NamesItsEndsByIdentityThatResolves` and the
  freshness comparison `GeneratedIndex_MatchesTheCode` pass.
- P1.3 (`94a18c53`) - HELD. The two family files hold the 26 curated relationships (14 boundary
  maintenance, 12 recursive decomposition, the refinements among them);
  `EverySliceStrategy_HasAReductionAndAtLeastOneRole`,
  `EveryReductionWithAVariation_TakesOneOfTheConceptsOwnVariations`,
  `EveryCuratedStrategy_BelongsToASliceProblem` and the graph-DAG-tree-binary refinement chain pass.
  The 30 `StrategyRole` uses over 18 solution files are P1.3's 23 slice roles plus P1.8-W1's seven
  `Restricted`, and the slice guard still finds none of the seven on a slice strategy.
- P1.4-W1 (`0a340017`) - HELD: `SpecializationRecord`'s construction and refusals, `ConceptSet`'s
  reflection discovery, the one heading format, and the pairing check in both directions are each
  covered, with the deleted-heading and orphan-heading tests as the proof.
- P1.4-W2 (`8eb19026`) - HELD: `GraphFold.ToDagFold` and `DagFold.ToTreeFold` carry the recorded
  implementations and the `FoldTierBenchmarks`/`SkewedFoldTierBenchmarks` evidence;
  `SpecializationFindings_TheLearningProjectsRecordsPairWithTheirDocuments` and
  `EveryLearningSpecializationRecord_CarriesTheEightAspectsAsSubsections` pass; the absence of a
  tree-to-binary record is stated with its reason (no dedicated implementation exists).
- P1.5-W1 (`5bb20fbf`) - HELD. `pages` writes the seven concept pages and the README; the freshness
  test passes; the page fixture proves the twelve-section order with "not written yet", a
  relationship of each evidence class with Proposed named Proposed, a record under its heading, and
  an experiment with and without a measured row. Every real application necessarily names a
  strategy, because `ConceptApplications` builds each entry from a curated strategy reduction, and
  `ConceptApplicationsTests` holds the real monotone concept's strategies to roles and six verdict
  counts.
- P1.5-W2 (`b6aec552`) - HELD with four prose corrections (below).
  `SliceConceptSectionsTests` holds the five concepts to all twelve non-empty sections, and the
  claims check against the code where cheaply checked (IntegerSquareRoot's cap of 46,341 matches the
  Sqrt(x) candidate statement, and the LC constraint figures match the catalog).
- P1.6 (`f0336635`, `bf5a2e25`, re-verified `3f654e75`) - HELD. `study` writes the path, blind, key
  and progress pages; the freshness test exempts only `progress.md`; `FamilyDefinitionRulesTests`
  holds every family with concepts to one definition naming exactly its concepts once;
  `BlindListTests` holds each entry to exactly `- [title](url)`, each list to its key entry for
  entry, and the fixed-seed order; the progress tests cover medians and shares over the non-empty
  values, an unrecognized model reported with its line, and no measure from a column the log lacks.
- P1.7 (`ae5011c8`, count `58c4d792`) - HELD. `VerticalSliceWalkTests` walks LC 875's derived uses
  row and curated reduction and LC 104's reach into `TreeFold` through the page models to the
  committed blind pages, covering all twelve slice problems; the "what the slices could not express"
  list (no library-member end, no benchmark-class end, no family end, no study-order kind, catalog
  and harness facts outside rows, the empty dependency-evaluation blind list) is in its outcome.
- P1.8-W1 (`a7638067`) - HELD. Seven `[LeetCodeDomain]` on six solution files (Chalkboard twice),
  the same seven `StrategyRole.Restricted`, each domain reading the solution's one bound
  (`LargestMaskableElementCount`, `LargestRepresentableBinaryLength`, `CellCount`, ...) with its
  refusal throwing the domain's `Reason`; the 12 domain tests cover both sides of each bound; the
  attribute's `AllowMultiple = false` is pinned by reflection in `CatalogStrategyTests`; Closest
  Subsequence Sum's mask brute force carries neither, as recorded.
- P1.8-W2 (`0b48baa1`) - HELD. `CatalogStrategy` reads the domain beside the reach and orders
  eligibility promise, then domain, then reach; `NotApplicable` is a verdict of its own naming the
  domain and is never judged, executed or compared; `RectangleOverlapReach` and its test are gone
  while the scan's own run and comparison stay 91 of 99 cases; the harness's 14 `CatalogColumnsTests`
  include the comparison-set equality over every enrolled solution, and `CatalogVerificationTests`
  covers the six verdict cases the item names; 180 harness tests pass.
- P1.8-W3 (`620dc3e7`) - HELD. `StrategySet.DomainOf` reads the real
  `IsOverlappingByUnitGridIntersectionScan`'s `RectangleOverlapDomain` by test; the renderer names a
  restricted strategy's domain type and not-applicable count and no domain for an unrestricted one;
  the freshness test passes; the slice guard passes without naming P1.8.

What the audit found and fixed, in this commit:

- P1.5-W2's prose made four claims the code does not support, all now corrected:
  - `GraphFold.md` said the graph fold's result stack is "bounded by V"; a shared child's result is
    pushed once for each open parent that folds it, so the stack is bounded by the E child links and
    the auxiliary memory is O(V + E), not O(V). It also said a monoid lets the children be "grouped in
    any order"; associativity permits regrouping, while reordering needs commutativity, which the
    library does not require - the sentence now says the grouping does not matter.
  - `DagFold.md` said the fold's memory beyond the memo is the call stack; the fold's result stack is
    there too, and the complexity section's O(V) is corrected to O(V + E) for the same reason. Its
    "topological order, in which every node comes after all of its descendants" named the reverse of
    the usual convention; it is now a bottom-up (reverse topological) order, and the child relation is
    described as acyclic with a strict partial order as its transitive closure.
  - `TreeFold.md` said the fold's auxiliary state is O(h); that holds for a bounded-arity tree (the
    binary tier) but an arbitrary n-ary tree's result stack is bounded by the open path's child counts,
    at most n. Both the complexity section and the DAG-to-tree record's "complexity changed"
    subsection now say so.
  - The three pages under `Generated/Concepts/` are regenerated by `pages`, not edited by hand.

Observations, not gaps:

- `progress.md` labels a family that has a definition by its title and one without by its
  `ConceptFamily` name (eight families have no concepts yet). P1.6 requires a definition only for
  every family at least one concept declares, and no done-when states a title for the others, so the
  label is left as it is and noted here for phase 7, which designs the families; no item is opened,
  and the decision is recorded in "L12 loop decisions".
- One `DSAExperimentation.Learning.Tests` run aborted after 189 passes with a stack overflow in
  `NumberOfWaysToPaintN3Grid`'s memoized replay, reached through the catalog verification the index
  and page tests run; the immediate rerun passed 204 of 204 (16 s), as did the first run at the
  start of this pass. It is pre-existing and outside the phase's items (P0.3's harness judging an
  enrolled strategy at a problem's maximum constraint on the test host's stack), so no phase-1 item
  is opened; the observation and its disposition are recorded in "L12 loop decisions" for phase 3,
  whose contract suites exercise the catalog at its constraints.

Phase 1 closes; phase 2 opens (§21.6), its items already specified.

### L12 phase 2: work items (written 2026-12-03; authorized once phase 1's audit is recorded)

Twenty-seven passes, in this order, redesign the graph contracts additively (§21.6 phase 2
and the Graphs row of "L12 recorded objectives"): value vertices and context-bearing topologies,
separate capabilities, explicit invariant assurance, the array-and-index witnesses and consumers
moved one at a time, beside the contracts of today. P2.1 to P2.9 are specified here in phase 0's
format (P2.5 to P2.7 on 2026-12-03, P2.8 on 2026-12-04 by the owner, P2.9 the same day by the loop
fixing forward the D16-D34 block's phase-2 classes); P2.2 is split into W1 and W2
on 2026-12-03 (the contract and the engines, then the value-vertex witness and its evidence), P2.4
into W1 to W3 on 2026-12-04
(the capability contracts and their witnesses, then the weighted algorithms, then the connectivity
algorithms), P2.5 into W1 and W2 on 2026-12-04 (the contract suites and the existing witnesses'
assurance, then the construction-guaranteed solution witnesses), its array validation split out
as P2.5-W3 on 2026-12-04 (the root-array validation, gating nothing; it waited on the owner until
the same day's ruling and landed as `7eb6e2e1`), P2.6 into W1 and W2
on 2026-12-04 (the children view and the five array-and-index witnesses with their evidence, then
the heap derived on the general walk) and its W1 into W1a and W1b on 2026-12-04 (the five
witnesses, then the heap array's slot view in the shape D35 settles), P2.7's arms into W1a to W1c
on 2026-12-04 (the library-level consumers, then the predecessor consumers, then the node-per-cell
solutions), its W1c into W1d to W1f on 2026-12-04 (the unit-weight grid solutions, the
cost-bearing ones, then the candidates that stay on the reference node with their reasons) and its
W1a into W1g to W1i on 2026-12-04 (the grid search, then Hamming, then the state graphs), its
measurement P2.7-M into four parts and then, on 2026-12-04, into sub-passes that each fit one pass,
and its selection into W2a to W2d on 2026-12-04 (one per P2.7-M part); P2.7's move is decided by
measurement, so its arms are built in those seven arm passes, P2.7-M's sub-passes measure the
pending classes between the arm passes and the selections, and each W2 part selects after its own
measurement part. They start only after phase 1's audit is recorded and its findings reconciled
with them;
phase 1 finishing does not start phase 2.

An item that changes timed code adds its benchmark classes to "Measurement pending (phase 2)" at the
end of this section; P2.7-M measures them in its sub-passes, each with its own passes and A/A,
before the audit (§21.5, §21.6): a class the phase retargeted is read against the commit
before the phase, where its old body is, and a class whose arm the phase added is read at HEAD,
where the arm's ratio to the arm it retargets — its control — is the change, the class's baseline
only normalizing the report. P2.7's W2 parts follow their measurement parts
and together precede the audit, so the arm each ships is the arm its part measured. P2.9 repairs the
identity of the hash-backed workloads the measurement times: it rides no measurement part, runs after
the arm passes and before P2.7-W2c's Hamming selection and the audit, and the classes whose prepared
state it made process-independent are measured after it, so a row taken before it does not judge the
fixed workload.

- **P2.1 Take `Engines` out of the graph tree path — DONE (2026-12-03).**
  - Why: `DataStructures/Graph/Engines/Dags/Trees/` holds the tree structures and their topology
    witnesses, not engines. §17.2 puts operations in `Algorithms/` — the traversal, reduce and fold
    engines are `Algorithms/Walking`, `Traversal`, `Reducing` and `Folding` — and §13.7 says a
    structure sits beside the contract it witnesses. The word names a tier the folder is not in and
    reads as if the engines lived under `Graph/`, which is the one thing §13.1 and §13.2 keep apart.
    The review of 2026-12-02 accepted the rename (recorded in the Graphs row). It is mechanical and
    changes no behavior, so it runs first and every later phase-2 file lands at its final path.
  - Change:
    - Move `DSAExperimentation/DataStructures/Graph/Engines/Dags/` to
      `DSAExperimentation/DataStructures/Graph/Dags/`: `IDagTopology.cs` at `Graph/Dags/`, the trees
      at `Graph/Dags/Trees/`, the one trie at `Graph/Dags/Trees/Tries/`. The namespace
      `DSAExperimentation.DataStructures.Graph.Engines.Dags` becomes `…Graph.Dags`, and
      `…Graph.Engines.Dags.Trees` becomes `…Graph.Dags.Trees`, with every `using`. The now-empty
      `Graph/Engines/` goes. The test project's mirror moves the same way
      (`DSAExperimentation.Tests/DataStructures/Graph/Engines/Dags/` to `…/Graph/Dags/`).
    - The generator names the tree types by their full names in
      `DSAExperimentation.Benchmarks.Generators/LeetCodeShape.cs` and `NotationTypes.cs`; those
      strings move, and the generated benchmark classes are regenerated by the build, never
      hand-edited.
    - `suppressions.json`'s 29 entries under the old folder move with the files (18 library files
      under `Graph/Engines/Dags/Trees/` plus the one test fixture). A waiver whose path no longer exists
      stops waiving, so the finding it hides would be reported as new.
    - `ARCHITECTURE.md`'s live references move: the two contract links in §3.2, §13.3's rows for
      `Graph/Engines/Dags/`, `Graph/Engines/Dags/Trees/` and `Graph/Engines/Dags/Trees/Tries/` (and
      the suffix-array row that names the trie's path), and §13.7's paths, including the one-trie
      path. `ARCHITECTURE-HISTORY.md` keeps its text: it records what a path was, not where a file
      is now. `.claude/workflows/leetcode-coverage.js` names the old path in one prompt; it is the
      owner's tooling and is left untouched.
  - Territory: the 115 files under the two old paths (64 library, 51 test), by path and namespace;
    every `using` naming the two old namespaces across all projects (477 C# files name it today);
    `DSAExperimentation.Benchmarks.Generators/LeetCodeShape.cs` and `NotationTypes.cs`; the
    regenerated benchmark classes; `suppressions.json`; `ARCHITECTURE.md`; this item. Nothing under
    `Algorithms/` and nothing under `.claude/` is touched.
  - Done when:
    - no file lies under either old path, and no C# file names either old namespace: a search for
      `Engines.Dags` finds only `ARCHITECTURE-HISTORY.md` and the workflow prompt left as it is;
    - the moved file count is the 115 the two old paths held, and every `suppressions.json` entry
      under the new path names a file that exists;
    - a clean build regenerates the benchmark classes with a diff that is exactly the moved
      namespace and type names, and a second build leaves `git status` empty;
    - the library test project and the benchmark tests pass, and the catalog's generated classes
      are the same set of 1,105;
    - gate PASS; lint clean.
  - Must not:
    - change behavior, a type name, a member or a public signature, or move any file outside the two
      old paths; rename the new namespace to anything other than `Graph.Dags`;
    - rewrite `ARCHITECTURE-HISTORY.md`, hand-edit a generated benchmark class, or edit `.claude/`;
    - drop a suppression, re-anchor one to a different file, or add a waiver for a finding the move
      did not create: the 29 entries keep their finding and change only their path.
  - Proof: after a build from clean, a second build leaves `git status` empty (the generator is
    deterministic and its output is committed); the moved count is 115 and the old namespace's C#
    matches are zero; `suppressions.json` is read entry by entry and every path resolves.

- **P2.2 Value vertices and the successor capability — DONE (2026-12-04; split 2026-12-03 into
  P2.2-W1 and P2.2-W2, landed as `a402eebf` and `3a0ba653`; runs after P2.1).** The item holds two
  passes of the size this phase has
  used: the successor contract with the engines moved onto it, the new public overloads and the
  adapter-frame evidence (W1), and the first value-vertex witness with the value-identity evidence
  the new path owes (W2). W1 runs after P2.1, W2 after W1, and P2.3 after W2. Its why is unchanged:
  each of the four topology contracts constrains `TNode : class`, so a vertex's identity is an
  object's address and a topology is a type with no instance. Three costs are visible in the code
  today:
  - a grid allocates one heap object per cell, because nothing else can be a vertex: `Grid.NodeAt`
    caches a `GridNode?[]` sized `Rows * Cols`, `WeightedGrid.BuildNodes` allocates one
    `WeightedGridNode` per open cell, 108 references to those two node types stand in 28 solution
    files, and `GridNode.cs` says in its own comment that it is a reference type only because the
    contracts require one;
  - adjacency that depends on context has no channel, so every node carries its context
    (`GridNode.Grid`, `JumpGridNode.JumpGrid`, `PositionNode.ReversalBoard`,
    `AlternatingGridNode.Penalty`), and a rule that depends on runtime state is pushed into
    mutable node fields: the two solution `IDagTopology` witnesses
    (`RestrictedPathChildTopology`, `WaysChildTopology`) filter each node's edges by that node's
    mutable `Dist` at call time;
  - an index cannot be a vertex, so the array-and-index trees fail §13.9's first test, which
    §21.9 revised to pass once a topology carries its storage and the index is an identity
    distinct from it (§13.7).
  §21.6 keeps the redesign beside the current contracts; §21.9's first revision permits a contract
  before its second implementation when it names a capability an algorithm requires.

- **P2.2-W1 The successor contract and the engines on one body — DONE (2026-12-03; first of
  P2.2's two passes; runs after P2.1).**
  - Why: the engines are the layer every walk, fold, reduce and traversal sits on, and each takes
    `ITreeTopology<TNode, TChildren>`, `IDagTopology` or `IGraphTopology` with `TNode : class`, so a
    value vertex and a topology value carrying its adjacency's context reach none of them. The
    contract alone would change nothing: this pass states it and moves every engine onto it with
    one body per operation, while three adapters carry every existing witness and call site through
    the new path unchanged.
  - Change:
    - `ISuccessors<TVertex, TChildren>` in
      `DSAExperimentation/DataStructures/Graph/Contracts/Topologies/ISuccessors.cs`: one instance
      member, `TChildren Successors(TVertex vertex)`, with `where TVertex : notnull` and
      `where TChildren : struct, IChildren<TVertex>`. A topology becomes a value: a struct holding
      the context its adjacency needs (a board's cells, the array a vertex indexes, nothing for a
      stateless witness). An instance member on a struct type argument is a constrained direct
      call, and `IStateSpace<TState>` is the repository's existing instance contract over a struct
      witness.
    - `IDagSuccessors<TVertex, TChildren> : ISuccessors<…>` and
      `ITreeSuccessors<TVertex, TChildren> : IDagSuccessors<…>`, with no members: the two promises
      of `IDagTopology` and `ITreeTopology` restated for the instance shape, beside them.
    - Three empty adapter structs, `StaticGraphSuccessors<TTopology, TVertex, TChildren>`,
      `StaticDagSuccessors<…>` and `StaticTreeSuccessors<…>`, each implementing the matching new
      interface by calling the old static abstract member. Every current witness and contract stays
      and reaches the new path unchanged.
    - The engine layer moves onto the new contract with one body per operation, keeping every
      public signature and its `TNode : class` constraint: the engine internals take the topology
      value, constrained on the new interfaces, and the public methods pass
      `default(Static…Successors<…>)`. The files: `Algorithms/Walking/` (`DepthFirstWalk`,
      `BreadthFirstWalk`, `TopDownWalk`, `IVisitGuard`, `TrackedVisitGuard`, `UnguardedVisit`);
      `Algorithms/Folding/` (`FoldRecursion`, `IFoldEvaluationStrategy`, `IterativeFoldEvaluation`,
      `MemoizedFold`, `CycleCheckedFold`, `CheckedFold`, `IFoldMemo`), its `Dags/DagFold` and
      `Dags/Trees/TreeFold`; `Algorithms/Reducing/` (`Reduce`, `IReduceOrderStrategy`,
      `BreadthFirstReduceOrder`, `DepthFirstReduceOrder`); `Algorithms/Traversal/**`;
      `Algorithms/Metrics/TreeMetrics`; `Algorithms/Ancestry/LowestCommonAncestor`;
      `Algorithms/Paths/AllRootToLeafPaths`.
    - New public overloads on the core entry points take the topology value and a vertex, with no
      null root: `Reduce.Tree`, `Reduce.Graph`, `Reduce.GraphFromAll`, `TreeFold.Fold`,
      `DagFold.Fold`, `CheckedFold.TryFold`, `TreeMetrics`' four metrics,
      `LowestCommonAncestor.Find`, `AllRootToLeafPaths.Find` and the four traversals. Only the full
      form and the natural-order or default-algebra convenience are added for each entry point; a
      further permutation waits for the consumer that needs it.
  - Territory: `DataStructures/Graph/Contracts/Topologies/` for the three new contracts and their
    three adapter files; `Algorithms/Walking/`, `Algorithms/Folding/` (including `Dags/` and
    `Dags/Trees/`), `Algorithms/Reducing/`, `Algorithms/Traversal/`, `Algorithms/Metrics/
    TreeMetrics`, `Algorithms/Ancestry/LowestCommonAncestor` and
    `Algorithms/Paths/AllRootToLeafPaths`; `DSAExperimentation.Tests/DataStructures/Graph/
    Contracts/**` and `DSAExperimentation.Tests/Algorithms/**` for the new tests; §3.2's contract
    list and §13.7's paragraph on the engines' `TNode : class`, where the change makes them stale;
    this item.
  - Done when:
    - the new contracts and the three adapters exist, and every existing witness reaches the new
      path through the matching adapter unchanged;
    - every existing test project builds and its tests pass unchanged, since the retarget changes no
      behavior;
    - no operation has two bodies: each body calls the successor capability, and the old static
      constraints appear only on public signatures that build the adapter;
    - a representative existing call's tier-1 code shows no adapter frame — `LC 104`'s
      `MaxDepthByTreeMetrics` or the tree-fold StrategySwaps benchmark read with the Benchmarks
      runner's `inlining` verb and `DOTNET_JitDisasm` — with the before and after instruction count
      in the commit; the cost itself is the phase measurement pass's to judge;
    - gate PASS; lint clean.
  - Must not:
    - remove, rename or re-constrain an existing public type, contract, witness or engine overload,
      or change an existing call site: every solution and all 1,105 generated catalog classes
      compile unchanged;
    - duplicate an engine body, or give the new path its own copy of a walk, fold, reduce or
      traversal;
    - box a topology, a vertex or a children view, or branch on `typeof(TVertex)` or `IsValueType`;
    - move a shortest-path, connectivity, spanning-tree or sorting algorithm onto the new contract
      here: those need the universe and weighted capabilities of P2.3 and P2.4;
    - add the value-vertex witness or any benchmark class (that is P2.2-W2 and P2.7), claim a cost
      no benchmark measured, or change a solution, a benchmark, the catalog or the harness.
  - Proof: remove `ITreeSuccessors` from `StaticTreeSuccessors` and the tree-only entry points must
    stop compiling, showing the compile-time tier gate still selects the guard; and an existing arm
    run through the adapter must return what it returned before.

- **P2.2-W2 The value-vertex witness and its evidence — DONE (2026-12-04; second of P2.2's two
  passes; runs after P2.2-W1).**
  - Why: a contract is only a promise until a real witness keeps it. `GridNode.cs` says in its own
    comment that it is a reference type only because the contracts require one, so a grid cell is
    exactly the vertex the new path exists for, and the reference-node `GridTopology` beside it is
    the control the witness is held to, cell for cell. Identity must be observed rather than
    inferred: the probe's vertex counts its `IEquatable<TVertex>.Equals` calls, and the default
    comparer must not box a value vertex to reach them.
  - Change:
    - The first real witness: `GridCell`, a `readonly record struct(int Row, int Col)`, and
      `GridSuccessors`, a readonly struct holding a `Grid`, in `DataStructures/Graph/Grids/`, with a
      `CellChildren : IChildren<GridCell>` built the way `GridChildren` is (the open-step mask read
      once and returned as cells), beside the reference-node `GridTopology`. A test holds the two
      witnesses to the same cells in the same order on a fixture.
    - Identity is stated on the contract and proved by the probe: a vertex's identity is
      `EqualityComparer<TVertex>.Default` — reference identity for a class that does not override
      `Equals`, value identity for a struct; a value vertex implements `IEquatable<TVertex>`, as
      `GridCell` does, so the default comparer does not box.
    - The probe: a value-vertex topology walked through `Reduce.Graph` and `TreeFold.Fold` with no
      class node and no boxing, its vertex counting its `IEquatable<TVertex>.Equals` calls, so value
      identity is observed rather than inferred.
  - Territory: `DataStructures/Graph/Grids/**` for the new siblings;
    `DSAExperimentation.Tests/DataStructures/Graph/Grids/**` for the agreement and probe tests;
    §3.2's tiers diagram and §13.3's row for the new grid types, where the change makes them stale;
    this item.
  - Done when:
    - `GridCell`, `CellChildren` and `GridSuccessors` exist beside `GridTopology`, and
      `GridSuccessors` and `GridTopology` agree cell for cell and in order on a fixture;
    - the probe walks a value-vertex topology through `Reduce.Graph` and `TreeFold.Fold` with no
      class node and no boxing, and its vertex counts its `IEquatable<TVertex>.Equals` calls, so
      value identity is observed rather than inferred;
    - the sections the change makes stale are corrected, and no other section is rewritten;
    - gate PASS; lint clean.
  - Must not:
    - change the reference-node witness or its consumer, or move any consumer onto the new path:
      that is P2.7's, decided by measurement;
    - add a benchmark class or run BenchmarkDotNet: the grid witness is timed by the phase's
      measurement pass through P2.7-W1g's grid-search arm, and no cost is asserted from the design;
    - box a vertex or a children view, or branch on `typeof(TVertex)` or `IsValueType`;
    - re-open W1's engine retarget, duplicate an engine body, or change a solution, the catalog or
      the harness.
  - Proof: make `CellChildren`'s `OpenStepsOf` skip the passability test and the agreement test
    must fail; restore it byte for byte and the test returns to green.

- **P2.3 The vertex universe and dense identity — DONE (2026-12-04; runs after P2.2-W2).**
  - Why: a whole-graph algorithm takes an `IEnumerable<TNode>` the caller must get right — every
    vertex, not only the sources — and nothing checks it: `TopologicalSort.TrySort`,
    `BellmanFord.TryComputeDistances`, `AllPairsShortestPaths.TryComputeDistances` and
    `MinimumSpanningTree.Kruskal` each say so in their own parameter docs. The capability is stated
    twice already, but neither statement is a graph capability: `IGameGraph`'s
    `PositionCount`/`PositionAt`/`IndexOf` belong to a game in Domain, and `IStateSpace`'s
    `StateCount`/`StateAt` beside `Graph/States/` belong to a state space that also writes
    successors into a caller's buffer. P2.2 gave a topology a value and a successor capability;
    nothing yet names every vertex the topology has, so a walk still discovers its vertex set by
    walking, pays a `HashSet<TNode>` and one hash per node, and `AllPairsShortestPaths` builds
    `DenseDistanceMatrix`'s `Dictionary<TNode,int>` to number a list it was handed. Two guarantees
    are worth separating. Enumeration is what a whole-graph algorithm needs and cannot get wrong:
    the topology names all its vertices. A dense bijection is stronger: an index is the vertex's own
    identity, so a visited set or a distance table is an array and no vertex needs a map entry —
    while a topology that can only enumerate stays usable by every algorithm that assumes no index.
  - Change:
    - `IVertices<TVertex>` and `IDenseVertices<TVertex> : IVertices<TVertex>` in
      `DSAExperimentation/DataStructures/Graph/Contracts/Topologies/` (`IVertices.cs`,
      `IDenseVertices.cs`), instance-shaped like P2.2's `ISuccessors` because a universe's count and
      order are its witness's own context (a board's dimensions): `int Count { get; }` and
      `TVertex VertexAt(int index)`, with `where TVertex : notnull`; `IDenseVertices` adds
      `int IndexOf(TVertex vertex)`. The laws are on the contract: every index in `[0, Count)` names
      one vertex; the enumeration reaches every vertex the topology has exactly once; `IndexOf` is
      the inverse of `VertexAt` in both directions — `VertexAt(IndexOf(v))` is `v` and
      `IndexOf(VertexAt(i)) == i`. `IndexOf` of a vertex outside the universe is the caller's
      precondition, as `IGameGraph.IndexOf` already is.
    - `DenseVisitGuard<TVertex, TVertices>` in `Algorithms/Walking/`, an internal `readonly struct`
      implementing `IVisitGuard<TVertex>` over a `bool[]` sized `TVertices.Count`,
      `where TVertices : struct, IDenseVertices<TVertex>`: `ShouldVisit` reads and sets the vertex's
      own slot. Its constructor stays internal, as `TrackedVisitGuard`'s is. P2.2 has already
      relaxed the engine internals — `IVisitGuard` among them — from `class` to `notnull` so the
      value-vertex path compiles; if any internal this item needs still constrains `class`, relaxing
      that internal's constraint is part of the item, since it changes no public signature. The
      guard stays chosen by the compiler and never named by a caller: the existing overloads keep
      `TrackedVisitGuard`, the new universe overloads choose `DenseVisitGuard`, so an unguarded
      graph reduce stays unrepresentable (the invariant `Reduce`'s own comment states).
    - `Reduce.Graph` and `Reduce.GraphFromAll` gain the full form and the natural-order convenience
      with one type parameter and one value more than P2.2 adds — the universe: `(TSuccessors
      successors, TVertices vertices, TVertex root)` and `(TSuccessors successors, TVertices vertices,
      IEnumerable<TVertex> roots)`, `where TVertices : struct, IDenseVertices<TVertex>`, and no null
      root. The cost is the phase measurement pass's to judge.
    - `GridVertices` in `Graph/Grids/`, a `readonly struct` holding a `Grid` and implementing
      `IDenseVertices<GridCell>`, beside P2.2's `GridSuccessors`: the universe is the board's open
      cells in row-major order, `Count` their number, and `VertexAt`/`IndexOf` read two tables
      `Grid` builds on first use and caches the way it caches its `GridNode`s (each cell's rank,
      `-1` when blocked, and the cell at each rank), so neither call scans. A blocked cell is not a
      vertex of the board's graph — `GridChildren` and `GridSuccessors` give it no edge and
      `PassableNodes` never yields it — so a whole-board algorithm sees the open subgraph's vertex
      set, not the rectangle's.
    - The four algorithms gain a universe overload each beside their `IEnumerable` one, which stays
      unchanged: `TopologicalSort.TrySort`, `BellmanFord.TryComputeDistances` and
      `MinimumSpanningTree.Kruskal` take any `IVertices` and enumerate it into the same body, since
      none assumes an index; `AllPairsShortestPaths.TryComputeDistances` takes `IDenseVertices` and
      sizes and keys its matrix by `IndexOf` and `VertexAt`, so its dense path builds no vertex
      dictionary — `DenseDistanceMatrix` grows a universe form of its seeding and its reading beside
      the dictionary one, and `Refine` is shared. Only the full form and the natural-order or
      default convenience are added for each entry point, P2.2's rule for entry points. Each keeps
      its existing static topology parameters. `TopologicalSort` keeps its one body: its universe
      overload enumerates into the `IEnumerable` form, the 2026-12-03 decision recorded in "L12 loop
      decisions", and it delegates through no adapter. P2.4-W2 moves the three weighted algorithms'
      bodies (`BellmanFord`, `AllPairsShortestPaths` and `Kruskal`) onto the instance shape; their
      existing overloads, these universe ones included, then delegate through P2.2's
      `Static…Successors` adapters and the new `StaticWeightedSuccessors`, so none of them keeps
      two bodies.
  - Territory: `Graph/Contracts/Topologies/` for the two contract files,
    `Algorithms/Walking/` for `DenseVisitGuard.cs` and, if P2.2 left one at `class`, the constraint
    of the internal it implements, `Algorithms/Reducing/Reduce.cs` for the new overloads,
    `Graph/Grids/Grid.cs` and `Graph/Grids/GridVertices.cs`, the four algorithm files
    (`TopologicalSort/`, `ShortestPaths/BellmanFord.cs`, `ShortestPaths/AllPairsShortestPaths.cs`,
    `ShortestPaths/DenseDistanceMatrix.cs`, `MinimumSpanningTrees/`),
    `DSAExperimentation.Tests/DataStructures/Graph/**` and `DSAExperimentation.Tests/Algorithms/**`
    for the new tests and fixtures, §3.2's contract list, §13.3's rows for
    `Graph/Contracts/Topologies/`, `Graph/Grids/`, `Walking/`, `Reducing/`, `TopologicalSort/`,
    `ShortestPaths/` and `MinimumSpanningTrees/`, §13.7's paragraph on the index identity, §21.6 if
    a detail changes, this item.
  - Done when:
    - the two contracts, `DenseVisitGuard`, `GridVertices` and the four universe overloads exist,
      and every existing overload keeps its signature and its behavior;
    - a contract test holds `GridVertices` to its laws on a fixture board with blocked cells: each
      index names one open cell, each open cell is reached exactly once, `IndexOf` inverts
      `VertexAt` both ways, and no blocked cell appears;
    - a walk of the board's open cells through `Reduce.Graph`'s universe overload visits the same
      cells in the same order, to the same state, as the same walk through P2.2's list form; a
      test-only vertex whose `GetHashCode` throws walks it without throwing, so no hash set is
      involved, and a counting universe shows one `IndexOf` per `ShouldVisit` and none elsewhere in
      the guard;
    - each universe overload answers exactly what its `IEnumerable` overload answers on the same
      fixtures, `TopologicalSort`'s `false` on a cycle and `BellmanFord`'s `false` on a reachable
      negative cycle included;
    - `AllPairsShortestPaths`' dense overload answers the same distances as its list overload and
      builds no vertex-to-index map;
    - gate PASS; lint clean.
  - Must not:
    - remove, rename or re-constrain an existing public type, contract, witness or overload, or
      change an existing call site: every solution and all 1,105 generated catalog classes compile
      unchanged;
    - put an index requirement on `IVertices`, or a law on `IDenseVertices` beyond the bijection: a
      topology only able to enumerate stays usable where no index is assumed;
    - expose a visit guard or add a public parameter that selects one: the compiler keeps choosing
      between two graph-safe guards and never an unguarded one;
    - restate `Domain`'s `IGameGraph` or `Graph/States/`' `IStateSpace` on the new shape, or touch
      either: that belongs to the consumer item that needs one (P2.7);
    - move a consumer (`BreadthFirstDistances`, a grid search, a state graph) onto the universe, or
      change a solution, a benchmark, the catalog or the harness;
    - branch on `typeof(TVertex)` or on which universe a type argument is, or box a vertex, a
      universe or a children view;
    - claim a cost no benchmark measured: the guard's and the universe's time is the phase
      measurement pass's to judge.
  - Proof: give a blocked cell a rank in `GridVertices` and the law test must fail; remove
    `IDenseVertices` from `GridVertices` and the dense-guard overload must stop compiling, showing
    the compile-time gate selects the array store; a vertex whose `GetHashCode` throws walks the
    dense overload without throwing; an existing arm run through a universe overload returns what
    its list overload returned.

- **P2.4 The optional capabilities — DONE (2026-12-04; split 2026-12-04 into P2.4-W1, P2.4-W2
  and P2.4-W3, landed as `562d6741`, `d4d2cfa7` and `42504110`; runs after P2.3).** The item holds
  three passes of the size this phase has used: the
  four capability contracts with their witnesses, projection, adapters and views (W1), the weighted
  algorithms moved onto the instance shape (W2), and the connectivity algorithms moved onto it (W3).
  W1 runs after P2.3; W2 and W3 run after W1. Its why is unchanged:
  - Why: P2.2's successor capability is the one every walk, fold and reduce needs, and P2.3 gave the
    vertex set. Four further capabilities are each a promise a topology may or may not keep, and
    each is asked for today by code that has no contract to call:
    - **incoming edges.** `RetrogradeAnalysis` lays out every game's predecessor runs in two flat
      arrays before it can work back; LC 2203's `RequiredPathsGraph` builds its whole graph twice,
      once inverted; LC 2876's `FunctionalGraph` keeps the raw edge array beside its nodes because
      its reverse walk reads it. `Graph/Contracts` states nothing about the edges into a vertex, so
      each consumer rebuilds them.
    - **weighted successors.** `IEdgeTopology` is static-only, so an algorithm needing an edge's
      weight and a topology that carries context cannot meet through the instance shape
      `ISuccessors` now has.
    - **binary child slots.** `BinaryTreeChildren` compacts a missing `Left` away, which §13.9's
      in-order discussion says loses the slot identity an in-order walk needs; the binary trie's
      `BinarySlots` keeps the same two slots by digit; and a heap array's two children are the same
      relation at `2i+1` and `2i+2`. §21.9 permits one shared representation where the laws are
      shared, and none exists.
    - **the read/mutate split.** `BinaryTreeNode`'s public `Left`/`Right` setters and
      `RootedTreeNode.Children` offer mutation on the surface a reader uses, so a consumer that only
      reads cannot say it does not depend on a structure's mutability. A write-shaped member can sit
      in a contract without the structure being mutable — `IStateSpace`'s write-into-a-caller-buffer
      form is the existing precedent — but no contract yet separates reading a child from setting
      one.

- **P2.4-W1 The capability contracts and their witnesses — DONE (2026-12-04; first of P2.4's
  three passes; runs after P2.3).**
  - Why: the four capabilities P2.4's why records are promises no consumer can call until they are
    stated and a real witness keeps each. This pass is additive: it adds the four contracts, the
    witness, projection, adapters and bridge each needs, and changes no algorithm, so every
    existing test stays green while W2 and W3 gain something to move onto. Two of the witnesses are
    already named in the code: `BinaryTreeChildren` compacts a missing slot away (its own comment
    says in-order needs the position), and `WeightedAdjacencyTopology` is the existing weighted
    witness the static adapter must carry unchanged; the binary trie's `BinarySlots` keeps the same
    two slots by digit and is read-only, which is the read/mutate split's second surface.
  - Change:
    - `IPredecessors<TVertex, TParents>` in `Contracts/Topologies/`: `TParents
      Predecessors(TVertex vertex)`, `where TVertex : notnull` and `where TParents : struct,
      IChildren<TVertex>`, instance-shaped like `ISuccessors`. It promises that the view holds
      exactly the vertices whose successors include `vertex` — a law tested against the forward
      relation, not a second list kept in step. `ReversedSuccessors<TVertex, TSuccessors,
      TChildren, TVertices>` in the same folder is its witness: built once from a forward
      `ISuccessors` value and a dense `IDenseVertices`, with each vertex's predecessors laid out off
      `IndexOf` and returned as a `ListChildren`.
    - `IWeightedSuccessors<TVertex, TEdges, TEdgeData>` in `Contracts/Topologies/`: one instance
      member, `TEdges Successors(TVertex vertex)`, with `where TEdges : struct, IEdges<TVertex,
      TEdgeData>` — the instance restatement of `IEdgeTopology` beside it.
      `WeightedSuccessorsAsSuccessors<TVertex, TWeighted, TEdges, TEdgeData>`, in the same folder,
      is its projection to plain successors, an `ISuccessors<TVertex, EdgeTargets<TVertex,
      TEdgeData, TEdges>>` that keeps each target and drops its data through the existing
      `EdgeTargets`. `StaticWeightedSuccessors<TTopology, TVertex, TEdges, TEdgeData>` is the
      adapter by which every existing weighted witness reaches the instance shape, as P2.2's
      `Static…Successors` adapters do for `IGraphTopology`. No tier refinement of the weighted
      capability is added until an algorithm requires one.
    - `IChildSlots<TVertex>` in `Contracts/Topologies/`: `TVertex? ChildIn(int slot)` beside
      `bool HasChildIn(int slot)`, with `where TVertex : notnull`; slot 0 and slot 1 are the two
      positions, so positional identity survives where `BinaryTreeChildren`'s compaction loses it.
      Presence is stated by `HasChildIn`, not by a null: an unconstrained `TVertex?` over a dense
      value vertex (`TVertex = int`) is the value type itself, so a value slot cannot answer an
      empty child with null, while a reference vertex still answers null and `ChildIn`'s value is
      read only where `HasChildIn` is true (D35's answer, option (a), whose contract change and
      witnesses landed after this item in `a04924a7`; this item's first landing had `ChildIn`
      alone). `IMutableChildSlots<TVertex> : IChildSlots<TVertex>` adds `void SetChildIn(int slot,
      TVertex? child)` — mutation is its own promise, so a reader constrained on `IChildSlots`
      never depends on a structure being writable. `BinaryTreeSlots<TValue>`, in
      `Graph/Dags/Trees/`, is a readonly view over `BinaryTreeNode<TValue>` implementing both,
      reading and writing `Left`/`Right`, its `HasChildIn` answering `ChildIn(slot) is not null`.
      `BinaryTrieSlots<TNode>`, in `Graph/Dags/Trees/Tries/`, is a readonly view over an
      `ITrieNode<TNode, BinarySlots<TNode>>` implementing only the read contract, since a trie's
      child is made through the store's `GetOrAddChildFor`, not set in a slot.
      `ChildSlotsChildren<TVertex, TSlots>` is the compacting `IChildren<TVertex>` view over slots —
      slot 0 before slot 1, absent slots skipped — that asks `HasChildIn` before it reads `ChildIn`,
      so it serves a reference vertex and a dense value vertex alike and the n-ary engines consume a
      slots witness through the one bridge. The heap array's slots are P2.6's, where `HeapArray`
      becomes a tree witness and carries the mutable view's second implementation; the two class
      witnesses here are the contract's two implementations this pass adds, and
      `IMutableChildSlots` names the writer's capability a builder requires, which §21.9 permits
      before its second implementation.
  - Territory: `DataStructures/Graph/Contracts/Topologies/` for the four contracts and their
    witness, projection, adapter and bridge; `DataStructures/Graph/Dags/Trees/BinaryTreeSlots.cs`
    and `DataStructures/Graph/Dags/Trees/Tries/BinaryTrieSlots.cs`;
    `DSAExperimentation.Tests/DataStructures/Graph/Contracts/Topologies/**`,
    `…/DataStructures/Graph/Dags/Trees/**` and `…/DataStructures/Graph/Dags/Trees/Tries/**` for the
    new tests and fixtures; §3.2's contract list and tiers diagram, §13.3's rows for
    `Graph/Contracts/Topologies/`, `Graph/Dags/Trees/` and `Graph/Dags/Trees/Tries/`, §13.9's
    paragraph on the slots, §13.7 if the mutability paragraph needs it, §21.6 if a detail changes;
    this item.
  - Done when:
    - the four contracts and every witness, projection, adapter and bridge listed exist, and no
      existing type, contract, witness or overload changed;
    - `ReversedSuccessors` answers its law on a fixture: every vertex's predecessor view holds
      exactly the vertices whose forward successors include it, and reversing the reverse restores
      the forward relation as a set;
    - the projection over a weighted fixture gives the same targets in the same order as the
      weighted edges, and the static adapter over an existing weighted witness (such as
      `WeightedAdjacencyTopology`) gives the same edges as the witness;
    - the tree and trie slot views answer the same slot identity: a right-only node's child is at
      slot 1 and its compacted view puts it at position 0, matching `BinaryTreeChildren`'s order on
      the tree fixture; a write through `IMutableChildSlots` reads back through `IChildSlots`, and a
      reader constrained on `IChildSlots` takes the trie's read-only view;
    - every existing test project builds and its tests pass unchanged;
    - gate PASS; lint clean.
  - Must not:
    - remove, rename or re-constrain an existing public type, contract, witness or overload; do not
      remove `BinaryTreeNode`'s setters or `RootedTreeNode.Children`, or change any existing type's
      mutability — D15 and every removal belong to P2.5 and, when a public member would go, to the
      owner queue;
    - make one capability imply another: no member of `ISuccessors` may be a predecessor, a weight
      or a slot;
    - move a solution's consumer onto the new contracts (`RetrogradeAnalysis`, LC 2203, LC 2876 stay
      as the recorded evidence of need), or move `HeapArray`: the first is P2.7's and the second
      P2.6's;
    - add a tier refinement of a weighted or slots capability no algorithm requires;
    - add an algorithm instance overload or move an algorithm body, duplicate a body, branch on
      `typeof(TVertex)` or `IsValueType`, or box a vertex, a successor view, a slots view or a
      children view;
    - add a benchmark class or run BenchmarkDotNet, or claim a cost no benchmark measured.
  - Proof: make `ReversedSuccessors` keep each vertex among its own predecessors and the law test
    must fail; make the projection read the inverted relation and the projection test must fail;
    make `ChildSlotsChildren` list slot 1 before slot 0 and the compaction test must fail; remove
    `IMutableChildSlots` from `BinaryTreeSlots` and a writer constrained on it must stop compiling,
    and declare `BinaryTrieSlots` as `IMutableChildSlots` and it must fail to compile for want of
    the member, showing the read and write surfaces are separate.

- **P2.4-W2 The weighted algorithms on the instance shape — DONE (2026-12-04; second of
  P2.4's three passes; runs after P2.4-W1).**
  - Why: W1 states weighted successors, but no algorithm asks for them: `ShortestPath.Dijkstra`,
    `AStar`, `BellmanFord.TryComputeDistances`, `AllPairsShortestPaths.TryComputeDistances` and
    `MinimumSpanningTree.Kruskal` each take an `IEdgeTopology` type parameter, so a weighted
    topology that carries its context (a grid's board, an array a vertex indexes) can reach none of
    them. As P2.2 did for the unweighted engines, this pass moves each body onto the instance shape
    with one body per algorithm and lets the existing overloads — P2.3's universe ones included —
    delegate through `StaticWeightedSuccessors`, so an existing caller sees no change and no body
    is duplicated.
  - Change:
    - `ShortestPath.Dijkstra` and `AStar` gain one instance overload each, taking the
      weighted-successor value (and, for `AStar`, its heuristic); `Explore`, `Traverse` and
      `RelaxNeighbors` move onto the instance shape, and the existing static overloads pass
      `default(StaticWeightedSuccessors<…>)` into the same body. `Dijkstra` keeps the zero heuristic
      it already applies.
    - `BellmanFord.TryComputeDistances` gains the instance overload taking the weighted-successor
      value, a universe and the source; `AllPairsShortestPaths.TryComputeDistances` gains the
      instance overload taking the weighted-successor value and a dense universe, with
      `DenseDistanceMatrix` growing an instance-shape seeding beside its dictionary one and
      `AllPairsShortestPaths` an instance-shape reading beside its dictionary one (`Refine` is
      shared, as P2.3's dense form already shares it); `MinimumSpanningTree.Kruskal`
      gains the instance overload taking the weighted-successor value and a universe. Each body
      moves onto the instance shape, and the existing overloads — P2.3's universe ones included —
      delegate through `StaticWeightedSuccessors`, the adapter P2.4-W1 added as P2.2's
      `Static…Successors` adapters do for `IGraphTopology`, a universe being enumerated into the
      enumerable body where that is the shared one, so no algorithm keeps two bodies. Only the full
      form and the natural-order or default convenience are added per entry point, and every
      existing public signature keeps its `TNode : class` constraint.
    - Vertex identity is `EqualityComparer<TVertex>.Default`, as P2.2 states on the contract, so a
      value vertex's distance map, settled set and disjoint-set key need no map entry of their own
      and no boxing.
  - Territory: `Algorithms/ShortestPaths/` (`ShortestPath.cs`, `BellmanFord.cs`,
    `AllPairsShortestPaths.cs`, `DenseDistanceMatrix.cs`) and `Algorithms/MinimumSpanningTrees/`;
    `DSAExperimentation.Tests/Algorithms/ShortestPaths/**`,
    `…/Algorithms/MinimumSpanningTrees/**` and the shared graph fixtures for the new tests;
    §13.3's rows for `ShortestPaths/` and `MinimumSpanningTrees/`, §13.7 if the identity paragraph
    needs it, §21.6 if a detail changes; "Measurement pending (phase 2)" for the classes that
    already time the moved algorithms; this item.
  - Done when:
    - the instance overloads exist for `Dijkstra`, `AStar`, `BellmanFord.TryComputeDistances`,
      `AllPairsShortestPaths.TryComputeDistances` and `MinimumSpanningTree.Kruskal`, and every
      existing overload keeps its signature and its behavior;
    - each instance overload answers exactly what its existing overload answers on the fixtures:
      Dijkstra's and A*'s distances (A*'s null for an unreachable target), BellmanFord's distances
      and its `false` on a reachable negative cycle, AllPairs' pairs and its negative-cycle
      `false`, and Kruskal's forest;
    - a test-only struct weighted witness (a value vertex, its edges in a table) answers the same
      as the static witness;
    - no algorithm keeps two bodies: the existing and P2.3 overloads delegate through
      `StaticWeightedSuccessors` (P2.4-W1's adapter, the weighted counterpart of P2.2's
      `Static…Successors`);
    - the classes that already time these algorithms are named in "Measurement pending (phase 2)";
    - gate PASS; lint clean.
  - Must not:
    - remove, rename or re-constrain an existing public type, contract, witness or overload, or
      change an existing call site; every solution and all 1,105 generated catalog classes compile
      unchanged;
    - move a connectivity algorithm (P2.4-W3), a consumer, a solution, a benchmark's problem arms,
      the catalog or the harness onto the new contracts;
    - duplicate an algorithm body, branch on `typeof(TVertex)` or `IsValueType`, or box a vertex, a
      successor view, an edge view or a universe;
    - touch the P2.4 contracts' members, or add a second weighted capability or a tier refinement;
    - add a benchmark class or run BenchmarkDotNet, or claim a cost the phase measurement pass has
      not produced.
  - Proof: an existing arm run through an instance overload returns what its old overload returned;
    remove `IWeightedSuccessors` from `StaticWeightedSuccessors` and the weighted instance entry
    points must stop compiling, showing the compile-time gate selects the instance path.

- **P2.4-W3 The connectivity algorithms on the instance shape — DONE (2026-12-04; third of
  P2.4's three passes; runs after P2.4-W1).**
  - Why: connectivity is the family that needs the graph to answer successors for a vertex and to
    be enumerable as a vertex set; today `ConnectedComponents.Count`, `ReduceEach`, `Tarjan` and
    `BridgesAndArticulationPoints.Find` take an `IGraphTopology` type parameter and an
    `IEnumerable` of roots, so a value-vertex graph reaches none of them. Moving their bodies onto
    P2.2's successor value and P2.3's universe makes them usable by the graphs P2.2 and P2.3 built,
    with one body per algorithm. Because P2.2's instance shape admits a value vertex, the low-link
    recursion's parent-edge skip and its component drain must use the contract's identity —
    `EqualityComparer<TVertex>.Default` — in place of `ReferenceEquals`; a class vertex still gets
    reference identity from the default comparer, so no existing answer changes.
  - Change:
    - `ConnectedComponents.Count` and `ReduceEach` gain instance overloads taking the successor
      value and the universe (and the caller's seed for `ReduceEach`); `Count` gains the full form
      and the natural-order convenience, while `ReduceEach` has no child-order parameter, so its one
      instance overload is its full form. Their bodies call `Reduce.Graph`'s P2.2 instance overload,
      and the existing static overloads delegate through `StaticGraphSuccessors`.
    - `StronglyConnectedComponents.Tarjan` and `BridgesAndArticulationPoints.Find` gain instance
      overloads taking the successor value, the universe and the child order, with the full form and
      the natural-order convenience. Their low-link recursions move onto the instance shape; the
      parent-edge skip and the component drain use `EqualityComparer<TVertex>.Default`, and the
      existing static overloads delegate through `StaticGraphSuccessors`.
    - A universe is enumerated into the enumerable body where that is the shared one, so no
      algorithm keeps two bodies, and every existing overload keeps its signature, its `TNode :
      class` constraint and its answers.
  - Territory: `Algorithms/Connectivity/`; `DSAExperimentation.Tests/Algorithms/Connectivity/**` and
    the shared graph fixtures for the new tests; §13.3's row for `Connectivity/`, §13.7 if a detail
    changes, §21.6 if a detail changes; "Measurement pending (phase 2)" for the classes that
    already time the moved algorithms; this item.
  - Done when:
    - the instance overloads exist for `ConnectedComponents.Count` and `ReduceEach`,
      `StronglyConnectedComponents.Tarjan` and `BridgesAndArticulationPoints.Find`, and every
      existing overload keeps its signature and its behavior;
    - each instance overload answers exactly what its existing overload answers on the fixtures:
      the connected components' count and partition, Tarjan's partition, and the bridges and
      articulation points (the existing tests' parallel-edge and root cases included);
    - a value-vertex fixture answers the same partition and the same bridges as the reference-node
      fixture;
    - no algorithm keeps two bodies: the existing overloads delegate through
      `StaticGraphSuccessors`;
    - the classes that already time these algorithms are named in "Measurement pending (phase 2)";
    - gate PASS; lint clean.
  - Must not:
    - remove, rename or re-constrain an existing public type, contract, witness or overload, or
      change an existing call site; every solution and all 1,105 generated catalog classes compile
      unchanged;
    - move a weighted algorithm (P2.4-W2), a consumer, a solution, a benchmark's problem arms, the
      catalog or the harness onto the new contracts;
    - duplicate an algorithm body, add a visit guard, branch on `typeof(TVertex)` or `IsValueType`,
      or box a vertex, a universe or a children view;
    - touch the P2.4 contracts' members or W2's bodies;
    - add a benchmark class or run BenchmarkDotNet, or claim a cost the phase measurement pass has
      not produced.
  - Proof: an existing arm run through an instance overload returns what its old overload returned;
    make the parent-edge skip use reference identity and the value-vertex bridge fixture must fail,
    because the parent edge is folded in as a back edge and its bridge disappears.

- **P2.5 Explicit invariant assurance — DONE (2026-12-04; split 2026-12-04 into P2.5-W1 and
  P2.5-W2, and P2.5-W1's array validation split out as P2.5-W3 on 2026-12-04, where it waited on
  the owner until the same day's ruling and landed as `7eb6e2e1`; runs
  after P2.4-W2 and P2.4-W3).** The item held three passes: the two contract suites, the existing
  witnesses' per-witness rows and the negative fixtures (W1, DONE as `41e3c4b5`), the two solution
  witnesses rebuilt as construction-guaranteed values (W2, DONE as `cdfbafea`), and
  `ParentArrayTree.Build`'s root-array validation (W3, DONE as `7eb6e2e1` after the owner's
  2026-12-04 ruling). W1 ran after P2.4-W2 and P2.4-W3; W2 ran after W1, whose DAG suite it
  configured its witnesses in; W3 ran after W2 and gates nothing. Its why is unchanged:
  - Why: P2.2's `ITreeSuccessors` restates `ITreeTopology`'s promise (unique ancestry: no node is
    reachable along two different paths) and `IDagSuccessors` restates `IDagTopology`'s
    (acyclicity), but nothing keeps either promise where a node's links are mutable. `BinaryTreeNode`
    has public `Left`/`Right` setters, so a caller can share a node or close a cycle while
    `BinaryTreeTopology` declares `ITreeTopology`. `RootedTreeNode.Children` is a mutable `List`, and
    `ParentArrayTree.Build` accepted a cyclic or multi-root parent array without checking until
    P2.5-W3 added the check (`7eb6e2e1`).
    `RestrictedPathChildTopology` and `WaysChildTopology` decide every edge by reading a node's
    mutable `Dist` at call time, so the acyclicity a fold relies on is a property of a field the walk
    does not own. D15 records the first two; §21.5 requires a law to be checked rather than assumed
    from agreement, and §21.9's tree tier is worth nothing if the promise is merely declared.

- **P2.5-W1 The contract suites and the existing witnesses' assurance — DONE (2026-12-04; first of
  P2.5's passes; runs after P2.4-W2 and P2.4-W3; split 2026-12-04, its array-validation half moving
  to P2.5-W3 when that could not land without the owner).** **Landed** as `41e3c4b5`: the two suites,
  every library witness's configuration, the negative fixtures and ARCHITECTURE §13.7's per-witness
  paragraph. `ParentArrayTree.Build`'s validation was P2.5-W3's, which landed as `7eb6e2e1` and
  changed this item's `RootedTreeTopology` row from the caller precondition to the construction
  rule.
  - Why: the two tier contracts state their promises but nothing checks one over a whole topology:
    the tier is a declared marker whose witnesses agree by inspection, and §21.5 requires a law to
    be checked rather than assumed from agreement. One witness rested on a construction path no test
    held: `RootedTreeTopology` rested on `ParentArrayTree.Build`, which then linked a cyclic or
    multi-root array without checking, so its unique-ancestry promise was an assumption about its
    input rather than a rule of construction; P2.5-W3 made construction the guarantee (`7eb6e2e1`).
    Another rests on no construction path at all: `BinaryTreeTopology`'s
    node is public and settable, so its promise is a documented caller precondition that only a suite
    can hold the library's own builder to. This pass states the laws and holds every library witness
    to them, so the tier means something before W2 freezes the two solution witnesses on it; making
    the root array checked was P2.5-W3's, which the owner's 2026-12-04 ruling resolved by keeping the
    two cyclic catalog cases and giving them promises (`7eb6e2e1`).
  - Change:
    - Two contract suites in `DSAExperimentation.Tests/DataStructures/Graph/Contracts/Topologies/`:
      `TreeSuccessorsContractTests` and `DagSuccessorsContractTests`, each an abstract generic suite
      over the successor value, vertex and children types, with each concrete configuration named
      beside its fixture as `TrieContractTests` does — how to build the graph, its roots and a
      vertex's children. They state laws, not agreement (§21.5). DAG: a depth-first walk that tracks
      the current path never re-enters a vertex on it. Tree: the DAG law, plus every vertex has at
      most one incoming edge among the fixture's and every non-root exactly one, plus a walk from the
      roots reaches every reachable vertex exactly once. Negative fixtures — a two-node cycle for the
      DAG suite and a diamond that shares one node between two parents for the tree suite — assert
      that the law reports the defect, so the suite is proved against the defects it exists to
      catch. Vertex identity is `EqualityComparer<TVertex>.Default`, the identity P2.2 states on the
      contract.
    - Every library witness of the two tier contracts at this pass's landing is configured: the four
      static tree witnesses through `StaticTreeSuccessors` (`BinaryTreeTopology`,
      `RootedTreeTopology`, `TrieTopology` and `TrieNodeTopology`) and a DAG-tier fixture through
      `StaticDagSuccessors`. The two solution witnesses are P2.5-W2's and join this suite there;
      later passes configure their own witnesses in their own files, so at HEAD every library
      witness is configured — P2.5-W2's two in `RestrictedPathSuccessorsTests` and
      `WaysSuccessorsTests`, P2.6-W1a's array-and-index witnesses in
      `ArrayTreeSuccessorContractTests` (the internal `HeapArraySuccessors` in
      `HeapArraySuccessorsTests`) and P3.1-W2's derived form in `BinaryTreeFormDagSuccessorsTests`,
      `BinaryTreeFormTreeSuccessorsTests` and `SlotTreeSuccessorsTests`.
    - One row per witness of `IDagSuccessors`/`ITreeSuccessors` and the mechanism keeping its
      promise, in a new paragraph of ARCHITECTURE §13.7, each mechanism exercised by a test.
      `StaticTreeSuccessors` and `StaticDagSuccessors` inherit the wrapped witness's row.
      `TrieTopology` and `TrieNodeTopology` are kept by construction: a node is made only by its
      store's `GetOrAddChildFor` (the library's trie nodes' constructors are internal) and is
      attached under exactly the node the store walked from, which a test inserting keys confirms by
      counting each node's incoming edge as one. `RootedTreeTopology`'s row stated the caller
      precondition the builder left when this pass landed; P2.5-W3 (`7eb6e2e1`) changed it to the
      construction rule, and the residual that `RootedTreeNode.Children` stays freely mutable is
      named in the row either way. `BinaryTreeTopology` has no construction
      path at all: `BinaryTreeNode` is public and settable, so its row states the documented caller
      precondition, the suite holds the library's own builder (`BinarySearchTree`) and the tree
      fixtures to it, and the row says the guarantee for a caller-built tree is the caller's.
      Retiring the setters is an owner-queue question, not this item's.
  - Territory: `DataStructures/Graph/Contracts/Topologies/` for doc comments only (no member change);
    `DSAExperimentation.Tests/DataStructures/Graph/Contracts/Topologies/**` and
    `…/DataStructures/Graph/Dags/Trees/**` for the suites, configurations, fixtures and tests;
    `ARCHITECTURE.md` §13.7 (the new paragraph), §13.9 if the identity paragraph needs it, §21.9 if
    a detail changes; this item.
  - Done when:
    - the two contract suites exist and configure every library witness of the two tier contracts,
      and each negative fixture makes its suite report the defect;
    - the per-witness paragraph is in ARCHITECTURE §13.7 and every row's mechanism is exercised by a
      test rather than only stated;
    - every existing topology witness compiles and its tests pass unchanged;
    - gate PASS; lint clean.
  - Must not:
    - remove, rename or re-constrain a public member — not `BinaryTreeNode`'s `Left`/`Right` and not
      `RootedTreeNode.Children`; a removal or a narrowed setter is the owner's, recorded in "L12
      owner queue";
    - add a runtime invariant check to a topology, walk or fold: the tree tier's zero-cost promise
      stays, so assurance is a suite and a construction rule, never a per-call check;
    - rebuild, move or configure the two solution witnesses (`RestrictedPathChildTopology`,
      `WaysChildTopology`): those are P2.5-W2's, and this pass touches no solution;
    - change a solution's answer, a catalog case or a recorded output, or remove a strategy;
    - move any other consumer onto the new contracts (that is P2.7), or touch the P2.4 contracts'
      members;
    - claim a cost no benchmark measured.
  - Proof: remove the tree law's incoming-edge count and its exactly-once walk and the diamond
    fixture's assertion must fail; give the DAG suite's walk no current-path check and the
    two-node-cycle fixture's assertion must fail.

- **P2.5-W2 The construction-guaranteed solution witnesses — DONE (2026-12-04; second of P2.5's
  passes; runs after P2.5-W1).** **Note:** taken while P2.5-W1 was BLOCKED ON OWNER because this
  pass's named dependency is W1's DAG suite, which had landed, and W1's blocked piece
  (`ParentArrayTree.Build`'s validation, since split out as P2.5-W3) is disjoint from the two
  solution witnesses.
  - Why: `RestrictedPathChildTopology` and `WaysChildTopology` decide every edge by reading a node's
    mutable `Dist` at call time, so the acyclicity the `IDagTopology` tier lets `DagFold` rely on is
    a property of a field the walk does not own: a consumer that changes a node's `Dist` after the
    graph is built silently changes the relation the fold memoizes over. The relation is already a
    fact of the built graph — the Dijkstra run fixed every `Dist` — so it should be computed once
    when the graph is built and stored, exactly as the graph's nodes and edges are. This pass makes
    both witnesses construction-guaranteed over P2.2's instance shape and joins them to W1's DAG
    suite; the counting algorithms, their bodies and their answers do not change.
  - Change:
    - Each is rebuilt as a readonly struct implementing `IDagSuccessors` over P2.2's instance shape —
      `RestrictedPathSuccessors` and `WaysSuccessors` — constructed once inside
      `RestrictedPathGraph.Build`/`WaysGraph.Build` after the shared Dijkstra run, holding each
      node's filtered successor view by the node's id. `Successors(node)` reads the stored view; it
      does not filter a mutable `Dist` per call, so the relation is frozen when the graph is. Each
      graph exposes the built value beside `First`/`Start` for its solution to fold over.
    - Acyclicity follows from the strictly decreasing distance every accepted edge records: a test
      asserts that strict decrease over the stored edges and that a topological order exists.
    - The solution's `DagFold.Fold` call passes the value through P2.2's instance overload. The two
      old static child topologies are retired as the item authorizes, their configurations in W1's
      DAG suite replaced by the two new witnesses' and their two rows added to §13.7.
    - The counting algorithms and their direct adjacency walk stay untouched as the arm the fold is
      measured against; only the fold arm's topology changes.
  - Territory: `DSAExperimentation.LeetCode.Solutions/NumberOfRestrictedPathsFromFirstToLastNode/`
    (`RestrictedPathChildTopology.cs`, `RestrictedPathGraph.cs`, the solution's fold call) and
    `…/NumberOfWaysToArriveAtDestination/` (`WaysChildTopology.cs`, `WaysGraph.cs`, its fold call);
    `DSAExperimentation.LeetCode.Solutions.Tests/**` for the new configurations and tests;
    `ARCHITECTURE.md` §13.7 (the two rows), §13.9 if the identity paragraph needs it; "Measurement
    pending (phase 2)" for the two classes that already time these algorithms, if a name changes;
    this item.
  - Done when:
    - each solution witness stores its relation once, is configured in P2.5-W1's DAG suite and
      passes it, and its solution's tests pass with unchanged answers;
    - the stored relation's edges all strictly decrease `Dist`, and a topological order exists over
      the stored relation;
    - the fold arm keeps one body and hands its witness through `DagFold`'s instance overload;
    - the two classes that time these algorithms are named in "Measurement pending (phase 2)";
    - every existing test project builds and its tests pass unchanged;
    - gate PASS; lint clean.
  - Must not:
    - change a solution's answer, a catalog case or a recorded output, or remove a strategy; the
      naive arm and the fold arm both stay;
    - add a runtime invariant check per call: acyclicity is a fact of the build, never a per-call
      test in `Successors`;
    - remove or re-constrain a public member: the retired types are internal solution types and no
      public surface changes;
    - move any other consumer onto the new contracts (that is P2.7), touch the P2.4 contracts'
      members, or change W1's suite classes beyond adding the two configurations in
      `DSAExperimentation.LeetCode.Solutions.Tests` and the two §13.7 rows;
    - claim a cost no benchmark measured: the solution witnesses' cost is the phase measurement's.
  - Proof: add an edge to an equal-`Dist` target in a solution witness's stored relation and its
    strict-decrease test must fail; remove `IDagSuccessors` from a reworked solution witness and the
    instance fold call must not compile.

- **P2.5-W3 The root-array validation — DONE (owner answered 2026-12-04; split from P2.5-W1
  when its contract-suite half landed as `41e3c4b5`; gates nothing else).** The promise ruling is
  implemented: `Build` validates its array, and `CountWaysToBuildRoomsInAnAntColonyPromise` and
  `LongestPathWithDifferentAdjacentCharactersPromise` state the two problems' tree constraints with
  `Promise = typeof(...)` on each `[LeetCodeQuestion]`; both catalog cases stay in the snapshot and
  are reported as outside the promise. LC 2246's promise carried the tree half when this item
  landed; P2.8d extended it to the length half on 2026-12-04, and P2.8e then corrected both
  promises' tree check from `parent[i] < i` to the tree law their statements actually give.
  - Why: `RootedTreeTopology`'s unique-ancestry promise rests on the array its caller supplies.
    `ParentArrayTree.Build` links exactly what it is given, so a cyclic or multi-root array is
    accepted and the promise is an assumption about the input rather than a rule of construction.
    Validating the array is what makes construction the guarantee for that witness, and §21.5's rule
    that a law be checked rather than assumed needs the construction path itself to be a checkable
    rule.
  - Owner's ruling (2026-12-04): keep the cases and give each problem a promise; never drop them.
    Two dataset cases break their own problems' constraints: LC 1916
    (`count-ways-to-build-rooms-in-an-ant-colony`) dataset case 56 of 87, whose
    `prevRoom` points 8 rooms at themselves or later rooms (the first
    `prevRoom[11]`), and LC 2246 (`longest-path-with-different-adjacent-characters`)
    dataset case 6 of 47, with 42 such entries (the first
    `parent[6]`). They come from LeetCodeDataset's generator, not LeetCode's judge,
    which never sends an input that breaks LC 1916's "every room is reachable from room 0" or LC
    2246's "parent represents a valid tree". Phase 0's rule applies (P0.1's amendment): an invalid
    catalog input gets a promise stating the problem's constraint, as `UglyNumberIIIPromise` does,
    so the case stays in the snapshot and the run reports it as outside the promise rather than
    losing it. A `DatasetDropReason` is almost never the answer (owner, 2026-12-04; P2.8). An outside
    session wrote a version that dropped the cases instead (`DatasetDropReason.ParentArrayNotATree`);
    it is kept as `stash@{0}` because its `Build` validation may be reused, and its drop is not.
    Recorded, not changed here: 37 of LC 2246's 47 dataset cases have `s` longer
    than `parent`, breaking `n == parent.length == s.length`; the strategies read only the first n
    letters, so their answers match the recorded ones, but those cases test a looser input than
    LeetCode poses. P2.8 decides them with the other constraint breaks.
  - Change:
    - `ParentArrayTree.Build` validates its array before linking — exactly one negative entry (the
      root), every other entry a valid id in `[0, parent.Length)`, every node reaching the root — and
      throws `ArgumentException` on a cycle, a second root or an unreachable node, while accepting
      every valid fixture the library and the catalog use. Its signature and the negative-entry
      convention stay.
    - ARCHITECTURE §13.7's `RootedTreeTopology` row changes from the caller precondition to the
      construction rule, keeping the residual that `RootedTreeNode.Children` stays freely mutable.
    - `CountWaysToBuildRoomsInAnAntColonyPromise` and
      `LongestPathWithDifferentAdjacentCharactersPromise`, each an `IsKeptBy` over its parent array
      stating the problem's tree constraint (`parent[0] == -1`, every other entry a valid id, every
      node reaching the root), attached with `Promise = typeof(...)` on the problem's
      `[LeetCodeQuestion]`. The two cases stay in the snapshot unchanged.
  - Territory: `DSAExperimentation/DataStructures/Graph/Dags/Trees/ParentArrayTree.cs`;
    `DSAExperimentation.Tests/DataStructures/Graph/Dags/Trees/**` for its validation tests;
    `ARCHITECTURE.md` §13.7's `RootedTreeTopology` row; the two problems' solution folders (a promise
    file each, and the attribute line); this item.
  - Done when:
    - `ParentArrayTree.Build` rejects a cyclic array, a second root and an unreachable node, and
      accepts every valid fixture the library and the catalog use;
    - the §13.7 row states the construction rule and is exercised by a test;
    - both problems' `CatalogCaseTests` pass with every case kept, the invalid one reported as
      outside its problem's promise;
    - every existing test passes unchanged; gate PASS; lint clean.
  - Must not:
    - change `Build`'s signature, the negative-entry convention or any other public member;
    - change a problem's semantics, a catalog case or a recorded output, or remove a strategy;
    - drop a catalog case or add a `DatasetDropReason`;
    - add a runtime invariant check to a topology, walk or fold.
  - Proof: make `ParentArrayTree.Build` skip the reachability check and its unreachable-node test
    must fail; give it a two-node cycle and its cycle test must fail; remove one problem's promise and
    its invalid case must fail `CatalogCaseTests` with the `ArgumentException`. Restore each byte for
    byte.

- **P2.6 Array-and-index tree witnesses — DONE (2026-12-04; split 2026-12-04 into P2.6-W1 and
  P2.6-W2, and its W1 into P2.6-W1a and P2.6-W1b; ran after P2.5-W2).** The item held three
  passes of the size this phase has used: the children view and the five array-and-index witnesses
  with their universes and evidence (W1a, DONE as `202b5090`), the heap array's slot view in the
  shape D35 settles (W1b, DONE as `69d3473b`), and the heap derived on the general walk, with its
  randomized agreement, its specialization record and its A/B arm (W2, DONE as `b8c5a3e6`). W1a ran
  after P2.5-W2; W2 ran after W1a, whose heap successor witness it walks over; W1b waited on D35 and
  gated nothing, so it stayed in the order as its own item and its three passes are now complete. Its
  why is unchanged:
  - Why: §13.7 answers that `SegmentTree`, `FenwickTree`, `RangeFenwickTree` and `Heap` are array +
    index-arithmetic representations whose node is an index into their own storage, so none can
    carry a `TChildren` witness while the engines require `TNode : class`. P2.2 gave a topology a
    value that carries its context and P2.3 made an index a dense identity, which is exactly the
    revision §21.9 records: an index under a topology that carries its storage is a node identity
    distinct from that storage, so §13.9's first test now passes for these structures. The two
    implicit trees `FenwickIndex` steps through, the heap array's complete tree, the segment tree's
    arena and a parent array are the five witnesses. Re-deriving one hand-written recursion on the
    general engines proves the identity is not merely declarable, and the cheapest is the heap
    array's sift.

- **P2.6-W1a The five array-and-index witnesses — DONE (2026-12-04; first of P2.6's three
  passes; ran after P2.5-W2).**
  - Why: the five identities are declarable today but no view states them, so no engine can walk an
    array-and-index structure and each structure's own recursion is the only traversal. This pass
    adds the one children view and the five witnesses with their universes, and holds each to
    P2.5's tree suite and P2.3's universe laws by showing a general walk or fold reaches exactly the
    nodes, in the same order, its structure's recursion does. Re-deriving a structure's own
    recursion on the general engines is W2's, with the heap array's sift as the cheapest; the heap
    array's slot view is W1b's, in the shape D35 settles.
  - Change:
    - `OffsetChildren` in `DataStructures/Graph/Contracts/Ordering/`: a readonly `IChildren<int>`
      over a flat `int[]` at an offset and a count, no allocation per call; the one children view
      every array-and-index witness returns, built once at construction.
    - `DataStructures/Graph/Dags/Trees/Arrays/` (new folder), each a readonly struct carrying the
      storage or layout its indices are identities under (P2.4's sentence that "`HeapArray` becomes
      a tree witness" is read as a struct witness over `HeapArray`, since P2.3's decision that every
      capability witness is a struct governs the class):
      - `HeapArraySuccessors<Element>` — internal `ITreeSuccessors<int, OffsetChildren>` over
        `HeapArray<Element>` (the storage is internal, so the witness is too; the tests see it
        through IVT): children `2i + 1` then `2i + 2` below `Count`. `HeapArrayVertices` is its
        `IDenseVertices<int>` (`Count` vertices, `VertexAt`/`IndexOf` the identity). The heap
        array's slot view, `HeapArraySlots`, is P2.6-W1b's, in the shape D35 settles.
      - `ParentArraySuccessors` — public `ITreeSuccessors<int, OffsetChildren>` over a parent array
        (`IReadOnlyList<int>`), validated at construction exactly as P2.5's row requires (one root,
        in-range entries, every id reaching the root), carrying the children table built once by
        scanning; `ParentArrayVertices` is its dense universe over `0..n-1`.
      - `SegmentTreeSuccessors` — public `ITreeSuccessors<int, OffsetChildren>` constructed from a
        leaf count, carrying the arena layout computed once (which node indices are live and each
        live node's two child indices where its range splits); its `SegmentTreeVertices` is the
        `IDenseVertices<int>` that ranks the live arena indices, built the way `GridVertices` ranks
        open cells, so `VertexAt`/`IndexOf` never scan.
      - `FenwickUpdateTreeSuccessors` and `FenwickQueryTreeSuccessors` — public
        `ITreeSuccessors<int, OffsetChildren>` constructed from a size `n`, carrying each position's
        children built once. Vertices are the Fenwick positions `1..n`; a position whose step lands
        outside (past `n` for the update tree, at `0` for the query tree) is a root, so each tree is
        a forest and unique ancestry holds within each component. `FenwickVertices` is their dense
        universe (`Count = n`, `VertexAt(k) = k + 1`, `IndexOf(p) = p - 1`).
        `RangeFenwickTree` needs no witness of its own: it is `FenwickTree` over a product group, so
        these two instantiate for its element type.
    - The tree tier's per-witness row (P2.5's §13.7 paragraph) gains these five witnesses and their
      mechanism; §13.7's array-tree answer, §13.9's first-test paragraph, §13.10's and §13.13's
      witness notes, §13.3's rows and §21.9 if a detail changes are updated with it.
  - Territory: `DataStructures/Graph/Contracts/Ordering/OffsetChildren.cs`;
    `DataStructures/Graph/Dags/Trees/Arrays/**`;
    `DSAExperimentation.Tests/DataStructures/Graph/Dags/Trees/Arrays/**` and the tree-tier contract
    tests; `DSAExperimentation.Benchmarks/StrategySwaps/` for `ArrayTreeWalkBenchmarks`;
    `ARCHITECTURE.md` §13.3, §13.7, §13.9, §13.10, §13.13, §21.9 if a detail changes; this item.
  - Done when:
    - the children view and all five witnesses exist, each passing P2.5's tree suite and, where it
      has one, P2.3's universe laws through a fixture;
    - a walk or fold over each witness enumerates exactly the node set, and in the same order, the
      structure's own recursion visits on a fixture: the segment tree's arena for `TreeFold` with its
      monoid algebra matches `SegmentTreeBuild`'s output, the two Fenwick walks visit the nodes their
      loops visit, and the parent-array witness agrees with `ParentArrayTree.Build` plus
      `RootedTreeTopology`;
    - `ParentArraySuccessors` rejects a cyclic, second-root or unreachable array at construction;
    - `ArrayTreeWalkBenchmarks` is added under `StrategySwaps` and named in "Measurement pending
      (phase 2)";
    - every existing test passes unchanged; gate PASS; lint clean.
  - Must not:
    - move `SegmentTree`, `FenwickTree`, `RangeFenwickTree` or `Heap` out of their folders, make
      `HeapArray` public, or change any of their public members or behavior;
    - give the structures themselves the topology contracts: the witness is a struct that carries
      the storage, as P2.3's decision requires, never the class;
    - add `HeapByTopology` or any other derivation of a structure's recursion on the general
      engines: that is P2.6-W2's;
    - box a vertex, a children view or a universe, or allocate per `GetChildren` call;
    - change a solution, a benchmark's problem arms, the catalog or the harness; make a timing claim
      before the phase measurement.
  - Proof: swap `SegmentTreeSuccessors`' two child slots and its agreement test must fail; give an
    unused arena slot a rank in `SegmentTreeVertices`, or mis-map `FenwickVertices.IndexOf`, and the
    bijection test must fail; make `FenwickQueryTreeSuccessors` treat a step landing at `0` as a
    child and the walk-agreement test must fail, since the walk then leaves the `1..n` vertex set.

- **P2.6-W1b The heap array's slot view in D35's shape — DONE (2026-12-04; second of P2.6's
  three passes; ran after P2.6-W1a and, as D35 settled, after P2.6-W2 had landed; it gated
  nothing, so P2.7's arm passes ran without it and the phase's measurement runs without it).**
  `HeapArraySlots<Element>` in
  `DataStructures/Graph/Dags/Trees/Arrays/` is the read-only `IChildSlots<int>` over
  `HeapArray<Element>`: constructed from the storage and the node's position, slot 0 the
  `2i + 1` position and slot 1 the `2i + 2` position, present while that position is below
  `Count`, with presence stated by `HasChildIn` beside the value; an absent slot answers its
  arithmetic position, which is past `Count` and so is never read. It implements the read contract
  alone, as D35's option (a) records — an implicit array tree's slots are arithmetic and cannot be
  emptied, so `IMutableChildSlots`' second implementation waits for a structure whose slots can be
  cleared. `HeapArraySlotsTests` holds the slot law: the root's two children in slot order, a
  left-only node's child at slot 0, a leaf reporting no child and no phantom child through
  `ChildSlotsChildren`, a branch compacting slot 0 before slot 1, and a slot outside the two
  throwing; ARCHITECTURE §13.7 names the mechanism beside the five successor witnesses. The proof
  reproduced: answering the boundary position as present (`<= Count`) failed
  `HasChildIn_ALeaf_ReportsNoChild` and `ChildIn_ALeftOnlyNode_KeepsItsChildInSlotZero`, and the
  file was restored byte-identically. No benchmark class is added: the view reads only `Count`, so
  it is not timed code, and its walk is `ArrayTreeWalkBenchmarks`', already pending.
  - Why: P2.4's decision names a second implementation of its child-slot contract, the heap array's
    slots, and P2.6-W1a's evidence is incomplete without it. D35 records that
    `IChildSlots<TVertex>` promises a missing child as null while `TVertex?` for a dense `int`
    vertex is `int`, so no slot view over the heap array can state an empty slot until the owner
    settles the contract's shape. This pass builds that one view in the settled shape; it changes
    no other witness and decides nothing D35 leaves open.
  - Change:
    - `HeapArraySlots` in `DataStructures/Graph/Dags/Trees/Arrays/`: P2.4's child-slot contract in
      the shape D35 settles, over `HeapArray<Element>`'s storage — `ChildIn` reads each slot below
      `Count`. Under D35's recommendation (a) it adds the presence answer beside the read and
      implements the read contract alone, because an implicit array tree's slots are arithmetic and
      cannot be emptied, so `SetChildIn` and the `IMutableChildSlots` implementation P2.4's decision
      names wait for a structure whose slots can be cleared.
    - ARCHITECTURE §13.7's per-witness paragraph names the heap array's slot mechanism beside the
      five successor witnesses; §21.9 is updated if a detail changes.
  - Territory: `DataStructures/Graph/Dags/Trees/Arrays/HeapArraySlots.cs`;
    `DataStructures/Graph/Contracts/Topologies/IChildSlots.cs` and `IMutableChildSlots.cs` only as
    D35 settles them; `DSAExperimentation.Tests/DataStructures/Graph/Dags/Trees/Arrays/**`;
    `ARCHITECTURE.md` §13.7, §21.9 if a detail changes; this item.
  - Done when:
    - `HeapArraySlots` passes P2.4's slot law in the shape D35 settles (presence beside the read,
      the write member only if D35 permits one), including a leaf reporting no child;
    - the slot mechanism is stated in ARCHITECTURE §13.7 and exercised by a test;
    - every existing test passes unchanged; gate PASS; lint clean.
  - Must not:
    - decide D35 or add a member D35 does not settle: the contract change is the owner's;
    - build the general-walk heap (P2.6-W2) or touch W1a's witnesses beyond consuming
      `HeapArraySuccessors`' storage;
    - box a vertex, a slot or a children view, or allocate per call;
    - change a solution, a benchmark's problem arms, the catalog or the harness, or claim a cost no
      benchmark measured.
  - Proof: make the view report a child for a leaf position and the slot law's leaf test must fail;
    the absence test is the one D35's settled shape provides.

- **P2.6-W2 The heap on the general walk — DONE (2026-12-04; third of P2.6's three passes;
  ran after P2.6-W1a; landed in `Algorithms/Sifting/`, since composing an `Algorithms/` engine moves
  the type up to that tier by §13.5's override).**
  - Why: a witness that only enumerates the node set shows the identity is declarable, not that it
    carries an algorithm. Re-deriving one hand-written recursion on the general engines proves the
    latter, and the cheapest is the heap array's sift: `Heap`'s `SiftUp`/`SiftDown` are the array's
    own arithmetic, and the general top-down walk over the heap's child relation should reproduce
    them with the same answers, so the two can be held side by side and compared by measurement.
    Both remain, as the A/B's arms.
  - Change:
    - `HeapByTopology<Element, TOrder>` in `Algorithms/Sifting/` (the item's original
      `DataStructures/Heap/` path contradicts §13.5's tier override, which moves a type that composes
      an `Algorithms/` engine up to `Algorithms/`; filed the same way as `HammingDistances` and
      `CompressedCoordinates`): a public sealed class with
      `Heap`'s public surface (`Count`, `Push`, `TryPeek`, `TryPop`) whose sift is the general
      engine's, derived over W1a's `HeapArraySuccessors`/`HeapArrayVertices` for the child relation
      (so removing the witness's `ITreeSuccessors` stops it compiling). `Push` appends and sifts up
      as a `TopDownWalk` from the new index over a path topology whose successor is the parent while
      the node outranks it; `TryPop` swaps the root with the last element, removes it, and sifts
      down as a `TopDownWalk` over a path topology whose successor is the highest-priority child
      while it outranks the node. Each step's `Descend` hook swaps the two positions, and the child
      is chosen before the walk enters it, so the path is exactly `SiftUp`/`SiftDown`'s. `Heap`
      keeps its hand-written `SiftUp`/`SiftDown` unchanged and beside it; its specialization
      record, in ARCHITECTURE §13.7, says the general top-down rule is specialized to the array's
      arithmetic, and the A/B decides nothing about which exists.
    - The tree tier's per-witness paragraph gains `HeapArray`'s mechanism; §13.7's array-tree
      answer and §13.9's first-test paragraph gain the derived sift; §13.3's rows and §21.9 if a
      detail changes are updated with it.
  - Territory: `Algorithms/Sifting/HeapByTopology.cs` (and no change to `Heap.cs`, `HeapArray.cs`
    or `HeapArrayIndex.cs` beyond a doc comment naming the new witness);
    `DSAExperimentation.Tests/Algorithms/Sifting/**`;
    `DSAExperimentation.Benchmarks/StrategySwaps/` for `HeapSiftBenchmarks`;
    `ARCHITECTURE.md` §13.3, §13.7, §13.9, §13.10, §13.13, §21.9 if a detail changes; this item.
  - Done when:
    - `HeapByTopology` and `Heap` agree after every operation of a randomized `Push`/`TryPop`
      sequence and on the final array; both remain;
    - the specialization record is in ARCHITECTURE §13.7 and `HeapSiftBenchmarks` is added under
      `StrategySwaps` and named in "Measurement pending (phase 2)";
    - every existing test passes unchanged; gate PASS; lint clean.
  - Must not:
    - move `SegmentTree`, `FenwickTree`, `RangeFenwickTree` or `Heap` out of their folders, make
      `HeapArray` public, or change any of their public members or behavior beyond naming the
      witness;
    - remove the hand-written sift, or let the A/B decide which form exists;
    - give `HeapByTopology` a second hand-written sift: its sift is the general engine's;
    - touch W1a's witnesses beyond consuming `HeapArraySuccessors`/`HeapArrayVertices`;
    - box a vertex, a children view or a universe, or allocate per walk step;
    - change a solution, a benchmark's problem arms, the catalog or the harness; make a timing claim
      before the phase measurement.
  - Proof: remove `ITreeSuccessors` from `HeapArraySuccessors` and the derived heap must stop
    compiling; `HeapByTopology` and `Heap` agree on the randomized fixture, and the A/B row is the
    phase measurement's.

- **P2.7-W1 The consumer arms — DONE (2026-12-04; split 2026-12-04 into P2.7-W1a, P2.7-W1b
  and P2.7-W1c, its W1c into P2.7-W1d, P2.7-W1e and P2.7-W1f, and its W1a into P2.7-W1g,
  P2.7-W1h and P2.7-W1i; ran after P2.6).** The item held seven passes of the size this phase has
  used: the library-level consumers in three — the grid search (W1g), Hamming (W1h) and the state
  graphs (W1i) against their reference-node witnesses; the three consumers P2.4 recorded as the
  evidence of need, over `ReversedSuccessors` (W1b); and the solutions that build a node per cell
  or per state, each its own candidate, in three passes — the unit-weight grid solutions (W1d), the
  cost-bearing grid solutions (W1e), and the candidates that stay on the reference node with their
  reasons (W1f). W1g, W1h and W1i ran after P2.6-W2; W1g owns the value-vertex
  `BreadthFirstDistances` overloads all three arms search through (measured 2026-12-04: only W1g's
  territory names that file, and the early-stopping `To` algebra is private to it), so W1h and W1i
  run after W1g and may run concurrently with each other; W1b and W1d to W1f are placed after W1g
  to W1i, with whose arms they share the benchmark project and the pending list; W1b, W1d and W1f
  began before that order's later passes landed, each with its run order and the reason recorded
  in its heading and in "L12 loop decisions".
  **All seven passes landed:** W1g as `77730dd7`, W1h as `49ecf346` (the stale-base copy
  `1b6576be` was not reapplied; `219b8cc2` records why), W1i as `003349a2`, W1b as `3a2eab03`
  with its arm form repaired against the code by `d9de4ad9`, W1d as `da391dc5`, W1e as
  `637bd130`, and W1f as `52453c17`, a docs-only pass that recorded its eight drops; the
  grouping item W1c closed as `bd178080`. Checked at HEAD `e1ffa151`: the library witnesses
  (`BreadthFirstDistances`' three universe overloads, the Hamming value types, the state-space
  successors and vertices), the arms' solution strategies and the benchmark classes the
  pending list names are present; the 164 scoped library tests and the 99 tests of the twelve
  touched solution folders pass; `CatalogCaseTests` passes all 2,252 case runs; and the catalog
  holds its 1,105 classes. W1a and W1c are the grouping items their splits replaced; no arm moved
  a shipped consumer's default path, its tests or its answers, and each waits in "Measurement
  pending (phase 2)". P2.7-W2 awaits the phase's measurement pass, so the parent closes here with
  the arms built, not with a selection.
  - Why: P2.4 gave the instance, weighted, universe and predecessor capabilities and P2.3 the dense
    identity, but no consumer has moved, because §21.5's rule is that a move follows evidence: a
    consumer moves only where an experiment shows a strict gain, behind the correctness tests it
    already has. No measurement happens while an area is still being refactored, and a normal
    implementation pass may not run BenchmarkDotNet, so the arms are built here as additive code,
    the phase's measurement pass times them with the pending items, and P2.7-W2 selects. The
    reference-node witness is the control: it stays, and keeping it is a recorded result rather
    than a gap.
  - Why the split: the one-pass item's last candidate group is "each solution that builds a node per
    cell or per state" — P2.2 counted 108 references to the two node types in 28 solution files —
    beside three library graph families and three predecessor consumers, so its size is set by the
    solution count rather than by one pass. The three parts are green on their own: W1a touches no
    solution, W1b adds only the predecessor arms, and W1c adds one arm per solution, each held to
    its consumer's existing tests.
  - Why the second split: W1a's three candidates are three mechanisms in three folders — a value
    grid, a value vertex over the Hamming graph and an `IStateSpace`-derived successor with its
    universe — each with its own structures, algorithms, tests and benchmark arm, so as one pass
    it is three of this phase's. None touches a solution — W1g the grid search, W1h Hamming and
    W1i the state graphs, each held to its own consumers' answers — and each is green once the
    value-vertex distance overloads exist, which W1g adds.

- **P2.7-W1g The grid-search arm — DONE (2026-12-04; first of P2.7-W1's seven passes; split
  out of P2.7-W1a on 2026-12-04; ran after P2.6-W2; owns the value-vertex `BreadthFirstDistances`
  overloads W1h and W1i consume).**
  - Why: the grid search is where a value vertex carrying the board and a dense universe replace a
    `GridNode` per cell and the dictionary of nodes a breadth-first walk keeps, and it already has
    its reference-node consumer and correctness tests, so an arm can be added beside it and held
    to the same answers without moving a shipped path. No measurement happens while an area is
    still being refactored, so the arm is additive code and the phase's measurement pass times it.
  - Change:
    - Add the new-contract arm beside `GridShortestPath` and `BreadthFirstDistances`' grid path,
      unchanged: a strategy that runs the same search over P2.2's `GridCell`/`GridSuccessors` and
      P2.3's `GridVertices`, against `GridNode`/`GridTopology`, held to the consumers' current
      answers. The arm's form is committed here, read from the code at HEAD `9fd24b3a` (2026-12-04),
      because three arms search through it and the item otherwise leaves the public surface to the
      implementer:
      - `BreadthFirstDistances` gains the value-vertex universe overloads beside its reference-node
        forms, each one body with its reference form through `Reduce.Graph`/`GraphFromAll`'s
        universe overloads and `DenseVisitGuard` (P2.3): `From<TSuccessors, TVertices, TVertex,
        TChildren>(TSuccessors successors, TVertices vertices, TVertex root)` answering the same
        `Dictionary<TVertex, int>`, `FromAll<...>(TSuccessors successors, TVertices vertices,
        IEnumerable<TVertex> roots)` answering the same, and `To<...>(TSuccessors successors,
        TVertices vertices, TVertex root, TVertex target)` answering the same `int?` through the
        existing private `DistanceToTarget` algebra. Every vertex the caller names as a root must
        be a vertex of the universe, since `DenseVisitGuard` indexes by rank, and the overloads'
        docs state it; the reference-node overloads keep their bodies and answers.
      - `GridShortestPath.Distance(Grid grid, GridCell start, GridCell target)` — the grid's
        value-vertex specialization over `new GridSuccessors(grid)` and `new GridVertices(grid)`,
        forwarding to the universe `To` beside the reference-node `Distance<TNodes>`. A start the
        universe does not rank — a wall or an off-board cell — is answered as the reference path
        answers it, 0 when the two cells are equal and null otherwise, since the guard cannot be
        entered at rank -1.
    - The tests share the consumers' cases. `GridShortestPathTests` gains a partial part asserting
      the same three answers over `GridCell` on the same two boards, and `BreadthFirstDistancesTests`
      gains cases over a grid's value vertices for `From` and `To`. It holds no grid case today, so
      the test set this item first named there did not exist; the existing methods of both classes
      stay unchanged.
    - `GridShortestPathBenchmarks` under `StrategySwaps` times the reference-node `Distance<TNodes>`
      and the value-vertex `Distance(Grid, GridCell, GridCell)` on the same boards, each built
      outside the timed region, and is named in "Measurement pending (phase 2)" by this pass, which
      changes no shipped consumer's default path.
    - The reference-node witness `GridNode`/`GridTopology` and its consumer are not candidates and
      do not move in any pass.
  - Territory: `Algorithms/ShortestPaths/Grids/**` and
    `Algorithms/ShortestPaths/BreadthFirstDistances.cs` (the arm only), `DataStructures/Graph/Grids/**`
    only where the arm needs the existing value types' call shape, the grid tests and
    `DSAExperimentation.Tests/Algorithms/ShortestPaths/BreadthFirstDistancesTests.cs` for the arm's
    cases, `DSAExperimentation.Benchmarks/StrategySwaps/` and the generated problem benchmark classes
    the arm extends, `ARCHITECTURE.md` §13.7's witness rows and §13.3 if a row changes, this item.
  - Done when:
    - the arm exists: the three universe overloads answer what their reference forms answer on the
      same fixtures (`BreadthFirstDistancesTests`' new cases and the grid's `From`), and the grid's
      value-vertex `Distance` answers the three `GridShortestPathTests` cases on the same two boards;
    - the pending list names every class the arm adds or extends;
    - no shipped consumer's default path changed, and the catalog still holds its 1,105 classes;
    - gate PASS; lint clean.
  - Must not:
    - change a shipped consumer's default path (that is W2), a problem's semantics, a recorded
      output, a strategy, an existing public member's behavior or signature, or an existing test;
      adding the universe overloads and the grid overload beside the reference forms is the arm, as
      P2.4-W2 added the instance overloads beside the static ones;
    - remove the reference-node witness or move its consumer;
    - build the Hamming arm (W1h), the state-graph arm (W1i), the predecessor arms (W1b) or a
      solution's node-per-cell arm (W1d to W1f);
    - run BenchmarkDotNet or claim a cost: the phase's measurement pass alone measures.
  - Proof: the arm returns what `GridShortestPath` and `BreadthFirstDistances` returned on their
    tests before the arm existed; a candidate whose arm cannot share its consumer's test is dropped
    with the reason recorded in this item. Make the arm's `Grid` leave one wall passable and the
    shared answer test must fail; rank two cells the same in the arm's universe and the grid
    agreement test must fail, since the dense guard would skip one of them.

- **P2.7-W1h The Hamming arm — DONE (2026-12-04; second of P2.7-W1's seven passes; split
  out of P2.7-W1a on 2026-12-04; runs after P2.6-W2 and P2.7-W1g, whose value-vertex distance
  overloads its `To` and generated-mutation arms consume, committed 2026-12-04).**
  - Why: `HammingGraph`, `HammingSearch` and `HammingDistances` are where a value vertex carrying
    the graph (the string or its index) replaces a `HammingNode` per string, and each already has
    its reference-node consumer and correctness tests, so an arm can be added beside them and held
    to the same answers without moving a shipped path. No measurement happens while an area is
    still being refactored, so the arm is additive code and the phase's measurement pass times it.
  - Change:
    - Add the new-contract arm beside `HammingGraph`, `HammingSearch` and `HammingDistances`,
      unchanged: a strategy whose vertex is the value the graph carries (the string), presented
      through P2.2's successor contract with a universe over the graph's values, answering through
      the value-vertex `BreadthFirstDistances` overloads P2.7-W1g adds (the early-stopping `To`
      among them), and held to the consumers' current answers (`HammingGraphTests`, `HammingSearchTests`,
      `HammingTopologyTests` and `HammingDistancesTests`) so the two answer the same on every case.
      `HammingGraph` exposes neither its values nor a value-indexed adjacency — its edges live as
      each `HammingNode`'s public `Neighbors` — so the graph-following arm's value representation is
      built once, outside any timed region, from the values its caller supplies and the reference
      graph's `TryGetNode` and `Neighbors`, which stay one source for the wiring, while the
      generated-mutation arm's successors are the mutations `HammingGraph.OneCharacterMutations`
      yields, filtered by the allowed set as `HammingSearch` does; `HammingGraph`, `HammingNode` and
      `HammingTopology` do not change.
      The reference-node `HammingNode`/`HammingTopology` and its consumer are not candidates and do
      not move in any pass.
    - Every benchmark class the arm adds or extends is named in "Measurement pending (phase 2)" by
      this pass, which changes no shipped consumer's default path.
  - Territory: `DataStructures/Graph/Hamming/**`, `Algorithms/ShortestPaths/Hamming/**`, the
    Hamming tests, `DSAExperimentation.Benchmarks/StrategySwaps/` and the generated problem
    benchmark classes the arm extends, `ARCHITECTURE.md` §13.7's witness rows and §13.3 if a row
    changes, this item.
  - Done when:
    - the arm exists, shares the consumers' current tests and the same answers;
    - the pending list names every class the arm adds or extends;
    - no shipped consumer's default path changed, and the catalog still holds its 1,105 classes;
    - gate PASS; lint clean.
  - Must not:
    - change a shipped consumer's default path (that is W2), a problem's semantics, a recorded
      output, a strategy, an existing public member's behavior or signature, or an existing test;
      the arm is added beside them, as P2.4-W2 added the instance overloads beside the static ones;
    - remove the reference-node witness or move its consumer;
    - build the grid arm (W1g), the state-graph arm (W1i), the predecessor arms (W1b) or a
      solution's node-per-cell arm (W1d to W1f);
    - run BenchmarkDotNet or claim a cost: the phase's measurement pass alone measures.
  - Proof: the arm returns what `HammingSearch` and `HammingDistances` returned on their tests
    before the arm existed; a candidate whose arm cannot share its consumer's test is dropped with
    the reason recorded in this item. Make the arm's successor value drop one graph edge and the
    shared answer test must fail.

- **P2.7-W1i The state-graph arm — DONE (2026-12-04; third of P2.7-W1's seven passes; split
  out of P2.7-W1a on 2026-12-04; ran after P2.6-W2 and P2.7-W1g, whose value-vertex distance
  overloads its `From` and `To` arms consume).**
  - Why: `StateGraph<TState>.Build` makes a `StateNode` per kept state and joins them through a
    `HashMap`, and `StateTopology` exposes a node's successor list; an `IStateSpace`-derived
    successor and a universe over the state value present the same relation with no node per state
    and no per-state successor list, the space's successors written into one buffer, and the state
    graphs already have their reference-node consumer and correctness tests, so an arm can be added
    beside them and held to the same answers without moving a shipped path. The universe is dense
    over the kept states, but the space numbers them without naming a state's index, so the arm's
    rank table is built once and a visited vertex's rank is one lookup: the arm saves the node per
    state, the per-state successor list and the graph build, and the measurement decides whether
    that pays. No measurement happens while an area is still being refactored, so the arm is
    additive code and the phase's measurement pass times it.
  - Change:
    - Add the new-contract arm beside `StateGraph`, `StateTopology` and their consumers,
      unchanged: a strategy whose `IStateSpace`-derived successor writes a state's successors into
      the one buffer the space sizes, with a dense universe over the kept states, answering through
      the value-vertex `BreadthFirstDistances` overloads P2.7-W1g adds, and held to the consumers'
      current answers (`StateGraphTests`, `StateTopologyTests` and the Domain tests that configure a
      state space) so the two answer the same on every case. Its rank table over the kept states is
      built once, outside the timed region, from the space's own numbering and the filter; the
      reference-node `StateNode` and its `HashMap` are not candidates and do not move in any pass.
    - Every benchmark class the arm adds or extends is named in "Measurement pending (phase 2)" by
      this pass, which changes no shipped consumer's default path.
  - Territory: `DataStructures/Graph/States/**`, `Algorithms/Connectivity/**` and
    `Algorithms/MinimumSpanningTrees/**` where a state-graph consumer calls them, `Domain`'s
    state-space models only where a state-graph arm needs their call shape, the tests of the
    candidate, `DSAExperimentation.Benchmarks/StrategySwaps/` and the generated problem benchmark
    classes the arm extends, `ARCHITECTURE.md` §13.7's witness rows and §13.3 if a row changes,
    this item.
  - Done when:
    - the arm exists, shares the consumers' current tests and the same answers;
    - the pending list names every class the arm adds or extends;
    - no shipped consumer's default path changed, and the catalog still holds its 1,105 classes;
    - gate PASS; lint clean.
  - Must not:
    - change a shipped consumer's default path (that is W2), a problem's semantics, a recorded
      output, a strategy, an existing public member's behavior or signature, or an existing test;
      the arm is added beside them, as P2.4-W2 added the instance overloads beside the static ones;
    - remove the reference-node `StateNode`, `StateGraph` or `StateTopology`, or move their
      consumers;
    - build the grid arm (W1g), the Hamming arm (W1h), the predecessor arms (W1b) or a solution's
      node-per-cell arm (W1d to W1f);
    - run BenchmarkDotNet or claim a cost: the phase's measurement pass alone measures.
  - Proof: the arm returns what `StateGraph.Build` and `StateTopology` returned on the consumers'
    tests; a candidate whose arm cannot share its consumer's test is dropped with the reason
    recorded in this item. Rank two kept states the same in the arm's universe and the shared
    answer test must fail.

- **P2.7-W1b The predecessor arms — DONE (2026-12-04; fourth of P2.7-W1's seven passes; ran before
  P2.7-W1h and P2.7-W1i landed because its three arms read only P2.4's landed contracts and share
  no file with either pass — the reason is recorded in "L12 loop decisions").** **Note:** the
  consumers' existing paths stay untouched as the control arms; each new arm is held to its
  consumer's current tests and answers.
  - Why: P2.4-W1's `IPredecessors` and `ReversedSuccessors` exist because three consumers rebuild an
    inverted relation by hand — `RetrogradeAnalysis` lays out every game's predecessor runs in two
    flat arrays before it can work back, LC 2203's `RequiredPathsGraph` builds its whole graph
    twice, once inverted, and LC 2876's `FunctionalGraph` keeps the raw edge array beside its nodes
    because its reverse walk reads it — yet no arm shows what the shared view costs or saves. Each
    consumer gets one beside it, over the same answers, before the phase measures.
  - Change:
    - For each of the three consumers, add the new-contract arm beside the existing consumer,
      unchanged: a strategy or an alternate benchmark arm whose answers come through
      `ReversedSuccessors`, held to the consumer's own cases. None of the three graphs holds an
      `ISuccessors` value or an `IDenseVertices`: LC 2203's `RequiredPathsGraph` holds two
      `WeightedAdjacencyNode<long>[]` orientations, LC 2876's `FunctionalGraph` a
      `(int[] Edges, List<AdjacencyNode> Nodes)` pair, both filled in `Build`, and
      `RetrogradeAnalysis`'s game is an `IGameGraph<TPosition>` whose numbering is
      `PositionCount`/`PositionAt`/`IndexOf`. The arm therefore builds the forward value and the
      dense universe once, outside any timed region, from what the consumer already holds:
      - LC 2876: `StaticGraphSuccessors` over `AdjacencyTopology` as the forward value and a
        solution-local readonly struct over `FunctionalGraph.Nodes` as the universe (`Count` and
        `VertexAt` by position, `IndexOf` by `AdjacencyNode.Id`);
      - LC 2203: `WeightedSuccessorsAsSuccessors` over `StaticWeightedSuccessors` carrying
        `WeightedAdjacencyTopology<long>` as the forward value and a solution-local universe over
        `RequiredPathsGraph.Forward`. `ReversedSuccessors` lays out predecessor vertices only
        (`ListChildren<TVertex>`), and the reverse walk relaxes weighted edges, so the arm reads
        each reversed edge's weight from the forward edge beside the view, or LC 2203 is dropped
        with that reason recorded;
      - `RetrogradeAnalysis`: private nested `ISuccessors<TPosition>` and
        `IDenseVertices<TPosition>` structs in `RetrogradeAnalysis.cs` over the game's own
        numbering and moves, and a public arm beside `Solve` whose new entry point carries the
        `notnull` constraint the two contracts state.
    - The evidence is the consumer's cases: the two solutions' arms are strategies the catalog
      enrolls, so `CatalogCaseTests` runs every case it runs today, and `RetrogradeAnalysis`'s arm
      gains a new partial test part replaying the existing `TokenGraphs` fixtures and their public
      `TheoryData`, every existing test method unchanged (the P2.7-W1g partial-part precedent). A
      consumer whose arm cannot answer those cases is dropped with the reason recorded in this
      item. The existing consumer paths stay untouched and are the control arm.
    - Every benchmark class an arm adds or extends is named in "Measurement pending (phase 2)".
  - Territory: `Algorithms/GameSearch/RetrogradeAnalysis.cs` and its tests; the solution folders
    `MinimumWeightedSubgraphWithTheRequiredPaths/` (LC 2203) and
    `CountVisitedNodesInADirectedGraph/` (LC 2876) and their tests; `Domain`'s games only where
    `RetrogradeAnalysis`'s arm needs their call shape; `DSAExperimentation.Benchmarks/StrategySwaps/`
    and the problem benchmark classes the arms extend; `ARCHITECTURE.md` §13.7's predecessor row and
    §13.3 if a row changes; this item. No `DataStructures/Graph/` file changes: the arm's universes
    and adapters are the private nested types in `RetrogradeAnalysis.cs` and solution-local structs
    in the two solution folders.
  - Done when:
    - each of the three consumers has its arm or a recorded drop reason, and each arm answers what
      its consumer answers on the cases its consumer's tests and the catalog run;
    - the pending list names every class the arms add or extend;
    - no shipped consumer's default path changed, no recorded output changed, and the catalog still
      holds its 1,105 classes;
    - gate PASS; lint clean.
  - Must not:
    - change a shipped consumer's default path (that is W2), a problem's semantics, a recorded
      output, a strategy, a public type or a test;
    - rebuild a predecessor relation in the arm: the reverse view is `ReversedSuccessors`', built
      once over a forward value and dense universe presenting what the consumer already holds;
    - touch W1g to W1i's library arms or W1d to W1f's solution arms;
    - run BenchmarkDotNet or claim a cost: the phase's measurement pass alone measures.
  - Proof: each arm returns what its consumer returned on that consumer's tests before the arm
    existed; make the arm's `ReversedSuccessors` drop one predecessor and its shared answer test
    must fail.
  - Outcome: `RetrogradeAnalysis.SolveByPredecessors` sits beside `Solve` and reads the game's moves
    through `ISuccessors` and its numbered positions through `IDenseVertices`; LC 2876's
    `CountVisitedNodesByReversedSuccessors` reads `ReversedSuccessors` over the existing
    `AdjacencyTopology` and the new `FunctionalVertices`; LC 2203's
    `MinimumWeightByReversedSuccessors` reads it over `ForwardVertices` and
    `RequiredPathsGraph.BuildForward`, with `ReverseWeightedSuccessors` giving the backward view its
    weights from the predecessor's own forward edges. Each arm is enrolled as a catalog strategy (or,
    for `RetrogradeAnalysis`, a sibling entry point) and held to its consumer's tests; the mutation
    proof dropped each vertex's last successor in `ReversedSuccessors` — the `RetrogradeAnalysis`
    arm's take-away and loopy tests, and each solution arm's case test, failed — and the file was
    restored byte for byte.

- **P2.7-W1d The unit-weight grid solution arms — DONE (2026-12-04; fifth of P2.7-W1's seven
  passes and first of P2.7-W1c's three; ran after P2.7-W1g and P2.7-W1h, with P2.7-W1i still in
  flight, since the arms touch no library code and the shared pending list union-merges).**
  - Why: six of P2.2's counted solution folders walk the board itself — every cell a vertex, every
    edge one of the board's steps, nothing else on the edge — so `GridCell`, `GridSuccessors` and
    `GridVertices` replace `GridNode`/`GridTopology` and `NodePerCell`/`NodePerStep` with no other
    change, and the same connectivity, breadth-first or distance engine holds both. The six are
    `NumberOfIslands`, `SurroundedRegions`, `CountIslandsWithTotalValueDivisibleByK`,
    `MatrixCellsInDistanceOrder`, `LastDayWhereYouCanStillCross` and
    `MaximumNumberOfMovesToKillAllPawns`; the last belongs here because `Grid` carries its steps —
    `GridDirections.LShaped` makes a knight board a `Grid` whose steps `GridChildren` and
    `GridSuccessors` both read — which is the generality the value path shows. Each folder keeps
    its existing strategies as the control and is already held by `CatalogCaseTests` to its
    question's cases, so an arm enrols itself by being a strategy method.
  - Change:
    - For each of the six folders, add one strategy to the solution class that builds the board as
      a `Grid` — the problem's passability through the constructor or `Grid.Where` with its
      `IGridCellFilter`, the steps `GridDirections.Orthogonal` or `GridDirections.LShaped` as the
      problem's moves require — and runs the same walk over `GridSuccessors` and `GridVertices`
      with `GridCell` as the vertex. The existing strategies stay untouched.
    - Every benchmark class an arm adds or extends is named in "Measurement pending (phase 2)"; a
      generated `ProblemSolutions` class is regenerated from the solution's strategies, never
      hand-edited.
  - Territory: the six solution folders and their tests,
    `DSAExperimentation.Benchmarks/StrategySwaps/` and the generated problem benchmark classes the
    arms extend, `ARCHITECTURE.md` §13.7's witness rows and §13.3 if a row changes, this item. No
    library type changes.
  - Done when:
    - each of the six has its arm, and each arm answers what its solution answered on every case
      `CatalogCaseTests` runs; a candidate found unarmable is dropped in this item with its reason
      recorded;
    - the pending list names every class the arms add or extend;
    - no shipped solution's default path changed, no problem's semantics or recorded output
      changed, no strategy removed, and the catalog still holds its 1,105 classes;
    - gate PASS; lint clean.
  - Must not:
    - change a shipped solution's default path (that is W2), a problem's semantics, a recorded
      output, a strategy, a public type or a test;
    - add a library type or a general abstraction for one solution's arm: the arm uses the existing
      `GridCell`, `GridSuccessors` and `GridVertices`, and a board a fixed step table cannot carry
      is dropped rather than given a new witness;
    - touch W1g to W1i's library arms, W1b's predecessor arms, W1e's cost-bearing candidates or
      W1f's recorded drops;
    - run BenchmarkDotNet or claim a cost: the phase's measurement pass alone measures.
  - Proof: each arm answers what its solution answered on the catalog cases before the arm
    existed; make an arm's `Grid` leave one wall open in its passability and its shared case must
    fail — on the two all-open boards, `MatrixCellsInDistanceOrder`'s and
    `MaximumNumberOfMovesToKillAllPawns`'s, the mutation is the reverse, blocking an open cell, and
    for the knight board it is giving the square lattice's orthogonal steps in place of
    `GridDirections.LShaped`, since that board has no wall to open.

- **P2.7-W1c The node-per-cell solution arms — DONE (2026-12-04; split the same day into
  P2.7-W1d, P2.7-W1e and P2.7-W1f, which carry the arms; this item records the measured candidate
  inventory and assigns each of the eighteen folders to exactly one of them).** **Committed
  candidate inventory (measured at HEAD `eb7cb0e1`, reconciled with the split at `f4c03dd8`):** the
  item inherited `108` references to `GridNode`/`WeightedGridNode` in `28` solution files, which the
  code does not reproduce — the two library identifiers match 78 lines across 21 solution files as
  whole words, and the substring `GridNode` matches 102 lines across 27 files, the six extra files
  being those of `MinimumCostPathWithAlternatingDirectionsIII` and
  `MinimumNumberOfVisitedCellsInAGrid`, whose own `AlternatingGridNode` and `JumpGridNode` carry the
  name (re-measured at HEAD `d9de4ad9`, 2026-12-04: both figures reproduce). Read by
  the item's own criterion, a solution that builds a node per cell or per state over a graph, the
  candidates divide by the mechanism an arm needs, and each of the three parts carries its own
  list:
  - P2.7-W1d's six unit-weight boards — `CountIslandsWithTotalValueDivisibleByK`,
    `LastDayWhereYouCanStillCross`, `MatrixCellsInDistanceOrder`,
    `MaximumNumberOfMovesToKillAllPawns`, `NumberOfIslands` and `SurroundedRegions` — whose edges
    are the board's own steps;
  - P2.7-W1e's four cost-bearing boards — `FindASafeWalkThroughAGrid`, `FindTheSafestPathInAGrid`,
    `MaximumNumberOfPointsFromGridQueries` and `MinimumObstacleRemovalToReachCorner` — whose weight
    is problem data, read beside the cell through a solution-local `IWeightedSuccessors` arm, which
    adds no library witness;
  - P2.7-W1f's eight recorded drops — `AvailableCapturesForRook`, `ElevatorRequestsI`,
    `FindWinnerOnATicTacToeGame`, `MinimumCostPathWithAlternatingDirectionsIII`,
    `MinimumNumberOfVisitedCellsInAGrid`, `MinimumReverseOperations`, `MinimumTimeVisitingAllPoints`
    and `MinimizeTheMaximumEdgeWeightOfGraph` — four of which name `GridNode`/`WeightedGridNode`
    only in a comment or as a coordinate pair (`AvailableCapturesForRook`, `ElevatorRequestsI`,
    `FindWinnerOnATicTacToeGame` and `MinimumTimeVisitingAllPoints`), the other four each declaring
    a per-cell node type of its own (`AlternatingGridNode`, `JumpGridNode`, `PositionNode` and
    `EdgeWeightNode`).
  The three lists are disjoint and their union is the eighteen folders that build a node per cell
  or per state over a graph. Two grid consumers the token count misses are not candidates:
  `ShortestPathInBinaryMatrix` reaches `GridNode` only through `Grid.NodeAt`/`GridShortestPath`,
  whose library consumer is P2.7-W1g's grid-search arm, and `CatAndMouseII` builds a `Grid` but
  searches variable-length jumps without a per-cell node. The arm's form is the harness's own: a
  public static `<Operation>By<Strategy>` method with the shipped strategies' signature, answer
  notation and any `[RewritesInput]` marker (in place where the solution answers in place) is run
  by `CatalogCaseTests` and becomes an arm of the solution's generated catalog benchmark class
  against its existing `CatalogBaseline` entry, so no harness or comparisons-table change is
  needed.
  - Why: the grid allocations P2.2 counted are in the solutions — nodes per cell or per state, each
    its own candidate — so an arm beside each consumer, held to the same answers, is what the phase
    measurement compares solution by solution. The existing solution paths stay untouched and are
    the control arm. The list is committed here because the figure the item inherited names files
    the criterion excludes and misses per-cell consumers only the code shows; an implementing pass
    would otherwise have to guess the set. The split separates the candidates by the mechanism
    their arm needs, so this item implements nothing: W1d, W1e and W1f carry the arms, and where
    this inventory and a part's list differ the part's list decided it (see "L12 loop decisions",
    2026-12-04).

- **P2.7-W1e The cost-bearing grid solution arms — DONE (2026-12-04; sixth of P2.7-W1's seven
  passes and second of P2.7-W1c's three; runs after P2.7-W1g to P2.7-W1i).**
  - Why: four of P2.2's counted solution folders walk a board whose weight is problem data rather
    than the board's step, and today each hand-wires `WeightedGridNode` edges or reads a `GridNode`
    with the cost beside it: `MinimumObstacleRemovalToReachCorner` and `FindASafeWalkThroughAGrid`
    charge a cell's own cost, `FindTheSafestPathInAGrid` maximizes the minimum safeness along a
    path, and `MaximumNumberOfPointsFromGridQueries` gates each walk by a query's threshold. A
    value arm gives the same rule a `GridCell` vertex and the cost read from the board or the
    problem's array beside the successor value, so the phase measurement compares the node-per-cell
    allocation with the value path under the same answers.
  - Change:
    - For each of the four folders, add one strategy that builds the board as a `Grid` (the
      passability the problem states) and runs the same weighted or thresholded search over
      `GridSuccessors`/`GridVertices` with `GridCell`; where the search needs a weighted successor
      value, a solution-local readonly struct implements P2.4's `IWeightedSuccessors` and its edge
      view over the board and the problem's cost data, computing each weight exactly as the
      control does. No library type is added. The existing strategies stay untouched and are the
      control.
    - A candidate whose search state is not the cell — a parity, a remaining set or another
      per-state field — is dropped in this item with its reason recorded; that state is not this
      arm's.
    - Every benchmark class an arm adds or extends is named in "Measurement pending (phase 2)"; a
      generated `ProblemSolutions` class is regenerated from the solution's strategies, never
      hand-edited.
  **Recorded arm forms (built 2026-12-04; every shipped strategy unchanged and the control):**
  - `MinimumObstacleRemovalToReachCorner.MinimumObstaclesByValueGridBellmanFord` and
    `FindASafeWalkThroughAGrid.IsSafeByValueGridBellmanFord` build an all-open `Grid` — the
    problem's obstacle or damage is a cost, not a wall — and answer through
    `BellmanFord.TryComputeDistances` over a solution-local `CellCostSuccessors` (a private
    `IWeightedSuccessors<GridCell, Edges, int>` whose `Edges` reads `cells[target.Row][target.Col]`,
    the destination-cost rule `WireCellCosts` wires) and `GridVertices`. Dijkstra's and A*'s
    instance overloads keep `TVertex : class` (the 2026-12-04 decision), so the value path's
    weighted single-source engine today is Bellman-Ford; the answers are identical for
    non-negative weights, and the difference the measurement sees is algorithmic, not
    representational (ARCHITECTURE 21.5), which W2 must weigh. The walk's weight is read exactly
    as the control's edge is: the arm does not charge the source, and the proof mutating it to do
    so fails two catalog cases (5 against the recorded 6).
  - `FindTheSafestPathInAGrid.MaximumSafenessFactorByValueGridBfs` keeps the composed strategy's
    safeness grid (`ComputeSafenessByRepoQueue`) and runs the baseline's binary search over
    thresholds, each probe a `Grid.Where(size, SafenessFloor)`, a start/target passability guard
    (a root the universe does not rank is never handed to the dense guard), and the value-vertex
    `BreadthFirstDistances.To`. The board is `n` by `n` from the outer length, as every existing
    strategy builds the safeness grid, so a catalog case whose rows are longer than the outer
    length is treated as the square the other strategies treat it as.
  - `MaximumNumberOfPointsFromGridQueries.MaxPointsByValueGridFloodFill` runs the baseline's
    per-query thresholded flood fill, each query a `Grid.Where(size, BelowQuery)` over the grid's
    own `GridSize` and a value-vertex `BreadthFirstDistances.From` from `(0, 0)`, whose count is
    the answer; a start the query does not admit is answered 0 before the guard is entered.
  - No candidate was dropped: every one of the four has its arm and each answers every catalog
    case the catalog judges (the two Bellman-Ford arms judge 59 and 81 cases, the two thresholded
    arms 66 and 97). The arms are enrolled strategies, so the generated
    `<Problem>CatalogBenchmarks` classes are the benchmark classes they extend, and the derived
    relationship index is regenerated for the four new strategies, the four new arms and their
    `uses` rows. No `ARCHITECTURE.md` row changes: no library type or witness is added and §13.3
    and §13.7 name types, not overloads.
  - Territory: the four solution folders and their tests,
    `DSAExperimentation.Benchmarks/StrategySwaps/` and the generated problem benchmark classes the
    arms extend, `ARCHITECTURE.md` §13.7's witness rows and §13.3 if a row changes, this item. No
    library type changes.
  - Done when:
    - each of the four has its arm, and each arm answers what its solution answered on every case
      `CatalogCaseTests` runs; a candidate found unarmable is dropped in this item with its reason
      recorded;
    - the pending list names every class the arms add or extend;
    - no shipped solution's default path changed, no problem's semantics or recorded output
      changed, no strategy removed, and the catalog still holds its 1,105 classes;
    - gate PASS; lint clean.
  - Must not:
    - change a shipped solution's default path (that is W2), a problem's semantics, a recorded
      output, a strategy, a public type or a test;
    - move a cost into a node or let the arm charge an edge the control does not: the arm reads the
      weight from the board or the cost data exactly as the control's edges do;
    - add a library type or a general abstraction for one solution's arm;
    - touch W1g to W1i's library arms, W1b's predecessor arms, W1d's unit-weight candidates or
      W1f's recorded drops;
    - run BenchmarkDotNet or claim a cost: the phase's measurement pass alone measures.
  - Proof: each arm answers what its solution answered on the catalog cases before the arm existed;
    make a cell-cost arm charge the source instead of the destination and its shared case must
    fail.

- **P2.7-W1f The candidates that stay on the reference node — DONE (2026-12-04; seventh of
  P2.7-W1's seven passes and third of P2.7-W1c's three; its text places it after P2.7-W1g to
  P2.7-W1i, and it ran before P2.7-W1h, P2.7-W1i, P2.7-W1b, P2.7-W1d and P2.7-W1e landed because
  its eight drops (re-read at HEAD `50310264`) change no solution, test, benchmark class or
  pending-list entry, W1g's overloads being its only code dependency — the reason is recorded in
  "L12 loop decisions").**
  - Why: the remaining eight folders P2.2's count names build no consumer the grid capabilities
    can arm, and the rule P2.7-W1c stated — a solution whose node carries context the capabilities
    cannot express is dropped with its reason recorded — is what makes that a recorded result
    rather than an omission: `FindWinnerOnATicTacToeGame` and `AvailableCapturesForRook` name
    `Grid` only in a comment and build no node; `MinimumTimeVisitingAllPoints` and
    `ElevatorRequestsI` build `WeightedGridNode` only as a coordinate pair handed to a heuristic and
    walk no graph; `MinimumReverseOperations` walks an implicit 1-D board whose edges depend on a
    sliding window and a banned set; `MinimumNumberOfVisitedCellsInAGrid` walks a jump table whose
    step is a per-cell value rather than a fixed step table; `MinimizeTheMaximumEdgeWeightOfGraph`
    walks a general edge-weighted graph under a per-probe threshold; and
    `MinimumCostPathWithAlternatingDirectionsIII` carries an action parity and the penalty board in
    each state. A value arm over `GridCell`/`GridSuccessors`/`GridVertices` expresses none of them
    without a second witness or a state the cell cannot carry.
  - Change:
    - For each of the eight folders, record in this item the drop and the fact that decides it (no
      node, no graph, a board that is not a `Grid`, a step that is a per-cell value rather than a
      step table, or state beyond the cell). Re-read each candidate before recording: one that
      turns out to be expressible is armed here instead, over the same capabilities and held to
      the same tests, and the commit says so.
    - No solution, test, strategy or benchmark changes are expected: the deliverable is the
      recorded candidate list and its reasons, so W2's selection knows which consumers were never
      in the measurement and why.
    **Recorded drops (re-read at HEAD `50310264`, 2026-12-04; none is armable over the same
    capabilities, so nothing was armed and no solution, test, strategy, benchmark class or
    pending-list entry changes):**
    - `AvailableCapturesForRook` — no node and no graph walk: the comment at
      `AvailableCapturesForRookSolution.cs:13` names `Grid`/`GridNode`/`GridChildren` only to say
      they model pathfinding adjacency and do not fit, and the ray arm advances along
      `ChessPiece.RookRide.Steps` (`:72`) while the square is empty (`:77`), stopping at the first
      non-empty square — a directional cast, not a successor relation.
    - `ElevatorRequestsI` — `WeightedGridNode` is built at `ElevatorRequestsISolution.cs:46` and
      `:51` only as a coordinate pair handed to `ManhattanHeuristic.Estimate` (`:52`); the answer is
      the sum of consecutive absolute differences (`:26`) and no adjacency is walked.
    - `FindWinnerOnATicTacToeGame` — the comment at `FindWinnerOnATicTacToeGameSolution.cs:12`
      states `Grid`/`GridNode` model pathfinding adjacency, not line occupancy; the three strategies
      build no node — `:27` rescans rows, columns and diagonals of an `int[,]` board, `:124` keeps
      running +/-1 tallies and `:172` replays the moves through the positional game's referee.
    - `MinimumCostPathWithAlternatingDirectionsIII` — the state is a cell plus the action parity, so
      one cell is two states whose edge costs differ by the parity: the composed arm's
      `AlternatingGridNode(Row, Col, NextActionIsOdd, Penalty)` (`AlternatingGridNode.cs:13`) is that
      state, and the baseline keeps the same three fields in a tuple with the penalty array passed
      beside it (`MinimumCostPathWithAlternatingDirectionsIIISolution.cs:32-34`); the moves are read
      from `AlternatingGridMoveTable.Moves` at
      `MinimumCostPathWithAlternatingDirectionsIIISolution.cs:82` and costed at `:92-94` for the
      baseline, `AlternatingGridTopology.cs:58-59` for the node arm. `GridCell` and
      `GridSuccessors`' one step relation carry neither the parity nor the penalty.
    - `MinimumNumberOfVisitedCellsInAGrid` — `JumpGridNode` (`JumpGridNode.cs:8`) carries `JumpGrid`
      whose `JumpDistance(int row, int col)` (`JumpGrid.cs:21`) is each cell's own stored value, so
      `JumpGridChildren` enumerates `1..min(JumpDistance, remaining)` rightward and downward
      (`JumpGridChildren.cs:12-29`) rather than reading a fixed step table as `GridSuccessors` does;
      the brute-force arm applies the same bound to a full-axis scan
      (`MinimumNumberOfVisitedCellsInAGridSolution.cs:93-94`).
    - `MinimumReverseOperations` — the board is one-dimensional: `PositionNode(int Position,
      ReversalBoard)` (`PositionNode.cs:16`) over `ReversalBoard(length, windowSize, banned)`
      (`ReversalBoard.cs:13`), and a position's mirrors are the windows covering it —
      `ReversalChildren` enumerates them from the window arithmetic (`ReversalChildren.cs:57-73`)
      while the brute-force arm tests the same identity (`MinimumReverseOperationsSolution.cs:80-94`)
      — which neither the 2-D `Grid` nor a fixed step table expresses.
    - `MinimumTimeVisitingAllPoints` — `WeightedGridNode` is built at
      `MinimumTimeVisitingAllPointsSolution.cs:38-39` only as a coordinate pair for
      `ChebyshevHeuristic.Estimate` (`:41`); the answer sums pairwise Chebyshev distances (`:18`) and
      walks no graph.
    - `MinimizeTheMaximumEdgeWeightOfGraph` — the graph is edge-weighted and general, not a board:
      `EdgeWeightNode(Id, EdgeWeightGraph, MaxWeight)` (`EdgeWeightNode.cs:9`) carries the probe's
      threshold, and feasibility is a reversed-adjacency reachability check under that threshold
      (`MinimizeTheMaximumEdgeWeightOfGraphSolution.cs:33`, `:71`).
  - Territory: this item, and only if a candidate is armed here, that solution folder, its tests
    and the benchmark class its arm extends. No library type changes.
  - Done when:
    - all eight candidates have their reason recorded, or — where a candidate turns out expressible
      — its arm answers what the solution answered on every case `CatalogCaseTests` runs;
    - the catalog still holds its 1,105 classes and every existing test passes;
    - gate PASS; lint clean.
  - Must not:
    - arm a candidate by adding a library type, a witness or a benchmark class;
    - touch a solution, a test or a benchmark unless a candidate is armed here;
    - record a reason that states only the conclusion (such as "state beyond the cell") without
      naming the declaration or the line in the candidate that carries the state.
  - Proof: every candidate P2.2's count names is either armed in W1d/W1e or this item, or recorded
    here with its reason; a reader can point at the declaration in the candidate that makes the arm
    impossible.

- **P2.7-M The phase-2 measurement — SPECIFIED (2026-12-04; the phase's measurement pass, split on
  2026-12-04 into four parts in two methods, then into sub-passes that each fit one pass — one
  class each in M1a and M1b, at most two in M2a and M2b; runs after the seven arm passes and before
  P2.7-W2 and the phase-2 audit; each pass claims `measure-phase-2`).** The preamble's one pass
  times 37 classes three ways — two A/B
  passes and an A/A — and a measured class-run here averages 2 m 16 s (four class-runs of
  `FoldTierBenchmarks` and `BalancedTreeFoldBenchmarks` in 9 m 03 s, 2026-12-04), so 37 classes on
  two sides are about 2 h 48 m and the two passes and the A/A about 8 h (P2.9's three added
  classes, in M2a-7 to M2a-9, bring it to about 9 h), far past the three hours
  one measurement pass may spend before the owner must decide (the threshold the loop's pass
  instructions state; the owner queue's measurement-time entry asks how it relates to the owner's
  one-hour-per-item rule). The
  classes also split by what an A/B can judge: 16 carry only arms that predate the phase, where the
  phase base `514c86d5` holds the old body a change can be read against; 21 carry arms the phase
  added, which no phase-base side has, so that their gain is a ratio inside one class run rather
  than a change between sides. The pass window is shorter than that budget: w4's 2026-12-04
  attempt was ended mid-class after 26 minutes (its `RetrogradeAnalysisBenchmarks` before-side log
  stops without a summary table), and its twelve finished logs put a class side at 80-152 s, so
  M2a's eleven classes are about 40 minutes per `-aa` pass. M2a-7 to M2a-9 add three further
  sub-passes after P2.9, about 54 minutes at an added-arm sub-pass's 18. M2a and M2b therefore run
  two classes to a sub-pass (one for M2a-6), each sub-pass its own two `-aa` passes over its own
  classes. A retarget sub-pass runs three passes — two A/B and the A/A — so at 2 m 16 s a class-run
  one class costs about 13 m 36 s and two would be about 27 minutes plus builds: M1a and M1b
  therefore run one class to a sub-pass; an added-arm sub-pass costs about 18 minutes.
  M2a-1's first attempt on 2026-12-04 could not start: the ended attempt's `F:/build/bdn-ab.lock`
  directory was still there, `bdn-ab` exits 3 on it, and a worker session's permission layer refuses
  `rmdir` on `F:/build`; the owner-queue entry on that stale lock carries the diagnosis and the
  options, and no measurement is recorded for the attempt. A later pass that claimed
  `measure-phase-2` began after 08:51 and retried M2a-1 twice; both attempts exited 3 on the same
  lock, so the lock outlived the attempt that left it and a further pass start. A pass at 10:32 on
  2026-12-04 claimed `measure-phase-2` and its M2a-1 run exited 3 on the same lock at 10:33, before
  `bdn-ab` built or started any class (`runCommand` takes the lock with `Mkdir` before
  `buildSides`), so the lock has now outlived two further pass starts. The sub-pass stays
  unmeasured with that reason until the lock is removed; the lock was clear when the 11:12 pass on
  2026-12-04 started, and that pass measured M2a-1 (its record is below).
  An attempt at 12:20 on 2026-12-04 claimed `measure-phase-2` for M2a-4 and ran its first `-aa`
  pass over `RetrogradeAnalysisBenchmarks` and `CountVisitedNodesInADirectedGraphBenchmarks`; the
  pass harness's ten-minute background-command limit ended it at about 12:30, mid-way through
  `CountVisitedNodesInADirectedGraph`'s after side, and the ended run left `F:/build/bdn-ab.lock`
  behind, so that attempt left no row. An `-aa` run stopped
  mid-class is not an A/A: its `RetrogradeAnalysis` sides measured identical code and its
  `CountVisitedNodesInADirectedGraph` after side has no summary table. The attempt's four logs (one
  truncated) are under `F:/build/loop/scratch/w4/M2a-4/pass1/`; its `RetrogradeAnalysis` sides read
  the candidate 1.7-2.7x its control with 2.9-3.2x the allocation, which is consistent with the
  strict regression a later sub-pass must confirm, never a verdict. M2a-4 re-ran from the clear
  lock the driver restored and is recorded below.
  - Why: the rows these passes produce are the only authority under §21.5 for which consumer
    P2.7-W2 moves and which it keeps, and a measurement that cannot pair an arm measures nothing.
    The 16 retarget classes are the engine, tier, P2.5 and P2.4 entry points whose bodies the phase
    replaced, so only the phase base holds the code they replaced. The 21 added-arm classes hold
    both the candidate and the arm it retargets at HEAD — its control, named by the item that added
    it — so the gain is the candidate's ratio to that control, which one class run measures:
    `bdn-ab` reports every arm's ratio to the class's own baseline, so the candidate's ratio to the
    control is its baseline ratio divided by the control's, read from the two arms' rows in the
    same pass. The control is the baseline arm only in a class that holds the candidate and its
    control alone. `StateSpaceWalkBenchmarks`, `CountVisitedNodesInADirectedGraphBenchmarks`,
    `MinimumWeightedSubgraphWithTheRequiredPathsBenchmarks` and the two predecessor catalog classes
    are not such classes — StateSpaceWalk's `ValueSearch` retargets `ReferenceSearch`, not the
    `ReferenceMap` baseline — and in the generated catalog classes P0.4's baseline is the
    first-declared strategy while the added strategy retargets a composed one, as
    `NumberOfIslands`'s `CountIslandsByCellVertices` retargets `CountIslandsByConnectedComponents`
    while the baseline is `CountIslandsByBreadthFirstSink`, and
    `MatrixCellsInDistanceOrder`'s `AllCellsDistOrderByCellVertices` retargets
    `AllCellsDistOrderByGridBfs` while the baseline is `AllCellsDistOrderByManhattanFormula`.
  - Change:
    - **M1a — the engine-level retargets against `514c86d5`, in nine sub-passes.** One class to a
      sub-pass, M1a-1 to M1a-9: M1a-1 `FoldTierBenchmarks`; M1a-2 `SkewedFoldTierBenchmarks`;
      M1a-3 `BalancedTreeFoldBenchmarks`; M1a-4 `SkewedTreeFoldBenchmarks`; M1a-5
      `ReduceOrderBenchmarks`; M1a-6 `VisitGuardBenchmarks`; M1a-7
      `ConnectedComponentsOrderBenchmarks`; M1a-8
      `NumberOfRestrictedPathsFromFirstToLastNodeBenchmarks`; M1a-9
      `NumberOfWaysToArriveAtDestinationBenchmarks`; all nine in the pending list. In every
      sub-pass run `bdn-ab run -before F:/build/loop/scratch/phase2-base -after <HEAD worktree>
      -build` twice and `bdn-ab run -before F:/build/loop/scratch/phase2-base -aa -build` once over
      its own class, with `-lock F:/build/bdn-ab.lock`; the before side is the owner-created
      checkout of `514c86d5` at `F:/build/loop/scratch/phase2-base` (the owner queue's answered
      entry), whose tree carries no Release output until `-build` compiles it, and `bdn-ab` runs
      `dotnet run -c
      Release --no-build`, so a run without `-build` stops at its first class with no summary
      table (exit 4); `-build` compiles both sides before any class runs, and `-aa` builds its
      one side once. `bdn-ab report -aa <the A/A run> <pass one>` and
      `bdn-ab report -aa <the A/A run> <pass two>` each judge a row's change against the same
      class, parameter set and arm's A/A change, and a row decides only where both A/B passes
      carry the same conclusive direction — a claim from one pass alone is what this item's
      Must-not forbids. Every class predates the phase, so both sides compile and `-build`
      succeeds.
    - **M1b — the algorithm retargets against `514c86d5`, in seven sub-passes.** One class to a
      sub-pass, M1b-1 to M1b-7: M1b-1 `ShortestPathHeuristicBenchmarks`; M1b-2
      `ShortestPathAlgorithmBenchmarks`; M1b-3 `MinCostToConnectAllPointsBenchmarks`; M1b-4
      `MinimizeMaximumComponentCostBenchmarks`; M1b-5 `LongestCycleInAGraphBenchmarks`; M1b-6
      `MaximumEmployeesToBeInvitedToAMeetingBenchmarks`; M1b-7
      `CriticalConnectionsInANetworkBenchmarks`. Each sub-pass runs the same two A/B passes and
      A/A as M1a, over its own class.
    - **M2a — the added library arms at HEAD, in nine sub-passes.** Two independent
      `bdn-ab run -aa -build` passes over the eleven classes whose candidate arms P2.6-W1a,
      P2.6-W2, P2.7-W1g, W1h, W1i and W1b added, two classes to a sub-pass (the tree serves as
      its own before side, and `-build` gives its one side the Release output `--no-build`
      reads): M2a-1
      `HeapSiftBenchmarks` and `ArrayTreeWalkBenchmarks`; M2a-2 `GridShortestPathBenchmarks` and
      `HammingValueDistanceBenchmarks`; M2a-3 `HammingMutationSearchBenchmarks` and
      `StateSpaceWalkBenchmarks`; M2a-4 `RetrogradeAnalysisBenchmarks` and
      `CountVisitedNodesInADirectedGraphBenchmarks`; M2a-5
      `CountVisitedNodesInADirectedGraphCatalogBenchmarks` and
      `MinimumWeightedSubgraphWithTheRequiredPathsBenchmarks`; M2a-6
      `MinimumWeightedSubgraphWithTheRequiredPathsCatalogBenchmarks` alone. M2a-7 to M2a-9 take
      P2.9's six process-independent workloads in the same two-pass `-aa` method, once P2.9 has
      landed and its three added classes are named in the pending list: M2a-7 `WordLadderBenchmarks`
      and `WordLadderIIBenchmarks`; M2a-8 `MinimumGeneticMutationBenchmarks` and
      `HammingValueDistanceBenchmarks`; M2a-9 `HammingMutationSearchBenchmarks` and
      `StateSpaceWalkBenchmarks`. P2.9's comparer changes the hash every one of those classes'
      timed lookups uses, so a row taken before it does not judge the shipped workload: M2a-2's
      `HammingValueDistance` row and M2a-3's `HammingMutationSearch` and `StateSpaceWalk` rows are
      recorded superseded by M2a-8's and M2a-9's, and a selection reads only the superseding row.
      `WordLadder`, `WordLadderII` and `MinimumGeneticMutation` carry no phase candidate, so their
      rows are recorded for the fixed workload's fingerprint and cost, with no moved-or-kept
      verdict. In every sub-pass
      `bdn-ab report <pass one>` and `bdn-ab report <pass two>` give each arm's ratio to the class
      baseline and its own change in that run — each run is itself an A/A, so its change is that
      arm's A/A width — and `bdn-ab report -aa <pass one> <pass two>` judges the second run's rows
      against the first's per-arm changes. A candidate's gain over its control is its baseline
      ratio divided by the control's in the same pass; it is strict when, in both passes, that
      reduction from 1 is larger than the two rows' A/A changes added together — the derived
      ratio's drift is their difference, so their sum bounds it — and the candidate's allocated
      bytes do not exceed the control's.
    - **M2b — the added solution arms at HEAD, in five sub-passes.** The same two passes and
      judgment, each candidate against its control, over the ten generated classes whose new
      strategies W1d's and W1e's solution arms enrol, two classes to a sub-pass: M2b-1
      `NumberOfIslandsCatalogBenchmarks` and
      `SurroundedRegionsCatalogBenchmarks`; M2b-2
      `CountIslandsWithTotalValueDivisibleByKCatalogBenchmarks` and
      `MatrixCellsInDistanceOrderCatalogBenchmarks`; M2b-3
      `LastDayWhereYouCanStillCrossCatalogBenchmarks` and
      `MaximumNumberOfMovesToKillAllPawnsCatalogBenchmarks`; M2b-4
      `MinimumObstacleRemovalToReachCornerCatalogBenchmarks` and
      `FindASafeWalkThroughAGridCatalogBenchmarks`; M2b-5
      `FindTheSafestPathInAGridCatalogBenchmarks` and
      `MaximumNumberOfPointsFromGridQueriesCatalogBenchmarks`.
    - Each sub-pass appends its record to this item: the environment block, the two passes' rows,
      the A/A's widths, and for every candidate arm the moved-or-kept verdict with its own row and
      its control's row, which together decide it, or the reason it was not measured. A part closes
      when all of its sub-passes are recorded, and the item closes when the four parts are. A
      sub-pass neither removes nor moves the owner's before checkout,
      `F:/build/loop/scratch/phase2-base`: the phase-2 audit removes it once M1a and M1b are
      recorded (the owner queue's answered entry), and no scratch or log directory of the
      sub-pass's own is left behind.
    - **Record — M1a-1 `FoldTierBenchmarks` (2026-12-04).** Environment: .NET 10.0.13
      (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402; Windows 11 (10.0.26300.10075). Two A/B
      passes (phase base `514c86d5` vs `69d3473b`) and one A/A, all with `-lock F:/build/bdn-ab.lock`.
      Rows (before -> after, pass 1 / pass 2, each judged against the A/A): `DagTier` 10,000
      655,950 -> 596,200 ns (-27%) / 555,520 -> 681,000 ns (-13%), conclusive in both and the
      same direction -> **kept**; the -27%/-13% are ratio changes, and the row's own times put the
      `TreeTier` baseline about +24% / +41% between sides - its `GraphTier` row agreeing at about
      +24% / +40% - past bdn-ab's 10% `noisy?` mark, which the README and M1a-2's record treat as
      unmeasured, while the arm fell 9% then rose 23% in absolute time, so the ratio gain is the
      baseline's slowdown, not the arm's speed ("L12 loop decisions", 2026-12-04); `GraphTier` 10,000
      810,700 -> 715,200 ns (-29%) / 1,083,770 -> 1,064,900 ns (-30%), inconclusive in both ->
      **kept**; `DagTier` 200,000
      15,840,530 -> 11,967,500 ns (-18%) / 18,784,770 -> 18,758,400 ns (-21%), inconclusive in
      both -> **kept**; `GraphTier` 200,000 18,885,960 -> 15,096,600 ns (-13%) / 25,068,950 ->
      24,144,400 ns (-24%), inconclusive then conclusive, so one pass alone -> **kept**. The
      A/A's own change bounds every row, and no claim rests on a single pass. Logs:
      `F:/build/p27m/M1a-1/`.
    - **Record — M2a-1 `HeapSiftBenchmarks` and `ArrayTreeWalkBenchmarks` (2026-12-04).**
      Environment: .NET 10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402; Windows 11
      (10.0.26300.10075). Two independent `-aa` passes at `83352cc6`, both with `-lock
      F:/build/bdn-ab.lock`; each run is its own A/A, so its change column is that arm's A/A width
      and its ratio is the candidate's cost against its control, which in both classes is the class
      baseline. Rows (pass 1 / pass 2; candidate ratio before -> after, change, control's change):
      `ArrayTreeWalk` 1,000 `ArrayIndices` 0.203 -> 0.202, -1% within error (control `ClassNodes`
      15,060 ns, -3%) / 0.202 -> 0.196, -3% (control 14,693 ns, +1%); 100,000 `ArrayIndices`
      0.187 -> 0.184, -1% within error (control 1,561,943 ns, +2%) / 0.194 -> 0.187, -4% within
      error (control 1,440,268 ns, +4%). `ArrayIndices` allocates 216 B at both sizes in both
      passes; the control allocates 216 B, except 217 B at 100,000 in pass 2.
      `HeapSift` 1,000 `GeneralWalk` 88.3 -> 87.7, -1%, control moved -12% (`noisy?`) / 85.7 ->
      88.3, +3% within error, control moved -4%; 10,000 `GeneralWalk` 227 -> 262, +15% within error
      / 218 -> 241, +10%. The control `HandWritten` reads 15.26 us / 488.94 us (pass 1) and
      14.07 us / 492.91 us (pass 2) and allocates 8.25 KB / 128.34 KB, against `GeneralWalk`'s
      3,080,448 B (364.64x) / 300,851,548 B (2,289.17x). Verdicts: `ArrayIndices` at both sizes is a
      strict gain in both passes — its reduction from 1 (0.80) is an order of magnitude above the
      two rows' summed A/A changes (at most 0.08), and its allocation never exceeds the control's —
      so it is recorded **moved** (P2.7-W2c rewires the shipped call site); `GeneralWalk` at both
      sizes is **kept**: its ratio is 86x to 262x against the hand-written sift (a negative
      reduction from 1) and its allocation is 365x to 2,289x the control's, so no reading could
      make it a gain; pass 1's `HeapSift` 1,000 `noisy?` mark cannot turn that regression into a
      strict gain. The `-aa pass1 pass2` judgment is conclusive on both `ArrayTreeWalk` rows and
      `HeapSift` 1,000, and inconclusive on `HeapSift` 10,000. Logs:
      `F:/build/loop/scratch/w4/M2a-1/pass1/` and `.../pass2/`.
    - **Record — M2a-2 `GridShortestPathBenchmarks` and `HammingValueDistanceBenchmarks`
      (2026-12-04).** Environment: .NET 10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402;
      Windows 11 (10.0.26300.10075); a pinned `Job(IterationCount=15, LaunchCount=1,
      WarmupCount=6)`, its four class-runs' before/after logs carrying `Job-VRZIPO`/`Job-ZHNHBB`,
      `Job-ISCIYL`/`Job-SLAJYN`, `Job-ZKDNBQ`/`Job-CTIOUS` and `Job-UPOIAX`/`Job-QSRDDY`.
      Two independent `-aa` passes at `f9be4cec`, both with `-lock F:/build/bdn-ab.lock`; each run
      is its own A/A, so its change column is that arm's A/A width and its ratio is the candidate's
      cost against its control, which in both classes is the class baseline `ReferenceNode`.
      `GridShortestPath`'s Workload column reads `Size=8; fingerprint d9649c91cf74ff9c` and
      `Size=32; fingerprint 23e29f1b506a8fb2` identically in all four logs. Rows (pass 1 / pass 2;
      candidate ratio before -> after, change, control's move): `GridShortestPath` 8 `ValueVertex`
      0.209 -> 0.228, +9% within error (control 4.796 -> 4.527 us, -6%) / 0.235 -> 0.196, -16%
      within error (control 4.757 -> 5,021 ns, +6%); `GridShortestPath` 32 `ValueVertex` 0.193 ->
      0.204, +6% (control 80.171 -> 82.275 us, +3%) / 0.174 -> 0.187, +7% (control 109.021 ->
      86.480 us, -21%, `noisy?`). `ValueVertex` allocates 1.95 KB / 26.59 KB against the control's
      12.11 KB / 220.95 KB in every pass. Verdicts: `ValueVertex` at both sizes is a strict gain in
      both passes — its reduction from 1 (0.77 and 0.80; 0.77 and 0.81, read from the larger ratio
      of each pair) is above the two rows' summed A/A changes (0.15 and 0.09; 0.22 and 0.28, the
      pass-2 32 row's `noisy?` control included) — and its allocation never exceeds the control's,
      so it is recorded **moved**, and the measured entry point is the shipped
      `GridShortestPath.Distance(Grid, GridCell, GridCell)`; P2.7-W2c moves the consumers now on
      the reference-node `Distance<TNodes>` to it. The gain is representational (a dense rank guard
      and no node per cell), not algorithmic.
      `HammingValueDistance` 200 `ValueVertex` 1.18 -> 1.14, -4% within error (control 6.901 ->
      6.919 us, +0%) / 1.32 -> 1.03, -22% within error (control 5.311 -> 6.457 us, +22%,
      `noisy?`); 2,000 `ValueVertex` 1.13 -> 0.928, -18% within error (control 72.526 -> 94.203 us,
      +30%, `noisy?`) / 1.04 -> 1.15, +10% (control 80.562 -> 68.578 us, -15%, `noisy?`).
      `ValueVertex` allocates 14.2 KB / 142.79 KB against the control's 29.66 KB / 291.4 KB.
      Verdicts: both sizes are **kept** — at 200 the reduction from 1 is negative in pass 1 (-0.14)
      and inside the summed changes in pass 2 (-0.03 against 0.44), and at 2,000 it is 0.07 against
      0.48 in pass 1 and negative in pass 2 — and this class is §21.5's known case: its Workload
      column reads `WordCount=200; const WordLength=6, RandomSeed=127; fingerprint
      b5acf0c2181db6de` before and `...3b6cc787017d5717` after in pass 1, and four still different
      values across the two passes, because `HammingGraph.Build` wires its edges over
      `HashMap.Values` (`HammingGraph.cs:45` when the rows were taken, now `:63`), whose order follows
      `EqualityComparer<string>.Default.GetHashCode` (`HashMap.cs:170-173`), a per-process
      randomized string hash, so each process orders every node's `Neighbors` differently. The
      value set, the edge relation and the answers are the same (the consumers' tests hold), but
      traversal order and cache behaviour are not, so even a ratio under 1 could not move this
      consumer on this evidence; making the fixture deterministic is a later pass's fix, since
      P2.7-M must not change a benchmark's arms. The `-aa pass1 pass2` judgment is conclusive on
      both grid rows and on `HammingValueDistance` 200, and inconclusive on `HammingValueDistance`
      2,000. Logs:
      `F:/build/loop/scratch/w4/M2a-2/pass1/` and `.../pass2/`. **Superseded 2026-12-04 (P2.9):**
      the two `HammingValueDistance` rows above measured the process-dependent prepared state this
      record describes, so no candidate is decided by them; the class was §21.5's known case when
      they were taken, P2.9 gives its `HammingGraph` the `ProcessIndependentStringComparer`, and
      M2a-8's rows, taken after it, are the ones P2.7-W2c reads. The `GridShortestPath` rows are
      unaffected - the grid holds no string hash - and still stand.
    - **Record — M2a-3 `HammingMutationSearchBenchmarks` and `StateSpaceWalkBenchmarks`
      (2026-12-04).** Environment: .NET 10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402;
      Windows 11 (10.0.26300.10075); `Job-GTSYOE(IterationCount=15, LaunchCount=1, WarmupCount=6)`.
      Two independent `-aa` passes at `4c762ed9`, both with `-lock F:/build/bdn-ab.lock`; each run
      is its own A/A, so its change column is that arm's A/A width and its ratio is the arm's cost
      against the class baseline. Both classes are §21.5's known process-dependent workloads —
      `HammingMutationSearchBenchmarks` is D33 (a `Set<string>`'s bucket layout) and
      `StateSpaceWalkBenchmarks` is D34 (a `HashMap`-backed state graph and rank table) — and the
      Workload fingerprint differs between the two sides of every run: `HammingMutationSearch` 200
      reads `2711a46a011d9afe` before and `d0fceb1d0ec82dd8` after in pass 1 and `e1827a339410e07b`
      before and `d40cbc0a77009c58` after in pass 2; 2,000 reads `58d4b92e5d3fe776` /
      `36bdb335efc514ab` in pass 1 and `912c35f982233fd9` / `d06ab376a54b03c7` in pass 2;
      `StateSpaceWalk` reads `2a5b062f55970152` / `2de907178a0604f9` in pass 1 and
      `29ba6fe61b19f211` / `497ebb91e66b3ccb` in pass 2. Rows (pass 1 / pass 2; candidate ratio
      before -> after, change, control's move): `HammingMutationSearch` 200 `ValueVertex` 0.894 ->
      0.819, -8% within error (control `ReferenceSearch` 637.8 -> 681.3 us, +7%) / 0.996 -> 1.000,
      +1% (control 577.0 -> 523.1 us, -9%); 2,000 `ValueVertex` 1.02 -> 0.957, -6% within error
      (control 6,432.0 -> 6,736.1 us, +5%) / 0.973 -> 1.05, +8% within error (control 6,526.0 ->
      6,248.4 us, -4%). `ValueVertex` allocates 1.18 MB / 11.87 MB against the control's 1.17 MB /
      11.71 MB in every pass. `StateSpaceWalk` `ValueMap` 1.69 -> 1.71, +1% within error (its
      control is the class baseline `ReferenceMap`, so the candidate costs 69-71% more) / 1.58 ->
      2.05, +30% within error (58-105% more); `ValueSearch` 1.03 -> 1.15, +12% within error
      (control `ReferenceSearch` 0.673 -> 0.697, so 1.53-1.65x the control) / 1.10 -> 1.16, +5%
      within error (control 0.689 -> 0.755, so 1.54-1.60x). `ValueMap` allocates 3,686.5 KB against
      `ReferenceMap`'s 1,834.02 KB (2.01x) and `ValueSearch` 2,766.22 KB against `ReferenceSearch`'s
      913.99 / 914.23 KB (about 3.03x). Verdicts: `ValueVertex` at both sizes is **kept** — pass 1's
      conservative reduction from 1 is 0.11 at 200 (below the rows' summed A/A changes, 0.15) and
      negative at 2,000, pass 2's is 0.00 at 200 and negative at 2,000, and its allocation exceeds
      the control's — so no reading makes it a gain; `ValueMap` and `ValueSearch` are **kept** as
      strict regressions, 53-105% above their controls in both passes with 2.0x and 3.0x the
      allocation, beyond any A/A width. The `-aa pass1 pass2` judgment is conclusive on
      `HammingMutationSearch` 2,000, `ValueMap` and `ReferenceSearch` and inconclusive on
      `HammingMutationSearch` 200 and `ValueSearch`; no candidate moves. Logs:
      `F:/build/loop/scratch/w4/M2a-3/pass1/` and `.../pass2/`. **Superseded 2026-12-04 (P2.9):**
      every row above measured the process-dependent prepared state this record describes - both
      classes were §21.5's known cases when they were taken, and every Workload fingerprint
      differed between the two sides of each run - so none decides a candidate. P2.9 gives
      `HammingMutationSearch`'s `Set<string>` and `StateSpaceWalk`'s `StateGraph` and rank table the
      `ProcessIndependentStringComparer`, and M2a-9's rows, taken after it, are the ones
      P2.7-W2c reads.
    - **Record — M1a-2 `SkewedFoldTierBenchmarks` (2026-12-04, the owner's session).** Environment:
      .NET 10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402; Windows 11 (10.0.26300.10075);
      BenchmarkDotNet 0.14.0. Two A/B passes, phase base `514c86d5` (`F:/build/loop/scratch/phase2-base`)
      against `59a2216e`, and one A/A of the base, all with `-lock F:/build/bdn-ab.lock`; the
      machine ran no gate or other benchmark meanwhile. The class's baseline arm is `TreeTier`, the
      tree fold, which phase 2 also retargeted, so bdn-ab's ratios mix two changes: the baseline
      itself moved +27% (pass 1) and +60% (pass 2) between sides at `NodeCount=1,000`, and +18% /
      +28% at 3,000, all flagged noisy. By ratio, against
      the A/A, `DagTier` 1000 reads -19% / -32% and `DagTier` 3000 -11% / -22% (conclusive in both
      passes), `GraphTier` 3000 -9% / -31% (conclusive in both), and `GraphTier` 1000 -6% / -30%
      (inconclusive, then conclusive). In absolute time no arm fell in both passes: `DagTier` 1000
      31,208 -> 31,939 ns / 30,760 -> 33,651 ns, `DagTier` 3000 125,320 -> 131,603 ns / 133,670 ->
      133,716 ns, `GraphTier` 1000 52,362 -> 62,691 ns / 48,906 -> 54,822 ns, `GraphTier` 3000
      186,369 -> 199,859 ns / 204,968 -> 180,163 ns. The ratio gains are the baseline's slowdown
      rather than the arms' speed, the one exception being `GraphTier` 3000 in pass 2, where the arm
      itself fell 12% while its baseline rose 28% (it rose 7% in pass 1, so it did not fall in both
      passes); every row is **kept**: none is evidence that a retargeted tier got faster.
      Flagged for M1a-3 and M1a-4, which time the tree tier directly: `TreeTier` 3000 read 19,395 ->
      22,885 ns in pass 1 (+18%), a possible cost of the tree fold's retarget that this class cannot
      judge, because its own baseline is that arm. Logs: `F:/build/p27m/M1a-2r/pass1/`, `.../pass2/`
      and `.../aa/`.
    - **Record — M1a-3 `BalancedTreeFoldBenchmarks` and M1a-4 `SkewedTreeFoldBenchmarks`
      (2026-12-04, the owner's session).** Environment and method as M1a-2's: two A/B passes,
      `514c86d5` against `59a2216e`, and one A/A of the base per class, with `-lock
      F:/build/bdn-ab.lock`. The candidate in each class is `Iterative`; the baseline is `Recursive`,
      the tree fold's recursive body. `Iterative`'s rows: `BalancedTreeFold` 10,000 +19% / -24%,
      conclusive both times but opposite, so **kept**; 200,000 -18% / -15%, inconclusive in both, so
      **kept**; `SkewedTreeFold` 1,000 -36% / -37%, inconclusive in both, so **kept**; 3,000 -26% /
      +37%, conclusive both times but opposite, so **kept**. No `Iterative` row moves. Flagged for
      P2.7-W2a: the baseline `Recursive` itself ran slower after phase 2 in most readings, in
      absolute time — `SkewedTreeFold` +24% / +47% at 1,000 and +37% / +17% at 3,000 (consistent in
      both passes); `BalancedTreeFold` +31% / +3% at 10,000 and +12% / -6% at 200,000. Beside M1a-2's
      `TreeTier` +18%, this suggests the retargeted recursive tree fold costs more than the body it
      replaced. bdn-ab judges only ratios to the baseline, so this is not an A/A-judged claim: the
      selection should confirm it with an A/A on the absolute times, or a class whose baseline the
      phase did not change, before it moves or reverts anything. Logs:
      `F:/build/p27m/M1a-BalancedTreeFold/` and `F:/build/p27m/M1a-SkewedTreeFold/`.
    - **Record — M2a-4 not measured (2026-12-04).** The pass that claimed `measure-phase-2`
      attempted the sub-pass's first of its two `-aa` passes at 13:04 on 2026-12-04, at HEAD
      `773b4f63`
      — `bdn-ab run -before F:/build/loop/trees/w5 -aa -out
      F:/build/loop/scratch/w5/M2a-4/pass1 -project DSAExperimentation.Benchmarks -filter
      '*.{class}Benchmarks.*' -lock F:/build/bdn-ab.lock -build RetrogradeAnalysis
      CountVisitedNodesInADirectedGraph` — and it exited 3 before `buildSides` ("another A/B run
      holds F:/build/bdn-ab.lock"), so it built nothing and started no class and no row exists. The
      lock had been clear when the 11:12 pass started and M2a-1 to M2a-3's runs removed their own,
      but a later attempt at this same sub-pass, started at 12:20 (its build written 12:20:31, logs
      `F:/build/loop/scratch/w4/M2a-4/pass1/`), was ended mid-class: `RetrogradeAnalysis`'s two
      sides (12:22:17, 12:24:19) and `CountVisitedNodesInADirectedGraph-before` (12:27:10) carry
      summary tables, while `CountVisitedNodesInADirectedGraph-after` (last written 12:30:06) does
      not, and no worker's scratch holds a benchmark log newer than 12:30, so the run that left the
      directory is not still writing. The sub-pass stays unmeasured with that reason until the lock
      is removed; this pass made no second attempt because the item's and the shared rule's
      `-lock F:/build/bdn-ab.lock` is the only lock a sub-pass may take. The driver cleared the
      lock, and a later pass measured the sub-pass at `8f93afd5` (the record below).
    - **Record — M1a-5 `ReduceOrderBenchmarks` (2026-12-04).** Environment: .NET 10.0.13
      (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402; Windows 11 (10.0.26300.10075). Two A/B
      passes, phase base `514c86d5` (`F:/build/loop/scratch/phase2-base`) against `917ca92a`, and
      one A/A of the base, all with `-lock F:/build/bdn-ab.lock`; the machine ran no gate or other
      benchmark meanwhile. The class is byte-identical at the phase base and HEAD except P2.1's
      namespace move (`git diff 514c86d5 HEAD` shows only `Graph.Engines.Dags.Trees` becoming
      `Graph.Dags.Trees`), so both sides measured the same arms, parameters and baseline and the row
      reads the retargeted `Reduce.Tree` body. The candidate is `DepthFirst`; `BreadthFirst` is the
      baseline. Rows (before -> after, pass 1 / pass 2, each judged against the A/A): 10,000
      525,400 -> 726,700 ns (+15%, conclusive) / 568,800 -> 521,000 ns (-10%, `within error`,
      inconclusive); 200,000 16,718,200 -> 22,213,800 ns (+24%, `within error`, inconclusive) /
      12,749,200 -> 14,359,500 ns (+34%, `within error`, conclusive). The A/A read 10,000 530,800 ->
      491,400 ns (-10%, `within error`; baseline +3%) and 200,000 11,261,300 -> 19,261,700 ns
      (+26%; baseline +35%, `noisy?`), so at 200,000 identical code read apart almost as far as the
      candidate's change. Verdict: **kept** — no row is conclusive in the same direction in both
      passes (10,000 is conclusive up then inconclusive down, 200,000 inconclusive then conclusive
      up), and the 200,000 A/A moved +26% on identical code; the baseline's own body is retargeted
      and moved +21% and +8% (pass 1), +2% and -16% (pass 2) and +3% and +35% (the A/A)
      between sides, so the ratio mixes two changes, M1a-2's finding. Allocation is flat (pass 1:
      942,080 -> 942,080 B at 10,000 and 17,537,546 -> 17,537,853 B at 200,000, 0.002%; pass 2:
      942,080 -> 942,070 B and 17,538,058 -> 17,537,741 B). Logs:
      `F:/build/loop/scratch/w4/M1a-5/pass1/`, `.../pass2/` and `.../aa/`.
    - **Record — M2a-4 `RetrogradeAnalysisBenchmarks` and
      `CountVisitedNodesInADirectedGraphBenchmarks` (2026-12-04).** Environment: .NET 10.0.13
      (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402; Windows 11 (10.0.26300.10075);
      `Job-GDPMIQ(IterationCount=15, LaunchCount=1, WarmupCount=6)` for `RetrogradeAnalysis` and
      `Job-LCTYNT(IterationCount=15, LaunchCount=1, WarmupCount=6)` for
      `CountVisitedNodesInADirectedGraph`. Two independent `-aa` passes at `8f93afd5` (the pass tree
      served as its own before side), both with `-lock F:/build/bdn-ab.lock`, after the driver
      cleared the lock the 12:30 attempt left. Each class ran as its own `-aa -build` invocation in
      the sub-pass's pass directory, because one invocation over both classes had run past the
      harness's ten-minute command limit; the two logs a class leaves still pair arm by arm and the
      `-aa` judgment reads them the same way. The Workload column reads `LargestPile=64; const
      MostPerTurn=3; fingerprint 5fed9ee1f31239ef` and `LargestPile=512; const MostPerTurn=3;
      fingerprint 639faa2a2312b78f` in all four Retrograde logs, and `NodeCount=200; fingerprint
      52248400f2a85598` and `NodeCount=2000; fingerprint aa19d9f1f6d2312e` in all four CountVisited
      logs. The candidate `ReversedSuccessors` retargets `HandLaidPredecessors`, which is also the
      class baseline, so its ratio is directly its cost against its control;
      `SccPlusReversedSuccessors` retargets `SccPlusReverseBfs`, and its cost against that control is
      its ratio to the `PerStartWalk` baseline divided by the control's in the same pass. Rows (pass
      1 / pass 2; candidate ratio before -> after, change, control's move): `RetrogradeAnalysis` 64
      candidate 1,255.6 -> 1,360.7 ns, 1.39 -> 1.70, +22% within error (control `HandLaidPredecessors`
      901.4 ns, -11%, `noisy?`) / 1,430.0 -> 1,634.0 ns, 1.89 -> 2.01, +6% within error (control
      755.2 ns, +8%); 512 candidate 9,969.5 -> 11,000.4 ns, 2.00 -> 1.96, -2% within error (control
      4,973.3 ns, +13%, `noisy?`) / 11,892.8 -> 12,150.3 ns, 1.80 -> 1.78, -1% within error (control
      6,606.4 ns, +3%). `ReversedSuccessors` allocates 6,144 B / 47,811 B against the control's
      2.05 KB / 14.74 KB, 2.92x / 3.17x, in every pass. `CountVisitedNodesInADirectedGraph` 200: pass
      1 control `SccPlusReverseBfs` 32.00 -> 29.09 us, 0.0821 -> 0.076, -7% within error (baseline
      -2%) / candidate `SccPlusReversedSuccessors` 29.73 -> 35.18 us, 0.0763 -> 0.0919, +20% within
      error, so 0.93 -> 1.21 of the control; pass 2 control 36.45 -> 36.39 us, 0.0831 -> 0.0678, -18%
      within error (baseline +22%, `noisy?`) / candidate 39.71 -> 31.75 us, 0.0906 -> 0.0591, -35%,
      so 1.09 -> 0.87. 2,000: pass 1 control 1,090.15 -> 1,446.65 us, 0.0313 -> 0.032, +2% (baseline
      +30%, `noisy?`) / candidate 581.66 -> 1,105.17 us, 0.0167 -> 0.0244, +46%, so 0.53 -> 0.76; pass
      2 control 667.41 -> 428.52 us, 0.0143 -> 0.011, -23% (baseline -17%, `noisy?`) / candidate
      736.23 -> 490.49 us, 0.0157 -> 0.0126, -20%, so 1.10 -> 1.15.
      `SccPlusReversedSuccessors` allocates 91,924 B against the control's 88,719 B (+3.6%) at 200 and
      870,431 B against 838,420 B / 838,431 B (+3.8%) at 2,000 in every pass. Verdicts:
      `ReversedSuccessors` at both sizes is **kept**: it costs 39% and 96% more than its control in
      pass 1 and 89% and 78% more in pass 2, each excess over 1 larger than the two rows' summed
      A/A changes (0.39, 0.96, 0.89 and 0.78 against 0.33, 0.15, 0.14 and 0.04; each excess read
      from the smaller ratio of its pair, 1.96 and 1.78, the conservative side for a regression),
      so it is a strict
      regression, and its allocation is 2.92x / 3.17x the control's. `SccPlusReversedSuccessors` at
      both sizes is **kept**: at 200 its derived ratio flips sides inside each run (0.93 then 1.21;
      1.09 then 0.87) and never clears the rows' 27% and 53% summed A/A changes; at 2,000 pass 1's
      reduction of 0.47 and 0.24 is inside its own +46% / +2% A/A (with the baseline's +30% `noisy?`
      move), and pass 2 reads it 10-15% above the control, so no direction holds in both passes; its
      allocation also exceeds the control's in every run, which the item's rule forbids a strict gain.
      The `-aa pass1 pass2` judgment is conclusive on the 200 control and candidate and the 2,000
      control, and inconclusive on the 2,000 candidate and on both `ReversedSuccessors` rows; no
      candidate moves. Logs:
      `F:/build/loop/scratch/w4/M2a-4/run/pass1/` and `.../pass2/`.
    - **Record — M1a-6 `VisitGuardBenchmarks` (2026-12-04).** Environment: .NET 10.0.13
      (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402; Windows 11 (10.0.26300.10075). Two A/B
      passes, phase base `514c86d5` (`F:/build/loop/scratch/phase2-base`) against `b3abbfeb`, and one
      A/A of the base, all with `-lock F:/build/bdn-ab.lock`; no other `bdn-ab` run held the lock
      meanwhile (w4's M2a-4 sub-pass ended at 16:02 and this sub-pass took the lock at 16:03). The
      class is byte-identical at the phase base and HEAD except P2.1's namespace move (`git diff
      514c86d5..HEAD` shows one line in the file), so both sides measured the same arms, parameters
      and baseline. Both arms call the phase's retargeted `Reduce.Tree` and `Reduce.Graph` engine
      bodies; `Tracked` is the candidate row and `Unguarded` its control. Rows (before -> after, pass
      1 / pass 2, each judged against the A/A; candidate ratio, change, the baseline's own move):
      10,000 `Tracked` 1.36 -> 1.68, +23% within error, conclusive against the A/A (baseline -9%) /
      1.42 -> 1.44, +1% within error, inconclusive (baseline -1%); 200,000 `Tracked` 1.59 -> 1.62,
      +2% within error, inconclusive (baseline -10%) / 1.82 -> 1.71, -6% within error, inconclusive
      (baseline +23%, `noisy?`). The A/A read 10,000 1.45 -> 1.6, +10% within error (baseline -18%,
      `noisy?`) and 200,000 1.61 -> 1.9, +18% within error (baseline +7%). `Tracked` allocates
      1,615,165 B at 10,000 and 30,064,056 -> 30,064,087 B then 30,064,097 -> 30,064,077 B at
      200,000 (flat). Verdict: **kept** — the
      only conclusive row (10,000, pass 1) points slower (+23%) and pass 2's 10,000 row moves +1%,
      while both 200,000 rows are inconclusive and disagree in direction, so no size shows a strict
      gain in both passes; the baseline `Unguarded`'s own move is -9% / -1% at 10,000 and -10% / +23%
      (`noisy?`) at 200,000, no consistent direction either. Allocation is flat, so nothing here reads
      as a cost the phase base's body did not have; the shipped retarget stands and no consumer moves
      on this row. Logs: `F:/build/loop/scratch/w2/M1a-6/pass1/`, `.../pass2/` and `.../aa/`.
    - **Record — M1a-6 `VisitGuardBenchmarks`, second run (2026-12-04, w4).** Environment:
      .NET 10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402; Windows 11 (10.0.26300.10075); a pinned
      `Job(IterationCount=15, LaunchCount=1, WarmupCount=6)`. Two A/B passes, phase base `514c86d5`
      (`F:/build/loop/scratch/phase2-base`) against `56ffc8e2`, and one A/A of the base, all with
      `-lock F:/build/bdn-ab.lock`; the machine ran no gate or other benchmark meanwhile. The class
      is byte-identical at the phase base and HEAD except P2.1's namespace move
      (`git diff 514c86d5 HEAD` shows only `Graph.Engines.Dags.Trees` becoming `Graph.Dags.Trees`),
      so both sides measured the same arms, parameters and baseline, and the workload is
      process-independent: its fingerprint reads `f0cb38509c93f851` at 10,000 and `5221232fdd52ab80`
      at 200,000 in all six logs. Both arms are P2.2-W1 retargets — `Reduce.Tree` in `Unguarded`
      (the baseline) and `Reduce.Graph` in `Tracked` — so the ratio reads two body changes together.
      Rows (before -> after, pass 1 / pass 2, each judged against the A/A): `Tracked` 10,000
      1,001,500 -> 944,500 ns, ratio 1.61 -> 1.37, -15% within error, conclusive / 816,800 ->
      854,400 ns, ratio 1.45 -> 1.34, -7% within error, conclusive; 200,000 29,698,500 ->
      35,290,100 ns, ratio 1.66 -> 2.00, +20% within error, inconclusive / 30,524,100 -> 31,112,000
      ns, ratio 2.15 -> 2.33, +8% within error, inconclusive. The baseline `Unguarded`'s own move:
      at 10,000 623,000 -> 690,500 ns (+11%, `noisy?`) / 564,500 -> 635,700 ns (+13%, `noisy?`); at
      200,000 17,845,000 -> 17,653,100 ns (-1%) / 14,189,000 -> 13,379,600 ns (-6%). The A/A
      (identical base code on both sides) read `Tracked` 10,000 1,015,100 -> 836,000 ns, ratio
      1.54 -> 1.45, -6% (its baseline -13%, `noisy?`, and its arm's own time -18%) and 200,000
      30,362,900 -> 37,072,200 ns, ratio 1.73 -> 2.59, +49% within error (its baseline -18%,
      `noisy?`), so at 200,000 identical code read 49% apart. Allocation is flat: 1,615,493 ->
      1,615,268 B (pass 1) and 1,615,165 -> 1,615,165 B (pass 2) at 10,000; 30,064,087 ->
      30,064,835 B and 30,064,609 -> 30,064,251 B at 200,000 (at most +0.002%).
      Verdicts: `Unguarded` (`Reduce.Tree`) **kept** — bdn-ab judges only ratios and its arm is the
      baseline, so its absolute move is not A/A-judged: +11% / +13% at 10,000 and -1% / -6% at
      200,000, while the base A/A's own baseline moved -13% / -18% (`noisy?`), so no conclusive
      direction. Its 10,000 reading agrees in sign with M1a-2, M1a-3 and M1a-4's tree-side slowdown
      and is flagged to the phase-2 audit with that evidence, as those records already flag it;
      confirming it needs an A/A on absolute times or a class whose baseline the phase did not
      change. `Tracked` (`Reduce.Graph`) **kept** — at 10,000 its ratio fell conclusively in both
      passes, but both of those rows are themselves `within error` (no change the intervals can see),
      the baseline arm is flagged `noisy?` in both (+11% / +13%), the arm's own absolute
      time moved -6% then +5% (opposite directions, and the base A/A's own `Tracked` arm moved -18%
      on identical code), so the ratio's fall is the baseline's move, not evidence the retargeted
      graph body got faster — bdn-ab's rule is "Treat a `noisy?` row as unmeasured"; at 200,000 both
      rows are inconclusive against an A/A that itself read +49% (`within error`). No candidate
      moves, and no consumer is left on a removed body: the retargeted bodies are the only ones at
      HEAD. The `-aa pass1 pass2` judgment is conclusive on both 10,000 rows and inconclusive on
      both 200,000 rows. Logs:
      `F:/build/loop/scratch/w4/M1a-6/pass1/`, `.../pass2/` and `.../aa/`.
    - **Record — M2a-5 `CountVisitedNodesInADirectedGraphCatalogBenchmarks` and
      `MinimumWeightedSubgraphWithTheRequiredPathsBenchmarks` (2026-12-04).** Environment: .NET
      10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402; Windows 11 (10.0.26300.10075). Two
      independent `-aa` passes at `d24badfb`, both with `-lock F:/build/bdn-ab.lock`; each run is its
      own A/A, so its change column is that arm's A/A width, and a candidate's ratio to its control
      is its baseline ratio divided by the control's ratio in the same pass. In the catalog class
      the baseline is `CountVisitedNodesByPerStartWalk` (its `CatalogBaseline`), so its candidate
      `CountVisitedNodesByReversedSuccessors` is read against the control
      `CountVisitedNodesBySccAndReverseBfs`; in the hand-written class the baseline is
      `PerNodePointToPointSearch`, so its candidate `ReversedSuccessorsDijkstra` is read against
      `ReverseGraphDijkstra`. The Workload column reads `catalog count-visited-nodes-in-a-directed-graph
      (91 cases); fingerprint 27dcf66bb2d76e12` in all four catalog logs and
      `NodeCount=30; ...; fingerprint 1ae376ebc8d30fec` / `NodeCount=150; ...; fingerprint
      166b6036ce66144c` in all four LC 2203 logs, identical before and after in each pass. Rows (pass
      1 / pass 2; candidate ratio before -> after, change and within-error mark, the control's row
      and move, then the derived candidate/control ratio of the two sides): `CountVisitedNodes`
      `ReversedSuccessors` 0.533 -> 0.400, -25% (control `SccAndReverseBfs` 307.6 -> 321.6 us, +1%
      within error), 1.083 -> 0.805 / 0.501 -> 0.456, -9% within error (control 335.5 -> 326.7 us,
      -6% within error), 1.080 -> 1.041. `MinimumWeightedSubgraph` 30 `ReversedSuccessorsDijkstra`
      0.585 -> 0.304, -48% within error (control `ReverseGraphDijkstra` 13.90 -> 11.10 us, -59%
      within error; baseline +93% `noisy?`), 1.229 -> 1.543 / 0.369 -> 0.294, -20% (control 15.25 ->
      14.84 us, +13% within error; baseline -14% `noisy?`), 1.323 -> 0.933. 150
      `ReversedSuccessorsDijkstra` 0.0747 -> 0.101, +35% within error (control 89.56 -> 93.09 us,
      +17% within error; baseline -11% `noisy?`), 1.281 -> 1.474 / 0.0955 -> 0.0831, -13% (control
      107.4 -> 74.81 us, -24%; baseline -9%), 1.277 -> 1.458. `ReversedSuccessors` allocates 704,225
      B against the control's 685,005 B in every log (+2.8%); `ReversedSuccessorsDijkstra` allocates
      18,473 B at 30 and 84,808 B at 150 against the control's 14,387 B and 65,556 B (+28% and
      +29%). Verdicts: both candidates are **kept**. `ReversedSuccessors`'s derived ratio crosses 1
      in pass 1 (1.083 -> 0.805) and stays above it on both sides in pass 2 (1.080 -> 1.041), so no
      direction survives the two rows' summed A/A widths (0.26 and 0.15), and its allocation exceeds
      the control's in every log, which forbids a strict gain. `ReversedSuccessorsDijkstra` flips the
      same way at 30 (1.229 -> 1.543 / 1.323 -> 0.933); at 150 it reads 1.28-1.47x its control on all
      four sides, but its +35% / -13% rows clear no summed A/A width (0.52 and 0.37), so neither pass
      shows a strict gain, and its allocation exceeds the control's in every log. Recorded as a
      phase-2 audit finding, not acted on: `ReversedSuccessorsDijkstra` reads 1.28-1.47x
      `ReverseGraphDijkstra` at 150 on every side of both passes with +29% the bytes, and the LC 2203
      class's baseline moved +93% / -11% (pass 1), -14% and -9% (pass 2), so the rows whose baseline
      cleared bdn-ab's 10% mark are `noisy?` rather than a verdict (the pass-2 150 rows' -9% stays
      under it). The `-aa pass1 pass2` judgment is conclusive on the catalog
      `SccAndReverseBfs` row and the 150 `ReverseGraphDijkstra` row and inconclusive on the other
      four. An earlier attempt at 16:55 ran both classes but passed `-lock` after the class names,
      where the flag parser read it as a third class argument: the run held the default lock instead
      of the required one, exited 4 on the empty filter and was discarded, its `-lock-before.log`
      removed; the two passes above are the first runs of the sub-pass with the required lock, and
      the sub-pass spent about 24 minutes of BenchmarkDotNet time. Logs:
      `F:/build/loop/scratch/w5/M2a-5/pass1/` and `.../pass2/`.
    - **Record — M1a-7 `ConnectedComponentsOrderBenchmarks` (2026-12-04).** Environment: .NET 10.0.13
      (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402; Windows 11 (10.0.26300.10075). Two A/B
      passes, phase base `514c86d5` (`F:/build/loop/scratch/phase2-base`) against `aa555a88`, and one
      A/A of the base, all with `-lock F:/build/bdn-ab.lock` and `-build`. The class is byte-identical
      at the phase base and HEAD (`git diff 514c86d5 HEAD` over its file is empty), so both sides
      measured the same arms, parameters and baseline, and the rows read P2.2-W1's engine retarget and
      P2.4-W3's `Count` body, which both arms call. The candidate is `BreadthFirst`; its control is
      the class baseline `DepthFirst`, which runs the same retargeted bodies. Rows (before -> after,
      pass 1 / pass 2, each judged against the A/A; candidate ratio and change, the baseline's own
      move): Side=100 `BreadthFirst` 468.7 -> 434.3 us, ratio 1.15 -> 1.13, -2% within error (baseline
      408.0 -> 385.8 us, -5%), inconclusive / 570.3 -> 371.6 us, 1.35 -> 1.28, -5% (baseline 422.2 ->
      291.1 us, -31% `noisy?`), inconclusive; Side=400 10,835.0 -> 12,984.9 us, 1.78 -> 2.40, +34%
      within error (baseline 6,080.2 -> 5,417.8 us, -11% `noisy?`), conclusive / 11,137.8 -> 9,175.4
      us, 1.93 -> 1.77, -8% (baseline 5,762.8 -> 5,180.9 us, -10% `noisy?`), inconclusive. The A/A
      (identical base code on both sides) read the 100 row -34% within error (554.8 -> 549.3 us,
      baseline +50% `noisy?`) and the 400 row -9% (14,876.1 -> 11,603.5 us, ratio 2.19 -> 1.98,
      baseline -14% `noisy?`), so this class's noise is wide. Verdicts: `BreadthFirst` is **kept** —
      no row is a strict gain in both passes, and the only conclusive row (400, pass 1) points 34%
      slower; `DepthFirst` (the baseline and BreadthFirst's control) is **kept** as well — its
      absolute time fell in every reading (-5% / -31% at 100 and -11% / -10% at 400), but bdn-ab
      judges ratios and this arm is the denominator, so that move is not A/A-judged, and the A/A's own
      baseline moved +50% / -14% on identical code. Allocation is flat between sides: `BreadthFirst`
      616.33 KB at 100 and 7,587.43 -> 7,587.44 KB (pass 1), 7,587.38 -> 7,587.4 KB (pass 2) at 400,
      against `DepthFirst`'s 315.11 KB and 2,840.85 KB (alloc ratios 1.96 and 2.67). The Workload
      column reads `Side=100; const LanePeriod=3, WaterOffset=2; fingerprint 7d1a962ac0c3b015` before
      and `...3e8a79f6a97dd988` after in pass 1 (`Side=400`: `77d06d1a57b3fbbc` /
      `3cee40c4bece3f29`), the same pair in pass 2, while the A/A reproduces the base fingerprint on
      both of its sides (`7d1a962ac0c3b015` and `77d06d1a57b3fbbc`): the difference is P2.3's
      `Grid._rankTables` field (`bc403b79`), which `FingerprintWalk` hashes among the prepared
      `Grid`'s declared instance fields although it is null after setup and the passable map, node
      list and constants are unchanged, so it records the representation the phase added, not a
      different draw. Flagged for the phase-2 audit: a field added to a nested object of a
      hand-written class's prepared state changes that class's fingerprint with no change to the
      logical input. Logs: `F:/build/loop/scratch/w5/M1a-7/pass1/`, `.../pass2/` and `.../aa/`.
    - **Record — M1a-8 `NumberOfRestrictedPathsFromFirstToLastNodeBenchmarks` (2026-12-04).**
      Environment: .NET 10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2; SDK 10.0.402; Windows 11
      (10.0.26300.10075). Two A/B passes, phase base `514c86d5`
      (`F:/build/loop/scratch/phase2-base`) against `92420b3b`, and one A/A of the base, all with
      `-lock F:/build/bdn-ab.lock`; both sides were built Release with `dotnet build -c Release
      DSAExperimentation.Benchmarks` (the command `-build` issues) before the runs, so each
      `bdn-ab run` read `--no-build` output and no build's CPU sat in a measurement. The class is
      byte-identical at the phase base and HEAD (`git diff 514c86d5 HEAD` over its file is empty).
      The candidate is `DagFoldMemoized`, P2.5-W2's retarget: at the base it folded over
      `RestrictedPathChildTopology`, whose `GetChildren` filtered every `node.Edges` entry by the
      mutable `Dist` and allocated a fresh `List` per call; at HEAD it folds over
      `RestrictedPathSuccessors`, the value `RestrictedPathGraph.Build` freezes once after the shared
      Dijkstra run, whose `Successors` reads a stored `ImmutableArray` slot; the frozen relation is
      built in `[GlobalSetup]`, so its cost is setup's. Its control is the class baseline `NaiveDfs`,
      whose `CountPathsFrom` body and `RestrictedPathNode` fields are identical at both sides (only
      comments changed), so the row reads the fold arm's retarget. Rows (before -> after, pass 1 /
      pass 2, each judged against the A/A; candidate ratio and change, the baseline's own move, the
      candidate's allocation): StepCount=20 `DagFoldMemoized` 1403.0 -> 924.9 ns, ratio 0.0149 ->
      0.0098, -34% conclusive (baseline +0%), 3960 -> 2168 B / 1591.0 -> 904.9 ns, 0.0204 -> 0.0119,
      -41% conclusive (baseline -3%), 3960 -> 2168 B; StepCount=30 2266.0 -> 1331.7 ns, 0.000185 ->
      0.00014, -25% conclusive (baseline -22% `noisy?`), 4840 -> 2168 B / 1788.0 -> 1622.3 ns,
      0.000186 -> 0.000174, -6% within error, inconclusive (baseline -3%), 4840 -> 2168 B. The A/A
      (identical base code on both sides) read the 20 row +4% within error (baseline -7%) and the 30
      row +15% (baseline -27% `noisy?`), so its widths are 4% and 15%. Verdict: `DagFoldMemoized` is
      **moved** — at StepCount=20 both passes are conclusive in the same direction and its allocation
      falls 45% (3960 -> 2168 B, deterministic beside the A/A's flat 3960 -> 3960 B); at StepCount=30
      no strict gain is established, because pass 2 is within error and pass 1's baseline moved -22%
      (`noisy?`), which is recorded rather than claimed, so the move rests on the 20 row. The shipped
      entry point the row measured is
      `NumberOfRestrictedPathsFromFirstToLastNodeSolution.CountRestrictedPathsByDagFold(RestrictedPathGraph)`,
      which hands `graph.Successors` to `DagFold.Fold`; no call site is rewired. The Workload column
      reads `StepCount=20; fingerprint ee810c77f26c346d` before and `...6b0d78d54c1c8e08` after in
      both passes (`StepCount=30`: `fcff1e33d2cbd041` / `ce8c71cec10ed2e8`), while the A/A reproduces
      the base fingerprint on both of its sides: the difference is the `Successors` field P2.5-W2
      added to `RestrictedPathGraph`, which `FingerprintWalk` hashes among the prepared graph's
      declared instance fields although it is derived from the same input, so it records the
      representation the phase added, not a different draw. Flagged for the phase-2 audit, as M1a-7's
      `Grid._rankTables` was: a field added to a nested object of a hand-written class's prepared
      state changes that class's fingerprint with no change to the logical input. Logs:
      `F:/build/loop/scratch/w5/M1a-8/pass1/`, `.../pass2/` and `.../aa/`.
  - Territory: this item and "Measurement pending (phase 2)"; scratch under
    `F:/build/loop/scratch/w<i>/`, and the owner's `F:/build/loop/scratch/phase2-base` before
    checkout, which a sub-pass reads and `-build` compiles but never creates, removes or moves. A
    measurement part changes no repository file, so nothing it ships moves.
  - Done when:
    - each of the four parts has its record, with its environment, its rows and an A/A judgment for
      every candidate arm; a part's record is complete when every one of its sub-passes is;
    - every class in the pending list belongs to exactly one part and one sub-pass, except the
      three P2.9 re-measures (`HammingValueDistance`, `HammingMutationSearch` and
      `StateSpaceWalk`), which belong to their M2a-2/M2a-3 sub-pass and to M2a-8/M2a-9, whose rows
      supersede the earlier ones and are the ones a selection reads; and every candidate row has a
      moved-or-kept verdict with its own row and its control's row, which together decide it, or is
      recorded as unmeasured with the reason;
    - no part spends more than three hours of BenchmarkDotNet (the owner queue's measurement-time
      entry asks whether the owner's one-hour rule counts a part instead), and no shipped file changed;
    - gate PASS; lint clean (docs-only).
  - Must not:
    - measure a class outside the part's list, run a pass without `-lock F:/build/bdn-ab.lock`, or
      act on one pass alone or on a row inside the A/A's variability (§21.5);
    - judge a retarget arm at HEAD alone (its old body exists only at the phase base), or judge an
      added arm by a phase-base A/B (the base has no such arm, and `bdn-ab` pairs arms by position
      and reports only arms both sides measured);
    - move a consumer or select a shipped path — that is P2.7-W2's — or change a benchmark's arms;
    - leave a worktree it created, a log directory in the repository, or the lock behind, or
      remove or move the owner's `F:/build/loop/scratch/phase2-base` before checkout, which the
      phase-2 audit removes once M1a and M1b are recorded.
  - Proof: a kept candidate's record quotes the candidate and control rows that kept it and a
    moved one's the pair that moved it; each sub-pass's log directory shows its two passes and the
    A/A; rerunning the A/A on the same HEAD reproduces its own change for every judged row; every
    class in "Measurement pending (phase 2)" is named by exactly one sub-pass, except the three
    P2.9 re-measures, which its recording sub-pass and its superseding sub-pass both name and whose
    superseding row is the one that stands.

- **P2.7-W2 The consumer selection — SPECIFIED (2026-12-03; split 2026-12-04 into P2.7-W2a to
  P2.7-W2d, one per P2.7-M part; P2.7's selection, after its seven arm passes).** The item held
  one selection over every candidate the phase's measurement times. P2.7-M was split on 2026-12-04
  into four parts — M1a and M1b reading the phase base `514c86d5`, M2a and M2b measuring at HEAD —
  so the selection runs as four passes, each after its own part: the parent closes when all four
  are recorded, and the phase-2 audit follows. Splitting it also keeps the 21 candidates that need
  no before side from waiting on the owner queue's before-checkout question, which holds only M1a
  and M1b. Its why is unchanged:
  - Why: §21.5 requires evidence before a performance claim and the phase requires one measurement
    pass; the rows that pass produced are the only authority for which consumer moves. A consumer
    kept is a recorded result, not an oversight, and the reference-node path is kept by design.

- **P2.7-W2a The engine retarget selection — SPECIFIED (2026-12-04; first of P2.7-W2's four
  passes; runs after P2.7-M1a).** The nine classes P2.7-M1a times are the engine-level retargets
  P2.2-W1 and P2.5 moved, and, in `ConnectedComponentsOrderBenchmarks`, the `Count` retarget
  P2.4-W3 moved beside them; all are read against the phase base `514c86d5`.
  - Why: those nine rows are the only evidence for whether an engine's retargeted body beats the
    body it replaced, and no selection may precede its own row. The `Count` retarget shares
    `ConnectedComponentsOrderBenchmarks` with the engine path, so M1a-7's row is its only
    phase-base evidence, and this pass's, not W2b's, selects it.
  - Change:
    - For each candidate P2.2-W1's, P2.5's and P2.4-W3's items name in those nine classes —
      P2.4-W3's being `Count` in `ConnectedComponentsOrderBenchmarks`, the only one of the nine
      that serves two items — record a verdict with its row: **moved** where both A/B passes show a
      strict gain — a difference outside the A/A's observed variability in time or allocation,
      judged under §21.5 — and **kept** where they do not. A retarget has one body at HEAD:
      P2.2-W1, P2.5-W2 and P2.4-W3 moved each body onto the instance shape with no second copy
      ("no operation has two bodies"), the class-based entry points delegate through
      `Static…Successors`, and the old body exists only at the phase base `514c86d5`, so `moved`
      records that the shipped retarget is the body the row measured and `kept` records that the
      row does not show it faster — never a consumer left on a body that is no longer there.
      Nothing is rewired: each of the nine classes' arms, parameters and baseline are what it held
      at the phase base (only P2.1's namespace move edits six of their files), so a row reads the
      body change, and swapping a consumer between two call paths that reach the same body would
      be a cost no pass measured.
    - A kept candidate ships unchanged, because the retargeted body is the only one there is; a
      strict regression in both passes is recorded as a finding for the phase-2 audit rather than
      acted on, and reverting a retarget — restoring the old body or removing an overload — is an
      owner-queue question, not this pass's. The losing-arm removal W2c and W2d perform applies to
      an added arm, which has its control at HEAD beside it.
    - The commit lists every candidate in these nine classes as moved or kept with the row that
      decided it, and names for a moved candidate the shipped entry point whose body the row
      measured, so a kept candidate is a recorded result, not an oversight.
  - Territory: the shipped call sites and losing arms of the consumers the nine classes time, the
    tests of every moved or kept consumer, `ARCHITECTURE.md` §13.7's witness rows and §13.3 if a
    row changes, this item.
  - Done when:
    - every candidate in `FoldTierBenchmarks`, `SkewedFoldTierBenchmarks`,
      `BalancedTreeFoldBenchmarks`, `SkewedTreeFoldBenchmarks`, `ReduceOrderBenchmarks`,
      `VisitGuardBenchmarks`, `ConnectedComponentsOrderBenchmarks`,
      `NumberOfRestrictedPathsFromFirstToLastNodeBenchmarks` and
      `NumberOfWaysToArriveAtDestinationBenchmarks` has a moved or kept record citing its row;
    - each moved candidate's existing tests pass with unchanged answers, and its record names the
      shipped entry point whose body the row measured; its shipped call site already reaches that
      body through the adapter and no call site is rewired;
    - the reference-node witness and its consumer are untouched, the catalog is still 1,105, and
      every generated benchmark class still builds;
    - gate PASS; lint clean.
  - Must not:
    - move a consumer whose row lies inside the A/A's variability, or on a design preference with
      no row, or move `BreadthFirstDistances` off the old contract wholesale — each candidate is
      its own move;
    - put a move that would remove a public overload, a strategy or a test anywhere but "L12 owner
      queue", and keep the consumer until the owner decides;
    - change a problem's semantics or a recorded output, or touch the P2.4/P2.5 contracts' members;
    - measure anything outside P2.7-M, or claim a cost a row did not measure.
  - Proof: the commit quotes, for every kept candidate, the row that kept it and, for every moved
    one, the row that moved it and the shipped entry point it measured; `git diff 514c86d5 HEAD`
    over each candidate's benchmark class shows its arms, parameters and baseline unchanged, so
    both sides measured the same arm and the row reads only the body change; no shipped call site
    is rewired, so there is no losing arm to revert.

- **P2.7-W2b The algorithm retarget selection — SPECIFIED (2026-12-04; second of P2.7-W2's four
  passes; runs after P2.7-M1b).** The seven classes P2.7-M1b times are the algorithm retargets
  P2.4-W2 and P2.4-W3 moved, read against the phase base `514c86d5`.
  - Why: as W2a's, for the algorithm bodies rather than the engines: their old bodies exist only
    at the phase base, so only M1b's rows can judge the retarget's cost for those consumers.
  - Change:
    - For each candidate P2.4-W2's and P2.4-W3's items name in those seven classes, record a
      verdict with its row: **moved** where both A/B passes show a strict gain under §21.5's
      judgment, and **kept** where they do not. As in W2a, a retarget has one body at HEAD:
      P2.4-W2 and P2.4-W3 moved each algorithm onto the instance shape with no second copy ("no
      algorithm keeps two bodies"), the existing overloads delegate through
      `StaticWeightedSuccessors`/`StaticGraphSuccessors`, and the old body exists only at
      `514c86d5`, so `moved` records that the shipped retarget is the body the row measured and
      `kept` records that the row does not show it faster — never a consumer left on a body that
      is no longer there. Each of the seven classes is byte-identical at the phase base and HEAD,
      so a row reads the body change and no call path is swapped.
    - A kept candidate ships unchanged; a strict regression in both passes is recorded as a finding
      for the phase-2 audit, and reverting a retarget is an owner-queue question, not this pass's.
      The losing-arm removal W2c and W2d perform applies to an added arm, which has its control at
      HEAD.
    - The commit lists every candidate in these seven classes as moved or kept with the row that
      decided it, and names for a moved candidate the shipped entry point whose body the row
      measured.
  - Territory: the shipped call sites and losing arms of the consumers the seven classes time, the
    tests of every moved or kept consumer, `ARCHITECTURE.md` §13.7's witness rows and §13.3 if a
    row changes, this item.
  - Done when:
    - every candidate in `ShortestPathHeuristicBenchmarks`, `ShortestPathAlgorithmBenchmarks`,
      `MinCostToConnectAllPointsBenchmarks`, `MinimizeMaximumComponentCostBenchmarks`,
      `LongestCycleInAGraphBenchmarks`, `MaximumEmployeesToBeInvitedToAMeetingBenchmarks` and
      `CriticalConnectionsInANetworkBenchmarks` has a moved or kept record citing its row;
    - each moved candidate's existing tests pass with unchanged answers, and its record names the
      shipped entry point whose body the row measured; its shipped call site already reaches that
      body through the adapter and no call site is rewired;
    - the reference-node witness and its consumer are untouched, the catalog is still 1,105, and
      every generated benchmark class still builds;
    - gate PASS; lint clean.
  - Must not:
    - move a consumer whose row lies inside the A/A's variability, or on a design preference with
      no row;
    - put a move that would remove a public overload, a strategy or a test anywhere but "L12 owner
      queue", and keep the consumer until the owner decides;
    - change a problem's semantics or a recorded output, or touch the P2.4/P2.5 contracts' members;
    - measure anything outside P2.7-M, or claim a cost a row did not measure.
  - Proof: the commit quotes, for every kept candidate, the row that kept it and, for every moved
    one, the row that moved it and the shipped entry point it measured; each of the seven classes
    is byte-identical at `514c86d5` and HEAD, so both sides measured the same arm and the row reads
    only the body change; no shipped call site is rewired, so there is no losing arm to revert.

- **P2.7-W2c The library-arm selection — SPECIFIED (2026-12-04; third of P2.7-W2's four passes;
  runs after P2.7-M2a and after the post-P2.9 measurement of the workloads P2.9 fixes).** The eleven
  classes P2.7-M2a times carry the added library arms P2.6-W1a,
  P2.6-W2, P2.7-W1g, P2.7-W1h, P2.7-W1i and P2.7-W1b added; each arm's reference path is the arm
  it retargets, which P2.7-M's record names as its control — the class baseline only where the
  class holds the pair alone.
  - Why: an added arm's gain is a ratio inside one class run, which M2a measures without a phase
    base; the selection must read that ratio rather than wait for a part that cannot see the arm.
    Three of the eleven classes — `HammingValueDistanceBenchmarks`, `HammingMutationSearchBenchmarks`
    and `StateSpaceWalkBenchmarks` — time workloads P2.9 makes process-independent, so for them only
    the runs taken after P2.9 judge an arm: a workload whose prepared state changed is a different
    workload, and the phase-2 preamble and P2.9's done-when both say a row taken before it is
    superseded and judges nothing.
  - Change:
    - For each added arm in those eleven classes, move the consumer to it where its ratio to its
      control shows a strict gain under §21.5's judgment, with its allocated bytes not exceeding
      the control's, and leave every other candidate on its old contract, listing it with the
      ratio that kept it. For `HammingValueDistance`, `HammingMutationSearch` and
      `StateSpaceWalk`, the rows to read are M2a-8's and M2a-9's: P2.9 changed each class's timed
      hash, so M2a-2's and M2a-3's rows for those three are superseded and decide nothing.
    - In `HammingValueDistanceBenchmarks`, `HammingMutationSearchBenchmarks` and
      `StateSpaceWalkBenchmarks`, read the rows of the runs taken after P2.9 — the post-fix runs
      P2.9's Change has the measurement pass take — and treat
      M2a-2's and M2a-3's pre-fix rows as superseded: they measure a different prepared state and
      decide no candidate.
    - The measured code is what ships: rewire the shipped call site and remove the losing arm,
      never rewrite the winning arm's body.
    - The commit lists every candidate in these eleven classes as moved or kept with its own row
      and its control's row, which together decided it.
  - Territory: the shipped call sites and losing arms of the consumers the eleven classes time, the
    tests of every moved or kept consumer, `ARCHITECTURE.md` §13.7's witness rows and §13.3 if a
    row changes, this item.
  - Done when:
    - every candidate in `HeapSiftBenchmarks`, `ArrayTreeWalkBenchmarks`,
      `GridShortestPathBenchmarks`, `HammingValueDistanceBenchmarks`,
      `HammingMutationSearchBenchmarks`, `StateSpaceWalkBenchmarks`,
      `RetrogradeAnalysisBenchmarks`, `CountVisitedNodesInADirectedGraphBenchmarks`,
      `CountVisitedNodesInADirectedGraphCatalogBenchmarks`,
      `MinimumWeightedSubgraphWithTheRequiredPathsBenchmarks` and
      `MinimumWeightedSubgraphWithTheRequiredPathsCatalogBenchmarks` has a moved or kept record
      citing its own row and its control's, and naming that control, and a candidate in
      `HammingValueDistanceBenchmarks`, `HammingMutationSearchBenchmarks` or
      `StateSpaceWalkBenchmarks` cites a row taken after P2.9;
    - each moved consumer's existing tests pass with unchanged answers, and its shipped call site
      names the measured arm;
    - the reference-node witness and its consumer are untouched, the catalog is still 1,105, and
      every generated benchmark class still builds;
    - gate PASS; lint clean.
  - Must not:
    - move a consumer whose candidate-and-control pair lies inside the A/A's variability, or on a
      design preference with no row;
    - put a move that would remove a public overload, a strategy or a test anywhere but "L12 owner
      queue", and keep the consumer until the owner decides;
    - move the reference-node witness or its consumer — P2.7-W1f records the candidates that stay
      on it — or change a problem's semantics or a recorded output;
    - measure anything outside P2.7-M, or claim a cost a row did not measure.
  - Proof: the commit quotes, for every kept consumer, the candidate and control rows that kept it
    and, for every moved one, the pair that moved it, and a candidate in the three classes P2.9
    fixes quotes a post-P2.9 run; revert a moved call site to the old arm and
    the shipped code is no longer the measured arm, which the commit's table must catch.

- **P2.7-W2d The solution-arm selection — SPECIFIED (2026-12-04; fourth of P2.7-W2's four passes;
  runs after P2.7-M2b).** The ten generated classes P2.7-M2b times enrol the solution strategies
  P2.7-W1d and P2.7-W1e added; each added strategy's reference path is the existing strategy it
  retargets, which P2.7-M's record names as its control, not the generated class's baseline, which
  P0.4 seeds from the first-declared strategy.
  - Why: the solution arms' gain is likewise a ratio inside one class run; and P2.7-W1f's eight
    dropped candidates have no row at all, so this pass is where they are recorded as kept with
    that reason rather than left silently unselected.
  - Change:
    - For each added strategy in those ten classes, move the solution's shipped path to it where
      its ratio to its control shows a strict gain under §21.5's judgment, with its allocated
      bytes not exceeding the control's, and leave every other strategy on the old path, listing
      the candidate with the ratio that kept it.
    - List P2.7-W1f's eight candidates as kept, not measured, quoting W1f's recorded reason for
      each, so no consumer the phase considered is silently skipped.
    - The measured code is what ships: rewire the shipped call site and remove the losing arm,
      never rewrite the winning arm's body.
    - The commit lists every candidate in these ten classes and the eight W1f drops as moved or
      kept with its own row and its control's row, or W1f's reason, deciding it.
  - Territory: the shipped paths and losing arms of the ten classes' solutions, the tests of every
    moved or kept solution, `ARCHITECTURE.md` §13.7's witness rows and §13.3 if a row changes, this
    item.
  - Done when:
    - every candidate in `NumberOfIslandsCatalogBenchmarks`, `SurroundedRegionsCatalogBenchmarks`,
      `CountIslandsWithTotalValueDivisibleByKCatalogBenchmarks`,
      `MatrixCellsInDistanceOrderCatalogBenchmarks`,
      `LastDayWhereYouCanStillCrossCatalogBenchmarks`,
      `MaximumNumberOfMovesToKillAllPawnsCatalogBenchmarks`,
      `MinimumObstacleRemovalToReachCornerCatalogBenchmarks`,
      `FindASafeWalkThroughAGridCatalogBenchmarks`, `FindTheSafestPathInAGridCatalogBenchmarks` and
      `MaximumNumberOfPointsFromGridQueriesCatalogBenchmarks` has a moved or kept record citing
      its own row and its control's, and naming that control, and the eight W1f candidates have a
      kept record quoting W1f's reason;
    - each moved solution's existing tests pass with unchanged answers, and its shipped path names
      the measured strategy;
    - the reference-node witness and its consumer are untouched, the catalog is still 1,105, and
      every generated benchmark class still builds;
    - gate PASS; lint clean.
  - Must not:
    - move a consumer whose candidate-and-control pair lies inside the A/A's variability, or on a
      design preference with no row;
    - put a move that would remove a public overload, a strategy or a test anywhere but "L12 owner
      queue", and keep the consumer until the owner decides;
    - change a problem's semantics or a recorded output;
    - measure anything outside P2.7-M, or claim a cost a row did not measure.
  - Proof: the commit quotes, for every kept consumer, the candidate and control rows that kept it
    and, for every moved one, the pair that moved it; each of the eight W1f drops carries W1f's
    reason; revert a moved call site to the old arm and the shipped code is no longer the measured
    arm, which the commit's table must catch.

Measurement pending (phase 2): the seven engine-level `StrategySwaps` classes P2.2-W1's retarget
times — `FoldTierBenchmarks`, `SkewedFoldTierBenchmarks`, `BalancedTreeFoldBenchmarks`,
`SkewedTreeFoldBenchmarks`, `ReduceOrderBenchmarks`, `VisitGuardBenchmarks` and
`ConnectedComponentsOrderBenchmarks` (P2.2-W1);
`NumberOfRestrictedPathsFromFirstToLastNodeBenchmarks` and
`NumberOfWaysToArriveAtDestinationBenchmarks` (P2.5); `HeapSiftBenchmarks` (P2.6-W2),
`ArrayTreeWalkBenchmarks` (P2.6-W1a), `GridShortestPathBenchmarks` (P2.7-W1g, named when its arm
form was committed on 2026-12-04), `HammingValueDistanceBenchmarks` with
`HammingMutationSearchBenchmarks` (P2.7-W1h, named when its arms were built on 2026-12-04) and
`StateSpaceWalkBenchmarks` (P2.7-W1i, named when its arm landed on 2026-12-04) and
`RetrogradeAnalysisBenchmarks` (P2.7-W1b, timing `Solve` and `SolveByPredecessors` on a take-away
game), added under `StrategySwaps`; every class that P2.7-W1h, P2.7-W1i, P2.7-W1b and P2.7-W1e
add or extend is named here by the pass that built its arms, and P2.7-W1d and P2.7-W1f add no class
of their own. P2.7-W1e's four arms extend the generated catalog classes
`MinimumObstacleRemovalToReachCornerCatalogBenchmarks`, `FindASafeWalkThroughAGridCatalogBenchmarks`,
`FindTheSafestPathInAGridCatalogBenchmarks` and
`MaximumNumberOfPointsFromGridQueriesCatalogBenchmarks`
(named 2026-12-04; the generated class is the one `CatalogBenchmarkGenerator` writes for the solution's
strategies, and it times the catalog's own cases). P2.7-W1b's predecessor-view arms also extend
`CountVisitedNodesInADirectedGraphBenchmarks` and
`MinimumWeightedSubgraphWithTheRequiredPathsBenchmarks` beside their generated
`CountVisitedNodesInADirectedGraphCatalogBenchmarks` and
`MinimumWeightedSubgraphWithTheRequiredPathsCatalogBenchmarks` classes, which enrol the two new
strategies. P2.7-W1d adds no benchmark class of its own: its six
strategies enrol in the generated `ProblemSolutions` classes `NumberOfIslandsCatalogBenchmarks`,
`SurroundedRegionsCatalogBenchmarks`, `CountIslandsWithTotalValueDivisibleByKCatalogBenchmarks`,
`MatrixCellsInDistanceOrderCatalogBenchmarks`, `LastDayWhereYouCanStillCrossCatalogBenchmarks` and
`MaximumNumberOfMovesToKillAllPawnsCatalogBenchmarks` (2026-12-04).
P2.4-W2's retarget of the weighted algorithms onto the instance shape is timed by the four
classes this measurement reads:
`ShortestPathHeuristicBenchmarks` (Dijkstra and A*) and `ShortestPathAlgorithmBenchmarks`
(Dijkstra, Bellman-Ford and Floyd-Warshall through LC 743's strategies), and by the two
hand-written problem arms whose composed strategy calls Kruskal —
`MinCostToConnectAllPointsBenchmarks` and `MinimizeMaximumComponentCostBenchmarks` (each's
`KruskalMst` arm). P2.4-W3's retarget of the connectivity algorithms is timed by
`ConnectedComponentsOrderBenchmarks` (Count, named above for P2.2-W1) and by W1d's generated
`NumberOfIslandsCatalogBenchmarks`, `CountIslandsWithTotalValueDivisibleByKCatalogBenchmarks` and
`LastDayWhereYouCanStillCrossCatalogBenchmarks` (Count and `ReduceEach`), and by the three
hand-written problem arms whose composed strategies call the other two —
`LongestCycleInAGraphBenchmarks` and `MaximumEmployeesToBeInvitedToAMeetingBenchmarks` (Tarjan) and
`CriticalConnectionsInANetworkBenchmarks` (bridges and articulation points);
`CountVisitedNodesInADirectedGraphBenchmarks`, named above for P2.7-W1b, times Tarjan as well.
P2.9 makes six of these classes' prepared state process-independent (2026-12-04), so each is measured
after it: `WordLadderBenchmarks`, `WordLadderIIBenchmarks` and
`MinimumGeneticMutationBenchmarks` are added here, and `HammingValueDistanceBenchmarks`,
`HammingMutationSearchBenchmarks` and `StateSpaceWalkBenchmarks`, already named above, join them;
the six take two independent `-aa` passes as the added-arm parts do, and M2a-2's
`HammingValueDistance` rows, taken before the fix, are recorded superseded.

- **P2.8 Dataset drops back as promised cases — SPECIFIED (2026-12-04, owner; independent of the
  other phase-2 items; split the same day into P2.8a to P2.8e, each part its own claim — P2.8a
  (`61c45fb1`), P2.8c (`d24badfb` and `d2862194f`), P2.8d (`efc1c0e5`) and P2.8e (`84dad124`) are
  DONE (2026-12-04), and P2.8b waits on the owner queue).**
  - Why: the owner ruled on 2026-12-04 that a `DatasetDropReason` should almost never be used:
    dropping a case hides it, where a promise keeps it visible and says why it does not test the
    question as LeetCode poses it. Several of the importer's reasons drop cases that break a
    constraint the statement states (`OutOfBounds`, `NoAnswer`, `AnswerNotOfDeclaredType`,
    `NotOfDeclaredType`, and any later one of the same kind), and so lose them from the catalog and
    from every report.
  - Change:
    - Measure first: the import report per reason, each dropped case with its question and the
      constraint it breaks, recorded in this item before anything changes.
      **Measured 2026-12-04** by the new read-only `dataset-report` verb (the same conversion as
      `dataset`, writing no case file, printing reason, question, input and output per dropped
      case) over the default LeetCodeDataset sources: 10,258 dropped cases.
      `Duplicate` 3,673 cases over 854 questions and `ReferenceFailed` 3,592 over 215 are the two
      kept drops by definition; `NamesDiffer` 17 over 3 and `NotTranslatable` 17 over 7 are kept
      because the case cannot be read at all. The constraint-breaking reasons to migrate are
      `OutOfBounds` 2,403 over 301 questions, `NotOfDeclaredType` 309 over 78,
      `AnswerNotOfDeclaredType` 216 over 16 and `NoAnswer` 31 over 5. The first report run printed
      10,263 lines, five more than the dropped cases: five cases' input text contains newlines, so
      the line-oriented report split them. The report now escapes backslashes, newlines and tabs,
      so each case is exactly one row; the per-case record below is the exact 10,258.
      **Split (2026-12-04):** P2.8a `OutOfBounds` (301 questions, batched by question), P2.8b
      `NotOfDeclaredType` (78), P2.8c `AnswerNotOfDeclaredType` (16) and `NoAnswer` (5) together,
      P2.8d LC 2246's labels-longer-than-parent rows; batches of at most twenty questions per pass,
      each batch importing its cases and adding a `<Question>Promise` stating the constraint its
      question states, then a `dataset-report` rerun showing that reason's remaining rows are only
      unexpressible ones. P2.8e was added the same day as a promise correction rather than a
      drop-reason batch; the note below states it. **P2.8a implemented 2026-12-04** under the
      owner's bounds-promise answer:
      `CatalogColumns.IsPromiseKept` asks the question's parsed bounds (cached per question), the
      importer's `OutOfBounds` drop and `DatasetDropReason.OutOfBounds` are gone, and the `dataset`
      re-import kept 15,815 rows across 308 snapshot files (the other reasons unchanged). Harness
      tests 21/21 and sync tests 131/131 pass, and the catalog-strategy suite passes 2,252/2,252.
      A full Solutions confirmation run's only failures were three promise tests whose pinned
      catalog positions the re-import shifted (Ugly Number III, Maximum and Sum of Array, Open the
      Lock); their lists are updated and they pass. The confirmation rerun itself was stopped by the
      host for low memory, so the full gate is the lander's; the landed commit is `61c45fb1`, and the
      driver's full gate on it passed. **Recorded 2026-12-04 (P2.8a):** the split's per-question
      batching did not apply — the owner answered the promise question with one harness-applied
      bounds promise ("L12 owner queue") — and the `dataset-report` rerun over the default sources
      now prints 7,909 dropped cases in exactly 7,909 rows, no `OutOfBounds` row among them:
      `Duplicate` 3,727, `ReferenceFailed` 3,592, `NotOfDeclaredType` 309,
      `AnswerNotOfDeclaredType` 216, `NoAnswer` 31, `NamesDiffer` 17, `NotTranslatable` 17 and
      `InputNotSplit` 0. The before table's 2,403 `OutOfBounds` rows therefore split into 2,349 now
      kept cases and 54 that repeat an earlier case, which the duplicate check now sees because the
      bounds check ran before it; kept cases rise from 76,190 to 78,539 and the total 86,448 is
      unchanged. This corrects the earlier note's "the other reasons unchanged": `Duplicate` rose by
      the 54. P2.8a is DONE; P2.8b cannot proceed with the prescribed typed
      promise:** its cases' inputs have no value in the question's declared parameter types, so
      `NotationReader.Read` throws and no `IsKeptBy` over the strategy's parameters can see them;
      its options are in "L12 owner queue" (recommendation: keep dropping it, with its comment
      stating why). **P2.8d is a promise change, not a re-import:** LC 2246's 37 length-breaking
      cases are not dropped today — only its one tree-breaking case is — so the part extends
      `LongestPathWithDifferentAdjacentCharactersPromise` with the statement's
      `parent.Length == labels.Length`. P2.8c does not wait on P2.8a's question.
      **P2.8e is a promise correction, not an import:** the two tree promises P2.5-W3 wrote checked
      `parent[i] < i`, which neither statement gives (LC 1916 gives `0 <= prevRoom[i] < n` and
      "Every room is reachable from room 0"; LC 2246 gives `0 <= parent[i] <= n - 1` and "parent
      represents a valid tree"), so a valid tree that names a larger parent id was outside them;
      P2.8e makes both state the statement's own tree law — one root at 0, every parent id in
      range, and every node's parent links reaching 0.
      **Recorded 2026-12-04 (P2.8d):** `LongestPathWithDifferentAdjacentCharactersPromise.IsKeptBy`
      now also refuses a `labels` string whose length differs from `parent`, so the 37 stored cases
      that break `n == parent.length == s.length` are outside the promise and `CatalogCaseTests`
      no longer runs them; 10 of LC 2246's 47 dataset cases stay inside it (the importer drops do
      not change — no length-breaking case was dropped, so this is the part's only count). The one
      tree-breaking case (dataset case 5) is one of the 37, so both halves share that witness; the
      promise test adds a fixture for each half on its own (the tree break with equal lengths, the
      length break on a valid tree) so neither is pinned only by that shared case, and all 14
      LC 2246 tests pass. Removing the length check fails the promise test's length fixture and its pinned
      catalog list, and restoring it byte for byte passes.
      **Recorded 2026-12-04 (P2.8e):** `CountWaysToBuildRoomsInAnAntColonyPromise.IsKeptBy` and
      `LongestPathWithDifferentAdjacentCharactersPromise.IsKeptBy` now refuse an entry outside
      `[0, n)` and a walk that closes a cycle or misses node 0, instead of refusing every entry at
      or above its own index. The stored outcomes do not change — LC 1916 keeps its one dropped
      case and LC 2246 its 37 length-broken ones, of which the tree-break witness is also one — so
      no newly kept case reaches a strategy; what changes is the law the harness asks. Each promise
      test adds an unordered-tree fixture (kept) beside a cycle and an out-of-range fixture
      (refused); restoring the per-index check fails the unordered fixture in both questions, and
      accepting a cycle fails four fixtures and LC 1916's pinned catalog list, with byte-identical
      restores passing.
      **Corrected 2026-12-04 (P2.8c):** the lander's gate pass did not reflect a stale `Catalog.Tests`
      assertion. A fresh build at that landing's HEAD fails
      `Cases_EveryGeneratedCase_StaysInsideTheQuestionsStatedBounds`: it asserts every dataset row
      lies inside its question's parsed bounds, the invariant P2.8a retires when it imports
      out-of-bounds rows as promised cases (`3sum-closest`'s imported row carries 1100 against
      `-1000 <= nums[i] <= 1000`). P2.8c's pass repaired the assertion to the surviving law — every
      case that is not a dataset row stays inside its question's bounds — so the branch gates again
      (details in "L12 loop decisions"). The repaired test is
      `Cases_EveryCaseThatIsNotADatasetRow_StaysInsideTheQuestionsStatedBounds`
      (`LeetCodeCatalogTests.cs:75`); the name quoted above is the one it held before `d24badfb`.
      **P2.8c's `AnswerNotOfDeclaredType` half is DONE (2026-12-04).** The reason's drop is removed
      from `DatasetCaseConverter` together with its declared-type check and its
      `DatasetDropReason` member, and a `dataset` rerun on top of P2.8a's landing imported every row
      that then survived the remaining checks: the report's 216 rows over 16 questions became 213
      kept and 3 `Duplicate` (3,727 → 3,730), so the catalog's kept cases rose 78,539 → 78,752 and
      no other reason's count changed (after both parts: `Duplicate` 3,730, `ReferenceFailed` 3,592,
      `NotOfDeclaredType` 309, `NoAnswer` 31, `NamesDiffer` 17 and `NotTranslatable` 17, with no
      `OutOfBounds` or `AnswerNotOfDeclaredType` reason left to drop). Seven questions got a new
      promise stating the guarantee their cases break: `BaseballGamePromise` (the answer and every
      score fit an int), `CoinChangeIIPromise`, `CombinationSumIVPromise`, `DecodeWaysPromise` and
      `DistinctSubsequencesPromise` (the statement's answer-fits-a-32-bit-integer guarantee, counted
      with a saturating DP), `ReplaceNonCoprimeNumbersInArrayPromise` (the statement's `10^8`
      final-array bound) and `ReverseBitsPromise` (the statement's even input at most `2^31 - 2`, an
      odd `n` reversing past a signed int). Three questions already stated the promise their rows
      need — `ConvertBinaryNumberInALinkedListToIntegerPromise`, `ProductOfArrayExceptSelfPromise`
      and `UniquePathsPromise` — so their 61 imported rows are excluded by promises already in
      place. Six more questions whose rows P2.8a's retired `OutOfBounds` drop now imports
      (`burst-balloons`, `different-ways-to-add-parentheses`,
      `maximum-product-difference-between-two-pairs`, `maximum-product-subarray`,
      `minimum-score-triangulation-of-polygon` and `number-of-digit-one`, 11 rows together) need no
      promise of their own: their inputs lie outside the statement's bounds, which the harness
      already asks as a promise. The imported rows the seven promises exclude are 3 baseball, 53
      coin-change-ii, 42 combination-sum-iv, 36 decode-ways, 4 distinct-subsequences, 16
      replace-non-coprime-numbers-in-array and 1 reverse-bits. Because P2.8a imports cases whose
      inputs leave the statement's bounds as well, the promise tests' shared assertion now reads a
      case's whole stated guarantee — the statement's input bounds and the answer its inputs
      produce — not the answer alone. `ReplaceNonCoprimeNumbersInArrayPromise` also excludes three
      cases the catalog already held: their final values fit an int, so the importer kept them, but
      they are past the statement's `10^8` bound. Proof: with `DecodeWaysPromise` removed from the
      attribute, both strategies fail `CatalogCaseTests`; restored byte for byte they pass.
      **P2.8c's `NoAnswer` half is DONE (2026-12-04).** Its proof cannot be the item's: `CatalogJudge`
      never judges a case with no recorded output, so removing a promise that excludes such a case
      cannot fail `CatalogCaseTests`; its load-bearing proof is the promise test pinning the excluded
      catalog cases. The reason's drop and its `DatasetDropReason` member are removed, and a
      `dataset` re-import on top of that landing imported 30 of the 31 rows the report had listed
      over the 5 questions; the thirty-first (Two Sum's array of values past int) is dropped as
      `NotOfDeclaredType`, which no promise can carry (P2.8b). Kept cases rise 78,752 → 78,782 and
      no other reason's count changes (`Duplicate` 3,730, `ReferenceFailed` 3,592,
      `NotOfDeclaredType` 309 → 310, `NamesDiffer` 17, `NotTranslatable` 17), with no `NoAnswer`
      reason left to drop. Three questions already stated the promise their rows break - Two Sum
      and Two Sum II's "each input would have exactly one solution", and N-Repeated Element in Size
      2N Array's 2n shape - and two got one: `KthSmallestElementInABSTPromise` (a binary search
      tree with `1 <= k <= n`, so the 13 rank-out-of-range rows are outside it) and
      `MaximumPrimeDifferencePromise` (the statement's "the number of prime numbers in the nums is
      at least one", so its 3 prime-free rows are outside it). Every one of the 30 imported rows is
      outside its question's promise, so the catalog-strategy suite runs the same cases as before.
      The two new promises also exclude catalog cases the importer had already kept: 23 rows of
      Kth Smallest whose trees are not search trees. Each of the five questions' promise tests now
      pins the cases its promise keeps and excludes over the whole catalog list, in the counts
      42 (Two Sum), 62 (Two Sum II), 36 (Kth Smallest), 3 (Maximum Prime Difference) and 88
      (N-Repeated Element). Proof: deleting `KthSmallestElementInABSTPromise`'s rank check makes
      its pinned count and its guarantee assertion fail, and restoring the file byte for byte
      passes; the same holds for `MaximumPrimeDifferencePromise`'s prime check.
    - For every reason whose cases break a stated constraint, import the cases instead, and give each
      affected question a promise (`<Question>Promise.IsKeptBy`) stating that constraint, as P0.1
      did for Ugly Number III. The recorded outputs stay as the dataset gives them.
    - Keep a drop only where the case cannot be expressed at all: the reference failed
      (`ReferenceFailed`), the input does not parse or names other inputs (`InputNotSplit`,
      `NamesDiffer`, `NotTranslatable`), or it repeats an earlier case (`Duplicate`). Each kept
      reason's comment says why no promise can carry it.
    - LC 2246's cases with `s` longer than `parent` (P2.5-W3's note) are decided here the same way.
    - Where one pass cannot finish, split by reason or by batches of questions, writing the split
      here.
  - Territory: `DSAExperimentation.LeetCode.Catalog.Sync/**` and its tests; the snapshot files the
    re-import changes; the promise files and `[LeetCodeQuestion]` lines of affected solutions; this
    item.
  - Done when:
    - no case is dropped for a reason a promise can carry, and the item records the counts per reason
      before and after;
    - every newly kept case is either outside its question's promise or answered correctly by every
      strategy that reaches it;
    - gate PASS; lint clean.
  - Must not:
    - change a recorded output to make a strategy pass, or a question's semantics;
    - state a promise wider than the constraint the statement gives;
    - treat a strategy's wrong answer on a valid case as a promise (§21.5: a defect stays a defect).
  - Proof: re-import with one promise removed: its newly kept cases must fail `CatalogCaseTests`;
    restore it byte for byte.
  - Measurement record (2026-12-04, recorded before anything changed). A probe read the
    two Hugging Face JSONL files the importer's default sources name through `DatasetCaseConverter`
    for every question file, compared the kept cases with `Snapshot/Cases/Dataset/`, and wrote each
    dropped case with its question, its index in the question's dataset row, its reason and the
    detail that decided it. 866 questions are covered and 76,190 cases kept; every question's kept
    list is identical to its stored file, so the snapshot's kept cases are exactly what this
    release imports. The drops, by reason:

    | reason | cases | questions |
    | --- | --- | --- |
    | Duplicate | 3,673 | 854 |
    | ReferenceFailed | 3,592 | 215 |
    | OutOfBounds | 2,403 | 301 |
    | NotOfDeclaredType | 309 | 78 |
    | AnswerNotOfDeclaredType | 216 | 16 |
    | NoAnswer | 31 | 5 |
    | NamesDiffer | 17 | 3 |
    | NotTranslatable | 17 | 7 |
    | InputNotSplit | 0 | 0 |

    The four constraint-breaking reasons, every dropped case by its 0-based index in the question's
    dataset row and the constraint that case breaks. An OutOfBounds row names the bound the
    catalog's own `LeetCodeBounds` read and the case violates; a NotOfDeclaredType row names the
    parameter and declared type the value does not fit; an AnswerNotOfDeclaredType or NoAnswer row
    names the declared return type.

    - AnswerNotOfDeclaredType `baseball-game` cases 25, 42, 68: returnType=integer.
    - AnswerNotOfDeclaredType `burst-balloons` cases 25: returnType=integer.
    - AnswerNotOfDeclaredType `coin-change-ii` cases 10, 18, 26, 31, 32, 33, 34, 36, 37, 38, 42, 43, 44, 45, 47, 48, 50, 52, 53, 55, 60, 65, 67, 71, 74, 76, 80, 81, 83, 84, 86, 88, 93, 94, 95, 99, 102, 103, 109, 111, 113, 114, 116, 118, 119, 122, 123: returnType=integer.
    - AnswerNotOfDeclaredType `combination-sum-iv` cases 0, 11, 12, 16, 18, 20, 24, 25, 26, 28, 29, 38, 40, 41, 42, 44, 46, 47, 52, 54, 56, 60, 62, 63, 64, 65, 67, 74, 76, 80, 81, 85, 87, 90, 92, 100, 105, 106, 108, 109, 110, 111: returnType=integer.
    - AnswerNotOfDeclaredType `convert-binary-number-in-a-linked-list-to-integer` cases 52: returnType=integer.
    - AnswerNotOfDeclaredType `decode-ways` cases 22, 31, 52, 53, 56, 57, 62, 63, 65, 70, 74, 80, 89, 91, 93, 95, 97, 98, 102, 104, 106, 107, 108, 118, 126, 128, 141, 142, 143, 145, 149, 158, 159, 160, 172, 173: returnType=integer.
    - AnswerNotOfDeclaredType `different-ways-to-add-parentheses` cases 153: returnType=list<integer>.
    - AnswerNotOfDeclaredType `distinct-subsequences` cases 63: returnType=integer.
    - AnswerNotOfDeclaredType `maximum-product-difference-between-two-pairs` cases 84: returnType=integer.
    - AnswerNotOfDeclaredType `maximum-product-subarray` cases 18, 22, 41, 70: returnType=integer.
    - AnswerNotOfDeclaredType `minimum-score-triangulation-of-polygon` cases 84: returnType=integer.
    - AnswerNotOfDeclaredType `number-of-digit-one` cases 20, 26, 69: returnType=integer.
    - AnswerNotOfDeclaredType `product-of-array-except-self` cases 12, 14, 18, 21, 22, 24, 26, 31, 32, 34, 38, 39, 40, 44, 45, 46, 49, 50, 53, 54, 55, 56, 60, 61, 62, 65, 72, 80, 92, 93, 98: returnType=integer[].
    - AnswerNotOfDeclaredType `replace-non-coprime-numbers-in-array` cases 23, 43, 54, 63, 76, 89, 93, 95, 113, 117, 119, 120: returnType=list<integer>.
    - AnswerNotOfDeclaredType `reverse-bits` cases 9: returnType=integer.
    - AnswerNotOfDeclaredType `unique-paths` cases 0, 6, 10, 11, 12, 16, 17, 18, 19, 20, 21, 22, 23, 25, 27, 32, 33, 36, 37, 39, 40, 41, 43, 44, 46, 47, 49, 51, 52, 53, 54: returnType=integer.
    - NoAnswer `kth-smallest-element-in-a-bst` cases 12, 24, 25, 31, 33, 42, 46, 52, 55, 61, 63, 66, 75: returnType=integer.
    - NoAnswer `maximum-prime-difference` cases 30, 32, 50: returnType=integer.
    - NoAnswer `n-repeated-element-in-size-2n-array` cases 43: returnType=integer.
    - NoAnswer `two-sum-ii-input-array-is-sorted` cases 29, 42, 43, 46, 53, 76: returnType=integer[].
    - NoAnswer `two-sum` cases 1, 33, 41, 47, 63, 75, 76, 78: returnType=integer[].
    - NotOfDeclaredType `add-digits` cases 20, 23, 24, 25, 28, 30, 32, 33, 34, 35, 36, 38, 39, 42, 44, 47, 48, 50, 51, 52, 54, 55, 57, 58, 59, 61, 62, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74: num:integer.
    - NotOfDeclaredType `all-elements-in-two-binary-search-trees` cases 95: root1:TreeNode, root2:TreeNode.
    - NotOfDeclaredType `all-paths-from-source-to-target` cases 13: graph:integer[][].
    - NotOfDeclaredType `assign-cookies` cases 51: s:integer[].
    - NotOfDeclaredType `assign-cookies` cases 71: g:integer[], s:integer[].
    - NotOfDeclaredType `balance-a-binary-search-tree` cases 44, 56, 69: root:TreeNode.
    - NotOfDeclaredType `baseball-game` cases 67: operations:string[].
    - NotOfDeclaredType `car-fleet-ii` cases 84, 88, 97, 109: cars:integer[][].
    - NotOfDeclaredType `check-if-it-is-a-good-array` cases 85: nums:integer[].
    - NotOfDeclaredType `check-if-it-is-a-straight-line` cases 68: coordinates:integer[][].
    - NotOfDeclaredType `check-if-the-rectangle-corner-is-reachable` cases 33: circles:integer[][].
    - NotOfDeclaredType `closest-nodes-queries-in-a-binary-search-tree` cases 47: root:TreeNode.
    - NotOfDeclaredType `contains-duplicate-ii` cases 69, 83: nums:integer[].
    - NotOfDeclaredType `contains-duplicate-iii` cases 164, 170: valueDiff:integer.
    - NotOfDeclaredType `contains-duplicate-iii` cases 56: nums:integer[].
    - NotOfDeclaredType `count-non-decreasing-subarrays-after-k-operations` cases 67: k:integer.
    - NotOfDeclaredType `count-of-range-sum` cases 14, 45, 49, 65, 87, 94, 96, 103: lower:integer, upper:integer.
    - NotOfDeclaredType `count-of-range-sum` cases 97: nums:integer[], lower:integer, upper:integer.
    - NotOfDeclaredType `delete-node-in-a-bst` cases 62, 132: root:TreeNode.
    - NotOfDeclaredType `detonate-the-maximum-bombs` cases 37, 63: bombs:integer[][].
    - NotOfDeclaredType `divide-two-integers` cases 41: divisor:integer.
    - NotOfDeclaredType `evaluate-reverse-polish-notation` cases 31: tokens:string[].
    - NotOfDeclaredType `expression-add-operators` cases 24: target:integer.
    - NotOfDeclaredType `find-a-value-of-a-mysterious-function-closest-to-target` cases 30: arr:integer[].
    - NotOfDeclaredType `find-minimum-time-to-reach-last-room-ii` cases 44: moveTime:integer[][].
    - NotOfDeclaredType `find-the-length-of-the-longest-common-prefix` cases 18, 23, 24, 31, 34, 36, 39, 40, 48, 49, 51, 55, 57, 59, 62, 64, 72, 77, 79, 84, 89, 95, 101, 106, 108, 117: arr2:integer[].
    - NotOfDeclaredType `find-the-length-of-the-longest-common-prefix` cases 88, 104: arr1:integer[], arr2:integer[].
    - NotOfDeclaredType `happy-number` cases 29, 48: n:integer.
    - NotOfDeclaredType `increasing-order-search-tree` cases 10, 39, 51, 77: root:TreeNode.
    - NotOfDeclaredType `incremental-memory-leak` cases 35, 65: memory1:integer, memory2:integer.
    - NotOfDeclaredType `incremental-memory-leak` cases 38: memory1:integer.
    - NotOfDeclaredType `insert-into-a-binary-search-tree` cases 17, 42, 49, 70: root:TreeNode, val:integer.
    - NotOfDeclaredType `insert-into-a-binary-search-tree` cases 57: val:integer.
    - NotOfDeclaredType `integer-to-english-words` cases 34, 37, 55, 64: num:integer.
    - NotOfDeclaredType `koko-eating-bananas` cases 1, 101: h:integer.
    - NotOfDeclaredType `largest-triangle-area` cases 13, 36, 50, 100: points:integer[][].
    - NotOfDeclaredType `last-stone-weight` cases 113: stones:integer[].
    - NotOfDeclaredType `least-operators-to-express-number` cases 37, 42, 43, 47, 57, 58, 72, 88, 104, 106, 112, 119, 125: target:integer.
    - NotOfDeclaredType `make-array-empty` cases 102: nums:integer[].
    - NotOfDeclaredType `maximum-balanced-subsequence-sum` cases 72, 103: nums:integer[].
    - NotOfDeclaredType `maximum-elegance-of-a-k-length-subsequence` cases 28: items:integer[][].
    - NotOfDeclaredType `maximum-genetic-difference-query` cases 41: queries:integer[][].
    - NotOfDeclaredType `maximum-number-of-darts-inside-of-a-circular-dartboard` cases 42, 126, 131: r:integer.
    - NotOfDeclaredType `maximum-number-of-darts-inside-of-a-circular-dartboard` cases 8, 37, 63, 119: darts:integer[][].
    - NotOfDeclaredType `maximum-number-of-groups-getting-fresh-donuts` cases 27: groups:integer[].
    - NotOfDeclaredType `maximum-segment-sum-after-removals` cases 46: nums:integer[].
    - NotOfDeclaredType `maximum-students-taking-exam` cases 2: seats:character[][].
    - NotOfDeclaredType `maximum-xor-of-two-numbers-in-an-array` cases 7, 17, 20, 28, 55, 99: nums:integer[].
    - NotOfDeclaredType `minimize-deviation-in-array` cases 58: nums:integer[].
    - NotOfDeclaredType `minimum-deletions-to-make-array-divisible` cases 70: nums:integer[], numsDivide:integer[].
    - NotOfDeclaredType `minimum-distance-between-bst-nodes` cases 52: root:TreeNode.
    - NotOfDeclaredType `minimum-lines-to-represent-a-line-chart` cases 28: stockPrices:integer[][].
    - NotOfDeclaredType `minimum-number-of-arrows-to-burst-balloons` cases 58: points:integer[][].
    - NotOfDeclaredType `minimum-number-of-days-to-eat-n-oranges` cases 173: n:integer.
    - NotOfDeclaredType `number-of-1-bits` cases 12, 21, 48, 64, 65, 68, 91, 96, 97, 101, 103: n:integer.
    - NotOfDeclaredType `number-of-digit-one` cases 30, 48: n:integer.
    - NotOfDeclaredType `number-of-flowers-in-full-bloom` cases 46: flowers:integer[][], people:integer[].
    - NotOfDeclaredType `partition-list` cases 38: x:integer.
    - NotOfDeclaredType `perfect-rectangle` cases 76: rectangles:integer[][].
    - NotOfDeclaredType `power-of-four` cases 4, 22, 25, 26, 28, 32, 34, 37, 39, 40, 42, 44, 45, 46, 52, 53, 57: n:integer.
    - NotOfDeclaredType `power-of-three` cases 27, 30, 31, 40, 51, 54, 73: n:integer.
    - NotOfDeclaredType `power-of-two` cases 27, 42, 49, 59, 73, 76, 85, 88, 92, 94: n:integer.
    - NotOfDeclaredType `prime-palindrome` cases 26: n:integer.
    - NotOfDeclaredType `product-of-array-except-self` cases 19: nums:integer[].
    - NotOfDeclaredType `recover-binary-search-tree` cases 50: root:TreeNode.
    - NotOfDeclaredType `rectangle-area-ii` cases 30: rectangles:integer[][].
    - NotOfDeclaredType `rectangle-overlap` cases 36, 45, 64, 78, 96, 99: rec2:integer[].
    - NotOfDeclaredType `reverse-bits` cases 2, 4, 5, 8, 10, 14, 16, 20, 23, 25, 26, 29, 31, 33, 34, 35, 36, 37, 40, 43: n:integer.
    - NotOfDeclaredType `reverse-integer` cases 35, 36, 42, 44, 46, 50, 53, 55, 56, 60: x:integer.
    - NotOfDeclaredType `rotate-list` cases 44: k:integer.
    - NotOfDeclaredType `search-a-2d-matrix-ii` cases 21: matrix:integer[][].
    - NotOfDeclaredType `search-a-2d-matrix-ii` cases 39: matrix:integer[][], target:integer.
    - NotOfDeclaredType `search-insert-position` cases 38, 68: target:integer.
    - NotOfDeclaredType `separate-squares-ii` cases 15, 17, 18, 25, 29, 35, 56, 79, 95, 102: squares:integer[][].
    - NotOfDeclaredType `shortest-subarray-with-sum-at-least-k` cases 59: k:integer.
    - NotOfDeclaredType `single-number-ii` cases 33: nums:integer[].
    - NotOfDeclaredType `single-number-iii` cases 13, 18, 29, 53, 90: nums:integer[].
    - NotOfDeclaredType `split-the-array-to-make-coprime-products` cases 83: nums:integer[].
    - NotOfDeclaredType `sqrtx` cases 11, 12, 13, 19, 25, 28, 33, 35, 55, 58, 66: x:integer.
    - NotOfDeclaredType `string-transformation` cases 13, 22, 33, 85: k:long.
    - NotOfDeclaredType `subarray-product-less-than-k` cases 98: nums:integer[].
    - NotOfDeclaredType `subarray-with-elements-greater-than-varying-threshold` cases 45, 93: threshold:integer.
    - NotOfDeclaredType `the-skyline-problem` cases 40: buildings:integer[][].
    - NotOfDeclaredType `trim-a-binary-search-tree` cases 14: root:TreeNode, low:integer, high:integer.
    - NotOfDeclaredType `trim-a-binary-search-tree` cases 27, 28: root:TreeNode.
    - NotOfDeclaredType `two-sum` cases 32: nums:integer[], target:integer.
    - NotOfDeclaredType `validate-binary-search-tree` cases 19, 32: root:TreeNode.
    - OutOfBounds `3sum-closest` cases 56: -1000 <= nums[i] <= 1000.
    - OutOfBounds `3sum-with-multiplicity` cases 23, 63: 0 <= arr[i] <= 100.
    - OutOfBounds `airplane-seat-assignment-probability` cases 14, 16, 18, 26, 29, 30: 1 <= n <= 100000.
    - OutOfBounds `ambiguous-coordinates` cases 21, 26, 27, 37, 44, 51, 56, 57, 62, 64, 66, 75, 76, 78, 90: 4 <= s.length <= 12.
    - OutOfBounds `array-partition` cases 83, 93: -10000 <= nums[i] <= 10000.
    - OutOfBounds `assign-cookies` cases 10, 18, 114: 1 <= g.length <= 30000.
    - OutOfBounds `backspace-string-compare` cases 0, 11, 16, 17, 22, 37, 44, 54, 56, 73, 78, 90, 96, 100, 103, 104, 105: 1 <= s.length, t.length <= 200.
    - OutOfBounds `beautiful-towers-i` cases 29, 39, 75, 79, 112, 119: 1 <= heights[i] <= 1000000000.
    - OutOfBounds `beautiful-towers-ii` cases 82: 1 <= maxHeights[i] <= 1000000000.
    - OutOfBounds `best-time-to-buy-and-sell-stock-iv` cases 10, 14: 1 <= k <= 100.
    - OutOfBounds `best-time-to-buy-and-sell-stock-with-cooldown` cases 60: 0 <= prices[i] <= 1000.
    - OutOfBounds `best-time-to-buy-and-sell-stock-with-transaction-fee` cases 8, 9, 23, 51, 57, 59, 66, 76, 79, 96: 1 <= prices[i] < 50000.
    - OutOfBounds `binary-search` cases 30, 32, 34, 44, 50, 58, 68, 75, 77, 79, 80, 81, 90, 95, 107, 108, 109, 114: -10000 < nums[i], target < 10000.
    - OutOfBounds `burst-balloons` cases 46, 51, 52, 58, 69: 0 <= nums[i] <= 100.
    - OutOfBounds `calculate-amount-paid-in-taxes` cases 37, 48, 96: 0 <= income <= 1000.
    - OutOfBounds `camelcase-matching` cases 70: 1 <= queries[i].length <= 100.
    - OutOfBounds `capacity-to-ship-packages-within-d-days` cases 19, 27, 36, 45, 73, 74: 1 <= weights[i] <= 500.
    - OutOfBounds `chalkboard-xor-game` cases 28, 38, 62, 95, 99, 105: 0 <= nums[i] < 65536.
    - OutOfBounds `check-if-a-word-occurs-as-a-prefix-of-any-word-in-a-sentence` cases 105: 1 <= searchWord.length <= 10.
    - OutOfBounds `check-if-digits-are-equal-in-string-after-operations-i` cases 20: 3 <= s.length <= 100.
    - OutOfBounds `check-if-it-is-a-good-array` cases 37, 57, 61, 64, 82, 104, 109, 126, 134: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `check-if-it-is-a-straight-line` cases 56: -10000 <= coordinates[i][0], coordinates[i][1] <= 10000.
    - OutOfBounds `check-if-point-is-reachable` cases 63: 1 <= targetX, targetY <= 1000000000.
    - OutOfBounds `closest-divisors` cases 24, 26, 39, 51: 1 <= num <= 1000000000.
    - OutOfBounds `closest-nodes-queries-in-a-binary-search-tree` cases 4, 8, 9, 14, 18, 21, 25, 26, 32, 34, 35, 40, 43, 46, 50, 53, 57: 1 <= queries[i] <= 1000000.
    - OutOfBounds `closest-subsequence-sum` cases 0, 4, 11, 18, 55, 61, 66, 82, 88: 1 <= nums.length <= 40.
    - OutOfBounds `closest-subsequence-sum` cases 44, 51, 90: -10000000 <= nums[i] <= 10000000.
    - OutOfBounds `coin-change-ii` cases 5, 25, 40, 41, 106, 107: 0 <= amount <= 5000.
    - OutOfBounds `coin-change` cases 41, 45, 52, 58, 62, 66, 77, 80, 105: 0 <= amount <= 10000.
    - OutOfBounds `combination-sum-ii` cases 11, 12, 13, 14, 17, 18, 22, 24, 33, 37, 43, 45, 63, 70, 71, 78, 81, 84, 93: 1 <= target <= 30.
    - OutOfBounds `combination-sum-ii` cases 58, 60, 83, 97: 1 <= candidates[i] <= 50;1 <= target <= 30.
    - OutOfBounds `combination-sum-iii` cases 7, 10, 20, 22, 52: 1 <= n <= 60.
    - OutOfBounds `combination-sum-iv` cases 30: 1 <= target <= 1000.
    - OutOfBounds `combination-sum` cases 0, 10, 16, 17, 21, 22, 23, 24, 31, 34, 42, 44, 53, 59, 60, 79, 92, 96: 2 <= candidates[i] <= 40.
    - OutOfBounds `combination-sum` cases 26, 33, 40, 46, 50, 54, 58, 61, 63, 65, 67, 73, 74, 77, 99, 104, 105, 109, 113, 115, 116: 1 <= target <= 40.
    - OutOfBounds `combination-sum` cases 27, 29, 30, 37, 41, 45, 48, 49, 52, 56, 66, 68, 72, 75, 78, 82, 89, 94, 95, 97, 102, 103, 108, 110: 2 <= candidates[i] <= 40;1 <= target <= 40.
    - OutOfBounds `concatenated-words` cases 30: 1 <= words[i].length <= 30.
    - OutOfBounds `constrained-subsequence-sum` cases 82: -10000 <= nums[i] <= 10000.
    - OutOfBounds `construct-binary-search-tree-from-preorder-traversal` cases 52, 59, 64: 1 <= preorder[i] <= 1000.
    - OutOfBounds `contains-duplicate-ii` cases 73, 85, 100: -1000000000 <= nums[i] <= 1000000000.
    - OutOfBounds `contains-duplicate-iii` cases 140: 2 <= nums.length <= 100000.
    - OutOfBounds `contains-duplicate-iii` cases 29, 55, 62, 82, 85, 124, 188: -1000000000 <= nums[i] <= 1000000000.
    - OutOfBounds `contains-duplicate-iii` cases 35, 44, 76, 111, 166, 176, 219: 0 <= valueDiff <= 1000000000.
    - OutOfBounds `contains-duplicate-iii` cases 7, 14, 139, 189, 216, 225: -1000000000 <= nums[i] <= 1000000000;0 <= valueDiff <= 1000000000.
    - OutOfBounds `contains-duplicate` cases 17, 22, 58: -1000000000 <= nums[i] <= 1000000000.
    - OutOfBounds `continuous-subarrays` cases 47, 48, 69, 73, 75, 81, 88, 133, 140, 175, 176, 189, 201: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `count-all-possible-routes` cases 1, 11, 12, 18, 21, 25, 26, 29, 34, 36, 37, 38, 41, 45, 50, 53, 57, 62, 63, 64, 66, 68, 69, 71, 73, 75, 76, 79, 82, 83, 85, 86, 90, 95, 97, 102: 1 <= fuel <= 200.
    - OutOfBounds `count-almost-equal-pairs-ii` cases 44, 45, 95, 108, 129: 1 <= nums[i] < 10000000.
    - OutOfBounds `count-array-pairs-divisible-by-k` cases 93: 1 <= nums[i], k <= 100000.
    - OutOfBounds `count-connected-components-in-lcm-graph` cases 31, 75, 82, 90, 94: 1 <= threshold <= 200000.
    - OutOfBounds `count-non-decreasing-subarrays-after-k-operations` cases 12, 16, 20, 24, 45, 64, 87, 98, 116, 128: 1 <= k <= 1000000000.
    - OutOfBounds `count-non-decreasing-subarrays-after-k-operations` cases 55, 85: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `count-number-of-balanced-permutations` cases 48, 72: 2 <= num.length <= 80.
    - OutOfBounds `count-pairs-with-xor-in-a-range` cases 5, 6, 8, 9, 10, 21, 24, 25, 29, 39, 43, 49, 50, 55, 57, 58, 63, 64, 68, 70, 80, 82, 85, 86, 92: 1 <= nums[i] <= 20000.
    - OutOfBounds `count-prefix-and-suffix-pairs-i` cases 2, 6, 7, 8, 35, 39, 40, 44, 48, 56, 57, 58, 59, 60, 61, 62, 64, 68, 70, 77, 78, 79, 83, 85, 88, 96, 97, 99, 101, 105, 106, 111, 112: 1 <= words[i].length <= 10.
    - OutOfBounds `count-primes` cases 17, 22, 23: 0 <= n <= 5000000.
    - OutOfBounds `count-subarrays-with-fixed-bounds` cases 7: 1 <= nums[i], minK, maxK <= 1000000.
    - OutOfBounds `count-the-number-of-square-free-subsets` cases 3, 5, 8, 11, 19, 22, 27, 30, 31, 34, 35, 36, 40, 42, 44, 48, 50, 53, 55, 56, 58, 61, 63, 64, 66, 68, 69, 71, 72, 73, 76, 77, 80, 81, 83, 84, 88, 89, 90, 91, 92, 96, 99, 102, 103, 108: 1 <= nums[i] <= 30.
    - OutOfBounds `create-maximum-number` cases 61, 65, 75, 96: 0 <= nums1[i], nums2[i] <= 9.
    - OutOfBounds `cyclically-rotating-a-grid` cases 18, 25, 51, 53: 1 <= k <= 1000000000.
    - OutOfBounds `daily-temperatures` cases 17, 20, 27, 28, 29, 32, 37, 38, 39, 43, 46, 48, 49, 55, 60, 63, 66, 68, 71, 74, 77, 78, 81, 82, 85, 88, 94, 97, 98, 99, 101, 103: 30 <= temperatures[i] <= 100.
    - OutOfBounds `decode-string` cases 42, 107, 115, 131, 137: 1 <= s.length <= 30.
    - OutOfBounds `delete-duplicate-folders-in-system` cases 17, 23, 25, 39, 48, 52, 60, 62: 1 <= paths[i][j].length <= 10.
    - OutOfBounds `delete-greatest-value-in-each-row` cases 17, 46, 59, 60, 65, 76: 1 <= grid[i][j] <= 100.
    - OutOfBounds `different-ways-to-add-parentheses` cases 34, 44, 80, 123, 175, 183, 197: 1 <= expression.length <= 20.
    - OutOfBounds `distinct-echo-substrings` cases 1: 1 <= text.length <= 2000.
    - OutOfBounds `distinct-prime-factors-of-product-of-array` cases 2, 28, 33, 35, 43, 47, 48, 50, 51, 52, 55, 58, 63, 64, 67, 73, 74, 81, 89, 90, 91, 92, 93, 96, 98, 99, 100, 104, 105, 112, 114, 115: 2 <= nums[i] <= 1000.
    - OutOfBounds `distinct-subsequences` cases 4, 8, 16: 1 <= s.length, t.length <= 1000.
    - OutOfBounds `divisor-game` cases 25: 1 <= n <= 1000.
    - OutOfBounds `elimination-game` cases 61: 1 <= n <= 1000000000.
    - OutOfBounds `evaluate-division` cases 50: 0 < values[i] <= 20.
    - OutOfBounds `extra-characters-in-a-string` cases 69: 1 <= dictionary.length <= 50.
    - OutOfBounds `fair-distribution-of-cookies` cases 15, 33: 1 <= cookies[i] <= 100000.
    - OutOfBounds `fair-distribution-of-cookies` cases 39, 51, 63, 80, 97: 2 <= cookies.length <= 8.
    - OutOfBounds `final-prices-with-a-special-discount-in-a-shop` cases 25, 52, 63, 67, 83, 97, 106: 1 <= prices[i] <= 1000.
    - OutOfBounds `find-a-value-of-a-mysterious-function-closest-to-target` cases 28, 71, 91, 93: 1 <= arr[i] <= 1000000;0 <= target <= 10000000.
    - OutOfBounds `find-a-value-of-a-mysterious-function-closest-to-target` cases 42, 46, 57, 60, 61, 82, 84, 85, 86: 1 <= arr[i] <= 1000000.
    - OutOfBounds `find-all-possible-recipes-from-given-supplies` cases 9, 18, 22, 25, 26, 28, 29, 31, 32, 34, 37, 41, 42, 44, 45, 51, 53, 54, 55, 58, 59, 63, 68, 69, 76, 79, 81, 82, 85, 87, 91, 94, 95, 99, 103: 1 <= recipes[i].length, ingredients[i][j].length, supplies[k].length <= 10.
    - OutOfBounds `find-beautiful-indices-in-the-given-array-i` cases 56, 98: 1 <= a.length, b.length <= 10.
    - OutOfBounds `find-greatest-common-divisor-of-array` cases 21, 23, 28, 50, 51, 52, 55, 61, 70, 74, 81, 83, 89, 93, 104, 106, 111, 112: 1 <= nums[i] <= 1000.
    - OutOfBounds `find-minimum-time-to-finish-all-jobs` cases 21: 1 <= jobs[i] <= 10000000.
    - OutOfBounds `find-minimum-time-to-reach-last-room-i` cases 17: 0 <= moveTime[i][j] <= 1000000000.
    - OutOfBounds `find-number-of-ways-to-reach-the-k-th-stair` cases 45: 0 <= k <= 1000000000.
    - OutOfBounds `find-subarray-with-bitwise-or-closest-to-k` cases 108: 1 <= nums[i] <= 1000000000;1 <= k <= 1000000000.
    - OutOfBounds `find-subarray-with-bitwise-or-closest-to-k` cases 14, 75, 79, 91, 98: 1 <= k <= 1000000000.
    - OutOfBounds `find-subarray-with-bitwise-or-closest-to-k` cases 43, 70, 104: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `find-substring-with-given-hash-value` cases 0, 2, 13, 16, 17, 18, 19, 20, 22, 25, 26, 31, 32, 34, 36, 37, 38, 39, 40, 41, 46, 52, 53, 54, 56, 57, 59, 60, 62, 63, 65, 67, 68, 69, 70, 72, 73, 74, 76, 81, 86, 88, 89, 90, 91, 93, 94, 96: 1 <= power, modulo <= 1000000000.
    - OutOfBounds `find-the-count-of-monotonic-pairs-i` cases 25, 45, 57, 74, 84, 91, 95, 98: 1 <= nums[i] <= 50.
    - OutOfBounds `find-the-count-of-monotonic-pairs-ii` cases 24, 32, 47, 63, 70, 71: 1 <= nums[i] <= 1000.
    - OutOfBounds `find-the-index-of-the-first-occurrence-in-a-string` cases 16, 23, 76, 104, 105: 1 <= haystack.length, needle.length <= 10000.
    - OutOfBounds `find-the-k-th-character-in-string-game-ii` cases 14: 1 <= operations.length <= 100.
    - OutOfBounds `find-the-k-th-character-in-string-game-ii` cases 96: 1 <= k <= 100000000000000.
    - OutOfBounds `find-the-length-of-the-longest-common-prefix` cases 9, 16, 27, 30, 32, 35, 38, 43, 47, 63, 66, 67, 68, 73, 74, 76, 78, 80, 82, 90, 100, 102, 105, 110, 111, 116, 118, 120: 1 <= arr1[i], arr2[i] <= 100000000.
    - OutOfBounds `find-the-number-of-subsequences-with-equal-gcd` cases 10, 19, 20, 22, 23, 26, 28, 35, 36, 39, 44, 46, 47, 53, 74, 87, 103, 104, 105: 1 <= nums[i] <= 200.
    - OutOfBounds `find-the-number-of-ways-to-place-people-i` cases 37, 39, 79, 101: 0 <= points[i][0], points[i][1] <= 50.
    - OutOfBounds `find-the-shortest-superstring` cases 20, 61, 87, 94: 1 <= words.length <= 12.
    - OutOfBounds `find-the-sum-of-subsequence-powers` cases 8, 25, 31, 36, 40: -100000000 <= nums[i] <= 100000000.
    - OutOfBounds `find-the-winning-player-in-coin-game` cases 77, 98: 1 <= x, y <= 100.
    - OutOfBounds `find-triangular-sum-of-an-array` cases 15, 31, 63, 86: 0 <= nums[i] <= 9.
    - OutOfBounds `first-unique-character-in-a-string` cases 10: 1 <= s.length <= 100000.
    - OutOfBounds `four-divisors` cases 100: 1 <= nums[i] <= 100000.
    - OutOfBounds `gcd-sort-of-an-array` cases 5, 8, 142, 153: 2 <= nums[i] <= 100000.
    - OutOfBounds `greatest-common-divisor-of-strings` cases 74, 85, 158: 1 <= str1.length, str2.length <= 1000.
    - OutOfBounds `greatest-common-divisor-traversal` cases 55, 65, 80, 89, 91: 1 <= nums[i] <= 100000.
    - OutOfBounds `groups-of-strings` cases 21, 35, 39: 1 <= words[i].length <= 26.
    - OutOfBounds `h-index` cases 38: 0 <= citations[i] <= 1000.
    - OutOfBounds `height-checker` cases 51, 52, 78: 1 <= heights.length <= 100.
    - OutOfBounds `height-checker` cases 81: 1 <= heights[i] <= 100.
    - OutOfBounds `house-robber-iv` cases 46, 76: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `house-robber` cases 17, 21, 25, 48, 58, 94, 114: 0 <= nums[i] <= 400.
    - OutOfBounds `how-many-numbers-are-smaller-than-the-current-number` cases 42, 75: 0 <= nums[i] <= 100.
    - OutOfBounds `insert-into-a-binary-search-tree` cases 69: -100000000 <= val <= 100000000.
    - OutOfBounds `ipo` cases 34, 62: 0 <= profits[i] <= 10000.
    - OutOfBounds `jump-game-v` cases 11, 18, 41, 102: 1 <= arr[i] <= 100000.
    - OutOfBounds `k-divisible-elements-subarrays` cases 8, 37, 40, 53, 63, 65, 77, 86, 103, 118, 119, 127, 133: 1 <= nums[i], p <= 200.
    - OutOfBounds `kth-smallest-amount-with-single-denomination-combination` cases 0, 2, 3, 4, 6, 8, 12, 21, 26, 32, 35, 37, 38, 39, 43, 44, 46, 50, 51, 53, 54, 55, 57, 58, 59, 60, 64, 65, 66, 67, 68, 69, 72, 73, 75, 76, 78, 79, 82, 84, 85, 87, 89, 90, 93, 96, 97, 98, 104, 106, 107, 108: 1 <= coins[i] <= 25.
    - OutOfBounds `largest-component-size-by-common-factor` cases 63, 80: 1 <= nums[i] <= 100000.
    - OutOfBounds `largest-perimeter-triangle` cases 60, 69: 1 <= nums[i] <= 1000000.
    - OutOfBounds `last-stone-weight-ii` cases 19, 26, 27, 32, 37, 38, 41, 42, 51, 52, 79, 90, 96: 1 <= stones[i] <= 100.
    - OutOfBounds `last-stone-weight` cases 6, 35, 53, 55, 68, 69, 92, 97, 99, 101, 116, 117, 118: 1 <= stones.length <= 30.
    - OutOfBounds `last-stone-weight` cases 62, 67, 70, 82, 108: 1 <= stones[i] <= 1000.
    - OutOfBounds `least-operators-to-express-number` cases 21, 23, 32, 38, 69, 78, 83, 84, 85, 86, 89, 92, 100, 103, 107, 120, 121, 140, 150, 153, 159: 1 <= target <= 200000000.
    - OutOfBounds `letter-combinations-of-a-phone-number` cases 8, 41, 68, 79: 1 <= digits.length <= 4.
    - OutOfBounds `longest-binary-subsequence-less-than-or-equal-to-k` cases 0, 21, 26, 38, 39, 59, 66, 77, 85: 1 <= k <= 1000000000.
    - OutOfBounds `longest-common-prefix-of-k-strings-after-removal` cases 167: 1 <= words[i].length <= 10000.
    - OutOfBounds `longest-common-subsequence` cases 15, 17, 23, 97, 108: 1 <= text1.length, text2.length <= 1000.
    - OutOfBounds `longest-common-suffix-queries` cases 22, 25, 58: 1 <= wordsContainer[i].length <= 5000;1 <= wordsQuery[i].length <= 5000.
    - OutOfBounds `longest-common-suffix-queries` cases 48: 1 <= wordsQuery[i].length <= 5000.
    - OutOfBounds `longest-consecutive-sequence` cases 33, 34, 53, 55, 56, 74, 82, 102, 107, 108, 111, 124: -1000000000 <= nums[i] <= 1000000000.
    - OutOfBounds `longest-continuous-subarray-with-absolute-diff-less-than-or-equal-to-limit` cases 21, 25, 63, 70, 97, 156: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `longest-increasing-subsequence-ii` cases 67, 69, 84, 90: 1 <= nums[i], k <= 100000.
    - OutOfBounds `longest-increasing-subsequence` cases 33: -10000 <= nums[i] <= 10000.
    - OutOfBounds `longest-nice-substring` cases 8, 30, 37, 44, 45, 46, 47, 53, 64, 65, 66, 70, 73, 76, 77, 78, 80, 81, 83, 94, 96, 112, 115, 118, 120, 121, 130, 131, 143, 151: 1 <= s.length <= 100.
    - OutOfBounds `longest-repeating-character-replacement` cases 3: 1 <= s.length <= 100000.
    - OutOfBounds `longest-substring-with-at-least-k-repeating-characters` cases 3: 1 <= s.length <= 10000.
    - OutOfBounds `longest-word-in-dictionary` cases 65, 114: 1 <= words[i].length <= 30.
    - OutOfBounds `make-array-elements-equal-to-zero` cases 105: 0 <= nums[i] <= 100.
    - OutOfBounds `make-array-empty` cases 96, 104: -1000000000 <= nums[i] <= 1000000000.
    - OutOfBounds `make-lexicographically-smallest-array-by-swapping-elements` cases 0, 10, 48: 1 <= limit <= 1000000000.
    - OutOfBounds `make-lexicographically-smallest-array-by-swapping-elements` cases 42, 115, 126: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `matchsticks-to-square` cases 26, 30, 73, 74: 1 <= matchsticks.length <= 15.
    - OutOfBounds `max-chunks-to-make-sorted-ii` cases 129: 0 <= arr[i] <= 100000000.
    - OutOfBounds `max-sum-of-rectangle-no-larger-than-k` cases 24, 73, 87, 166, 187: -100 <= matrix[i][j] <= 100.
    - OutOfBounds `max-value-of-equation` cases 42: 0 <= k <= 200000000.
    - OutOfBounds `maximum-and-minimum-sums-of-at-most-size-k-subsequences` cases 86, 92: 0 <= nums[i] <= 1000000000.
    - OutOfBounds `maximum-and-sum-of-array` cases 16, 22, 72, 83: 1 <= numSlots <= 9.
    - OutOfBounds `maximum-and-sum-of-array` cases 39, 42, 64, 71, 73, 74, 75, 79: 1 <= nums[i] <= 15.
    - OutOfBounds `maximum-and-sum-of-array` cases 85: 1 <= numSlots <= 9;1 <= nums[i] <= 15.
    - OutOfBounds `maximum-area-rectangle-with-point-constraints-i` cases 21, 22, 23, 24, 25, 28, 29, 32, 33, 34, 35, 37, 41, 42, 43, 44, 45, 48, 50, 53, 54, 56, 57, 58, 59, 60, 64, 65, 66, 67, 68, 69, 70, 75, 78, 79, 80, 82, 83, 84, 85, 86, 87, 89: 1 <= points.length <= 10.
    - OutOfBounds `maximum-area-rectangle-with-point-constraints-ii` cases 22, 29, 98: 0 <= xCoord[i], yCoord[i] <= 80000000.
    - OutOfBounds `maximum-balanced-subsequence-sum` cases 53: -1000000000 <= nums[i] <= 1000000000.
    - OutOfBounds `maximum-binary-tree` cases 44, 58, 68, 74, 117: 0 <= nums[i] <= 1000.
    - OutOfBounds `maximum-gap` cases 41, 57, 94, 106: 0 <= nums[i] <= 1000000000.
    - OutOfBounds `maximum-ice-cream-bars` cases 23, 27: 1 <= costs[i] <= 100000.
    - OutOfBounds `maximum-length-of-repeated-subarray` cases 99, 104: 0 <= nums1[i], nums2[i] <= 100.
    - OutOfBounds `maximum-nesting-depth-of-the-parentheses` cases 6, 21, 51, 67, 76, 80, 81, 93, 96, 104, 105: 1 <= s.length <= 100.
    - OutOfBounds `maximum-number-of-coins-you-can-get` cases 38, 56, 73, 79: 1 <= piles[i] <= 10000.
    - OutOfBounds `maximum-number-of-darts-inside-of-a-circular-dartboard` cases 1, 43, 89, 108: 1 <= r <= 5000.
    - OutOfBounds `maximum-number-of-fish-in-a-grid` cases 46, 55, 57, 63, 77, 82, 97: 0 <= grid[i][j] <= 10.
    - OutOfBounds `maximum-number-of-moves-to-kill-all-pawns` cases 86: 1 <= positions.length <= 15.
    - OutOfBounds `maximum-number-of-operations-with-the-same-score-ii` cases 50, 95: 1 <= nums[i] <= 1000.
    - OutOfBounds `maximum-number-of-points-from-grid-queries` cases 20, 49, 51, 86, 87, 88: 1 <= grid[i][j], queries[i] <= 1000000.
    - OutOfBounds `maximum-number-of-robots-within-budget` cases 0: 1 <= chargeTimes[i], runningCosts[i] <= 100000.
    - OutOfBounds `maximum-number-of-visible-points` cases 12, 15, 22, 23, 98, 99: 0 <= angle < 360.
    - OutOfBounds `maximum-points-after-collecting-coins-from-all-nodes` cases 31, 35, 60: 0 <= coins[i] <= 10000.
    - OutOfBounds `maximum-prime-difference` cases 17, 34, 35, 36, 39, 42, 43, 45, 46, 47, 48, 49, 51: 1 <= nums[i] <= 100.
    - OutOfBounds `maximum-product-difference-between-two-pairs` cases 5, 91: 1 <= nums[i] <= 10000.
    - OutOfBounds `maximum-product-of-the-length-of-two-palindromic-subsequences` cases 18, 29, 39, 40, 44, 46, 49, 53, 54, 55, 56, 60, 61, 63, 64, 65, 72, 76, 79, 81: 2 <= s.length <= 12.
    - OutOfBounds `maximum-product-subarray` cases 3, 38, 65, 77, 81, 85, 87: -10 <= nums[i] <= 10.
    - OutOfBounds `maximum-score-words-formed-by-letters` cases 4: 1 <= words[i].length <= 15;0 <= score[i] <= 10.
    - OutOfBounds `maximum-score-words-formed-by-letters` cases 54: 1 <= words[i].length <= 15.
    - OutOfBounds `maximum-score-words-formed-by-letters` cases 62: 1 <= words.length <= 14;0 <= score[i] <= 10.
    - OutOfBounds `maximum-score-words-formed-by-letters` cases 9, 11, 14, 17, 20, 24, 33, 45, 46, 51, 60, 68, 71, 74: 0 <= score[i] <= 10.
    - OutOfBounds `maximum-segment-sum-after-removals` cases 25, 87: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `maximum-strong-pair-xor-i` cases 105: 1 <= nums.length <= 50.
    - OutOfBounds `maximum-strong-pair-xor-i` cases 17, 21, 28, 29, 30, 31, 32, 33, 35, 38, 42, 46, 47, 48, 49, 51, 52, 54, 55, 56, 59, 65, 66, 67, 69, 71, 72, 77, 79, 80, 81, 83, 84, 86, 87, 88, 90, 92, 94, 95, 97, 99, 100, 102, 104, 107, 108, 110, 111, 114, 115, 117, 118, 120, 121, 124: 1 <= nums[i] <= 100.
    - OutOfBounds `maximum-strong-pair-xor-ii` cases 6, 24, 48, 50, 58, 72, 80, 84, 87, 96, 103, 106, 115, 127, 132: 1 <= nums[i] <= 1048575.
    - OutOfBounds `maximum-sum-of-subsequence-with-non-adjacent-elements` cases 75, 80: -100000 <= nums[i] <= 100000.
    - OutOfBounds `maximum-total-beauty-of-the-gardens` cases 10, 77: 1 <= newFlowers <= 10000000000.
    - OutOfBounds `maximum-total-beauty-of-the-gardens` cases 22, 28, 29, 95, 99: 1 <= flowers[i], target <= 100000.
    - OutOfBounds `maximum-width-ramp` cases 37: 0 <= nums[i] <= 50000.
    - OutOfBounds `maximum-xor-with-an-element-from-array` cases 17, 22, 44: 0 <= nums[j], xi, mi <= 1000000000.
    - OutOfBounds `median-of-two-sorted-arrays` cases 23, 24, 46, 73: -1000000 <= nums1[i], nums2[i] <= 1000000.
    - OutOfBounds `min-cost-climbing-stairs` cases 45, 61, 69, 73, 98: 0 <= cost[i] <= 999.
    - OutOfBounds `minimize-deviation-in-array` cases 29, 30, 59, 89, 101: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `minimize-manhattan-distances` cases 8, 53, 65: 1 <= points[i][0], points[i][1] <= 100000000.
    - OutOfBounds `minimize-the-maximum-of-two-arrays` cases 17, 44, 63, 77, 95, 96: 2 <= divisor1, divisor2 <= 100000.
    - OutOfBounds `minimum-absolute-difference-between-elements-with-constraint` cases 45, 49, 60, 68, 76, 124, 137, 155, 178: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `minimum-absolute-sum-difference` cases 48, 67, 85: 1 <= nums1[i], nums2[i] <= 100000.
    - OutOfBounds `minimum-add-to-make-parentheses-valid` cases 7: 1 <= s.length <= 1000.
    - OutOfBounds `minimum-cost-to-convert-string-i` cases 76, 79: 1 <= cost[i] <= 1000000.
    - OutOfBounds `minimum-cost-to-convert-string-ii` cases 56: 1 <= cost[i] <= 1000000.
    - OutOfBounds `minimum-cost-to-divide-array-into-subarrays` cases 61, 76: 1 <= nums[i], cost[i] <= 1000.
    - OutOfBounds `minimum-cost-tree-from-leaf-values` cases 11, 29, 31, 42, 45, 47, 50, 52, 68, 70, 73, 87, 95, 97, 102, 103: 1 <= arr[i] <= 15.
    - OutOfBounds `minimum-genetic-mutation` cases 9, 11, 12, 25, 26, 28, 36, 37, 38, 41, 44, 46, 49, 53, 55, 57, 61, 63, 65, 68, 72, 75, 78: 0 <= bank.length <= 10.
    - OutOfBounds `minimum-increments-for-target-multiples-in-an-array` cases 69, 142: 1 <= target.length <= 4.
    - OutOfBounds `minimum-interval-to-include-each-query` cases 48: 1 <= queries[j] <= 10000000.
    - OutOfBounds `minimum-moves-to-capture-the-queen` cases 24: 1 <= a, b, c, d, e, f <= 8.
    - OutOfBounds `minimum-number-of-coins-for-fruits` cases 23, 26, 29, 30, 38, 75, 84, 86, 117: 1 <= prices[i] <= 100000.
    - OutOfBounds `minimum-number-of-days-to-eat-n-oranges` cases 23: 1 <= n <= 2000000000.
    - OutOfBounds `minimum-number-of-increments-on-subarrays-to-form-a-target-array` cases 33, 48, 53, 64, 80: 1 <= target[i] <= 100000.
    - OutOfBounds `minimum-number-of-moves-to-seat-everyone` cases 51, 56, 61, 72, 82: 1 <= seats[i], students[j] <= 100.
    - OutOfBounds `minimum-number-of-work-sessions-to-finish-the-tasks` cases 8, 12, 13, 18, 22, 28, 37, 38, 42, 44, 46, 52, 79, 84, 96, 97, 109, 115: 1 <= tasks[i] <= 10.
    - OutOfBounds `minimum-one-bit-operations-to-make-integers-zero` cases 23, 43, 46: 0 <= n <= 1000000000.
    - OutOfBounds `minimum-possible-integer-after-at-most-k-adjacent-swaps-on-digits` cases 9, 45: 1 <= k <= 1000000000.
    - OutOfBounds `minimum-score-triangulation-of-polygon` cases 31, 36, 42, 49, 52, 55, 56, 62, 73, 75, 80, 86, 109: 1 <= values[i] <= 100.
    - OutOfBounds `minimum-size-subarray-sum` cases 55: 1 <= nums[i] <= 10000.
    - OutOfBounds `minimum-sum-of-values-by-dividing-array` cases 169: 1 <= nums[i] < 100000;0 <= andValues[j] < 100000.
    - OutOfBounds `minimum-sum-of-values-by-dividing-array` cases 51, 57, 59, 72, 80, 81, 85, 89, 92, 106, 118, 120, 122, 125, 136, 150, 154, 157, 159: 1 <= nums[i] < 100000.
    - OutOfBounds `minimum-time-to-break-locks-i` cases 22, 27, 62, 63, 88: 1 <= k <= 10.
    - OutOfBounds `minimum-time-to-break-locks-i` cases 7, 38, 117, 149: 1 <= strength[i] <= 1000000.
    - OutOfBounds `minimum-time-to-visit-a-cell-in-a-grid` cases 98: 0 <= grid[i][j] <= 100000.
    - OutOfBounds `minimum-xor-sum-of-two-arrays` cases 31, 76: 0 <= nums1[i], nums2[i] <= 10000000.
    - OutOfBounds `most-frequent-prime` cases 11, 13, 14, 20, 24, 25, 26, 29, 33, 35, 41, 43, 47, 54, 63, 66, 67, 72, 76, 78, 80: 1 <= mat[i][j] <= 9.
    - OutOfBounds `n-repeated-element-in-size-2n-array` cases 24, 27, 46: 0 <= nums[i] <= 10000.
    - OutOfBounds `nth-magical-number` cases 7, 13, 18, 26, 33, 37, 42, 47, 52, 54, 56, 70, 74, 77, 78, 80, 81, 84, 85, 87, 88, 96, 100: 2 <= a, b <= 40000.
    - OutOfBounds `number-of-1-bits` cases 0: 1 <= n <= 2147483647.
    - OutOfBounds `number-of-beautiful-integers-in-the-range` cases 58, 83: 0 < k <= 20.
    - OutOfBounds `number-of-common-factors` cases 30, 43, 54, 58, 75, 76, 78, 92: 1 <= a, b <= 1000.
    - OutOfBounds `number-of-different-subsequences-gcds` cases 8, 25, 94: 1 <= nums[i] <= 200000.
    - OutOfBounds `number-of-digit-one` cases 41, 55, 58, 72: 0 <= n <= 1000000000.
    - OutOfBounds `number-of-distinct-roll-sequences` cases 11: 1 <= n <= 10000.
    - OutOfBounds `number-of-flowers-in-full-bloom` cases 44, 65: 1 <= people[i] <= 1000000000.
    - OutOfBounds `number-of-increasing-paths-in-a-grid` cases 21, 23, 25, 35, 58, 70, 71: 1 <= grid[i][j] <= 100000.
    - OutOfBounds `number-of-matching-subsequences` cases 37: 1 <= words[i].length <= 50.
    - OutOfBounds `number-of-pairs-satisfying-inequality` cases 8, 18, 25, 26, 43, 70, 80, 101: -10000 <= diff <= 10000.
    - OutOfBounds `number-of-subarrays-that-match-a-pattern-i` cases 12, 77, 85: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `number-of-subarrays-with-and-value-of-k` cases 44, 92: 0 <= nums[i], k <= 1000000000.
    - OutOfBounds `number-of-valid-words-for-each-puzzle` cases 1, 4, 5, 6, 7, 8, 9, 10, 12, 14, 18, 20, 26, 28, 29, 30, 32, 34, 43, 46, 50, 52, 53, 57, 58, 60, 61, 63, 65, 67: 4 <= words[i].length <= 50.
    - OutOfBounds `number-of-ways-to-paint-n-3-grid` cases 21: 1 <= n <= 5000.
    - OutOfBounds `number-of-ways-to-reach-a-position-after-exactly-k-steps` cases 1, 2, 6, 16, 26, 28, 31, 37, 43, 46, 51, 60, 67, 71, 73, 84, 89, 90: 1 <= startPos, endPos, k <= 1000.
    - OutOfBounds `number-of-ways-to-wear-different-hats-to-each-other` cases 1, 4, 72: 1 <= hats[i][j] <= 40.
    - OutOfBounds `odd-even-jump` cases 22, 143, 152, 163, 173, 189: 0 <= arr[i] < 100000.
    - OutOfBounds `open-the-lock` cases 0, 18: 1 <= deadends.length <= 500.
    - OutOfBounds `palindrome-partitioning` cases 9, 32, 42, 50, 51, 65, 78, 85, 93, 94, 110, 114, 118, 124, 129, 132, 135, 139, 142: 1 <= s.length <= 16.
    - OutOfBounds `palindromic-substrings` cases 8: 1 <= s.length <= 1000.
    - OutOfBounds `partition-array-into-two-arrays-to-minimize-sum-difference` cases 41, 88: -10000000 <= nums[i] <= 10000000.
    - OutOfBounds `partition-equal-subset-sum` cases 12, 14, 15, 16, 19, 20, 32, 36, 42, 47, 50, 56, 63, 64, 65, 73, 75, 79, 84, 85: 1 <= nums[i] <= 100.
    - OutOfBounds `partition-to-k-equal-sum-subsets` cases 18: 1 <= nums[i] <= 10000.
    - OutOfBounds `path-with-minimum-effort` cases 46: 1 <= heights[i][j] <= 1000000.
    - OutOfBounds `peak-index-in-a-mountain-array` cases 30, 49, 75, 79, 82: 0 <= arr[i] <= 1000000.
    - OutOfBounds `permutations-ii` cases 73: -10 <= nums[i] <= 10.
    - OutOfBounds `permutations-iv` cases 46, 87: 1 <= k <= 1000000000000000.
    - OutOfBounds `permutations` cases 1, 6, 13, 14, 17, 25, 26, 31, 34, 39, 40, 41, 50, 51, 61: -10 <= nums[i] <= 10.
    - OutOfBounds `poor-pigs` cases 13, 21, 24, 39, 45, 70, 85, 97: 1 <= buckets <= 1000.
    - OutOfBounds `prime-palindrome` cases 10, 19, 24, 42, 43, 47, 53: 1 <= n <= 100000000.
    - OutOfBounds `prison-cells-after-n-days` cases 31, 64: 1 <= n <= 1000000000.
    - OutOfBounds `product-of-array-except-self` cases 20, 23, 30, 35, 57, 59, 73: -30 <= nums[i] <= 30.
    - OutOfBounds `properties-graph` cases 37: 1 <= properties[i][j] <= 100.
    - OutOfBounds `race-car` cases 9, 13, 17, 35, 37: 1 <= target <= 10000.
    - OutOfBounds `rectangle-overlap` cases 93, 109: -1000000000 <= rec1[i], rec2[i] <= 1000000000.
    - OutOfBounds `regular-expression-matching` cases 19, 64, 89, 92, 110, 131: 1 <= p.length <= 20.
    - OutOfBounds `relative-sort-array` cases 52, 99: 0 <= arr1[i], arr2[i] <= 1000.
    - OutOfBounds `remove-linked-list-elements` cases 35: 0 <= val <= 50.
    - OutOfBounds `remove-outermost-parentheses` cases 6: 1 <= s.length <= 100000.
    - OutOfBounds `remove-sub-folders-from-the-filesystem` cases 19, 57: 2 <= folder[i].length <= 100.
    - OutOfBounds `repeated-string-match` cases 132: 1 <= a.length, b.length <= 10000.
    - OutOfBounds `replace-non-coprime-numbers-in-array` cases 125: 1 <= nums[i] <= 100000.
    - OutOfBounds `reveal-cards-in-increasing-order` cases 17, 55, 73: 1 <= deck[i] <= 1000000.
    - OutOfBounds `rotate-image` cases 20: -1000 <= matrix[i][j] <= 1000.
    - OutOfBounds `rotate-list` cases 64: 0 <= k <= 2000000000.
    - OutOfBounds `search-a-2d-matrix-ii` cases 14: -1000000000 <= matrix[i][j] <= 1000000000;-1000000000 <= target <= 1000000000.
    - OutOfBounds `search-a-2d-matrix` cases 137: -10000 <= matrix[i][j], target <= 10000.
    - OutOfBounds `search-in-a-binary-search-tree` cases 58: 1 <= val <= 10000000.
    - OutOfBounds `search-insert-position` cases 40, 101, 111: -10000 <= nums[i] <= 10000;-10000 <= target <= 10000.
    - OutOfBounds `search-insert-position` cases 55: -10000 <= target <= 10000.
    - OutOfBounds `select-cells-in-grid-with-maximum-score` cases 30, 41, 44, 72, 92: 1 <= grid[i][j] <= 100.
    - OutOfBounds `shift-2d-grid` cases 23, 28, 53, 62: -1000 <= grid[i][j] <= 1000.
    - OutOfBounds `shopping-offers` cases 2, 25, 32, 43, 45, 48, 49, 56, 58, 59, 61, 71, 77, 89: 0 <= price[i], needs[i] <= 10.
    - OutOfBounds `shopping-offers` cases 20, 22, 33, 39, 50, 54, 65, 69, 73, 75, 79, 82, 91: 0 <= price[i], needs[i] <= 10;0 <= special[i][j] <= 50.
    - OutOfBounds `shopping-offers` cases 34, 60, 67, 68, 87, 90: 0 <= special[i][j] <= 50.
    - OutOfBounds `short-encoding-of-words` cases 1, 7, 8, 27, 33, 34, 36, 37, 39, 42, 44, 45, 46, 52, 56, 57, 63, 64, 69, 71, 72, 81, 83, 84, 85, 86, 87, 89, 91, 97, 98, 101, 102, 111, 112, 114: 1 <= words[i].length <= 7.
    - OutOfBounds `shortest-matching-substring` cases 22: 1 <= s.length <= 100000.
    - OutOfBounds `shortest-subarray-with-sum-at-least-k` cases 28, 51: 1 <= k <= 1000000000.
    - OutOfBounds `shortest-subarray-with-sum-at-least-k` cases 44: -100000 <= nums[i] <= 100000.
    - OutOfBounds `single-number` cases 7, 10, 12, 13, 27, 28, 32, 42, 45, 48, 60, 70, 71, 72, 74, 77, 80, 83, 90, 91, 102, 104, 106: -30000 <= nums[i] <= 30000.
    - OutOfBounds `smallest-integer-divisible-by-k` cases 36, 39, 40, 44, 45, 46, 47, 50, 58, 60, 61, 64, 66, 68, 73, 74, 80, 81, 86, 89: 1 <= k <= 100000.
    - OutOfBounds `smallest-sufficient-team` cases 26, 31, 39, 41, 47, 58, 70, 75: 1 <= req_skills[i].length <= 16;1 <= people[i][j].length <= 16.
    - OutOfBounds `sort-characters-by-frequency` cases 11: 1 <= s.length <= 500000.
    - OutOfBounds `sorted-gcd-pair-queries` cases 29, 36: 1 <= nums[i] <= 50000.
    - OutOfBounds `soup-servings` cases 7, 16, 37: 0 <= n <= 1000000000.
    - OutOfBounds `special-permutations` cases 47, 50, 60, 65, 86, 95, 96, 97, 99: 2 <= nums.length <= 14.
    - OutOfBounds `spiral-matrix` cases 49: -100 <= matrix[i][j] <= 100.
    - OutOfBounds `split-array-with-same-average` cases 28, 58: 0 <= nums[i] <= 10000.
    - OutOfBounds `split-array-with-same-average` cases 29, 31: 1 <= nums.length <= 30.
    - OutOfBounds `split-array-with-same-average` cases 73: 1 <= nums.length <= 30;0 <= nums[i] <= 10000.
    - OutOfBounds `split-the-array-to-make-coprime-products` cases 36, 79, 116: 1 <= nums[i] <= 1000000.
    - OutOfBounds `steps-to-make-array-non-decreasing` cases 39, 79, 81, 118: 1 <= nums[i] <= 1000000000.
    - OutOfBounds `stickers-to-spell-word` cases 20, 24, 27, 29, 38, 42, 44, 46, 48, 53, 55, 60, 61, 65, 72, 73, 75, 76, 77, 78, 81, 86, 90, 91, 95, 98, 99, 100, 103, 106, 113, 114, 117, 123, 125, 129, 132, 135, 139, 140, 141, 143, 144, 146, 147: 1 <= target.length <= 15.
    - OutOfBounds `stickers-to-spell-word` cases 21, 25, 37, 67, 111, 124: 1 <= stickers[i].length <= 10;1 <= target.length <= 15.
    - OutOfBounds `stone-game-ii` cases 39: 1 <= piles[i] <= 10000.
    - OutOfBounds `stone-game-iii` cases 27, 96: -1000 <= stoneValue[i] <= 1000.
    - OutOfBounds `stone-game-ix` cases 26, 27, 31, 68: 1 <= stones[i] <= 10000.
    - OutOfBounds `stone-game-v` cases 18, 30: 1 <= stoneValue[i] <= 1000000.
    - OutOfBounds `stone-game-vi` cases 35, 71, 102: 1 <= aliceValues[i], bobValues[i] <= 100.
    - OutOfBounds `stone-game-vii` cases 36, 37, 39, 49, 55, 58, 60, 61, 75, 77, 90, 92, 103: 1 <= stones[i] <= 1000.
    - OutOfBounds `stone-game-viii` cases 52, 57, 63, 71: -10000 <= stones[i] <= 10000.
    - OutOfBounds `stone-game` cases 12, 47, 61, 62, 65, 75, 76, 78, 89, 97, 105, 106, 110: 1 <= piles[i] <= 500.
    - OutOfBounds `string-matching-in-an-array` cases 38, 64, 90, 94: 1 <= words[i].length <= 30.
    - OutOfBounds `string-transformation` cases 17, 23, 26, 43, 44, 45, 67, 71, 73, 82: 1 <= k <= 1000000000000000.
    - OutOfBounds `subarray-product-less-than-k` cases 25, 33, 62, 83, 86, 110: 0 <= k <= 1000000.
    - OutOfBounds `subarray-product-less-than-k` cases 85: 1 <= nums[i] <= 1000.
    - OutOfBounds `subarray-sum-equals-k` cases 25, 27: -1000 <= nums[i] <= 1000.
    - OutOfBounds `subarray-with-elements-greater-than-varying-threshold` cases 25: 1 <= nums[i], threshold <= 1000000000.
    - OutOfBounds `subarrays-distinct-element-sum-of-squares-i` cases 100: 1 <= nums[i] <= 100.
    - OutOfBounds `subsets-ii` cases 51, 68, 70, 93, 95: 1 <= nums.length <= 10.
    - OutOfBounds `subsets` cases 12, 16, 31, 33, 34, 35, 36, 37, 40, 43, 44, 45, 49, 50, 64, 66, 67, 74, 75, 77, 80, 82, 83, 86, 90, 91, 92: -10 <= nums[i] <= 10.
    - OutOfBounds `sum-of-all-subset-xor-totals` cases 1, 13, 14, 19, 25, 26, 27, 28, 29, 31, 32, 34, 35, 37, 38, 39, 41, 42, 44, 45, 47, 48, 49, 50, 51, 52, 53, 54, 55, 57, 60, 61, 63, 64, 65, 67, 68, 69, 70, 71, 73, 74, 75, 76, 77, 78, 80, 83, 84, 85, 86, 87, 88, 89, 92, 93, 95, 98: 1 <= nums[i] <= 20.
    - OutOfBounds `sum-of-all-subset-xor-totals` cases 30, 43: 1 <= nums.length <= 12.
    - OutOfBounds `sum-of-all-subset-xor-totals` cases 46: 1 <= nums.length <= 12;1 <= nums[i] <= 20.
    - OutOfBounds `sum-of-subarray-minimums` cases 1, 19, 46, 47, 62, 70, 74, 90: 1 <= arr[i] <= 30000.
    - OutOfBounds `sum-of-total-strength-of-wizards` cases 59: 1 <= strength[i] <= 1000000000.
    - OutOfBounds `sum-of-two-integers` cases 19, 26, 43, 78: -1000 <= a, b <= 1000.
    - OutOfBounds `surface-area-of-3d-shapes` cases 67: 0 <= grid[i][j] <= 50.
    - OutOfBounds `tallest-billboard` cases 23, 38, 44, 63, 90: 1 <= rods.length <= 20.
    - OutOfBounds `tallest-billboard` cases 26: 1 <= rods.length <= 20;1 <= rods[i] <= 1000.
    - OutOfBounds `tallest-billboard` cases 8, 22, 30, 34, 41, 43, 45, 54, 57, 62, 65, 67, 70, 71, 85: 1 <= rods[i] <= 1000.
    - OutOfBounds `target-sum` cases 17, 19, 34, 53, 63, 70, 72: -1000 <= target <= 1000.
    - OutOfBounds `the-number-of-beautiful-subsets` cases 32, 33, 48, 50, 54, 63, 64, 67: 1 <= nums[i], k <= 1000.
    - OutOfBounds `the-number-of-good-subsets` cases 21, 23, 25, 28, 39, 41, 50, 51, 62, 63, 68, 75, 84, 86, 88, 93, 95: 1 <= nums[i] <= 30.
    - OutOfBounds `the-score-of-students-solving-math-expression` cases 36: 3 <= s.length <= 31.
    - OutOfBounds `the-score-of-students-solving-math-expression` cases 39, 78, 85: 0 <= answers[i] <= 1000.
    - OutOfBounds `three-divisors` cases 42, 43, 44, 45, 46, 47, 49, 52, 53, 54, 57, 59, 60, 61, 62, 65, 67, 69, 71, 72, 75, 77, 78, 80, 82, 83, 86, 87, 90, 91, 92, 93, 94, 97, 98, 99, 100, 102, 104, 105, 106, 107, 108, 109, 110, 111, 114, 115, 116, 117, 121, 122, 123, 124, 125, 126, 127, 128, 129, 131, 132, 133, 134, 135, 139, 142: 1 <= n <= 10000.
    - OutOfBounds `top-k-frequent-words` cases 22, 47: 1 <= words[i].length <= 10.
    - OutOfBounds `two-sum-ii-input-array-is-sorted` cases 17, 38: -1000 <= numbers[i] <= 1000.
    - OutOfBounds `two-sum-ii-input-array-is-sorted` cases 32, 33, 35, 55, 60, 66: -1000 <= target <= 1000.
    - OutOfBounds `two-sum` cases 16, 65: -1000000000 <= nums[i] <= 1000000000.
    - OutOfBounds `two-sum` cases 2, 43, 53, 56, 59, 68: -1000000000 <= target <= 1000000000.
    - OutOfBounds `type-of-triangle` cases 24: 1 <= nums[i] <= 100.
    - OutOfBounds `ugly-number-iii` cases 47, 81: 1 <= n, a, b, c <= 1000000000.
    - OutOfBounds `unique-3-digit-even-numbers` cases 30, 31, 33, 36, 40, 42, 45, 52, 54, 55, 58, 60, 62, 63, 65, 66, 75, 84, 90, 96, 101, 107, 108, 113, 120, 121, 123: 3 <= digits.length <= 10.
    - OutOfBounds `valid-anagram` cases 17, 36, 96: 1 <= s.length, t.length <= 50000.
    - OutOfBounds `valid-parentheses` cases 7: 1 <= s.length <= 10000.
    - OutOfBounds `vowels-game-in-a-string` cases 11: 1 <= s.length <= 100000.
    - OutOfBounds `vowels-of-all-substrings` cases 17: 1 <= word.length <= 100000.
    - OutOfBounds `water-and-jug-problem` cases 22, 48, 101, 117, 121, 154, 159: 1 <= x, y, target <= 1000.
    - OutOfBounds `wiggle-sort-ii` cases 42, 59, 105, 110: 0 <= nums[i] <= 5000.
    - OutOfBounds `word-break-ii` cases 12, 18, 25, 27, 43, 49, 50, 58, 66: 1 <= wordDict[i].length <= 10.
    - OutOfBounds `word-break-ii` cases 26, 28, 33, 37, 38, 40, 48, 69, 70: 1 <= s.length <= 20;1 <= wordDict[i].length <= 10.
    - OutOfBounds `word-break-ii` cases 9, 16, 20, 22, 31, 34, 35, 42, 51, 55, 57, 63: 1 <= s.length <= 20.
    - OutOfBounds `word-break` cases 32, 73: 1 <= wordDict[i].length <= 20.
    - OutOfBounds `word-search-ii` cases 16, 17, 24, 30, 46, 47, 50, 74, 77, 80: 1 <= words[i].length <= 10.
    - OutOfBounds `zigzag-grid-traversal-with-skip` cases 16, 23, 44, 63: 1 <= grid[i][j] <= 2500.
    - OutOfBounds `zuma-game` cases 227: 1 <= hand.length <= 5.

    Findings the split rests on:
    - All 301 OutOfBounds, 16 AnswerNotOfDeclaredType and 5 NoAnswer questions are enrolled.
      NotOfDeclaredType's 78 include `minimum-distance-between-bst-nodes`, which has no solution
      file, so no promise can be attached for it.
    - An OutOfBounds, AnswerNotOfDeclaredType or NoAnswer case's inputs read into the question's
      declared types, so a typed `IsKeptBy` can see them. A NotOfDeclaredType case's inputs cannot:
      `NotationReader.Read` throws on `num = 1010101010101010101` for an `int` (add-digits' 38
      cases), on `1.5` in an integer array or tree, and on `-1` in a `string[]`. The prescribed
      promise takes the strategy's parameter types, so no such case can reach one; the reason stays
      a drop unless the owner widens the mechanism (owner queue).
    - LC 2246's 37 length-breaking cases are not dropped today — only its one tree-breaking case is,
      which the existing promise already excludes — so its length half is a promise change, not a
      re-import.

- **P2.9 The hash-backed workloads' process-independent identity — DONE (2026-12-04; specified the
  same day; the first fix of the D16-D34 block and phase 2's own share of it; ran after the seven
  arm passes, needed no measurement part, and precedes P2.7-W2c's Hamming selection and the
  phase-2 audit).** Six
  hand-written benchmark classes build a different prepared state in every process: D21, D30 and D31
  from a `Set<string>` and a `HammingGraph`, D32 from a `HammingGraph`, D33 from a `Set<string>`, and
  D34 from a `StateGraph` and a rank table. Each was listed in
  `WorkloadFingerprintTests.KnownProcessDependent` until this item removed its entry, and that
  removal is how a fix is proved.
  - Why: §21.5 makes the realized fingerprint half of a workload's identity, because "equal
    specifications can produce different workloads", and states the rule this item exists to satisfy:
    "the same workload hashes the same everywhere", while a hand-written class whose fingerprints
    differ between two separate processes "is listed as a known case with its reason rather than
    silently excused". The D block records the cause — a hash table's bucket layout, and the order
    `HashMapStorage.SnapshotEntries` walks it in, follow hash codes that .NET seeds afresh in every
    process, with both string and `ValueTuple` keys — and the fix direction: "order the build (a
    sorted or insertion-ordered walk) so the workload is process-independent, or decide that an inert
    table's layout is outside the workload's identity and stop walking it." P2.7-M's M2a-2 record
    then measured the consequence on the phase's own class: `HammingValueDistance`'s `ValueVertex`
    arm read four different fingerprints across its four logs while allocating about half its
    control's bytes, so it was kept on no evidence, and the record says "making the fixture
    deterministic is a later pass's fix" — a fix no item owned. The six classes split by what the
    table's order is for: `HammingGraph.Build` wires its edges over the order it reads the nodes in
    (`HammingGraph.cs:63`), so the neighbour order, which is the timed workload, varies; in
    `StateGraph.Build` the map is only looked up (`JoinSuccessors`, `StateGraph.cs:82-99`, writes each
    node's successors in the space's own order), so only the fingerprint sees its layout; a
    `Set<string>` used for membership and a rank table used for lookup are the same inert case. For
    every class here the fix makes the table's order a function of its contents; none of them is
    excused by a known case and none weakens what the fingerprint states.
  - Change:
    - Add one process-independent string comparer, in the family a general computing fact belongs to
      (`Domain/Computing/Hashing/`, the exact name the pass chooses): an `IEqualityComparer<string>`
      whose equality is exactly `StringComparer.Ordinal`'s (null handling included), so it is
      interchangeable with the default for every lookup and answer, and whose `GetHashCode` is a
      written-out, fully specified function of the UTF-16 code units (FNV-1a over `char`s;
      `WorkloadHash`'s FNV is the benchmark project's own, which the library cannot and must not
      reach), so it is the same in every process and runtime. The type's doc states that property,
      and a test pins its value for fixed strings.
    - `HammingGraph.Build` gains an overload taking `IEqualityComparer<string>`; the graph's lookup
      map is built with it, so the `Values` order `Build` wires over, and therefore every node's
      `Neighbors` order, is a function of the values alone. The existing overload keeps its signature
      and delegates with `EqualityComparer<string>.Default`, so no existing caller changes.
    - `StateGraph<TState>.Build` and `StateSpaceVertices<TState, TSpace, TFilter>` gain an overload
      taking `IEqualityComparer<TState>`, and each type's `HashMap` is built with it. Their existing
      overloads and constructors keep their signatures and delegate with the default; no existing
      caller changes.
    - The six benchmark classes pass the comparer to every hash-backed construction in
      `[GlobalSetup]`: `WordLadderBenchmarks` and `WordLadderIIBenchmarks` (`Set<string>` and
      `HammingGraph`), `MinimumGeneticMutationBenchmarks` (the same two),
      `HammingValueDistanceBenchmarks` (`HammingGraph`), `HammingMutationSearchBenchmarks`
      (`Set<string>`) and `StateSpaceWalkBenchmarks` (`StateGraph` and `StateSpaceVertices`). `Set`
      already takes a comparer; if the bulk-seed form is wanted, add an items-and-comparer
      constructor rather than repeating the seed loop at each site.
    - Remove the six classes from `WorkloadFingerprintTests.KnownProcessDependent`; none may be
      added. Correct D29's recorded cause in the same commit: D29's class,
      `WalkingRobotSimulationBenchmarks`, holds a `Set<(int X, int Y)>`
      (`WalkingRobotSimulationBenchmarks.cs:24`, built at `:57-67`), not the Hamming graph both the
      registry reason and its D entry name, so its fix needs a process-independent tuple comparer and
      stays in the block's remainder with D16-D20 and D22-D28.
    - Mark D21, D30, D31, D32, D33 and D34 DONE with this item's commit, each naming what cleared it.
    - Add `MinimumGeneticMutationBenchmarks`, `WordLadderBenchmarks` and `WordLadderIIBenchmarks` to
      "Measurement pending (phase 2)" (the three phase-2 classes are already named). The comparer
      changes the hash function a timed lookup uses, so every one of the six classes is measured
      after this item in the measurement pass, with two independent `-aa` passes as the added-arm
      parts take theirs, and a row taken before it — M2a-2's `HammingValueDistance` rows included —
      is recorded as superseded.
  - Territory: the new comparer and its tests; `DataStructures/Graph/Hamming/HammingGraph.cs`,
    `DataStructures/Graph/States/StateGraph.cs` and `StateSpaceVertices.cs` with their tests;
    `DataStructures/Set/Set.cs` only if the items-and-comparer constructor is added; the six
    benchmark classes; the registry in `WorkloadFingerprintTests.cs`; "Deferred loose ends"'s D21 and
    D29 to D34 entries; "Measurement pending (phase 2)"; this item. No solution file and no catalog
    case changes.
  - Done when:
    - `WorkloadFingerprintTests.TwoProcesses_BuildTheSameFingerprints` passes with the six entries
      removed and none added, and D29 remains listed with its corrected reason;
    - the comparer's test pins a fixed hash for a fixed string, so a delegation to
      `string.GetHashCode` fails it, and shows equality with `StringComparer.Ordinal` on equal,
      unequal and null strings;
    - every Hamming and state consumer's existing tests pass with unchanged answers, the catalog is
      still 1,105, and every generated benchmark class still builds;
    - the six classes are named in "Measurement pending (phase 2)", their rows are taken after this
      item in a measurement pass, and M2a-2's `HammingValueDistance` rows are recorded superseded;
    - D21, D30, D31, D32, D33 and D34 are marked DONE, and D29's cause is corrected;
    - gate PASS; lint clean.
  - Must not:
    - change `HashMap`'s, `Set`'s or any structure's default comparer or `HashMapStorage`, or teach
      `FingerprintWalk` to skip a hash table's layout or contents — the fix is the workload's order,
      not a weaker identity;
    - hash with `string.GetHashCode`, `HashCode`, `ValueTuple`'s hash, object identity or any
      runtime-seeded value;
    - change a solution's timed call site (the added overloads leave every existing caller alone), a
      benchmark's arms, a problem's semantics or a recorded output;
    - add a class to `KnownProcessDependent`, or leave one there that the two-process test no longer
      needs;
    - move a consumer (that is P2.7-W2's), judge a row on one pass, or claim a row taken before this
      item;
    - take the D16-D20 or D22-D28 classes, or D29's fix, into this item.
  - Proof: the two-process test above holds for the six classes; remove the comparer from one class's
    `[GlobalSetup]` and its fingerprint differs again, restore the file byte for byte and it holds
    again; the comparer's pinned value fails if it delegates to the platform hash; `git diff` shows
    no file under `DSAExperimentation.LeetCode.Solutions/` and no catalog case changed.

### L12 phase 3: work items (written 2026-12-03; authorized once phase 2's audit is recorded)

Four items - P3.1 in two passes, P3.2 in one, P3.3's arms in two passes and its records in a third
(W1a and W1b, then W2), and P3.4 the phase's measurement pass between P3.3-W1b and P3.3-W2 - in
this order, the binary-tree specialization
experiments of §21.6 phase 3 and of the Graphs and Computation rows of "L12 recorded objectives": one
binary tree derived four ways, the binary-tree algorithm tier with the law and metamorphic suites
that hold the representations to the same tree, and the specialization-frontier experiment that
measures them together with D10's fold forms. They start only after phase 2's audit is recorded and
its findings reconciled with them; phase 2 finishing does not start phase 3. The owner made one
exception on 2026-12-04: phase 3's additive library items may start before phase 2's audit, in the
owner's own session, and that audit reconciles them (see "L12 loop decisions"). Their files land at
phase 2's final paths (`Graph/Dags/Trees/` after P2.1), and they build on P2.2's instance contracts,
P2.3's universes and dense guard, P2.4's child slots and P2.5's tier suites. P3.1 is split on
2026-12-04 into the form, its universe and the adapters (W1) and the slot view and successor
witnesses that read D35's settled shape (W2), so the owner's decision held only W2; it was answered
on 2026-12-04, and P3.2's in-order slots order reads the same settled shape. P3.3-W1 is split on
2026-12-04 into its two experiments, one benchmark class to a pass: the four derivations' controlled
substitution (W1a) and D10's five fold forms (W1b). The two classes share no fixture, no arm and no
test, and P3.4 already times each in a sub-pass of its own, so each half is a pass of its own size
and P3.3-W1b runs after W1a.

An item that changes timed code adds its benchmark classes to "Measurement pending (phase 3)" at the
end of this section; P3.4, the phase's measurement pass, measures them in two HEAD-only `-aa` passes,
each run its own A/A, because both classes are additive and no phase-base side carries their arms
(§21.5, §21.6). P3.3's W2 follows P3.4 and precedes the audit, so the form it ships is the form P3.4
measured.

- **P3.1 The neutral binary tree and its four derivations — DONE (2026-12-04, both passes; split
  2026-12-04 into P3.1-W1 and P3.1-W2; runs first in phase 3).** The item holds two passes: the form with its
  dense universe, its dedicated-tree adapter and the slots-to-tree bridge (W1), and the form's slot
  view with the three successor witnesses that read it in the shape D35 settled (W2). W1 runs first
  in phase 3; W2 runs after W1. Its why is unchanged:
  - Why: §21.6 phase 3 compares one binary tree derived four ways - from a general graph, from a DAG,
    from an n-ary tree, and as a dedicated binary tree (§21.4) - and §21.2 requires a catalog case to
    be read once into a neutral logical form, each representation built from it by an adapter outside
    the timed code, with the parser never choosing a representation. Neither exists. Today
    `LeetCodeWireFormat.ToBinaryTree` reads LeetCode's level-order notation straight into
    `BinaryTreeNode<int>`, so the parser fixes the representation; P2.2's instance contracts, P2.3's
    universes, P2.4's child slots and P2.5's tier suites name the four guarantees, but no
    representation presents the same tree under all of them, and no value-vertex tree can run the
    binary tier at all. §21.9's revision - an index under a topology that carries its storage is a
    node identity distinct from that storage - is what lets the three derived forms use the logical
    form's own arrays as their vertices' identity with no per-node object.
  - Why the split: D35 records that `IChildSlots`'s absent child is not expressible for an `int`
    vertex, so the form's slot view and the three successor witnesses that read the compacting
    bridge waited on the owner's decision, while the form's identity, validation, dense universe,
    adapter and bridge are buildable now and their proofs use the dedicated tree's class vertices,
    where absence is null. Holding the whole item behind D35 would have stalled phase 3's first pass
    for a reason half of it does not share; W1 is green on its own and W2 is green on W1. D35 was
    answered on 2026-12-04 (presence beside the read), so both passes build in that shape.

- **P3.1-W1 The form, its universe and the adapters — DONE (2026-12-04, the owner's session, before phase 2's audit by the owner's exception in "L12 loop decisions"; first of P3.1's two
  passes; runs first in phase 3).**
  - Why: the neutral logical form is the one input all four derivations are built from, and its
    validated construction is what makes a derived witness's tree promise hold by construction; the
    dense universe and the adapters are what let P2.3's universe overloads walk it and what build the
    dedicated representation from it outside the timed code (§21.2).
  - Change:
    - `BinaryTreeForm<TValue>` in `DataStructures/Graph/Dags/Trees/`: the neutral logical form, a
      sealed class over three arrays - each node a value, a left slot and a right slot, a slot absent
      (`-1`) or its child's node index. Its constructor validates the tree promise once: exactly one
      root, every slot in range, and every node reached exactly once from the root, so acyclicity,
      unique ancestry and connectivity hold by construction, as P2.6-W1a's `ParentArraySuccessors`
      validates its array at construction; it throws `ArgumentException` on a cycle, a second root,
      a node reached twice, an out-of-range slot and an unreachable node. `Count`, `Root`,
      `ValueAt(int)`, `LeftSlotOf(int)` and `RightSlotOf(int)`. A node's identity is its index within
      its form (§21.9), so no vertex type is added and two forms' vertices are never compared.
    - `BinaryTreeFormVertices<TValue>`: the form's `IDenseVertices<int>` (and so `IVertices<int>`) -
      `Count` the nodes, `VertexAt(i) = i`, `IndexOf(v) = v` - so P2.3's universe overloads and
      `DenseVisitGuard` run the derived form with an array visited set and no vertex map.
    - `SlotTreeSuccessors<TVertex, TSlots, TSource>` in
      `DataStructures/Graph/Contracts/Topologies/`: the bridge from a slots witness to the tree tier,
      an `ITreeSuccessors<TVertex, ChildSlotsChildren<TVertex, TSlots>>` returning P2.4's compacting
      view, over a `TSource : struct, IChildSlotsSource<TVertex, TSlots>` that makes each vertex's
      slot view. It is how the dedicated representation - P2.4's `BinaryTreeSlots<TValue>` over
      `BinaryTreeNode<TValue>`, with `BinaryTreeSlotsSource<TValue>` - reaches the graph, DAG and
      tree algorithms through one adapter, and it is the fourth derivation's successor value.
    - `BinaryTreeForm<TValue>.ToBinaryTreeNode()`: the adapter that builds the dedicated
      representation from the form - one `BinaryTreeNode<TValue>` per node with the slots wired left
      and right - so all four derivations are built from the one form, outside the timed code
      (§21.2). The reverse adapter, a form from LeetCode's level-order notation, is not library code:
      phase 4 builds it beside the catalog harness, and the tests' fixtures build forms directly.
  - Territory: `DataStructures/Graph/Dags/Trees/` for the form, its universe and its adapter;
    `DataStructures/Graph/Contracts/Topologies/SlotTreeSuccessors.cs`;
    `DSAExperimentation.Tests/DataStructures/Graph/Dags/Trees/**` and
    `DSAExperimentation.Tests/DataStructures/Graph/Contracts/Topologies/**` for the new tests and
    fixtures; `ARCHITECTURE.md` §3.2's contract list, §13.3's rows for `Graph/Dags/Trees/` and
    `Graph/Contracts/Topologies/` and §13.7's witness paragraph where the bridge is stated; §21.6 if
    a detail changes; this item. Nothing under `Algorithms/` is touched.
  - Done when:
    - the form, the universe, the bridge and the adapter exist, and every existing test project
      builds and passes unchanged;
    - the form's validation refuses each of its five malformed inputs with `ArgumentException`, and
      those fixtures are the suite's negative cases;
    - a walk of the form through P2.3's dense-guard overload, over a test-only successor fixture that
      reads the form's slots with `-1` for absence, visits every node once with no hash set, and a
      value-vertex probe observes value identity with no boxing;
    - the dedicated tree built by `ToBinaryTreeNode()`, walked through `SlotTreeSuccessors`, agrees
      with the form on the fixture node for node - the same node count, the same value at each index
      and each node's children at the same slots - and P2.5's tree suite passes over the dedicated
      tree's successor value;
    - gate PASS; lint clean.
  - Must not:
    - put LeetCode's notation in the library, or let the form know a problem, a catalog case or a
      level-order array: the adapter that reads a case is phase 4's;
    - change an existing public type, contract, witness or engine overload, or an existing call site;
    - make the form mutable or give it settable slots: the dedicated representation's mutability
      stays P2.4's `BinaryTreeSlots` and `IMutableChildSlots`;
    - build the form's slot view or its successor witnesses: those are W2's and read in D35's
      settled shape; the test-only successor is a fixture, not a library witness;
    - box a vertex, a children view or a universe, or claim a cost no benchmark measured;
    - decide any part of D35.
  - Proof: give the form a second root and its validation test must fail; point a slot at its own
    node and validation must refuse; remove `IDenseVertices` from `BinaryTreeFormVertices` and the
    dense-guard overload must stop compiling; make `SlotTreeSuccessors` return only slot 0 and the
    dedicated tree's agreement test must fail.

- **P3.1-W2 The form's slot view and its three successor witnesses — DONE (2026-12-04, the owner's
  session, by the owner's exception in "L12 loop decisions"; second of P3.1's two passes; D35 settled
  as presence beside the read, and runs after P3.1-W1).** Verified: the four-derivation agreement
  test, the DAG suite over `BinaryTreeFormDagSuccessors`, P2.5's tree suite over
  `BinaryTreeFormTreeSuccessors`, and the proof (the tree witness reading right before left fails the
  agreement test).
  - Why: the form is comparable at the graph, DAG and tree tiers only once its slots value and the
    three witnesses over it exist, each declaring exactly one tier so the compiler, not the caller,
    chooses what each tier may skip; their absence test is the compacting bridge's, which for the
    form's `int` vertex D35 settled: presence is asked before the value is read.
  - Change:
    - `BinaryTreeFormSlots<TValue>` beside the form: a readonly `IChildSlots<int>` over the form,
      slot 0 the left child and slot 1 the right, an absent child answered by presence rather than
      by a null - positional identity kept, which a compacted view loses - built in D35's settled
      shape: the contract carries `HasChildIn` beside `ChildIn`, and the view keeps this shape.
    - `BinaryTreeFormSuccessors<TValue>`, `BinaryTreeFormDagSuccessors<TValue>` and
      `BinaryTreeFormTreeSuccessors<TValue>` in the same folder: three readonly structs holding the
      form and implementing, respectively, P2.2's `ISuccessors`, `IDagSuccessors` and
      `ITreeSuccessors` over `int`, each returning P2.4's `ChildSlotsChildren<int,
      BinaryTreeFormSlots<TValue>>` - the one compacting view, left before right - so they are the
      same relation at three declared guarantees. D35 settled the absence test this bridge depends
      on: `ChildSlotsChildren` asks `HasChildIn` before it reads `ChildIn`, so over an `int` vertex an
      empty slot is reported empty and a walk cannot follow a phantom index.
  - Territory: `DataStructures/Graph/Dags/Trees/` for the slot view and the three witnesses;
    `DSAExperimentation.Tests/DataStructures/Graph/Dags/Trees/**` for the agreement tests and
    fixtures; `ARCHITECTURE.md` §13.7's witness paragraph for the three successor values; this item.
  - Done when:
    - the slot view and the three witnesses exist in D35's settled shape, and every existing test
      project builds and passes unchanged;
    - a fixture form's four derivations answer the same tree: the same node count and value set, each
      node's slots the same, and the three successor witnesses return the same children in the same
      order as the dedicated tree's `BinaryTreeSlots` read through `SlotTreeSuccessors`;
    - P2.5's tree suite passes over the form's tree successor value;
    - gate PASS; lint clean.
  - Must not:
    - decide D35 again or add a member beyond its settled shape: the contract's change is recorded
      and landed (`a04924a7`);
    - change the form, its universe, the bridge or the adapter (W1's), or an existing public type,
      contract, witness or engine overload;
    - declare a tier a witness's form does not keep - all three derived witnesses read a validated
      tree, but each declares only its own tier - or add a `class` constraint to a value-vertex path;
    - box a vertex, a children view or a universe, or claim a cost no benchmark measured;
    - change a solution, a benchmark's problem arms, the catalog or the harness.
  - Proof: make `BinaryTreeFormTreeSuccessors` return the slots right before left and the agreement
    test must fail.

- **P3.2 The binary-tree tier and its laws — DONE (2026-12-04, the owner's session, by the owner's
  exception in "L12 loop decisions"; runs after P3.1-W2).** Verified: the suite holds the dedicated
  tree's slots and the form's slots to every law; the right-before-left and right-dropping witnesses
  fail the search-order and permutation laws; every compatible matrix cell answers as the dedicated
  tree; the four proofs held (in-order reading right before left fails the order laws, dropping the
  right subtree fails the permutation law, a graph-only witness at the DAG fold is CS0315, and a
  diverged dedicated in-order fails the matrix test). Three readings are recorded in "L12 loop
  decisions".
  - Why: the four derivations are comparable only once the binary-tree algorithms exist over their
    contracts, and the tier they add is slot order. §21.6 phase 3 compares them "under the graph, DAG,
    tree and binary-tree algorithms wherever compatible", and §21.5 requires contract suites that
    state laws and metamorphic properties, its own example being that mirroring a binary tree keeps
    its height. Today in-order is written twice for one node type - `InOrderTraversal` in
    DataStructures for `BinarySearchTree`, and `InOrderReduceOrder<TValue>` for a reduce - and both
    read `BinaryTreeNode.Left` and `Right` directly, because `BinaryTreeChildren` compacts a missing
    slot away (`BinaryTreeChildren`'s own comment says why). A value-vertex or slots-represented tree
    therefore has no in-order at all, while pre-order and post-order already exist as the depth-first
    reduce order's `Enter` and `Exit` over the compacted children. Nothing holds the four derivations
    to the same orders, and nothing states the metamorphic properties the orders obey.
  - Change:
    - `IBinaryOrderStrategy<TVertex, TSlots>` in `Algorithms/Reducing/`: the binary tier's order
      axis, whose `Evaluate` receives a `TSource : struct, IChildSlotsSource<TVertex, TSlots>` - the
      value that makes each vertex's slot view - because the orders that need position are stated
      over a slots witness rather than over a successor value. `IReduceOrderStrategy` is left as
      P2.2 shapes it.
    - `InOrderSlotReduceOrder<TVertex, TSlots>` beside it: the in-order order over P2.4's
      `IChildSlots` - the left slot's subtree, the node, the right slot's subtree - firing `Enter`
      between the subtrees and never `Exit`, with the algebra's stop check chosen as
      `InOrderReduceOrder` chooses it, and the caller's tree precondition documented as that type
      documents it (the binary tier has no guard). `InOrderReduceOrder<TValue>` stays unchanged for
      the dedicated class node it was written for. Its `TSlots` is P2.4's `IChildSlots` in D35's
      settled shape: over the form's `int` vertex the absence test is the contract's presence member
      (`HasChildIn`), not a null, so this order and P3.1-W2's slots view read the same settled shape
      and the suite below is configured over it.
    - `Reduce.Binary` and `Reduce.BinaryFromAll` in `Algorithms/Reducing/`: the binary tier's entry
      points, `(TSource source, TVertex root)` and
      `(TSource source, IEnumerable<TVertex> roots)`, each with an order strategy and an algebra, in
      the full form (a caller-supplied seed) and the natural convenience (the algebra's seed) P2.2's
      entry points use.
      Pre-order and post-order need no new entry point: they are `Reduce.Tree` over
      `SlotTreeSuccessors` with the depth-first order, whose `Enter` is the pre-order moment and
      whose `Exit` the post-order one. The slot order is what the tree tier cannot express.
    - `BinaryTreeOrderContractTests` in `DSAExperimentation.Tests/Algorithms/Reducing/`, generic over
      the slots witness and handed a built fixture and its root, stating laws and metamorphic
      properties rather than agreement (§21.5): pre-order, in-order and post-order each visit every
      node exactly once; pre-order is the node then the left slot's subtree then the right slot's;
      post-order is the two subtrees then the node; in-order is the left slot's subtree, the node,
      the right slot's, and a binary search tree's form answers a non-decreasing value sequence in
      it; and mirroring the form - swapping every node's slots - keeps its size, height and diameter,
      maps in-order to the reverse sequence, and is an involution. Two negative fixtures - a
      test-only slots witness returning the right slot before the left, and one dropping a subtree -
      must fail the order laws, so the suite is proved against the defects it exists to catch.
    - The tier-compatibility matrix, in ARCHITECTURE §13.7 beside P2.5's per-witness paragraph: one
      row per derivation (graph, DAG, tree, dedicated) and one column per algorithm tier, each cell
      naming the machinery that tier removes or keeps - the graph tier's cycle-and-sharing defense
      (P2.2's guard, P2.3's dense guard where a universe exists), the DAG tier's memo for shared
      descendants, the tree tier's neither, and the binary tier's slot identity that the tree tier's
      compacted children cannot express. The dedicated representation is compatible with all four
      tiers through `SlotTreeSuccessors` and P2.4's `BinaryTreeSlots`; each derived form with exactly
      the tiers its witness declares.
    - Tests configure the suite over the dedicated tree's slots, over the form's slots, and hold
      every compatible cell of the matrix to the same answers as the dedicated reference.
  - Territory: `Algorithms/Reducing/` for the order contract, the in-order order and `Reduce.Binary`;
    `DSAExperimentation.Tests/Algorithms/Reducing/**`,
    `DSAExperimentation.Tests/DataStructures/Graph/Dags/Trees/**` and
    `DSAExperimentation.Tests/DataStructures/Graph/Contracts/Topologies/**` for the suite, its
    fixtures and the matrix tests; `ARCHITECTURE.md` §13.3's row for `Reducing/`, §13.7's paragraph
    and matrix, §21.6 if a detail changes; this item. Nothing in `DataStructures/` changes.
  - Done when:
    - the order contract, the in-order slots order and `Reduce.Binary` exist, and the existing
      in-order types are unchanged;
    - the suite holds the dedicated tree's slots and the form's slots to every law, and both
      negative fixtures fail it;
    - every compatible cell of the matrix answers exactly what the dedicated reference answers on
      the fixture, and an incompatible cell does not compile - the tier gate proved by a mutation,
      not asserted;
    - the matrix is in ARCHITECTURE §13.7 with each cell's machinery;
    - every existing test passes unchanged; gate PASS; lint clean.
  - Must not:
    - change `InOrderTraversal`, `InOrderReduceOrder`, `BinarySearchTree`, `BinaryTreeChildren`,
      `BinaryTreeTopology` or any solution's behavior;
    - remove the compaction from `ChildSlotsChildren`, or make the binary tier's order accept a
      compacted children view: slot identity is what it exists for;
    - add a visit guard to the binary tier, or let a DAG or tree tier take a weaker witness;
    - state agreement as correctness: the suite's laws stand on their own, and the cross-derivation
      comparison is a separate check;
    - add a benchmark class: P3.3's representation experiment times the order, and P3.3-W1a names
      that class in the pending list; nor run BenchmarkDotNet or claim a cost.
  - Proof: return the right slot before the left in `InOrderSlotReduceOrder` and the order laws must
    fail; drop the right subtree and the permutation law must fail; declare a graph-only witness
    where `DagFold` is constrained and the call must not compile; make the dedicated reference's
    in-order sequence differ from the form's and the matrix test must fail.

- **P3.3-W1 The experiment arms — DONE (2026-12-04, both passes; split 2026-12-04 into P3.3-W1a and
  P3.3-W1b, one benchmark class to a pass; P3.3's two arm passes, which run after P3.2).** The
  item holds two independent experiments: W1a builds the four derivations' controlled substitution
  and W1b builds D10's five fold forms. W1a runs first and W1b after it, and P3.4 times each in its
  own sub-pass. Its why is unchanged:
  - Why: §21.6 phase 3 requires the four derivations compared, §21.2's specialization frontier asks
    how much generality an implementation keeps before it costs something measurable, and §21.2
    leaves the exact format of a library experiment declaration open until the binary-tree
    experiments establish what it needs. D10 is the same question one layer down: `ZipFoldAlgebra`
    materializes two arrays at every node it combines, and the five ways of running the product fold
    must be compared with the product algebra kept. A normal pass may not run BenchmarkDotNet, so the
    arms are built here as additive benchmark-tier code and the phase's measurement pass times them.
  - Why the split: the two experiments share no fixture, no arm and no test - one walks the four
    derivations through the tier matrix, the other runs five fold forms over the dedicated tree - and
    P3.4 already measures each in a sub-pass of its own, so neither waits on the other's design. Each
    class is a pass of the size phase 2's arm passes landed one class at a time (P2.7-W1g to W1i),
    while one pass could not design, build and test both.

- **P3.3-W1a The representation experiment — DONE (2026-12-04, the owner's session, by the owner's
  exception in "L12 loop decisions"; first of P3.3-W1's two passes, runs after P3.2; `d08da8c9`).**
  Verified: eleven arms, one per compatible cell of P3.2's matrix, each answering the dedicated
  reference on both shapes at both sizes; the binary tier's two representations walk the same
  in-order sequence; `WorkloadFingerprintTests` holds the class's fingerprint across two processes;
  no BenchmarkDotNet run. Two readings are recorded in "L12 loop decisions".
  - Why: §21.6 phase 3 compares one binary tree derived four ways, and §21.2 asks what each added
    guarantee costs; the controlled substitution over P3.2's tier matrix is the experiment that
    answers it, and its arms are the rows P3.4-1 times.
  - Change:
    - `BinaryTreeRepresentationBenchmarks` in `DSAExperimentation.Benchmarks/StrategySwaps/`: the
      controlled-substitution experiment over P3.1's four derivations, one arm per compatible cell of
      P3.2's matrix - graph tier `Reduce.Graph` and the depth-first walk with
      `BinaryTreeFormVertices`' dense guard, DAG tier `DagFold.Fold`, tree tier `TreeFold.Fold` and
      the `TreeMetrics` that run it, binary tier `Reduce.Binary` in-order - on a balanced and a
      skewed form at two sizes, every arm answering the same size, height and in-order sequence. The
      dedicated tree P3.1-W1 builds is the baseline of every cell it shares. The forms and the
      dedicated tree are built in the setup, outside the timed region; each arm states its scope from
      what its code calls (§21.5, P0.5) and names its workload's specification and realized
      fingerprint (P0.6, P0.6-W3).
    - The class is named in "Measurement pending (phase 3)" under `StrategySwaps`. The arm types that
      exist only for the experiment are benchmark-tier types, not public library API, so P3.3-W2's
      selection changes no public surface.
  - Territory: `DSAExperimentation.Benchmarks/StrategySwaps/` for the class and its arm helpers;
    `DSAExperimentation.Benchmarks.Tests/` for the tests that hold each arm to its reference
    answer; this item. A library type is touched only where an arm needs an instance overload P2 or
    P3 did not add, and then only by adding that overload with the existing body.
  - Done when:
    - the class exists, every compatible cell of P3.2's matrix has its arm, and each arm returns
      what the dedicated reference returns on the fixture;
    - each arm's workload fingerprint is identical in two separate processes, or the class is listed
      as a known case with its reason (§21.5);
    - the pending list names the class;
    - no shipped consumer, solution or catalog path changes, and the catalog still holds its 1,105;
    - gate PASS; lint clean.
  - Must not:
    - run BenchmarkDotNet, or claim a cost the measurement pass has not produced;
    - vary more than one choice per comparison (§21.2's controlled substitution): an arm changes
      only the representation, every other dimension held constant;
    - change a problem's semantics or recorded output, a strategy, a public type or a test;
    - make an experiment arm a shipped path, or hand-edit a generated benchmark class;
    - hide the preparation - building a form or the dedicated tree - inside the timed region;
    - build the fold-form experiment, its arms or its tests: those are P3.3-W1b's.
  - Proof: every arm answers its reference on the fixture; build the same fingerprint in two
    processes and it must be identical; remove the dedicated reference arm and the matrix's shared
    answers are no longer checked, which the class's tests catch.

- **P3.3-W1b The fold-form experiment — DONE (2026-12-04, the owner's session, by the owner's
  exception in "L12 loop decisions"; second of P3.3-W1's two passes, runs after P3.3-W1a;
  `dcb167ea`).** Verified: the five fold forms and the hand-written reference answer the same height
  and size on both shapes at both sizes; removing the reference arm breaks the class's tests (CS1061);
  `WorkloadFingerprintTests` holds the class's fingerprint across two processes; no BenchmarkDotNet
  run. One reading is recorded in "L12 loop decisions".
  - Why: D10 needs the five ways of running the product fold compared before its outcome is decided
    (P3.3-W2), and §21.2's specialization frontier asks whether the form that eliminates the
    per-node allocation earns its place; the five arms are the rows P3.4-2 times.
  - Change:
    - `BinaryTreeFoldFormBenchmarks` in `DSAExperimentation.Benchmarks/StrategySwaps/`: D10's five
      ways of running the height-and-size product fold on the dedicated tree - today's materialized
      projections, projected child views read without copying, incremental combination, a binary
      fold combining two child results directly over P2.4's slots, and a hand-fused product algebra
      - on balanced and skewed trees at two sizes, with the dedicated tree's hand-written recursion
      as the reference arm.
    - The class is named in "Measurement pending (phase 3)" under `StrategySwaps`. The arm types
      that exist only for the experiment are benchmark-tier types, not public library API, so
      P3.3-W2's selection changes no public surface.
  - Territory: `DSAExperimentation.Benchmarks/StrategySwaps/` for the class and its arm helpers;
    `DSAExperimentation.Benchmarks.Tests/` for the tests that hold each arm to its reference
    answer; this item. A library type is touched only where an arm needs an instance overload P2 or
    P3 did not add, and then only by adding that overload with the existing body.
  - Done when:
    - the class exists, all five fold forms have their arm, and each arm returns what the
      hand-written recursion returns on the fixture;
    - each arm's workload fingerprint is identical in two separate processes, or the class is listed
      as a known case with its reason (§21.5);
    - the pending list names the class;
    - no shipped consumer, solution or catalog path changes, and the catalog still holds its 1,105;
    - gate PASS; lint clean.
  - Must not:
    - run BenchmarkDotNet, or claim a cost the measurement pass has not produced;
    - vary more than one choice per comparison (§21.2's controlled substitution): an arm changes
      only the fold form, with the product algebra and its laws held constant;
    - change a problem's semantics or recorded output, a strategy, a public type or a test;
    - make an experiment arm a shipped path, or hand-edit a generated benchmark class;
    - hide the preparation - building the dedicated tree - inside the timed region;
    - build the representation experiment, its arms or its tests: those are P3.3-W1a's.
  - Proof: every arm answers the hand-written recursion on the fixture; build the same fingerprint
    in two processes and it must be identical; remove the hand-written reference arm and the tests
    holding the other arms to it no longer compile, which the test project catches.

- **P3.3-W2 The measured records and D10's outcome — SPECIFIED (2026-12-03; third of P3.3's three passes, runs after P3.4, the phase's measurement pass).**
  - Why: §21.5 requires two passes and an A/A before a performance claim, and phase 3 exists to
    answer the specialization frontier with measured rows rather than design preference. §21.4
    requires a specialization record per derivation path; §21.2 requires the experiments to establish
    what a library experiment declaration needs before its format is fixed; and D10's five fold forms
    have a winner only after measurement.
  - Change:
    - After P3.4, record one specialization record per derivation path - the
      graph-, DAG- and tree-derived forms and the dedicated tree - in ARCHITECTURE §13.7, in §21.4's
      fields: the guarantee it adds, the state and operations it removes, the proof obligation, what
      fails when the guarantee is false, the complexity it changes, the implementations on each side,
      the kind of specialization, how each property is realized, the abstractions it eliminates and
      the evidence - the measured row, or the contract test where no row applies.
    - D10: make the measured winning form the way `ZipFoldAlgebra` - or the evaluation that feeds it
      - runs the product fold, keeping the product algebra and its contract; if no form beats the
      A/A's observed variability, change nothing and record that as the result. A losing form stays
      only in the benchmark tier; no public type or test is removed.
    - Record the experiment-declaration needs the two experiments exposed - what a declaration must
      state for phase 5's format (§21.2): the comparison axis, the contract the arms share, the
      assumptions, the dimensions held constant, each configuration's status (possible, compatible,
      implemented, admitted, verified, measured, or excluded with its reason), the workload's
      identity, the scope and the metrics - in ARCHITECTURE §21.2's paragraph on declarations.
    - The phase-3 pending list records each class's rows as measured, with its A/A.
  - Territory: `Algorithms/Folding/ZipFoldAlgebra.cs`, or the evaluation it feeds, for D10's winning
    form only; `DSAExperimentation.Tests/Algorithms/Folding/**` for the fixture that holds the
    changed form to the product algebra's answers; `DSAExperimentation.Benchmarks/StrategySwaps/` for
    the losing arms' removal; `ARCHITECTURE.md` §13.7's records, §21.2's declaration paragraph, §21.5
    if a detail changes; this item.
  - Done when:
    - every derivation path has its record, with a measured row or a contract test as evidence;
    - D10's outcome is committed with the rows that decided it - the changed form, or the recorded
      no-change - and `ZipFoldAlgebra` still satisfies the product algebra, with every existing test
      answering what it answered;
    - the declaration needs are recorded and the pending list carries each class's rows;
    - no public type, strategy, problem or test is removed; the catalog is still 1,105; gate PASS;
      lint clean.
  - Must not:
    - claim a gain inside the A/A's observed variability, or move a form on a design preference
      without a row;
    - change the product algebra, its laws or its answers, or swap which algorithm a problem ships -
      a consumer move with its own evidence;
    - remove a public library type, a strategy or a test - an owner-queue question;
    - keep a losing library arm "for instruction" without a contract it satisfies;
    - run BenchmarkDotNet outside P3.4, the phase's measurement pass.
  - Proof: the commit quotes each record's row; revert the shipped winning form to the materialized
    projections and the record's evidence no longer matches the code, which the commit's table must
    catch; every existing test answers what it answered before.

- **P3.4 The phase-3 measurement — SPECIFIED (2026-12-04; the phase's measurement pass, in two
  sub-passes of one class each; runs after P3.3-W1b and before P3.3-W2).** P3.3-W2's records, D10's
  outcome and the specialization frontier all rest on the rows this pass produces, and the phase's
  items cannot supply them: a normal pass may not run BenchmarkDotNet, and P3.3-W2 waits on this
  pass, so without an item of its own phase 3 deadlocks at P3.3-W1.
  - Why: §21.5 requires two passes and an A/A before a performance claim. Both classes P3.3-W1a and
    P3.3-W1b build are additive - the phase base carries neither the class nor any of its arms - so a
    phase-base A/B would pair nothing; the question the experiment asks is a controlled substitution
    inside one class run, each derivation or fold form against the dedicated-tree arm the class
    holds as its control. P2.7-M's M2a and M2b already settled that an added arm's gain is a ratio
    inside one class run, not a change between two sides.
  - Change:
    - **P3.4-1 `BinaryTreeRepresentationBenchmarks`.** Run `bdn-ab run -aa -build` twice over the
      class at HEAD, each with `-lock F:/build/bdn-ab.lock`; each run is its own A/A, so its change
      column is that arm's A/A width and its ratio is the arm's cost against the class's baseline,
      the dedicated tree. The two runs are independent passes; a row is judged only where both
      carry the same conclusive direction.
    - **P3.4-2 `BinaryTreeFoldFormBenchmarks`.** The same two HEAD-only `-aa` passes over the second
      class, judged the same way; its control is the dedicated tree's hand-written recursion, which
      the class holds as its reference arm.
    - For every arm of both classes record its ratio to its control and its own change in each pass,
      the class's Workload column exactly as the run prints it, and whether the arm is a strict gain
      over its control: strict where, in both passes, the arm's reduction from 1 is larger than the
      two rows' A/A changes added together and its allocated bytes do not exceed the control's. An
      arm's ratio to its control is its baseline ratio divided by the control's row in the same
      pass; where the control is the class baseline, the two are the same. This pass measures and
      records; it selects nothing.
    - Each sub-pass appends its record to this item: the environment block, both passes' rows, the
      A/A widths, the Workload column of each pass, and every arm's verdict with its own row and its
      control's. The item closes when both sub-passes are recorded. No phase-base worktree is
      created, because no base side exists to read.
  - Territory: this item. A measurement changes no repository file - the pending list's measured
    marks and every selection are P3.3-W2's - so scratch under `F:/build/loop/scratch/w<i>/` and the
    lock are the only files it touches.
  - Done when:
    - both classes have a record with the environment, two independent passes' rows, each arm's
      ratio to its control and its own change, the A/A widths, and the Workload column read
      identically in both passes or the class listed as a known case with its reason;
    - every arm either class times is named with a row, and no arm is added, removed or changed;
    - no repository file but this item changes, no sub-pass spends more than the owner's one hour of
      BenchmarkDotNet, no worktree is created, and no scratch directory, log directory in the
      repository or lock is left behind;
    - gate PASS; lint clean (docs-only).
  - Must not:
    - judge a class or an arm against a phase-base A/B - the base carries neither class nor its
      arms - or claim a change a row did not measure;
    - run a pass without `-lock F:/build/bdn-ab.lock`, act on one pass alone, or treat a difference
      inside the A/A's variability as a gain;
    - select a form, ship a change, or touch D10 - P3.3-W2's - or change a benchmark's arms, a
      class, a fixture or a shipped consumer;
    - measure anything outside the two classes named in "Measurement pending (phase 3)", or change a
      problem's semantics or a recorded output.
  - Proof: each record quotes both passes' rows and the A/A width for every arm, with the rows
    deciding each arm's verdict; each class's log directory shows its two `-aa` passes;
    rerunning the A/A on the same HEAD reproduces its own change for every judged row; every class
    in "Measurement pending (phase 3)" is named by exactly one sub-pass; `git diff` shows only this
    ledger file.

Measurement pending (phase 3): `BinaryTreeRepresentationBenchmarks` and
`BinaryTreeFoldFormBenchmarks`, added under `StrategySwaps` (P3.3-W1a and P3.3-W1b, one class
each); the representation class also times P3.1's four derivations and P3.2's in-order order and
`Reduce.Binary`; every other class an experiment arm adds is named here by the P3.3-W1 part that
builds its arms.

### L12 phase 4: work items (written 2026-12-04; authorized once phase 3's audit is recorded)

Three passes, in this order, take LC 104 through the four derivations phase 3 builds (§21.6 phase 4,
and L12's phase notes): the one neutral reading of a catalog tree case and the representation
registry that materializes each strategy's representation from it (P4.1), the problem's composed
strategies on every compatible derivation beside its direct solution, sharing the catalog's tests
and the generator's arms (P4.2), and the registration law that admits a new representation without
editing a test or a benchmark, proved on a fifth representation (P4.3). They run only after phase 3's
audit is recorded and its findings reconciled with them; phase 3 finishing does not start phase 4.
They build on P3.1's form, its universe, its witnesses and its dedicated-tree adapter, and on P3.2's
tier matrix; they change the catalog tier (`DSAExperimentation.LeetCode.Harness`), the solutions
tier, the benchmark generator, the tests and generators that already generalize over enrolled
strategies, and ARCHITECTURE §21.2's case-reading paragraph; no problem's semantics, recorded output
or public library contract changes.

An item that changes timed code adds its benchmark classes to "Measurement pending (phase 4)" at the
end of this section; the phase's measurement pass is specified beside them once the classes exist, as
P3.4 was specified when phase 3's arms did, and it runs before the phase-4 audit (§21.5, §21.6).

- **P4.1 The neutral tree case and the representation registry — SPECIFIED (2026-12-04; first of
  phase 4's three passes).**
  - Why: §21.2 says "a catalog case is read once into a neutral logical form", each strategy's
    physical representation is "built from it by an adapter outside the timed code", and "the parser
    never chooses a strategy's representation". Today `LeetCodeWireFormat.ToBinaryTree`
    (`DSAExperimentation.LeetCode/LeetCodeWireFormat.cs:17`) reads LeetCode's level-order array
    straight into `BinaryTreeNode<int>`, chosen by the strategy's declared parameter type through
    `NotationReader` (`DSAExperimentation.LeetCode.Harness/NotationReader.cs`) and its compile-time
    twin `NotationTypes.IsReadable` (`DSAExperimentation.Benchmarks.Generators/NotationTypes.cs`):
    the parser chooses the representation, and there is exactly one representation to choose, so LC
    104 cannot run on a derived form at all. P3.1-W1's `BinaryTreeForm<TValue>` is the neutral form,
    and its must-not reserved the level-order reader to phase 4, "beside the catalog harness".
  - Change:
    - A level-order reader beside the catalog harness, not in the library (P3.1-W1's must-not, and
      the form is already the neutral shape): LeetCode's array with `null` for an absent child and
      the children of an absent node omitted rather than padded, read once per case into a
      `BinaryTreeForm<int>`. It states the same trimming and null rules
      `LeetCodeWireFormat.ToBinaryTree` states, and the form's own constructor is the only
      validator, so a malformed case stops the read by the form's rule rather than being padded.
    - A representation registry in `DSAExperimentation.LeetCode.Harness`: for one closed tree
      representation type, an adapter from the neutral `BinaryTreeForm<int>` to that type, registered
      by an attribute on the adapter so the run-time harness and the Roslyn generator read one
      declaration rather than two lists, the attribute naming the representation type as its
      argument. A registered representation is a type whose value identifies its root - the form's
      `Root`, the dedicated tree's returned node, or a member the adapter's type states - so a
      strategy taking that one parameter is walkable; an adapter that needs a wrapper builds it
      outside the timed code.
    - `NotationReader` and `CatalogColumns` consult the registry for a parameter of a registered tree
      type: the case's one input is read into the form once per solution's cases and shared across
      the strategies' columns, since the form is immutable, and the registered adapter then
      materializes that strategy's representation. A tree type no entry names keeps today's rule
      (LeetCode's notation read through `LeetCodeWireFormat`), so a type outside the registry is read
      exactly as today and one readable by neither is refused by name, as now.
    - The empty tree: an empty level-order array reads to no form, and the reader yields null for it,
      so a strategy taking the form declares it nullable (`BinaryTreeForm<int>?`), exactly as a
      strategy taking `BinaryTreeNode<int>?` does today. LC 104's dataset holds such a case
      (`maximum-depth-of-binary-tree.json`), so this is the problem's path, not a hypothetical; a
      strategy declaring the non-nullable form is refused by name on that case rather than handed a
      phantom root.
    - The registry's first two entries are P3.1's: `BinaryTreeForm<int>` itself (the adapter returns
      the form, `Root` its root, or null for no tree) and `BinaryTreeNode<int>` (the adapter is
      `ToBinaryTreeNode`, the returned node its root, or null). Registering the dedicated node means
      every catalog tree case is now read once into the form and its dedicated tree is built from it
      by the adapter; no question's declared shape, answer or recorded output changes, and the
      hand-written `LeetCodeWireFormat.ToBinaryTree` keeps serving tests and callers outside the
      catalog.
  - Territory: `DSAExperimentation.LeetCode.Harness/` for the reader, the registry and the two
    consult sites; `DSAExperimentation.LeetCode.Harness.Tests/`; `ARCHITECTURE.md` §21.2's
    case-reading paragraph; this item. Nothing in `DSAExperimentation.LeetCode.Solutions/` and
    nothing under `DSAExperimentation/` changes.
  - Done when:
    - LC 104's dataset cases are read into one `BinaryTreeForm<int>` per case, its empty case reads
      to no form, and each registered representation is materialized from a form by its adapter,
      outside any timed region;
    - the form registered for a strategy's parameter answers LC 104's recorded outputs wherever a
      strategy declares it, including 0 for the empty case, and `BinaryTreeNode<int>`'s inputs are
      the same nodes LeetCode's notation names, node for node, as the existing solution's answers
      hold;
    - a parameter of an unregistered, non-notation tree type is refused by name, and removing a
      registration makes its strategies unreadable by name rather than silently skipped;
    - every existing test project builds and passes unchanged; the catalog is still 1,105; gate
      PASS; lint clean.
  - Must not:
    - put LeetCode's notation or its level-order reader in the library, or make the form mutable;
    - change another question's declared shapes, answers or recorded outputs, a benchmark's arms, or
      a problem's semantics;
    - let the parser consult more than the registry and the representation type's declaration - no
      per-question branch and no second list;
    - bypass the form for a case it refuses: a snapshot case the form's validation rejects is a
      finding for the phase, recorded with the case, not a reason to read that case another way;
    - choose which representation a strategy uses, decide D15's mutability question, or widen the
      form to represent an empty tree (a null stands for it outside the form).
  - Proof: read the same case twice and the form's arrays, count and root are identical; read `[]`
    and the reader yields null; remove the `BinaryTreeForm<int>` registration and a form-taking
    strategy becomes unreadable by name; point the reader's level-order walk at the wrong child slot
    and LC 104's recorded outputs fail.

- **P4.2 LC 104's four derivations and the direct solution — SPECIFIED (2026-12-04; second of
  phase 4's three passes; runs after P4.1).**
  - Why: §21.6 phase 4 is "LC 104 on those: reusable composition, the direct solution, shared tests
    and generated bindings, every representation built from one catalog case". Today LC 104 has two
    strategies, both over the dedicated node: `MaxDepthByTreeMetrics` composes
    `TreeMetrics.Height<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>>` and
    `MaxDepthByRecursion` is the direct solution, so no catalog row or benchmark arm exercises a
    derived form. `CatalogCaseTests` and `CatalogBenchmarkGenerator` already generalize over whatever
    a solution enrolls, which is what makes the four derivations a composition change rather than a
    harness change.
  - Change:
    - LC 104's solution gains one composed strategy per derivation P3.2's matrix marks compatible
      with a height: the graph tier from `Reduce.Graph` over `BinaryTreeFormSuccessors<int>` with
      `BinaryTreeFormVertices<int>` and the dense guard; the DAG tier from `DagFold.Fold` over
      `BinaryTreeFormDagSuccessors<int>` with `HeightAlgebra<int>`; the tree tier from
      `TreeMetrics.Height` over `BinaryTreeFormTreeSuccessors<int>`; and the dedicated tree from
      `TreeMetrics.Height` over `SlotTreeSuccessors<BinaryTreeNode<int>, BinaryTreeSlots<int>,
      BinaryTreeSlotsSource<int>>`. Each form-taking strategy declares `BinaryTreeForm<int>?`, as
      P4.1's empty-tree rule requires, and answers 0 for null exactly as `MaxDepthByRecursion` does.
      The binary tier declares a slot order the tree tier's compacted children cannot express, and a
      height reads no order, so the matrix records that cell incompatible and no strategy claims it.
    - A graph-tier reduce algebra answering the deepest node's depth plus one, in
      `Algorithms/Reducing/` beside the order strategies, because the graph tier's entry point threads
      a reduce algebra through Enter and Exit while `HeightAlgebra` is a fold algebra; the DAG tier
      reuses `HeightAlgebra` unchanged.
    - The two existing strategies stay: `MaxDepthByRecursion` is the direct solution, and
      `MaxDepthByTreeMetrics` stays as the dedicated tree's topology path unless a measured selection
      moves it (P2.7-W2's rule); this item claims no cost.
    - No problem-specific test file and no hand-written benchmark file is added: each strategy enrols
      by its `LeetCodeQuestion` attribute, `CatalogCaseTests` runs it over LC 104's catalog cases, and
      `CatalogBenchmarkGenerator` writes its arm.
  - Territory: `DSAExperimentation.LeetCode.Solutions/MaximumDepthOfBinaryTree/`;
    `DSAExperimentation/Algorithms/Reducing/` for the graph-tier algebra only;
    `DSAExperimentation.Tests/Algorithms/Reducing/**` for its contract;
    `DSAExperimentation.LeetCode.Solutions.Tests/MaximumDepthOfBinaryTree/**` only to retire what the
    catalog now proves; `ARCHITECTURE.md` §13.7's tier matrix and §13.3's row for `Reducing/`; this
    item.
  - Done when:
    - every compatible cell of P3.2's matrix answers LC 104's recorded output on every catalog case,
      and the incompatible binary-tier cell is recorded in the matrix with its reason rather than
      implemented;
    - the catalog harness judges every LC 104 strategy on every case with unchanged answers, and a
      hand-written LC 104 test file survives only for what the catalog cannot state;
    - the generated `MaximumDepthOfBinaryTreeCatalogBenchmarks` builds with one arm per enrolled
      strategy, and each arm's preparation is outside the timed method;
    - the catalog is still 1,105, every existing test passes unchanged, gate PASS; lint clean.
  - Must not:
    - remove `MaxDepthByRecursion` or `MaxDepthByTreeMetrics`, or change the question's declared
      shapes or recorded outputs;
    - hand-write a benchmark class for LC 104, edit a generated class, or add a per-problem harness
      branch;
    - build a representation inside a timed method, or let a composed strategy consume the
      abstractions it exists to compare (§21.2);
    - claim a cost no benchmark measured, or run BenchmarkDotNet outside a phase measurement pass.
  - Proof: every arm's answer is the direct solution's on the same form; delete one derived strategy
    and the catalog's coverage of it disappears while the others stay green; the binary-tier cell's
    reason is the matrix's, and asking the tree-tier composition for that cell does not compile.

- **P4.3 The registration law and its proof — SPECIFIED (2026-12-04; third of phase 4's three
  passes; runs after P4.2).**
  - Why: §21.2's done-when for phase 4, repeated in L12's phase notes, is that "a new representation
    [is] admitted by registering it alone, with no other test or benchmark edited". P4.1 gives the
    registry and P4.2 the four derivations, but neither proves the law: the generator reads parameter
    types at compile time through `NotationTypes.IsReadable`, so a registration only the run-time
    harness knew would make the generated arm refuse a strategy the catalog test runs - the two
    would disagree about which strategies exist, which `CatalogStrategy`'s own comment forbids.
  - Change:
    - `NotationTypes.IsReadable` accepts a type the same attribute registers, read from the
      compilation's referenced assemblies, so the generator's acceptance rule is the registry's
      declaration rather than a second list; a strategy taking a registered type is a bound arm, and
      the generated `[GlobalSetup]` materializes its inputs through the registered adapter, outside
      the timed loop.
    - A fifth representation, chosen from P2.6-W1a's array-and-index witnesses (a parent-array or a
      child-array tree), registered as one adapter type: one declaration, no edit to a test, a
      benchmark or the harness. It carries a strategy (LC 104's, or a contract suite's where a height
      is not what it expresses) and the proof is that registration alone enrols it.
    - The registration's declaration states what a representation must satisfy (one input from the
      form, a root, an adapter outside the timed code), so a second new representation repeats it
      rather than rediscovering it.
  - Territory: `DSAExperimentation.LeetCode.Harness/` for the registry's shape if the fifth
    representation needs it; `DSAExperimentation.Benchmarks.Generators/NotationTypes.cs` and the
    writer's setup emission for a registered type; `DSAExperimentation.Benchmarks.Tests/`;
    `DSAExperimentation.LeetCode.Solutions.Tests/CatalogCaseTests.cs` only if the law's proof lives
    there; `ARCHITECTURE.md` §21.2's registration paragraph and §13.7's witness paragraph; this
    item.
  - Done when:
    - a fifth representation is admitted by its registration alone, and both the catalog test and
      the generated benchmark class run it with no other test or benchmark file edited;
    - removing its registration refuses it by name in both the harness and the generator, with the
      same message text, and restoring the registration restores the row and the arm;
    - the generator and the harness accept exactly the same strategy parameters, proved by a test
      over the registered set;
    - every existing test passes unchanged; the catalog is still 1,105; gate PASS; lint clean.
  - Must not:
    - keep a hand-written list of representations beside the registrations, or make the generator
      execute harness code to learn them;
    - change a problem's semantics, a recorded output, a public library contract or an existing
      representation's adapter;
    - admit the fifth representation by editing any test or benchmark file, or by adding a
      per-problem branch;
    - remove the fourth derivation or change P3.1's form.
  - Proof: `git diff` for the admitting commit names the registration and nothing under a test or
    benchmark folder except the record of the proof; unregister and the harness's refusal and the
    generator's diagnostic both name the representation type; register again and both return.

Measurement pending (phase 4): empty until P4.2 builds LC 104's derived strategies and their
generated class; P4.2 names `MaximumDepthOfBinaryTreeCatalogBenchmarks` here when its arms exist.

### L12 continuous operation (owner, 2026-12-03)

The owner asked for development to run continuously for days at a time, like the mod manager's
loop, implementing §21 and L12 without waiting on the owner between items. A driver starts
headless DeepSeek passes back to back. Each pass does one unit of work: the next authorized item; an
audit pass at a phase's end; or, where the next work is not yet specified, its specification in
phase 0's format. Each pass commits and leaves the tree clean.

- Passes decide what §21 and the existing rulings settle or leave to judgment, and record each
  non-obvious decision in "L12 loop decisions".
- What only the owner may decide goes in "L12 owner queue", and the loop continues with other work:
  - changing a problem's semantics or a recorded output;
  - removing or retiring a strategy, a public type or a test;
  - reversing a recorded ruling;
  - changing the owner's tools other than bdn-ab, or another repository;
  - more than an hour of BenchmarkDotNet time on one item.
- Phases proceed in §21.6's order, each opened by the loop's audit of the one before.
- The owner reviews periodically and stops the loop with its STOP file.
- Pushing stays the owner's: the loop's processes run with the push URL disabled.
- The port-dependent objectives (§21.8's order: cross-language work, language realizations,
  XVPE-derived workloads and baselines) wait for the owner's hand port to Rust. The loop neither
  specifies nor implements them; the C# reference objectives are ordinary work.
- Testing and measurement, owner 2026-12-03: tests run for correctness as items go, scoped to what
  a change touches, and every landing is gated in full. Benchmarks come at each phase's end, in one
  measurement pass, never as intermediate measurements while refactoring.

Measurement pending (phase 0): none — the pass ran on 2026-12-03 and every row of `P0.6-W1`'s
three-class A/A is inconclusive (see "L12 phase 0 measurement"). Classes changed earlier in the
phase were measured when they landed (P0.1-W4b at `af02e730`), and P0.1-W6b changed no timed loop,
so adds none.

### L12 owner queue

Questions only the owner may decide, each with what, why, the options and the loop's
recommendation. The loop works on other items meanwhile.

- **D15 — retire free mutation from the binary and rooted tree nodes?** What:
  `BinaryTreeNode<TValue>.Left`/`Right` are public settable and `RootedTreeNode.Children` is a
  mutable `List`, so a caller can share a node or close a cycle while `BinaryTreeTopology` and
  `RootedTreeTopology` declare `ITreeTopology`'s unique-ancestry promise. Why: P2.5 keeps the
  promise by construction for the library's builders (`BinarySearchTree`, `ParentArrayTree`) and
  for the trie witnesses, and by a documented caller precondition plus a contract suite elsewhere;
  only a public-API change makes it hold for every caller-built tree. Options: (a) keep the setters
  and the precondition, with P2.5's suite (recommended: in-place rewriters
  such as Invert Binary Tree and Flatten legitimately rewire the same nodes, so removing mutation
  would rewrite those solutions and their strategies); (b) make `Left`/`Right` `init`-only and
  `Children` a read-only view built through an internal add, rewriting every rewriter; (c) a public
  checked builder plus an unsafe-by-omission read-only root type. Recommendation: (a) now — phase 2
  proceeds on it — and (b) when phase 7's search-tree family redesigns the node, where the rewriters
  are already being reworked.
- **The root-array validation: `ParentArrayTree.Build` versus two cyclic catalog cases — ANSWERED
  2026-12-04.** (The answer's work is item P2.5-W3, DONE; its validated `Build` landed as
  `7eb6e2e1`.) The owner chose none of the options as written. The cases stay, and each problem
  gets a promise stating its tree constraint (phase 0's rule for an invalid catalog input), so
  `Build`'s validation lands unchanged. Dropping a dataset case is almost never the answer, and P2.8
  audits the existing drop reasons. P2.5-W3 carried the work.
- **P2.8a's `OutOfBounds` migration: 301 promise types, or one harness-applied bounds promise?**
  What: 2,403 dataset cases over 301 questions break a bound their statement states, which the
  importer currently drops (`OutOfBounds`). The owner's rule is a promise per affected question, but
  the drop is per reason, so all 301 promises must exist before a re-import can keep the rows.
  Options: (a) generate one `<Question>Promise` per question (301 files, each restating its
  constraints, mechanical but large); (b) have the harness apply the question's own parsed bounds
  (`LeetCodeBounds.Of(question.Constraints)`) as a built-in promise in `CatalogColumns`, the same
  place a declared promise is asked — a change to the Catalog/Harness tier, outside P2.8's
  territory, but one law with no per-question text duplicated and every affected question covered at
  once. Recommendation: (b) — it states the constraint once where it is already parsed, keeps the
  cases visible, and matches the owner's composability ruling for D35; otherwise (a) writes all 301
  promises before the single re-import P2.8a's split requires — the part is not batchable as
  written — which at the loop's batches of at most twenty questions per pass is sixteen passes,
  with the `dataset` run once at the end. **Answered 2026-12-04: (b).** `CatalogColumns.IsPromiseKept`
  asks the question's own parsed bounds (cached per question) wherever it asks a promise; the
  importer's `OutOfBounds` drop and `DatasetDropReason.OutOfBounds` are gone, and P2.8a's rows are
  imported in one pass.
- **P2.8b's `NotOfDeclaredType` cases cannot be carried by a typed promise — drop them, or widen
  the promise mechanism?** What: 310 dataset cases across 78 questions whose input is not of the
  parameter's declared type — integers past Int32 (add-digits' 38 cases among them), fractional
  values in integer arrays and trees, a negative entry in a `string[]`. The 309 P2.8 was specified
  with became 310 when P2.8c's `NoAnswer` re-import moved Two Sum's array of values past int into
  this reason (P2.8's `NoAnswer` record states the 309 → 310 change); Two Sum already carried a
  `NotOfDeclaredType` row, so the question count is unchanged. `NotationReader.Read`
  throws on every one, and a promise's `IsKeptBy` takes the strategy's parameter types, so a value
  with no such typed representation reaches neither a strategy nor a promise; one of the 78,
  `minimum-distance-between-bst-nodes`, also has no solution file to carry an attribute. Why:
  P2.8's Why names NotOfDeclaredType among the reasons that drop a case breaking a constraint the
  statement states, while its Change keeps a drop only where the case cannot be expressed at all —
  with the prescribed mechanism this is that case. Options: (a) keep dropping NotOfDeclaredType
  and let the reason's comment state that the case has no value in the question's declared types
  (recommended — such a case can test no strategy, and a promise it can never reach would only
  restate that); (b) add a notation-level
  promise whose predicate takes the raw input strings and is evaluated before the harness reads
  them — outside P2.8's territory, it makes the cases visible but still unrun, and
  `minimum-distance-between-bst-nodes` stays dropped for want of a solution; (c) widen the
  declared types (long, decimal) — it changes strategies and the questions' declared shapes, not an
  import decision. Recommendation: (a).
- **D35 — how does a child-slot view over a dense value vertex state an empty slot, and may
  `IChildSlots` change?** (Renumbered from D16 on 2026-12-04: the deferred list's workload block
  already holds D16 for Concatenated Words, so the later item takes the next free number.) What:
  P2.4's `IChildSlots<TVertex>` (`where TVertex : notnull`) promises a
  missing child as null, and `ChildSlotsChildren` decides absence with `is null`. For `TVertex =
  int` — the identity §21.9 gives an index under a topology that carries its storage — `TVertex?`
  is `int` and `is null` is always false, so no slot view over a dense vertex can state an empty
  slot and the compacting bridge would report two children for every node, a leaf included, and
  hand a walk a phantom index. P2.4-W1's recorded decision sends any change to this contract, or an
  added member, to the owner queue, and §21.9 records the heap array among the domains that share
  binary child slots. Three specified items name the impossible shape: P2.6-W1b's `HeapArraySlots`
  and P3.1-W2's `BinaryTreeFormSlots` with its three successor witnesses, which P3.2's in-order
  order and suite read. Why: the design compiles, so nothing stops an implementer from building it,
  and the defect would surface only as a phantom vertex in a walk, a later and harder place to see it;
  this pass marks the three items as waiting on this decision and changes no code or contract.
  Options: (a)
  add `bool HasChildIn(int slot)` to `IChildSlots<TVertex>` — presence beside the null-returning
  read, whose value is read only after it, so one law, one bridge and one binary-tier body serve
  both vertex shapes; each existing witness adds one member and `ChildSlotsChildren` tests presence
  first (recommended); (b) add a second contract pair constrained `where TVertex : struct`, where
  `TVertex?` is `Nullable<TVertex>` and absence is literally null — additive, no landed member
  changes, but the law and the bridge are stated twice and a binary-tier algorithm written over
  `IChildSlots` cannot run over a value witness without a second body; (c) change `ChildIn` to
  return a presence-carrying `ChildSlot<TVertex>` — one call and one law, but every existing call
  site, witness and test changes. Recommendation: (a); under it `HeapArraySlots` implements the read
  contract alone (`SetChildIn`'s "empty the slot with null" is equally inexpressible for `int`, and
  an implicit array tree's slots are arithmetic rather than rewritable), and `IMutableChildSlots`
  keeps one implementation until a structure whose slots can be cleared needs the second, which
  P2.4-W1's text already permits. Whichever option the owner chooses, the contract's own change and
  every existing witness's implementation of it is a separate pass the loop specifies once the
  decision is recorded; P2.6-W1b, P3.1-W2 and P3.2 then build in the settled shape.
  **Answered 2026-12-04:** the owner chose (a), delegating the shape to whatever best serves the
  library's composability, modularity and generality; `IChildSlots<TVertex>` gained
  `bool HasChildIn(int slot)`, `ChildIn` keeps its return, and `ChildSlotsChildren` asks presence
  first. The contract change and every existing witness's implementation landed in this pass
  (`a04924a7`); P2.6-W1b, P3.1-W2 and P3.2 build in this shape.
- **The phase-2 measurement's before checkout cannot be created by a worker session.** What:
  P2.7-M1a and P2.7-M1b read the phase's retargeted classes against `514c86d5`, the commit before
  phase 2, and `bdn-ab` needs that commit as a built directory beside the HEAD tree; a worker may
  write only its own tree under `F:/build/loop/trees/w<i>` and `F:/build/loop/scratch`, and this
  session's permission layer refused both `git worktree add --detach` and `git archive` (tried on
  2026-12-04 by w4), so no measurement part can materialize the before side. Why: the retargets'
  old bodies exist only at that commit, so without the before checkout their rows — the evidence
  P2.7-W2a and P2.7-W2b move or keep those sixteen classes' consumers on, and a prerequisite of the
  phase-2 audit — cannot be measured, and M2a/M2b alone leave them unjudged. Options: (a) grant
  worker sessions `git worktree add --detach` under `F:/build/loop/scratch` (recommended: it adds
  only metadata to the shared `.git` and a checkout the pass removes, and keeps no copy of the
  repository); (b) have the driver create and keep one before worktree at `514c86d5` under
  `F:/build/loop/before/phase-2`, built or buildable, for the two parts to read; (c) run M1a and
  M1b in the main checkout, with the owner creating the before worktree there. Recommendation:
  (a), with (b) as the fallback. M2a and M2b need no before tree, so this entry does not gate them.
  **Updated 2026-12-04:** the stale lock recorded below no longer gates any part — it was clear when
  the 11:12 pass started and M2a-1's runs removed their own — and M1a-1's record (`67c4ed9a`) shows
  its two A/B passes ran between `514c86d5` and `69d3473b`, so the phase base was available to that
  sub-pass and this entry's premise, that no measurement part can materialize it, did not hold for
  M1a-1; how it was materialized is not recorded. The remaining M1a and M1b sub-passes need the same
  side, and the options above stand if one hits the refusal again.
  **Answered 2026-12-04 (owner's session, option (b) by hand):** the before checkout exists at
  `F:/build/loop/scratch/phase2-base`, a `git worktree` of `514c86d5` that a worker can read and build
  (it lies under the scratch folder every pass may use). Every remaining M1a and M1b sub-pass names it
  as `-before`, and `bdn-ab -build` compiles it in Release. Do not remove it or move it: the phase-2
  audit removes it once M1a and M1b are recorded.
- **The measurement lock outlives the run that took it, and a worker session cannot clear it.**
  What: `bdn-ab` takes `F:/build/bdn-ab.lock` with an atomic `Mkdir` and removes it when it exits;
  the 2026-12-04 attempt that the pass window ended mid-class left the directory behind (its last
  class-side log, `RetrogradeAnalysis-before.log`, stops at 08:20:22, and no worker's scratch held a
  newer benchmark log when the sub-pass tried to start), and the P2.7-M sub-passes then cannot
  start: `bdn-ab run` exits 3 on the
  existing directory, while the session's permission layer refuses both `stat` and `rmdir` on
  `F:/build/bdn-ab.lock` — only the tree, `F:/build/loop/shared`, `F:/build/loop/scratch` and
  `~/.claude/tools/bdn-ab` are writable. `bdn-ab` itself can still create and remove a lock under
  `F:/build` (a fresh probe path did both), so the blocker is the leftover directory, not a write
  denial. A surviving `dotnet` child of the ended attempt would hold the lock legitimately, and a
  worker session has no permitted way to list processes to tell the two cases apart. Why: P2.7-M's
  M2a and M2b must run with `-lock F:/build/bdn-ab.lock` (the item's and the shared rule's Must-not),
  so no sub-pass can run until the directory is removed; the measurement gates P2.7-W2 and the
  phase-2 audit, so every other phase-2 step waits behind it. Options: (a) the driver, which runs
  outside the worker's permission layer and is the process that ends a pass, checks for a live
  `bdn-ab`/`dotnet` and removes `F:/build/bdn-ab.lock` after any pass it ends and before the next
  measurement pass (recommended — a killed pass cannot run the lock's removal, and only the driver
  can both check and remove); (b) grant worker sessions `rmdir` on exactly that path, so a pass that
  observes a stale lock can clear it; (c) give `bdn-ab` an `unlock` verb and let the driver call it
  before a pass. Recommendation: (a) now; (b) or (c) if the owner prefers worker-side recovery.
  The lock has already outlived the pass end option (a) targets: the pass that held the measurement
  ended without a row, and the pass that began after 08:51 on 2026-12-04 still found the lock there —
  its two M2a-1 attempts exited 3 on it — so no measurement row exists for those attempts either.
  A pass at 10:32 on 2026-12-04 claimed `measure-phase-2` and its M2a-1 run exited 3 on the same
  lock at 10:33, so option (a) has not yet fired for this directory and no part of P2.7-M can
  start until it does.
  P2.7-M resumes at M2a-1 once the lock is clear. **Resolved 2026-12-04:** the lock was clear when
  the 11:12 pass started; that pass measured M2a-1 and its runs removed their own lock. The entry
  stays for the remaining P2.7-M parts, whose sub-passes take the same lock.
  **Answered 2026-12-04 (owner's session, option (a)):** agent-loop's driver now removes
  `F:/build/bdn-ab.lock` after every pass when no `bdn-ab.exe` or benchmark process is running (the
  policy's `stale_locks`), so a lock left by a pass the driver ended no longer blocks the next
  measurement pass. A pass that still finds the lock when no measurement is running reports it
  instead of waiting.
  **Recurred 2026-12-04:** the 12:20 pass's M2a-4 first attempt was ended by the pass harness's
  ten-minute background-command limit at about 12:30, mid-`CountVisitedNodesInADirectedGraph`'s
  after side, and left `F:/build/bdn-ab.lock` again; the same permission layer still refuses
  `rmdir` on it, so M2a-4 cannot run until the driver or the owner clears it. This is the second
  time option (a) was needed at a pass end and the first time the ended process was a measured
  run rather than a start that exited 3, so "after any pass it ends" must cover a pass the harness
  kills, not only one that exits. The cost is one whole sub-pass re-runs, since a killed `-aa` run
  is no A/A and records no row.
  P2.7-M resumed at M2a-1 once the lock was clear. **Resolved 2026-12-04:** the lock was clear when
  the 11:12 pass started; that pass and the passes after it measured M2a-1 to M2a-3, whose runs
  removed their own lock. **Reopened the same day:** an attempt at M2a-4 started at 12:20 was ended
  mid-class at 12:30 and left the directory behind again (`CountVisitedNodesInADirectedGraph-after`
  stops without a summary table; three of the four side-logs are complete under
  `F:/build/loop/scratch/w4/M2a-4/pass1/`), and the pass that claimed `measure-phase-2` found it
  present when it attempted M2a-4 at 13:04: its run exited 3 before building or starting a class,
  and no worker's scratch
  held a benchmark log written after 12:30, so the lock's holder is not still writing. Option (a)
  therefore has to fire again before P2.7-M can resume, at M2a-4; P2.7-M's "Record — M2a-4 not
  measured" states the evidence. The entry stays for the remaining P2.7-M parts, whose sub-passes
  take the same lock. **Resolved 2026-12-04:** the driver cleared it, and M2a-4's record shows both
  of its passes ran from a clear lock; the remaining parts take the same lock.
- **The relationship vocabulary item P1.1 widened: ratify the §21.4 amendment, or revert it?**
  What: P1.1 added `EquivalentTo` and `DualOf` to §21.4, amending it to twelve kinds with a
  definition of each, and its model also carries question and Domain-model ends beyond the item's
  three. Why: §21.4 was an
  owner-approved list, so widening it is not an implementation decision; the commit records the
  amendment and the model, but no loop decision says why the vocabulary grew, and the item named the
  ten kinds and three ends. Options: (a) ratify the amendment — twelve kinds and five ends, with
  P1.2-P1.4 free to use them; (b) revert §21.4 and the model to the ten and three, adding a kind or
  an end only when an item's relationships need it. Recommendation: (a) now — the two kinds are the
  review's equivalence and duality, defined and tested, so ratifying keeps the section and the model
  consistent; the five ends are the part to watch, since P1.2 or P1.3 should use a question or
  Domain end only where its item records the relationship that needs it.
- **The loop brief's item table omits P2.7-M.** What: the brief generated at 08:38 on 2026-12-04
  lists every phase-2 item but `P2.7-M`, though the ledger holds it in the phase-2 section as the
  phase's measurement and P2.7-W2 waits on it; it is the only item whose identifier ends in a
  letter with no number (`-M`), while every id the table carries matches `P<n>.<n>` or
  `P<n>.<n>-W<n>[a-z]`.
  Why: a pass that picks its unit from the table cannot see the gating measurement, so the item is
  discoverable only from this queue or by reading the ledger section in full — a pass that trusts
  the table will pick a later item or idle. The same parser also reads an owner-queue heading's
  leading id as an item: the brief generated at 11:30 on 2026-12-04 lists `P2.5-W3` as open at line
  4901 with the title "s `ParentArrayTree.Build` validation versus two cyclic catalog cases", which
  is this section's queue heading with its id consumed and its `'s` left behind, while P2.5-W3's
  own item heading says DONE. Options: (a) widen the brief's item-id pattern to
  accept `P2.7-M` (recommended — the brief is generated, so this is one pattern in the driver's
  tool, not a repository change); (b) renumber the item to a parsed shape such as `P2.7-M1` and
  update every reference, a cosmetic ledger edit that buys nothing else; (c) leave it, since this
  queue and the ledger name the item and every pass reads its chosen item in full. Recommendation:
  (a).
- **What time limit governs the phase-2 measurement: one hour per item, or three hours per
  measurement pass?** What: "L12 continuous operation" (owner, 2026-12-03) makes "more than an hour
  of BenchmarkDotNet time on one item" an owner decision, while P2.7-M cited "the loop's three-hour
  cap" — the threshold the loop's pass instructions state for one measurement pass — and its
  done-when let a part spend three hours. No ledger entry, §21.5 or §21.6 records three hours.
  Why: P2.7-M's four parts are each about 1 h 30 m to 2 h 45 m of BenchmarkDotNet
  (M1a's nine sub-passes at about 13 m 36 s each, M1b's seven, M2a's and M2b's nine and five at
  about 18 m), and the item as planned is about 9 h, so which unit the owner's one-hour rule counts
  decides whether a part may run to completion or needs the owner's word first. What has run so far is eight
  of M1a's nine sub-passes — M1a-1 `FoldTierBenchmarks` (about 14 m), M1a-2
  `SkewedFoldTierBenchmarks`, M1a-3 `BalancedTreeFoldBenchmarks` and M1a-4
  `SkewedTreeFoldBenchmarks` (M1a-2 to M1a-4 by the owner's session), M1a-5
  `ReduceOrderBenchmarks`, M1a-6 `VisitGuardBenchmarks` (recorded twice, by w2 and by w4),
  M1a-7 `ConnectedComponentsOrderBenchmarks` and M1a-8
  `NumberOfRestrictedPathsFromFirstToLastNodeBenchmarks`, each
  run with its two A/B passes and one A/A of the phase base — and five of M2a's nine: M2a-1
  `HeapSiftBenchmarks` and `ArrayTreeWalkBenchmarks`, M2a-2 `GridShortestPathBenchmarks` and
  `HammingValueDistanceBenchmarks`, M2a-3 `HammingMutationSearchBenchmarks` and
  `StateSpaceWalkBenchmarks`, M2a-4 `RetrogradeAnalysisBenchmarks` and
  `CountVisitedNodesInADirectedGraphBenchmarks` after the driver cleared the lock the 12:30 attempt
  left, and M2a-5 `CountVisitedNodesInADirectedGraphCatalogBenchmarks` and
  `MinimumWeightedSubgraphWithTheRequiredPathsBenchmarks` (each a recorded two-pass sub-pass); M1b
  and M2b have none. By the item's own per-sub-pass
  figures those runs come to about 219 m — nine retarget sub-pass runs at about 13 m 36 s,
  M1a-6's second run counted, and five added-arm sub-passes, M2a-4's two passes at about 19 m and
  M2a-5's two at about 24 m — so
  M1a's own total is already past one hour if the rule counts a part, as option (b) asks. The
  attempts the stale lock stopped produced
  no row and are recorded above. Options: (a) the one-hour rule counts one pass's work — the unit the
  owner's continuous operation actually spends, and the one the harness already thresholds at
  three hours — so every sub-pass is well inside it and the parts run as planned (recommended:
  the 2026-12-03 ruling that benchmarks come at each phase's end already authorizes the measurement, and a part's
  total is bookkeeping over sub-passes); (b) it counts a part, so M1a, M1b, M2a and M2b each need the
  owner's sign-off — the split already keeps every single sub-pass under an hour, so the loop can
  keep recording rows and pause before a part's total crosses it; (c) it counts P2.7-M as one item,
  so the owner approves the whole measurement or it goes unmeasured and the phase-2 audit records it
  outstanding. Recommendation: (a), with the item's three-hour figure named as the pass budget so the
  two rules are not read as one. Until answered the loop reads the rule per pass, and every sub-pass
  it runs stays under an hour.

### L12 loop decisions

Decisions the loop made within §21 and the existing rulings: date, decision, one-line reason.

- 2026-12-04 (owner) — Phase 3's additive library items may start before phase 2's audit, in the
  owner's own session: phase 2's library work is done and what remains is measurement and selection,
  and an item that adds types and changes nothing existing cannot move a phase-2 row. Phase 2's audit
  reconciles them. Workers still follow §21.6's order.
- 2026-12-04 (owner's session, P3.1-W1) — `SlotTreeSuccessors` takes a third type parameter, a
  source of slot views (`IChildSlotsSource<TVertex, TSlots>`, with `BinaryTreeSlotsSource` for the
  dedicated tree): a struct witness cannot construct a generic slots view from a vertex, a delegate
  would be runtime dispatch (§2), and a static factory on `BinaryTreeSlots` would change an existing
  public type, which the item forbids.
- 2026-12-04 (owner's session, P3.1-W1) — `BinaryTreeForm`'s five validation messages are
  `internal`, so each malformed-form test names the rule that refuses it: a second root is also
  unreachable from the first, so a test expecting only some `ArgumentException` passed with the
  root rule removed (the item's first proof failed until the rows named their rule).
- 2026-12-04 (owner's session, P3.2) — `IBinaryOrderStrategy.Evaluate` and `Reduce.Binary` take an
  `IChildSlotsSource<TVertex, TSlots>`, not a slots value: a slot view is one node's (P3.1-W1's
  `BinaryTreeSlots` wraps one node, P3.1-W2's `BinaryTreeFormSlots` one index), so a walk needs the
  value that makes each node's view, which is the one `SlotTreeSuccessors` already holds for the same
  tree. The item's "slots value" predates W1's source; `TSlots` still types the view the order reads.
- 2026-12-04 (owner's session, P3.2) — the several-roots entry point is `Reduce.BinaryFromAll`, after
  `GraphFromAll`, and the binary tier lives in `Reduce.Binary.cs` with `Reduce` made `partial`, since
  `Reduce.cs` would pass the 500-line review trigger. The `partial` modifier changes no member.
- 2026-12-04 (owner's session, P3.2) — the form's slot source (`FormSlotsSource`) is a test fixture,
  because P3.2 changes nothing under `DataStructures/`. P3.3-W1a's benchmark needs the same source
  and adds it beside its arms, or a later item lifts it beside `BinaryTreeFormSlots`.
- 2026-12-04 (owner's session, P3.3-W1a) — every arm of `BinaryTreeRepresentationBenchmarks` answers
  the tree's height in vertices and its size, `TreeMetrics.HeightAndSize`'s convention, including the
  binary tier's in-order arms: the item's "same size, height and in-order sequence" cannot be one
  timed answer, because no tier but the binary one has an in-order, and an in-order arm that built a
  list would time allocation no other cell does, breaking §21.2's one-choice substitution. The
  in-order sequence is held by the class's tests instead (the form's and the dedicated tree's slots
  walk the same sequence), and `BenchmarkArmsTests` holds every arm to exact agreement. The class has
  one baseline, the dedicated tree's tree-tier arm, as every hand-written class does; the measurement
  reads each tier's dedicated arm as that tier's reference from the rows.
- 2026-12-04 (owner's session, P3.3-W1a) — the sizes are 500 and 1,000, not the 1,000 and 3,000
  `SkewedFoldTierBenchmarks` uses: `DagFold` over the skewed dedicated tree overflowed a test thread at
  3,000 levels, its frames carrying the slot views, so the deepest size is a third of the depth that
  failed.
- 2026-12-04 (owner's session, P3.3-W1b) — the projected-view, incremental and binary fold forms each
  restate `HeightAlgebra` and `SizeAlgebra` in the shape the form needs (a component reading a view,
  one adding a child at a time, one combining two child results), in `BinaryTreeFoldForms`, because
  those algebras' `Combine` takes a span it owns and no other shape; the laws are the same two, held by
  `BinaryTreeFoldFormsTests`, so the form is still the one thing that varies. The four span-based forms
  run on one engine, `TreeFold` over `BinaryTreeTopology`; the binary form has no span, so it is its
  own recursion over `BinaryTreeSlots`. The shapes and sizes are `BinaryTreeRepresentationBenchmarks'`.

- 2026-12-04 — Phase 3's measurement pass is specified as P3.4, because the phase named the pass in
  prose but gave it no item: P3.3-W2 "runs after the phase's measurement pass", while the pass rule
  that takes a phase's measurement applies only once that phase's items are all DONE - a condition
  P3.3-W2 prevents by waiting on the measurement. A normal pass may not run BenchmarkDotNet outside
  a measurement pass, so without an item phase 3 would deadlock at P3.3-W1. P3.4 runs two sub-passes
  of one class each, each two HEAD-only `-aa` passes, because both classes P3.3-W1 adds are
  additive: the phase base carries neither class nor its arms, so the experiment is a ratio inside
  one class run and a phase-base A/B would pair nothing. The phase-3 preamble's "two passes and an
  A/A, against the commit before the phase" described the retarget method P2.7-M's M1a and M1b used;
  the preamble and
  P3.3-W2 now name P3.4 and record the added-arm method P2.7-M's M2a and M2b settled. This is the
  pass's unit because every phase-2 implementable item is claimed or waits: the phase measurement is
  claimed (`measure-phase-2`, w4, now at M2a-4), P2.7-W2a to W2d wait on its parts, P2.8c is claimed
  by w1, P2.9 by w3, P2.8a and P2.8b wait on the owner queue, and phase 3 waits on the phase-2
  audit. It claims `spec-phase3`. Checked: the phase-3 preamble, P3.3-W1's two classes and their
  reference arms, P3.3-W2's "runs after the phase's measurement pass", P2.7-M's M2a and M2b method
  and their `-aa -build` invocations, §21.5's two-passes-and-an-A/A and Workload rules, and the
  phase-3 pending list's two classes; docs-only, so the ledger is the only changed file and no
  build, test or lint scope applies. (w2)
- 2026-12-04 — The stale measurement lock is recorded as reopened, and the M2a-4 sub-pass as
  unmeasured with its evidence. `bdn-ab run` for M2a-4 at 13:04 exited 3 on
  `F:/build/bdn-ab.lock` before `buildSides`, so no build and no class started; the earlier attempt
  at this same sub-pass (build written 12:20:31, logs
  `F:/build/loop/scratch/w4/M2a-4/pass1/`) was ended mid-class at 12:30:06 with three of its four
  side-logs complete, and no benchmark log in any worker's scratch is newer than 12:30, so nothing
  is still writing. The owner-queue lock entry's "Resolved" paragraph now records the recurrence,
  the measurement-time entry no longer says the lock "no longer blocks a pass", and P2.7-M carries
  the sub-pass's unmeasured record, as its Change requires ("the reason it was not measured"). No
  item, status, part, class, candidate, verdict or pending-list entry changes; the sub-pass stays
  M2a-4 and the lock is the only blocker. The pass did not start a late second attempt, since the
  12:20 attempt shows the run begun this late in a pass is what was cut and a second cut would
  leave the lock behind again. This is the pass's unit because every implementable item is claimed
  or waits: the phase measurement cannot start while the lock is present, P2.7-W2a to W2d wait on
  its parts, P2.8c and P2.9 are claimed by w1 and w3, P2.8a and P2.8b wait on the owner, and phase
  3 waits on the phase-2 audit. It claims `records-phase-2-lock-reappeared`. Checked: the run's
  own exit-3 message ("another A/B run holds F:/build/bdn-ab.lock"), `run.go`'s `runCommand`
  taking the lock before `buildSides`, the four M2a-4 pass1 logs' timestamps and the three that
  carry a `| Method` table against the incomplete fourth
  (`CountVisitedNodesInADirectedGraph-after.log`), the full log-name listing across
  `F:/build/loop/scratch` (newest benchmark log 12:30:06), the M2a-1 to M2a-3 records, and
  `git diff` showing only this ledger; docs-only, so the ledger is the only changed file and no
  build, test or lint scope applies. (w5)

- 2026-12-04 — The owner queue's measurement-time entry now states three M2a sub-passes and reads as
  one sentence set again. Its tally said "two of M2a's six sub-passes are done ... about 50 m", true
  when `b4e2c40c` wrote it but stale once `02ef9a8e` recorded M2a-3 (`HammingMutationSearchBenchmarks`
  and `StateSpaceWalkBenchmarks`, two `-aa` passes at `4c762ed9`, logs
  `F:/build/loop/scratch/w4/M2a-3/`), and `72b3aba2` had spliced its replacement into the middle of
  the "Options: (a)" sentence, leaving that sentence, its figures and "None of those readings changes
  the question below" each twice. The entry now lists M1a-1 and M2a-1 to M2a-3, reads three of M2a's
  six sub-passes, and puts the runs at about 68 m by the item's own per-sub-pass figures (M1a's
  13 m 36 s plus three added-arm sub-passes at about 18 m); the options, the recommendation and the
  question are unchanged. No item, status, requirement, part, candidate or pending entry changes.
  This is the pass's unit because every implementable item is claimed or waits: the phase
  measurement is claimed (`measure-phase-2`, w4), P2.7-W2a to W2d wait on its parts, P2.8c is
  claimed by w1, P2.9 by w3, P2.8a and P2.8b wait on the owner queue, and phase 3 waits on the
  phase-2 audit. It claims `records-phase2-measurement-entry`. Checked: `git show 72b3aba2` (the
  spliced insertion), `git log -S "two of M2a's six"` (`b4e2c40c` only), `git log -S
  "Record — M2a-3"` / `git show 02ef9a8e`, P2.7-M's M1a-1, M2a-1, M2a-2 and M2a-3 records and its
  six-sub-pass M2a list, the claims directory's owners, and `git diff` showing only this ledger's
  entry and this one; docs-only, so the ledger is the only changed file and no build, test or lint
  scope applies. (w5)

- 2026-12-04 — P2.5-W3's landing (`7eb6e2e1`) is propagated to the records that still called it
  blocked or unsettled. Five present-tense statements said `ParentArrayTree.Build`'s validation was
  blocked on the owner: P2.5's parent heading and body (W3 "BLOCKED ON OWNER", "W3 waits on the
  owner"), P2.5-W1's landed note ("is P2.5-W3's and is BLOCKED ON OWNER, so ... states the caller
  precondition ... not a construction rule"), W1's Why ("One witness rests on a construction path
  no test holds ... links a cyclic or multi-root array without checking"), W1's Change bullet ("the
  validation that would make construction the guarantee is P2.5-W3's and is blocked on the owner"),
  and ARCHITECTURE §13.7's `ParentArraySuccessors` row ("still blocked ... the witness does not
  presume it"); the witness's own comment in `ParentArraySuccessors.cs` carried the same claim.
  Each now records the landing: `Build` validates one root, in-range ids and root reachability and
  throws `ArgumentException` (`ParentArrayTree.cs:33-121`), `ParentArrayTreeTests` holds the four
  rejections (`Build_TwoRoots_Throws`, `Build_NoRoot_Throws`,
  `Build_AParentIdOutsideTheArray_Throws`, `Build_ACycle_Throws`), and §13.7's `RootedTreeTopology`
  row already states the construction rule. The witness still validates its own array rather than
  presuming `Build`'s, which is why its row and comment keep that half. This is the pass's unit
  because every implementable item is claimed or waits: the phase measurement cannot start while
  `F:/build/bdn-ab.lock` is present and M1a/M1b wait on the before-checkout queue entry, P2.7-W2a to
  W2d wait on its parts, P2.6-W1b is claimed by w5, P2.8 by w3, the two other records claims by w4
  and w2, and phase 3 on the phase-2 audit. It claims `records-p2.5-w3-stale`. Checked: `git show
  7eb6e2e1`, `grep -n "P2.5-W3"` (the remaining "on the owner" lines are historical loop-decision
  entries, which record what was true then), `grep -rn "blocked on the owner"` over the source
  (clean after this pass), and the four tests above. Docs and one code comment changed, so the build
  plus `ParentArrayTreeTests` cover it; no timed code. (w1)

- 2026-12-04 — D35 is answered with option (a), `HasChildIn` beside `ChildIn`: the owner delegated
  the choice to the one that best serves composability, modularity and generality, and (a) keeps one
  law, one bridge and one binary-tier body for reference and value vertices, where (b) states the
  law twice and (c) rewrites every call site. The contract change and its witnesses landed in the
  D35 pass (`a04924a7`). (w4)
- 2026-12-04 — D35's answer is propagated to the four records `7cbc15f6` left stating it unsettled.
  That commit changed P2.6-W1b's heading to SPECIFIED, P3.1's parent heading and the D35 queue entry,
  but P2.6's parent still said "the heap array's slot view in the shape D35 settles (W1b, BLOCKED ON
  OWNER)" and "W1b waits on D35", the phase-3 preamble still said "the owner's decision holds only
  W2; P3.2's in-order slots order waits on the same decision", and P3.1-W2's heading still said
  "waits on D35". P3.1-W2 and P3.2 carried the false present-tense claim that the compacting bridge
  "does not read correctly over an `int` vertex" while D35 is unsettled, and that "the contract
  change is the owner's": `IChildSlots<TVertex>` carries `bool HasChildIn(int slot)` at HEAD
  (`Graph/Contracts/Topologies/IChildSlots.cs:21`), `ChildSlotsChildren` asks presence before it
  reads (`ChildSlotsChildren.cs:20-38`), and the contract and every witness landed in `a04924a7`.
  The parent now says W1b is SPECIFIED in D35's settled shape and builds in it; the phase-3 preamble
  and P3.1's split rationale read the decision in the past tense and name its 2026-12-04 answer;
  P3.1-W2's heading, Why, first Change bullet, bridge paragraph and must-not and P3.2's `TSlots`
  sentence read the settled shape; and W1's must-not says "read in D35's settled shape". No item
  boundary, class set, candidate, verdict or pending-list entry changes; the P2.6 parent's
  "(W1b, BLOCKED ON OWNER)" only aligns with W1b's own heading, which `7cbc15f6` had already set to
  SPECIFIED. This is the pass's unit because every implementable item is claimed or waits: P2.6-W1b
  is claimed by w5, the phase measurement (`measure-phase-2`) by w2, P2.7-W2a to W2d wait on its
  parts, P2.5-W3 on the owner, phase 3 on the phase-2 audit, and the three open records claims
  (`records-p2.7-m-report-invocation`, `records-p2.7-w2d-controls`, `records-phase-2-lock-state`) are
  other passes'. It claims `records-d35-stale-references`. Checked: `git show 7cbc15f6` against the
  four regions, `grep -n "D35"` at HEAD (the remaining "waits on D35" and "BLOCKED ON OWNER (D35)"
  lines are historical loop-decision entries, which record what was true then), the two contract
  files' presence code, and the D35 queue entry's Answered paragraph; docs-only, so the ledger is the
  only changed file and no build, test or lint scope applies. (w1)
- 2026-12-03 — P0.4's table holds one entry per generated comparison of two or more arms (1,088 of
  the 1,105 generated classes); a one-arm comparison has no ratio to fix, so its sole arm is its
  own baseline and needs no entry.
- 2026-12-03 — P0.4 also refuses, with `DSACAT002`, a duplicate entry and an entry whose solution
  generates no comparison: the item's two error cases do not cover them, and silence would leave a
  baseline unsettled or a table row unread.
- 2026-12-03 — P0.4 puts the attribute type in `CatalogBaselineAttribute.cs` beside the table,
  following the repository's one-type-per-file style; the item's `CatalogComparisons.cs` is where
  the entries live.
- 2026-12-03 — P0.4 keeps the 1,088-entry table in the one `CatalogComparisons.cs` and records a
  `check-file-size` waiver in `suppressions.json`, rather than splitting one source of truth across
  files or marking hand-written data as generated.
- 2026-12-03 — P0.6 is split into P0.6-W1 (the report's judgment and environment block), P0.6-W2
  (the Workload column's specification) and P0.6-W3 (the realized fingerprint), each proved on its
  own: the item holds three mechanisms in three places, and its three-class A/A check cannot run in
  an ordinary pass.
- 2026-12-03 — P0.6-W1's "an A/A run of three classes reports every row inconclusive" runs in phase
  0's measurement pass, beside the classes already pending there, because the owner's 2026-12-03
  ruling keeps BenchmarkDotNet runs out of the item passes.
- 2026-12-03 — P0.6-W2 treats every `const` a hand-written class declares as part of its workload
  specification, not only constants named as seeds: which constant seeds a draw cannot be told from
  its name without guessing, and §21.5 asks workload identity to be a fact, not a name's reading.
- 2026-12-03 — P0.6-W2 writes the column's text as `catalog <slug> (<n> cases)` for a generated
  class and, for a hand-written one, its parameters then its constants as `Name=value` joined by
  `, ` with the constants prefixed `const `, the two groups joined by `; `: the specification reads
  the same way in a report whatever its parts are, and a reader can tell a catalog snapshot from a
  declared workload without being told the class's kind. Constants include private ones, in
  metadata (declaration) order; a generated class is recognised by its `ICatalogBenchmarks`
  implementation, whose explicit `Solution` is read from the implicit constructor the generator
  gives it, so no setup and no arm runs.
- 2026-12-03 — P0.6-W3 keeps the generator out of its territory: a generated class already exposes
  its solution and kept cases through `ICatalogBenchmarks`, so the column runs that class's own
  `[GlobalSetup]` rather than stating the kept-case rule a second time beside the generator's.
- 2026-12-03 — P0.6's parts are named `-W1` to `-W3` after P0.1's work items' convention, so the
  loop's brief lists each part as a row with its own claim.
- 2026-12-03 — P0.6-W1's judgment compares magnitudes and counts equality as inconclusive
  (`|row| <= |A/A|`): the A/A measures how far identical code reads apart in either direction, so a
  row inside that width has not cleared the noise whatever its sign. An `-aa` path with no logs is a
  usage error rather than an A/A that measured nothing, so no row is silently unjudged. A `Scope`
  column is kept out of the parameter-set key wherever the log places it, since it is the arm's
  scope rather than a parameter, and BenchmarkDotNet's `within error` marker stays beside the
  judgment.
- 2026-12-03 — P0.6-W1's "committed beside its source" is met in `~/.claude/tools/bdn-ab`, where
  the source, tests, README and rebuilt `bdn-ab.exe` sit: the personal tool library is not a git
  repository, so this ledger's commit records the item rather than vendoring the owner's tool into
  DSA, which would duplicate the library and strand it in a project folder.
- 2026-12-03 — P0.1-W6 lands as W6a (the evidence) then W6b (the landing). The evidence has to be
  measured while the question-level reach is still in the code, and the landing rewrites about 135
  files and owes a full gate; one pass cannot do both without risking a half-landed migration.
- 2026-12-03 — Only the nine strategies whose code P0.1-W2, W4b and W5 changed are remeasured. The
  promise-only fixes (W1, W3, W4a) remove cases from a strategy's eligible run and change no code,
  so the measured outcome of every remaining case stands.
- 2026-12-03 — A strategy keeps its reach for an enforced domain refusal (W2's 63-element mask bound,
  W5's binary-digit and grid-cell bounds) even where the refused case finishes in under a
  millisecond. Phase 0 has no applicability verdict, so the reach is what keeps a named refusal out
  of the strategy's own run; the evidence marks those rows applicability, not budget.
- 2026-12-03 — P0.1-W4 is marked DONE rather than left `reported`: its deliverable was the
  investigation and the owner's ruling, and both outcomes landed as W4a (`5f003e39`) and W4b
  (`af02e730`), so nothing of the item remains; an item whose work is complete must not stay open
  in the order.
- 2026-12-03 — P0.2's input check compares a node-shaped input by its value-and-shape text plus
  the identity of every node the walk reaches, and not by the text alone: two distinct but
  equal-shaped lists render identically, and Intersection of Two Linked Lists' join replaces
  listB's tail with equal-valued nodes of listA, which only the identities catch.
- 2026-12-03 — An input with no `AnswerNotation` reading of its own (a positional record such as
  `SubjectText`, a library struct) is compared by its fields through `AnswerGraphText`; the
  notation writes answers, and those inputs have none.
- 2026-12-03 — The probe measured two strategies of Find Elements in a Contaminated Binary Tree,
  outside P0.2's 36 questions, leaving their input tree changed (both factories recover values by
  writing the nodes). They carry the attribute too, since the item's done-when makes the check
  pass for every strategy; the same measurement found no other question outside the 36.
- 2026-12-03 — P0.5 places an arm only from types and assemblies, never a name: a call to a
  solution-tier strategy whose parameters are LeetCode-shaped includes preparation (the strategy builds
  inside the call); a call or replay over a structure held from a field or parameter excludes it; a
  repository structure constructed in the timed region includes it. A method of the arm's own class is
  followed with the arguments the arm passes it.
- 2026-12-03 — P0.5 classifies at build time with a second generator rather than reading IL at run time,
  because the item says "at build time"; `ScopeColumn` and `BenchmarkScopeTests` read the generated
  table, and an arm's own `[BenchmarkScope]` wins over it.
- 2026-12-03 — P0.5 states an arm's scope as the union over its parameter values: an attribute is per
  method, and a construction timed at one `[Params]` value (SubstringIndex's `Build` query) would
  otherwise go unreported.
- 2026-12-03 — P0.5 keeps the generated source's line ending and scope mark in one `GeneratorText`
  type, the shared-constant remedy the duplicate-constant check names for the two writers that held
  copies.
- 2026-12-03 — P0.5's three lint waivers are the checks' own remedies meeting language limits: an
  attribute cannot be a record, a primary constructor re-opens vertical ordering for these two types,
  and a completely static generator has no field for its two clusters to share.
- 2026-12-03 — P0.5 adds `BenchmarkScope.cs` to the architecture suite's measured benchmark
  compilation (`RepositoryCompilation`), the only file outside the item's territory this pass
  touched: that compilation is the ProblemSolutions-and-Fixtures slice the semantic baseline tests
  read, and the 23 arms it now states a scope on cannot compile without the vocabulary. The file is
  named individually; the runner-side files stay out of the slice as before.
- 2026-12-03 — P1.8 is specified this pass in phase 0's format and stays open, to be implemented
  after P1.6 as the phase's order says; the specification is the pass's unit of work because its
  territory, done-when and proof were left to a specifying pass, and every other open item is
  claimed or waits on phase 0's audit.
- 2026-12-03 — P1.8 checks eligibility in the order promise, domain, reach. The evidence marks the
  58 refused rows applicability, and a budget-first order would report the 52 rows whose strategy's
  reach is stricter as budget skips, leaving only Rectangle Overlap's domain with an observable
  verdict.
- 2026-12-03 — P1.8 removes a reach only where a domain refusal was its sole ground (Rectangle
  Overlap's unit-grid scan); a strategy with an over-budget row keeps its budget reach beside the
  domain, since §21.5 keeps budget a separate fact and the item must not change a reach's bound.
- 2026-12-03 — P1.8's not-applicable verdict names the domain type rather than carrying a reason
  string: §21.4 keeps explanations in prose and comments, and the type's name is the declaration
  the reader follows.
- 2026-12-03 — P1.8 declares a domain only where the strategy's refusal falls inside the problem's
  stated input space, and gives `Restricted` only to those strategies. LC 1755's own bound of 40 is
  narrower than its mask strategy's 63, so every problem input lies inside that strategy's domain
  and it refuses none; it declares no domain, while the seven strategies the item lists do.
- 2026-12-03 — P1.8 deletes `RectangleOverlapReach` and its unit test with the reach: the
  owner-approved ruling removes that reach, the test covers only the predicate being deleted, and
  no behavior that stays loses coverage.
- 2026-12-03 — P1.8's specification required one `InternalsVisibleTo` line the earlier item texts
  did not name: the learning project reads the domain attribute, which lives in
  `DSAExperimentation.LeetCode` and is internal like the rest of that tier.
- 2026-12-03 — P1.8 is specified by the loop in phase 0's format (a specification pass): the
  attribute is `LeetCodeDomainAttribute`, the predicate `IsMetBy`, the reason `Reason`, the verdict
  "not applicable", and the order is promise, then domain, then reach, so a case both outside the
  domain and beyond the reach reports applicability rather than budget.
- 2026-12-03 — P1.8's domain type is the one source of its bound and its text: the strategy's
  refusal reads the domain's bound and throws its `Reason`, so the code's guarantee, the exception
  message and the catalog's verdict cannot drift apart. The predicate mirrors the refusal; it does
  not replace it.
- 2026-12-03 — P1.8 declares a domain only where it is a proper subdomain of the problem's inputs.
  Closest Subsequence Sum's brute force declares none: its 63-element mask is wider than LC 1755's
  own 40, so it is correct on every legal input and is a full solution, not a restricted strategy;
  Find Polygon's 63 against 10^5 is proper and is declared even though no catalog case exercises it,
  with the code and a probe as its evidence rather than a row.
- 2026-12-03 — P1.8 removes a reach only when every case it excluded is domain-refused; a reach that
  excludes any over-budget case stays, because removing it would make the strategy's own run exceed
  the budget. W6a's evidence shows exactly one such reach, Rectangle Overlap's unit-grid scan (six
  applicability rows and no over-budget row); the other 52 applicability rows fall inside budget
  reaches that stay, and only their verdict changes.
- 2026-12-03 — P1.8 refuses a domain on a design question's factory by name rather than supporting
  it: no catalog design strategy is restricted, and a predicate over constructor inputs would make
  `ForScripts` re-read them, scope the first design strategy that needs one should carry.
- 2026-12-03 — P1.8-W2 regenerates the three concept pages that list slice strategies
  (BinaryTreeFold, MonotoneBoundarySearch, TreeFold): the sixth verdict word adds a "not applicable 0"
  field to every strategy line the renderer writes, so the freshness test requires the renderer's
  output to be committed with the word table. The pages are generated, W3 still owns their domain
  entry, and no authored content changes; leaving them stale would fail the gate the item requires.
- 2026-12-03 — P1.8-W2 moves `ConceptApplicationsTests`' verdict-count assertion from five to six:
  "one count per verdict class" is the property the test states, and this item adds the class it
  pins. That test project file is outside the item's stated territory, as P0.5's benchmark-scope
  file was; the alternative is a stale count asserting a falsehood.
- 2026-12-03 — P1.8-W2 proves the comparison sets unchanged by restating the removed reach's
  9,000,000-cell bound in the harness test as the pre-change rule and comparing every enrolled
  solution's `For` set with it: the set is what must not change, and that bound is the only place
  the old rule stated it, so the test keeps it as recorded evidence rather than a live limit.
- 2026-12-03 — P1.8-W2's not-applicable detail reads "the strategy's domain, <DomainType>", the
  shape the skipped reasons use ("the question's promise", "the strategy's reach") plus the type
  name the item requires; the type is the declaration a reader follows, and the prose stays in the
  problem's comment and the concept page.
- 2026-12-03 — P1.8-W2 reads the testing phase's `test-coverage`, and the `sealed-classes` and
  `composition-over-inheritance` checks, as not applicable to this repository: at the root each
  refuses to judge because two catalog solution files carry syntax the checker cannot parse (an
  incomplete corpus falsifies an absence-based check), and a per-project target hides the sibling
  test project, so their findings there are the tool's scope rather than this change's. Every other
  C# phase over the changed folders leaves 0 of 124 findings on a changed line, and the whole-tree
  `duplicate-constant` check leaves 0 of 45.
- 2026-12-03 — Phase 2 is written as seven items and this pass specifies only P2.1 and P2.2: each
  contract item depends on the vocabulary the one before it adds, and a specification pass writes one
  to three items, so P2.3 to P2.7 carry their scope and are specified before they start.
- 2026-12-03 — The value-vertex contract is instance-shaped (`ISuccessors.Successors(vertex)`)
  rather than a static abstract member taking the topology value: adjacency that depends on context
  needs per-instance state, and a struct type argument keeps the call direct, as `IStateSpace`'s
  existing instance contract over a struct witness already does.
- 2026-12-03 — The engines keep one body per operation and every existing public signature: the old
  static witnesses are reached through three empty adapter structs implementing the new instance
  contracts, so no solution or generated catalog class changes and no walk, fold, reduce or
  traversal is written twice.
- 2026-12-03 — The new family admits any non-null vertex, not only a value type, because the
  adapters carry the existing class witnesses through it. Identity stays
  `EqualityComparer<TVertex>.Default`; a value vertex implements `IEquatable<TVertex>` so the default
  comparer does not box, which the probe observes.
- 2026-12-03 — P2.1 (the rename) runs first, so every later phase-2 file lands at its final path. It
  moves `suppressions.json`'s 29 live path keys and §13.3's live links with the files while
  `ARCHITECTURE-HISTORY.md` keeps its record and `.claude/` is left untouched, being the owner's
  tooling.
- 2026-12-03 — P2.2 adds `GridCell`/`GridSuccessors` as a real witness rather than only a probe:
  `GridNode.cs` names the class constraint as the reason its cell is a reference type, and a witness
  that agrees with `GridTopology` cell for cell proves the model against the code that motivated it.
- 2026-12-03 — P2.2 leaves the shortest-path, connectivity, spanning-tree and sorting algorithms on
  the old contract: their instance overloads need the universe (P2.3) and weighted (P2.4)
  capabilities, and moving them first would either duplicate those capabilities or ship overloads no
  caller can complete.
- 2026-12-03 — P2.5 decides D15, and a decision that would remove or change a public member goes to
  the owner queue: invariant assurance may need `BinaryTreeNode`'s public setters or
  `RootedTreeNode.Children` to stop being freely mutable, and retiring a public member is the
  owner's to decide.
- 2026-12-03 — P2.3 splits enumeration from the dense bijection into `IVertices` and
  `IDenseVertices`, because the item states two guarantees: three of the four algorithms need only
  every vertex, and only `AllPairsShortestPaths` and the dense visit guard need a vertex's own
  index, so neither contract is wider than its consumers.
- 2026-12-03 — the universe contract is instance-shaped like P2.2's `ISuccessors`, not a static
  abstract member: a universe's count and order are its witness's context (a board's dimensions),
  and a struct type argument keeps `Count`/`VertexAt`/`IndexOf` direct.
- 2026-12-03 — `GridVertices` is a readonly struct witness holding its `Grid`, not `Grid`
  implementing `IDenseVertices` itself: every capability witness is a struct (§2's static
  dispatch), and a class type argument would make each algorithm's instantiation shared generic
  code the JIT cannot inline.
- 2026-12-03 — the grid's universe is its open cells in row-major order, ranked by two tables
  `Grid` caches as it caches its nodes, not every cell of the rectangle: a blocked cell is not a
  vertex of the board's graph, so a whole-board algorithm must see the open subgraph's vertex set.
- 2026-12-03 — the dense visit guard is chosen by the compiler from the universe capability and is
  never a caller-visible parameter: `Reduce`'s existing overloads keep `TrackedVisitGuard` and the
  new universe overloads choose `DenseVisitGuard`, so an unguarded graph reduce stays
  unrepresentable.
- 2026-12-03 — `TopologicalSort`, `BellmanFord` and `MinimumSpanningTree` keep their bodies and
  their `IEnumerable` overloads unchanged, the universe overload enumerating into them;
  `AllPairsShortestPaths` gains a universe form of `DenseDistanceMatrix`'s seeding and reading so its
  dense path builds no vertex-to-index map, the old path's dictionary and behavior staying as they
  are.
- 2026-12-03 — P2.3's contracts each have one real witness, `GridVertices`, which §21.9 permits
  because an algorithm requires the capability; the four algorithms are the consumers and P2.6's
  array-and-index witnesses are the second implementations.
- 2026-12-03 — P2.4 keeps the name `IChildSlots` the item allowed to be decided, with
  `IMutableChildSlots` as its write refinement: the read contract is what every walk and fold
  constrains on, so a reader never depends on a structure being writable, and D15's removal
  question stays P2.5's.
- 2026-12-03 — `BinaryTrieSlots` implements only the read contract, because a trie's child is made
  through its store's `GetOrAddChildFor` rather than set in a slot; the heap array's mutable view,
  where `HeapArray` has `Set`, is P2.6's second implementation of `IMutableChildSlots`.
- 2026-12-03 — P2.4's predecessor contract is witnessed by `ReversedSuccessors`, built once from a
  successor value and a dense universe, and its law is stated against the forward relation; the
  three consumers that rebuild predecessors today stay as the recorded evidence, since moving a
  consumer is P2.7's.
- 2026-12-03 — `IWeightedSuccessors` gets no tier refinement (`IDagWeightedSuccessors`,
  `ITreeWeightedSuccessors`) and `StaticWeightedSuccessors` carries every existing weighted witness
  onto the instance shape, since no algorithm listed requires a weighted tier promise (§21.9).
- 2026-12-03 — P2.4 moves each listed algorithm's body onto the instance shape and lets the
  existing and P2.3 overloads delegate through P2.2's `Static…Successors` adapters and the new
  `StaticWeightedSuccessors`, so no algorithm keeps two bodies.
- 2026-12-03 — this pass specifies P2.3 and P2.4 and no further: P2.5 depends on P2.4's read/write
  contracts to resolve D15, and P2.6 and P2.7 on the witnesses it adds, so each is specified before
  it starts, as the phase's own text provides.
- 2026-12-03 — P0.6-W3 states the fingerprint after the specification as `; fingerprint <16 hex>`,
  keeping `none` as the specification of a class that declares nothing; the column reads
  `error:<type>` or `unwalkable:<type>` rather than throwing, because a report column that takes a
  run down is worse than a stated absence.
- 2026-12-03 — P0.6-W3's hash is FNV-1a written out rather than `HashCode`, whose seed is per
  process: the fingerprint exists to agree across processes, so its hasher must not vary with one.
- 2026-12-03 — P0.6-W3's test writes one line per distinct preparation (class, `[Params]` and the
  `[GlobalSetup]` methods they run) rather than per arm. Two arms prepared by the same setups receive
  the same instance, and the item asks for each class and `[Params]` combination; per-arm lines
  doubled the pass, and this keeps two full passes inside the item's five-minute bound.
- 2026-12-03 — P0.6-W3's child entry is a `workload-fingerprints` verb in the Benchmarks executable
  beside `baseline` and `inlining`: the test project is not itself executable, and the Benchmarks
  runtimeconfig, deps and dll are already copied beside the test assembly.
- 2026-12-03 — P0.6-W3's sixteen process-dependent classes are D16-D31 and are listed by class in
  `WorkloadFingerprintTests`; the known list is the item's prescribed remedy, and removing an entry
  is how a fix is proved.
- 2026-12-03 — P0.6-W3 adds four `check-literals` path waivers for its test files' fixture values
  (they say only themselves) and no `check-test-coverage` waiver: the whole-corpus testing sweep
  attributes every new member to its named test, and the per-project sweep cannot see the sibling
  test project, which the WorkloadColumn entry already records.
- 2026-12-03 — P2.5 resolves D15 without changing a public member: `BinaryTreeTopology`'s promise
  stays a caller precondition (its node is public and settable), the contract suite holds the
  library's builders and fixtures to the laws, and the setter question goes to the owner queue;
  `ParentArrayTree.Build` gains validation because it is the library's only path that makes a
  `RootedTreeNode`, so that construction can be made safe without an API change.
- 2026-12-03 — P2.5 makes the two solution witnesses construction-guaranteed by freezing their
  relation at graph build (an instance-shaped successor value holding each node's filtered view)
  rather than leaving a per-call read of a mutable `Dist`: acyclicity then follows from the distance
  snapshot instead of from an assumption about when `Dist` stops changing, and the fold's call shape
  moves with it. The counting bodies and answers are untouched; their benchmark classes are pending
  for the phase measurement.
- 2026-12-03 — P2.6 puts the array-and-index witnesses in `Graph/Dags/Trees/Arrays/` as value
  structs carrying the storage or layout their indices are identities under, with `int` vertices:
  they are children of the tree tier P2.1 creates, and a class type argument would make each
  algorithm's instantiation shared generic code (§2, P2.3's own decision). `HeapArraySuccessors`,
  `HeapArrayVertices` and `HeapArraySlots` stay internal because `HeapArray` is internal; the rest
  are public because their storage's shape is public. P2.4's "`HeapArray` becomes a tree witness" is
  taken as a witness over it, not the class implementing a contract, for the same reason.
- 2026-12-03 — the two Fenwick witnesses use vertices `1..n` and treat a position whose step leaves
  the array as a root, so each implicit tree is a forest: unique ancestry holds within every
  component, a walk from several roots with no visited tracking cannot double-visit (the components
  are disjoint), and the empty position `0` stays outside the universe rather than becoming a vertex
  no element names.
- 2026-12-03 — the heap's re-derived sift uses `TopDownWalk` with a one-successor path topology per
  direction, not a fold: the walk chooses the child before it enters it, so after the `Descend`
  swap the next node's child is computed on the swapped array and the path is exactly the loop's.
  `Heap`'s hand-written sift stays as the specialization and the derived arm is the public
  `HeapByTopology`; both exist whatever the A/B says.
- 2026-12-03 — P2.7 is two passes, W1 (arms and pending names) and W2 (selection), with the phase's
  measurement pass between them: a normal implementation pass may not run BenchmarkDotNet, and the
  phase's measurement is one pass over the pending items and P2.7's arms, so the arm that ships is
  the arm that was measured. A consumer kept by an A/A-inconclusive row is a recorded result.
- 2026-12-03 — P0.1-W6b reads the migration from `strategy-reach.tsv`: a strategy carries its
  question's reach exactly when one of its rows is `budget` or `applicability`, and a question with
  neither keeps its cases as a comparison reach. That yields 135 reaches, 121 freed strategies and
  14 comparison reaches, including the three questions whose reach excludes no promised case
  (W6a's recorded 14), where the comparison reach is a no-op but keeps the recorded association.
- 2026-12-03 — W6b puts the comparison reach in P0.4's table rather than a file of its own: the
  saved draft predates P0.4, so `CatalogComparisonReach` entries sit at the end of
  `CatalogComparisons.cs` beside the baselines, and the generator reports a duplicate entry or an
  entry naming no generated comparison under `DSACAT002`, as it does for baselines.
- 2026-12-03 — W6b's `For` keeps its signature and means the comparison: it builds the solution's
  strategies once per arm in `[GlobalSetup]` and drops a case beyond any strategy's own reach, each
  reach read over its own strategy's inputs, so no case set a benchmark times changes. A design
  question keeps `ForScripts`, which applies neither promise nor reach, as before: none of the 125
  reach-typed questions is a design question.
- 2026-12-03 — P0.3 computes a solution's verdicts once per process and caches them, rather than once
  per strategy test row: the differential verdict needs every strategy's answer to an unrecorded
  case, and the per-row theory would otherwise rerun them for each row.
- 2026-12-03 — P0.3 marks a successful eligible run execution-only until the classification pass
  replaces it: the enum's default is judged, and a run must never be counted judged because it was
  not classified.
- 2026-12-03 — P0.3 treats a design question's strategies as always eligible: the catalog's script
  columns apply neither promise nor reach, and no design question states either. Its case is a call
  script, not the factory's inputs, so the promise is never read for it.
- 2026-12-03 — P0.3 compares agreement texts, not answers, for differential: the question's order
  rule and tolerance are what make two answers the same answer, and an answer check never makes two
  equal texts agreement.
- 2026-12-03 — the phase 0 measurement pass runs its A/A on `TwoSumCatalogBenchmarks` (generated,
  the `two-sum` catalog), `TwoSumBenchmarks` (hand-written, two `Length` values and one constant)
  and `GameOfLifeBenchmarks` (hand-written, two `Size` values and two constants), judged against its
  own run directory (`report -aa <dir> <dir>`): the check is the report's judgment path on real
  logs, and these three cover both `Workload` shapes and both one- and two-parameter-set arms, so
  row pairing, the `Scope` and `Workload` columns and the environment block are exercised, while
  judging an A/A against itself states each row's own measured variability as its judgment.
- 2026-12-03 — The phase-0 audit renumbers P0.6-W3's sixteen process-dependent workload classes
  D16-D31: the deferred list already used D15 for the BinaryTreeNode mutability item, which P2.5's
  specifications and the owner queue cite, so the later block moves rather than that item.
- 2026-12-03 — When a pass's base predates an item's landed commit and its re-implementation
  conflicts, the redo verifies the item is already at HEAD and records the duplicate instead of
  reapplying it: landed, audited fixes are not reverted to match a stale-base copy, and the
  stale copy's removals of later commits (here P0.3's `CatalogVerification`) must never land.
  (w1, `8d47df1e` against P0.1-W6b at `3214e811` + `39c75fc2`.)
- 2026-12-03 — P1.1 puts the model in `DSAExperimentation.Learning/Model/`, concept classes and
  their `.md` in `Concepts/`, and curated relationships in `Relationships/` (P1.3): the folders
  name the three subjects the item distinguishes, and the `.md` sits beside the class it belongs to.
- 2026-12-03 — P1.1 makes `Concept` an abstract record and every concept a sealed record: a concept
  is data (a title and its families) with no behaviour, and the repository's records-for-data check
  requires a data-only type to be a record. Its identity stays the type, which is what a
  relationship names.
- 2026-12-03 — P1.1's `Variation` carries its concept's type, a title and one line naming what
  changes, with the explanation left to the concept's `.md`: the item asks for the title and the
  line as part of the variation, and §21.4 keeps prose in Markdown.
- 2026-12-03 — P1.1 groups from, kind and to into `RelationshipStatement` so `Relationship`'s
  constructor takes three parameters, inside the four-parameter limit: the three travel together in
  every row P1.2 writes.
- 2026-12-03 — P1.1 refuses a Proposed relationship with `Uses` or `Implements` at construction, so
  potential applicability is recorded as a Proposed `ReducesTo`, an unimplemented reduction
  (§21.4's Proposed row): a Proposed use would present a potential applicability as an implemented
  fact.
- 2026-12-03 — P1.1's tests name a real solution type and method by reflection rather than
  `typeof`/`nameof`: the item grants the solutions' internals to the learning project alone, not to
  its tests, and one IVT line per project is its territory. P1.2's derived index, which runs in the
  learning project, will use `typeof`/`nameof` directly.
- 2026-12-03 — P1.1 leaves `README.md`'s layout table alone: it is outside the item's territory, and
  the two Learning rows are due with the first command the project gains. The phase-1 audit corrects
  records in place and adds them there.
- 2026-12-03 — P1.4 is split into P1.4-W1 (the `SpecializationRecord` model, the heading rule in
  `ConceptDocuments`, discovery in `ConceptSet` and a pairing check proved over probe concepts) and
  P1.4-W2 (the two slices' records with their prose): W1 needs only P1.1's concepts, while W2 needs
  the slice concepts P1.3 creates, which do not exist until P1.3 lands, so the split keeps the model
  off P1.3's critical path and gives each half its own mutation proof. (w3; P1.2 and P1.3 were
  claimed by other workers.)
- 2026-12-03 — P1.4-W2's record ends are concepts, as P1.4's "the `to` concept's `.md`" requires:
  where a slice models a specialization as a `Variation`, W2 adds the specialization's concept (a
  sealed `Concept` with a document and no variations) rather than making a variation a record end,
  because a variation is a named axis on one concept while a record's two ends are concepts and its
  prose sits in the `to` concept's document.
- 2026-12-03 — P1.5 is split into P1.5-W1 (the page generator and the families page) and P1.5-W2
  (the authored sections of the five slice concepts), and phase 1's intro now names ten items: the
  item fuses a five-section generator over the whole corpus with twelve authored sections for each
  of the five slice concepts, which is two passes of the size this phase has used (P0.1-W6b 1,263
  insertions; P1.1 1,022), and the prose changes the pages the generator's freshness test holds, so
  W1 runs before W2. No other open phase-1 item is ready: P1.2, P1.3 and P1.4-W1 are claimed, and
  every remaining item's prerequisite is one of them.
- 2026-12-03 — P1.3 classes every curated relationship `Declared`: the relationship is declared in
  compiled C# with `typeof`/`nameof`, so the compiler checks its ends, while `Derived` is P1.2's
  Roslyn/IL class, `Measured` needs a benchmark, `Verified` needs a contract test, and `Proposed` is
  reserved for unimplemented reductions (§21.4's table).
- 2026-12-03 — P1.3 gives the LeetCode project's new `StrategyRole` and `StrategyRolesAttribute` the
  project's usual `InternalsVisibleTo` for the learning project, which must read the typed attribute;
  the line P1.8's territory anticipated is therefore already present when P1.8 runs. The enum and the
  attribute are two files because the repository keeps one type per file.
- 2026-12-03 — P1.3 reduces a hand-written `BinaryTreeNode` recursion to `BinaryTreeFold` and a call
  into `TreeFold`, `TreeMetrics` or the breadth-first `Reduce` to `TreeFold`: the two concepts then
  both have applications, and P1.7's walk from LC 104 reaches the tree fold through the composed arm
  and the binary-tree fold through the recursion.
- 2026-12-03 — P1.3 reduces LC 69's Newton arm to `MonotoneBoundarySearch.ImplicitNumericRange`: it
  locates the same boundary of the monotone predicate `i^2 <= value` over the same implicit range,
  by a contraction rather than a midpoint probe, and the concept's variation names the sequence the
  search reads rather than the probe rule. LC 111's breadth-first arm reduces to
  `TreeFold.LevelOrderFirstLeaf`, the level-order variation, while its recursion reduces to
  `BinaryTreeFold.ShortestLeaf`.
- 2026-12-03 — P1.3 validates a variation's structure in `Relationship` (only a reduction to a concept
  carries one, and a strategy's reduction must name one) but leaves "this variation belongs to that
  concept" to a test over the curated list, so the item's proof fails that test with a clear message
  instead of a static constructor's exception.
- 2026-12-03 — This specification pass writes the last two unspecified phase-1 items, P1.6 and P1.7,
  in phase 0's format; P1.6 runs after P1.5-W2 and P1.7 after P1.8, as phase 1's intro orders them.
  Every phase-2 item is already specified and phase 2 is not yet authorized, so neither was touched.
- 2026-12-03 — P1.6's study order is typed in C#: a `FamilyDefinition` record carries the family's
  ordered concept types and the family's `.md` authors its definition, following P1.1's rule that
  C# holds what a compiler can check and prose holds the rest, and rejecting an order parsed from
  Markdown.
- 2026-12-03 — P1.6's blind order is FNV-1a 64 over `<seed>:<slug>` rather than `Random` or
  `HashCode`: the shuffle must repeat in every process and run, and P0.6-W3 already found the
  BCL's process-seeded hashers unusable for a fact meant to agree across runs.
- 2026-12-03 — P1.6 fixes the owner's log header and value vocabulary (title slugs, whole minutes,
  `yes`/`no`, a concept's simple name in `model`) because the progress renderer must parse it:
  the item adds the file, so its shape is this item's to settle, and the log's rows stay the
  owner's alone.
- 2026-12-03 — P1.6 groups an attempt by the concept its `model` cell names, not by the problem's
  curated concept: the log records what the learner named, the correctness flag says whether that
  was right, and an unrecognized name is reported rather than silently regrouped.
- 2026-12-03 — P1.6 freshness-tests every study page except `progress.md`, and tests the progress
  summarizer over a sample log instead: the owner's log changes without running a command, so a
  freshness test over `progress.md` would fail on every committed log row, while the lists and
  paths must still be proved generated.
- 2026-12-03 — P1.6's blind page file names carry the family for navigation while the page body
  names nothing; the item's done-when judges the page, and a learner must be able to choose a
  family's list without opening an unlabeled file.
- 2026-12-03 — P1.6 leaves P1.5-W1's families page and concept pages unchanged: the README is an
  index and the study path is a curriculum, and changing the earlier item's generated output is
  outside what P1.6 needs.
- 2026-12-03 — P1.7's "this ledger records phase 1 as done" is read as its items' completion: under
  the loop's rule a phase closes only through its own audit pass, which P1.7 must not pre-empt,
  so P1.7 records the items done and the audit follows.
- 2026-12-03 — P1.7 walks the learning project's model for each fact and reads the committed blind
  pages only for list-to-key agreement, the one fact the model does not carry as a pair: the walk
  must prove the slices compose, not re-parse pages the generator writes.
- 2026-12-03 — P1.4-W1 makes a record's `Evidence` required, where §21.4 says evidence is named
  "where one exists": every record the two slices write rests on a contract test or a benchmark, and
  a record the model can state without evidence is a claim nothing checks; a later record with none
  is the line to revisit rather than a null the pairing check cannot reason about. (w3)
- 2026-12-03 — P1.4-W1 puts the pairing check in `ConceptDocuments` beside the heading format it
  reads, and discovers the records through `ConceptSet`: the item asks for one source for the check
  and P1.5's writer, and a second class holding the heading text would let the two drift. (w3)
- 2026-12-03 — P1.4-W1 groups the two implementation lists in `SpecializationImplementations` so
  `SpecializationRecord`'s constructor takes four parameters, inside the parameter-count check's
  limit: the lists are one fact (the implementations on each side) and a fifth constructor argument
  would split a construction the record always states whole. (w3)
- 2026-12-03 — P1.4-W1's probe tests live in the existing `ConceptDocumentsTests` and
  `ConceptSetTests`, not in a new `SpecializationPairingTests`: `check-test-coverage` attributes a
  member only to a test class named for its declaring type, so the heading and discovery tests are
  in their subjects' companion classes. (w3)
- 2026-12-03 — P1.2 defines a strategy's `uses` rows as the full `LibraryReach` closure, not only
  the library types its own method names: the LC 104 spot check requires `TreeFold`, which
  `MaxDepthByTreeMetrics` reaches only through `TreeMetrics.Height`, and the benchmark categories
  already define reach transitively, so the index and the categories must ask one question. The
  walk is extracted from `LibraryCategoryDiscoverer` into `LibraryReach`, with one IL-read memo
  shared across the process; a second walk or a second reader would let the two answers drift.
- 2026-12-03 — P1.2's `benchmarked against` rows name benchmark arms (class and method), not solution
  strategies: a `StrategySwaps` arm times a fixture rather than a solution strategy, and a generated
  class's arm is the thing the report times even when it calls a strategy. A class with one arm, or
  with no declared `[Benchmark(Baseline = true)]`, states no direction and adds no row; the index
  does not invent a baseline the code never declared.
- 2026-12-03 — P1.2's declared scan ends at library-declared types: a library type implementing
  `IComparable<T>` or `IEnumerable` adds no row, since the BCL's names are not concepts the index
  joins, and a closed generic interface or constraint is named by its generic type definition, whose
  identity does not change with the arguments.
- 2026-12-03 — P1.2 records a strategy that reaches nothing from the library as one `uses` row to
  `(no library type)`, a sentinel the file's header documents: the item asks that every strategy
  have "a row saying it uses nothing", and an absence would be an inference rather than a fact.
  Koko's manual bisection is the ordinary case: it is the comparison's deliberately BCL-only arm.
- 2026-12-03 — P1.2 reads strategy discovery, strategy methods and judged cases from the catalog
  harness itself (`CatalogStrategy`, `CatalogVerification`, and a one-line `Method` accessor),
  granting the learning project its internals: a second rule for which methods are strategies or a
  stored verdict table would be the hand-kept list and stale cache the item forbids. The Verified
  rows therefore run the harness's real verification inside `index`, parallelised per solution; the
  freshness test pays the same cost (about 20 seconds here) rather than trusting a cache.
- 2026-12-03 — P1.2 lets the learning project reference the harness and adds
  `LibraryReachTests`/`LibraryTiersTests` to `DSAExperimentation.Benchmarks.Tests`, beyond the
  item's literal file list: the reference is what reuses the harness's discovery, and the tests are
  the extraction's proof and its `check-test-coverage` address. No new library type or second
  implementation is introduced.
- 2026-12-03 — P1.2 adds `Repository` as the one ARCHITECTURE.md root walk and has `TestRepository`
  delegate to it: the program and its tests must agree on where the repository is, and two walks
  could disagree only silently.
- 2026-12-03 — P1.2 leaves `README.md`'s layout table alone: P1.1 deferred the two Learning rows to
  the phase-1 audit, which corrects records in place, and this item's territory does not name it.
- 2026-12-03 — P1.2's `-- index` also prints the number of strategies that have a `uses` row, and
  the counts per kind and evidence class: the item asks the commit to give the counts, and printing
  them beside the write makes the numbers reproducible by anyone who reruns the command.
- 2026-12-03 — P1.4-W2 adds two concepts for the monotone ends the slice modelled as variations:
  `LowerBoundSearch` (explicit sorted sequence) and `AnswerSearch` (computed feasibility), each a
  sealed `Concept` in `BoundaryMaintenance` with a document and no variations. The problems stay under
  MonotoneBoundarySearch's `ExplicitSortedSequence` and `ComputedFeasibility` variations; only the
  record's ends are concepts, as the item requires. (w1)
- 2026-12-03 — P1.4-W2 writes no tree-fold-to-binary-tree-fold record: `BinaryTreeFold` is reached
  through `TreeFold` with `BinaryTreeTopology` as the topology, and no dedicated binary-tree fold
  implementation exists in the library, so a record would name an implementation the repository lacks,
  which the item forbids (a Proposed relationship). (w1)
- 2026-12-03 — P1.4-W2 maps the monotone records' implementation ends to `BinarySearch` (the
  stored-sequence lower bound) and `MonotonePredicateSearch` (the integer-range predicate search).
  No existing benchmark compares those two library types head-to-head, so each record names the
  existing class that compares its `to`-side form against a hand-written form on a slice problem:
  `SearchInsertPositionBenchmarks` for the lower bound and `KokoEatingBananasBenchmarks` for the
  answer search. The pair is recorded as an equivalence in ARCHITECTURE 21.4, so the two records state
  the sorted-array and integer-range forms from each side. (w1)
- 2026-12-03 — P1.4-W2 assigns the fold records' evidence one benchmark each: `FoldTierBenchmarks`
  (balanced tree) for graph-fold to DAG-fold, `SkewedFoldTierBenchmarks` (deep chain) for DAG-fold to
  tree-fold. Both classes measure all three tiers, so either could serve both records; one each keeps
  the evidence distinct and names the case where the removed state shows. (w1)
- 2026-12-03 — P1.4-W2 names the library ends fully-qualified (`DSAExperimentation.Algorithms.Folding
  .Dags.DagFold`, `...Trees.TreeFold`) where a learning concept shares the type's simple name: inside
  `DSAExperimentation.Learning.Concepts` the same-namespace concept shadows the imported library type,
  so a bare `typeof(DagFold)` names the concept and `RelationshipEnd.LibraryType` refuses it. (w1)
- 2026-12-03 — P1.4-W2 adds, beside the probe tests, a pairing test over the learning project's real
  concepts and an eight-subsections check over each real record's `to` document: the item's proof is
  stated over the real records, and the probe tests alone would leave the slices' own records
  unchecked. (w1)
- 2026-12-03 — P1.5-W1 reads a concept's implementations from its specialization records (the `From`
  side where the concept is the record's `From`, the `To` side where it is the `To`), each annotated
  with the number of enrolled strategies the derived index shows reaching it. The derived index names
  no concept, so the record is the one source joining a concept to a library type; the count is the
  index's contribution, and a concept with no record renders no implementation rather than one
  guessed from the strategies that apply it. (w1)
- 2026-12-03 — P1.5-W1 attaches an experiment to a concept through its records' `Evidence` classes:
  the derived index's `benchmarked against` rows whose benchmark class is one of those classes, each
  stated measured with `baseline.tsv`'s captured date when both arms are in the table and "no measured
  row" otherwise. Nothing else joins a benchmark to a concept, and the row's own class is the record's
  declared evidence. (w1)
- 2026-12-03 — P1.5-W1's problems are the curated reductions grouped by the variation each names; a
  problem's LeetCode constraints come from the catalog, and its per-application complexity stays
  P1.5-W2's authored Complexity section on the same page, so W1 adds no second complexity model. The
  item's change names both, but P1.5-W2 explicitly owns "each application's cost under the problem's
  constraints", and the catalog carries only the constraints. (w1)
- 2026-12-03 — P1.5-W1 puts the heading parsing (the twelve titles, their `##` marker and `BodyUnder`,
  which also reads a specialization record's prose) in `ConceptSections`, leaving `ConceptDocuments`
  only the document path and pairing rules: the class-size check reported the prose reader as a second
  responsibility of `ConceptDocuments` once it joined the pairing check. (w1)
- 2026-12-03 — P1.5-W1 proves the writer over a fixture concept (`PageFixtureConcept`) whose `.md`
  carries two of the twelve sections, so "not written yet" is proved without a slice concept lacking
  prose, as the item asks, and the slice concepts keep their own documents untouched until P1.5-W2
  writes the twelve sections. (w1)
- 2026-12-03 — P1.5-W1 records two `check-tree-legibility` waivers rather than renaming the singular
  records (`ConceptSection`, `ConceptPage`): each names one item, its plural names the set and the
  writer that gathers them, and the pair is the relationship the names are meant to state. Two
  `check-literals` globs cover the page writer's Markdown and the section split's line separators, each
  of which means only itself. (w1)
- 2026-12-03 — P1.5-W2's all-sections test derives the five slice concepts instead of listing them:
  the set is the concepts a curated strategy reduction targets, closed under the curated refinements,
  so §21.2's rule against a hand-kept registry holds and a slice grown later is held to the same rule;
  the test pins the five by title as well, so a derivation that silently stopped finding them fails
  rather than passing vacuously. (w1)
- 2026-12-03 — P1.5-W2 writes prose only for the five concepts the item names, so `AnswerSearch` and
  `LowerBoundSearch` (P1.4-W2's specialization concepts) keep "not written yet" on their pages;
  authoring them is not authorized by this item, and the specifier of a later authoring item decides
  whether a specialization concept gets the twelve sections or a shorter page. (w1)
- 2026-12-03 — P1.8 is split into P1.8-W1 (the attribute and the seven strategies' declarations),
  P1.8-W2 (the harness's domain eligibility and the not-applicable verdict) and P1.8-W3 (the concept
  page's domain entry): the item spans three projects and three proofs, which is more than one pass
  of this phase's size. The split keeps every part green on its own: W1 adds domains and roles
  without removing a reach, which the harness does not read yet, and W2 removes Rectangle Overlap's
  reach only where the domain takes over excluding its six refused cases. No other open phase-1 item
  is ready: P1.6 is claimed, and P1.8's and P1.7's prerequisites are the items in flight. (w1)
- 2026-12-03 — P1.8's parts name the domain predicate `IsInDomain` and the attribute's duplicate
  refusal `AllowMultiple = false`, as the item's three occurrences state; the earlier decision's
  `IsMetBy` is a drafting name the item's final wording supersedes. The refusal's message stays the
  domain type's one `Reason` text, as that decision records; the attribute itself names no prose.
  (w1)
- 2026-12-03 — P1.8-W3 proves the page text over a fixture entry and reads a real restricted
  strategy's domain: the two slices' pages list only curated reductions, and none of the seven
  restricted strategies is curated, so curating them is not authorized here and the mechanism is
  proved as P1.5-W1 proves its page writer. (w1)
- 2026-12-03 — P1.6's study path renders the family definition's authored prose above the concept
  order: the item makes `<Name>.md` the definition the study order comes from, and a definition no
  generated page shows would be authored but unread, so the path page is where the definition is read
  and the freshness test holds the prose to it.
- 2026-12-03 — P1.6's progress page lists every family and every concept, stating "no attempts
  recorded" where there are none, so the committed page is a complete empty summary rather than a
  page that silently omits every entity with no rows.
- 2026-12-03 — P1.6 keeps the definition data (`FamilyDefinition`) and the check
  (`FamilyDefinitionRules`) apart and names the latter with a "Rules" suffix, ending the
  `check-tree-legibility` ambiguity the check reported between `FamilyDefinition.cs` and
  `FamilyDefinitions.cs`.
- 2026-12-03 — P1.6 records `check-class-size` waivers for `FamilyDocuments`, `FamilySet`,
  `BlindList` and `StudyPathsTests`: each class's clusters are stages of one naming convention, one
  discovery rule, or one generated page and its key, and the inline `responsibility: allow` marker the
  check suggests is not honoured under the ledger's safety-only marker policy.
- 2026-12-03 — P1.6 scopes `check-test-coverage` with the test project beside the production folder,
  as the check requires: a production-folder-only run reports the learning project's existing types
  unexercised because their companion tests sit in the sibling project, and each new type now has a
  same-named companion test class with a member-named test.
- 2026-12-03 — The w2 conflict on `602acf40` needed no redo: P1.6 is DONE at HEAD and that commit's
  content is there, landed as `f0336635` and followed by `bf5a2e25`. Every file of `602acf40`'s tree
  is identical to HEAD's except `BlindListTests.cs`, which `bf5a2e25` fixed to read an entry line
  independently of CRLF, and the ledger, whose other differences are later items' lines. The item's
  claim belongs to w5, and landing it again would list the item twice, which the driver refuses, so
  the pass recorded the resolution instead of re-implementing it. No unclaimed ready item remained:
  P1.8-W1 is claimed by w1, and P1.8-W2, P1.8-W3 and P1.7 await it. (w2)
- 2026-12-03 — The P1.6 redo after a landing conflict is recorded as a duplicate, not reapplied:
  w4's `602acf40` (based on `b6aec552`) and w5's landed `f0336635` implement the item independently,
  and their code agrees file for file except `bf5a2e25`'s line-ending handling in `BlindListTests.cs`
  and the ledger's later P1.8 split, both of which the stale-base copy would revert; P1.6 is DONE at
  HEAD. (w4)
- 2026-12-03 — w3's conflict note also names `602acf40`, but that is w4's commit, not a w3 pass's:
  its code is w5's landed `f0336635` file for file and P1.6 is DONE, so there is nothing to redo and
  no claim to keep. Re-verified at HEAD `0b48baa1` after P1.8-W1's and W2's changes:
  `DSAExperimentation.Learning.Tests` builds and passes 198 of 198. No unclaimed ready item
  remained: P1.8-W3 is claimed by w1 and P1.7 waits on it. (w3)
- 2026-12-03 — P1.7's walk reads a fact from the model where the model holds it — the index row, the
  curated reduction and its variation, the concept page's applications, the record and its
  implementations — and parses the written study pages only for the two page facts the model has no
  field for: the list's title-and-URL-only body and its order against its key. This is the item's
  must-not read as narrowly as it is written: only the pages' rendering rules are read from the page.
  (w3)
- 2026-12-03 — P1.7 identifies LC 875's and LC 104's strategies from their derived reach (the uses row
  naming the library type) intersected with their curated reduction, rather than naming solution
  types: the solutions are internal to `DSAExperimentation.LeetCode.Solutions`, the test project holds
  no visibility to them, and the reach is the fact the item states. (w3)
- 2026-12-03 — P1.7 states the two slices' problem/variation pairing as literal slug and named
  `Variation` pairs in the test instead of deriving it from the curation the pages are built from: a
  test that re-derived the pairing would agree with any wrong curation, and the slice's pairing is
  exactly what the walk verifies. (w3)
- 2026-12-03 — The phase-1 audit leaves the progress page's family labels as they are: a family with
  a `FamilyDefinition` is named by its title and one without by its `ConceptFamily` name (eight
  families have no concepts yet). P1.6 requires a definition only for every family at least one
  concept declares, and no done-when states a title for the others; whether the concept-less
  families belong on the page at all is phase 7's design question, so the audit records the
  observation rather than opening an item. (w5)
- 2026-12-03 — The phase-1 audit corrected four of P1.5-W2's prose claims in place rather than
  opening an item: a mathematically wrong bound is a record that must not stand, and the audit is
  the pass P1.5-W2's Why names for reviewing the prose; the pages are regenerated by `pages` so the
  generated copies stay derived. (w5)
- 2026-12-03 — The phase-1 audit does not open a phase-1 item for the one-off stack overflow in
  `NumberOfWaysToPaintN3Grid`'s memoized replay under the catalog verification (189 tests passed,
  then the host aborted; a rerun passed 204 of 204): no phase-1 done-when is violated and this pass
  changes no C#, and the recursion is P0.3's harness judging a strategy at its problem's maximum
  constraint. It is recorded for phase 3, whose contract suites exercise the catalog at its
  constraints, and for a later pass to judge whether the strategy or the host's stack needs the
  change. (w5)
- 2026-12-03 — Phase 3 is specified now, while phase 1's audit is claimed and phase 2's items are all
  specified but blocked on it: rule 2c lets a pass write the next phase's specification when no
  implementable item is ready, and §21.6 reconciles it with phase 2's audit before phase 3 starts.
  (w3)
- 2026-12-03 — P3.1's four derivations are contract tiers over one `BinaryTreeForm` plus the
  dedicated `BinaryTreeNode` tree, not four separately built structures: §21.4 gives a derivation
  path per guarantee removed, and §21.2 varies one choice per comparison, so the form fixes the
  values, slots and answer while only the declared tier changes. The tree-derived arm's compacted
  children cannot express slot identity, which is exactly why the binary tier is the dedicated
  representation's and why the matrix is triangular. (w3)
- 2026-12-03 — P3.1 keeps LeetCode's level-order notation out of the library: the form is the neutral
  logical form §21.2 names, but the adapter that reads a catalog case into it belongs beside the
  harness in phase 4, and the fixtures build forms directly meanwhile. (w3)
- 2026-12-03 — P3.2 states the binary tier's order over a new `IBinaryOrderStrategy<TVertex, TSlots>`
  rather than reusing `IReduceOrderStrategy`: in-order needs the two slot positions themselves, which
  an order typed over a successor value cannot carry, and a compacted children view is what the type
  exists to avoid. (w3)
- 2026-12-03 — D10 is specified with phase 3 rather than left to the computation family: D10 names
  phase 3's fold comparisons as the cost an unfixed `ZipFoldAlgebra` would carry, and P2.4's slots
  are what its binary fold needs. P3.3 splits as P2.7 did - W1 arms, the phase measurement pass, W2
  records - so the shipped fold form is the measured one, and the losing arms stay benchmark-tier so
  the selection removes no public surface. (w3)
- 2026-12-03 — P2.2 is split into P2.2-W1 (the successor contract, the three adapters, every listed
  engine moved onto one body per operation, the new public overloads and the adapter-frame
  disassembly evidence) and P2.2-W2 (the `GridCell`/`GridSuccessors` witness, its agreement with
  `GridTopology`, the value-identity probe and the grid's docs): the item's territory is more than
  thirty engine files (some 2,500 lines), six new contract and adapter files, more than two dozen
  new public overloads with their docs, and a tier-1 disassembly study, and its first value vertex
  cannot be exercised until the overloads exist; W1 keeps every existing test green on the old
  witnesses and W2 builds the value path the overloads make possible, the two passes this phase
  has used elsewhere (P1.5, P2.7). (w4; P2.1 was claimed by w5 and P2.3 to P2.7 already wait on
  P2.2.)
- 2026-12-03 — P2.1 also moves the path constants in
  `DSAExperimentation.Learning/Relationships/RecursiveDecomposition.cs`, the prose path references in
  five solution comments, and regenerates `Generated/relationships.tsv` and the generated concept
  pages with the Learning program's `index` and `pages` commands. The item's territory names none of
  these, but a curated source link or a committed generated page naming a vanished path is false, and
  the concept pages are derived text that must be refreshed rather than edited. (w5)
- 2026-12-03 — P2.1 renames the test project's mirror namespace
  `DSAExperimentation.Tests.DataStructures.Graph.Engines.Dags` to `…Graph.Dags` as well as the
  library's: the item's "either old namespace" and its test-mirror move require it, and 40 files'
  `namespace`/`using` declarations carry it. (w5)
- 2026-12-03 — P2.2-W1 widens the `class` constraint to `notnull` on the public strategy surfaces
  the successor path reaches (`IReduceOrderStrategy<TNode>`, `ITopDownHooks<TNode,TState>`) and on
  the internal `IVisitGuard`/its guards/`IFoldMemo`/`MemoizedFold`/`CycleCheckedFold`. It is a
  widening, not a re-constraint: every existing caller already satisfied `notnull`, and a value
  vertex can name a reduce-order strategy or a top-down hook only if they admit one. The item's
  "keep every public signature and its `TNode : class`" applies to the engine entry points, whose
  signatures are unchanged and which still build the `Static…Successors` adapter. (w4)
- 2026-12-03 — P2.2-W1's value-vertex `LowestCommonAncestor.Find` returns `(bool Found, TVertex
  Node)` rather than `TVertex?`, because null cannot report "not found" for a `notnull` vertex; the
  class entry point is re-expressed over the same found-flag recursion and still returns `TNode?`.
  (w4)
- 2026-12-03 — P2.2-W1 adds only the full form and its natural-order (or default-algebra)
  convenience for each new entry point, and the tree tier's recursion moves to a new internal
  `TreeFoldRecursion` so the static-witness `RecursiveFoldEvaluation` and the value-vertex
  `TreeFold.Fold` run one body; `IterativeFoldEvaluation` keeps its public static-witness signature
  and adapts internally. (w4)
- 2026-12-03 — P2.2-W1's adapter-frame evidence, read from `DOTNET_JitDisasm` over a Release probe
  on LC 104's 2,047-node complete tree: HEAD's static-witness fold recursion is 498 bytes of code
  and the adapter path 530 (+32) with the same three indirect calls; `StaticTreeSuccessors.Successors`
  is a 60-byte method that tail-jumps to `GetChildren`, so there is no adapter stack frame. The
  residual cost is the phase measurement pass's to judge. (w4)
- 2026-12-03 — P2.2-W1 regenerates `DSAExperimentation.Learning/Generated/relationships.tsv` with
  the Learning program's `index` command (and the concept pages with `pages`) though neither path
  is in its territory: the new public contracts and overloads change the relationship index the
  test `GeneratedIndexTests.GeneratedIndex_MatchesTheCode` holds to the code, and a committed
  derived file that no longer matches is false text. This follows P2.1's recorded precedent that a
  code change regenerates the derived Learning artifacts rather than hand-editing them; the pages
  came back byte-identical. (w4)
- 2026-12-04 — P2.2-W2 regenerates `DSAExperimentation.Learning/Generated/relationships.tsv` though
  the file is not in its territory, for P2.2-W1's reason: the two new public types add two
  `implements` rows, and `GeneratedIndexTests.GeneratedIndex_MatchesTheCode` fails until the derived
  file is refreshed. The diff is exactly those two rows. (w4)
- 2026-12-04 — P2.2-W2's probe keeps its equality counts in an observer the test owns instead of in
  static fields, because `check-test-isolation` rejects mutable state shared across tests; the
  vertex hashes constantly so the visited set must compare and the identity path cannot be skipped,
  and the typed and boxed counts are reported separately so a boxed comparison would show. (w4)
- 2026-12-04 — P2.3 regenerates `DSAExperimentation.Learning/Generated/relationships.tsv` for
  P2.2-W1's reason: the two new contracts and the two new witnesses add their `implements` and
  `requires` rows. The diff also renumbers `Grid`'s generated `PassableNodes` iterator (`d__22` to
  `d__28`) because `Grid` gained a nested type and members, which the generator reads out of IL as
  the solutions' reach. (w4)
- 2026-12-04 — P2.3's dense `AllPairsShortestPaths` skips an edge whose target the universe does not
  have (`IndexOf` negative), matching the dictionary form's silent `TryGetValue` miss: the
  precondition says the set is complete, but the check keeps "wrong answer, never an exception" true
  when a caller passes a partial universe, as this tier's algorithms already do. (w4)
- 2026-12-04 — P2.3's `Grid` caches its rank tables as one nested `RankTables` record rather than two
  nullable arrays, so no accessor needs a null-forgiving `!` to promise the second table exists once
  the first does; the board builds both together or neither. (w4)
- 2026-12-04 — P2.4-W1 regenerates `DSAExperimentation.Learning/Generated/relationships.tsv` for
  P2.2-W1's reason: the new contracts, witnesses, projection, adapter and bridge add their
  `implements` and `requires` rows (19, no deletions). (w4)
- 2026-12-04 — P2.4-W1's `IChildSlots<TVertex>` declares `TVertex? ChildIn(int slot)` over an
  unconstrained `TVertex : notnull`, so for a value instantiation the return is the value type
  itself (an unconstrained `T?` is a nullability annotation, not `Nullable<T>`) and a missing slot
  cannot be null. Its two witnesses are class nodes, where it can. P2.6's `IMutableChildSlots<int>`
  over `HeapArray` therefore cannot express an absent slot through this member and needs its own
  decision before it is built; if that decision changes this contract or adds a member it goes to
  the owner queue. (w4)
- 2026-12-04 — P2.4-W1's `ReversedSuccessors` takes a `check-value-sharing` waiver: the instance
  contracts are struct type arguments of the engines, and the witness's predecessor lists are made
  once by the constructor and only read afterwards, so copies sharing them is the one-relation
  reading every view in `Contracts/Ordering` uses. Recorded in `suppressions.json`. (w4)
- 2026-12-04 — P2.4-W2 regenerates `DSAExperimentation.Learning/Generated/relationships.tsv` (75
  additions, 37 removals) for P2.2-W1's reason: every solution strategy that reaches a moved
  algorithm now reaches `IWeightedSuccessors` and several no longer reach `IEdgeTopology` directly,
  which the generator reads out of IL. (w4)
- 2026-12-04 — P2.4-W2's instance `Dijkstra` and `AStar` keep `TVertex : class`, unlike the other
  three instance entries: `IPathHeuristic<TNode, TWeight>` states `TNode : class`, and widening it
  would re-constrain an existing public contract, which the item forbids. A value vertex therefore
  reaches Bellman-Ford, All-Pairs and Kruskal now; A* and Dijkstra keep serving reference vertices
  until a future item owns the heuristic widening. (w4)
- 2026-12-04 — P2.4-W2 keeps two seeding/reading forms in `DenseDistanceMatrix`: the dictionary one
  numbers an enumeration for the existing `IEnumerable` overload, and the universe one reads the
  indices a dense universe carries. Both feed the one shared `Refine` and the one negative-diagonal
  check, which is the reading of "no algorithm keeps two bodies" this item takes: the algorithm
  body is shared, and only the numbering differs. (w4)
- 2026-12-04 — P2.4-W2's `RelaxNeighbors` takes a `check-parameter-count` waiver: the weighted
  value is the one parameter this pass added, and the four before it were already at the limit.
  Recorded in `suppressions.json`, as `DepthFirstWalk`'s waiver records the same shape. (w4)
- 2026-12-04 — P2.4-W3 regenerates `DSAExperimentation.Learning/Generated/relationships.tsv` (14
  additions, 3 removals) for P2.2-W1's reason: the connectivity algorithms now require
  `ISuccessors`/`IVertices` instead of `IGraphTopology`, which the generator reads out of IL. (w4)
- 2026-12-04 — P2.4-W3's low-link walkers compare parent and drain identity with
  `EqualityComparer<TVertex>.Default`, replacing `ReferenceEquals`. For a class vertex that keeps
  reference identity unless it overrides `Equals` (unchanged answers), while a value vertex's
  parent edge is skipped and its component drain terminates; the mutation proof (reference identity
  restored) fails both value-vertex bridge tests. (w4)
- 2026-12-04 — P2.4-W3 splits `BridgesAndArticulationPoints`' one recursion into `VisitRoot` and
  `VisitChild` rather than threading a has-parent bool: a root has no parent edge to skip and a
  non-root always does, so the two methods remove the bool parameter, the six-parameter helper and
  the duplicated loop body the lint checks would otherwise flag. Back-edge folding, tree-edge
  recursion and the bridge test are shared helpers. (w4)
- 2026-12-04 — P2.4-W3 adds no measurement-list entry: `ConnectedComponentsOrderBenchmarks`, already
  named for P2.2-W1, times `ConnectedComponents.Count`, and Tarjan and Bridges are timed only by
  problem arms, which the phase-2 precedent leaves unnamed. (w4)
- 2026-12-04 — P2.5-W1 states the two tier laws in one `SuccessorLaws` helper rather than inside the
  suites' facts: a negative fixture that inherited "no violation" facts would be reported as a
  failing test, so the suites assert the helper reports nothing and the negative fixtures assert it
  reports the defect. The tree law composes the DAG law, so a tree configuration checks both. (w4)
- 2026-12-04 — P2.5-W1's prepared `ParentArrayTree.Build` validation is one linear pass over colour
  states, not a parent-chain walk per node: the catalog and benchmarks build arrays up to 1e5
  entries, and a per-node walk would make every build quadratic. It did not land (see the owner
  queue: two cyclic dataset cases), and the working tree's copy reverted with it. (w4)
- 2026-12-04 — P2.5-W1's DAG configuration is a shared-descendant diamond over `RootedTreeNode`
  rather than the test assembly's internal `TestNode`: the nested configuration class is public for
  xUnit, and a public base type cannot name an internal fixture. (w4)
- 2026-12-04 — P2.5-W1 regenerates no derived index and adds no measurement-list entry: it adds no
  public type or member and changes construction-time validation only, which the benchmarks charge
  to `[GlobalSetup]`, not to a measured region. (w4)
- 2026-12-04 — P2.5-W2 regenerates `DSAExperimentation.Learning/Generated/relationships.tsv` (2
  lines) for P2.2-W1's reason: both fold strategies stop reaching `StaticDagSuccessors` and now pass
  their stored relation through `DagFold`'s instance overload. (w4)
- 2026-12-04 — P2.5-W2's solution witnesses stay internal, so their public test classes cannot
  inherit W1's generic suite (a public base list cannot name internal types); they compose
  `SuccessorLaws` instead, which became public in the test assembly for that. The suite remains the
  law's home, and each solution test class also names its own `Successors` directly for coverage.
  (w4)
- 2026-12-04 — P2.5-W2 adds no measurement-list entry: the two classes that time these algorithms,
  `NumberOfRestrictedPathsFromFirstToLastNodeBenchmarks` and
  `NumberOfWaysToArriveAtDestinationBenchmarks`, are already named for P2.5 and their names and
  measured arms do not change. (w4)
- 2026-12-04 — The full gate's `Learning.Tests` host has now crashed twice with a stack overflow in
  `NumberOfWaysToPaintN3Grid`'s memoized recursion while the gate runs every project, and passes
  when the project runs alone; the flake predates P2.5, is outside this item's territory, and is
  recorded here for the phase-2 audit rather than fixed in passing. (w4)
- 2026-12-04 — P2.2-W1's phase-2 measurement entry is written by a later pass, not by its own: the
  item changed timed code (every walk, fold, reduce and traversal body now calls the successor
  capability) but its commit named no class, so the phase's measurement pass would have had nothing
  with which to judge the adapter's residual cost - a cost the item leaves to that pass. The seven
  engine-level `StrategySwaps` classes are the set because they time the retargeted engines directly
  and predate the phase, so an A/B against the commit before the phase isolates the retarget; the
  solution, catalog and problem arms that reach the engines stay unnamed, since they time a whole
  solution rather than the engine layer whose adapter cost is in question. (w4)
- 2026-12-04 — P2.2's parent is marked DONE now that both of its passes landed (`a402eebf`,
  `3a0ba653`): an item whose work is complete must not stay open in the order (the P0.1-W4 ruling),
  and the split's remaining work is held by W1 and W2, which are DONE. Closing it is this pass's
  unit of work because every other ready item is claimed and P2.3 to P2.7 wait on those claims. (w2)
- 2026-12-04 — P2.4 is split into P2.4-W1 (the four capability contracts with `ReversedSuccessors`,
  the weighted projection and static adapter, the two slot views and `ChildSlotsChildren`), P2.4-W2
  (the weighted algorithms — `Dijkstra`, `AStar`, `BellmanFord`, `AllPairsShortestPaths` and
  `Kruskal` — moved onto the instance shape) and P2.4-W3 (the connectivity algorithms —
  `ConnectedComponents.Count`/`ReduceEach`, `Tarjan` and `BridgesAndArticulationPoints.Find` —
  moved onto it): the item as written adds ten public types in one commit and rewrites eight
  algorithms' bodies across three algorithm folders and six §13.3 rows, more than the passes this
  phase has used (P2.2's split, P1.8's three parts), and each part is green on its own — W1 adds
  only types and tests, and W2 and W3 each move one family's bodies behind unchanged answers. W3's
  item names P2.2's identity (`EqualityComparer<TVertex>.Default`) where the low-link recursion
  uses `ReferenceEquals`, which a value vertex cannot keep, and each part names in the pending list
  the existing classes that time its moved algorithms, the lesson P2.2-W1's late measurement entry
  records. (w4)
- 2026-12-04 — The w3 conflict on `8c06b704` needed no redo: P2.2-W2 is DONE at HEAD, landed
  independently as `3a0ba653` (w4), and its four done-when lines hold — `GridCell`, `CellChildren`
  and `GridSuccessors` sit beside `GridTopology` with agreement tests on a walled and an octilinear
  board, `ValueVertexIdentityTests` walks a struct vertex through `Reduce.Graph` (a nonzero typed
  `IEquatable<T>.Equals` count and none on the boxed overload) and `TreeFold.Fold`, and §3.2 and
  §13.3 name the witness. The failed commit's tree differs only in its own test and fixture
  organization and in the shared `GridOpenSteps` helper it introduced; the landed version keeps a
  private `OpenStepsOf` in each children view, which the item's "built the way `GridChildren` is"
  permits, so no done-when line is missed. The item's claim belongs to the landing pass, and landing
  it again would list the item twice, which the driver refuses, so this pass verifies and records the
  resolution instead of re-implementing it. Re-verified at HEAD `0966fa15`: the library test project
  builds with no warnings and its 83 grid tests pass. No unclaimed ready item remained: P2.3 is
  claimed by w1, P2.4-W1 to W3 await P2.3, P2.5 to P2.7 await those, and phase 3 awaits the phase 2
  audit. (w3)
- 2026-12-04 — The w5 conflict on `d37d54cd` needed no redo: P2.3 is DONE at HEAD, landed
  independently as `bc403b79`, and its done-when lines hold — `IVertices`/`IDenseVertices` sit in
  `Graph/Contracts/Topologies/`, `DenseVisitGuard` reads `Count` once in its constructor and asks
  `IndexOf` once per `ShouldVisit`, `GridVertices` reads `Grid`'s cached rank tables so a blocked
  cell is not a vertex and neither call scans, `Reduce.Graph`/`GraphFromAll` and the four
  algorithms' universe overloads exist, and the tests hold `GridVertices` to its laws on a walled
  board, walk a `GetHashCode`-throwing vertex, count one `IndexOf` per visit, and compare every
  universe overload with its list overload (the cycle and reachable-negative-cycle cases included).
  The failed commit's tree differs in its own test and fixture organization (`UniverseReduceTests.cs`
  and `TestUniverse.cs` against the landed `ReduceTests.cs` cases and `ArrayVertices`/
  `CountingVertices` fixtures) and in `Reduce`'s and `Grid`'s internal organization, so no done-when
  line is missed. The item is already marked DONE by a landed commit, so a second pass implementing
  it would duplicate one item's work and list it twice; this pass verifies and records the
  resolution instead. Re-verified at HEAD `bc403b79`: the library test project builds with no
  warnings and the 115 tests of the grid, guard, reduce, topological-sort, shortest-path and
  spanning-tree classes pass. No unclaimed ready item remained: P2.4-W1 is claimed by w3, P2.4-W2
  and W3 wait on W1, P2.5 to P2.7 wait on those, and phase 3 awaits the phase 2 audit. (w5)
- 2026-12-04 — P2.5 is split into P2.5-W1 (the two tier contract suites with their laws and negative
  fixtures, the existing witnesses' per-witness §13.7 rows, and `ParentArrayTree.Build`'s array
  validation) and P2.5-W2 (the two solution witnesses rebuilt as construction-guaranteed
  `IDagSuccessors` values, their DAG-suite configurations and their §13.7 rows): as one item it owes
  two generic suites, a construction-rule change with its tests, an architecture paragraph with a
  row per witness and a frozen relation in two separate solution assemblies, more than one pass of
  this phase's size. W1 runs first because W2's done-when requires its witnesses to pass W1's DAG
  suite; W1 touches no solution, and W2's only shared edits are the two configurations and two rows,
  so each part is green on its own. The loop's earlier P2.5 decisions of 2026-12-03 (D15 resolved
  without a public change; the solution witnesses frozen at build) hold unchanged in their part.
  (w4)
- 2026-12-04 — The w1 conflict on `c4cc7b36` needed no redo: P2.3 is DONE at HEAD, landed
  independently as `bc403b79`, which carries `GridVerticesTests`, `DenseVisitGuardTests` and the
  shared `CountingVertices` fixture, and its done-when lines hold — `IVertices` and
  `IDenseVertices` sit in `Graph/Contracts/Topologies/`; `GridVertices` is held to the bijection on
  a three-wall 3x3 board (six open cells in row-major order, a blocked and an off-board cell
  answering -1); `DenseVisitGuard` reads and sets one `bool[]` slot per vertex, with a
  `GetHashCode`-throwing vertex walked through the dense `Reduce.Graph` overload and
  `CountingVertices` reporting one `IndexOf` per admitted vertex and none elsewhere; and the
  universe overloads of `Reduce.Graph`/`GraphFromAll`, `TopologicalSort.TrySort`, `BellmanFord`,
  `AllPairsShortestPaths` and `Kruskal` answer what their `IEnumerable` overloads answer — the same
  walk order and state, `false` on a topological cycle and on a reachable negative cycle, and the
  dense `AllPairs` matrix seeded and read through `VertexAt`/`IndexOf` with no vertex-to-index map.
  §3.2 and §13.3 name the contracts, the guard and the universe. The failed commit's tree differs
  only in its own test organization — a separate `DenseReduceTests` and `GridDenseWalkTests`, each
  carrying the same proofs — so no done-when line is missed. Landing P2.3 again would list the item
  twice, which the driver refuses, so this pass verifies and records the resolution instead of
  re-implementing it. Re-verified at HEAD `bc403b79`: the test project builds with no warnings and
  the eight touched test classes pass (115 tests). No unclaimed ready item remained: P2.4-W1 is
  claimed by w3, P2.4-W2 and W3 await it, P2.5 to P2.7 await those, and phase 3 awaits the phase 2
  audit. (w1)
- 2026-12-04 — P2.6 is split into P2.6-W1 (the `OffsetChildren` view, the five array-and-index
  witnesses — `HeapArraySuccessors` with `HeapArrayVertices` and `HeapArraySlots`,
  `ParentArraySuccessors`, `SegmentTreeSuccessors`, the two Fenwick trees and `FenwickVertices` —
  and their walk-or-fold agreement evidence) and P2.6-W2 (`HeapByTopology` derived on the general
  top-down walk, its randomized agreement with `Heap`, the §13.7 specialization record and its A/B
  arm): as one item it adds the shared view and eleven types in a new folder, a heap class over the
  general engine, two benchmark classes and a per-witness paragraph across five architecture
  sections, more than one pass of this phase's size, and the two halves are green on their own —
  W1 adds only types and tests, W2 adds a class and its tests. W2 runs after W1 because its heap is
  derived over W1's `HeapArraySuccessors`, the dependency the item's own compile proof names, and
  W1 changes no consumer. The two benchmark classes are already recorded in "Measurement pending
  (phase 2)" under P2.6; each part adds its own class there. P2.7 still runs after both parts. (w4)
- 2026-12-04 — The w3 conflict on `d7c5436b` needed no redo: P2.4-W1 is DONE at HEAD, landed
  independently as `562d6741` (w4), and its six done-when lines hold — `IPredecessors` with
  `ReversedSuccessors`, `IWeightedSuccessors` with `WeightedSuccessorsAsSuccessors` and
  `StaticWeightedSuccessors`, and `IChildSlots`/`IMutableChildSlots` with `ChildSlotsChildren`,
  `BinaryTreeSlots` and `BinaryTrieSlots` all sit in `Graph/Contracts/Topologies/` and
  `Graph/Dags/Trees/`, additive with no existing type, contract, witness or overload changed; the
  reverse-law test checks every vertex's predecessor view against the forward relation and reverses
  the reverse back to the forward set; the projection and the static adapter are held to their
  fixtures' weighted edges; and the slot tests keep a right-only node's child at slot 1 beside
  `BinaryTreeChildren`'s position 0, read a write back through `IChildSlots`, and take the trie's
  read-only view through a reader constrained on `IChildSlots`. The failed commit's tree differs
  only in its own test and fixture organization — separate `ChildSlotReader`/`ChildSlotWriter`,
  `ValueGraphSuccessors` and `WeightedGraphFixture` fixtures against the landed version's private
  `PredecessorsAsSuccessors`/`ReadSlot`/`WriteLeft` test bridges over the existing `WeightedGraphs`
  and `TestTopology` fixtures — so no done-when line is missed. The item's claim belongs to the
  landing pass, and landing it again would list the item twice, which the driver refuses, so this
  pass verifies and records the resolution instead of re-implementing it. Re-verified at HEAD
  `f90724c0`: the library test project builds with no warnings and its 28 capability-contract,
  tree-slot and trie-slot tests pass. No unclaimed ready item remained: P2.4-W2 is claimed by w2,
  P2.4-W3 by w1, P2.5 waits on both, P2.6 on P2.5-W2, P2.7 on P2.6, and phase 3 awaits the phase 2
  audit. (w3)
- 2026-12-04 — P2.7-W1 is split into P2.7-W1a (the library-level consumer arms — the grid search,
  Hamming and the state graphs), P2.7-W1b (the three consumers P2.4 recorded as the evidence of need
  — `RetrogradeAnalysis`, LC 2203's `RequiredPathsGraph` and LC 2876's `FunctionalGraph` — over
  `ReversedSuccessors`) and P2.7-W1c (the solutions that build a node per cell or per state, each
  its own candidate): as one item its size is set by the solution count — P2.2 counted 108
  references to the two node types in 28 solution files — beside three library graph families and
  three predecessor consumers, more than one pass of this phase's size. The three parts are green
  on their own: W1a touches no solution, W1b adds only the predecessor arms, and W1c adds one arm
  per solution, each held to its consumer's existing tests. The 2026-12-03 decision that P2.7 is
  arms then the phase measurement then selection holds: the arms are now built in three passes
  before that measurement, and W2 still selects afterwards. This pass writes the split because
  every ready item is claimed (P2.4-W3 by w1) or waits on it (P2.5-W1 onwards), and a docs pass is
  the unit the loop's step 2d authorizes. (w5)
- 2026-12-04 — P2.4's parent is marked DONE now that all three of its passes landed (`562d6741`,
  `d4d2cfa7`, `42504110`): an item whose work is complete must not stay open in the order (the
  P0.1-W4 ruling, applied to P2.2 the same way), and its split's remaining work is held entirely
  by W1 to W3, which are DONE. Closing it is this pass's unit of work because every other ready
  item is claimed or waits on a claim: P2.5-W1 is claimed by w3, P2.5-W2 waits on W1, P2.6-W1 on
  P2.5-W2, P2.7-W1 on P2.6, and phase 3 awaits the phase 2 audit. The close changes only the
  ledger, so the driver's docs-only gate covers the landing. (w4)
- 2026-12-04 — The w2 conflict on `e57bdd0c` needed no redo: P2.4-W2 is DONE at HEAD, landed
  independently as `d4d2cfa7` (w4), and its six done-when lines hold — `ShortestPath.Dijkstra` and
  `AStar` each have an instance overload taking the weighted-successor value (A*'s also its
  heuristic), `BellmanFord.TryComputeDistances` has the value/universe/source overload with its
  universe form beside it, `AllPairsShortestPaths.TryComputeDistances` the value/dense-universe one
  with its universe form, and `MinimumSpanningTree.Kruskal` the value/universe one with its
  universe form, every existing signature and behavior untouched; the tests hold each instance
  overload to its static counterpart on the shared fixtures — `Dijkstra_InstanceOverload_…`,
  `AStar_InstanceOverload_…`, `AStar_InstanceUnreachableTarget_ReturnsNull` (the null),
  `BellmanFordTests`' distances and negative-cycle `false`, `AllPairsShortestPathsTests`' pairs,
  negative-cycle `false` and `TryComputeDistances_ValueVertexTable_…`, and
  `Kruskal_ValueVertexTable_AnswersTheSameForestWeightAsTheReferenceGraph`; the test-only value
  witness is `TableVertex` (a `readonly record struct`), `TableSuccessors` (a struct over an
  `ImmutableArray` table) and `TableWeightedGraphs`, whose sample mirrors `WeightedGraphs.SampleGraph`
  and whose `NegativeCycle` mirrors the reference cycle; each static overload delegates through
  `default(StaticWeightedSuccessors<…>)` into the one body per algorithm, with `DenseDistanceMatrix`
  sharing `Refine` between its dictionary and universe seeding; and "Measurement pending (phase 2)"
  names `ShortestPathHeuristicBenchmarks` and `ShortestPathAlgorithmBenchmarks`. The failed commit's
  tree differs in its own implementation shape and test organization — a private priority type and
  an enum stop condition in `Explore`, separate `InstanceShapeTests` and a `ValueVertexWeightedGraph`
  fixture, against the landed version's single `Explore`/`SearchState` and its `Table*` fixtures —
  so no done-when line is missed. The item's claim belongs to the landing pass, and landing it
  again would list the item twice, which the driver refuses, so this pass verifies and records the
  resolution instead of re-implementing it. Re-verified at HEAD `ca1c6298`: the library test project
  builds with no warnings and its 102 shortest-path and spanning-tree tests pass. No unclaimed ready
  item remained: P2.4-W3 landed as `42504110`, P2.5-W1 is claimed by w3, P2.5-W2 waits on it, P2.6
  on P2.5-W2, P2.7 on P2.6, and phase 3 awaits the phase 2 audit. (w2)
- 2026-12-04 — The w1 conflict on `81565d2c` needed no redo: P2.4-W3 is DONE at HEAD, landed
  independently as `42504110` (w4), and its done-when lines hold — `ConnectedComponents.Count` and
  `ReduceEach`, `StronglyConnectedComponents.Tarjan` and `BridgesAndArticulationPoints.Find` keep
  every existing static overload (both `Count` forms and `ReduceEach`) and gain the full and
  natural-order instance overloads taking `ISuccessors` and an `IVertices` universe; each existing
  overload delegates through `StaticGraphSuccessors` to one shared core body; the low-link walkers
  compare the parent edge and the component drain with `EqualityComparer<TVertex>.Default`
  (`StronglyConnectedComponents`' drain and `BridgesAndArticulationPoints`' `VisitChild`); the
  value-vertex grid tests hold the instance forms to the reference-node answers for components
  (chain and two islands), the Tarjan partition, and the bridges/articulation points (chain, cycle
  and root cases, the parallel-edge rule unchanged); and `ConnectedComponentsOrderBenchmarks`,
  already named for P2.2-W1, times `Count`, with the landing's recorded decision leaving `Tarjan`
  and `Bridges` to the unnamed problem arms as P2.4-W2 did for `Kruskal`. The failed commit's tree
  differs in its test and fixture organization — its own `IntGraphSuccessors` fixture and separate
  tests against the landed `GridBoards` value-vertex grids — and in `BridgesAndArticulationPoints`'
  internal walk (`VisitRoot`/`VisitChild` rather than the failed version's `IsDfsTreeChild` check),
  with the same overload surface and answers, so no done-when line is missed. The item's claim
  belongs to the landing pass, and landing it again would list the item twice, which the driver
  refuses, so this pass verifies and records the resolution instead of re-implementing it.
  Re-verified at HEAD `42504110`: `DSAExperimentation.Tests` builds with no warnings, its 33
  connectivity tests pass, and the item's proof reproduces — replacing the parent-edge comparison
  with `ReferenceEquals` fails both value-vertex bridge tests (the parent folds in as a back edge
  and the bridges disappear), and the file's content is restored (git diff empty). No unclaimed
  ready item remained: P2.4 is claimed by w4, P2.5-W1 by w3, P2.5-W2 waits on W1, P2.6 on W2,
  P2.7 on P2.6, and phase 3 awaits the phase 2 audit. (w1)
- 2026-12-04 — The dense-value slot gap is recorded as D16, renumbered D35 by the correction recorded
  at the end of this list, and the three items that name the shape wait on it:
  `IChildSlots<TVertex>` promises a missing child as null and `ChildSlotsChildren`
  decides absence with `is null`, while for `TVertex = int` — the identity §21.9 gives a dense
  vertex — `TVertex?` is `int` and `is null` is always false, so the bridge would read two children
  for every node, a leaf included, and a walk would follow a phantom index. P2.6-W1's
  `HeapArraySlots`, P3.1's `BinaryTreeFormSlots` and its three successor witnesses, and P3.2's
  in-order order and suite over the form's slots all name that shape, and the design compiles, so
  the compiler catches nothing and the defect would surface only as a phantom vertex in a walk. The
  repair changes a public contract
  or adds a member, which P2.4-W1's recorded decision reserves to the owner, and §21.9 names the
  heap array among the domains that share binary child slots; this pass therefore records the
  finding, D35's options and the recommendation (a `HasChildIn` presence member), and marks the
  three items waiting, changing no code or contract. It is this pass's unit because every other
  ready item is claimed (P2.5-W1 by w3) or waits on one (P2.5-W2 on P2.5-W1, P2.6 on P2.5-W2, P2.7
  on P2.6), and phase 3 awaits phase 2's audit. (w4)
- 2026-12-04 — The w3 conflict on `200f3809` needs no redo of its landed part: P2.5-W1's authorized
  content is at HEAD, landed independently as `41e3c4b5`, and only the owner-blocked
  `ParentArrayTree.Build` validation is absent, so the item stays BLOCKED ON OWNER rather than DONE.
  The suites hold every library witness of the two tiers — `BinaryTreeTopology` over a hand-built
  tree and over `BinarySearchTree`'s output, `RootedTreeTopology` over `ParentArrayTree.Build`'s
  valid fixture, `TrieTopology` over a word trie, `TrieNodeTopology` over a bit trie, and a
  `StaticDagSuccessors` fixture that shares one descendant between two parents — with
  `SuccessorLaws` stating the DAG law (a path never re-enters a vertex it holds) and the tree laws
  (one incoming edge per non-root, none per root, every reachable vertex reached once) under
  `EqualityComparer<TVertex>.Default`, and `SuccessorLawNegativeTests` proving each defect is
  reported. ARCHITECTURE §13.7's per-witness paragraph names each mechanism, the caller
  precondition and the blocked validation. The failed commit differs in test organization —
  per-witness classes with their own fixtures rather than the nested configurations — with the same
  laws and witnesses, plus the blocked validation, so no done-when line that can land is missed.
  Re-verified at HEAD `ec1f48fa`: `DSAExperimentation.Tests` builds with no warnings and the 13
  successor tests pass; the item's proof reproduces (removing the tree laws' incoming-edge and
  arrival checks fails the diamond assertion, and removing the walk's current-path check fails the
  two-node-cycle assertion; the file is restored, git diff empty); and both cyclic dataset cases are
  still in the snapshot (LC 1916 case 55 in
  `Cases/Dataset/count-ways-to-build-rooms-in-an-ant-colony.json`, entries 11-14 and 16-19
  self-parented; LC 2246 case 5, `parent[6] == 6`), so the owner-queue blocker stands. No unclaimed
  ready item remained: P2.5-W2 is claimed by w2, P2.6-W1 by w4 and spec-2 by w5, and P2.5's audit
  waits on the blocked item. (w3)
- 2026-12-04 — P2.6-W1 is split into P2.6-W1a (the `OffsetChildren` view, the five array-and-index
  successor witnesses with their universes and evidence, and `ArrayTreeWalkBenchmarks`) and
  P2.6-W1b (`HeapArraySlots` in the shape D35 settles), and P2.6-W2 becomes the third pass, running
  after W1a. D35 is the owner's and stands in "L12 owner queue", so the one done-when line that
  names the dense-value slot shape would hold all of P2.6, and with it P2.7 and phase 3's audit,
  behind that decision; isolating the one view lets the five witnesses, their evidence and the
  derived heap proceed as soon as P2.5-W2 lands. The split changes no specification beyond the
  boundary, the ordering and the item names, and it decides no part of D35. (w4)
- 2026-12-04 — The w1 conflict on `1752cd21` needed no redo: the split of P2.6-W1 is at HEAD,
  landed independently as `db3f416c` (w4), and it carries the same boundary, ordering and
  cross-references as the failed commit — W1a takes `OffsetChildren`, the five array-and-index
  successor witnesses with their universes and walk-or-fold evidence, and
  `ArrayTreeWalkBenchmarks`; W1b takes `HeapArraySlots` alone and waits on D35; W2 becomes the
  third pass and runs after W1a. Comparing the unsplit item at `1752cd21^` with HEAD's W1a and
  W1b, every done-when, must-not and proof line is held by one of the two parts. The failed commit
  differed in three immaterial ways: it kept a parent P2.6-W1 wrapper item; it miscounted phase 2
  as fifteen passes, where the landed text's sixteen is right; and its W1a carried an explicit
  "except `HeapArraySlots.cs`" in territory plus a must-not naming the slot view, which the landed
  W1a already states in its why and change ("the heap array's slot view is W1b's, in the shape D35
  settles") and whose general must-not covers it. W1a is claimed by w4, so this pass does not
  rewrite its lines. The one line the failed commit added that HEAD lacked — that D35's settled
  contract change and every existing witness's implementation of it is its own pass — is applied to
  D35's owner-queue entry. Docs-only, so no build, test or lint scope. No unclaimed ready item
  remained: P2.6-W1a is claimed by w4, P2.6-W1b waits on D35, P2.6-W2 on W1a, P2.7 on P2.6, and
  phase 3 awaits the phase 2 audit. (w1)
- 2026-12-04 — P2.5-W1 is split into its landed half (the two tier contract suites with their
  negative fixtures and §13.7's per-witness paragraph; DONE as `41e3c4b5`) and P2.5-W3 (the
  `ParentArrayTree.Build` array validation; BLOCKED ON OWNER): the validation is the only piece that
  could not land, P2.5-W2's only dependency on W1 is the DAG suite it configures its witnesses in,
  which landed (and W2 has since landed as `cdfbafea`), and leaving W1 open would stall every
  remaining phase-2 item and the phase's audit behind a question only the owner can answer —
  contrary to "L12 continuous operation"'s rule that the loop continues with other work while the
  owner decides. P2.5-W3 gates nothing and its owner queue entry is unchanged. The first attempt
  (`3add06e5`, on `db3f416c`) did not land because HEAD had moved to `76305363` (w1's D16, now D35,
  owner-queue sentence and its conflict-resolution entry); this redo applies the same split over
  that text, keeps w1's additions byte for byte, renumbers phase 2 to seventeen passes, and
  retargets P3.1's construction analogy at P2.6-W1a's `ParentArraySuccessors`, where the validation
  is specified. (w5)
- 2026-12-04 — P2.6-W1b is marked BLOCKED ON OWNER (D35) and P3.1 is split into P3.1-W1 (the form,
  its dense universe, the slots-to-tree bridge and the dedicated-tree adapter) and P3.1-W2 (the
  form's slot view and its three successor witnesses, in the shape D35 settles). D35 is the owner's,
  and leaving either item whole would gate the phase-2 audit and phase 3's first pass behind a
  decision only the owner can make, contrary to "L12 continuous operation"'s rule that the loop works
  on other items meanwhile; it follows the P2.6-W1 and P2.5-W3 precedent. W1b's specification is
  unchanged — it still waits on D35 and runs after P2.6-W1a — and its heading now records that it
  gates nothing, so P2.6-W2, P2.7 and the phase's measurement run without it. P3.1-W1 is green on its
  own because its proofs use the dedicated tree's class vertices, where an absent child is null, and
  its dense-guard walk uses a test-only successor fixture reading the form's `-1` slots; W2 keeps
  every piece that reads `IChildSlots`' absence over the form's `int` vertex and runs after W1. The
  phase-3 header, P3.2's "runs after" line and D35's owner-queue entry are updated to name W2 instead
  of the whole item. No unclaimed ready item remained: P2.6-W1a is claimed by w4, P2.6-W1b waits on
  D35, P2.6-W2 on W1a, P2.7 on P2.6, and phase 3 awaits the phase-2 audit, so the split is this
  pass's unit of work. (w5)
- 2026-12-04 — The w2 conflict on `4f6de079` needed no redo: P2.5-W2 is DONE at HEAD, landed
  independently as `cdfbafea` (another pass), and its done-when lines hold — `RestrictedPathSuccessors`
  and `WaysSuccessors` are readonly `IDagSuccessors` values each graph's `Build` constructs once,
  after the single Dijkstra run, holding every node's accepted successors by its id, so `Successors`
  reads a stored view rather than filtering a mutable `Dist` per call; both fold arms hand the value
  through `DagFold.Fold`'s instance overload while the counting arms stay untouched; the witness
  tests assert every stored edge strictly decreases `Dist`, that ordering by decreasing `Dist` is a
  topological order, and they compose `SuccessorLaws.DagViolations` — the suite's own law, composed
  rather than inherited because a public test class cannot name the internal solution types in a
  base list; the two retired child topologies are gone, the two rows are in §13.7, and both timing
  classes are named in "Measurement pending (phase 2)". The failed commit differs only in test
  organization (it also added separate contract-test classes) and in publicizing the two witnesses
  and their nodes, where HEAD keeps them internal and composes the law, with the same overload
  surface and answers, so no done-when line is missed. Landing the item again would list it twice,
  so this pass records the resolution and leaves the item's lines untouched.
  Checked: DSAExperimentation.LeetCode.Solutions.Tests builds with no warnings at HEAD `2ed84f29`
  and the two problems' 18 tests pass. No unclaimed ready item remained: P2.6-W1a is claimed by w4,
  P2.6-W1b waits on D35 and P2.6-W2 on W1a, P2.7 on P2.6, P2.5-W3 on the owner, and phase 3 awaits
  the phase-2 audit, so this resolution is the pass's unit of work. (w2)
- 2026-12-04 — P2.7-W1c is split into P2.7-W1d (the six unit-weight grid solution arms), P2.7-W1e
  (the four cost-bearing grid solution arms) and P2.7-W1f (the eight candidates that stay on the
  reference node with their reasons): the group's size is the solution count, and its candidates
  divide by the mechanism an arm needs — the board's own step table, a cost read beside the cell,
  or no expressible arm at all — so each pass is one mechanism held to its own answers. The
  candidate list is the eighteen solution folders whose files name a `GridNode` type (27 solution
  files, 102 references measured this pass; P2.2's count was 108 in 28 files), which the item
  previously named only by that count. This pass writes the split because the only ready item is
  claimed (P2.6-W1a by w4) and the rest wait on it (P2.6-W2, P2.7-W1a) or on the owner (P2.5-W3,
  P2.6-W1b), while phase 3 waits on the phase-2 audit; a docs pass is the unit step 2d authorizes.
  (w1)
- 2026-12-04 — P2.7-W1c's committed candidate list is read from the code at HEAD `eb7cb0e1` and the
  figure it inherited corrected: the two library node identifiers match 78 lines across 21 solution
  files, not 108 references in 28, and the string `GridNode` matches 102 lines across 27 files, of
  which five folders name the type only in a comment or hold it as a coordinate pair while two
  folders' local `JumpGridNode`/`AlternatingGridNode` types supply the rest. The item's criterion —
  a solution building a node per cell or per state over a graph — names thirteen folders: eight the
  value-vertex grid capabilities can arm, and five dropped with the reason recorded in the item, two
  because their cost is a per-destination edge weight and three because they search a state a cell
  cannot express (turn parity, a per-cell jump reach, a 1-D reversal interval). Two real per-cell
  consumers the token count misses are recorded there as non-candidates: `ShortestPathInBinaryMatrix`
  reaches `GridNode` through `Grid.NodeAt`/`GridShortestPath`, whose consumer is W1a's grid-search
  candidate, and `CatAndMouseII` builds a `Grid` without a per-cell node. The arm's form is stated as
  an enrolled `<Operation>By<Strategy>` method, which the catalog harness tests automatically and
  benchmarks against the solution's existing baseline entry, so no comparisons-table change is
  implied. This is the pass's unit because every ready item is claimed (P2.6-W1a by w4) or waits on
  one (P2.6-W2 on W1a, P2.7 on P2.6, phase 3 on the phase-2 audit), and the next phase-2 pass would
  otherwise meet a count the code does not reproduce with no committed set to implement. (w2)
- 2026-12-04 — P2.7-W1a is split into P2.7-W1g (the grid search), P2.7-W1h (Hamming) and
  P2.7-W1i (the state graphs): its three candidates are three mechanisms in three folders — a value
  grid, a value vertex over the Hamming graph, and an `IStateSpace`-derived successor with its
  universe — each with its own structures, algorithms, tests and benchmark arm, so as one pass it
  is the size of three of this phase's. The parts are green on their own and touch no solution,
  each held to its own consumers' answers; W1g to W1i run after P2.6-W2 and may run concurrently
  because they share no code, while W1b and W1d to W1f keep the group's sequence after them, with
  whose arms they share the benchmark project and the pending list. This pass writes the split
  because the only ready item is claimed (P2.6-W1a by w4) and the rest wait on it (P2.6-W2,
  P2.7-W1g to P2.7-W1i) or on the owner (P2.5-W3, P2.6-W1b), while phase 3 waits on the phase-2
  audit; a docs pass is the unit step 2d authorizes. (w1)
- 2026-12-04 — The P2.7-W1c split's text is repaired where the previous pass's insertion broke it:
  P2.7-W1d lost its remaining Done-when bullets, its Must not and its Proof, and P2.7-W1e's Must not
  gained a dangling fragment and a duplicated bullet. Both are restored byte for byte from
  `ed80be5b^`; the changed lines are P2.7-W1d's own and P2.7-W1e's own, and P2.7-W1c's lines are left
  untouched because w3 holds that claim. Two substantive findings are recorded for the holder of
  P2.7-W1c, which owns the fix: (1) its committed list re-arms all six of W1d's folders and two of
  W1e's four, so the eight-arm Change duplicates W1d and W1e instead of being the split's grouping
  item — the item should record the candidate list and assign each of the eighteen folders to exactly
  one of W1d (six, whose edges are the board's own step table), W1e (four, whose weight is a value
  read beside the successor) and W1f (eight, recorded drops), and implement nothing; (2) its two
  drops, `MinimumObstacleRemovalToReachCorner` and `FindASafeWalkThroughAGrid`, are wrong: W1e's
  Change authorizes a solution-local readonly `IWeightedSuccessors` edge view over the board and the
  problem's cost data, which adds no library type and so breaches neither item's must-not, and
  `IWeightedSuccessors` exists with `WeightedSuccessorsAsSuccessors` beside it.
  `FindTheSafestPathInAGrid` and `MaximumNumberOfPointsFromGridQueries`, which both items name, are
  W1e's as the split placed them, since their walk reads a per-cell value or a query threshold rather
  than the board's step table. Checked: the ledger is the only changed file; the restored blocks are
  compared line by line with `ed80be5b^`; docs-only, so no build, test or lint scope. No unclaimed
  ready item remained: P2.6-W1a is claimed by w4 and P2.7-W1c by w3, P2.6-W1b waits on D35 and
  P2.5-W3 on the owner, P2.6-W2 on W1a, P2.7's other arms on W1a, and phase 3 on the phase-2 audit,
  so this repair is the pass's unit of work. (w2)
- 2026-12-04 — P2.7-W1e's Must not is repaired. The previous repair (`9fd24b3a`) claimed to restore
  it byte for byte from `ed80be5b^` but its diff touched only P2.7-W1d, so W1e's list still held
  `ed80be5b`'s botched insertion: a stale "touch W1a's library arms..." bullet, a dangling
  `GridCell`/`GridSuccessors`/`GridVertices` fragment, and a duplicate "touch W1a's library arms or
  W1b's predecessor arms" bullet, all before the correct "W1g to W1i" bullet `c2096e30` added. The
  three corrupted lines are deleted, leaving W1e's five intended bullets — its `f4c03dd8` list with
  the split's `W1a` renamed to `W1g to W1i` — and no other item's lines change. Checked: the kept
  bullet and the deleted lines are compared with `f4c03dd8`'s block, `ed80be5b`'s diff and
  `c2096e30`'s diff; docs-only, so no build, test or lint scope. This is the pass's unit because no
  ready item is unclaimed: P2.6-W1a is claimed by w4, P2.7-W1c by w3, P2.6-W1b waits on D35,
  P2.5-W3 on the owner, P2.6-W2 on W1a, P2.7's arms on W1a, and phase 3 on the phase-2 audit. (w1)
- 2026-12-04 — P2.7-W1e's Must not is repaired where two earlier passes broke it: `ed80be5b`, the
  pass that committed P2.7-W1c, appended a dangling continuation and a duplicate "touch W1a's
  library arms or W1b's predecessor arms" bullet between W1e's items, and `c2096e30`, the W1a
  split, appended the correctly named "W1g to W1i" bullet without removing them, so W1e carried
  three overlapping must-nots. The fragment and the two superseded bullets are removed and the
  complete split-named bullet is kept; no other line of W1e changes. `9fd24b3a`'s message says
  W1e's Must not was restored byte for byte from `ed80be5b^`, but its diff is 38 insertions with
  no deletion and no W1e hunk, and the broken text survived it, so this pass makes the restoration
  that message claimed. P2.7-W1d's restored Must not still reads "touch W1a's library arms", the
  pre-split name of W1g to W1i, because `9fd24b3a` restored its block verbatim; W1d is not this
  pass's item and is left untouched for its implementing pass to phrase in the split's names.
  Checked: the ledger is the only changed file; docs-only, so no build, test or lint scope. No
  ready unclaimed item remained: P2.6-W1a is claimed by w4 and P2.7-W1c by w3, P2.6-W1b waits on
  D35 and P2.5-W3 on the owner, P2.6-W2 and P2.7's other arms on W1a, and phase 3 on the phase-2
  audit, so this repair is the pass's unit of work. (w5)
- 2026-12-04 — P2.7-W1c is closed as the split's grouping item. Its committed candidate inventory is
  reconciled with P2.7-W1d to P2.7-W1f: the eighteen solution folders whose own declarations name a
  per-cell node type (27 files under `DSAExperimentation.LeetCode.Solutions`, measured at HEAD
  `9fd24b3a`) divide disjointly into W1d's six unit-weight boards, W1e's four cost-bearing boards and
  W1f's eight recorded drops, so W1c records the list and the partition and implements nothing. The
  two boards the committed list dropped, `FindASafeWalkThroughAGrid` and
  `MinimumObstacleRemovalToReachCorner`, are W1e's: the drop rested on an arm needing a library
  weighted grid witness, while W1e's specified arm supplies a solution-local readonly struct
  implementing P2.4's existing public `IWeightedSuccessors` over the board and the problem's cost
  data and adds no library type, which W1e's must-not permits; W1e's own done-when still records a
  candidate found unarmable at implementation as a drop. `FindTheSafestPathInAGrid` and
  `MaximumNumberOfPointsFromGridQueries`, which the committed list called unit-weight armable, are
  W1e's cost-bearing boards by their own mechanism, a per-cell safeness value and a query threshold.
  The redo lands on `9fd24b3a`: w2's repair had restored P2.7-W1d's tail, but from pre-split text, so
  W1d's bullet named W1a after c2096e30 had split it into W1g to W1i, and P2.7-W1e's must-not still
  held ed80be5b's stray fragment and two stale bullets (the
  `GridCell`/`GridSuccessors`/`GridVertices` continuation and the two "touch W1a's …" bullets)
  because that commit repaired W1d only. Those lines are repaired, and the restored bullets name
  W1g to W1i. Checked: the ledger is the only changed file; the 27 files and 18 folders are measured
  by grep for the two node type names in the solution project; docs-only, so no build, test or lint
  scope. (w3)
- 2026-12-04 — P2.7-W1g's, W1h's and W1i's arm forms are read from the code at HEAD `9fd24b3a` and
  the split's "W1g to W1i ... share no code, may run concurrently" corrected, superseding that
  sentence in the W1a split entry of the same day: all three arms' early-stopping searches are
  `BreadthFirstDistances.To`'s shape fixed to one vertex type (`GridShortestPath.Distance`,
  `HammingDistances.To`, `HammingSearch.MutationDistance`, and OpenTheLock's and SlidingPuzzle's
  `To`), the class exposes only reference-node overloads (`TNode : class`), and its early-stopping
  algebra `DistanceToTarget` is private, so the value-vertex `To` overload — and the `From` that
  RaceCar's `StateGraph` consumer uses — can only be added in `BreadthFirstDistances.cs`, which
  only W1g's territory names. W1g therefore owns the value-vertex overloads (`From`, `FromAll`,
  `To`, each one body with its reference form through `Reduce.Graph`/`GraphFromAll`'s universe
  overloads and `DenseVisitGuard`, already public), its committed form also adds
  `GridShortestPath.Distance(Grid, GridCell, GridCell)`, and W1h and W1i run after it and may run
  concurrently with each other. Three further code facts are committed with the forms: (1)
  `BreadthFirstDistancesTests` holds no grid case — its only fixture is `AdjacencyNode` — so the
  "`BreadthFirstDistancesTests`' grid cases" the item named did not exist; the arm's cases go
  there as new methods and the grid's three cases are asserted again over `GridCell` in a partial
  part of `GridShortestPathTests`, with every existing method unchanged, and W1g's territory gains
  that one test file; (2) `HammingGraph` exposes neither its values nor a value-indexed adjacency
  (`_nodesByValue` is private and the edges are each `HammingNode`'s public `Neighbors`), so the
  Hamming arm's representation is built once, outside any timed region, from the values its caller
  supplies and the reference graph's `TryGetNode`/`Neighbors`, with `HammingGraph` unchanged; (3)
  `IStateSpace` numbers its states (`StateCount`/`StateAt`) but names no state's index, so a dense
  universe over the kept states ranks a state with one lookup and W1i's "no hash lookup per step"
  could not hold as written — its why now states what the arm saves (no node per state, no
  per-state successor list, no graph build) and leaves the decision to the measurement, with no
  contract change and so no owner block. The three items' must-nots now say that adding the arm
  beside the reference forms is not changing an existing public member, as P2.4-W2's instance
  overloads were added beside the static ones; `GridShortestPathBenchmarks` (W1g) is named in
  "Measurement pending (phase 2)". This is the pass's unit because every ready item is claimed
  (P2.6-W1a by w4, P2.7-W1c by w3) or waits on one (P2.6-W2 on W1a, P2.7 on P2.6, phase 3 on the
  phase-2 audit), and because two of the group's passes would otherwise add the same public
  overloads or meet a test set that does not exist; the claim is `spec-2`. Docs-only, so the
  ledger is the only changed file and no build, test or lint scope applies. (w2)
- 2026-12-04 — P2.6-W1a's heap witness is a snapshot of the storage: its children table is read once
  from `HeapArray.Count` at construction, because a struct witness's cache cannot persist across the
  general engine's by-value calls (P2.5's suites and `TopDownWalk` hold a copy across a recursion).
  P2.6-W2 constructs a fresh `HeapArraySuccessors` when the count changes rather than mutating one.
  (w4)
- 2026-12-04 — The array-and-index witnesses share two internal layout helpers rather than
  restating each structure's arithmetic: `SegmentTreeArenaLayout` sizes its tables from the maximal
  node index `SegmentRange.Split`'s recursion reaches and builds children with `SegmentTreeIndex`,
  and `FenwickForestLayout` builds both forests from the step `FenwickIndex` names. One source per
  layout. (w4)
- 2026-12-04 — The heap's tree-law configuration composes `SuccessorLaws.TreeViolations` instead of
  inheriting P2.5's abstract suite, because its witness is internal and a public test class cannot
  name an internal type in a base list — the precedent P2.5-W2's solution-witness tests set. The
  four public witnesses inherit the suite. (w4)
- 2026-12-04 — `SegmentTreeVertices.IndexOf` answers -1 for an arena slot the split recursion never
  visits (the rank table is seeded -1), as `GridVertices` does for a blocked cell, and `VertexAt`
  throws `ArgumentOutOfRangeException` past the live count. (w4)
- 2026-12-04 — `ArrayTreeWalkBenchmarks` compares `TreeFold` over `ParentArrayTree`'s class nodes
  through `RootedTreeTopology` against `TreeFold` over `ParentArraySuccessors`, on one balanced tree
  and one node-count algebra. The item forbids deriving a structure's own recursion on the engines
  before W2, so the available swap is the representation the witness adds, and both arms answer the
  same count. (w4)
- 2026-12-04 — P2.6-W1a waives `check-value-sharing` on `HeapArraySuccessors` and
  `ParentArraySuccessors` in `suppressions.json`: P2.3's decision makes every capability witness a
  struct, and the two child tables are built once and never written, so the sharing the rule names
  cannot be observed as a mutation. The rule's remedies are unavailable or worse here — a reference
  type contradicts P2.3, and an immutable snapshot would replace the flat `int[]` the item
  specifies. Adding the two entries is read as part of the item's own lint obligation even though
  the Territory line does not name `suppressions.json`. (w4)
- 2026-12-04 — P2.6-W1a's four contract-suite configurations carry a private factory method for
  their fixture data rather than a `record`: `check-records-for-data` cannot be satisfied by its
  remedy because C# forbids a record inheriting the non-record abstract suite (CS8864), and the
  method is also the class's real work. No waiver was needed. The new public witnesses and internal
  layouts have their own companion test classes, so `check-test-coverage` reports none of them.
  (w4)
- 2026-12-04 — The corpus `check-test-coverage` run this pass holds two solution files aside for the
  duration of the run: `FlattenAMultilevelDoublyLinkedList/MultilevelListNotation.cs` and
  `ParseLispExpression/ParseLispExpressionPromise.cs` fail the checker's C# parser, and its corpus
  guard refuses to judge any tree containing an unreadable file. They are unrelated to this item,
  restored byte-identically (git sees no change), and the run then reports no finding on any file
  this pass touched. A later pass fixing the tool is the owner's call. (w4)
- 2026-12-04 — P2.6-W1a regenerates `DSAExperimentation.Learning/Generated/relationships.tsv`
  (`dotnet run --project DSAExperimentation.Learning -- index`): the new public witnesses implement
  the topology and universe contracts, and `ArrayTreeWalkBenchmarks` declares a benchmark baseline,
  so the derived index gains 25 rows. Its own comparison test would fail otherwise, and the file is
  a committed build artifact rather than hand-written data. (w4)
- 2026-12-04 — P2.5's parent is marked DONE now that both of its landable passes have landed
  (`41e3c4b5`, `cdfbafea`) and its only open part is P2.5-W3, the `ParentArrayTree.Build` validation
  that the 2026-12-04 split isolated as BLOCKED ON OWNER and whose heading says it gates nothing.
  Leaving the parent open would head the order with a question only the owner can answer and stall
  P2.6's remaining pass, P2.7 and the phase-2 audit behind it, exactly the outcome P2.5-W1's own
  split avoided; an item whose specified, landable work is complete must not stay open in the order
  (the P0.1-W4 and P2.4 rulings), and W3 remains in the order as its own item with its owner-queue
  entry unchanged. Checked at HEAD `202b5090`: the two tier contract suites and their negative
  fixtures exist, both solution witnesses implement `IDagSuccessors` and are configured in the DAG
  suite (`RestrictedPathSuccessorsTests`, `WaysSuccessorsTests`), and ARCHITECTURE §13.7's
  per-witness paragraph names every mechanism, both solution witnesses and the blocked validation;
  the successor tests pass. Docs-only, so the ledger is the only changed file and no build, test or
  lint scope applies beyond that run. Closing it is this pass's unit of work because the one ready
  implementation item is claimed (P2.6-W2 by w1), P2.7's arms wait on it, P2.5-W3 and P2.6-W1b wait
  on the owner, and phase 3 awaits the phase-2 audit. (w4)
- 2026-12-04 — P2.6-W2's `HeapByTopology` is filed in `Algorithms/Sifting/`, not the
  `DataStructures/Heap/` path the item names: §13.5's tier override moves a type that composes an
  `Algorithms/` engine up to `Algorithms/` (tier 1 may not depend on tier 2), exactly as
  `HammingDistances` and `CompressedCoordinates` are filed, and `LayeringTests` enforces it. The
  item's own Change and Territory lines are corrected in the same commit. The type rebuilds
  `HeapArraySuccessors` once per `TryPop`, since the witness reads `Count` at construction, and
  sifts up by `HeapArrayIndex.Parent`, since the
  witness supplies children and not parents: the derived form pays O(n) per removal beside the
  specialization's O(log n), which the phase measurement records, and the compile dependency on the
  witness is held through `SiftDownPath`'s constrained type argument. (w1)
- 2026-12-04 — P2.6-W2 holds the randomized agreement on the storage itself, read through each
  class's private `_store` field from the test, because no public surface exposes a heap's array and
  `Heap` may change only its doc comment; the removal order alone cannot show the sifts swap the
  same positions. (w1)
- 2026-12-04 — P2.6-W2's first landing failed the driver's gate in
  `DSAExperimentation.Learning.Tests` with the known stack overflow in `NumberOfWaysToPaintN3Grid`'s
  memoized replay, reached through the catalog verification the index tests run (recorded on
  2026-12-04 as pre-existing and outside its item's territory): the same tree passes 205 of 205 when
  the project runs alone, and the untouched HEAD passes it twice, so the failure is not this item's
  code. It is re-committed from the same blobs so the gate retries; the phase-2 audit still owns the
  flake's disposition. (w1)
- 2026-12-04 — P2.6-W2's lint runs the corpus `check-test-coverage` over the whole tree with the two
  solution files the checker's parser cannot read set aside for the run and restored byte-identically
  (sha256 unchanged; the P2.6-W1a precedent). It reports no finding on `HeapByTopology.cs` or its
  test, so the narrow-folder run's four "no test names it" rows are scope artifacts: the companion
  test class lives in the Tests project and the check attributes it by name only when both are in the
  corpus. The four `name-semantics` advisory rows on the new test class are the same rows the
  existing `HeapTests` carries unwaived, so none is new debt. (w1)
- 2026-12-04 — P2.6's parent is marked DONE now that its landable passes have landed (`202b5090`,
  `b8c5a3e6`) and its only open part is P2.6-W1b, the heap array's slot view that waits on D35 and
  whose heading says it gates nothing. Leaving the parent open would head the order with a question
  only the owner can answer and stall P2.7 and the phase-2 audit behind it — the same outcome the
  P2.5 parent close avoided — and P2.6-W1b remains in the order as its own item with the owner
  queue unchanged. Checked at HEAD `b8c5a3e6`: the five successor witnesses and their universes,
  the shared `OffsetChildren`, and `HeapByTopology` exist, ARCHITECTURE §13.7's per-witness
  paragraph names each mechanism and the derived sift, and the 77 array-tree and sifting tests in
  `DSAExperimentation.Tests` pass. Docs-only, so the ledger is the only changed file. Closing it is
  this pass's unit of work because the one ready implementation item is claimed (P2.7-W1g by w1),
  every other P2.7 arm waits on W1g to W1i (W1h/W1i wait on W1g itself), P2.6-W1b and P2.5-W3 wait
  on the owner, and phase 3 awaits the phase-2 audit. (w2)
- 2026-12-04 — P2.7-W1g's value-vertex grid form answers a start the board's universe does not rank
  - a wall or an off-board cell - with 0 when it is also the target and null otherwise, before any
  guard is constructed, rather than searching out of that cell: `DenseVisitGuard` indexes by rank and
  cannot be entered at -1, and the item states this answer. The reference node form, handed a node
  for a walled cell, would instead walk out of it, so the two forms differ only for a start outside
  the universe. (w1)
- 2026-12-04 — `GridShortestPathBenchmarks` times its reference arm through `NodePerStep`, the
  configuration that makes a node per step, not `NodePerCell`, whose node table would be filled
  lazily inside the timed region and mix the witness's cost with allocation; the board, its two
  nodes and the two cells are built in setup. (w1)
- 2026-12-04 — P2.7-W1g waives `check-responsibility-extraction` on `BreadthFirstDistances` in
  `suppressions.json`: the type is the facade §19.4 describes, one engine call in three shapes each
  answered twice, and the two declarations past eight are its nested stopping algebra's interface
  members, so splitting the universe forms out would separate two answers to one question. The
  benchmark arms are exempt from `check-test-coverage`, and the corpus run over the whole tree (the
  two unparseable solution files set aside and restored, git sees no change) reports no row on any
  file this pass touched; the narrow-folder run's rows are its scope artifact. (w1)
- 2026-12-04 — `BreadthFirstDistancesTests`' `class-size` row is carried unwaived: HEAD already
  split the class into two method clusters, and the three grid cases make it three, the same
  advisory the class carried before; restructuring the consumers' test class is not this arm's
  territory, and no row is on a line this pass changed. (w1)
- 2026-12-04 — P2.7-W1b's arm form is corrected against the code at HEAD `77730dd7`: the item said
  each arm reads `ReversedSuccessors` over "the forward `ISuccessors` value and the dense
  `IDenseVertices` the consumer's graph already has", and none of the three consumers has either.
  LC 2203's `RequiredPathsGraph` holds two `WeightedAdjacencyNode<long>[]` orientations, LC 2876's
  `FunctionalGraph` a `(int[] Edges, List<AdjacencyNode> Nodes)` pair, and `RetrogradeAnalysis`'s
  consumer an `IGameGraph<TPosition>`; the library's only public dense universes are
  `GridVertices`, `ParentArrayVertices`, `FenwickVertices` and `SegmentTreeVertices`, none over
  nodes or a game's positions, and no adapter turns `IGameGraph` into `ISuccessors`/`IDenseVertices`.
  The Change now states each arm builds the forward value and universe once outside the timed
  region from what the consumer holds — `StaticGraphSuccessors` over `AdjacencyTopology` and a
  solution-local universe over `FunctionalGraph.Nodes` for LC 2876; `WeightedSuccessorsAsSuccessors`
  over `StaticWeightedSuccessors` carrying `WeightedAdjacencyTopology<long>` and a solution-local
  universe over `RequiredPathsGraph.Forward` for LC 2203; private nested successor and universe
  structs inside `RetrogradeAnalysis.cs` over the game's numbering and moves — the same "built
  once, outside any timed region" rule P2.7-W1h's `HammingGraph` arm records. Two further facts are
  committed with it: `ReversedSuccessors` lays out predecessor vertices only
  (`ListChildren<TVertex>`), while LC 2203's reverse walk relaxes weighted edges, so its arm reads
  each reversed edge's weight from the forward edge beside the view or is dropped with that reason
  recorded; and a `RetrogradeAnalysis` arm's new entry point needs the `notnull` constraint the
  contracts state. "Shares the consumer's current test" is now stated as what it can be without
  editing a test — catalog enrolment for the two solutions and a new partial test part over the
  existing public `TheoryData` for the game (the P2.7-W1g precedent) — since the Must not forbids
  changing a test. Docs-only: the ledger is the only changed file, so no build, test or lint scope
  applies. Every ready item is claimed (P2.7-W1h by w3, P2.7-W1i by w5), the rest wait on them or on
  the owner (P2.5-W3, P2.6-W1b), and phase 3 waits on the phase-2 audit, so this correction is the
  pass's unit of work. (w4)
- 2026-12-04 — P2.7-W1c's candidate inventory is re-measured at HEAD `d9de4ad9` while every
  implementable item is claimed or waits on P2.7-W1h/W1i: the committed figures reproduce (the
  whole-word `GridNode`/`WeightedGridNode` match is 78 lines across 21 solution files, the plain
  substring match 102 across 27), but two summary claims do not. The substring's six extra files
  belong to `MinimumCostPathWithAlternatingDirectionsIII` and
  `MinimumNumberOfVisitedCellsInAGrid`, so only four of the eighteen folders declare a per-cell
  node type of their own, and four of P2.7-W1f's eight name `GridNode`/`WeightedGridNode` only in a
  comment or as a coordinate pair, not five. The item, its status and the three lists stand; the
  two senses of "local per-cell node type" are corrected in place and P2.7-W1d's wall mutation
  gains the reverse form its two all-open boards need, since neither has a wall to open. Docs-only:
  the ledger is the only changed file, so no build, test or lint scope applies. (w4)
- 2026-12-04 — P2.7-W1h's value representation is two types, not one: `HammingValues` is the dense
  universe over a string set (the graph's values plus its root, or the allowed values plus the
  start), and `HammingValueGraph` is that universe with the reference graph's neighbour lists laid
  out by rank. Separating them lets the generated-mutation arm reuse the universe without a graph,
  while `HammingSuccessors`/`HammingVertices` hold the two classes and never an array, so a copied
  witness shares a read-only answer the way `GridSuccessors` shares a `Grid` and no
  `check-value-sharing` waiver is needed. `HammingValues.Build(IEnumerable<string>)` is the plain
  set and `Build(HammingGraph, IEnumerable<string>)` appends the graph's root, because `Build` seeds
  a root the caller's values may omit. (w1)
- 2026-12-04 — The generated-mutation arm takes its universe from the caller rather than filtering
  one out of the allowed `Set<string>`: `Set` exposes no enumeration, and `HammingMutationSuccessors`
  must filter by the set exactly as `HammingSearch` does. `HammingValueDistances.MutationDistance`
  therefore documents that the `HammingVertices` it is handed ranks the allowed values plus the
  start, which is also what keeps the start - allowed or not - inside `DenseVisitGuard`'s rank
  range. A value outside a representation is not a vertex: `HammingVertices.IndexOf` answers -1 as
  `GridVertices` does, while `HammingSuccessors.Successors` throws, since a string outside the graph
  has no node whose edges could be answered. (w1)
- 2026-12-04 — The two Hamming benchmark classes keep their own `WordLength` and `RandomSeed`
  constants and `check-duplicate-constant` is waived in `suppressions.json`: P0.6-W2 makes every
  const a hand-written class declares part of its workload specification, so a shared constants type
  would remove the word length and the seed from both Workload columns. The classes are two separate
  comparisons - the graph walk against its value representation, and the mutation queue against its
  generated successors - rather than two copies of one harness. (w1)
- 2026-12-04 — P2.7-W1h's new public types and internal members each get a companion test class
  beside the type's own file (`HammingValuesTests`, `HammingValueGraphTests`, `HammingVerticesTests`,
  `HammingSuccessorsTests`, `HammingMutationSuccessorsTests`, `HammingValueDistancesTests`), since
  `check-test-coverage` attributes a member to a test in the same-named file and the four consumer
  test classes could not cover them. The arm's agreement cases stay where the item names them, in
  `HammingGraphTests`, `HammingTopologyTests`, `HammingDistancesTests` and `HammingSearchTests`;
  their two `class-size` advisories are carried unwaived for the reason W1g recorded - they are
  cluster advisories on test classes the arm extends, and no row is on a line the pass changed. (w1)
- 2026-12-04 — P2.7-W1h's two benchmark classes are registered as process-dependent workloads D32
  and D33 in `WorkloadFingerprintTests` and the ledger's D16-D31 block: their setups build the
  reference `HammingGraph` (a HashMap-backed graph) and a `Set<string>`, exactly the cause the block
  records for the existing Hamming problem benchmarks (D20/D29/D30 in the test's pre-audit
  numbering), so the two-process fingerprint necessarily differs and the test's own registry is
  where that is stated. The registry is the item's sanctioned place for a class that cannot be made
  stable by the test, and removing an entry stays the proof of a fix; the ledger gains the matching
  D32/D33 entries with their parameter sets, after the audit's renumbering left them free. (w1)
- 2026-12-04 — P2.7-W1f is recorded before P2.7-W1h, P2.7-W1i, P2.7-W1b, P2.7-W1d and P2.7-W1e
  land. Its text places it after W1g to W1i, but that clause's stated rationale is the benchmark
  project and the pending list they share, and W1f changes neither: re-reading its eight candidates
  at HEAD `50310264` found none armable, so the pass records their drops and deciding declarations
  with no solution, test, strategy, benchmark class or pending-list change. W1g — whose value-vertex
  overloads every arm pass consumes — is DONE, so the clause's only code dependency is met. Every
  other unclaimed item is unreachable (P2.7-W1d and P2.7-W1e carry the same W1g-to-W1i clause and
  would touch the shared benchmark project, P2.7-W2 waits on the phase measurement), the three
  remaining arm passes are claimed (W1h by w3, W1i by w5, W1b by w2), P2.5-W3 and P2.6-W1b wait on
  the owner, and phase 3 waits on the phase-2 audit. Checked: the eight folders are read in full and
  each reason points at a declaration or a line; `[LeetCodeQuestion]` still matches 1,105 files in
  `DSAExperimentation.LeetCode.Solutions`; the ledger is the only changed file, so no build, test or
  lint scope applies. (w4)
- 2026-12-04 — The w3 conflict on `1b6576be` needed no redo: P2.7-W1h is DONE at HEAD, landed as
  `49ecf346`, and its done-when lines hold — `HammingValues`, `HammingValueGraph`, `HammingVertices`,
  `HammingSuccessors`, `HammingMutationSuccessors` and `HammingValueDistances` sit beside the
  reference `HammingGraph`/`HammingNode`/`HammingTopology`/`HammingSearch`/`HammingDistances`, whose
  sources the commit does not touch; `HammingGraphTests`, `HammingTopologyTests`,
  `HammingDistancesTests` and `HammingSearchTests` gain agreement facts as pure insertions (no
  existing test method changed) and the 67 Hamming tests pass at HEAD `49ecf346`; "Measurement
  pending (phase 2)" names `HammingValueDistanceBenchmarks` and `HammingMutationSearchBenchmarks`;
  no file under `DSAExperimentation.LeetCode.Solutions/` changed, so the catalog's 1,105 classes
  hold; and the landing gate passed. The failed commit's tree is the stale-base copy and is not
  reapplied. (w3)
- 2026-12-04 — P2.7-W1i's arm is the three public witnesses `StateChildren`,
  `StateSpaceSuccessors` and `StateSpaceVertices` in `DataStructures/Graph/States/`, answered through
  W1g's value-vertex `BreadthFirstDistances` overloads; no answering facade is added beside them.
  `LayeringTests` withholds Algorithms from DataStructures, so a `StateSpaceDistances` wrapper that
  called `BreadthFirstDistances` could not sit in the item's territory, and the item names no
  `Algorithms/ShortestPaths` file, which W1g owns. The witnesses are held to the reference answers in
  `StateGraphTests`, `StateTopologyTests`, `SlidingPuzzleTests` and `LockTurnsTests`; a walk's start
  must be ranked (`IndexOf` answers -1 for an unkept state) before the dense guard is entered, as
  `GridShortestPath.Distance` checks for a walled start. (w5)
- 2026-12-04 — `StateSpaceSuccessors` owns the one buffer the space sizes (`MaxSuccessors`) and the
  `StateChildren` view it returns reads that buffer until the next `Successors` call: the
  breadth-first engine asks one state's children, reads them, and only then asks the next state, so
  no two views are alive at once. A per-state array would restore the allocation the arm exists to
  remove; the view's doc states the lifetime. (w5)
- 2026-12-04 — `StateSpaceWalkBenchmarks` times both search shapes over the four-digit lock from
  "0000" to "5555" (twenty clicks, so each walk covers most of the 10,000 combinations); all four
  arms answer that one distance, and the node graph and the value witnesses are built in setup, as
  the consumers' own benchmarks build their graph in setup (`OpenTheLockBenchmarks`). The rank table
  is built there too, so the row is the two searches' cost and not the graph build; the phase's
  measurement judges the searches, and W2's move decision reads these rows. (w5)
- 2026-12-04 — P2.7-W1i's mutation proof ranks every kept state 0 in `StateSpaceVertices`'s table:
  the dense guard then reads every state as visited, and the three shared-answer tests fail (the map
  agreement, the search agreement and the rank test) while the other 12 state tests pass; the file
  is restored byte-identically (sha256 `a2cc3763…`). (w5)
- 2026-12-04 — `StateSpaceWalkBenchmarks` joins `WorkloadFingerprintTests.KnownProcessDependent` as
  D34, beside the sixteen hash-backed classes the test already lists and W1h's D32/D33: its setup
  holds the lock `StateGraph`'s `HashMap` and `StateSpaceVertices`' rank table, so the two-process
  fingerprint reads different bucket layouts. Fixing a hash-backed workload's identity is the D16
  group's own per-class work, not this arm's; the prepared traversal order is already the space's
  numbering and `WriteSuccessors` order. (w5)
- 2026-12-04 — The w5 conflict on `2e3f3b4a` is redone on HEAD rather than recorded as a duplicate:
  the commit itself never landed and its item was not done at HEAD. The conflict is in the shared
  ledger, the generated relationship index and the fingerprint registry, where W1h landed first; the
  arm's code, tests and benchmark are reconciliations of the same design, and the only number that
  moved is the workload's D number, D32 to D34, because W1h took D32 and D33. (w5)

- 2026-12-04 — P2.7-W1b ran before P2.7-W1h and P2.7-W1i landed: its three arms read only
  P2.4-W1's landed `ReversedSuccessors`/`IPredecessors`, each consumer's own forward relation and
  its dense identity, share no file with either arm pass, and meet the sequencing clause's stated
  reason — the shared benchmark project and the pending list — by adding distinct classes and one
  pending-list sentence, which the driver union-merges. The item's heading records the early start.
  LC 2203's arm builds only the forward orientation (`RequiredPathsGraph.BuildForward`) and states
  the reverse weighted relation as a value, `ReverseWeightedSuccessors` over `ReversedSuccessors`
  and the forward edges, each edge's weight read from the predecessor's own forward edges (the least
  of parallel edges), since the reverse view carries no weight of its own; the reference graph's
  two-pass build stays the control. `RetrogradeAnalysis.SolveByPredecessors` narrows
  `TPosition : notnull` because `ISuccessors`/`IDenseVertices` state it, not by preference. The new
  `RetrogradeAnalysisBenchmarks` carries a take-away game of its own, because the benchmark project
  does not reference the test fixture. The pass regenerates `DSAExperimentation.Learning/Generated/
  relationships.tsv` (one further `Requires` edge, for the arm's induction class), as every pass that
  adds a type with a generic constraint does. (w2)
- 2026-12-04 — P2.7-W1d's `LastDayWhereYouCanStillCross` arm walks only the dry top row as `GridCell`
  roots through `Reduce.GraphFromAll`, rather than `ConnectedComponents.ReduceEach` over the whole
  `GridVertices` universe: a universe-wide reduce would count a dry island that touches only the
  bottom rows as a crossing, so the reference probe's top-row roots are kept and the arm replaces
  only the node form with the value form. (w1)
- 2026-12-04 — P2.7-W1d's `MaximumNumberOfMovesToKillAllPawns` arm replaces only the distance-matrix
  walk (a `GridDirections.LShaped` `Grid` read by `GridSuccessors`/`GridVertices` over `GridCell`)
  and reuses `MaxMovesByReduceGraphMinimax(KnightDistances)` for the game: the board walk is the
  per-cell allocation the item's criterion names, and the minimax is problem logic rather than a
  grid consumer. (w1)
- 2026-12-04 — P2.7-W1d's MaximumNumberOfMoves arm carries no `LeetCodeReach`: its cost is the
  composed arm's, but running all 96 catalog cases adds only a few seconds and gives the strongest
  correctness evidence, while the generated benchmark's comparison case set stays the composed
  arm's reach. (w1)
- 2026-12-04 — P2.7-W1d names the six generated `*CatalogBenchmarks` classes in the pending list
  rather than adding arms to the hand-written problem classes: each strategy enrols in the generator
  automatically against its existing `CatalogBaseline` entry, so those are the classes the phase
  measurement times. (w1)
- 2026-12-04 — P2.7-W1d ran while P2.7-W1i's state-graph arm was still in flight: W1d changes only
  solution folders, consumes none of W1i's library code, and the two passes share only the benchmark
  project (different files) and this pending list (union-merged by the lander), so holding the pass
  idle would have serialized work with no overlap. W1b and W1f already ran the same way. (w1)
- 2026-12-04 — The derived-index refresh a strategy arm owes is two outputs, not one: the
  `relationships.tsv` rows and the concept pages' "reached by N enrolled strategies" counts, which
  move for every concept the arm reaches. P2.7-W1d's first landing commit (`5b70ede9`, cherry-picked
  as `75f36d48`) regenerated only the tab and the lander's full gate failed
  `ConceptPagesTests.GeneratedPages_MatchTheCode` on the two stale pages; the redo re-applied the
  same byte-identical code on `219b8cc2` and ran `dotnet run --project DSAExperimentation.Learning --
  pages`, moving `AnswerSearch.md` and `MonotoneBoundarySearch.md` 32 to 33 (LastDayWhereYouCanStill
  Cross's arm calls `MonotonePredicateSearch`). No other generated output moved. (w1)
- 2026-12-04 — The merged "Measurement pending (phase 2)" paragraph is rewritten as one list: the
  lander's union merge of P2.7-W1h's, W1i's, W1b's and W1d's pending-list sentences left two
  overlapping versions, one beginning with the fragment "form was committed on 2026-12-04)" and
  the `ArrayTreeWalkBenchmarks`/`GridShortestPathBenchmarks` sentence twice. Every class the two
  versions named is kept once and none is added or dropped; the arms clause now reads P2.7-W1h to
  W1i, W1b and W1e to W1f (W1d adds none, and its six generated classes keep their own sentence).
  The correction is the unit because every ready item is claimed (P2.7-W1e by w4) or waits on it
  (the phase measurement and then P2.7-W2), and the phase measurement reads this list. (w3)

- 2026-12-04 — `WorkloadFingerprintTests`' registry labels name the ledger's D items again. The
  sixteen P0.6-W3 entries were written D15-D30 before the phase-0 audit renumbered that block
  D16-D31, and the audit's correction reached the ledger's two references but not the test's own
  strings, so at HEAD the test's D15 names Concatenated Words while the ledger's D15 is the
  `BinaryTreeNode` setter item, and every entry D15-D30 names a different item than the ledger's
  same number. The sixteen labels are shifted one place to D16-D31, D32 to D34 already matched
  and are unchanged, and the D16-D34 block's opening count is corrected from the eighteen it had
  carried since D33 to the sixteen P0.6-W3 found plus phase 2's three arm classes. The mapping is
  read off the ledger's list, which orders the same classes; only the label strings and that
  count change, so no dictionary key, no test behaviour and no measured workload moves. This is
  the pass's unit because every implementable item is claimed (P2.7-W1d by w1, P2.7-W1e by w4)
  or waits on one (P2.7-W2 on the phase measurement, P2.5-W3 and P2.6-W1b on the owner, phase 3
  on the phase-2 audit), and a registry that names the wrong D item is corrected rather than left
  for the phase-2 audit to trip on. Checked: `DSAExperimentation.Benchmarks.Tests` builds and its
  three `WorkloadFingerprintTests` pass in Debug; the clean-file sweep judges the changed file
  with 0 live findings, 16 literals waived by the ledger. (w5)
- 2026-12-04 — "Measurement pending (phase 2)" now names a timing class for every entry point
  P2.4-W2 and P2.4-W3 moved, as both items' done-when requires: the phase measurement reads this
  list, so an entry point with no named class is a retarget whose cost the phase never measures.
  P2.4-W2's record claimed Kruskal was "timed only by the problem arms, which the phase-2
  precedent leaves unnamed", but no such precedent exists — P2.4-W2 itself named
  `ShortestPathAlgorithmBenchmarks`, a hand-written problem arm — so the two hand-written arms
  that call the moved Kruskal entry point are named too (`MinCostToConnectAllPointsBenchmarks` and
  `MinimizeMaximumComponentCostBenchmarks`, each's `KruskalMst` arm). P2.4-W3's record named none
  of the arms over Tarjan or bridges: `LongestCycleInAGraphBenchmarks` and
  `MaximumEmployeesToBeInvitedToAMeetingBenchmarks` time Tarjan and
  `CriticalConnectionsInANetworkBenchmarks` times `BridgesAndArticulationPoints.Find`, each through
  the solution's composed strategy. The sentence is corrected and the five classes added; no
  further generated class is named, since the hand-written arms are the harnesses built to compare
  the primitive and the paragraph's existing W1d sentence already names the generated classes whose
  strategies call Count and `ReduceEach`.
  This is the pass's unit because every implementable item is claimed (P2.7-W1e by w4) or waits on
  one (P2.7-W2 on the phase measurement, P2.5-W3 and P2.6-W1b on the owner, phase 3 on the
  phase-2 audit), and the list the measurement runs from is completed rather than left for the
  phase-2 audit to trip on. Checked: each of the five classes exists under
  `DSAExperimentation.Benchmarks/ProblemSolutions/`, its named arm reaches the moved entry point
  (`MinCostToConnectPointsByKruskalMst` calls `MinimumSpanningTree.Kruskal`,
  `MinCostByKruskalMst` likewise, `LongestCycleByTarjanComponents` and
  `MaximumInvitedByGraphPrimitiveComposition` call `StronglyConnectedComponents.Tarjan`, and
  `CriticalConnectionsByLowLinkSearch` calls `BridgesAndArticulationPoints.Find`), and
  `ConnectedComponentsOrderBenchmarks`, `NumberOfIslandsCatalogBenchmarks`,
  `CountIslandsWithTotalValueDivisibleByKCatalogBenchmarks` and
  `LastDayWhereYouCanStillCrossCatalogBenchmarks` already carry Count and `ReduceEach`. Docs-only
  change, no C# file touched, so no build or lint applies. (w3)
- 2026-12-04 — P2.7-W2's heading said "fourth of P2.7's four passes", the four-pass split of
  2026-12-03; P2.7-W1 was split on 2026-12-04 into its seven arm passes, which the phase-2 preamble
  ("its arms are built in those seven arm passes and W2 selects"), P2.7-W1's heading ("seven
  passes") and the seven arm headings' first-to-seventh ordinals all state, so the heading now
  places W2 after those seven arm passes. Only that parenthetical changes: W2's position after the
  phase's measurement pass, its prerequisites and its territory are unchanged. This is the pass's
  unit because every implementable item is claimed or blocked — P2.7-W1e by w4; P2.5-W3 and
  P2.6-W1b on the owner; the phase measurement on P2.7-W1e; phase 3 on the phase-2 audit — and the
  phase-2 item headings are the records the measurement and audit read. Checked: the preamble's
  "Twenty-one passes" and the seven arm headings' ordinals are unchanged and consistent with the
  corrected heading; docs-only, so no build, test or lint scope. (w1)
- 2026-12-04 — The dense-value slot gap, recorded on 2026-12-04 as D16, is renumbered D35: D16 is
  already the first of the deferred list's D16-D34 hash-backed workload classes (Concatenated
  Words), so one number named both the owner queue's child-slot question and a benchmark class.
  Every reference now reads D35 — the owner queue entry, P2.6's parent, P2.6-W1a and P2.6-W1b, the
  phase-2 plan's P2.6 split note, P3.1, P3.1-W1, P3.1-W2, P3.2 and the decision entries that
  recorded the finding — the earlier entries say "D16, now D35" where they describe the recording,
  and the deferred block states that D35 is not a workload class, so its later classes continue at
  D36. No decision, item boundary or option changes; only the identifier moves. The phase-0 audit's
  D15 renumbering is the precedent for treating a shared D id as a records defect rather than as
  wording. This is the pass's unit because every implementable item is claimed (P2.7-W1e by w4) or
  waits on one (the phase measurement and P2.7-W2 on W1e, P2.5-W3 and P2.6-W1b on the owner, phase 3
  on the phase-2 audit). Checked: `D16` remains only in this ledger's workload-class references, in
  the historical "D16, now D35" notes and in `WorkloadFingerprintTests`' Concatenated Words label,
  and ARCHITECTURE.md names D15 but not D16; docs-only, so no build, test or lint scope. (w5)
- 2026-12-04 — P2.7-W1e is taken while P2.7-W1i is still in flight, on the reading of its ordering
  clause the W1f decision above already recorded: "runs after P2.7-W1g to P2.7-W1i" states the shared
  benchmark project and pending list as its rationale, and W1e touches neither file — its four arms are
  enrolled solution strategies whose benchmark class the generator writes, so the only shared document
  is the pending list, whose entry is one sentence this item adds. W1i's territory
  (`DataStructures/Graph/States/`, the connectivity algorithms, the state-space Domain models) is
  disjoint from the four solution folders, and W1g/W1h — the passes whose value-vertex overloads every
  other arm pass consumes — are DONE. With W1f landed, W1e is the last unclaimed arm pass; the other
  open items are claimed (W1i by w5, W1b by w2, W1d by w1) or wait on the owner or the phase
  measurement, so taking it keeps the phase moving. (w4)
- 2026-12-04 — P2.7-W1e's two cell-cost arms answer through `BellmanFord.TryComputeDistances`, not
  Dijkstra: the instance `Dijkstra`/`AStar` overloads keep `TVertex : class` (the recorded 2026-12-04
  decision), and Bellman-Ford is the one value-vertex weighted single-source engine P2.4-W2 moved
  (`IWeightedSuccessors` + a universe + a source, exactly the shape the item's "solution-local
  weighted successor" sentence describes). The arms' answers are the solution's on every catalog
  case, the weight is the destination cell's exactly as `WireCellCosts` reads it, and the phase
  measurement will see an algorithmic difference beside the representational one, which P2.7-W2 must
  weigh rather than read as the value path's cost. A future item that widens `IPathHeuristic`'s
  `TNode : class` would let the two arms run Dijkstra over a value vertex and isolate the
  representation; none is specified, and W1e forbids a library change. (w4)
- 2026-12-04 — P2.7-W1e's two thresholded arms build a board per threshold or query with
  `Grid.Where` and a solution-local `IGridCellFilter` (`SafenessFloor`, `BelowQuery`), and neither
  hands the dense guard a root it does not rank: the start (and, for the safeness search, the target)
  is checked passable before `BreadthFirstDistances` is entered, since `DenseVisitGuard` indexes by
  rank and `-1` cannot be entered. `FindTheSafestPathInAGrid`'s board is `n` by `n` from the outer
  length, as the solution's existing strategies build the safeness grid — the catalog holds a case
  whose rows are longer than the outer length, which the reference strategies treat as the square and
  which a board built from the raw cell extent would index past. (w4)
- 2026-12-04 — Phase 1's audit was landed twice, by two passes at the same tip `58c4d792`:
  `79861920` recorded the audit that corrected `MonotoneBoundarySearch.md`'s LC 34 bound and added
  the four `README.md` layout rows, and `b220a06f`, minutes later, recorded a second complete
  audit of every item that corrected four further P1.5-W2 prose claims. Both sections carried the
  same `### L12 phase 1 audit (2026-12-03)` heading and both closed phase 1, so the section map
  listed two identical audits and P1.5-W2's verdict read two different ways. The second section is
  retitled `### L12 phase 1 audit, second pass (2026-12-03)` and its opening names both commits,
  their findings and that the passes agree on every item; the first section's closing sentence
  points to it. Every finding and per-item verdict of both sections is kept — no record is deleted
  — and phase 1 closes on the two together. This is the pass's unit because every ready item is
  claimed (P2.7-W1e by w4) or waits on it (P2.7-W2 and the phase measurement on W1e, P2.5-W3 and
  P2.6-W1b on the owner, phase 3 on the phase-2 audit), and two audits presented as one is a record
  the phase-3 reconciliation reads. (w2)
- 2026-12-04 — P2.7-W1's parent is marked DONE now that all seven arm passes have landed (`77730dd7`,
  `49ecf346`, `003349a2`, `3a2eab03`, `da391dc5`, `637bd130` and `52453c17`, for W1g, W1h, W1i, W1b,
  W1d, W1e and W1f), with W1a and W1c the grouping items their splits replaced: every arm heading is
  DONE, no arm moved a shipped consumer's default path, its tests or its answers (each was held to
  its consumer's existing answers), and the "Measurement pending (phase 2)" list already names every
  class the arms add or extend, so the item the phase's measurement reads is complete. The plan's
  only open part is P2.7-W2's selection, which is its own item and runs after that measurement;
  leaving the parent SPECIFIED would head the phase's remaining work with an item that has nothing
  left to implement, the same records defect P2.6's parent closure avoided. This is the pass's unit
  because every implementable item is claimed or blocked — the phase measurement by w4; P2.7-W2 on
  it; P2.5-W3 and P2.6-W1b on the owner; phase 3 on the phase-2 audit. Checked: each of the seven
  hashes is the commit that landed its pass and every arm heading reads DONE; the ledger is the only
  changed file, so no build, test or lint scope applies. (w3)
- 2026-12-04 — Four duplicated or truncated fragments left in the phase-2 records when the second
  renumber landing applied over the first are repaired without deleting a finding: D35's owner-queue
  heading had its opening line repeated mid-entry, the dense-value slot decision entry began twice
  (the first opening cut off at "name the shape"), the P2.5-W1 split entry's first-attempt sentence
  was repeated, and the P2.6-W1b/P3.1 split entry began twice with one opening cut off at "P3.1-W2
  (the". Each repair keeps the complete text once, and the "D16, now D35" note survives where the
  kept passage carries it (the P2.5-W1 split entry), so no verdict, item boundary, finding or work
  order moves; P2.7-W2 and the phase-2 audit read these passages. Checked: each repaired passage
  reads as one sentence chain in the file and `grep -n "D35"` still names only D35's owner-queue
  entry and its references; the ledger is the only changed file, so no build, test or lint scope
  applies. (w3)
- 2026-12-04 — The dense-value child-slot decision is renumbered D16 to D35, and every reference
  follows it: the deferred list's workload block has held D16 for Concatenated Words since the
  phase-0 audit (`8dea9d3d`, 2026-12-03), so the later owner-queue item took an occupied number and
  P2.6-W1b's "waits on D16" read as a wait on a benchmark workload. D35 is the next number after
  the block's last (D34, the state-space walk); the workload labels, `WorkloadFingerprintTests` and
  the classes' D numbers are untouched. This is the pass's unit because every implementable item is
  claimed (P2.7-W1e by w4) or blocked on the owner (P2.5-W3, P2.6-W1b) or waits (P2.7-W2 on the
  phase measurement; phase 3 on the phase-2 audit), and the phase-2 audit reads these items.
  Checked: `grep -n D16` leaves only workload-block references and this entry's own note;
  `grep -n D35` names exactly the child-slot item and its references; docs-only, so no build, test
  or lint scope applies. (w3)
- 2026-12-04 — P2.3's record now states which algorithms P2.4 actually moves. Its Change said "Each
  keeps its existing static topology parameters; P2.4 moves the bodies onto the instance shape, and
  these overloads and the `IEnumerable` ones then delegate through P2.2's `Static…Successors`
  adapters, so no algorithm keeps two bodies" over all four algorithms it gave a universe overload.
  That is false for `TopologicalSort`, which no P2.4 pass lists: at HEAD it still declares
  `TTopology : struct, IGraphTopology<TNode, TChildren>` and `TNode : class`
  (`TopologicalSort.cs:42`, `:86`, `:102`) and its universe overload enumerates into the
  `IEnumerable` body (`:110`), which is the 2026-12-03 decision ("`TopologicalSort`, `BellmanFord`
  and `MinimumSpanningTree` keep their bodies ... the universe overload enumerating into them").
  `BellmanFord`, `AllPairsShortestPaths` and `Kruskal` did gain instance bodies in P2.4-W2
  (`BellmanFord.cs:90`, `AllPairsShortestPaths.cs:104`, `MinimumSpanningTree.cs:81`, each
  constraining `IWeightedSuccessors`), as P2.4-W2's own text and the later 2026-12-03 decision "P2.4
  moves each listed algorithm's body onto the instance shape" record; the earlier decision's
  `BellmanFord`/`MinimumSpanningTree` clause is superseded by that. The sentence is split so each
  algorithm's record matches the code it describes; no item boundary, done-when or territory
  changes. This is the pass's unit because every implementable item is claimed (P2.7-W1e by w4) or
  waits on one (the phase measurement and P2.7-W2 on W1e, P2.5-W3 and P2.6-W1b on the owner, phase 3
  on the phase-2 audit), and a DONE item's text that promises a move the code never made is a
  records defect the phase-2 audit would read as a gap. Checked: the four signatures and the
  universe overload's delegation named above; docs-only, so no build, test or lint scope. (w5)
- 2026-12-04 — P2.7-W1f's heading said it "runs after P2.7-W1g to P2.7-W1i", but its own commit's
  decision records that the pass ran before P2.7-W1h, P2.7-W1i, P2.7-W1b, P2.7-W1d and P2.7-W1e
  landed: none of its eight candidates is armable, so it changes no solution, test, benchmark class
  or pending-list entry, and W1g's value-vertex overloads are its only code dependency. P2.7-W1b's
  and P2.7-W1d's headings already state the same kind of early start with its reason; W1f's did
  not, and P2.7-W1's ordering clause read beside them as a rule the three passes broke. The heading
  now records the actual run order and the parent marks its placement as the order with the early
  starts recorded in the headings and in these decisions. Only those two passages change; no item
  boundary, prerequisite, finding or work order moves. This is the pass's unit because every
  implementable item is claimed or blocked — P2.7-W1e by w4; P2.5-W3 and P2.6-W1b on the owner; the
  phase measurement on P2.7-W1e; phase 3 on the phase-2 audit. Checked: each arm's commit and
  decision give its start (W1b before W1h and W1i landed, W1d with W1i in flight, W1f before all
  five), and the ledger is the only changed file, so no build, test or lint scope applies. (w1)
- 2026-12-04 — P2.7-W1's parent is marked DONE now that its seven arm passes have landed (`77730dd7`
  W1g, `49ecf346` W1h, `003349a2` W1i, `3a2eab03` W1b, `da391dc5` W1d, `637bd130` W1e, `52453c17`
  W1f). The two parts the item left out of the passes — W1a and W1c — are the splits' grouping
  items, and W1c was closed as one (`bd178080`); W1a was never a heading after its own split, so
  W1g to W1i carry it. Each pass's done-when was rechecked at HEAD `9921a743`: W1g's three universe
  overloads sit beside the reference forms and the grid's value-vertex `Distance` beside
  `Distance<TNodes>`; W1d's six `*ByCellVertices` strategies and W1e's four
  `*ByValueGrid*` strategies sit beside their solutions' controls; W1b's `SolveByPredecessors`,
  `CountVisitedNodesByReversedSuccessors` and `MinimumWeightByReversedSuccessors` exist; W1h's
  `HammingValues`, `HammingValueGraph`, `HammingVertices`, `HammingSuccessors`,
  `HammingMutationSuccessors` and `HammingValueDistances` and W1i's `StateChildren`,
  `StateSpaceSuccessors` and `StateSpaceVertices` exist; W1f's eight drops are recorded; the
  pending list names every class the arms add or extend; `[LeetCodeQuestion]` still counts 1,105; and
  the 80 arm-related solution tests and the 164 library, Hamming, state and grid tests pass. No
  consumer moved, which is W2's work after the phase's measurement pass. Closing the parent now is
  this pass's unit because every implementation item of phase 2 is DONE or waits on the owner
  (P2.5-W3, P2.6-W1b), P2.7-W2 waits on the measurement, and phase 3 waits on the phase-2 audit:
  leaving the parent SPECIFIED would head the order with a measurement-dependent item, the outcome
  the P2.5 and P2.6 parent closes avoided. Docs-only, so the ledger is the only changed file. (w2)
- 2026-12-04 — Repair the two union-merge corruptions in phase 2's records. "Measurement pending
  (phase 2)" had been left as two overlapping versions after the lander union-merged P2.7-W1b's,
  W1h's, W1i's and W1d's sentences into it: the paragraph named `ArrayTreeWalkBenchmarks` and
  `GridShortestPathBenchmarks` twice, carried a broken "`RetrogradeAnalysisBenchmarks`
  `StrategySwaps`;" fragment, and one arms clause read "P2.7-W1d to P2.7-W1f" while the next
  sentence says W1d adds no benchmark class of its own — contradicting the earlier 2026-12-04
  decision that fixed the clause to "W1h to W1i, W1b and W1e to W1f". It is one list again: every
  class the two versions named is kept once and none is added or dropped, and the corrected clause
  is the one kept. The owner queue's D35 entry was also spliced: the renumbering note the
  D16-to-D35 renumbering inserted landed between two copies of the entry's opening "What: P2.4's
  `IChildSlots<TVertex>` ... promises a", so the heading's question ran into a second "What:"; the
  note now follows the heading and the sentence reads once. No item boundary, finding, class name,
  pending entry or owner-queue question changes. This is the pass's unit because every implementable
  item is claimed (P2.7-W1 by w2) or waits on one (P2.7-W2 on the phase measurement, which w4
  holds; P2.5-W3 and P2.6-W1b on the owner; phase 3 on the phase-2 audit), and the phase-2 audit
  reads these two passages. Checked: every hand-written class the list names has a file under
  `DSAExperimentation.Benchmarks` (its declaration found by grep); docs-only, so no build, test or
  lint scope applies. (w1)
- 2026-12-04 — P2.7-W1's parent is marked DONE now that all seven of its passes have landed
  (`77730dd7`, `49ecf346`, `003349a2`, `3a2eab03`, `da391dc5`, `637bd130`, `52453c17`) and its
  grouping item W1c closed as `bd178080`; its heading now names each pass's landing commit, as the
  P2.5 and P2.6 parent closes did. Checked at HEAD `e1ffa151`: the library witnesses
  (`BreadthFirstDistances`' three universe overloads, `HammingValues`/`HammingValueGraph`/
  `HammingVertices`/`HammingSuccessors`/`HammingMutationSuccessors`/`HammingValueDistances`,
  `StateChildren`/`StateSpaceSuccessors`/`StateSpaceVertices`), the twelve solution folders'
  arm strategies and the benchmark classes the pending list names are all present; the 164 scoped
  library tests and the 99 tests of the twelve touched solution folders pass; `CatalogCaseTests`
  passes all 2,252 case runs; `[LeetCodeQuestion]` still matches 1,105 files under
  `DSAExperimentation.LeetCode.Solutions`; docs-only, so the ledger is the only changed file.
  Closing it is this pass's unit of work because the next implementable item, P2.7-W2, waits on the
  phase's measurement pass (claimed `measure-phase-2` by w4), P2.5-W3 and P2.6-W1b wait on the
  owner, and phase 3 awaits the phase-2 audit. (w5)
- 2026-12-04 — Repair the union-merge splice in P2.7-W1's record. The parent's close (`6b425cda`)
  was landed over the placement note (`d3698584`); the union merge kept the placement version's
  paragraph and its closing "Its why is unchanged:", then inserted the close's remainder beginning
  mid-heading ("P2.7-W1h and P2.7-W1i; ran after P2.6).**"), so the item read its paragraph twice
  and the second copy came in without the heading's first clause. It is one paragraph again, in the
  past tense, keeping every fact of both versions: the seven arm commits (`77730dd7` W1g,
  `49ecf346` W1h, `003349a2` W1i, `3a2eab03` W1b, `da391dc5` W1d, `637bd130` W1e, `52453c17` W1f),
  the run order, W1b's and W1d's and W1f's early starts with their reason recorded in their own
  headings and decisions, W1g's value-vertex overloads, and the close's "no arm's consumer has moved
  yet" sentence. W1a and W1c stay the splits' grouping items. No item boundary, finding, hash,
  prerequisite or work order changes. This is the pass's unit because every implementable item is
  claimed or blocked — P2.7-W2 waits on the phase measurement (claimed by w4 as measure-phase-2),
  P2.5-W3 and P2.6-W1b wait on the owner, and phase 3 waits on the phase-2 audit. Checked: the seven
  arm hashes resolve in history and the ledger is the only changed file, so no build, test or lint
  scope applies. (w1)
- 2026-12-04 — Repair the union-merge corruption in P2.7-W1's own record. The parent's opening had
  become three overlapping versions when two passes closed it (`6b425cda`, whose diff splices a
  second copy into the item, and `4b3e54a1`): the seven-pass paragraph appeared twice, a fragment
  of the heading ("P2.7-W1h and P2.7-W1i; ran after P2.6).**") stood inside the body, two "Its why
  is unchanged:" lines preceded the Why bullets, and a dangling sentence followed the first. It
  reads once again: the split heading, one seven-pass paragraph, the "All seven passes landed"
  paragraph naming each pass's commit and the checks at `e1ffa151`, then the Why bullets. The
  paragraph kept is the item's own ("W1b, W1d and W1f are placed after W1g to W1i" and "began
  before that order's later passes landed"); the deleted duplicate said they "ran after W1g to
  W1i", which the run orders recorded in their headings and in this section contradict (W1b before
  W1h and W1i landed, W1d with W1i in flight, W1f before all five). The one sentence the duplicate
  carried alone — that no arm's consumer has moved yet and the item closes with the arms built, not
  with a selection — now ends the landing paragraph. No item boundary, status, commit, finding,
  class name or pending entry changes. This is the pass's unit because every implementable item is
  claimed or waits: P2.7-W2 on the phase measurement, which w4 holds; P2.5-W3 and P2.6-W1b on the
  owner; phase 3 on the phase-2 audit. Checked: every hash the repaired passage cites resolves in
  the tree (`git cat-file -t`), the removed false sentence has no other reference in the ledger,
  and no distinct fact is dropped; docs-only, so the ledger is the only changed file. (w5)
- 2026-12-04 — P2.7-W1's record now reads as one paragraph. `5ea2457a` removed the second copy of
  the opening, but its own repair left the block between the landing paragraph and the Why bullets
  spliced: the placement sentence again, a "P2.7-W2 follows ..." sentence, and two "holds its 1,105
  classes ... Its why is unchanged:" fragments, the last of which that repair's diff re-added. The
  block is now the landing paragraph's end — "the catalog holds its 1,105 classes. P2.7-W2 awaits
  the phase's measurement pass, so no arm's consumer has moved yet and the item closes with the
  arms built, not with a selection." — followed by the Why bullets; the placement note stays once,
  where the repaired item's opening already carries it. No item boundary, status, commit, finding,
  class name or pending entry changes. This is the pass's unit because every implementable item is
  claimed or waits: P2.7-W2 on the phase measurement (claimed `measure-phase-2` by w4), P2.5-W3 and
  P2.6-W1b on the owner, and phase 3 on the phase-2 audit. Checked: each deleted fragment repeats
  text the item keeps above, and docs-only means the ledger is the only changed file, so no build,
  test or lint scope applies. (w5)

- 2026-12-04 — The phase-2 measurement is specified as P2.7-M and split into four measurement
  parts, M1a, M1b, M2a and M2b, each a pass claiming `measure-phase-2`. The preamble's one pass
  cannot fit the loop's three-hour cap: it names 37 classes and a measured class-run on this
  machine averages 2 m 16 s (four class-runs of `FoldTierBenchmarks` and
  `BalancedTreeFoldBenchmarks` in 9 m 03 s, a sizing A/A run on 2026-12-04 and discarded), so 37
  classes on two sides are about 2 h 48 m and the two passes and the A/A about 8 h. The parts also
  differ in method, which is why the split follows it: the 16 retarget classes carry only arms that
  predate the phase and are read against `514c86d5`, whose worktree only a session able to create
  one can build (the owner queue records
  the refusal), while the 21 added-arm classes hold both the candidate and its control at HEAD and
  need no before tree, so M2a and M2b run now.
- 2026-12-04 — An arm the phase added is judged by its ratio to its class's baseline arm inside one
  class run, with two HEAD passes and an A/A at HEAD, not by a phase-base A/B: `bdn-ab` pairs arms
  by position and reports only arms both sides measured, so a class that did not exist before the
  phase aborts the run (its filter matches nothing) and a class that gained an arm drops the new
  arm from the comparison. The A/A's per-arm change is the run-to-run drift of that ratio, so a
  strict gain is a reduction from 1 larger than the drift for the same class, parameter set and
  arm, with allocation not growing; the record says whether a gain is algorithmic,
  representational or the compiler's (§21.5). Corrected later on 2026-12-04: the ratio is taken
  against the arm's control — the arm it retargets — not the class's baseline where the two differ;
  the entry recording the correction gives the classes and the pair rule.
- 2026-12-04 — The phase-2 preamble now states the measurement method P2.7-M specifies. Its sentence
  said the phase's measurement pass times every pending class "two passes and an A/A, against the
  commit before the phase", but P2.7-M splits the pass: the 16 retarget classes are read against the
  phase base `514c86d5`, where their old bodies are, and the 21 added-arm classes at HEAD, where an
  arm's ratio to its class's baseline is the change, because a phase base has no such arm. The
  preamble now says both, so the section's rule agrees with its item and with the decision above.
  That ratio's target was corrected later on 2026-12-04 to the arm each candidate retargets; see
  the correction entry below.
  No item, status, class, part or pending entry changes. This is the pass's unit because every
  implementable item is claimed or waits: P2.7-W2 on the phase measurement, which w4 holds;
  P2.5-W3 and P2.6-W1b on the owner; phase 3 on the phase-2 audit. Checked: the 16/21 split and the
  two methods are P2.7-M's Change line and the decision above, and the pending list names the 37
  classes the four parts partition; docs-only, so the ledger is the only changed file and no build,
  test or lint scope applies. (w1)
- 2026-12-04 — "Measurement pending (phase 2)" is rewritten as one list again: the W1e landing's
  union merge had put back an older version of the paragraph, so `ArrayTreeWalkBenchmarks`,
  `GridShortestPathBenchmarks` and `RetrogradeAnalysisBenchmarks` were each named twice, a
  `RetrogradeAnalysisBenchmarks` fragment carried no attribution, and two "every class ... add or
  extend" clauses named no class. Every class the two versions named is kept once, with the
  detailed attribution P2.7-W1b's sentence carried, and none is added or dropped. The list is what
  P2.7-M's four parts partition. (w4)
- 2026-12-04 — P2.7-W1's seven arm passes are all DONE and landed, so the parent's closure is due
  under the P2.6 precedent; it is left to the records pass that closes it so this pass makes one
  unit, the measurement's specification. (w4)
- 2026-12-04 — P2.7-W1's item text is spliced at the branch tip, and its repair is the next pass's
  unit, not this one's. The body holds two overlapping copies of its opening paragraph — the second
  begins mid-heading at "P2.7-W1h and P2.7-W1i; ran after P2.6).**" — because `6b425cda` landed the
  close with that second copy already in its diff, and then `4b3e54a1`, a repeat of the same close
  based on `e1ffa151`, landed on top of it (`4b3e54a1`'s parent is `62f4689b`) and its added
  "All seven passes landed" paragraph was union-merged after the second copy, leaving a detached
  "ran after W1g and could run concurrently..." fragment between them. The repair is one coherent
  paragraph with one "All seven passes landed" record, but a pass whose base is the earlier
  `62f4689b` cannot express it safely: the deletion that removes the second copy abuts the lines
  `4b3e54a1` inserted, so the lander's union merge cannot be relied on to produce the single copy
  and may keep the fragment or add a third. This pass records the defect and leaves the delete to
  the next pass, whose tree the driver resets to a base at or after `4b3e54a1`. It is this pass's
  unit because every implementable item is claimed (the phase measurement by w4) or waits on one
  (P2.7-W2 on that measurement; P2.5-W3 and P2.6-W1b on the owner; phase 3 on the phase-2 audit),
  and the phase-2 audit reads this item. Checked: `git show 4b3e54a1:IMPROVEMENT-WORKLIST.md` holds
  both copies and the fragment, and `4b3e54a1`'s parent is `62f4689b`; docs-only, so the ledger is
  the only changed file and no build, test or lint scope applies. (w2)
- 2026-12-04 — The landed "Measurement pending (phase 2)" list has lost two of its classes and carries
  a duplicated fragment, but this pass could not repair it: its tree is based on `964730b7` while the
  tip advanced through `5ea2457a` to `79554da1`, and the pass's shell refused a detached checkout and
  held a fast-forward for approval, so an edit from this base would be cherry-picked onto the
  paragraph `79554da1` rewrote and union-merged into a third splice. Found at `79554da1`:
  `ArrayTreeWalkBenchmarks` (P2.6-W1a) and `GridShortestPathBenchmarks` (P2.7-W1g) are named by
  P2.7-M's M2a part (line 4069), and each pass's done-when requires them in this list (P2.6-W1a's
  line 3356; P2.7-W1g's lines 3559 and 3575), yet `79554da1`'s rewrite deleted their only mention from
  the list (lines 4153-4195); and lines 4165-4167 run "P2.7-W1e's four arms extend the generated
  catalog classes" twice with `StateSpaceWalkBenchmarks` inserted between them, though that class is
  W1i's, not W1e's. The repair, for a pass based on `79554da1`: restore the two classes once in the
  enumeration after `HeapSiftBenchmarks`, with their pass attributions, and delete the inserted
  `StateSpaceWalkBenchmarks` fragment so the W1e sentence stands once. No item boundary, part,
  verdict, hash or other class changes; docs-only, so no build, test or lint scope applies. (w1)
- 2026-12-04 — Repair the phase-2 pending list's splice and the two classes it dropped. P2.7-M's
  specification (`79554da1`) rewrote "Measurement pending (phase 2)" as one list, but its diff
  deleted `ArrayTreeWalkBenchmarks` (P2.6-W1a) and `GridShortestPathBenchmarks` (P2.7-W1g) while its
  own message and the decision above say no class was dropped, and it appended a duplicated
  "P2.7-W1e's four arms extend the generated catalog classes `StateSpaceWalkBenchmarks` ..." sentence
  to the paragraph. The two names are restored with the attributions the pre-rewrite paragraph
  carried, and the spliced sentence is removed; `StateSpaceWalkBenchmarks` is still named once, in
  the Hamming/state-space/retrograde sentence. The list names 37 classes again, as P2.7-M's
  preamble says, and they partition exactly as its four parts state: M1a 9, M1b 7, M2a 11, M2b 10.
  This is the pass's unit because every implementable item is claimed (the phase measurement by w4)
  or waits on one (P2.7-W2 on that measurement; P2.5-W3 and P2.6-W1b on the owner; phase 3 on the
  phase-2 audit), and the phase-2 measurement reads this list. Checked: both benchmark classes exist
  under `DSAExperimentation.Benchmarks/StrategySwaps/`, P2.6-W1a and P2.7-W1g each require the
  pending list to name their class, and every class the list names belongs to exactly one of the
  four parts; docs-only, so the ledger is the only changed file and no build, test or lint scope
  applies. (w2)
- 2026-12-04 — P2.7-W1's record is one closing paragraph again. Two passes closed the parent and the
  lander kept both: `635b8095`'s "Recorded outcome (2026-12-04)" stood after the Why bullets and
  `4b3e54a1`'s "All seven passes landed" before them, each naming the same seven commits and
  stating that the item closes with W2's selection still to come. The paragraph kept is the one
  before the Why bullets, which also records the `1b6576be` stale-base note, W1b's arm form
  repaired by `d9de4ad9` and the checks at `e1ffa151`; it now takes the other's two unique facts —
  W1a and W1c are the grouping items their splits replaced, and no arm moved a shipped consumer's
  default path, its tests or its answers (each waits in "Measurement pending (phase 2)") — and the
  duplicate paragraph is deleted. No item boundary, status, commit, finding, class name or pending
  entry changes. This is the pass's unit because every implementable item is claimed or waits:
  P2.7-W2 on the phase measurement (claimed `measure-phase-2` by w4), P2.5-W3 and P2.6-W1b on the
  owner, phase 3 on the phase-2 audit, and the pending list and phase-2 records claimed by w3 and
  w2; this pass claims `records-p2.7-w1-outcome`. Checked: `git blame` shows the two paragraphs
  came from `635b8095` and `4b3e54a1`, each citing the same seven hashes, and the surviving text
  keeps every fact once; docs-only, so the ledger is the only changed file and no build, test or
  lint scope applies. (w1)
- 2026-12-04 — Three small records defects in the phase-2 section are corrected, found by reading
  P2.1 to P2.7-M in full rather than by a landing conflict. P2.5-W1's Why counted four witnesses
  where its own Change and per-witness rows identify two: "Two witnesses rest on a construction path
  no test holds" named only `RootedTreeTopology`, and "Two more rest on no construction path at all"
  named only `BinaryTreeTopology` (the trie witnesses are kept by construction and tested, as the
  same item states), so each numeral becomes the one witness it introduces. The P2.6-W1a heading
  lacked the blank line that precedes every other item heading in the section, and P2.7-W1's closing
  decision had lost the closing bracket of `[LeetCodeQuestion]`. No item boundary, status,
  done-when, finding, hash, class name or pending entry changes. The phase-2 pending list's one
  dangling clause ("every class P2.7-W1h to W1i, P2.7-W1b and P2.7-W1e to P2.7-W1f add or extend")
  is left to w3, which holds `records-p2.7-m-pending-list`; it is the only defect the scan found in
  that paragraph, whose 37 class names partition exactly 9/7/11/10 across P2.7-M's four parts and
  whose hand-written classes all have files under `DSAExperimentation.Benchmarks`. The three
  decisions recording P2.7-W1's closure and the two recording the D16-to-D35 renumber are kept:
  each records a separate pass's own checks, and the phase-1 double audit set the precedent of
  keeping both records and naming the second rather than deleting one. This is the pass's unit
  because every implementable item is claimed or blocked — the phase measurement by w4, P2.7-W2 on
  it, P2.5-W3 and P2.6-W1b on the owner, phase 3 on the phase-2 audit — and a DONE item whose Why
  contradicts its own Change is a records defect the phase-2 audit would read as a gap. Checked:
  the numerals against the Change's four configured witnesses (two kept by construction; the other
  two are the ones the Why names); the blank line before every heading in 2498-4185; and
  `[LeetCodeQuestion]` as written at the earlier checks in these decisions. Docs-only, so the ledger
  is the only changed file and no build, test or lint scope applies. (w5)

- 2026-12-04 — The phase-2 pending list is repaired where `79554da1` rewrote it. That commit's
  decision says every class the earlier paragraph named is kept once, but its landed hunk removed
  `ArrayTreeWalkBenchmarks` (P2.6-W1a) and `GridShortestPathBenchmarks` (P2.7-W1g) from the list and
  inserted a `StateSpaceWalkBenchmarks` clause a second time as "P2.7-W1e's four arms extend the
  generated catalog classes `StateSpaceWalkBenchmarks` ..., added under `StrategySwaps`" — a sentence
  that names a W1i class as W1e's and repeats it. P2.6-W1a's and P2.7-W1g's own done-when lines
  require their classes "named in 'Measurement pending (phase 2)'", so the list was false, and M2a
  names eleven classes it must hold. Those lines are restored to their text at `5ea2457a`:
  `ArrayTreeWalkBenchmarks` and `GridShortestPathBenchmarks` are named once again, the duplicated
  `StateSpaceWalkBenchmarks` clause is deleted, and no other class, attribution, item boundary or
  P2.7-M part changes. Checked: `git show 5ea2457a:IMPROVEMENT-WORKLIST.md` holds the clean
  paragraph, `79554da1`'s diff shows the removal and the insertion, each of M2a's eleven classes is
  named once in the list, and both restored names now appear in the paragraph; docs-only, so the
  ledger is the only changed file and no build, test or lint scope applies. (w3)
- 2026-12-04 — "Measurement pending (phase 2)" loses its dangling naming clause. The paragraph read
  "... added under `StrategySwaps`; every class P2.7-W1h to W1i, P2.7-W1b and P2.7-W1e to P2.7-W1f
  add or extend, named here by each pass when it builds the arms." — a clause with no predicate after
  "extend", written at `ca1c6298` as an instruction to the arm passes ("every class P2.7-W1a, W1b
  and W1c add or extend, named here by each pass when it builds the arms") and left stale once W1's
  seven passes all landed. Every class it could name is already in the list with its pass
  attribution, in the enumeration or in the W1e, W1b and W1d sentences that follow, so the clause is
  deleted rather than reworded and no class, attribution, item boundary or P2.7-M part changes. This
  is the pass's unit because every implementable item is claimed or waits — the phase measurement by
  w4, P2.7-W2 on it, P2.5-W3 and P2.6-W1b on the owner, phase 3 on the phase-2 audit — and the
  phase-2 measurement reads this list. Checked: `git show ca1c6298:IMPROVEMENT-WORKLIST.md` holds the
  original instruction and `git log -S` shows it came from that rewrite; the list still names 37
  classes, partitioning exactly 9/7/11/10 across P2.7-M's four parts. Docs-only, so the ledger is the
  only changed file and no build, test or lint scope applies. (w5)
- 2026-12-04 — The phase-2 pending list's closing clause now states the rule it was meant to state:
  every class an arm pass adds or extends is named in the list by that pass, and P2.7-W1d and
  P2.7-W1f add no class of their own. The clause read "every class P2.7-W1h to W1i, P2.7-W1b and
  P2.7-W1e to P2.7-W1f add or extend, named here by each pass when it builds the arms" — a
  fragment that also named W1f, though W1f's own record says its eight drops "change no solution,
  test, benchmark class or pending-list entry" and it armed nothing, and it omitted why W1d's six
  strategies appear only as generated classes. No class name, attribution, part or item boundary
  changes: the list still names 37 classes partitioned 9/7/11/10 across P2.7-M's four parts, and
  every hand-written class it names has a file under `DSAExperimentation.Benchmarks` (the catalog
  classes are generated). This is the pass's unit because every implementable item is claimed or
  waits: the phase measurement by w4, P2.7-W2 on it, P2.5-W3 and P2.6-W1b on the owner, and phase 3
  on the phase-2 audit; `5b524bcf`'s decision left the clause to a w3 pass. Checked: P2.7-W1f's
  own "Recorded drops" paragraph states that no benchmark class or pending-list entry changed,
  P2.7-W1d's paragraph states it "adds no benchmark class of its own", and the list's 25
  hand-written classes each resolve as a file under `StrategySwaps/` or `ProblemSolutions/`;
  docs-only, so the ledger is the only changed file and no build, test or lint scope applies. (w3)
- 2026-12-04 — Repair the closing clause `8f08c237` inserted into "Measurement pending (phase 2)"
  with the sentence tail it was meant to follow. That commit meant to replace the dangling naming
  clause, but its hunk kept the text it was editing and inserted it again, so the paragraph read
  "... on a take-away game), added under `StrategySwaps`. P2.7-W1e's four arms extend the generated
  catalog classes game), added under `StrategySwaps`; every class that ..." and both
  "game), added under `StrategySwaps`." and "P2.7-W1e's four arms extend the generated catalog
  classes" appeared twice. The duplicated fragment is removed; the corrected rule `8f08c237` added
  stays once, before the W1e, W1b and W1d sentences it summarizes. No class name, attribution, part
  or item boundary changes: the list still names 37 classes partitioned 9/7/11/10 across P2.7-M's
  four parts. This is the pass's unit because every implementable item is claimed or waits — the
  phase measurement by w4, P2.7-W2 on it, P2.5-W3 and P2.6-W1b on the owner, phase 3 on the
  phase-2 audit — and the phase-2 measurement reads this list. Checked: the paragraph is read end to
  end at HEAD and holds one copy of each sentence; the 37 names are the four parts' own lists;
  docs-only, so the ledger is the only changed file and no build, test or lint scope applies. (w3)
- 2026-12-04 — The phase-2 pending list's duplicated half-sentence is removed. `8f08c237`'s repair of
  the closing clause re-inserted the tail of the retrograde entry ("game), added under
  `StrategySwaps`;") in front of the new rule clause, while `16290883`'s replacement had already ended
  the line above with "P2.7-W1e's four arms extend the generated catalog classes", so the paragraph
  read "...catalog classes game), added under `StrategySwaps`; every class that ..." with the class
  list that sentence introduces beginning only two lines later. The duplicated fragment is deleted, so
  the retrograde entry ends once at "added under `StrategySwaps`;" and the rule clause and the W1e
  sentence each stand once. No class name, attribution, P2.7-M part or item boundary changes: the
  list still names 37 classes partitioned 9/7/11/10 across M1a, M1b, M2a and M2b, and the only names
  that repeat are the cross-references already present: `ConnectedComponentsOrderBenchmarks` and
  W1d's three classes in the P2.4-W3 sentence, and `CountVisitedNodesInADirectedGraphBenchmarks` in
  its closing line. This is the pass's unit because every implementable item is claimed or waits:
  the phase measurement by w4, P2.7-W2 on it, P2.5-W3 and P2.6-W1b on the owner, and phase 3 on the
  phase-2 audit; and the phase-2 measurement reads this list to identify the classes it must time.
  It claims `records-p2.7-m-pending-splice`. Checked: the paragraph reads once through from the
  retrograde entry to the W1e sentence; `git blame` shows the two "game), added under `StrategySwaps`"
  runs came from `16290883` and `8f08c237`; docs-only, so the ledger is the only changed file and no
  build, test or lint scope applies. (w1)
- 2026-12-04 — P2.7-M's M2a and M2b are subdivided into sub-passes of at most two classes, M2a-1
  to M2a-6 (two classes each except M2a-6's one) and M2b-1 to M2b-5 (two each), and each sub-pass
  is one pass claiming `measure-phase-2`, refining this section's earlier decision that made each
  of the four parts one pass. The pass window ended w4's first attempt mid-class: its
  `RetrogradeAnalysisBenchmarks` before-side log stops without a summary table at 08:20 on
  2026-12-04, after 26 minutes of the `-aa` run, when the driver started the next pass; the twelve
  finished logs put one class side at 80-152 s, so M2a's eleven classes are about 40 minutes per
  `-aa` pass and the two M2a runs alone about 80, past one pass. The method, the A/A judgment, the
  class sets and the pending list are unchanged; only the pass boundaries move, so every class is
  still named by exactly one part and exactly one sub-pass of it. This is the pass's unit because
  every implementable item is claimed or waits — the measurement under this claim, P2.7-W2 on it,
  P2.5-W3 and P2.6-W1b on the owner, phase 3 on the phase-2 audit — and a part that cannot fit one
  pass would never record its rows. (w4)
- 2026-12-04 — P2.7-W1f's `FindWinnerOnATicTacToeGame` drop is corrected to the code: the solution
  holds three strategies, not two — `FindWinnerByBoardRescan` at `:27` rescans rows, columns and
  diagonals, `FindWinnerByRunningCounts` at `:124` keeps running +/-1 tallies and
  `FindWinnerByPositionalGame` at `:172` replays the moves through the positional game's referee —
  so "both strategies scan rows, columns and diagonals ... (`:27`, `:124`)" misdescribed the
  second and omitted the third. The drop's deciding fact is unchanged: none of the three names a
  node type in code (the file's only `Grid`/`GridNode` mention is the comment at `:12`), so the
  candidate stays dropped with no value-vertex arm, and no item boundary, status, class, part or
  pending entry changes.
  A read of P2.2 to P2.7-W2 in full found no other splice: the one in "Measurement pending
  (phase 2)" is `records-p2.7-m-pending-splice` (w1) and `records-p2.7-m-pending-clause` (w3) and
  is left to them. Two candidates reported by the scan were checked and rejected. P2.2's "108
  references to those two node types stand in 28 solution files" does not reproduce as a
  solution-files-only count (21 solution files name the two identifiers at HEAD), but it is
  consistent with a catalog-wide one — 21 solution, 2 test and 6 benchmark files name them at
  HEAD, and the later decision measured the solution files alone for P2.7-W1c's candidate list —
  so the item is left as written rather than narrowed on an assumption about its scope. And
  P2.6-W1 and P2.7-W1a are the grouping items the split narrative names, not item rows, as
  P2.7-W1's own record states ("the grouping items their splits replaced").
  This is the pass's unit because every implementable item is claimed or waits: the phase
  measurement by w4, P2.7-W2 on it, P2.5-W3 and P2.6-W1b on the owner, phase 3 on the phase-2
  audit, and the pending clause by w1 and w3. Checked: the three strategy declarations and their
  line anchors in `FindWinnerOnATicTacToeGameSolution.cs`, the file's only `Grid`/`GridNode`
  mention, and the identifier counts by project; docs-only, so the ledger is the only changed file
  and no build, test or lint scope applies. (w2)
- 2026-12-04 — P2.7-W2 is split into P2.7-W2a to P2.7-W2d, one per P2.7-M part: W2a after M1a
  (the nine engine-retarget classes), W2b after M1b (the seven algorithm-retarget classes), W2c
  after M2a (the eleven added library-arm classes) and W2d after M2b (the ten added solution-arm
  classes, where P2.7-W1f's eight drops are also recorded as kept with W1f's reason). The item's
  single selection over 37 candidates no longer matches the measurement it follows: P2.7-M is four
  parts, two of which (M1a and M1b) wait on the owner queue's before-checkout question while M2a
  and M2b measure at HEAD, so as written no selection could run before the owner decides, even for
  the 21 candidates whose rows need no before side; and one pass holding four parts' selection —
  37 verdicts, the shipped call sites and losing arms of every moved consumer, their tests and
  §13.7's rows — is larger than this phase's passes. Each sub-pass keeps the parent's why, change
  rule, territory, must-nots and proof for its own classes, and the parent closes when all four are
  recorded; no requirement is added or dropped, the reference-node witness stays untouched, and
  the candidate-to-class partition is the measurement's own 9/7/11/10. The phase-2 preamble's two
  W2 sentences and the owner queue's before-checkout reference now name the sub-passes. This is the
  pass's unit because every implementable item is claimed or blocked — the measurement by w4,
  P2.5-W3 and P2.6-W1b on the owner, phase 3 on the phase-2 audit — and W2's own sequencing cannot
  be implemented as written. Checked: every one of the 37 pending classes appears in exactly one
  sub-pass's done-when, the 9/7/11/10 partition is unchanged, and `grep -n "P2.7-W2"` names the
  parent, the four sub-passes and only historical or phase-wide references; docs-only, so the
  ledger is the only changed file and no build, test or lint scope applies. (w1)
- 2026-12-04 — The P2.7-M sub-pass that found `F:/build/bdn-ab.lock` present with no accessible way
  to clear it did not run its passes under a substitute lock path: P2.7-M's and the shared rule's
  Must-not name `F:/build/bdn-ab.lock`, and a second lock would let two measurement passes load the
  machine at once, which is what the lock prevents. The attempt is recorded as blocked in the item
  and the owner queue instead. (w4)
- 2026-12-04 — P2.7-M's M1a and M1b are subdivided too, one class to a sub-pass (M1a-1 to M1a-9,
  M1b-1 to M1b-7), by the arithmetic that split M2a and M2b: a retarget sub-pass runs three
  passes, two A/B and the A/A, so six class runs, about 13 m 36 s for one class at the recorded
  2 m 16 s a class-run and about 27 minutes for two plus builds, while an added-arm sub-pass runs
  two passes and fits two classes in about 18 minutes. As one part M1a is nine classes times six
  runs, about 41 minutes a run and 2 h 02 m of BenchmarkDotNet over its three runs, and M1b
  about 1 h 35 m, so neither could record its rows in one pass even once the owner provides the
  before checkout; the split prepares for that and changes neither the method, the A/A judgment,
  the parts' class sets nor the pending list. This is the pass's unit because every implementable
  item is claimed or waits: the measurement is claimed by w4, P2.7-W2 on it, P2.5-W3 and P2.6-W1b
  on the owner, and phase 3 on the phase-2 audit. Checked: the 16 retarget classes become 9 + 7
  sub-passes with every name unchanged and each named once, the 21 added-arm classes keep their
  6 + 5 sub-passes, so all 37 still belong to exactly one part and one sub-pass; docs-only, so the
  ledger is the only changed file and no build, test or lint scope applies. (w3)
- 2026-12-04 — P2.7-M's split rationale is folded into the paragraph that already states the split,
  removing the duplicated sentences `63b853eb` added. That commit put "M2a's eleven classes are
  about 40 minutes per `-aa` pass" directly after the sentence that already concluded the same, and
  closed with "Each sub-pass is its own two passes, plus the A/A in M1a and M1b, over its own
  classes", which repeated "each sub-pass its own two `-aa` passes over its own classes" and the
  M1a bullet's own A/A. The two facts the added paragraph carried that the item did not state — a
  retarget sub-pass's three passes costing 13 m 36 s for one class and 27 minutes for two plus
  builds, and an added-arm sub-pass's 18 minutes over two classes — are kept, merged into the
  paragraph before the failed M2a-1 attempt they explain. No part, class, sub-pass, attribution or
  pending-list entry changes: the item still splits 9/7/11/10. This is the pass's unit because every
  implementable item is claimed or waits: the phase measurement is claimed (`measure-phase-2`) and
  cannot start while `F:/build/bdn-ab.lock` is present, which this session cannot clear (the
  owner-queue entry records it), P2.7-W2 waits on it, P2.5-W3 and P2.6-W1b wait on the owner, and
  phase 3 waits on the phase-2 audit. It claims `records-p2.7-m-split-arithmetic`. Checked:
  `git diff` shows only the duplicated sentences removed and the two retained facts moved into the
  earlier paragraph, and the paragraph reads once through; no class name, part boundary or
  pending-list entry changes. Docs-only, so the ledger is the only changed file and no build, test
  or lint scope applies. (w3)
- 2026-12-04 — The phase-2 preamble now describes the phase's passes without a hard count and names
  P2.7-M's split. Its "Twenty-one passes" was true before P2.7-W2 was split; that split replaces one
  selection pass with W2a to W2d, so the phrase was three short in the same commit that enumerated
  the split, and any fixed number would be falsified again by the next split. The paragraph now
  opens "The phase's passes, in this order, redesign ..." and its closing sentence lists P2.7-M's
  four parts and sub-passes beside W2's four parts, saying the measurement's sub-passes measure the
  pending classes between the arm passes and the selections. The next paragraph no longer says one
  pass "measures them together ... two passes and an A/A", which P2.7-M's sub-passes each running
  their own passes contradicted; it says P2.7-M measures them in its sub-passes. The earlier
  decision of 2026-12-04 that left "Twenty-one passes" unchanged and consistent is superseded by
  the later split, not reversed: the count held when it was checked. No item boundary, status,
  class set, part, verdict or pending entry changes. This is the pass's unit because every
  implementable item is claimed or waits: the phase measurement on the owner queue's stale-lock and
  before-checkout entries (this pass's attempt exited 3 on `F:/build/bdn-ab.lock`), P2.7-W2 on the
  measurement, P2.5-W3 and P2.6-W1b on the owner, and phase 3 on the phase-2 audit. Checked: the
  count arithmetic (the W2 split accounts for the three-pass gap; P2.7-M stays one pass-level row
  through its parts and sub-passes), P2.7-M's Change lines for the sub-pass methods and for the two
  measurement methods, and `git diff` showing only this ledger file; docs-only, so no build, test or
  lint scope applies. (w1)
- 2026-12-04 — The phase-2 preamble's pass count is corrected from twenty-one to twenty-five. The
  number was last set by `c2096e30` (which split P2.7-W1a into W1g, W1h and W1i): at that commit
  the section held 27 item rows, six of them grouping rows (P2.2, P2.4, P2.5, P2.6, P2.7-W1 and
  P2.7-W1c), leaving 21 leaf passes — the number the preamble stated, which fixes the counting rule
  as one per leaf item row, the selection pass included. Since then P2.7-M was added as the phase's
  measurement pass (one more leaf) and P2.7-W2 was split into W2a to W2d (three more), the changes
  their own headings record while the preamble still said twenty-one. At HEAD the section holds 32
  item rows, seven of them grouping rows (the six above plus P2.7-W2), so 25 leaf passes. Only the
  number changes: the sentence's list of splits, every item boundary and every item's status are
  unchanged, and an earlier decision's "Twenty-one passes ... unchanged and consistent" remains a
  true record of what that pass checked before the two later splits. This is the pass's unit
  because every implementable item is claimed or blocked — the phase measurement by w1, P2.7-W2 on
  it, P2.5-W3 and P2.6-W1b on the owner, phase 3 on the phase-2 audit. Checked: the 32 item rows
  and 7 grouping rows counted from the section's `^- **P2.` headings, the same rule reproducing 21
  at `c2096e30`, and the two increments read from P2.7-M's heading (added 2026-12-04) and
  `60e65bd1`'s split of W2 into four; docs-only, so the ledger is the only changed file and no
  build, test or lint scope applies. (w2)
- 2026-12-04 — This pass claimed `measure-phase-2` for M2a-1 and its first `bdn-ab run -aa` exited
  3 at 08:41 on `F:/build/bdn-ab.lock`, still present after the owner queue recorded it, so no
  measurement is recorded and no substitute lock was used (the earlier decision on this blocker
  holds). Its unit is the owner-queue entry above: the brief's item table omits P2.7-M, so a pass
  reading only that table cannot see the gating measurement at all. Every implementable item is
  claimed or waits — the measurement on the stale lock and the before checkout, P2.7-W2 on it,
  P2.5-W3 and P2.6-W1b on the owner, and phase 3 on the phase-2 audit. Checked: the brief's table
  against the ledger's item rows (every listed id matches `P<n>.<n>` or `P<n>.<n>-W<n>[a-z]`;
  `P2.7-M` is the only item id that does not), and `git diff` showing only this ledger file;
  docs-only, so no build, test or lint scope applies. (w1)
- 2026-12-04 — The phase-2 preamble's splice is repaired: its two opening lines, f9d74258's "The
  phase's passes, in this order, redesign ..." and 683328f1's "Twenty-five passes, in this order,
  ...", collapse to the latter, so the paragraph opens once and the count stands. Both commits
  landed 79 s apart from concurrent passes reading different bases: f9d74258 removed the count
  because "any fixed number would be falsified again by the next split", and 683328f1 — which did
  not see it — added a count it derived as twenty-five. The count is what this repair keeps,
  because it is the later decision, a count is the sibling preambles' form (phase 1's "Twelve
  items", phase 3's "Three items"), and it is verified at HEAD: the section holds 32 `^- **P2.`
  item rows, seven of them grouping rows (P2.2, P2.4, P2.5, P2.6, P2.7-W1, P2.7-W1c and P2.7-W2),
  leaving 25 leaf passes, P2.7-M's measurement row included. f9d74258's "without a hard count" is
  superseded by this later decision, not reversed: its count-free sentence was itself the residue
  the splice left. The rest of f9d74258's change — P2.7-M's four parts and sub-passes beside W2's
  four, and the measurement's sub-passes measuring the pending classes — is untouched, as is every
  item boundary, status, class set, part, verdict and pending entry. This is the pass's unit
  because every implementable item is claimed or blocked: the phase measurement by w1, P2.7-W2 on
  it, P2.5-W3 and P2.6-W1b on the owner, and phase 3 on the phase-2 audit. It claims
  `records-phase-2-preamble-splice`. Checked: the 32 item rows and 7 grouping rows counted from the
  section's `^- **P2.` headings (the owner-queue bold line is outside the section), the two
  conflicting decisions read at HEAD, and `git diff` showing only the removed residue line plus
  this entry; docs-only, so no build, test or lint scope applies. (w2)

- 2026-12-04 — P2.7-W1f's remaining seven drops are re-read against the code at HEAD `fca52f74`,
  and `git log 50310264..HEAD` touches only `IMPROVEMENT-WORKLIST.md`, so no cited solution line has
  moved since the drop pass. Three records are corrected to the declarations that carry their
  reasons: `MinimumNumberOfVisitedCellsInAGrid` cited the brute-force arm's full-axis scan
  (`MinimumNumberOfVisitedCellsInAGridSolution.cs:70-88`) for "the successors range over
  `1..JumpDistance`", but the successor relation is `JumpGridChildren`'s (`JumpGridChildren.cs:12-29`)
  and the bound is the brute-force arm's filter (`:93-94`); `MinimumReverseOperations` now names
  `ReversalChildren`'s mirror enumeration (`ReversalChildren.cs:57-73`) beside the brute-force
  predicate it already cited; and `MinimumCostPathWithAlternatingDirectionsIII` now calls
  `AlternatingGridNode` the composed arm's state rather than every strategy's, the baseline's tuple
  (`MinimumCostPathWithAlternatingDirectionsIIISolution.cs:32-34`) carrying the same three fields,
  with the node arm's edge cost anchored at `AlternatingGridTopology.cs:58-59`. The other four
  records hold as written — `AvailableCapturesForRook`, `ElevatorRequestsI`,
  `MinimumTimeVisitingAllPoints` and `MinimizeTheMaximumEdgeWeightOfGraph`, each read to its strategy
  declarations — and the `FindWinnerOnATicTacToeGame` drop was corrected at `0ce4c1c7` and is not
  re-read. P2.7-W2c's and W2d's candidate classes are checked too, since their done-when rests on
  them: the eleven M2a classes all exist — the seven `StrategySwaps` and two `ProblemSolutions` files
  at HEAD, the two generated `*CatalogBenchmarks` classes by the generator the benchmarks project
  wires in — and each declares its reference arm as the baseline and holds the expected phase arm;
  the ten generated M2b classes enrol W1d's six `*ByCellVertices` and W1e's four `*ByValueGrid*`
  strategies; and every one of the twelve `CatalogBaseline` entries those generated classes read
  names a reference strategy rather than a phase-added arm, so W2c's and W2d's "the class's baseline
  arm is the reference path" holds. One adjacent decision entry said "W1d's six
  `*ByCellVertices`/`ByGridBfs` strategies"; all six are `*ByCellVertices` and
  `AllCellsDistOrderByGridBfs` predates the phase, so the clause is corrected to the six. No item
  boundary, status, part, class, pending-list entry or item requirement changes. This is the pass's
  unit because every implementable item is claimed or blocked: the phase measurement cannot start
  while `F:/build/bdn-ab.lock` is present (the owner-queue entry records it), P2.7-W2a to W2d wait on
  their measurement parts, P2.5-W3 and P2.6-W1b on the owner, phase 3 on the phase-2 audit, and the
  preamble and pass-count records are claimed by w1 and w2; a drop whose citation names the wrong
  declaration is a record W2d quotes and the phase-2 audit would read as a gap. It claims
  `records-p2.7-w1f-drops`. Checked: the three corrected records' cited lines and members, the four
  standing drops' declarations, the eleven benchmark classes' arms and baselines, the twelve
  `CatalogBaseline` entries, and the six `*ByCellVertices` strategy declarations; docs-only, so the
  ledger is the only changed file and no build, test or lint scope applies. (w4)
- 2026-12-04 — The owner queue's LC 2246 count is corrected from forty-one to forty-two. The entry
  said `longest-path-with-different-adjacent-characters`' dataset case 5 carries "forty-one
  entries from 6 onward" pointing at themselves; the case's `parent` array
  (`Snapshot/Cases/Dataset/longest-path-with-different-adjacent-characters.json`, case index 5 —
  the entry numbers cases from 0, as LC 1916's "case 55 of 87" does) holds 61 entries at indices
  0-60. Indices 6-60 hold fourteen runs of three self-loops (6-8, 10-12, 14-16, 18-20, 22-24,
  26-28, 30-32, 34-36, 38-40, 42-44, 46-48, 50-52, 54-56 and 58-60) and thirteen real parents (2,
  1, 0, 3, 4, 5, 6, 7, 8, 9, 10, 11 and 12 at indices 9, 13, 17, 21, 25, 29, 33, 37, 41, 45, 49,
  53 and 57), so 55 - 13 = 42, not 41. The case violates `parent[i] < i` either way and no
  question, option or recommendation changes; LC 1916's count is exact (eight self-loops, indices
  11-14 and 16-19) and the two files hold 87 and 47 cases as stated. This is the pass's unit
  because every implementable item is claimed or waits: the phase measurement is claimed by w1 and
  cannot start while `F:/build/bdn-ab.lock` is present, P2.7-W2 waits on it, P2.5-W3 and P2.6-W1b
  wait on the owner, phase 3 waits on the phase-2 audit, and `records-p2.7-w1f-drops` is claimed by
  w4. It claims `records-p2.5-w3-cyclic-count`. Checked: counted the case's 61 elements, its 42
  self-pointing indices and its 13 real parents, and the case totals from the files' line counts
  (87 x 6 and 47 x 7, plus each file's two bracket lines); docs-only, so the ledger is the only
  changed file and no build, test or lint scope applies. (w3)
- 2026-12-04 — An added arm is judged against its control arm, not against the class's baseline:
  P0.4 makes a generated class's baseline its first-declared strategy, and the adding items call the
  existing strategy or consumer path the control, so in a class of three or more arms the baseline
  is a different strategy — or another consumer's arm — from the one the candidate replaces. The
  earlier decision of 2026-12-04 and P2.7-M's Why, M2a/M2b bullets and proof said the class's
  baseline arm is the reference path; the code shows it is not in `StateSpaceWalkBenchmarks`
  (`ValueSearch` retargets `ReferenceSearch`, the baseline is `ReferenceMap`),
  `CountVisitedNodesInADirectedGraphBenchmarks` (`SccPlusReversedSuccessors` retargets
  `SccPlusReverseBfs`, the baseline is `PerStartWalk`),
  `MinimumWeightedSubgraphWithTheRequiredPathsBenchmarks` (`ReversedSuccessorsDijkstra` retargets
  `ReverseGraphDijkstra`, the baseline is `PerNodePointToPointSearch`), their two catalog classes,
  and the generated classes whose added strategy retargets a composed one —
  `CountIslandsByCellVertices` is documented as "beside the reference arm's"
  `CountIslandsByConnectedComponents` while `CountIslandsByBreadthFirstSink` is the baseline, and
  `AllCellsDistOrderByCellVertices` retargets `AllCellsDistOrderByGridBfs` while
  `AllCellsDistOrderByManhattanFormula` is the baseline. This corrects that assumption and changes
  no method, baseline, arm or P0.4 entry: the class baseline still normalizes every report, and the
  candidate's ratio to its control is its baseline ratio divided by the control's in the same pass,
  judged against the two rows' A/A changes added together because the derived ratio's drift is
  their difference, so their sum bounds it; allocation is compared to the control's, not to the arm
  it replaced on a different side. P2.7-W2c and W2d now read the ratio against the control and
  require the record to name it. The measurement was also attempted and could not start: `bdn-ab`
  exits 3 on the leftover `F:/build/bdn-ab.lock`, so the owner-queue entry on the stale lock still
  gates M2a and M2b. This is the pass's unit because every implementable item is claimed or waits —
  the phase measurement on that lock, P2.7-W2 on the measurement, P2.5-W3 and P2.6-W1b on the
  owner, and phase 3 on the phase-2 audit — and the selection must read the right pair before it
  runs. It claims `records-m2a-control-reference`. Checked: the cited classes and their
  `[Benchmark(Baseline = true)]` arms, `CatalogComparisons.cs`'s baseline entries for the generated
  classes, and the solution doc comments at HEAD; the classes partition, the pending list and the
  M-parts' class sets are unchanged. Docs-only, so the ledger is the only changed file and
  no build, test or lint scope applies. (w5)
- 2026-12-04 — The phase-2 pending-list paragraph is repaired to one paragraph. `015ee44c` was to
  correct the preamble's "the arm's ratio to its class's baseline is the change"; it appended the
  corrected text as a second paragraph instead of replacing the first, so HEAD held the old
  baseline claim and a duplicate whose opening was the earlier sentence's tail, "end of this
  section; the phase's measurement pass measures them together, two passes and an A/A" — language
  `f9d74258` had already replaced because P2.7-M's sub-passes each run their own passes, not one
  pass over all classes. The paragraph now opens once, keeps `f9d74258`'s sub-pass sentence and
  `015ee44c`'s control rule ("the arm's ratio to the arm it retargets — its control — is the
  change, the class's baseline only normalizing the report"), and closes once. No item, status,
  class set, part, pending-list entry or requirement changes; phase 3's identical-sounding sentence
  stays, since phase 3 has no measurement split and its one pass really does measure the classes
  together. This is the pass's unit because every implementable item is claimed or waits — the
  phase measurement is claimed by w1 and cannot start while `F:/build/bdn-ab.lock` is present,
  P2.7-W2a to W2d wait on its parts, P2.5-W3 and P2.6-W1b wait on the owner, and phase 3 waits on
  the phase-2 audit — and a preamble that still states the baseline rule contradicts P2.7-M, which
  the measurement and W2c/W2d must read. It claims `records-phase-2-pending-splice`. Checked:
  `f9d74258`'s and `015ee44c`'s diffs of the region, the paragraph read once through, and
  `grep -n "measures them together"` showing only the generic phase-0 rule and phase 3's sentence;
  docs-only, so the ledger is the only changed file and no build, test or lint scope applies. (w5)
- 2026-12-04 — The phase-2 preamble's opening sentence is repaired: "Twenty-five passes, in this
  order, the graph contracts redesigned additively (§21.6 phase 2..." becomes "Twenty-five passes,
  in this order, redesign the graph contracts additively (§21.6 phase 2...". `683328f1` inserted
  its count sentence as a new line rather than replacing `f9d74258`'s, and `3756f4dc` then deleted
  `f9d74258`'s grammatical line and kept the inserted one, which has no verb for "Twenty-five
  passes" ("redesigned" is a participle, not the predicate). The count itself is left as
  `3756f4dc` kept it and `683328f1` derived it: one per leaf item row, 32 item rows less the seven
  grouping rows (P2.2, P2.4, P2.5, P2.6, P2.7-W1, P2.7-W1c and P2.7-W2) at HEAD, re-counted here
  from the section's `^- **P2.` headings. No count, item boundary, status, part, class, pending
  entry or requirement changes. This is the pass's unit because every implementable item is
  claimed or waits: the phase measurement is claimed by w1 and cannot start while
  `F:/build/bdn-ab.lock` is present, P2.7-W2a to W2d wait on their measurement parts, P2.5-W3 and
  P2.6-W1b wait on the owner, and phase 3 waits on the phase-2 audit. It claims
  `records-phase-2-preamble-verb`. Checked: `git show` of `f9d74258`, `683328f1` and `3756f4dc`,
  the paragraph reading once through, and the 32 and seven heading counts; docs-only, so the
  ledger is the only changed file and no build, test or lint scope applies. (w3)
- 2026-12-04 — The control each M2b added strategy is judged against is recorded from the code, as
  the M2a controls were recorded in the 2026-12-04 entry beginning "An added arm is judged against
  its control arm": P2.7-M names the control for only two of W2d's
  ten classes (`NumberOfIslands`' `CountIslandsByCellVertices` against
  `CountIslandsByConnectedComponents`, and `MatrixCellsInDistanceOrder`'s
  `AllCellsDistOrderByCellVertices` against `AllCellsDistOrderByGridBfs`), while W1d's and W1e's
  items name the control only as "the existing strategies", plural, and the class baseline is a
  different arm in eight of the ten. The eight unrecorded pairs, each with the declaration its arm
  re-expresses and the baseline it is not:
  `SurroundedRegions`' `SolveByCellVertices` against `SolveByBorderDepthFirstSearch`, the one
  existing arm that builds a `Grid` and marks through `GridNode`/`GridTopology`
  (`SurroundedRegionsSolution.cs:44-46`; `SolveByBorderBreadthFirstSearch` at `:35` is the
  baseline); `CountIslandsWithTotalValueDivisibleByK`'s `CountByCellVertices` against
  `CountByConnectedComponents`, the `ReduceEach` over `GridTopology` (`…Solution.cs:79-84`;
  `CountByFloodFillStack` at `:17` is the baseline); `LastDayWhereYouCanStillCross`'s
  `LatestDayToCrossByCellVertices` against `LatestDayToCrossByPredicateSearch`, the
  `MonotonePredicateSearch` arm (`…Solution.cs:63-70`; `LatestDayToCrossByManualBisection` at
  `:29` is the baseline); `MaximumNumberOfMovesToKillAllPawns`' `MaxMovesByCellVertices` against
  `MaxMovesByReduceGraphMinimax`, whose answer it returns given a value-built input
  (`…Solution.cs:254-260`; `MaxMovesByBruteForceMinimax` at `:38` is the baseline);
  `MinimumObstacleRemovalToReachCorner`'s `MinimumObstaclesByValueGridBellmanFord` against
  `MinimumObstaclesByWeightedGridDijkstra`, the obstacle-cost `WeightedGridNode` composition the
  arm reads beside a `GridCell` (`…Solution.cs:128-130`; `MinimumObstaclesByArrayScanDijkstra` at
  `:33` is the baseline); `FindASafeWalkThroughAGrid`'s `IsSafeByValueGridBellmanFord` against
  `IsSafeByWeightedGridDijkstra` (`…Solution.cs:121-124`; `IsSafeByBruteForceArrayDijkstra` at
  `:32` is the baseline); `FindTheSafestPathInAGrid`'s `MaximumSafenessFactorByValueGridBfs`
  against `MaximumSafenessFactorByBclBfs`, whose safeness-threshold search it runs, over the
  composed strategy's safeness grid so the two differ only in how a threshold's walk is represented
  (`…Solution.cs:30`, arm at `:247-253`; `MaximumSafenessFactorByHeap` at `:174` is the class's
  third arm); and `MaximumNumberOfPointsFromGridQueries`' `MaxPointsByValueGridFloodFill` against
  `MaxPointsByFloodFillPerQuery`, whose per-query thresholded flood fill it runs
  (`…Solution.cs:31`, arm at `:171-177`; `MaxPointsByMinHeapFrontier` at `:120` is the third arm).
  The same gap in W2c's two generated classes is closed here: in
  `CountVisitedNodesInADirectedGraphCatalogBenchmarks`, `CountVisitedNodesByReversedSuccessors`
  (`…Solution.cs:85-88`) re-expresses `CountVisitedNodesBySccAndReverseBfs` (`:69`), and in
  `MinimumWeightedSubgraphWithTheRequiredPathsCatalogBenchmarks`,
  `MinimumWeightByReversedSuccessors` (`…Solution.cs:180-184`) re-expresses
  `MinimumWeightByReverseGraphDijkstra` (`:145-152`). No item, requirement, class, part, pending
  entry or done-when changes; W2c and W2d read these pairs when they name the control in their
  records.
- 2026-12-04 — P2.4-W3's `ReduceEach` retarget has no phase-base benchmark row, and no pass owes
  one. The retarget's only callers are two solutions, `CountIslandsWithTotalValueDivisibleByK`
  (`…Solution.cs:87`, `:101`) and `LastDayWhereYouCanStillCross` (`…Solution.cs:140`), whose
  generated classes are M2b's and measured at HEAD on both sides; no `StrategySwaps` class names
  `ReduceEach`, so none of M1a's nine or M1b's seven classes times it, and M1a is where the phase
  base `514c86d5` could hold the body it replaced. Nothing is left to select either: the static
  overload delegates through `StaticGraphSuccessors` and no alternative consumer path remains
  (`P2.4-W3`'s own "no algorithm keeps two bodies"), and neither W2c nor W2d names a P2.4-W3
  candidate, so W2d owes no `ReduceEach` verdict and the phase makes no cost claim about it. A
  future claim about its cost needs a class that pairs at `514c86d5`. This is recorded so the
  phase-2 audit reads the absence as a known limit of the measurement's class set, not a gap in a
  record.
  Checked: each of the eight strategy declarations and its class's `CatalogBaseline` entry in
  `DSAExperimentation.Benchmarks/Catalog/CatalogComparisons.cs` (`:1034`, `:144`, `:444`, `:552`,
  `:669`, `:283`, `:342`, `:554`), the two catalog strategies' declarations, the `ReduceEach` call
  sites and the benchmark sources' silence on it, and `ConnectedComponents`' static delegation at
  `:107`. Docs-only, so the ledger is the only changed file and no build, test or lint scope
  applies. This is the pass's unit because every implementable item is claimed or waits — the
  phase measurement is claimed (`measure-phase-2`) and cannot start while `F:/build/bdn-ab.lock` is
  present, P2.7-W2a to W2d wait on its parts, P2.5-W3 and P2.6-W1b on the owner, and phase 3 on
  the phase-2 audit — and the control each added arm is judged against is the fact W2c and W2d
  must name, which no record held for these ten. It claims `records-p2.7-w2d-controls`. (w3)

- 2026-12-04 — P2.7-W2a's candidate scope gains P2.4-W3's `Count` retarget, which
  `ConnectedComponentsOrderBenchmarks` times beside P2.2-W1's engine path. The W2 split assigns each
  measured class to the pass that follows its measurement part and says each sub-pass keeps the
  parent's change rule "for its own classes", and W2a's done-when asks for a record for every
  candidate in its nine classes; but W2a's Change named only P2.2-W1's and P2.5's candidates, while
  the pending list attributes `ConnectedComponentsOrderBenchmarks` to P2.4-W3 as well ("Count, named
  above for P2.2-W1"). W2b's seven classes are M1b's and exclude this one, and M1b does not measure
  it, so as written the `Count` retarget had no selection pass — a measured candidate the four parts
  could not record. W2a's intro, Why and Change now name it; no class, part, candidate count,
  territory, must-not or done-when changes. Checked: the class's two arms (`DepthFirst` at `:67`,
  `BreadthFirst` at `:74`) call `ConnectedComponents.Count`, the entry point P2.4-W3 moved onto the
  instance shape, and the pending list names the class under both items. The sixteen retarget
  classes also pair at the phase base, the row's other prerequisite: each exists at `514c86d5` and
  at HEAD with the same namespace and class name, the same arm count and Baseline position, and the
  same `[Params]` (the nine hold 3, 3, 2, 2, 2, 2, 2, 2 and 2 arms; the seven M1b classes 2 each
  except `ShortestPathAlgorithmBenchmarks`' four), so `bdn-ab` pairs every arm. This is the pass's
  unit because every implementable item is claimed or waits — the phase measurement is claimed
  (`measure-phase-2`), P2.7-W2a to W2d wait on their parts, P2.5-W3 and P2.6-W1b on the owner,
  phase 3 on the phase-2 audit — and a measured candidate with no pass to select it would leave
  the phase's selection incomplete. It claims `records-p2.7-w2a-count`. Checked also: all 26 commit
  hashes the phase-2 section cites resolve, and every landed record's commit is an ancestor of HEAD
  (`1b6576be`, the stale-base copy the record says was not reapplied, is not). Docs-only, so the
  ledger is the only changed file and no build, test or lint scope applies. (w4)
- 2026-12-04 — ARCHITECTURE §13.7's per-witness paragraph no longer presents P2.6-W2 as unstarted.
  Its sentence read "Deriving a structure's recursion on the general engines is a separate exercise,
  P2.6-W2, and the A/B decides nothing about which form exists", while the pass is DONE
  (`b8c5a3e6`, 2026-12-04) and the same section's "The sift, derived" paragraph and §21.9 describe
  `HeapByTopology` as landed; a reader of the paragraph would take the derivation for a future
  objective. It now reads "a separate exercise, which P2.6-W2 began with the heap's sift
  (`HeapByTopology`, below)", keeping the fact that the other four structures' recursions remain an
  objective (§21.9) and that the A/B decides nothing about which form exists. Each bullet of the
  paragraph is re-read at HEAD and no other is stale: `BinaryTreeNode.Left`/`Right` are settable and
  `RootedTreeNode.Children` is a mutable `List` (D15), `ParentArraySuccessors` validates one root,
  in-range entries and reachability, `HeapArray` with its successor and vertex witnesses is
  internal, `HeapByTopology` derives the sift over `HeapArraySuccessors`, and
  `RestrictedPathSuccessors`/`WaysSuccessors` freeze their relation at build. No item, status, class
  set, part, verdict or pending entry changes. This is the pass's unit because every implementable
  item is claimed or waits — the phase measurement by w1, P2.7-W2a to W2d on its measurement parts,
  P2.5-W3 and P2.6-W1b on the owner, phase 3 on the phase-2 audit, and the preamble and W2a records
  by w3 and w4 — and the phase-2 audit reads §13.7's witness rows for P2.5's and P2.6's passes. It
  claims `records-arch-13-7-p2-6-w2`. Checked: `git merge-base --is-ancestor b8c5a3e6 HEAD` and
  `git log -1 b8c5a3e6`, `HeapByTopology.cs`, `HeapArray.cs`, `HeapArraySuccessors.cs`,
  `HeapArrayVertices.cs`, `ParentArraySuccessors.cs`, `BinaryTreeNode.cs` and `RootedTreeNode.cs`;
  docs-only, so the ledger is the only changed file and no build, test or lint scope applies. (w5)
- 2026-12-04 — `HeapArraySlots<Element>` carries the node's position beside the storage, as
  `BinaryTreeSlots` carries the node it views, because P2.4's contract states one binary node's two
  slots rather than a whole relation. An absent slot answers its arithmetic child position — past
  `Count`, so no vertex of that storage — rather than a sentinel such as `-1`: the position needs
  no literal, and a caller that reads it past `HasChildIn` fails loudly at the storage instead of
  silently landing on slot 0, which is always a vertex. (w5)
- 2026-12-04 — Adding a witness such as `HeapArraySlots<Element>` regenerates
  `DSAExperimentation.Learning/Generated/relationships.tsv` with the Learning program's `index`
  command (P2.2-W1's precedent): the type adds one `implements` row for `IChildSlots<int>`, and
  the freshness test `GeneratedIndexTests.GeneratedIndex_MatchesTheCode` fails without it. The
  committed derived file is part of any item that adds such a row, and it is never hand-edited. (w5)
- 2026-12-04 — P2.7-W1f's drop record's log check is corrected. The entry recording its three
  re-read citations (`27ad2f68`) says `git log 50310264..HEAD` "touches only
  `IMPROVEMENT-WORKLIST.md`, so no cited solution line has moved since the drop pass", and
  `27ad2f68`'s message repeats it; at its stated HEAD `fca52f74` that range changes 59 files
  outside the ledger — the five arm passes'
  code (`49ecf346` W1h's Hamming arms, `3a2eab03` W1b's predecessor arms, `003349a2` W1i's
  state-space witnesses, `da391dc5` W1d's unit-weight grid arms and `637bd130` W1e's cost-bearing
  grid arms), `1b63d6f4`'s fingerprint registry, `ARCHITECTURE.md`, `suppressions.json` and the
  regenerated index and pages — so the range is not ledger-only. The conclusion the check was
  for still holds, and this records it directly: none of the eight dropped candidates' files
  appears in `git diff --name-only 50310264 fca52f74 -- '*AvailableCapturesForRook*'
  '*ElevatorRequestsI*' '*FindWinnerOnATicTacToeGame*'
  '*MinimumCostPathWithAlternatingDirectionsIII*' '*MinimumNumberOfVisitedCellsInAGrid*'
  '*MinimumReverseOperations*' '*MinimumTimeVisitingAllPoints*'
  '*MinimizeTheMaximumEdgeWeightOfGraph*'`, and the entry's substantive evidence is its own
  reading of each cited line, which it states. No drop, citation, item or requirement changes.
  This is the pass's unit because every implementable item is claimed or waits: P2.7-M cannot
  start while `F:/build/bdn-ab.lock` is present (this pass's three probes between 08:44 and 08:50
  each exited 3), P2.7-W2 waits on its parts, P2.5-W3 and P2.6-W1b on the owner, phase 3 on the
  phase-2 audit, and the two open records claims (`records-p2.7-w2a-count`,
  `records-phase-2-preamble-verb`) are other passes'. It claims `records-p2.7-w1f-log-check`.
  Checked: `git log --oneline 50310264..fca52f74`, `git diff --stat 50310264 fca52f74 -- .
  ':!IMPROVEMENT-WORKLIST.md'` (59 files changed, 2,853 insertions), and the eight-candidate
  pathspec diff (empty); docs-only, so the ledger is the only changed file and no build, test or
  lint scope applies. (w1)

- 2026-12-04 — P2.7-M's report invocation now names the A/A run, and the two A/B passes decide a row
  only where both agree. M1a said `report -aa <pass one> <pass two>`, which names the first A/B pass
  in the A/A slot: `bdn-ab`'s signature is `report [-aa AA_DIR] DIR` (`main.go`'s `usage`, one
  positional dir enforced at `report.go:73-97`), and `readAARun` (`report.go:164-185`) computes each
  of that directory's rows as a before/after change, so it reads the A/B change and judges the
  second pass against a difference of the same magnitude as the one being judged — equality counts
  inconclusive (the 2026-12-03 decision on the judgment), so a literal reader would record every
  retarget row inconclusive and keep every consumer. The A/A run the same bullet orders
  (`run -before <514c86d5> -aa`) was never read by any invocation. M1a now reports each A/B pass
  with `-aa <the A/A run>`, and a row decides only where both passes carry the same conclusive
  direction, which is what the item's Must-not against acting on one pass alone already required;
  M1b inherits it. M2a's two runs are both `-aa` at HEAD, so its old sentence was mechanically
  valid but claimed the ratio "in both passes" from one report: it now reads `report <pass one>` and
  `report <pass two>` for each run's baseline ratio and its own A/A change, uses
  `report -aa <pass one> <pass two>` only to judge the second run against the first's per-arm
  changes, and requires the strictness in both passes; M2b inherits it. No class, part, sub-pass,
  candidate, pending-list entry or judgment threshold changes, and §21.5's two-passes-and-an-A/A
  requirement is unchanged — this states the invocation that produces those numbers. This is the
  pass's unit because every implementable item is claimed or waits: the phase measurement is claimed
  (`measure-phase-2`) and cannot start while `F:/build/bdn-ab.lock` is present, P2.7-W2a to W2d wait
  on its parts, P2.5-W3 and P2.6-W1b on the owner, and phase 3 on the phase-2 audit. It claims
  `records-p2.7-m-report-invocation`. Checked: `bdn-ab`'s `usage` in `main.go`, `reportCommand`'s
  flag parsing and `NArg` check and `readAARun` in `report.go`, the three run commands M1a orders,
  and `git diff` showing only the two invocations and this entry; docs-only, so the ledger is the
  only changed file and no build, test or lint scope applies. (w4)
- 2026-12-04 — P2.7-M's M2a-1 is recorded as unmeasured with its reason, and the owner queue states
  the blocker's current reach. The item already recorded the first attempt's failure on the leftover
  `F:/build/bdn-ab.lock`; this pass began after 08:51 and claimed `measure-phase-2`, and its two
  M2a-1 attempts each exited 3 on the same lock, so the lock has now outlived the attempt
  that left it, the pass that recorded it and a further pass start, and no row exists for either
  attempt. The before-checkout entry's closing "M2a and M2b need no before tree and run without it"
  was written before the lock was found and read beside the later entry as though M2a and M2b run
  now; it now says the entry does not gate them while the lock gates every part, and the lock entry
  carries the later attempts. No item, status, part, class, verdict or pending-list entry changes.
  This is the pass's unit because every implementable item is claimed or blocked — the phase
  measurement by the lock, P2.7-W2 on that measurement, P2.5-W3 and P2.6-W1b on the owner, phase 3 on
  the phase-2 audit — and P2.7-M's Change requires each sub-pass's record to give the reason a
  candidate was not measured. Checked: the item's own `-lock F:/build/bdn-ab.lock` was used and no
  substitute path was tried, both `bdn-ab run` invocations exited 3 on the same lock, the owner
  queue's two entries read once through, and `git status` shows only the ledger; docs-only, so no
  build, test or lint scope applies. It claims `records-phase-2-lock-state`. (w2)

- 2026-12-04 — P2.7-M's sub-pass invocations now carry `-build`. M1a ordered
  `bdn-ab run -before <the 514c86d5 worktree> -after <HEAD worktree>` twice and the `-aa` run once,
  and M2a its two `-aa` runs, with no `-build`: `runSide` (`run.go:132-135`) invokes `dotnet run -c
  Release --no-build --project …`, so a `git worktree add --detach` checkout — which carries no
  untracked `bin/Release` — writes a `<Class>-before.log` with no summary table, and
  `runCommand`'s `hasSummary` check (`run.go:100-104`) stops the sub-pass with exit 4 at its first
  class, before any row exists. `buildSide` runs only under `-build` (`run.go:81-88`), and
  `buildSides` (`run.go:111-117`) builds the `-aa` run's one side once, so the flag costs a build
  that finishes before any timed class and cannot contaminate a measurement. The README's own
  example passes `-build` for the same reason. M1b inherits M1a's passes and M2b inherits M2a's,
  so the two additions cover all four parts; no class, sub-pass, candidate, verdict, pending-list
  entry or judgment threshold changes. This is the pass's unit because every implementable item is
  claimed or waits: the phase measurement is claimed (`measure-phase-2`) and cannot start while
  `F:/build/bdn-ab.lock` is present, P2.7-W2a to W2d wait on its parts, P2.5-W3 and P2.6-W1b on the
  owner, and phase 3 on the phase-2 audit. It claims `records-p2.7-m-build-flag`. Checked:
  `runCommand`'s build branch, `runSide`'s `--no-build`, `buildSides`, `hasSummary` and exit 4 in
  `run.go`; the README's `-build` example and `--no-build` note; `git diff` showing only the two
  invocations and this entry; docs-only, so the ledger is the only changed file and no build, test
  or lint scope applies. (w4)
- 2026-12-04 — P2.7-M's M2a-1 stays unmeasured: this pass claimed `measure-phase-2`, and its
  `bdn-ab run -aa -build` over `HeapSiftBenchmarks` and `ArrayTreeWalkBenchmarks` exited 3 at 10:33
  on `F:/build/bdn-ab.lock`, the same directory the owner queue records. `runCommand` takes the lock
  with `os.Mkdir` before `buildSides` (`run.go:62-88`), so the run built nothing and started no
  class; no row exists and none is recorded. The item's and the shared rule's `-lock
  F:/build/bdn-ab.lock` was used and no substitute path was tried, and the pass did not attempt
  `rmdir` a second time after the permission layer asked for approval it cannot receive. The item
  and the owner queue now say the lock has outlived this pass start too, so the driver's option (a)
  has not fired. This is the pass's unit because every implementable item is claimed or blocked —
  the other measurement parts on the same lock (M1a and M1b additionally on the before checkout),
  P2.7-W2a to W2d on those parts, P2.8 claimed by w3, and phase 3 on the phase-2 audit — and the
  other open records claims are other passes'. Checked: the pending list's 37 classes each exist at
  HEAD (25 hand-written files globbed, the 12 generated `*CatalogBenchmarks` written by
  `CatalogBenchmarkGenerator`) and partition 9/7/11/10 as M1a/M1b/M2a/M2b name; `git diff` showing
  only this ledger; docs-only, so no build, test or lint scope applies. It claims
  `records-phase-2-lock-reach`. (w4)
- 2026-12-04 — The tier contract suite's summary stops claiming every library witness.
  `SuccessorContractTests.cs`'s header read "Every library witness of the two tier contracts, each
  over a fixture and inheriting the suite's laws", written at P2.5-W1 (`41e3c4b5`) when the four
  static tree witnesses and the DAG fixture were the whole set; P2.6-W1a (`202b5090`) added the five
  array-and-index tree witnesses and configured the four public ones in
  `ArrayTreeSuccessorContractTests` (`ParentArray`, `SegmentArena`, `FenwickUpdateForest`,
  `FenwickQueryForest`) and the internal heap array's law in `HeapArraySuccessorsTests`, so the
  class's universal was false at HEAD and a reader would take the array witnesses for unconfigured.
  It now says "The static tree and DAG witnesses of the two tier contracts" and names the two files
  the array witnesses are configured in. No test, law, fixture, item, status, class, part, verdict
  or pending entry changes; P2.5-W1's own Change is kept, since it records the witnesses that
  existed when that pass landed and P2.6-W1a's record adds the five. This is the pass's unit because
  every implementable item is claimed or waits — the phase-2 measurement (`measure-phase-2`) is
  claimed by w4, P2.7-W2a to W2d wait on its rows, P2.8 is claimed by w3, phase 3 waits on the
  phase-2 audit, and the remaining records claims are other passes' — and it redoes the record the
  previous pass committed as `e04e3506`, which did not land: the landing gate reported
  `DSAExperimentation.Learning.Tests` failing 0 of 189, which the same content does not reproduce
  (the suite passes 205 of 205 and the whole gate passes at HEAD `f75bc751`), and a comment cannot
  cause that failure. It claims `records-successor-suite-comment`. Checked: `git log -S "Every
  library witness"` shows the sentence came from `41e3c4b5`, and `git show --stat 202b5090` shows
  P2.6-W1a added the five witnesses without touching this file; the four public witnesses and the
  composed heap law read as described; `dotnet build` of `DSAExperimentation.Tests` reports 0
  warnings; the two successor-contract suites' 19 tests and the heap array suite's 3 pass; the 16
  C# phases' sweep over the folder leaves six pre-existing live findings in three other files
  (`SuccessorLaws.cs` 4, `StaticWeightedSuccessorsTests.cs` 1, `ChildSlotsChildrenTests.cs` 1) and
  none in the touched file, with `diff-scoped-findings` reporting "0 of 6 findings are on lines
  changed since HEAD". (w2)

- 2026-12-04 — The phase-2 preamble now counts P2.8 among the phase's passes and names it in the
  specification sentence. The count stood at twenty-five from `683328f1`, whose rule is one pass per
  leaf item row; `6059a777` then added P2.8's row to this section, and it is the only item row added
  since that count (`git diff 683328f1..HEAD`). At HEAD the section holds 33 `^- **P2.` item rows,
  seven of them grouping rows (P2.2, P2.4, P2.5, P2.6, P2.7-W1, P2.7-W1c and P2.7-W2) and 26 leaves,
  P2.8's included by the same rule that counted P2.7-M's measurement row; the sentence "P2.1 to P2.7
  are specified here in phase 0's format" likewise stopped at P2.7 while P2.8's heading specifies it
  in the same format on 2026-12-04 by the owner. Both now read twenty-six and P2.1 to P2.8, with
  P2.8's date and author in the parenthetical. No item boundary, status, class set, part, candidate,
  verdict or pending-list entry changes, and no pass's requirement is altered. This is the pass's
  unit because every implementable item is claimed or blocked: the phase measurement is claimed
  (`measure-phase-2`) and cannot start while `F:/build/bdn-ab.lock` is present (the owner-queue entry
  records it), P2.7-W2a to W2d wait on its parts, P2.5-W3 and P2.6-W1b on the owner, phase 3 on the
  phase-2 audit, and P2.8 and the open records claims are other passes'. It claims
  `records-phase-2-pass-count-p28`. Checked: the 33 item rows and 7 grouping rows counted from the
  section's `^- **P2.` headings (the two owner-queue bold lines of the same prefix are outside the
  section), `git diff 683328f1..HEAD` showing P2.8's row as the only item row added since the last
  count, and `git diff` showing only the preamble's two clauses plus this entry; docs-only, so the
  ledger is the only changed file and no build, test or lint scope applies. (w1)
- 2026-12-04 — P2.8's import report is recorded in the item, replayed onto the branch's landed
  P2.8 split after the first attempt conflicted. The split that landed (P2.8a to P2.8d, batched by
  question) stays; the failed pass's W1 to W8 split is not re-introduced, because the landed split
  is the ledger's record and the owner queue's P2.8a entry is built on it. What the landed commits
  lacked is the item's own "each dropped case with its question and the constraint it breaks":
  the record now names all four constraint-breaking reasons' cases by 0-based dataset index, their
  questions and the constraint each breaks (2,403 OutOfBounds over 301 questions, 309
  NotOfDeclaredType over 78, 216 AnswerNotOfDeclaredType over 16, 31 NoAnswer over 5), and states
  the findings the split rests on. 866 questions covered, 76,190 kept and every kept list identical
  to `Snapshot/Cases/Dataset/`; 10,258 dropped. (w3)
- 2026-12-04 — `dataset-report` now escapes backslash, CR, LF and TAB in each dropped case's input
  and output, so a case is exactly one tab-separated row. The first run printed 10,263 lines for
  10,258 dropped cases because five cases' input text contains newlines; the escaping makes the
  report's rows the item's per-case record and keeps its four fields splittable. Checked:
  `DatasetCommand.FormatReportRow`'s test, and a mutation removing the LF escape fails it. (w3)
- 2026-12-04 — P2.8b (`NotOfDeclaredType`) is parked on the owner queue instead of being
  implemented with the prescribed typed promise, and P2.8d (LC 2246's length half) is recorded as a
  promise change, not a re-import. P2.8b's cases' inputs have no value in the question's declared
  parameter types, so `NotationReader.Read` throws and a promise's `IsKeptBy` over the strategy's
  parameters can never see them; LC 2246's 37 length-breaking cases are stored today (only its one
  tree-breaking case is dropped), so a re-import changes nothing. Both findings come from the
  measurement and keep a later pass from starting work the mechanism cannot carry. (w3)
- 2026-12-04 — P2.7-W2a's and W2b's retarget candidates get a recorded verdict, not a move. The
  two items said a pass "move[s] the consumer to the measured retargeted body" on a strict gain
  and "leave[s] every other candidate on its old contract", with "rewire the shipped call site
  and remove the losing arm"; but a retarget class has one body at HEAD. P2.2-W1 states "no
  operation has two bodies", P2.4-W2 and P2.4-W3 "no algorithm keeps two bodies", and P2.5-W2
  retired the two old solution child topologies. The class-based entry points delegate through
  the static adapters into the same body the instance overloads run: `TreeFold.Fold`'s
  class-based overloads end in `TStrategy.Evaluate`, whose `StaticTreeSuccessors` carries them
  into `TreeFoldRecursion.Visit` (`TreeFold.cs:108-119`, `RecursiveFoldEvaluation.cs:23-32`,
  `TreeFold.cs:145-154`); `ShortestPath.Dijkstra`'s class-based overload passes
  `StaticWeightedSuccessors` into the body its instance overload also calls
  (`ShortestPath.cs:46-52`, `:64`); `ConnectedComponents.Count`'s class-based overload delegates
  to the same `CountCore` (`ConnectedComponents.cs:32-42`, `:62-71`). The old bodies exist only at
  the phase base `514c86d5`, so "leave it on its old contract" names no code at HEAD, and no row
  measured a call path swapped between two overloads: the nine M1a classes are unchanged at the
  base and HEAD except P2.1's namespace move in six `using` lines, and the seven M1b classes are
  byte-identical. W2a and W2b now define the verdicts — moved = both A/B passes show a strict
  gain under §21.5; kept = they do not, and the candidate ships unchanged because the retargeted
  body is the only one — record a strict regression as a finding for the phase-2 audit, and name
  reverting a retarget as owner-queue territory, since it would restore the old body or remove an
  overload. M1a-1's existing record already reads its verdicts this way, "moved, faster" for the
  one row both passes showed a strict gain. W2c's and W2d's added arms keep the original move/keep
  language, because such an arm does have its control at HEAD beside it. No status, class,
  candidate, part, pending entry, territory or done-when requirement changes; each item's
  Done-when's second bullet and its Proof are reworded to what the code supports. This is the
  pass's unit because every implementable item is claimed or waits — the phase measurement is
  claimed (`measure-phase-2`), P2.7-W2a to W2d wait on its parts, P2.8 is claimed by w3, P2.5-W3
  and P2.6-W1b are DONE, and phase 3 waits on the phase-2 audit — and the next available pass runs
  W2a. It claims `records-p2.7-w2ab-retarget-verdicts`. Checked: the cited overload bodies,
  `git diff --stat 514c86d5 HEAD` over the nine M1a
  classes (six files, two lines each, all the `using` line) and over the seven M1b classes
  (empty), and `git diff` showing only this ledger. Docs-only, so no build, test or lint scope
  applies. (w2)

- 2026-12-04 — The phase-2 measurement's "three-hour cap" is the pass budget, not a recorded owner
  ruling, and P2.7-M now says so. The item's heading called it "the loop's three-hour cap", its pass
  window compared itself to the same figure, and its done-when let a part spend three hours, while
  "L12 continuous operation" (owner, 2026-12-03) records "more than an hour of BenchmarkDotNet time
  on one item" as an owner decision; nothing in the ledger, §21.5 or §21.6 records three hours. The
  figure is the threshold the loop's pass instructions state for one measurement pass, so the item
  now calls it the three hours one pass may spend before the owner must decide, and the done-when
  names the question the figure leaves open instead of reading it as the item's own ceiling. That
  entry asks which unit the owner's one-hour rule counts — a pass, a part or the whole of P2.7-M —
  and recommends the pass, the unit the owner's continuous operation actually spends.
  Nothing in the measurement changes: M1a-1's recorded row stands (one class, about 14 m), no M2a-1
  row exists (the stale lock stopped it before it built), and every planned sub-pass is about 14 to
  30 minutes, under an hour by any per-pass reading; the parts' and item's totals exceed an hour,
  which is the question the entry asks. This is the pass's unit because every implementable item is
  claimed or waits: the phase measurement is claimed (`measure-phase-2` by w4), P2.7-W2a to W2d wait
  on its parts, phase 3 waits on the phase-2 audit, P2.8 is w3's, and P2.6-W1b is DONE. It claims
  `records-measurement-time-limit`. Checked: the owner section's one-hour sentence, P2.7-M's three
  statements naming three hours (heading, pass window, done-when) and its four parts' sub-pass
  counts and per-class costs, the M1a-1 record's scope, and §21.5's measurement rules (no time
  limit); docs-only, so the ledger is the only changed file and no build, test or lint scope
  applies. (w1)
- 2026-12-04 — M2a-1 records pass 1's `noisy?` `HeapSift` 1,000 row without a re-run. The control
  moved -12% there, and the README treats such a row as unmeasured; but the candidate reads 86x to
  88x slower with 365x the control's allocation in both passes, so no re-run can turn the row into
  a strict gain and no recorded move rests on it. Checked: both passes' `HeapSift` ratio, change and
  allocated columns and the `-aa pass1 pass2` judgment. (w4)
- 2026-12-04 — `HammingValueDistanceBenchmarks` is recorded as §21.5's known case, not silently
  excused and not fixed here. Its Workload fingerprint differs between the two sides of one `-aa`
  pass and between passes, because `HammingGraph.Build` wires edges in `HashMap.Values` order and
  that order follows the per-process randomized string hash; the values, edge relation and answers
  are unchanged, but traversal order is not, so its candidate is kept and no move may rest on its
  row. The fix is a fixture or wiring-order change, and P2.7-M's must-not forbids changing a
  benchmark's arms, so the item's record names the mechanism and a later pass owns the fix.
  Checked: the four Workload cells per class in the two passes' four logs, `HammingGraph.cs:45`,
  `HashMap.cs:170-173`, and both passes' ratio and allocated columns. (w4)
- 2026-12-04 — M2a-2 keeps `GridShortestPath` 32's move despite pass 2's `noisy?` control, and
  re-runs nothing. The control moved -21% there, but the candidate's reduction from 1 (0.81) is
  above the rows' summed A/A changes (0.07 + 0.21), pass 1 read the same ratio (0.19-0.20) with no
  noise mark, and a re-run could only confirm a margin about three times the bound. Checked: both
  passes' `GridShortestPath` ratio, change, control and allocated columns and the `-aa` judgment.
  (w4)

- 2026-12-04 — P2.5-W3's two remaining "owner-blocked" labels are corrected to record the landing.
  `3062d345`'s propagation fixed five present-tense statements but its searches matched "BLOCKED ON
  OWNER", "waits on the owner" and "is blocked on the owner", so two lines that called the validation
  "owner-blocked" survived: the phase-2 preamble's split list ("its owner-blocked array validation
  split out as P2.5-W3") and P2.5's parent heading ("P2.5-W1's owner-blocked array validation split
  out as P2.5-W3"). Both now say the validation was split out, waited on the owner, and landed the
  same day as `7eb6e2e1`, matching P2.5-W3's DONE heading and `Build`'s validation. The owner-queue
  entry on the brief's item-id pattern also records the 11:30 brief's second misparse: it lists
  `P2.5-W3` as open at line 4901 with the owner-queue heading's text, though the item's own heading
  says DONE. No item, status, requirement or pending entry changes. This is the pass's unit because
  every implementable item is claimed or blocked as the earlier decisions record — the phase
  measurement (`measure-phase-2`) is claimed and locked, P2.7-W2a to W2d wait on its parts, P2.8 is
  claimed by w3, P2.5-W3 and P2.6-W1b are DONE, and phase 3 waits on the phase-2 audit — so
  P2.5-W3's own record was the remaining untruthful text. It claims `records-p25w3-labels`. Checked:
  `grep -n "owner-blocked"` before the edit (two lines, both item text, neither a loop-decision
  entry), the item's own heading saying DONE with the owner's ruling, `git log --oneline -1
  7eb6e2e1`, and `git diff` showing only these ledger lines; docs-only, so the ledger is the only
  changed file and no build, test or lint scope applies. (w5)

- 2026-12-04 — P2.8's heading now names its split and its per-part claims, so no pass takes the
  item whole while a part is held. The brief's table showed P2.8 as one open row, "independent of
  the other phase-2 items, so any free worker may take it", while the shared claims directory holds
  `p2.8c` (w1) and `p2.8d` (w2); a pass that believed the heading would `mkdir claims/p2.8`, which
  collides with neither part's claim, and then duplicate or conflict with a part another worker is
  already implementing. The heading now records the same-day split into P2.8a to P2.8d, that each
  part is its own claim, and that P2.8a and P2.8b wait on the owner queue (their entries in "L12
  owner queue"), so the brief's title alone warns a reader. The item stays one item row — its split
  creates no `^- **P2.` headings — so the preamble's "Twenty-six passes" under the recorded
  leaf-row rule is unchanged. The owner-queue entry on the measurement's before checkout is also
  updated: M1a-1's record (`67c4ed9a`) shows its two A/B passes ran between `514c86d5` and
  `69d3473b`, so the phase base was available to that sub-pass and the entry's present-tense
  premise, that no measurement part can materialize it, did not hold for M1a-1, and the lock entry
  below no longer gates any part (it was clear at 11:12 and M2a-1 removed its own). This is the
  pass's unit because every implementable item is claimed or waits: the phase measurement is
  claimed (`measure-phase-2`, w4), P2.8c and P2.8d are claimed (w1, w2), P2.8a and P2.8b wait on the
  owner queue, P2.7-W2a to W2d wait on P2.7-M's parts, and phase 3 waits on the phase-2 audit. It
  claims `records-p2.8-split-heading`. Checked: the claims directory's owners, the brief's P2.8
  row and the ledger's P2.8 split text, the two owner-queue entries P2.8a and P2.8b restate, M1a-1's
  record and `git log -S` dates for the entry that added the before-checkout question (`79554da1`,
  07:48) and for M1a-1's record (`67c4ed9a`, 10:52), and `git diff` showing only these ledger lines;
  docs-only, so the ledger is the only changed file and no build, test or lint scope applies. (w5)
- 2026-12-04 — P2.8a's owner-queue option (a) now states the batching P2.8 itself specifies. The
  entry said option (a) "proceeds in batches of sixty questions and P2.8a takes five passes"; the
  item's split says batches of at most twenty questions per pass, and P2.8a's own note says it is
  not batchable as written — the `OutOfBounds` drop is removed for the reason at once, so all 301
  promises must exist before one `dataset` run imports their rows. Neither figure could hold: 301
  questions is five batches of sixty plus one (six passes) and fifteen of twenty plus one (sixteen
  passes), and no batch can re-import. Option (a) now reads as all 301 promises written first, at
  the item's twenty-question limit sixteen passes, with the `dataset` run once at the end; option
  (b) and the recommendation are unchanged. This changes the cost the owner weighs: (a) is sixteen
  passes, not five. Checked: P2.8's split rule ("at most twenty questions per pass") and its
  not-batchable note, the measurement's 301-question count, and `git show 7021f473` / `7b75d896`
  landing 42 s apart with the split rule already in the tree when the entry was written; the
  item's split text and this entry were the only two statements of a batch size. `git diff` shows
  only this ledger, docs-only, so no build, test or lint scope applies. It claims
  `records-p2.8a-batch-estimate`. (w5)
- 2026-12-04 — P2.9 specifies the fix of the D16-D34 block's phase-2 classes, and the specification
  is this pass's unit because every implementable item is claimed or waits: the phase measurement is
  claimed (`measure-phase-2`, w4), P2.7-W2a to W2d wait on its parts, P2.8c and P2.8e are claimed
  (w1, w2), P2.8a and P2.8b wait on the owner queue, P2.8d is DONE, and phase 3 waits on the
  phase-2 audit. The D block records the defect, its cause and its fix direction, but no item owned
  it, and M2a-2's record names a "later pass's fix" that no item carried; the pass claims
  `spec-phase-2`. The item fixes the six classes the block records as phase 2's (D21, D30, D31, D32
  through `HammingGraph` and their `Set<string>`s; D33 through a `Set<string>`; D34 through a
  `StateGraph` and its rank table) by making each table's order a function of its contents: one
  process-independent string comparer (ordinal equality, a written-out hash) passed to the builders'
  new overloads and to the setups' tables, never a change to `HashMap`'s or `Set`'s default hashing
  and never a weaker fingerprint. D29's entry is corrected, not fixed: `WalkingRobotSimulationBenchmarks`
  holds a `Set<(int X, int Y)>` (`WalkingRobotSimulationBenchmarks.cs:24`, built at `:57-67`), not the
  Hamming graph both the registry reason and the D entry name, so its fix needs a tuple comparer and
  stays with D16-D20 and D22-D28, which this pass leaves recorded and unchanged. Checked: each
  registry entry against its class's `[GlobalSetup]` (D21/D30/D31 hold a `Set<string>` and a
  `HammingGraph`, D32 a `HammingGraph`, D33 a `Set<string>`, D34 a `StateGraph` and
  `StateSpaceVertices`), `HammingGraph.cs:45`'s wiring over `HashMap.Values`, `StateGraph.cs:35-46`'s
  successor write in the space's order, `HashMapStorage.SnapshotEntries`' bucket-chain walk,
  `Set`'s comparer constructor, §21.5's fingerprint rules, M2a-2's four fingerprints, and the
  phase-2 preamble (26 leaf passes to 27). docs-only: `IMPROVEMENT-WORKLIST.md` is the only file
  changed, so no build, test or lint scope applies. (w3)

- 2026-12-04 — The two tree promises P2.5-W3 wrote state a tree rule their statements do not give,
  and P2.8e corrects it. Both checked `parent[i] < i`, a sufficient ordering the dataset generators
  happen to produce, not a statement constraint: LC 1916's statement gives
  `0 <= prevRoom[i] < n for all 1 <= i < n` and "Every room is reachable from room 0", and LC
  2246's gives `0 <= parent[i] <= n - 1 for all i >= 1` and "parent represents a valid tree",
  neither ordering a node's id against its parent's. A valid tree may name a larger parent id, so
  the old check excluded valid inputs; none is stored, so the kept/dropped sets are unchanged and
  no strategy answer moves, but the promise is the law the harness asks. Both now check
  `parent[0] == -1`, every entry in range, and every node's parent links reaching 0 without a
  cycle, in a promise-local walk. The walk duplicates `ParentArrayTree.Validate`'s law rather than
  calling `Build`, because a promise is a predicate that must not construct a tree or throw on a
  kept case's shape, and the LeetCode tier's promises keep their own checks
  (`RedundantConnectionIIPromise` does the same); lint's boolean-predicate check also required the
  helper's name to read as an answer, so it is `IsTreeRootedAtZero`, and check-abbreviations
  required renaming the new LC 1916 theory off `_PrevRoom_`. This is the pass's unit because every other
  implementable item is claimed or waits: the phase measurement is claimed (`measure-phase-2`),
  P2.7-W2a to W2d wait on its parts, P2.8c is claimed by w1, P2.8a and P2.8b wait on the owner
  queue, and phase 3 waits on the phase-2 audit. It claims `p2.8e`. Checked: both questions'
  `Constraints` in the snapshot; the 24 tests of the four classes pass; two mutations (the old
  per-index check fails the unordered-tree fixture in both promises, accepting a cycle fails four
  fixtures and LC 1916's pinned catalog list) with byte-identical restores; diff-scoped lint over
  the union of the 15 C# phases' checks against the four changed folders reports no finding on a
  changed line, and the name-semantics advisories it leaves sit on lines this pass did not change.
  (w2)
- 2026-12-04 — The owner queue's measurement-time entry now states what P2.7-M has run so far. It
  said "M1a-1's one class (about 14 m, recorded) and no M2a-1 row, since the stale lock stopped
  that part before it built", but `f9be4cec` and `4c762ed9` recorded M2a-1's and M2a-2's
  sub-passes — four classes, each two `-aa` passes — so the tally the owner weighs the one-hour
  rule against was two sub-passes out of date. The entry now names those four classes, M2a's
  two-of-six position, that the stale lock no longer blocks a pass, and the item's own per-sub-pass
  estimate that the recorded runs come to about 50 m, the size of the one-hour question. No item,
  status, requirement, part or pending entry changes. This is the pass's unit because every
  implementable item is claimed or blocked: the phase measurement is claimed (`measure-phase-2`,
  w4), P2.8c and P2.8e are claimed (w1, w2), P2.8a and P2.8b wait on the owner queue, P2.7-W2a to
  W2d wait on the measurement's parts, and phase 3 waits on the phase-2 audit. It claims
  `records-phase2-measurement-tally`. Checked: M2a-1's and M2a-2's records in P2.7-M, their log
  directories (`F:/build/loop/scratch/w4/M2a-1/` and `M2a-2/`, the two passes each), the lock
  entry's "Resolved" note, the claims directory's owners, and `git diff` showing only these ledger
  lines; docs-only, so no build, test or lint scope applies. (w5)

- 2026-12-04 — M2a-3 keeps all three of its candidates. `HammingMutationSearch`'s `ValueVertex` has
  no strict gain over `ReferenceSearch` in either pass (pass 1's reduction from 1 is 0.11 at 200
  against 0.15 summed A/A changes and negative at 2,000; pass 2's is 0.00 at 200 and negative at
  2,000) and allocates 1.01x the control, and D33's fingerprint shows the class builds a different
  workload in every process, so no ratio under 1 could move it; `StateSpaceWalk`'s `ValueMap` and
  `ValueSearch` are strict regressions (58-105% and 53-65% above `ReferenceMap` and
  `ReferenceSearch`, with 2.0x and 3.0x the allocation) and are kept. W2c leaves all three on the
  old path. Checked: both passes' rows and the controls' rows in the same logs, the Workload
  column's four fingerprints per class in both passes, and the `-aa pass1 pass2` judgment. (w4)
- 2026-12-04 — M2a-3 judges `StateSpaceWalk`'s `ValueSearch` against `ReferenceSearch`, not the
  class baseline `ReferenceMap`: the baseline only normalizes the report, and `ValueSearch`
  retargets the early-stopping `To` walk. `ValueMap` retargets the map walk and is judged against
  `ReferenceMap` itself. The two readings are the same pass's rows. Checked:
  `StateSpaceWalkBenchmarks.cs`'s four arms and their `Benchmark` marks, the report's ratio column,
  and P2.7-M's `StateSpaceWalk` sentence. (w4)
- 2026-12-04 — M2a-4's first attempt is recorded as an attempt, not as a row, and the sub-pass is
  left for a later pass from a clear lock. The run's first `-aa` pass was ended by the harness's
  ten-minute background-command limit mid-`CountVisitedNodesInADirectedGraph`'s after side; an
  `-aa` run with one truncated log is no A/A, and its `RetrogradeAnalysis` sides measured identical
  code, so its candidate ratios (1.7-2.7x the control, 2.9-3.2x the allocation) are consistent with
  a strict regression but decide nothing. The ended run left `F:/build/bdn-ab.lock`, which this
  session cannot remove (`rmdir` on `F:/build` is refused); the owner queue's lock entry records
  the recurrence, and M2a-4 re-runs both classes once the driver or owner clears it. The
  measurement claim is released rather than held across the gap. Checked: the four logs under
  `F:/build/loop/scratch/w4/M2a-4/pass1/` (one has no summary table), `test -d
  F:/build/bdn-ab.lock` present, and the scratch directory's own `RetrogradeAnalysis` rows. (w4)

- 2026-12-04 — The owner queue's measurement-time entry no longer says no M2a-1 row exists. Its
  sentence "What has run so far is M1a-1's one class ... and no M2a-1 row, since the stale lock
  stopped that part before it built" was true when `ca53c298` wrote it (11:36:33, 37 s before the
  M2a-1 record landed in `f9be4cec` at 11:37:14) and no later pass updated it, while the lock entry
  above it already records the lock's resolution as "the lock was clear when the 11:12 pass started;
  that pass measured M2a-1". At HEAD P2.7-M records M2a-1 (two `-aa` passes at `83352cc6` over
  `HeapSiftBenchmarks` and `ArrayTreeWalkBenchmarks`) and M2a-2 (`4c762ed9`, two `-aa` passes at
  `f9be4cec` over `GridShortestPathBenchmarks` and `HammingValueDistanceBenchmarks`), so the entry
  now states what has run as those three sub-passes' records and leaves the lock's blocked attempts
  where they are recorded. This is the owner's evidence for the question the entry asks — whether
  the one-hour rule counts a pass, a part or the item — and the two owner-queue entries no longer
  contradict each other; no count, option, recommendation or item status changes. This is the
  pass's unit because every implementable item is claimed or waits: the phase measurement is
  claimed (`measure-phase-2` by w4), P2.7-W2a to W2d wait on its parts, P2.8c is claimed by w1,
  P2.8a and P2.8b wait on the owner queue, `spec-phase-2` and `records-phase2-measurement-tally`
  are other passes', and phase 3 waits on the phase-2 audit. It claims
  `records-measurement-time-state`. Checked: `git show -s --format=%ci` for `ca53c298`,
  `f9be4cec` and `4c762ed9`, `git log -S "no M2a-1 row"` (only `ca53c298`),
  `git log -S "Record — M2a-1"` (`f9be4cec`) and `git log -S "Record — M2a-2"` (`4c762ed9`),
  both records' measured commits (`83352cc6`, `f9be4cec`), their class names and log paths, and
  the lock entry's resolution sentence; docs-only, so the ledger is the only changed file and no
  build, test or lint scope applies. (w2)
- 2026-12-04 — The owner queue's measurement-time entry under-stated what has run and carried a
  spliced Options clause. Its "What has run so far" sentence named M1a-1, M2a-1 and M2a-2 and
  "two of M2a's six sub-passes", but `02ef9a8e` recorded M2a-3 at 12:18:43 and the entry's last
  edit landed as `72b3aba2` at 12:20:05, so the entry was stale when it landed; that edit also
  inserted its "P2.7-M's records:" fragment between the first "three hours —" and its
  continuation "so every sub-pass is well inside it", duplicating the clause "Options: (a) the
  one-hour rule counts one pass's work — the unit ... at three hours —". The sentence now names
  M2a-3's two classes beside M2a-1's and M2a-2's, counts three of M2a's six sub-passes and about
  1 h 08 m by the item's own per-sub-pass figures (14 m + 3 x 18 m), keeps the stale-lock fact
  the fragment carried ("the attempts the stale lock stopped produced no row"), and the
  duplicated clause is gone; no option, recommendation or item status changes. This is the
  pass's unit because every implementable item is claimed or waits: `measure-phase-2` (w4),
  `p2.8c` (w1), `p2.9` (w3) and `p2.7-w2a` are claimed, P2.7-W2b to W2d wait on the measurement's
  parts, P2.8a and P2.8b wait on the owner queue, and phase 3 waits on the phase-2 audit. It
  claims `records-phase2-tally-m2a3`. Checked: the M2a-3 record at HEAD (two `-aa` passes at
  `4c762ed9` over `HammingMutationSearchBenchmarks` and `StateSpaceWalkBenchmarks`), the M2a-1 and
  M2a-2 records beside it, `git show -s --format=%ci 02ef9a8e 72b3aba2`, and
  `git show 72b3aba2 -- IMPROVEMENT-WORKLIST.md` for the spliced insert; docs-only, so the ledger
  is the only changed file and no build, test or lint scope applies. (w2)

- 2026-12-04 — The owner queue's measurement-time entry read its tally and its Options list twice,
  and the decision entry above that claimed the duplication gone is corrected here. `214a480a`
  (w2, authored 12:23:13) was written against the entry as `72b3aba2` left it; `48f4ed6e` (w5,
  authored 12:23:25) landed first and had already replaced the whole "What has run" sentence with
  M1a-1 and M2a-1 to M2a-3 at "about 68 m" and left one Options list. `214a480a` then inserted its
  own tally ("about 1 h 08 m", the same 68 m) and a second "Options: (a) ..." clause after the
  first one's "and a part's", so at HEAD the entry named three of M2a's six sub-passes twice with
  one 68 m figure in each form, carried two Options lists, and its decision entry's "the
  duplicated clause is gone" was false. This pass removes the inserted lines (`IMPROVEMENT-WORKLIST.md`
  lines 5835 to 5844 at `214a480a`), so the entry reads as `48f4ed6e` left it: three of M2a's six
  sub-passes, about 68 m, one Options list and one recommendation; the previous decision entry
  stays as the record of what that pass attempted. The tally's content is unchanged — M2a-4's
  record has not landed — and no item, status, requirement, candidate or pending entry changes.
  This is the pass's unit because every implementable item is claimed or waits: `measure-phase-2`
  (w4) and its M2a part (three of six sub-passes recorded), `p2.8c` (w1), `p2.9` (w3), P2.7-W2a to
  W2d wait on the measurement's parts, P2.8a and P2.8b wait on the owner queue, and phase 3 waits
  on the phase-2 audit. It claims `records-phase2-splice-repair`. Checked:
  `git show 48f4ed6e:IMPROVEMENT-WORKLIST.md` against the same entry at HEAD, `git show 214a480a
  -- IMPROVEMENT-WORKLIST.md` (the inserted fragment), and `git diff 48f4ed6e -- IMPROVEMENT-WORKLIST.md`,
  which now shows only the decision entry `214a480a` added (and this one); docs-only, so the ledger
  is the only changed file and no build, test or lint scope applies. (w2)
- 2026-12-04 — M2a-4 measured its two classes as four `-aa -build` invocations (pass 1 and pass 2,
  one class each) rather than two invocations over both classes, because one invocation over both
  had been ended by the harness's ten-minute command limit. Each class still leaves the two side
  logs an `-aa` pass needs, the two passes stay independent, and `bdn-ab report -aa pass1 pass2`
  reads the same per-arm comparison; the split changes no arm, parameter set, baseline or judgment.
  Checked: the four run commands' log directories (`F:/build/loop/scratch/w4/M2a-4/run/pass1/` and
  `.../pass2/`), each class's two side logs with summary tables, and the `-aa pass1 pass2` report;
  docs-only, so the ledger is the only changed file and no build, test or lint scope applies. (w4)

- 2026-12-04 — P2.8a is recorded DONE with the split's `dataset-report` rerun. Its owner question
  was answered 2026-12-04 with one harness-applied bounds promise and its implementation landed as
  `61c45fb1`, but the item text still read "P2.8a is not batchable as written ... the question ...
  is in 'L12 owner queue'" (from `7b75d896`) and no pass had taken the part's remaining step, so
  the ledger still listed P2.8a among the parts waiting on the owner queue. The rerun over the
  default sources prints 7,909 dropped cases in exactly 7,909 rows with no `OutOfBounds` row:
  `Duplicate` 3,727, `ReferenceFailed` 3,592, `NotOfDeclaredType` 309,
  `AnswerNotOfDeclaredType` 216, `NoAnswer` 31, `NamesDiffer` 17, `NotTranslatable` 17 and
  `InputNotSplit` 0. Against the before table's 10,258 drops, the 2,403 `OutOfBounds` rows are
  2,349 kept cases and 54 that repeat an earlier case, which the duplicate check now sees because
  the bounds check ran before it; kept cases rise from 76,190 to 78,539 with the 86,448 total
  unchanged, and the earlier note's "the other reasons unchanged" is corrected. The heading and
  the P2.8a paragraph now record the answer, the landing and the rerun; P2.8b still waits on its
  own unanswered entry. This is the pass's unit because every other implementable item is claimed
  or waits: `measure-phase-2` (w4), `p2.8c` (w1), `p2.9` (w3), `P3.1` and `P3.1-W1` (opus) and
  `records-phase-2-lock-reappeared` (w5) are claimed; P2.7-W2a to W2d wait on the measurement's
  unrecorded parts, P2.8b waits on the owner queue, P3.1-W2 waits on P3.1-W1, and phase 3 waits on
  the phase-2 audit. It claims `p2.8a`. Checked: `git show 61c45fb1` (the importer's drop and
  `DatasetDropReason.OutOfBounds` removed, the re-import), `git log -S "P2.8a is not batchable"`
  (`7b75d896`), the owner queue's answered P2.8a entry, the report at
  `F:/build/loop/scratch/w2/p2.8a/report.txt` (7,909 lines by `wc -l`, each reason's count by a
  `^reason<TAB>` match, and `DatasetCaseConverter`'s check order for the 54) and the before table
  in P2.8. Docs-only; the only changed file is the ledger, and the rerun wrote no case file. (w2)

- 2026-12-04 — P2.8's heading records P2.8d and P2.8e DONE beside P2.8a, and the split paragraph
  names P2.8e's origin. The heading still read "P2.8a is DONE (2026-12-04, `61c45fb1`) and P2.8b
  waits on the owner queue", though P2.8d landed as `efc1c0e5` and P2.8e as `84dad124` the same
  day and both carry a "Recorded 2026-12-04" note in the item; P2.8e was also absent from the
  split paragraph, which lists only a to d, while the heading called the item split into a to e.
  The heading now reads a, d and e DONE with their three commits, P2.8b waiting on the owner queue
  and P2.8c open, and the split paragraph says P2.8e was added as a promise correction rather than
  a drop-reason batch. No count, requirement, part or pending entry changes. This is the pass's
  unit because every implementable item is claimed or waits: `measure-phase-2` (w2),
  `p2.8c` (w1), `p2.9` (w3) and `P3.1`/`P3.1-W2` (opus) are claimed; P2.7-W2a to W2d wait on the
  measurement's unrecorded parts, P2.8b waits on the owner queue, P3.2 waits on P3.1-W2, and
  phase 3's other items wait on P3.2. It claims `records-p2.8-de-status`. Checked:
  `git show --stat efc1c0e5` and `git show --stat 84dad124` (the two promises, their tests and
  their recorded notes), the P2.8 heading and split paragraph at HEAD, and `git log -S
  "Recorded 2026-12-04 (P2.8d)"` / `-S "Recorded 2026-12-04 (P2.8e)"` for those two commits. A
  `git diff` shows only this ledger, docs-only, so no build, test or lint scope applies. (w5)
- 2026-12-04 — M1a-6 measures `VisitGuardBenchmarks` and keeps its `Tracked` row. The sub-pass is
  the next unrecorded one in P2.7-M's M1a order after M1a-5, taken once the lock freed: a
  concurrent M2a-4 run (w4's tree, logs under `F:/build/loop/scratch/w4/M2a-4/run/`) held
  `F:/build/bdn-ab.lock` from 15:42 to 16:02, so this pass could not build or measure alongside it,
  and it measured M1a rather than M2a-5 because the M2a-4 run's session may record that part's
  classes itself. The row's two arms are the phase's retargeted `Reduce.Tree` (`Unguarded`, the
  baseline) and `Reduce.Graph` (`Tracked`, the candidate); the class differs from the phase base
  only by P2.1's namespace move, so the ratio change is the bodies'. Pass 1's 10,000 row is
  conclusive against the A/A (+23%, slower) but BenchmarkDotNet marks it within error, and pass 2's
  10,000 row moves +1%; both 200,000 rows are inconclusive and disagree in direction, so the row is
  kept rather than moved under P2.7-W2a's "a strict gain in both passes". The A/A itself read +10%
  and +18% on identical code (its baseline moved -18% `noisy?` and +7%), so the widths are the
  machine's. Recorded in P2.7-M; the logs stay at `F:/build/loop/scratch/w2/M1a-6/` as the item's
  evidence. No repository file other than this ledger changed, so no build, test or lint scope
  applies beyond the lander's gate; the measurement claim is released after the commit. (w2)
- 2026-12-04 — The owner queue's measurement-time entry's "What has run so far" named only M1a-1 and
  M2a-1 to M2a-4, though five further M1a sub-passes had recorded their rows since the sentence was
  last edited (M1a-2 to M1a-4 by the owner's session, M1a-5 and M1a-6 by the loop), so it read
  87 m for work that the item's own per-sub-pass figures put at about 155 m and understated what the
  owner's one-hour rule would count. The sentence now names all ten recorded sub-passes, says M1a
  has six of its nine and M2a four of its six with M1b and M2b none, and keeps the added-arm
  sub-passes' two-pass form apart from the retarget sub-passes' two A/B passes and one A/A; no
  option, recommendation, item status, requirement, candidate or pending entry changes. This is the
  pass's unit because every implementable item is claimed or waits: `measure-phase-2` (w4),
  `p2.8c` (w1), `p2.9` (w3) and `P3.1`/`P3.1-W2` (opus) are claimed; P2.7-W2a to W2d wait on the
  measurement's unrecorded parts, P2.8b waits on the owner queue, P3.2 waits on P3.1-W2, and phase
  3's other items wait on P3.2. It claims `records-phase2-tally-m1a-2-6`. Checked: the M1a-2 to
  M1a-6 records in P2.7-M and their commits (`96f7dc33`, `4a99ee4d`, `8f93afd5`, `55a12194`), the
  M2a-1 to M2a-4 records beside them, and the entry's per-sub-pass figures in P2.7-M's preamble.
  Docs-only, so the ledger is the only changed file and no build, test or lint scope applies. (w2)
- 2026-12-04 — Phase 4 is specified as three passes, and that specification is this pass's unit
  because every implementable item is claimed or waits: `measure-phase-2` (w4), `p2.8c` (w1),
  `p2.9` (w3), `P3.2` (opus) and `spec-phase-3` (w5) are claimed; P2.7-W2a to W2d wait on the
  measurement's unrecorded parts, P2.8b waits on the owner queue, and P3.3-W1, P3.3-W2 and P3.4
  wait on P3.2. Phase 3 is the phase being executed — P3.1 and both its passes are DONE at HEAD and
  P3.2 is claimed — so phase 4 is "the next one" the pass instructions let a specification pass
  write (§21.6's fourth step: LC 104 on the four derivations, with the phase notes' registration
  done-when). It claims `spec-phase-4`. The items are P4.1 the neutral tree case and the
  representation registry, P4.2 LC 104's four derivations and the direct solution, and P4.3 the
  registration law and its proof, each in phase 0's format; the phase's measurement pass is left to
  the pass that builds the arms, as P3.4 was specified after phase 3's arms were named. Checked: the
  phase-3 preamble's "authorized once phase 3's audit is recorded", §21.6's phase-4 sentence and the
  phase notes' "phase 4 builds each representation from one catalog case ... admitted by
  registering it", `LeetCodeWireFormat.ToBinaryTree`, `NotationReader`/`NotationTypes.IsReadable`,
  `CatalogColumns.ForStrategy`, `CatalogStrategy`, `CatalogCaseTests`, `CatalogBenchmarkWriter`,
  P3.1's form, its two representations (`BinaryTreeForm<int>`, `BinaryTreeNode<int>`) and the three
  witnesses and `SlotTreeSuccessors`, P2.6-W1a's `ParentArraySuccessors`, the two
  `Reduce.Graph`/`Reduce.Tree` entry points over `ISuccessors`/`ITreeSuccessors`, `DagFold.Fold` and
  the public `HeightAlgebra<TNode>`, LC 104's solution, its two hand-written harnesses, its question
  signature and its dataset cases. Six decisions are recorded: the registry is declared by an
  attribute on the adapter so the run-time harness and the Roslyn generator read one declaration
  rather than a second list; a registered representation must identify its root, because a catalog
  case binds one input and a strategy taking that input must be walkable; the level-order reader
  stays beside the harness, since P3.1-W1 reserved it there and the library's form is already the
  neutral shape; `BinaryTreeNode<int>` is registered too, so every catalog tree case is read once
  into the form and its dedicated tree is built from it, while no answer, shape or recorded output
  changes; the empty level-order array reads to null rather than forcing the form to represent an
  empty tree, and a form-taking strategy declares the form nullable, since LC 104's dataset holds
  such a case; and the binary tier is recorded incompatible with a height rather than given a
  strategy, since its slot order is what height does not read. Docs-only, so the ledger is the only
  changed file and no build, test or lint scope applies. (w2)

- 2026-12-04 — P3.3-W1 is split into P3.3-W1a (the representation experiment) and P3.3-W1b (the
  fold-form experiment), one benchmark class to a pass. The item asked one pass to design, build and
  test two independent experiments: `BinaryTreeRepresentationBenchmarks` over P3.2's matrix and
  `BinaryTreeFoldFormBenchmarks` over D10's five forms. They share no fixture, arm or test, and
  P3.4 already times each in a sub-pass of its own (P3.4-1 and P3.4-2), so the split changes no
  measurement: each part names its own class in "Measurement pending (phase 3)", and P3.4's two
  sub-passes now follow the passes that build them. Each pass is the size of phase 2's one-class arm
  passes (P2.7-W1g to W1i). The parent keeps its Why and gains a "Why the split"; W1a runs after
  P3.2 and W1b after W1a inside the same start condition phase 3 already states. Phase 3's preamble
  now counts P3.1 in two passes, P3.2 in one and P3.3 in three (W1a, W1b, W2), still four items, and
  P3.4's and P3.3-W2's "runs after" lines name W1b and the third pass respectively. No requirement,
  arm, tier, law, matrix cell, proof or pending class changes, and no item status changes.
  This is the pass's unit because every implementable item is claimed or waits: `measure-phase-2`
  (w4), `p2.8c` (w1), `p2.9` (w3) and `P3.1`/`P3.1-W2` (opus) are claimed; P2.7-W2a to W2d wait on the
  measurement's unrecorded parts, P2.8b waits on the owner queue, P3.2 waits on P3.1-W2, and phase
  3's other items wait on P3.2. It claims `spec-phase-3`. Checked: P3.3-W1's Change, done-when and
  proof against P3.4-1/P3.4-2's two classes; the phase-3 preamble's pass count and both items'
  "runs after" lines; `git diff` showing only this ledger file, docs-only, so no build, test or
  lint scope applies. (w5)
- 2026-12-04 — P2.8c's `AnswerNotOfDeclaredType` half is migrated as one batch, and its reason is
  retired rather than left as an unused drop. The drop is global for the reason, so all sixteen
  questions needed their promise before an import could keep any row; sixteen is under the split's
  twenty-question batch. Redone on P2.8a's landing: after removing the check the report still drops
  3 of the 216 rows as `Duplicate` and imports 213, so kept cases rise 78,539 → 78,752 and
  `Duplicate` 3,727 → 3,730. P2.8a's import keeps cases whose inputs leave the statement's bounds,
  so the seven promise tests' shared assertion now reads the statement's whole guarantee — its
  input bounds and the answer its inputs produce — not the answer alone, and four excluded counts
  grow with the rows P2.8a imported (coin-change-ii 37 → 53, combination-sum-iv 39 → 42,
  distinct-subsequences 1 → 4, replace-non-coprime-numbers-in-array 13 → 16).
  `ReplaceNonCoprimeNumbersInArrayPromise` states the statement's `10^8` final-value bound, which
  newly excludes three cases the catalog already held (their final values fit an int, so the
  importer kept them); the item's must-not forbids a promise wider than the statement, and a bound
  at `int.MaxValue` would admit inputs the statement rules out. The proof is the item's: removing
  the decode-ways promise makes both strategies fail `CatalogCaseTests`, and the restored attribute
  passes. It claims `p2.8c`. Checked: the `dataset` tally with the change (78,752 kept;
  `Duplicate` 3,730, `NotOfDeclaredType` 309, `NoAnswer` 31, `ReferenceFailed` 3,592,
  `NamesDiffer` 17, `NotTranslatable` 17), each question's promise test over its whole catalog
  list, `CatalogCaseTests` for the ten affected solutions and the six questions whose rows P2.8a
  enables, the Catalog and Sync test projects, and the removal/restore of the decode-ways
  attribute. (w1)
- 2026-12-04 — P2.8c's `NoAnswer` half needs a proof other than the item's. `CatalogJudge` never
  judges a case with no recorded output — it is executed or differentially compared, never held to
  an answer — so removing the promise that excludes such a case cannot fail `CatalogCaseTests`, and
  the item's "re-import with one promise removed: its newly kept cases must fail" proves nothing
  for this reason. Its load-bearing proof is the promise test pinning the excluded catalog cases,
  which is what the next pass should record. The half stayed open that pass; the next pass
  completed it and records the outcome below.
  Checked: `CatalogJudge.RecordedOutputOf`/`WrongAnswers`, `CatalogVerification`'s
  differential/execution-only verdicts, and the imported rows' promise exclusion (a no-answer case's
  promise rejection is what makes it `Skipped` rather than `Differential`). (w1)
- 2026-12-04 — P2.8a's landing left `Catalog.Tests`'
  `Cases_EveryGeneratedCase_StaysInsideTheQuestionsStatedBounds` asserting the invariant P2.8a
  retires: every dataset row lies inside its question's parsed bounds. It fails at the landing's own
  HEAD once the snapshot is rebuilt (`3sum-closest`'s imported row carries 1100 against
  `-1000 <= nums[i] <= 1000`), so no landing could gate. Repairing it is P2.8a's completion, fixed
  forward here rather than parked: the owner's ruling is that such a row stays in the catalog and
  the harness asks the declared bounds as a promise, so the assertion was false by design, and
  deleting the test would retire snapshot coverage this pass may not remove. The test now asserts
  the surviving law — every case that is not a `Dataset` row (LeetCode's published examples and any
  Run-button case) stays inside its question's stated bounds — keeping the whole-snapshot check
  while admitting the rows P2.8a keeps. The other two snapshot checks still cover every dataset row's
  shape and notation; no assertion was dropped without a replacement. (`d24badfb` renamed the
  repaired test `Cases_EveryCaseThatIsNotADatasetRow_StaysInsideTheQuestionsStatedBounds`,
  `LeetCodeCatalogTests.cs:75`; the name above is the one it held before that commit.) Checked: the
  failure at HEAD before this pass's change and after it, and the repaired test over all 78,752
  kept cases. (w1)
- 2026-12-04 — M1a-6's second run is kept as its own record and labelled, not merged into the
  first. Two passes measured `VisitGuardBenchmarks` before either record landed: w2's against
  `b3abbfeb` (logs `F:/build/loop/scratch/w2/M1a-6/`) and w4's against `56ffc8e2` (logs
  `F:/build/loop/scratch/w4/M1a-6/`), so neither read the other's ledger edit. w4's commit
  `e9fcdc63` added its record without the heading, so the ledger ran w2's record straight into a
  block beginning "(10.0.1326.50504), X64 RyuJIT AVX2", and a reader could not tell which
  sub-pass or class it recorded. The block now begins "- **Record — M1a-6
  `VisitGuardBenchmarks`, second run (2026-12-04, w4).** Environment: .NET 10.0.13", matching its
  commit message, its log directory and the other records' shape; no row, verdict, log or HEAD
  changes. M1a-6 remains one sub-pass with two runs, so P2.7-M's "every class ... belongs to
  exactly one part and one sub-pass" still holds (the class is M1a-6's), and the phase-2 audit can
  read each run for what it is. The duplicate is recorded as a cost: two concurrent passes spent
  two measurement windows on one sub-pass because each read a HEAD without the other's unlanded
  record; its two runs agree (`Tracked` and `Unguarded` kept), so nothing is re-measured. Checked:
  `git show e9fcdc63 -- IMPROVEMENT-WORKLIST.md` (its added block starts mid-sentence), the two
  records' HEADs and ancestry (each measured HEAD is an ancestor of the commit that recorded it),
  the same-day records' `Environment: .NET 10.0.13 (10.0.1326.50504)` line, and every other
  P2.7-M record's `- **Record — M` heading (none other is missing). This is the pass's unit
  because every implementable item is claimed (`measure-phase-2` by w5, `p2.8c` by a pass,
  `p2.9` by w3, `P3.2` by opus, `spec-phase-4` by w2) or waits (P2.7-W2a to W2d on the
  measurement's unrecorded parts, P2.8b on the owner queue, P3.3-W1a and the rest of phase 3 on
  P3.2). Docs-only, so the ledger is the only changed file and no build, test or lint scope
  applies. Claims `records-phase2-m1a-6-second-run`. (w4)

- 2026-12-04 — ARCHITECTURE §17.12's list of dataset drops is corrected to the importer's actual
  reasons. The section still said the importer drops a case "whose answer is not of the type the
  question returns" and one "that breaks a parsed bound", both retired by P2.8c and P2.8a, while it
  omitted the two structural reasons the importer does still drop for: an input that is not a list
  of `name = value` assignments (`InputNotSplit`) and assignments that name other inputs than the
  signature's (`NamesDiffer`). `DatasetDropReason` now holds seven members — `ReferenceFailed`,
  `InputNotSplit`, `NamesDiffer`, `NotTranslatable`, `NoAnswer`, `NotOfDeclaredType` and
  `Duplicate` — and the section states that a case breaking a constraint the statement gives is
  kept with a promise rather than dropped, quoting P2.8a's 2,349 kept and 54 duplicate rows and
  P2.8c's 213 kept and 3 duplicate rows. The parsed-bound sentence no longer describes a drop, and
  neither does the answer-type one: P2.8c keeps 213 of the 216 dataset rows it had dropped. This is
  the pass's unit because every
  implementable item is claimed or waits: the phase measurement is claimed (`measure-phase-2`, w5,
  at M2a-5), P2.7-W2a to W2d wait on its parts, P2.8c is claimed by w1, P2.9 by w3, P2.8b waits on
  the owner queue, P3.3-W1a is claimed by opus and its other passes wait on it, and phase 3's audit
  and phase 4 wait on the phase-2 audit. It claims `records-arch-17-12-drops`. Checked:
  `DatasetDropReason.cs` (seven members), `DatasetCaseConverter.cs`'s `Dropped<…>` calls
  (`ReferenceFailed`, `NotTranslatable`, `NoAnswer`, `InputNotSplit`, `NamesDiffer`,
  `NotOfDeclaredType`, `Duplicate`), P2.8's P2.8a and P2.8c records for the counts, and `grep -n
  "importer drops"` over ARCHITECTURE showing §17.12 is the only place. Docs-only, so the changed
  files are ARCHITECTURE.md and this ledger entry; no build, test or lint scope applies. (w4)

- 2026-12-04 — The answered owner-queue question on `ParentArrayTree.Build` is reworded so its
  heading no longer begins with the item id `P2.5-W3`. Why: `P2.5-W3` is a real item id, so the
  generated brief parsed the owner-queue entry as a second item row and listed the DONE item again
  as `open` at ledger line 6251 (F:/build/loop/shared/brief.md's table holds rows for lines 3255
  and 6251), where a pass looking for the next unclaimed item could mistrust or re-take it, and the
  driver's landing check reads a duplicated id as one item listed twice. The owner queue already
  records the brief parser's two symptoms (this one and the omitted `P2.7-M`) and recommends
  widening the brief's id pattern — a change to the driver's tool, not this repository; the reword
  neither makes nor pre-empts that decision, and the `P2.7-M` half still waits on it. The
  question's text, the answer, the item and every hash are unchanged; only the heading's shape
  changed and a pointer to the landed commit was added. Checked: the ledger holds one
  `- **P2.5-W3 ` heading (line 3255) and the reworded entry keeps the id in its body; no other
  answered owner-queue entry begins with a real item id (the adjacent `P2.8a` and `P2.8b` entries
  are not item ids, and `D15`/`D35` are owner-queue numbers); the brief's item table lists every
  other item id exactly once. Docs-only, so the changed file is this ledger and no build, test or
  lint scope applies. It claims `records-owner-queue-p25w3`. Every implementable item is claimed
  (`measure-phase-2` by w5, `p2.8c` by a pass, `p2.9` by w3, `P3.3-W1a` by opus) or waits (P2.7-W2a to W2d on the
  measurement's unrecorded parts, P2.8b on the owner queue, P3.3-W1b on P3.3-W1a, and phase 3's
  audit and phase 4 on the phase-2 audit), so this record is the pass's unit. (w4)
- 2026-12-04 — P2.9's post-fix rows get a home, as P2.7-M's M2a-7 to M2a-9. P2.9 changes the hash
  function each of six benchmark classes' timed lookups uses, requires every one of them measured
  after it, records M2a-2's `HammingValueDistance` row and M2a-3's `HammingMutationSearch` and
  `StateSpaceWalk` rows superseded, and adds `WordLadderBenchmarks`, `WordLadderIIBenchmarks` and
  `MinimumGeneticMutationBenchmarks` to the pending list. But P2.7-M's sub-passes named 37 classes
  and its done-when requires every class in the pending list to belong to exactly one part and one
  sub-pass, so the three added classes belonged to no sub-pass and the superseded rows had no
  superseding rows, while P2.7-W2c — which P2.9's heading says it precedes — would otherwise have
  read the superseded Hamming rows. M2a therefore gains three sub-passes in the method M2a-1 to
  M2a-6 use, run once P2.9 has landed: M2a-7 `WordLadderBenchmarks` and `WordLadderIIBenchmarks`,
  M2a-8 `MinimumGeneticMutationBenchmarks` and `HammingValueDistanceBenchmarks`, M2a-9
  `HammingMutationSearchBenchmarks` and `StateSpaceWalkBenchmarks`. The three classes P2.9 alone
  fixes carry no phase candidate, so their rows are recorded for the fixed workload's fingerprint
  and cost; the three re-measured candidates' rows supersede M2a-2's and M2a-3's, which the
  done-when now says a selection does not read and W2c now says the same. M2a stays one part, so
  W2c's "runs after P2.7-M2a" and its eleven-candidate list are unchanged. The owner queue's
  measurement-time entry follows: M2a is nine sub-passes (the planned total about 9 h), and its
  tally now counts M1a-6's two recorded runs, which understated the time by one retarget sub-pass
  (155 m to about 169 m). This is the pass's unit because every implementable item is claimed or
  waits: the phase measurement is claimed (`measure-phase-2`, w5, at M2a-5), P2.7-W2a to W2d wait
  on its parts, P2.8c is claimed by w1, P2.9 by w3, P2.8b waits on the owner queue, P3.3-W1a is
  claimed by opus and its other passes wait on it, and phase 3's audit and phase 4 wait on the
  phase-2 audit. It claims `records-p2.7-m-post-p2.9-rows`. Checked: P2.9's Change and done-when,
  P2.7-M's six sub-passes and its done-when, P2.7-W2c's eleven-candidate list and its "after
  P2.7-M2a", M2a-2's and M2a-3's records' fingerprint lines, the six benchmark class files under
  `DSAExperimentation.Benchmarks/ProblemSolutions/` and `StrategySwaps/`, and `git diff` showing
  only this ledger. Docs-only, so no build, test or lint scope applies. (w2)

- 2026-12-04 — P2.7-W2c is recorded as running after P2.9 and after the workloads P2.9 fixes are
  measured again, not merely after P2.7-M2a. The phase-2 preamble and P2.9 both say P2.9 precedes
  "P2.7-W2c's Hamming selection" and that the six classes it fixes are measured after it, with a row
  taken before it recorded superseded, while W2c's heading named only P2.7-M2a as its predecessor
  and its Why, Change, done-when and Proof never mentioned P2.9 or supersession. Three of W2c's
  eleven classes — `HammingValueDistanceBenchmarks`, `HammingMutationSearchBenchmarks` and
  `StateSpaceWalkBenchmarks` — are among the six, so a pass placing W2c after P2.7-M2a alone could
  select on M2a-2's and M2a-3's pre-fix rows, which measure a different prepared state. W2c now
  runs after the post-P2.9 measurement; its Change reads only the post-fix runs and records the
  pre-fix rows superseded; its done-when and Proof require a post-P2.9 row for those three classes.
  Nothing else changes: the eleven classes, candidates, controls, ratios, must-nots and the other
  three W2 passes are as they were, and P2.9's own landing keeps P2.9's done-when's duty to name the
  six classes in "Measurement pending (phase 2)" and to record the supersession. This is the pass's
  unit because every implementable item is claimed (`measure-phase-2` by w5, `p2.8c` by a pass,
  `p2.9` by w3, `P3.3-W1a` by opus) or waits (P2.7-W2a to W2d on the measurement's unrecorded parts
  and, for W2c, on P2.9; P2.8b on the owner queue; P3.3-W1b on P3.3-W1a; and phase 3's audit and
  phase 4 on the phase-2 audit). It claims `records-p2.7-w2c-p2.9-order`. Checked: the phase-2
  preamble's P2.9 sentences, P2.9's heading, Why, Change and done-when, P2.7-M's M2a-2 and M2a-3
  records (whose rows P2.9 calls superseded), P2.7-W2c's whole item before and after, and `git diff`
  showing only this ledger. Docs-only, so no build, test or lint scope applies beyond the lander's
  gate. (w4)

- 2026-12-04 — P2.7-W2c's Change loses the stray fragment "ratio that kept it." that the preceding
  record left after the sentence ending "...decide nothing." That pass added the supersession
  sentence and a new bullet, and the fragment is the tail of the sentence it replaced: it states no
  requirement, repeats the clause the same bullet already ends with ("listing it with the ratio
  that kept it"), and the Change is what P2.7-W2c's future pass will follow literally. Removing it
  changes no requirement: the first bullet still names M2a-8's and M2a-9's as the rows to read and
  says the pre-fix rows decide nothing, and the second bullet still requires the post-fix runs and
  the supersession. This is the pass's unit because every implementable item is claimed
  (`measure-phase-2` by w5, `p2.8c` by a pass, `p2.9` by w3, `P3.3-W1a` by opus) or waits (P2.7-W2a
  to W2d on the measurement's unrecorded parts and, for W2c, on P2.9; P2.8b on the owner queue;
  P3.3-W1b on P3.3-W1a; and phase 3's audit and phase 4 on the phase-2 audit). It claims
  `records-p2.7-w2c-stray-fragment`. Checked: `git show cae81465 -- IMPROVEMENT-WORKLIST.md` (the
  deleted line is the stray fragment, not either added sentence), P2.7-W2c's Why, Change, done-when
  and must-nots read in full after the deletion, and `git diff` showing only this ledger. Docs-only,
  so no build, test or lint scope applies beyond the lander's gate. (w4)

- 2026-12-04 — The two ledger mentions of the P2.8c test repair now name the test that exists at
  HEAD. P2.8's "Corrected 2026-12-04 (P2.8c)" note and the decision above on P2.8a's landing quote
  `Cases_EveryGeneratedCase_StaysInsideTheQuestionsStatedBounds`, the name the test held before
  `d24badfb`; that commit repaired the assertion and renamed it
  `Cases_EveryCaseThatIsNotADatasetRow_StaysInsideTheQuestionsStatedBounds`
  (`DSAExperimentation.LeetCode.Catalog.Tests/LeetCodeCatalogTests.cs:75`), so a reader at HEAD
  searching the record's name finds no test. The historical failure statement and the repair are
  unchanged; only the name at HEAD is added to each. This is the pass's unit because every
  implementable item is claimed or waits: `measure-phase-2` by w5 (at M2a-5), `p2.8c` by w1, `p2.9`
  by w3 and `P3.3-W1a` by opus are claimed; P2.7-W2a to W2d wait on the measurement's unrecorded
  parts and, for W2c, on P2.9; P2.8b waits on the owner queue; P3.3-W1b waits on P3.3-W1a; and
  phase 3's audit and phase 4 wait on the phase-2 audit. It claims `records-p2.8c-test-name`. Checked:
  `git log -S` over both names in `LeetCodeCatalogTests.cs` (the new name at HEAD, the old one only
  before `d24badfb`), the test's body and its comment at HEAD (dataset rows are filtered out before
  the bounds assertion, so the renamed test still asserts the documented surviving law), and
  `git diff` showing only this ledger. Docs-only, so the ledger is the only changed file and no
  build, test or lint scope applies beyond the lander's gate. (w2)
- 2026-12-04 — The owner-queue measurement-time entry's "what has run so far" tally is brought up to
  date: it reads five of M2a's nine sub-passes, not four, and about 193 m, not 169 m, after M2a-5
  (`CountVisitedNodesInADirectedGraphCatalogBenchmarks` and
  `MinimumWeightedSubgraphWithTheRequiredPathsBenchmarks`) was recorded at `aa555a88` as a two-pass
  sub-pass that spent about 24 minutes. Why: the entry is the owner's evidence for the one-hour
  versus three-hours question and the loop's running bookkeeping, so leaving M2a-5 out understated
  what has been measured by one sub-pass and read as if M2a-5 were still unmeasured. Nothing else
  changes: the six-of-nine M1a count, the seven retarget runs (M1a-6 recorded twice), the options
  and the recommendation stand, and no item, class, verdict or pending entry moves. This is the
  pass's unit because every implementable item is claimed (`measure-phase-2` by w5, `p2.8c` by a
  pass, `p2.9` by w3, `P3.3-W1a` by opus) or waits (P2.7-W2a to W2d on the measurement's unrecorded
  parts and, for W2c, on P2.9; P2.8b on the owner queue; P3.3-W1b on P3.3-W1a; and phase 3's audit
  and phase 4 on the phase-2 audit). It claims `records-owner-queue-measurement-tally`. Checked:
  M2a-5's record (its two-`-aa`-pass method, its verdict paragraph and "the sub-pass spent about 24
  minutes of BenchmarkDotNet time") against P2.7-M's M2a-5 bullet and `git log -S "Record — M2a-5"`
  (`aa555a88`), and `git diff` showing only this ledger. Docs-only, so no build, test or lint scope
  applies beyond the lander's gate. (w4)
- 2026-12-04 — P2.8c's `NoAnswer` half is migrated: 30 of the 31 rows import and one is
  `NotOfDeclaredType`. The two new promises state the questions' own guarantees, and the Kth
  Smallest promise checks the tree law as well as the rank, which excludes 23 catalog rows the
  importer had kept as non-search-tree inputs (the statement says "Given the root of a binary
  search tree", and `AllElementsInTwoBinarySearchTreesPromise` reads that same prose the same way);
  the item's must-not forbids a promise wider than the statement, and its numeric constraints list
  not repeating the tree law does not make a non-tree input one LeetCode poses. Two Sum and Two Sum
  II already had promises that excluded their zero-pair rows, so their promise tests were extended
  to pin the catalog lists rather than their promises changed. The proof is each promise test's
  keep/exclude count over the whole catalog list (42, 62, 36, 3 and 88) together with removing and
  restoring the Kth Smallest rank check and the Maximum Prime Difference prime check. Checked: the
  `dataset` and `dataset-report` tallies (78,782 kept; `Duplicate` 3,730, `ReferenceFailed` 3,592,
  `NotOfDeclaredType` 310, `NamesDiffer` 17, `NotTranslatable` 17, no `NoAnswer`), the Catalog,
  Sync and Solutions test projects, and the promise tests' mutation proof. (w1)
- 2026-12-04 — The owner-queue measurement-time entry's "what has run so far" tally now counts M1a-7:
  seven of M1a's nine sub-passes, eight retarget sub-pass runs and about 206 m, after M1a-7
  (`ConnectedComponentsOrderBenchmarks`) was recorded at `92420b3b` as a three-pass sub-pass (two
  A/B and an A/A). Why: the previous correction (`593d9ee8`) brought M2a-5 into the same tally, and
  the entry is the owner's evidence for the one-hour-versus-three-hours question and the loop's
  running bookkeeping; the M1a-7 commit added its record but left the tally at six of nine and
  193 m, which understated what has been measured by one retarget sub-pass and read as if M1a-7
  were still unmeasured. Nothing else changes: the five-of-nine M2a count, the added-arm figures
  (M2a-4 about 19 m, M2a-5 about 24 m), the options and the recommendation stand, and no item,
  class, verdict, record or pending entry moves. This is the pass's unit because every
  implementable item is claimed or waits: `measure-phase-2` by w5, `P2.7-W2a` by w4, `p2.8c` by
  w1, `p2.9` by w3 and `P3.3-W1b` by opus are claimed; P2.7-W2b to W2d wait on the measurement's
  unrecorded parts and, for W2c, on P2.9; P2.8b waits on the owner queue; P3.3-W2 waits on P3.4;
  P3.4 waits on P3.3-W1b; and phase 3's audit and phase 4 wait on the phase-2 audit. It claims
  `records-owner-queue-measurement-tally-m1a-7`. Checked: M1a-7's record (its three-pass method, its
  two-arm verdicts and its commit `92420b3b`), the tally's text before and after (`six of M1a's
  nine` and `about 193 m` becoming `seven` and `about 206 m`; 8 x 13 m 36 s plus 97 m for the five
  added-arm sub-passes is about 206 m), and `git diff` showing only this ledger. Docs-only, so the
  ledger is the only changed file and no build, test or lint scope applies beyond the lander's
  gate. (w2)

- 2026-12-04 — The owner-queue measurement-time entry's "what has run so far" tally is brought up to
  date for M1a-7: it reads seven of M1a's nine sub-passes, not six, and about 207 m, not 193 m, after
  M1a-7 `ConnectedComponentsOrderBenchmarks` was recorded at `92420b3b` as a two-A/B-pass-plus-A/A
  sub-pass of the phase base. Why: the entry is the owner's evidence for the one-hour versus
  three-hours question and the loop's running bookkeeping, so leaving M1a-7 out understated what has
  been measured by one sub-pass and read as if M1a-7 were still unmeasured; M1a-7 landed after
  `593d9ee8`'s correction, whose entry says the then-six-of-nine count stood. Nothing else changes:
  the five-of-nine M2a count, the other M1a sub-passes, the options and the recommendation stand, and
  no item, class, verdict or pending entry moves. This is the pass's unit because every implementable
  item is claimed or waits: `measure-phase-2` by w5, `p2.8c` by w1, `p2.9` by w3 and `P3.3-W1b` by
  opus are claimed; P2.7-W2a to W2d wait on the measurement's unrecorded parts and, for W2c, on P2.9;
  P2.8b waits on the owner queue; P3.3-W2 and P3.4 wait on P3.3-W1b; and phase 3's audit and phase 4
  wait on the phase-2 audit. It claims `records-measurement-tally-m1a-7`. Checked: M1a-7's record in
  P2.7-M (its two A/B passes and one A/A, its logs under `F:/build/loop/scratch/w5/M1a-7/`), `git
  log --oneline -1` showing it landed at `92420b3b` after `593d9ee8`, the seven recorded M1a
  sub-passes (M1a-3 and M1a-4 share one record, M1a-6 has two), and `git diff` showing only this
  ledger. Docs-only, so the ledger is the only changed file and no build, test or lint scope applies
  beyond the lander's gate. (w4)

- 2026-12-04 — P2.9 ships as one `ProcessIndependentStringComparer` passed to the hash-backed
  constructions, and D21, D30, D31, D32, D33 and D34 are DONE. The type is a sealed singleton in
  `Domain/Computing/Hashing/` whose `Equals` is `StringComparer.Ordinal`'s exactly, null handling
  included, and whose `GetHashCode` is 32-bit FNV-1a over the UTF-16 code units (`OffsetBasis`
  2166136261, `Prime` 16777619), written out because the benchmark project's `WorkloadHash` is a
  different FNV (64-bit, over a token stream) that the library must not reach. The three builders
  gained an overload — `HammingGraph.Build` and `StateGraph<TState>.Build` take an
  `IEqualityComparer`, `StateSpaceVertices` a third constructor parameter — and every existing
  overload delegates with `EqualityComparer<T>.Default`, so no existing caller changes and no
  solution's timed call site moves. `Set` gained `Set(IEnumerable<Element>, IEqualityComparer<Element>)`
  because four setups bulk-seed, and its existing bulk constructor delegates to it. The added
  `HammingGraph.Build` overload renumbers the compiler-generated iterator type the derived
  relationship index records, so the index is regenerated with its own `index` command (only those
  three rows move); that is a derived artifact following the code, not a semantic change, and
  `GeneratedIndexTests` could not pass without it. D29's cause is corrected, in the registry and the
  block, to a `Set<(int X, int Y)>`, and its fix stays deferred with D16-D20 and D22-D28: a tuple
  comparer is a different identity this item does not authorize. The six classes remain in
  "Measurement pending (phase 2)", M2a-2's `HammingValueDistance` rows are recorded superseded, and
  each is measured after this item. This is the pass's unit because P2.9 was the next implementable
  item: P2.7-W2a to W2d wait on measurement parts, P2.8a and P2.8b wait on the owner queue, P2.8c is
  claimed by w1, and phase 3 waits on the phase-2 audit. The previous attempt (`025d42b5`) conflicted
  with newer branch history only in `DSAExperimentation.LeetCode.Catalog.Tests/LeetCodeCatalogTests.cs`:
  that test's repair of the P2.8a red test had already landed under w1 (`d24badfb`) before this redo,
  so this pass drops the superseded repair and reapplies the same P2.9 change on the current HEAD,
  keeping the `p2.9` claim. Checked: `WorkloadFingerprintTests.TwoProcesses_BuildTheSameFingerprints`
  passes with the six entries removed and D29 still listed with its corrected reason; removing the
  comparer from `HammingValueDistanceBenchmarks`' `[GlobalSetup]` makes it fail again, and restoring
  the file byte for byte makes it pass; the comparer's tests pin `""`, `"a"` and `"abc"` to
  -2128831035, -468965076 and 440920331 and show ordinal equality and the null throw; the Hamming,
  state, set and comparer tests (238), the learning suite (205, with the regenerated index), the
  catalog suite (104) and the affected solutions' tests (32) pass; `git diff` shows no file under
  `DSAExperimentation.LeetCode.Solutions/` and no catalog case. Diff-scoped lint over the changed
  lines reports the same three `test-coverage` rows as `025d42b5`, on the two new `HammingGraph.Build`
  overloads and the new `StateGraph.Build` overload — the scope artifact P2.6-W2 recorded because
  `check-test-coverage` attributes a member only when the production and test corpora are in one
  scan; the beside-file tests `Build_WithAComparer_AnswersWhatTheDefaultBuildAnswers` in
  `HammingGraphTests` and `StateGraphTests` name `Build` for every one of them. The unit-test,
  benchmarks and benchmarks-test projects report no finding on a changed line, and the two new files
  carry none. The full gate passes (eight test projects, 30,742 tests). The two-process test's
  five-minute child-process bound was exceeded once when the gate ran three test projects at once on
  the shared machine; alone it takes 2m05s in Debug and 1m23s in Release, and the serialized full
  gate is green. (w3)

- 2026-12-04 — P3.3-W1 is marked DONE and both of its parts' landed commits are recorded on their
  own lines (`d08da8c9` for P3.3-W1a, `dcb167ea` for P3.3-W1b). The parent held only the two
  experiments, both parts were DONE before this pass, and the parent's body names no other
  requirement: each part's done-when is met at HEAD — `BinaryTreeRepresentationBenchmarks` has its
  eleven arms and `BinaryTreeFoldFormBenchmarks` its five forms plus the hand-written reference, the
  two tests hold every arm to its reference on both shapes at both sizes, `WorkloadFingerprintTests`
  names neither class in `KnownProcessDependent`, both classes are in "Measurement pending
  (phase 3)", and the two commits touched only benchmark-tier files, their tests, the generated
  relationships and this ledger, so no shipped consumer, catalog path or count moved. The commit
  hashes were absent from the parts' lines because the owner's session landed them, and this pass
  touches those lines, so it records them. This is the pass's unit because every implementable item
  is claimed or waits: `measure-phase-2` (w5), `p2.9` (w3) and two records passes (w2, w4) are
  claimed; P2.7-W2a to W2d wait on the measurement's unrecorded parts (M1a-9, M1b, M2a and
  M2b), P2.8b on the owner queue, and P3.4, P3.3-W2 and phase 4 on the phase-2 audit, which the
  owner's 2026-12-04 exception did not move for workers. It claims `records-p3.3-w1-parent`. Checked:
  the two classes and the six test files the two commits added at HEAD, `git show --stat` over `d08da8c9` and
  `dcb167ea`, the "Measurement pending (phase 3)" line naming both classes, and `git diff` showing
  only this ledger. Docs-only, so the ledger is the only changed file and no build, test or lint
  scope applies beyond the lander's gate. (w1)

- 2026-12-04 — The w2 conflict on `4d5bcdbf` needed no redo: P3.3-W1 is DONE at HEAD, landed as
  `420a4d545` by w1's records pass, and both parts' commits (`d08da8c9` for P3.3-W1a and
  `dcb167ea` for P3.3-W1b) are ancestors of HEAD. `4d5bcdbf` changed only
  IMPROVEMENT-WORKLIST.md — the parent-close wording and a loop decision — and HEAD carries the
  same closure with the parts' hashes on their own lines, so re-applying it would change no
  content and would list P3.3-W1 a second time, which the driver refuses. Re-verified at HEAD:
  `BinaryTreeRepresentationBenchmarks` and `BinaryTreeFoldFormBenchmarks` exist under
  `DSAExperimentation.Benchmarks/StrategySwaps/` with their `…Forms` helpers,
  `WorkloadFingerprintTests` names neither class in `KnownProcessDependent`, the phase-3 pending
  list names both, and both part commits are ancestors of HEAD. No unclaimed ready item
  remained: `measure-phase-2` (w5) and `measure-phase-3` (w4) are claimed; P2.7-W2a to W2d wait on
  the phase-2 measurement's remaining sub-passes, P2.8b on the owner queue, and P3.4, P3.3-W2 and
  phase 4 on those items and the phase-2 audit. Docs-only, so the ledger is the only changed file
  and no build, test or lint scope applies beyond the lander's gate. (w2)
- 2026-12-04 — The owner-queue measurement-time entry's "what has run so far" tally is brought up to
  date for M1a-8: it reads eight of M1a's nine sub-passes, not seven, and about 219 m, not 206 m,
  after M1a-8 `NumberOfRestrictedPathsFromFirstToLastNodeBenchmarks` was recorded at `6cea99d4`
  as a three-pass sub-pass of the phase base (two A/B and an A/A). The same entry had also landed a
  duplicated clause: `e30ffc83` wrote "about 206 m" for eight retarget sub-pass runs and
  `cc7bd83c` added a second sentence reading "about 207 m" for the same eight runs instead of
  editing it, so the total was stated twice and two different ways. The repair states it once with
  the arithmetic the earlier corrections used: 9 x 13 m 36 s for the retarget runs (M1a-6's second
  run counted) plus 97 m for the five added-arm sub-passes is about 219 m. Why: the entry is the
  owner's evidence for the one-hour versus three-hours question and the loop's running bookkeeping,
  so leaving M1a-8 out understated what has been measured by one sub-pass, and the duplicated clause
  gave two totals for the same runs; M1a-8's record commit (`6cea99d4`) added its row and touched no
  other line of this ledger. The previous pass's record (`420a4d54`) listed M1a-8 among the
  measurement's unrecorded parts although it was that pass's own HEAD, so its parenthetical is
  corrected to M1a-9. Nothing else changes: the five-of-nine M2a count, the added-arm figures, the
  options and the recommendation stand, and no item, class, verdict, record or pending entry moves.
  This is the pass's unit because every implementable item is claimed or waits: `measure-phase-2`
  (w5), `measure-phase-3` (w4) and `p3.3-w1` (w2) are claimed; P2.7-W2a to W2d wait on the
  measurement's unrecorded parts and, for W2c, on P2.9's post-fix rows; P2.8b waits on the owner
  queue; P3.3-W2 waits on P3.4, whose measurement pass is claimed; and phase 3's audit and phase 4
  wait on the phase-2 audit. It claims `records-owner-queue-measurement-tally-m1a-8`. Checked:
  M1a-8's record (its two A/B passes, the A/A, its verdict and commit `6cea99d4`), the eight
  recorded M1a sub-passes (M1a-3 and M1a-4 share one record, M1a-6 has two), `git show` of
  `e30ffc83` and `cc7bd83c` over the entry, the tally before and after, and `git diff` showing only
  this ledger. Docs-only, so the ledger is the only changed file and no build, test or lint scope
  applies beyond the lander's gate. (w1)

- 2026-12-04 — The decisions list's stranded duplicate fragment is removed from the end of w4's
  owner-queue tally entry. The two lines "shape and notation; no assertion was dropped without a
  replacement. Checked: the failure at HEAD before this pass's change and after it, and the
  repaired test over all 78,752 kept cases. (w1)" carried no date or heading and repeated,
  verbatim, the tail of the test-repair decision that already stands in full earlier in the list,
  so the tally entry read as if that sentence belonged to it and one decision's tail appeared
  twice. Why: the splice at `d2862194f` (P2.8c's `NoAnswer` landing) added the fragment ahead of its
  own new entry, while the complete entry with its heading and the `d24badfb` renamed-test
  parenthetical was already committed; nothing was lost by removing the copy, and a reader can no
  longer mistrust whether the list holds two decisions or one. Nothing else changes: the full
  entry, the `NoAnswer` entry, the tally and every other decision stand, and no item, record or
  pending entry moves. This is the pass's unit because every implementable item is claimed
  (`measure-phase-2` by w5, `measure-phase-3` by w4 and
  `records-owner-queue-measurement-tally-m1a-8` by w1) or waits (P2.7-W2a to W2d on the phase-2
  measurement's remaining sub-passes, P2.8b on the owner queue, P3.3-W2 on P3.4, and phase 4 on the
  phase-2 audit). It claims `records-decisions-stranded-fragment`. Checked:
  `git show d2862194f -- IMPROVEMENT-WORKLIST.md` (the fragment is added immediately before the
  `NoAnswer` entry) and `git show d24badfb3 -- IMPROVEMENT-WORKLIST.md` (the same sentences, with
  their heading and the renamed-test parenthetical, are that earlier commit's entry); a file-wide
  search for a two-space continuation immediately after a `(w<n>)` closing line finds this pair
  only; the full entry and the `NoAnswer` entry read intact after the deletion; and `git diff`
  shows only this ledger. Docs-only, so no build, test or lint scope applies beyond the lander's
  gate. (w2)

- 2026-12-04 — P2.7-M names the owner-created before checkout and stops ordering its removal. The
  item's M1a invocation still said the before side was "a `git worktree add --detach` of
  `514c86d5`" and its Change closed "The before worktree is removed after M1b"; neither statement
  survives the owner queue's answered entry (2026-12-04, option (b) by hand), which records that the
  before checkout exists at `F:/build/loop/scratch/phase2-base`, that every remaining M1a and M1b
  sub-pass names it as `-before`, and that it is not to be removed or moved because "the phase-2
  audit removes it once M1a and M1b are recorded". Why: M1b has not run, so the item's removal
  instruction was live — the next measurement pass reading M1b-7's step would have deleted the
  checkout the audit must remove and that the rest of M1b reads. The item now gives the path in both
  commands, calls the before side the owner-created checkout, and its Territory, closing sentence
  and Must-not say a sub-pass reads and compiles it with `-build` and never creates, removes or
  moves it. Nothing
  else changes: no sub-pass, class, candidate, record, verdict, pending entry or done-when
  requirement moves, and M1a-2 to M1a-8's records already name the same path, so the corrected text
  states the practice those rows were taken under. This is the pass's unit because every
  implementable item is claimed (`measure-phase-2` by w5, `measure-phase-3` by w4) or waits (P2.7-W2a
  to W2d on the measurement's remaining sub-passes, P2.8b on the owner queue, P3.3-W2 on P3.4, and
  phase 4 on the phase-2 audit). It claims `records-p2.7m-before-checkout`. Checked: the owner
  queue's answered entry, M1a-2 to M1a-8's records naming `F:/build/loop/scratch/phase2-base`, the
  directory's own content (`RestrictedPathChildTopology.cs` is still there, which HEAD removed, and
  no `_rankTables` field, which P2.3 added, so it is the pre-phase-2 tree), a file-wide search for
  "removed after M1b" and "before worktree" (the item's own text was the only live order; the two
  dated decision entries that quote the old invocation stand as history), and `git diff` showing
  only this ledger. Docs-only, so the ledger is the only changed file and no build, test or lint
  scope applies beyond the lander's gate. (w1)
- 2026-12-04 — P2.7-M's M1a-1 record is re-read: its `DagTier` 10,000 row is a kept candidate, not
  a moved one. The record quoted bdn-ab's `change` column (a ratio change) and the A/A judgment,
  but not the report's baseline-moved column or its `noisy?` mark, so the row read as the arm's
  speedup. The row's own times fix the `TreeTier` baseline's move between sides at about +24%
  (pass 1) and +41% (pass 2) at 10,000, the class's `GraphTier` row agreeing, and at about -8% /
  +26% at 200,000, so every 10,000 row and the 200,000 pass-2 rows lie past the report's 10%
  `noisy?` threshold. The README says to treat a `noisy?` row as
  unmeasured, and M1a-2's record applied exactly that rule to the same class family (its baseline
  moved +27% / +60% and every row was kept: "the ratio gains are the baseline's slowdown, not the
  arms' speed"). In absolute time `DagTier` 10,000 fell 9% then rose 23%, so no reading makes it a
  strict gain; P2.7-W2a records it kept. The derived `TreeTier` moves also join M1a-2 to M1a-6's
  flagged finding that the retargeted tree fold is slower, which the phase-2 audit reads. This
  supersedes only the parenthetical in the 2026-12-04 decision on W2a/W2b's retarget verdicts that
  cited M1a-1's "moved, faster" as the precedent; that decision's verdict definitions and every
  other change stand. The record is annotated in place and this entry records the re-reading; the
  row is not re-measured (the logs lie outside a worker's writable paths) and no item status,
  class, part, candidate or pending entry changes. This is the pass's unit because every
  implementable item is claimed (`measure-phase-2` by w5 and `measure-phase-3` by w4) or waits
  (P2.7-W2a to W2d on the phase-2 measurement's remaining sub-passes, P2.8b on the owner queue,
  P3.3-W2 on P3.4, and phase 4 on the phase-2 audit). It claims `records-m1a-1-baseline`. Checked:
  M1a-1's before/after times against bdn-ab `report.go`'s `comparison.change()` and its
  `comparisonCells` baseline-moved column and `noisy?` marker, the README's `noisy?` rule, M1a-2's
  record, and `git diff` showing only this ledger. Docs-only, so the ledger is the only changed file
  and no build, test or lint scope applies beyond the lander's gate. (w2)

- 2026-12-04 — P3.1-W1's and P3.2's item text still states the API shapes the owner's session changed,
  and P2.8's heading cites only half of P2.8c. `SlotTreeSuccessors` gained its third type parameter, a
  `TSource : struct, IChildSlotsSource<TVertex, TSlots>` that makes each vertex's slot view (the
  owner's session's recorded decision), but P3.1-W1's Change still named
  `SlotTreeSuccessors<TVertex, TSlots>`; `IBinaryOrderStrategy.Evaluate` and `Reduce.Binary` take that
  source rather than a slots value, and the several-roots entry point is `BinaryFromAll`, but P3.2's
  Change still named `(TSlots slots, TVertex root)` and `(TSlots slots, IEnumerable<TVertex> roots)`,
  its own decision recording that "the item's 'slots value' predates W1's source". Why: the phase-3
  items are DONE and are the phase-3 audit's checklist, so a reader following P3.1-W1's text would
  look for a two-parameter type that does not exist and P3.2's for entry points with no such
  overloads. P2.8's heading also cited `d24badfb` as P2.8c's landing while the item body records its
  `NoAnswer` half completing at `d2862194f`. The text now names the shipped shapes, with
  `BinaryTreeSlotsSource<TValue>` for the dedicated tree, and P2.8's heading pairs each part with its
  commit or commits. The owner-queue entry on the brief's omitted `P2.7-M` row now names the phase-2
  section instead of a line number that drifts. Nothing else changes: no item status, boundary,
  record, verdict or pending entry moves, and the decisions recording the owner's session's shapes
  stand. This is the pass's unit because every implementable item is claimed (`measure-phase-2` by
  w5, `measure-phase-3` by w4, `records-m1a-1-baseline` by w2) or waits (P2.7-W2a to W2d on the
  measurement's remaining sub-passes, P2.8b on the owner queue, P3.3-W2 on P3.4, and phase 4 on the
  phase-2 audit). It claims `records-phase3-api-shapes`. Checked: the declarations at HEAD
  (`SlotTreeSuccessors.cs:16`, `IChildSlotsSource.cs:10`, `Reduce.Binary.cs:16,29,43,56`,
  `IBinaryOrderStrategy.cs:27`) and `BinaryTreeSlotsSource.cs:9`; the owner's-session decisions of
  2026-12-04; `git show -s d24badfb` and `d2862194f` against P2.8c's two halves as the item body
  records them; and `git diff` showing only this ledger. Docs-only, so the ledger is the only changed
  file and no build, test or lint scope applies beyond the lander's gate. (w1)
- 2026-12-04 — M1a-7's and M1a-8's records hold when re-read against their logs, so the two
  verdicts P2.7-W2a reads stand unchanged. Every row was re-derived with `bdn-ab report -aa` over
  each pass and its class's A/A and checked against the raw tables: M1a-7's pass 1 reads
  `BreadthFirst` Side=100 -2% (inconclusive) and Side=400 +34% (conclusive), pass 2 -5% and -8%
  (both inconclusive), the A/A -34% and -9%, the baseline's own moves -5% / -11% (`noisy?`) and
  -31% (`noisy?`) / -10% (`noisy?`), the A/A baseline's +50% (`noisy?`) and -14% (`noisy?`),
  allocation 631,122 B on every side at 100 and 7,769,539 -> 7,769,528 B then 7,769,477 ->
  7,769,498 B at 400, and the Workload fingerprints `7d1a962ac0c3b015` / `77d06d1a57b3fbbc`
  before and `3e8a79f6a97dd988` / `3cee40c4bece3f29` after in both passes, the A/A reproducing
  the base pair on both sides. M1a-8's `DagFoldMemoized` reads StepCount=20 -34% (conclusive)
  and -41% (conclusive), 30 -25% (conclusive) and -6% (within error, inconclusive), the
  baseline's moves +0% / -3% and -22% (`noisy?`) / -3%, the A/A's arm changes +4% / +15%
  (baseline -7% / -27% `noisy?`), allocation 3,960 -> 2,168 B against the A/A's flat 3,960 ->
  3,960 B, and fingerprints `ee810c77f26c346d` / `fcff1e33d2cbd041` before and
  `6b0d78d54c1c8e08` / `ce8c71cec10ed2e8` after, the A/A again reproducing the base pair. So
  M1a-7's every-row "kept" (both arms call the retargeted bodies; no consumer moves on the row)
  and M1a-8's "moved" at 20 with 30 recorded rather than claimed follow P2.7-M's rule — a row
  decides only where both passes are conclusive in the same direction. The two flagged
  fingerprint differences are representation-only, and the mechanism is checked at source:
  `FingerprintWalk.PushFields` hashes every declared instance field by name, a private nullable
  one included (`FingerprintWalk.cs:169-183`), over the benchmark instance after setup
  (`WorkloadFingerprint.cs:17,46`); `Grid._rankTables` (`Grid.cs:43`) is null because
  `ConnectedComponentsOrderBenchmarks.Setup` builds `new GridNode(row, col, grid)` itself
  (`ConnectedComponentsOrderBenchmarks.cs:28-45`) and never builds ranks, and
  `RestrictedPathGraph.Successors` (`RestrictedPathGraph.cs:26`) is frozen by `Build` from the
  same nodes and distances (`RestrictedPathGraph.cs:28-35`). Each adds field tokens and a value
  to the hash, so the sides differ with no change to the logical input; both findings stand for
  the phase-2 audit, as the records flag them, and nothing here moves a consumer. Verified at
  HEAD: the two benchmark classes are byte-identical to `514c86d5` (empty `git diff`), and
  M1a-8's named entry point
  `NumberOfRestrictedPathsFromFirstToLastNodeSolution.CountRestrictedPathsByDagFold(RestrictedPathGraph)`
  hands `graph.Successors` to `DagFold.Fold` (`...Solution.cs:68-71`). This is the pass's unit
  because every implementable item is claimed (`measure-phase-2` by w5, `measure-phase-3` by w4
  and `records-phase3-api-shapes` by w1) or waits (P2.7-W2a to W2d on the phase-2 measurement's
  remaining sub-passes, P2.8b on the owner queue, P3.3-W2 on P3.4, and phase 4 on the phase-2
  audit). It claims `records-m1a-7-m1a-8-audit`. Checked: the six M1a-7 and six M1a-8 class logs
  and their A/A directories, `bdn-ab report` over each pass and each A/A, the two classes'
  `git diff 514c86d5 HEAD`, the fingerprint, grid and restricted-path sources above, and `git
  diff` showing only this ledger. Docs-only, so the ledger is the only changed file and no build,
  test or lint scope applies beyond the lander's gate. (w3)
- 2026-12-04 — P2.9's supersession is recorded on the two records it applies to, and the D16-D34
  block's opening states the register rule as it holds at HEAD. P2.9, its done-when and P2.7-M's
  M2a rule all say M2a-2's `HammingValueDistance` rows and M2a-3's `HammingMutationSearch` and
  `StateSpaceWalk` rows "are recorded superseded", but neither record carried the note: M2a-2
  (`4c762ed9`, 11:59) and M2a-3 (`02ef9a8e`, 12:18) were taken before P2.9 (`4a9760e72`, 18:04),
  and their records only describe the process-dependent prepared state they measured (their
  Workload fingerprints differ between the sides of every run), so a reader of either record, or a
  selection pass opening it directly, could still treat its verdicts as authority. Both records now
  carry a dated "Superseded 2026-12-04 (P2.9)" note naming the comparer, the class or classes P2.9
  fixes and the superseding sub-pass — M2a-8 for `HammingValueDistance`, M2a-9 for the other two —
  because each record's "this class is §21.5's known case" / "both classes are §21.5's known
  process-dependent workloads" is a past fact at HEAD. M2a-2's `GridShortestPath` half holds no
  string hash, so its note states that half unaffected and its `ValueVertex` **moved** verdict
  still stands. No verdict, class, ratio, part, pending entry or item status changes: every
  superseded row was kept, and the superseding rows are the ones P2.7-W2c already reads. The
  D16-D34 block's "Each class is listed in `WorkloadFingerprintTests.KnownProcessDependent` and is
  removed from it by a fix" read as present tense after P2.9 removed six entries, so it now says a
  class is listed until a fix removes it, that an entry marked DONE records the removal, and that
  the register at HEAD holds the rest. This is the pass's unit because every implementable item is
  claimed (`measure-phase-2` by w5 and `measure-phase-3` by w4) or waits (P2.7-W2a to W2d on the
  phase-2 measurement's remaining sub-passes, P2.8b on the owner queue, P3.3-W2 on P3.4, and
  phase 4 on the phase-2 audit). It claims `records-p2.9-supersession-notes`. Checked: P2.9's
  Change and done-when, P2.7-M's M2a supersession sentence, the M2a-2 and M2a-3 records at HEAD
  (neither carried the note before this pass), both records' commits against P2.9's (each an
  ancestor of `4a9760e72`), `WorkloadFingerprintTests.KnownProcessDependent` at HEAD holding
  exactly D16-D20 and D22-D29 with D21 and D30 to D34 absent, and `git diff` showing only this
  ledger. Docs-only, so the ledger is the only changed file and no build, test or lint scope
  applies beyond the lander's gate. (w2)

- 2026-12-04 — P2.8b's owner-queue entry states its reason's current count and the clause that
  keeps it. The entry said 309 `NotOfDeclaredType` cases, the number P2.8 was specified with,
  while P2.8's own `NoAnswer` record says removing that reason's drop moved one Two Sum row into
  `NotOfDeclaredType` (309 → 310 across the same 78 questions — Two Sum already carried such a
  row), so the live question contradicted the item body it asks the owner to settle. The entry
  also said P2.8's *Why* names the reason among those to keep, where the Why names it among the
  reasons that drop constraint-breaking cases and the keep-only clause is in Change. Why: the
  owner answers this question from the entry, so the count it weighs and the clause it answers
  have to be the ledger's current ones. Nothing else changes: no item status, record, verdict,
  pending entry or option moves. This is the pass's unit because every implementable item is
  claimed (`measure-phase-2` by w5, `measure-phase-3` by w4 and `records-m1a-7-m1a-8-audit` by w3)
  or waits (P2.7-W2a to W2d on the measurement's remaining sub-passes — M1a-9, M1b, M2a-6 to
  M2a-9 and M2b — P2.8b on the owner queue, and P3.3-W2 and phase 4 on P3.4 and the phase-2
  audit). It claims `records-p28b-count`. Checked: P2.8's `NoAnswer` record (78,752 → 78,782 kept
  cases, `NotOfDeclaredType` 309 → 310, and the thirty-first row it names), the entry's
  78-question parenthetical against the item's per-case list (`two-sum`, case 32, is one of the
  78), P2.8's Why and Change clauses, and `git diff` showing only this ledger. Docs-only, so the
  ledger is the only changed file and no build, test or lint scope applies beyond the lander's
  gate. (w1)
- 2026-12-04 — M2a-1's, M2a-2's `GridShortestPath` half, M2a-4's and M2a-5's records hold when
  re-read against their logs, with two corrections to M2a-4: its kept `ReversedSuccessors` margin
  now reads from the smaller ratio of each pass's pair, and its `-aa` sentence names both
  `RetrogradeAnalysis` rows. Every row was re-derived with `bdn-ab report` over each pass and
  `bdn-ab report -aa` over the two passes, and checked against the raw tables. M2a-1: all six rows
  match, the judgment is conclusive on both `ArrayTreeWalk` rows and `HeapSift` 1,000 and
  inconclusive on `HeapSift` 10,000, `ArrayIndices` is **moved** (reduction 0.80 against summed
  widths of at most 0.08, 216 B against the control's 216/217 B) and `GeneralWalk` **kept**
  (86-262x its control and 365x-2,289x its bytes), and the fingerprints `cbd46e57bb6683ce` /
  `64d26aa38841c49a` and the control's 14.693 us at 1,000 and 1,440.268 us at 100,000 read as
  recorded. M2a-2:
  the four `GridShortestPath` rows match, the judgment is conclusive on all four, `ValueVertex` is
  **moved** (reductions 0.77/0.80/0.77/0.81 against summed widths 0.15/0.09/0.22/0.28, 1.95 KB /
  26.59 KB against the control's 12.11 KB / 220.95 KB), and fingerprints
  `d9649c91cf74ff9c` / `23e29f1b506a8fb2` are identical in all four logs; its
  `HammingValueDistance` half is superseded by P2.9 and was not re-audited. M2a-4: the six rows and
  the judgment match, but the record's `ReversedSuccessors` margin used the larger ratio of pass 1's
  512 pair (2.00, not the conservative 1.96) and of pass 2's (1.80, not 1.78), so 100% and 80%
  become 96% and 78% and the verdict still holds against bounds 0.33/0.15/0.14/0.04; both
  candidates stay **kept**, `ReversedSuccessors` a strict regression with 2.92x / 3.17x the
  control's bytes and `SccPlusReversedSuccessors` flipping sides with +3.6% / +3.8% the bytes. The
  record's `-aa` sentence named only the four `CountVisitedNodesInADirectedGraph` rows, so it now
  also states that both `RetrogradeAnalysis` rows are inconclusive; no verdict changes. M2a-5: all
  six rows and the derived candidate/control ratios match (1.083 -> 0.805 / 1.080 -> 1.041;
  1.229 -> 1.543 / 1.323 -> 0.933; 1.281 -> 1.474 / 1.277 -> 1.458), the judgment is exactly as
  recorded (conclusive on the catalog `SccAndReverseBfs` row and the 150 `ReverseGraphDijkstra` row,
  inconclusive on the other four), both candidates stay **kept** with bytes above their controls
  (+2.8%, +28% / +29%), and fingerprints `27dcf66bb2d76e12`, `1ae376ebc8d30fec` and
  `166b6036ce66144c` are identical in all four logs of each class. M2a-3 was not audited: both its
  classes are superseded by P2.9, and M2a-9's rows are the ones a selection reads. The four
  recorded sub-pass commits exist (`83352cc6`, `f9be4cec`, `8f93afd5`, `d24badfb`). This is the
  pass's unit because every implementable item is claimed (`measure-phase-2` by w5,
  `measure-phase-3` by w4, `records-m1a-2-m1a-6-audit` by w3 and `records-p28b-count` by w1) or
  waits (P2.7-W2a to W2d on the phase-2 measurement's remaining sub-passes — M1a-9, M1b, M2a-6 to
  M2a-9 and M2b — P2.8b on the owner queue, P3.3-W2 on P3.4, and phase 4 on the phase-2 audit).
  It claims `records-m2a-1-2-4-5-audit`. Checked: `bdn-ab report` and `bdn-ab report -aa` over
  `F:/build/loop/scratch/w4/M2a-1/pass1` and `.../pass2`, `.../M2a-2/pass1` and `.../pass2`,
  `.../M2a-4/run/pass1` and `.../pass2` and `F:/build/loop/scratch/w5/M2a-5/pass1` and
  `.../pass2`; the classes' raw summary tables for the allocations, control times and fingerprints;
  `git log` over the four recorded commits; and `git diff` showing only this ledger. Docs-only, so
  the ledger is the only changed file and no build, test or lint scope applies beyond the lander's
  gate. (w2)
- 2026-12-04 — P2.9's shipped state holds against its done-when at HEAD, and its Why's two line
  citations and one register sentence are corrected. Re-read at HEAD: the comparer in
  `Domain/Computing/Hashing/ProcessIndependentStringComparer.cs` is one stateless `Instance` with
  ordinal equality and 32-bit FNV-1a over the UTF-16 code units, and its test pins the empty string
  (-2128831035), `a` (-468965076) and `abc` (440920331); all six benchmark classes pass
  `ProcessIndependentStringComparer.Instance` in `[GlobalSetup]` to every hash-backed construction
  (`WordLadderBenchmarks.cs:36-37`, `WordLadderIIBenchmarks.cs:38-39`,
  `MinimumGeneticMutationBenchmarks.cs:36-37`, `HammingValueDistanceBenchmarks.cs:41`,
  `HammingMutationSearchBenchmarks.cs:39`, `StateSpaceWalkBenchmarks.cs:36` and `:41-42`);
  `HammingGraph.Build`'s comparer overload is `:57-68` with the default overload delegating at
  `:41-42`, `StateGraph<TState>.Build`'s is `:46-58` with the default at `:28-31`,
  `StateSpaceVertices`' constructor is `:41` with the default at `:30-33`, and `Set`'s
  items-and-comparer constructor is `Set.cs:35`; `WorkloadFingerprintTests.KnownProcessDependent`
  holds exactly D16-D20 and D22-D29, D21 and D30 to D34 absent, with D29's corrected reason and its
  cited `WalkingRobotSimulationBenchmarks.cs:24` and `:57-67` matching the class; the catalog still
  holds 1,105 solution files. The corrections: P2.9's Why cited `HammingGraph.cs:45` and
  `StateGraph.cs:35-46`, each correct at `4a9760e72^` (line 45 was the `Values.ToList()` and 35-46
  the successor write) but shifted by P2.9's own change, so they now name `HammingGraph.cs:63` and
  `JoinSuccessors` at `StateGraph.cs:82-99`; M2a-2's record's `HammingGraph.cs:45` now states that
  it is where the rows were taken and gives HEAD's `:63`; and P2.9's Why's "Each is listed in
  `KnownProcessDependent`" read as present tense after this item removed all six entries, so it now
  says they were listed until it removed them and that the removal is the proof, the correction the
  D block's opening received. The two loop-decision entries that cite the same old lines record what
  those passes checked and are left as written. This is the pass's unit because every implementable
  item is claimed (`measure-phase-2` by w5, `measure-phase-3` by w4, `records-m1a-2-m1a-6-audit` by
  w3 and `records-m2a-3-audit` by w1) or waits (P2.7-W2a to W2d on the phase-2 measurement's
  remaining sub-passes, P2.8b on the owner queue, P3.3-W2 on P3.4, and phase 4 on the phase-2
  audit). It claims `records-p2.9-code-audit`. Checked: the members and files above at HEAD, `git
  show 4a9760e72^` over the two structures for the citations' old lines, the six classes'
  `[GlobalSetup]` calls, the register and the comparer's test, `find` over the solution files, and
  `git diff` showing only this ledger. Docs-only, so the ledger is the only changed file and no
  build, test or lint scope applies beyond the lander's gate. (w2)

- 2026-12-04 — M2a-3's record holds when re-read against its logs, and its supersession is exact
  rather than assumed. Every row, allocation figure and cross-pass judgment reproduces with
  `bdn-ab report` over each of its two `-aa` passes and `report -aa pass1 pass2`:
  `HammingMutationSearch` `ValueVertex` 0.894 -> 0.819, -8% within error (control `ReferenceSearch`
  637.8 -> 681.3 us) and 1.02 -> 0.957, -6% (6,432.0 -> 6,736.1 us) in pass 1, 0.996 -> 1.000, +1%
  (577.0 -> 523.1 us) and 0.973 -> 1.05, +8% within error (6,526.0 -> 6,248.4 us) in pass 2,
  allocating 1,237,320 B and 12,446,597 B against the control's 1.17 MB and 11.71 MB;
  `StateSpaceWalk` `ValueMap` 1.69 -> 1.71, +1%, and 1.58 -> 2.05, +30% within error, `ValueSearch`
  1.03 -> 1.15, +12% within error (control 0.673 -> 0.697) and 1.10 -> 1.16, +5% (0.689 -> 0.755),
  with `ValueMap` and `ValueSearch` allocating 3,686.5 KB and 2,766.22 KB against `ReferenceMap`'s
  1,834.02 KB and `ReferenceSearch`'s 913.99/914.23 KB; and the six Workload fingerprints are the
  record's own (pass 1 `2711a46a011d9afe`/`d0fceb1d0ec82dd8`,
  `58d4b92e5d3fe776`/`36bdb335efc514ab`, `2a5b062f55970152`/`2de907178a0604f9`; pass 2
  `e1827a339410e07b`/`d40cbc0a77009c58`, `912c35f982233fd9`/`d06ab376a54b03c7`,
  `29ba6fe61b19f211`/`497ebb91e66b3ccb`). The `-aa` judgment is conclusive on
  `HammingMutationSearch` 2,000, `ValueMap` and `ReferenceSearch` and inconclusive on
  `HammingMutationSearch` 200 and `ValueSearch`, as the record says. Its supersession is exact:
  between `4c762ed9`, the HEAD the two passes measured, and HEAD the two class files changed only in
  P2.9 (`git log --oneline 4c762ed9..HEAD` over `HammingMutationSearchBenchmarks.cs` and
  `StateSpaceWalkBenchmarks.cs` names `4a9760e72` alone), so M2a-9 times the same arms with only the
  comparer changed, and the code at HEAD holds the premise the note states
  (`StateSpaceWalkBenchmarks.Setup` builds `StateGraph.Build(space, filter,
  ProcessIndependentStringComparer.Instance)` and `new StateSpaceVertices<...>(space, filter,
  ProcessIndependentStringComparer.Instance)`; `HammingMutationSearchBenchmarks.Setup` builds
  `new Set<string>(words, ProcessIndependentStringComparer.Instance)`). One point is added for the
  phase-2 audit: the kept-as-regression allocation gaps are not an order artifact — each candidate
  arm allocates byte-identically on the two sides of every run (3,774,976 B, 2,832,609 B,
  1,237,320 B and 12,446,597 B) — so `ValueMap`'s 2.01x and `ValueSearch`'s 3.03x will recur on
  M2a-9's fixed workload and only their time verdicts move to M2a-9; the 53-105% time regressions
  remain M2a-9's to decide. Nothing is wrong in the record and no row, verdict, class or pending
  entry changes. This is the pass's unit because every implementable item is claimed
  (`measure-phase-2` by w5, `measure-phase-3` by w4, `records-m1a-2-m1a-6-audit` by w3 and
  `records-m2a-1-2-4-5-audit` by w2) or waits (P2.7-W2a to W2d on the measurement's remaining
  sub-passes — M1a-9, M1b, M2a-6 to M2a-9 and M2b — P2.8b on the owner queue, and P3.3-W2 and phase
  4 on P3.4 and the phase-2 audit), and M2a-3 was the one measured phase-2 record no records claim
  covered. It claims `records-m2a-3-audit`. Checked: the four class logs in each pass and their
  `bdn-ab report` and `report -aa` output, the six fingerprints in the logs' Workload columns, the
  two classes at HEAD, `git log --oneline 4c762ed9..HEAD` over their two files, and `git diff`
  showing only this ledger. Docs-only, so the ledger is the only changed file and no build, test or
  lint scope applies beyond the lander's gate. (w1)
- 2026-12-04 — The phase-2 measurement records that P2.7-W2a and W2c read hold when re-read
  against their logs, with seven wording or factual corrections and no measurement or verdict
  changed. Every recorded M1a and M2a sub-pass's record is now re-read: M1a-2, M1a-3/M1a-4,
  M1a-5, M1a-6's two runs and M2a-1 to M2a-5 by this pass, after the two preceding passes
  re-read M1a-1, M1a-7 and M1a-8; M1a-9, M1b, M2a-6 to M2a-9 and M2b remain unmeasured. Each
  record was re-derived with `bdn-ab report` and `report -aa` over its class logs and their A/A:
  every quoted before/after time, ratio, change and its `within error`/`noisy?` mark, A/A
  judgment, allocation and Workload fingerprint matches the logs, and every kept/moved verdict
  follows P2.7-M's two-pass rule. Corrected: M1a-2's baseline move (+27%/+60% is
  `NodeCount=1,000`'s; 3,000 read +18%/+28%) and its "baseline's slowdown, not the arms' speed"
  sentence, which `GraphTier` 3000 pass 2 contradicts (the arm itself fell 12%, though it rose 7%
  in pass 1); M1a-5's baseline-movement inventory (six values — +21% and +8%, +2% and -16%, +3%
  and +35% — where four were quoted) and its allocation pair, which was pass 1's only; M1a-6's
  first record's 200,000 allocation, likewise pass 1 only; M1a-6's second record's `noisy?`
  attribution (the A/A arm's own -18% carries no such mark), its A/A 200,000 change (+49%
  `within error`) and its verdict, which now also notes both 10,000 A/B rows are `within error`;
  M2a-2's environment job (`Job-RQDBTL` belongs to an M2a-1 log, not any M2a-2 log; its
  class-runs' own jobs are named) and its `-aa` sentence (`HammingValueDistance` 200 is conclusive
  too); M2a-4's `-aa` sentence, which omitted both `ReversedSuccessors` rows being inconclusive;
  and M2a-5's summed-A/A widths (0.26/0.15 and 0.52/0.37, not 1.26/1.15 and 1.52/1.37), its
  "both sides of 1 inside each pass" sentence (only pass 1 crosses 1) and its `noisy?` statement
  (the pass-2 150 rows' baseline is -9%, under bdn-ab's 10% mark). M2a-1 and M2a-3 hold with
  only rounding-level differences (M2a-1's 85.7 is the log summary's 85.74 against bdn-ab's
  85.6; M2a-3's `Job-GTSYOE` is one of its logs' per-benchmark jobs). The measured commits
  (`59a2216e`, `917ca92a`, `b3abbfeb`, `56ffc8e2`, `83352cc6`, `f9be4cec`, `4c762ed9`,
  `8f93afd5`, `d24badfb`) exist at HEAD, and each of the five engine-retarget benchmark files
  differs from `514c86d5` only by P2.1's namespace move; M1a-6's file is the same blob at both
  of its after-commits, so both runs measured the same arms. Nothing here moves a consumer: W2a
  still waits on M1a-9, W2c on M2a-6 to M2a-9's and P2.9's post-fix rows, and the
  tree-fold-slowdown finding M1a-2 to M1a-6 flag stands for the phase-2 audit. This is the
  pass's unit because every implementable item is claimed (`measure-phase-2` by w5,
  `measure-phase-3` by w4 and `records-p2.9-supersession-notes` by w2) or waits (P2.7-W2a to W2d
  on the measurement's remaining sub-passes, P2.8b on the owner queue, P3.3-W2 on P3.4, and
  phase 4 on the phase-2 audit). It claims `records-m1a-2-m1a-6-audit`. Checked: the class logs
  and A/A directories of the ten sub-passes under `F:/build/p27m/M1a-2r`,
  `.../M1a-BalancedTreeFold`, `.../M1a-SkewedTreeFold` and `F:/build/loop/scratch/{w2,w4,w5}/`,
  `bdn-ab report` and `report -aa` over each, `git cat-file -e` on the nine commits, `git diff
  514c86d5 HEAD` over the five benchmark files, and `git diff` showing only this ledger.
  Docs-only, so the ledger is the only changed file and no build, test or lint scope applies
  beyond the lander's gate. (w3)
- 2026-12-04 — The two `-aa` sentence corrections `ed517b512` recorded were left in the records as
  insertions rather than replacements, so each record held the true sentence and a garbled
  duplicate; this pass completes the edits. In M2a-2 the old sentence's "conclusive on the grid's
  four rows" survived (the class has two candidate rows, `ValueVertex` at sizes 8 and 32) and the
  intended replacement was appended after the P2.9 supersession note as a dangling fragment
  beginning "both grid rows"; the sentence now reads "conclusive on both grid rows and on
  `HammingValueDistance` 200, and inconclusive on `HammingValueDistance` 2,000", and the fragment
  is gone. In M2a-4 the inserted line split the sentence mid-clause ("... rows; no / control, and
  inconclusive ..."), so it now reads "conclusive on the 200 control and candidate and the 2,000
  control, and inconclusive on the 2,000 candidate and on both `ReversedSuccessors` rows; no
  candidate moves". Both are what `ed517b512`'s own decision entry states that pass made, and
  `bdn-ab report -aa` over each pair of pass directories confirms them: M2a-2's judgment column is
  conclusive on both grid rows and on `HammingValueDistance` 200 and inconclusive on
  `HammingValueDistance` 2,000, and M2a-4's is conclusive on the 200 control and candidate and the
  2,000 control and inconclusive on the 2,000 candidate and both `ReversedSuccessors` rows. No
  row, verdict, allocation, fingerprint, item, status or pending entry changes. This is the pass's
  unit because every implementable item is claimed (`measure-phase-2` by w5 and `measure-phase-3`
  by w4) or waits (P2.7-W2a to W2d on the measurement's remaining sub-passes, P2.8b on the owner
  queue, P3.3-W2 on P3.4, and phase 4 on the phase-2 audit), and these two records are the text
  P2.7-W2a and W2c will read. It claims `records-m2a-2-m2a-4-aa-splices`. Checked: `bdn-ab report
  -aa F:/build/loop/scratch/w4/M2a-2/pass1 F:/build/loop/scratch/w4/M2a-2/pass2` and the same over
  `.../M2a-4/run/pass1` and `.../pass2` (their judgment columns), the four M2a-2 class-run job
  pairs the record names (13 occurrences each in the logs), the M2a-2 and M2a-4 records at HEAD
  and `git show ed517b512 -- IMPROVEMENT-WORKLIST.md` (both corrections are insertion-only hunks),
  and `git diff` showing only this ledger. Docs-only, so the ledger is the only changed file and
  no build, test or lint scope applies beyond the lander's gate. (w2)
- 2026-12-04 — P2.4-W1's `IChildSlots` paragraph is corrected to the contract's shipped shape. The
  item still described `IChildSlots<TVertex>` as `TVertex? ChildIn(int slot)` alone, "a missing
  child is null"; D35 was answered after it (option (a)), and `a04924a7` added
  `bool HasChildIn(int slot)` to the contract, made presence the law, and made `ChildSlotsChildren`
  ask it before `ChildIn`. The D35-stale-references pass corrected P2.6's parent, the phase-3
  preamble, P3.1-W2 and P3.2 but not this item, which is the phase-2 audit's checklist. The
  paragraph now names both members, says why a dense value vertex cannot state absence with a null,
  records that D35's answer landed after this item in `a04924a7`, and reads `BinaryTreeSlots`'
  `HasChildIn` and the bridge's presence-first read. Re-read at HEAD: `IChildSlots.cs:15-27`,
  `IMutableChildSlots.cs:9-16`, `ChildSlotsChildren.cs:13-47`, `BinaryTreeSlots.cs:11-42`,
  `BinaryTrieSlots.cs:13-28`, `IPredecessors.cs:11-19`, `IWeightedSuccessors.cs:14-22`,
  `ReversedSuccessors.cs:18-33`, `WeightedSuccessorsAsSuccessors.cs:13-27` and
  `StaticWeightedSuccessors.cs:13-21` all match the item's other bullets, and the slot views' and
  contracts' tests still exist. No item status, done-when, must-not, verdict or other record
  changes. This is the pass's unit because every implementable item is claimed (`measure-phase-2`
  by w5 and `measure-phase-3` by w4) or waits (P2.7-W2a to W2d on the phase-2 measurement's
  remaining sub-passes, P2.8b on the owner queue, P3.3-W2 on P3.4, and phase 4 on the phase-2
  audit). It claims `records-p2.4-w1-shape`. Checked: the ten source files and the test directories
  named above at HEAD, D35's Answered paragraph and the decision entry recording `a04924a7`, and
  `git diff` showing only this ledger. Docs-only, so the ledger is the only changed file and no
  build, test or lint scope applies beyond the lander's gate. (w2)
- 2026-12-04 — P2.4-W3's record holds when re-read against HEAD, with one wording correction in its
  Change. At HEAD the three files carry the instance overloads its done-when names —
  `ConnectedComponents.Count`'s full and natural-order forms (`ConnectedComponents.cs:62`, `:79`),
  `ReduceEach`'s one instance form (`:115`), `StronglyConnectedComponents.Tarjan`'s two (`:79`,
  `:97`) and `BridgesAndArticulationPoints.Find`'s two (`:77`, `:94`) — each delegating to one Core
  body (`CountCore` `:126`, `ReduceEachCore` `:155`, `TarjanCore` `:107`, `FindCore` `:105`) that
  the existing static overloads reach through `default(StaticGraphSuccessors<…>)`, so no algorithm
  keeps two bodies; the pre-change signatures at `42504110d^` are the static ones still public
  (the landing diff removes none). Identity is the contract's: `BridgesAndArticulationPoints.cs:180`
  skips the parent edge and `StronglyConnectedComponents.cs:167` ends the component drain with
  `EqualityComparer<TVertex>.Default`, and the two dictionaries and the `OnStack` set key on the
  default comparer. The value-vertex fixtures answer what the reference-node fixtures answer
  (`Find_ValueVerticesAndReferenceNodes_AgreeOnTheChain`,
  `Tarjan_ValueVertexUniverse_FindsWhatTheReferenceNodesFind`,
  `Count_ValueVertexUniverse_CountsWhatTheReferenceNodesCount`), the parallel-edge and root cases
  are present (`Find_ParallelEdgeBetweenSamePair_*`, `Find_StarGraph_*`), all 33
  `Algorithms.Connectivity` tests pass at HEAD, and "Measurement pending (phase 2)" names every
  class the item's closing bullet requires. The one correction: its Change said `Count` and
  `ReduceEach` gained instance overloads "with the full form and the natural-order convenience",
  but `ReduceEach` has no child-order parameter and one instance overload — its full form — so the
  clause now says `Count` gains both forms and `ReduceEach` its full form. The proof was rerun as
  stated: `ReferenceEquals(child, parent)` in the parent skip fails exactly the two chain
  value-vertex bridge tests (13 of 15 `BridgesAndArticulationPointsTests` pass, the cycle fixture
  still passing because a cycle has no bridges either way), and the file was restored byte for
  byte (`git diff` empty). This is the pass's unit because every open item is claimed
  (`measure-phase-2` by w5, `measure-phase-3` by w4, `records-p2.4-w1-shape` elsewhere) or waits
  (P2.7-W2a to W2d on the measurement's remaining sub-passes, P2.8b on the owner queue, P3.3-W2
  on P3.4, and phase 4 on the phase-2 audit), and the phase-2 audit reads this item. It claims
  `records-p2.4-w3-audit`. Checked: the three source files and their tests at HEAD, `git show
  42504110d --stat` and its diff over the three files, `git show 42504110d^:<file>` over the
  pre-change signatures, `dotnet test --filter FullyQualifiedName~Algorithms.Connectivity` (33/33),
  and `git diff` showing only this ledger. Docs-only, so the ledger is the only changed file and no
  build, test or lint scope applies beyond the lander's gate. (w3)
- 2026-12-04 — P2.4-W2's shipped state holds against its done-when at HEAD, with three text
  corrections and one scope finding recorded for the phase-2 audit. Re-read at HEAD: the instance
  overloads exist for `ShortestPath.Dijkstra` (`ShortestPath.cs:64-71`) and its `AStar`
  (`:111-122`), `BellmanFord.TryComputeDistances` (`BellmanFord.cs:90-98`),
  `AllPairsShortestPaths.TryComputeDistances` (`AllPairsShortestPaths.cs:102-118`) and
  `MinimumSpanningTree.Kruskal` (`MinimumSpanningTree.cs:81-88`); every existing static overload
  keeps its signature and its `TNode : class` constraint and delegates through
  `StaticWeightedSuccessors` (`git diff -U0 514c86d5 HEAD` over the five files adds only public
  methods and renames the private `SearchState`'s type parameter, with no removed public
  declaration); `Dijkstra`/`AStar` keep `TVertex : class` because `IPathHeuristic<TNode, TWeight>`
  states it (`IPathHeuristic.cs:23-25`), while Bellman-Ford, All-Pairs and Kruskal take
  `TVertex : notnull`. The equivalence tests exist and exercise the instance shape:
  `ShortestPathTests`' Dijkstra, A* and unreachable-instance facts, `BellmanFordTests`' instance,
  universe, value-vertex and negative-cycle facts, `AllPairsShortestPathsTests`' same, and
  `MinimumSpanningTreeTests`' instance, universe and value-vertex forest facts; the struct
  value-vertex witness is `DataStructures/Graph/Fixtures/TableSuccessors.cs` over `TableVertex`
  with `TableWeightedGraphs`, shared by the three entries whose vertex may be a value. No algorithm
  keeps two bodies: `DenseDistanceMatrix` has two seeding forms and `AllPairsShortestPaths` two
  reading forms, both feeding the one `Refine` and the one negative-diagonal check, and each
  `RelaxEdge` overload is one index-numbering form; no `typeof`, `IsValueType` or box appears in
  the five files. The proof's premise holds: `StaticWeightedSuccessors` implements
  `IWeightedSuccessors` (`StaticWeightedSuccessors.cs:13-14`), so removing the interface would fail
  the static overloads' calls into the instance bodies at compile time. ARCHITECTURE §13.3's
  `ShortestPaths/` and `MinimumSpanningTrees/` rows (`:945`, `:951`) and §13.7's identity paragraph
  (`:1149-1157`) state the shipped shape. The four classes the measurement reads exist and time the
  algorithms: `ShortestPathHeuristicBenchmarks` (`:34`, `:40`), `ShortestPathAlgorithmBenchmarks`
  (`:62`, `:67`, `:72`), `MinCostToConnectAllPointsBenchmarks` (`:35`) and
  `MinimizeMaximumComponentCostBenchmarks` (`:40-41`). The corrections: the Change and the done-when
  said the overloads "delegate through `StaticWeightedSuccessors` and P2.2's `Static…Successors`
  adapters", but these five files use only `StaticWeightedSuccessors` (P2.4-W1's adapter), while
  P2.2's adapters carry `IGraphTopology`; and the Change placed the instance-shape reading in
  `DenseDistanceMatrix`, which only seeds — the reading form is `AllPairsShortestPaths`'
  `ToDistances` universe overload. The pending list's own sentence called the two classes "the two
  classes that already call them", which is false about the repository: at least
  `PathWithMaximumProbabilityBenchmarks`, `MinimumCostToReachDestinationInTimeBenchmarks`,
  `CheapestFlightsWithinKStopsBenchmarks`, `DesignGraphWithShortestPathCalculatorBenchmarks` and
  `MinimumCostPathWithAlternatingDirectionsIIIBenchmarks` time solution strategies that call
  `ShortestPath.Dijkstra` (`PathWithMaximumProbabilitySolution.cs:86`,
  `MinimumCostToReachDestinationInTimeSolution.cs:110`,
  `CheapestFlightsWithinKStopsSolution.cs:89`,
  `DesignGraphWithShortestPathCalculatorSolution.cs:173`,
  `MinimumCostPathWithAlternatingDirectionsIIISolution.cs:117`), so the sentence now names the four
  classes the measurement reads rather than claiming exhaustiveness. One finding is left for the
  phase-2 audit: the done-when's literal "the classes that already time these algorithms" is
  broader than P2.7-M's sixteen-class measurement scope, and the five problem benchmarks above (and
  generated catalog classes whose solutions call it) time the retargeted body without a
  measurement row; since the retarget has one body and the four measured classes read it, the
  loop's recommendation is to record that scope as the measurement's design rather than add
  per-consumer rows, and to let the audit decide. No item status, done-when requirement,
  must-not, verdict, code, test or pending-list membership changes. This is the pass's unit because
  every implementable item is claimed (`measure-phase-2` by w5 and `measure-phase-3` by w4) or
  waits (P2.7-W2a to W2d on the phase-2 measurement's remaining sub-passes — M1a-9, M1b, M2a-6 to
  M2a-9 and M2b — P2.8b on the owner queue, P3.3-W2 on P3.4, and phase 4 on the phase-2 audit). It
  claims `records-p2.4-w2-audit`. Checked: the five source files, the three test classes and the
  value-vertex fixtures at HEAD, `IPathHeuristic.cs`, `StaticWeightedSuccessors.cs`, the four
  benchmark classes and the five solutions they call, ARCHITECTURE §13.3 and §13.7,
  `git diff -U0 514c86d5 HEAD` over the five files, and `git diff` showing only this ledger.
  Docs-only, so the ledger is the only changed file and no build, test or lint scope applies beyond
  the lander's gate. (w2)
- 2026-12-04 — P2.6-W1a's record holds when re-read against HEAD. The five witnesses and their
  universes exist where the item says — `OffsetChildren` in `Graph/Contracts/Ordering/`, and
  `HeapArraySuccessors`/`HeapArrayVertices`, `ParentArraySuccessors`/`ParentArrayVertices`,
  `SegmentTreeSuccessors`/`SegmentTreeVertices`, `FenwickUpdateTreeSuccessors`/
  `FenwickQueryTreeSuccessors`/`FenwickVertices` in `Graph/Dags/Trees/Arrays/` — the two internal
  ones as internal (`HeapArraySuccessors.cs:18`, `HeapArrayVertices.cs:11`), `RangeFenwickTree` with
  no witness of its own, and each done-when line has its evidence: the four public witnesses inherit
  P2.5's `TreeSuccessorsContractTests` (`ArrayTreeSuccessorContractTests.cs:17-55`) and the internal
  heap witness composes `SuccessorLaws.TreeViolations` (`HeapArraySuccessorsTests.cs:20`); the
  universes are held to P2.3's bijection (`SegmentTreeVerticesTests`, `FenwickVerticesTests`,
  `HeapArrayVerticesTests`, `ParentArrayVerticesTests`); `Fold_EveryLiveNode_MatchesTheBuiltArena`
  matches `SegmentTreeBuild`'s arena with a non-commutative monoid
  (`SegmentTreeSuccessorsTests.cs:36`);
  `ParentArraySuccessorsTests.Successors_AgreeWithTheBuiltTreeAndItsTopology` matches
  `ParentArrayTree.Build` and `RootedTreeTopology` (`:30`) and `InvalidParentArrays` pins the
  construction refusal (`:21`); the Fenwick walks are held to `FenwickIndex.UpdateTreeParent`/
  `QueryTreeParent` (`FenwickForestSuccessorsTests.cs:17-46`); `ArrayTreeWalkBenchmarks` is under
  `StrategySwaps` and named in "Measurement pending (phase 2)" (line 4963); ARCHITECTURE §13.7
  (`:1110-1121`, `:1142-1143`), §13.9 (`:1445-1450`), §13.10 (`:1686`), §13.13 (`:1913-1917`) and
  §13.3's folder row (`:903`) name the mechanism. The item's proof was rerun as stated, all three
  mutations restored byte for byte (`git diff` empty): swapping the arena's two child slots fails
  `Fold_EveryLiveNode_MatchesTheBuiltArena` at leaf counts 2, 5 and 6 (3 of 9
  `SegmentTreeSuccessorsTests`); giving unused arena slot 9 a rank fails
  `IndexOf_UnusedArenaSlot_IsNotAVertex` (1 of 14 `SegmentTreeVerticesTests`); accepting a query
  step landing at 0 as a child fails `QueryTree_WalkFromItsRoots_ReachesEveryPositionExactlyOnce`
  and `QueryTree_Children_AreThePositionsWhoseStepReachesThePosition` (2 of 4
  `FenwickForestSuccessorsTests`); with everything restored, all 77
  `DataStructures.Graph.Dags.Trees.Arrays` tests pass. No item status, done-when, must-not or other
  record changes. This is the pass's unit because every implementable item is claimed
  (`measure-phase-2` by w5, `measure-phase-3` by w4, `records-p2.4-w2-audit` by w2) or waits
  (P2.7-W2a to W2d on the measurement's remaining sub-passes, P2.8b on the owner queue, P3.3-W2 on
  P3.4, and phase 4 on the phase-2 audit). It claims `records-p2.6-w1a-audit`. Checked: the source
  and test files named above at HEAD, ARCHITECTURE's sections above, and `git diff` showing only
  this ledger. Docs-only, so the ledger is the only changed file and no build, test or lint scope
  applies beyond the lander's gate. (w3)
- 2026-12-04 — P2.5-W1's record holds when re-read at HEAD, with one sentence corrected to name the
  configurations later passes added. At HEAD the two suites exist — `DagSuccessorsContractTests`
  (the current-path law) and `TreeSuccessorsContractTests` (the DAG law plus one incoming edge per
  non-root, none per root, and one visit per reachable vertex) — their laws are functions in
  `SuccessorLaws`, and `SuccessorContractTests` configures `BinaryTree`, `RootedTree` from
  `ParentArrayTree.Build`, `BuilderBinarySearchTree` (the library builder the `BinaryTreeTopology`
  row names), the `WordTrie`/`BitTrie` pair for `TrieTopology`/`TrieNodeTopology` and the
  shared-diamond `SharedDiamondDag`; P2.5-W2's two solution witnesses are configured in
  `RestrictedPathSuccessorsTests` and `WaysSuccessorsTests`, P2.6-W1a's array witnesses in
  `ArrayTreeSuccessorContractTests` and `HeapArraySuccessorsTests`, and P3.1-W2's derived form and
  the slot bridge in `BinaryTreeFormDagSuccessorsTests`, `BinaryTreeFormTreeSuccessorsTests` and
  `SlotTreeSuccessorsTests`, so the done-when's "every library witness" holds at HEAD; ARCHITECTURE
  §13.7's per-witness paragraph states each mechanism and names the test that exercises it. The
  filter `FullyQualifiedName~SuccessorContractTests|FullyQualifiedName~SuccessorLawNegativeTests`
  passes 21/21 (eleven from `SuccessorContractTests`, eight from
  `ArrayTreeSuccessorContractTests`' four configurations and the two negative fixtures). Both proofs
  reproduce: replacing the DAG walk's violation record with `_ = child;` fails
  `DagLaw_TwoNodeCycle_ReportsTheCycle` (one of the two negative tests passes), and replacing the
  tree law's incoming-edge count and exactly-once walk with `_ = rootsSet; _ = reachable;` fails
  `TreeLaw_SharedDescendant_ReportsTheSharing` (one of two), each file restored with `git diff`
  empty. The one correction: the Change said "Every library witness of the two tier contracts is
  configured" and enumerated only the four static tree witnesses and the DAG fixture, true of this
  pass's landing but not of HEAD, where three later passes' witnesses are configured in their own
  files; the sentence now says "at this pass's landing" and names those configurations, so it reads
  true at HEAD without changing the item's history or status. This is the pass's unit because every
  implementable item is claimed or waits: `measure-phase-2` (w5) and `measure-phase-3` (w4) are
  claimed; P2.7-W2a to W2d wait on the measurement's remaining sub-passes, P2.8b on the owner queue,
  P3.3-W2 on P3.4, and phase 4 on the phase-2 audit. It claims `records-p2.5-w1-audit`. Checked: the
  two suite files, `SuccessorContractTests`, `SuccessorLawNegativeTests`, `SlotTreeSuccessorsTests`,
  `ArrayTreeSuccessorContractTests` and the two solution witnesses' test files at HEAD, ARCHITECTURE
  §13.7's paragraph, the 21-test run, both mutations with byte-identical restores, and `git diff`
  showing only this ledger. Docs-only, so the ledger is the only changed file and no build, test or
  lint scope applies beyond the lander's gate. (w1)

- 2026-12-04 — P2.2-W2's shipped state holds against its done-when at HEAD, with one proof
  correction. `GridCell` (a `readonly record struct(int Row, int Col)`), `CellChildren` and
  `GridSuccessors` exist in `DataStructures/Graph/Grids/` beside the reference-node `GridTopology`,
  all added by the item's landing `3a0ba6532`; the two agreement facts hold the value path to
  `GridTopology` cell for cell and in order on the walled fixture and on the octilinear board, and
  the corner and blocked-neighbour facts are present. `ISuccessors.cs:13-16` states the value
  vertex's identity as `EqualityComparer<TVertex>.Default`, and `ValueVertexIdentityTests` walks a
  struct topology through `Reduce.Graph` (typed `IEquatable<ProbeVertex>.Equals` calls observed,
  zero boxed calls) and `TreeFold.Fold` (no class node, zero boxed calls) over a seven-vertex tree.
  `3a0ba6532` adds no benchmark class; `GridShortestPathBenchmarks` is P2.7-W1g's arm, which the
  item's must-not names. ARCHITECTURE §3.2's successor chain (`:151-153`) and §13.3's
  `Graph/Grids/` row (`:905`) name the three types, and the commit changed only those two
  ARCHITECTURE passages. The correction: the Proof said "make `GridSuccessors` skip the passability
  test", but `GridSuccessors` is one line constructing `CellChildren` and holds no passability
  test; that test is `CellChildren.OpenStepsOf` (`CellChildren.cs:57-73`), and the landing commit's
  own message records mutating `CellChildren`. The text now names `CellChildren`'s `OpenStepsOf`.
  The proof was rerun: removing the `IsPassable` test failed 7 of the two classes' 9 tests — both
  agreement facts, the corner and blocked-neighbour facts, and `CellChildrenTests`' corner,
  impassable-neighbour and past-the-end facts — and the source was restored from the saved copy
  (its content equals the HEAD blob: `git diff` empty, 2,271 bytes). The 94
  `DataStructures.Graph.Grids` tests pass at HEAD. No status, done-when requirement, must-not,
  code, test or pending-list membership changes. This is the pass's unit because every
  implementable item is claimed (`measure-phase-2` by w5, `measure-phase-3` by w4 and
  `records-p2.6-w2-audit` elsewhere) or waits (P2.7-W2a to W2d on the measurement's remaining
  sub-passes — M1a-9, M1b, M2a-6 to M2a-9 and M2b — P2.8b on the owner queue, P3.3-W2 on P3.4, and
  phase 4 on the phase-2 audit). It claims `records-p2.2-w2-audit`. Checked: the six files
  `3a0ba6532` added and the three test classes at HEAD, `ISuccessors.cs`, the relationship index's
  two implementation rows, the benchmark folder for any class of this item's, `git show --stat` and
  `git show 3a0ba6532 -- ARCHITECTURE.md`, `dotnet test` over the Grids namespace (94/94) and over
  the mutated build (7 failures), and `git diff` showing only this ledger. Docs-only, so the ledger
  is the only changed file and no build, test or lint scope applies beyond the lander's gate. (w2)

### L12 recorded objectives (not yet specified or authorized)

Recorded so that none is lost under phase 7's "the families". Each is specified like phase 0, with
the owner's go-ahead, before it starts. They come from the reviews of 2026-12-02 and the design
discussion behind §21, and from the review's final clarification of the repository's purpose,
recorded here on 2026-12-03 (§21.8).

| Family | Open questions |
| --- | --- |
| Graphs | Orthogonal topology guarantees, context-bearing witnesses, value vertices, and explicit invariant assurance (phase 2); identity kept apart from representation, since an integer vertex id does not imply a dense vertex universe and an algorithm indexing arrays by id needs a stronger guarantee than one using an associative map; read-only and mutable capabilities separated, incoming-edge access optional, vertex enumeration (a universe) a capability of its own rather than implied by successor access, and indexed identity a stronger guarantee than an associative map; a minimal successor capability beside the richer topology, so a consumer needing only successors does not inherit edges and weights; taking `Engines` out of `Graph/Engines/Dags/Trees`, a small rename the review accepted |
| Sequences | Read and write refinement, cursor access, endpoint capabilities |
| Linked structures | Forward, reverse, cyclic and augmented relation views |
| Heaps | A priority queue as the abstract type, the heap as one of its implementations: d-ary topology, storage alternatives, ordering and sifting, priority direction stated before two implementations count as equivalent, handles and indexed access, mergeable configurations, and the hierarchical capability contracts it refines; handle-based decrease-key and duplicate insertion with stale-entry rejection are separate algorithm strategies (Dijkstra) |
| Search trees | Rotations, AVL, red-black, treaps, augmentation and balance |
| Tries | Child enumeration apart from sorted enumeration, compressed edges (with L5's open items), payloads; an allocation-free `HashMap` enumeration (a snapshot of its entries), which a hashed trie needs before it can expose a tree topology |
| Automata | Labeled transitions, failure links, suffix relations, as a refinement of graphs sharing transition stores with tries |
| Range indexes | Algebraic requirements, interval decompositions (hierarchical, low-bit-aligned), update strategies, and the implementation mechanisms compared independently: runtime function-pointer aggregation, statically composed monoid aggregation, dedicated sum/minimum/maximum forms and lazy-propagation configurations; available operations are not laws (a default is not necessarily the identity, subtraction does not prove the inverse or commutativity) |
| Shortest paths | The computation as independent axes: successor relation, cost algebra, relaxation, admission and finalization, frontier (a basic priority queue with stale-entry rejection, indexed update, handle-based decrease-key, a bucket queue for bounded integer priorities, a deque for zero and one weights), distance and predecessor storage, termination and tie-breaking; predecessor edges and predecessor vertices are different semantics and never silently equivalent |
| Disjoint sets | Parent forests, rank, size, path compression and potential augmentation |
| Storage | Ownership (owned, borrowed, intrusive), allocation (heap, arena, pool, caller-supplied, boundary-tag), capacity, layout, lifetime, identity stability (movable, stable index, generational), temporary state (internal allocation, reusable workspace, caller scratch), initialization and failure, beside buffers, arenas, slot reuse, slot maps and physical layout; identity strategies kept apart from representations (object reference, dense index, stable index, generational handle, external key, intrusive node); the arena refinements whose guarantees accumulate cost: plain indexed array, stable-slot arena, free-list arena, generational arena and dense generational arena |
| Computation | Folds, reductions, scans, unfolds, recurrences and fusion; product algebras without per-node allocation (D10); traversal events a strategy can promise, so an algebra needing `Exit` cannot meet breadth-first evaluation (D11); one dependency-evaluation model under folds, memoization and tabulation, keeping separate engines where evaluation differs; bulk computation kept apart from the execution that drives it (reduction, scan, segmented scan, filter and partition consuming a join strategy; scalar, unrolled, SIMD, recursive-parallel, chunked-parallel and deterministically partitioned evaluation as alternatives); frontier exploration (BFS, DFS, Dijkstra, A*) and boundary search (binary search, two pointers, sliding windows) studied as families |
| Domain | Semantic configurations kept apart from implementations of the same rules (§21.2); the specialization frontier for domain computation, such as winning sets evaluated from arbitrary hypergraphs through lattice lines and bitboards to a dedicated board (with L3); state-transition, constraint and symmetry capabilities at the weakest meaningful contract (successors, legal actions, terminal values; all-different, cardinality, exact cover; equivalence, canonical forms, orbits, invariants, parity) beside `IStateSpace`, `IGameGraph`, `IAlternatingGame` and the permutation groups; reductions to general problem models recorded in the index (§21.1, §21.4) |
| Mechanisms | The most general cache, expiration and allocation (L7), policies kept apart from implementations (§21.2). Caches by eviction, capacity, admission, expiration and access tracking, the specialized linked LRU and bucketed LFU kept beside any policy-composed form and never reduced to comparators over one priority queue. A deadline-management family (arbitrary deadlines on a heap; a fixed lifetime with monotonic time on a FIFO queue, as `ExpiringSet` does; buckets for a bounded horizon) under expiring sets and maps, TTL caches, sliding-window counters, leases and rate limiters. Resource allocation by universe (bounded or growable), identity, selection, availability representation and allocation unit, contiguous allocation a stronger contract (D12-D14). Time, randomness and events stay injected (§17.6c) |
| Algebra | Semigroups, commutative monoids, semirings (one path recurrence for shortest, longest, counting, reachability and bottleneck paths), monoid actions (lazy propagation), semilattices and partial orders |
| Ordering | Shared ordering primitives (partial, total and strict orders; reverse, lexicographic and composite orders) used by `IHeapOrder`, the window orders and the search trees' comparers, each family keeping its own laws |
| Cross-family techniques | Augmentation (search-tree sizes, trie counts, prefix aggregates, union-find potentials), arity (d-ary trees, heaps and tries) and balance transformations (split, merge, rebuild), each studied once across the families that use it; study views by property and by strategy as well as by concept |
| Computation patterns | Partition, merge, relaxation and fixed-point iteration; hylomorphisms for divide and conquer, and when paramorphisms earn a place; a functional core over imperative execution, with backtracking's Unchoose(Choose(s, c), c) = s as a contract law; online algorithms (competitive ratio) as the theory under Mechanisms |
| Algorithms | The computational families the corpus does not yet use: network flow (Edmonds–Karp, Dinic, push–relabel, minimum-cost), matching (stable, Hungarian, online), optimization (knapsack, vertex cover, set cover, bin packing), scheduling, sequence alignment (Needleman–Wunsch, Hirschberg, matrix-chain order), online algorithms (paging, list update, ski rental, k-server), streaming, selection and the sorting family, transitive closure and reduction, bidirectional search, Dial's, Johnson's, Yen's and Borůvka. Each is stated in the library's own formulation; XVPE's implementations are a reference and a baseline, not a template (§21.8) |
| Other collections | Sparse sets, skip lists and ordered maps, CSR and dense graph representations, sparse tables, interval trees and maps, bitsets and packed arrays, persistent collections, radix and wavelet trees, spatial trees, probabilistic structures and boundary-tag allocation; concurrent collections stay deferred behind §17.6c's machine boundary and are a family of their own when taken up (linearizability, memory ordering, reclamation, progress), never another sequential representation |
| Maps | A map as the abstract data type, with ordering, persistence, iteration guarantees and complexity as independent refinements: hash-based (chaining, open addressing, Robin Hood), ordered (balanced search tree, skip list), direct-address and persistent (HAMT). The shared contract excludes what only some implementations provide, and an experiment tests the common contract first and measures each distinguishing capability separately |
| Portability | The levels an eventual Rust realization declares rather than infers: core-only (no dynamic allocation; fixed or caller-supplied storage), allocation-enabled, atomic, injected execution and hosted runtime, composable rather than hierarchical (§21.8) |

**Purpose and the cross-language axis** (recorded 2026-12-03; §21.8). The repository is the C#
prototype of the foundation libraries that replace XVPE's algorithm and collection crates. XVPE is
a consumer and a source of production requirements, and its crate boundaries are not preserved by
default. The computational model is language-neutral, C# its first realization, Rust the first
systems one, C and C++ later, and language is an experiment's axis: one concept may be realized
differently per language, and equivalent workloads show which patterns suit which language. A
comparison states which question it asks — matched (the language is the only variable), idiomatic
(representation differences included) or language-specific optimization — and only the first
attributes a difference to the language. The concept index states each concept once and its
realizations separately.

**Cross-language experiments.** The authoritative specification is language-neutral: operations,
laws and the choices left unspecified, with the numeric and error semantics stated rather than
inherited from the first implementation (signed overflow, unsigned wraparound, floating-point
rounding, empty-container access, capacity exhaustion). Each language keeps its native test
framework; cases, operation traces and a common result record are shared: concept, strategy and
configuration, language, compiler and runtime, workload fingerprint, measurement scope, timing and
variability, allocation and peak memory, output verification. Managed and native allocation totals
are read for what each measurement captures, and §21.5's A/A discipline still applies.

**Determinism and reproducibility.** A strategy declares four kinds of determinism (result,
solution, observable event order and representation) and the scope it claims: repeated runs, other
implementations, other languages, bitwise. Equal-optimum implementations may differ in solution or
trace; a consumer that needs one states a tie-breaking rule. A declaration is supported by tests and
implementation constraints and is never a marker interface. This is separate from measurement
reproducibility, which stays with the workload's specification and realized fingerprint (§21.5).

**Algorithm surfaces and experiment declarations.** A strategy surface states its comparison axis,
the contract its arms share, the assumptions it makes and the dimensions its experiments hold
constant. An experiment reports each configuration's status — possible, compatible, implemented,
admitted, verified, measured, or excluded with its reason — rather than leaving excluded or
unavailable configurations silently unmeasured (phase 5). Where its
hypothesis is not about time, it states the quality and resource metrics it reads, beside time and
allocation (phase 5; phase 1's strategy roles carry only what the index needs).

**Replacement acceptance is XVPE's plan** (§21.8): the four gates, the Rust crate organization,
the portability tiers and the C#-to-Rust map. DSA records only that XVPE's implementations are the
Rust baselines and that a C# timing never decides a replacement.

C# reference objectives (§21.9). The C# library is the reference where the design reasoning happens,
developed fully before the owner's Rust port (owner, 2026-12-03). These belong to the C# track and
are specified like any other objective:

- declared nonfunctional properties per strategy: determinism (which of §21.9's kinds), ordering and
  ties, allocation and workspace, failure, mutation, and identity stability. Each is declared in
  phase 5's model and checked by a test;
- the contracts' numeric and error semantics stated in language-neutral terms (overflow, empty input,
  exhaustion), building on D12 and D13, so the port has a specification rather than C# behaviour to
  imitate;
- concept pages and contracts written so a port can follow them without the C# generics (§21.7);
- the physical and resource model in the Storage row, and identity apart from location, which matter
  most for a systems port.

Port-dependent objectives (§21.9). These wait for the owner's manual, XVPE-based Rust port of the C#
reference. The loop neither specifies nor implements them, and the owner opens them once the port
exists:

- language realizations in the concept index: each concept's implementations per language, with
  their provenance (§21.3);
- correctness cases and operation traces shared across languages, and measurement records naming
  their language and compiler, with steady state told apart from startup and JIT time;
- matched, idiomatic and language-specific comparisons, and a specialization frontier per language;
- synthetic workloads derived from XVPE's engine workloads, including a dependency-evaluation slice
  with dirty and incremental evaluation;
- XVPE's existing implementations as the baselines of the Rust experiments. The replacement gates,
  crate organization, portability tiers and the C#-to-Rust realization map are XVPE's own plan.

Testing objectives:

- Case sources beyond the catalog: curated regression cases, boundary cases, exhaustive small
  cases, generated cases and adversarial cases, with invalid inputs kept to library-contract tests.
- Workload dimensions that an experiment selects by its hypothesis: size, shape (complete,
  balanced, random, sparse, skewed), height, values and storage locality. LC 104's benchmark uses
  complete trees only.
- Law and metamorphic tests in every contract suite (§21.5), and statistical tests for randomized
  strategies.
- Domain correctness in its own forms: a rule system tested on legal and illegal transitions, a
  reduction tested for preserving valid solutions, and equivalent domain representations held to
  agree.
- Layered testing: an algorithm's contract suite runs across every representation it supports, and a
  component passes its own contract suite before it takes part in composed algorithms.
- Curated, generated and adversarial cases run through the existing catalog runner, as identifiable
  strategy and case rows, rather than through a new system.
- Mechanisms tested against models: an independently written reference model (a list-backed LRU,
  say) replays the same generated operation sequence as each implementation and is compared after
  every operation. Their benchmarks measure hit rate, latency distribution, maintenance cost and
  state growth beside time and bytes, since a faster cache can implement a worse policy.
- Quality and resource metrics where the hypothesis needs them: approximation error beside an exact
  answer, cache hit rate under one workload, state growth, solution quality. An approximate
  implementation is a library strategy under an approximation contract and never a complete solution
  where the question requires an exact answer (§21.8).
- After the owner's port (§21.8's order), engine-oriented workload families from XVPE's consumers, reproduced domain-neutrally without
  importing the engine: sparse sets, generational handles and dense iteration (an entity store);
  topologically scheduled evaluation with dirty propagation; resource-lifetime intervals (a render
  graph); bounded queues and work stealing (a thread pool); ring buffers and streaming aggregation;
  caches, hashing, handles and expiration (assets); spatial indexes (physics); reusable search
  workspaces (pathfinding). They expose ownership, workspace and allocation requirements that the
  LeetCode corpus does not.

Phase notes, for the passes that specify phases 2 to 5:

- phase 2 names the graph capabilities in the Graphs row, binary child slots first, since phase 3's
  binary-tree experiments depend on them;
- phase 4 builds each representation from one catalog case through an adapter outside the timed code
  (§21.2), and its done-when includes admitting a new representation by registering it, with no
  other test or benchmark edited;
- phase 5 unifies strategy discovery: `CatalogStrategy` (reflection) and the benchmark generator
  (Roslyn) infer the same strategies twice today, and one model should generate both the correctness
  and the benchmark entry points. Its done-when repeats phase 4's registration test.

Recorded exclusions. The review's rounds of 2026-12-02 proposed these, and the owner dropped them.
They are not proposed again without a new reason:

- the five-part mechanism model M = (S, E, T, P, O);
- about a dozen further mechanism families beyond cache, expiration and allocation;
- the table of Domain dimensions;
- the four levels of extraction.

The top-level layer folders and the wholesale reorganization stay rejected by §21.1 and §21.6.

Investigation candidates, recorded and not approved. Each is extracted only if it proves meaningful
on its own (§21.1), never to shorten a solution, and each problem keeps its formulation:

- a discrete-workload feasibility model under Koko Eating Bananas (LC 875): independent workloads at
  a uniform rate over discrete periods, the problem choosing the serial, discrete, uniform-rate
  configuration; and, on its own, a correctly specified ceiling division;
- a bounded-prefix removal game under Stone Game III (LC 1406), its rules a domain model while
  negamax and memoization stay algorithms;
- a general synchronous cellular-automaton step under Game of Life (LC 289), varying neighbourhood,
  boundary, representation and update strategy, keeping each generation computed from the previous
  one (with L7's Life on any neighbourhood);
- an exclusion-set state filter beside `IStateFilter`, which LC 752's dead ends would configure;
- rendering policies for English number words (capitalization, hyphenation, conjunctions, scale),
  LeetCode's style one configuration of them;
- maximum-weight independent set on paths, cycles and trees under the House Robber family, recording
  that it is hard on general graphs;
- subset enumeration beyond a fixed-width mask, the primitive behind P0.1-W2's five defects: 32- and
  64-bit masks, an arbitrary-width bitset, recursive include and exclude, and iterative
  backtracking, each with the limit of its representation, and all exponential.

Learning work beyond phase 1:

- curation, specialization records and authored pages for every family;
- strategy roles across the corpus, including `Restricted` domains;
- the interview export, which inlines shared facts and is itself tested (§21.3);
- execution traces that show an algorithmic invariant holding step by step;
- P0.1's findings as study material, kept rather than lost once fixed: representation limits (the
  32-bit mask, the `long` parse), correctness (Cat and Mouse II's recursions on a cyclic game graph
  against retrograde analysis), applicability and feasibility, which are four separate dimensions,
  each kept as a diagnostic scenario with its source snapshot, failing input and resolution;
- provenance (§21.3) across the corpus;
- strategy metadata for study: primary and supporting concepts, educational roles (canonical,
  breadth, outlier, composite), interview relevance, novelty, and a variation signature in several
  parts (reduction, algorithm, composition, implementation, language);
- the evidence files (`baseline.tsv`, `strategy-reach.tsv`, the generated relationships) as artifacts
  a consumer can import, with their format stated;
- a primitive vocabulary discovered from the work, as the families are curated.
- the readiness facts the index carries: strategy-specific prerequisites with their strengths
  (conceptual, implementation, composition, optimization, enrichment) and the competency evidence
  levels (understood, implemented, validated, composed, specialized, mastered). The index states
  them; Study Lab owns the policy over them and stores the learner record;
- the research corpus kept larger than the curriculum: every covered problem and alternative stays
  in the index as evidence of the architecture's breadth, while the curriculum is a selected set of
  strategies by marginal learning value, with unseen problems reserved for transfer exercises;
- what the index publishes to Study Lab (the owner's study application) and other consumers,
  versioned with the repository: concept
  identities, relationships, reductions, specialization records, strategy roles, verification and
  benchmark evidence, and language realizations. Study Lab owns competency identities,
  prerequisite policy, activities, assessment and adaptation; executable visualization,
  constraint-perturbation exercises and debugging scenarios built from the repository's real defects
  consume the index and live outside this repository.

---

## Testing

### The solution-tier waiver hid real gaps — FIXED

The review's claim, confirmed: `check-test-coverage` was waived over `DSAExperimentation.LeetCode.Solutions/**`
as "complete by construction", but strategy coverage was enforced only for the ten registered
problems. Measured over all 1,105 solutions: 2 tests never named their solution
(`KthSmallestElementInABST`, `ConstructBinaryTreeFromInorderAndPostorderTraversal`), 18 of 2,204
strategy members had no test method named for them, and four tests asserted private copies.

- `af742e64` — KthSmallest's test and benchmark now call the solution (all three had carried their
  own copy); the Inorder/Postorder test calls `BuildByPostorderIndexMap`; InterleavingString's
  memoized arm is asserted directly (the worklist had called its private copy "additive" — it was
  the arm's only expected-value test); the catalog validator validates the real strategies.
- `df70a112` — `LeetCodeStrategyCoverageTests` holds every solution to §17.7: each
  `<Operation>By<Strategy>` member needs a test method whose first word is its name. The 18 gaps
  closed; the serialize/deserialize tests, whose value-only preorder could not tell two shapes
  apart, now compare LeetCode's level-order output.
- `b1939cc8` — the rename the review proposed: `<P>Tests` → `<P>SolutionTests` at the mirrored path
  in `DSAExperimentation.LeetCode.Solutions.Tests`. The glob narrows to `DSAExperimentation.LeetCode.Solutions/*/**`
  and its reason is now the measured truth: 2,197 findings, every one on a nested witness, a
  design problem's per-strategy class or an input-preparation helper (before the rename it
  absorbed about 4,590).

The 30 public input-preparation helpers on solution classes (`BuildHopGraph`, `BuildDistanceMatrix`,
…, counting LC 3841's new `LayOutTree`) were not required to have a named test. A second theory in
`LeetCodeStrategyCoverageTests` now requires one for every non-private static method that is not a
strategy. It first failed listing exactly those 30.

- 41 tests now assert what each helper builds: the edges, matrix entries, index contents and trie
  keys, against values derived by hand beside each test (`e315c526`, `09bf0c0d`, `3b6557ca`,
  `d2ddc79b`, `67540137`).
- Nine of them were proved load-bearing by breaking the helper and watching its test fail.
- None of the helpers was wrong.

### P2 was half a rename job — DONE

Confirmed, and the waiver list was 23 files plus the glob, not 24 files. `7d3a6fe6` renamed
`MetricsTests`→`TreeMetricsTests`, `FoldTests`→`TreeFoldTests`, `GridTests`→`GridShortestPathTests`
(three waivers retired). `ef0f07df`/`40a10bd2` closed 18 more with real tests. The last two —
`HooksStep.Seed` in `BreadthFirstWalk`/`DepthFirstWalk`, dead because each void `Walk` overload
started from `default(Unit)` — went with the walk files in `f60ac220`, which runs both traversals
through `Reduce`. No `check-test-coverage` waiver on a core file remains.

### The two test projects — DONE (`b1939cc8`)

All solution-facing tests (1,159 files) moved to `DSAExperimentation.LeetCode.Solutions.Tests`;
`DSAExperimentation.Tests` no longer references the solution tier, so the compiler enforces it.

### Answer equality — DONE

The review counted five implementations, the worklist two; measured, they were LeetCodeAnswers'
typed rules, three catalog adapters each re-implementing one (`af742e64` points them at
LeetCodeAnswers), and two renderers in the benchmark tests. `3d99a726` moves `AnswerGraphText`
beside LeetCodeAnswers in `Conventions/`, routes all 915 `AnswerText` calls through it, and deletes
`AnswerText` - which had rendered any non-sequence object by its type name, so comparing two tree
roots with it always passed. Nothing failed under the stricter renderer.

### List/tree builder copies — DONE

Measured: 78 files under the solution tier, its tests and the benchmarks declared a private
list/tree builder or reader (the review's ~160 counts each helper; `BuildList` alone was the
largest family). `LeetCodeWireFormat` moved out of `Harness/` into `Conventions/` and gained
`FromBinaryTree`, the missing direction (`af742e64`). `6004e3bd`, `1b4ef760` and `abd9bd40` replace
the copies in 66 files - 9 solutions, 37 tests, 20 benchmarks - and delete them. The other 10
are not the same translation and stay: seven build a BST by insertion, one lays out a heap-indexed
complete tree, one builds a cycle, one indexes nodes by value as it builds. Four solutions'
array-rebuild baselines now materialize their filtered values once more before rebuilding, a
constant-factor change to arms whose method is materializing values. The benchmarks' five
identical private tree `Clone` helpers became one `BinaryTrees.Clone` (`00424d13`).

### Redundant agreement theories — DONE (`5fdbd84c`)

31 `*_AgreeOnEveryExample` theories deleted, each verified implied by the per-strategy
expected-value tests on the same examples (two, SameTree and BalancedBinaryTree, by matching facts).

### Architecture tests — DONE (`cd71ef9e`)

The LeetCode layering row, the "migrated only" gate and the empty stragglers ledger could not fail
and are gone; base lists are read across lines; `IRecurrence` is a witness; hooks count as
witnesses in benchmarks. The stricter rules found two real offences, both fixed: FibonacciBenchmarks
(a private `IRecurrence` duplicating FibonacciNumberBenchmarks) and `Fixtures/WeightedGraphTopology`
(a copy of `NetworkTopology`).

---

## Benchmarking

### Arms return the full answer — DONE

The review's count, 112 classes, matches the first measurement (113: the union of a return-type
scan and a proxy-pattern scan). 105 of those now return what their strategy produced - the mutated
array, the whole list or tree (typed since the core node types became public in `149fa5db`, and
`object?` only where a problem's own node type is internal), or for a design problem
every output its script observed, written into a buffer sized in `[GlobalSetup]`
(`f975454a`..`939a2020`, `62ab2943`). Six already returned their answer. A second scan, for loops
that overwrite one local and return it, found seven the first missed because their answer type was
already scalar - PrefixAndSuffixSearch, ComplexNumberMultiplication, ImplementRand10UsingRand7 and
four design replays - and they return every answer now (`22ae4d68`). Companions pin the full
answer from the workload's construction and no longer compare arms with each other. The two
`PopulatingNextRightPointers` classes returned `.Count`, because their strategies answered in a BCL
`Dictionary` and a repo `HashMap`. Both now answer with what LeetCode's judge reads back from the
next pointers - each level left to right, then `#` - through one shared readout over a struct
lookup witness, and the §17.8 exception that excused them is gone (`99b05360`).

Returning whole answers exposed what proxies had hidden:

- `TrimByCollectAndRebuild` (LC 669) rebuilt survivors into a chain, breaking the problem's
  "keep the relative structure" rule; its tests checked only in-order values. Replaced by an
  iterative boundary walk, tests now compare LeetCode's level-order output (`3b8a6767`).
- RemoveSubFolders' generator drew duplicate paths, which LC 1233 forbids (fixed by the agent).
- KthLargestElementInAStream asked for the kth of fewer than k elements (`62ab2943`).
- DesignLinkedList and DesignFrontMiddleBackQueue replayed only void operations and returned a
  constant and a count; their scripts now end with the reads LeetCode would use (`62ab2943`).
- DesignBrowserHistory's script stepped two pages back after every visit, which always landed on
  the home page and held the history at three pages, though its comment promised append growth.
  It now steps one page back, so the history grows a page per iteration and every Back lands on a
  different page; restoring the old step fails both of its pins (`22ae4d68`).
- 8 `ArmAgreement` entries, each with evidence: 5 unordered answers LeetCode leaves free, 3
  incomparable (a free tie-break, shared subtrees, any valid BST).

### Measured code is tested code — DONE

KthSmallestElementInABSTBenchmarks re-implemented both strategies (`af742e64`); FibonacciBenchmarks
duplicated FibonacciNumberBenchmarks, whose extra arm became a tested strategy (`cd71ef9e`). A scan
for benchmark classes calling no solution found no others (its 18 other hits split the call across
a line break).

### Sizes that can show scaling — DONE where the problem leaves room

Measured: 155 classes topped out at a size of 20 or less (the review's 156 includes BurstBalloons,
which became the worked example). BenchmarkDotNet's `[Params]` are per class, so each arm now
names its own sizes through `[ArgumentsSource]`; `[GlobalSetup]` builds one workload per size, and
the generic check compares the arms at the smallest size they share (`302ba4b5`, §17.7).

71 classes now run their fast arm past the slow one: 37 + 18 + 6 + 7 + 2 across `afec5457`,
`91e50a45`, `b937d793`, `d33a9029`, `b75fee8f`, `79a5a601`, `09136562`, `d9a5c0be` and `f8f3879a`.
Each fast arm stops at LeetCode's own bound, never past it - past it an `int` answer can overflow
and the arms agree on garbage - and every converted class finished a dry run. DetectSquares, for
one, runs its grouped map to a 38×38 lattice, the largest within LC 2013's 3,000 calls, against
the list scan's 10.

85 stay as they were, each with its reason in the class comment, for one of four reasons:
LeetCode's bound is at or a step past the current top size; every arm is exponential in the same
way, or the answer itself is (Subsets, Permutations, the Catalan-many trees of
AllPossibleFullBinaryTrees); no arm is asymptotically worse (the same search under two engines, a
cap set by the answer's `int` range); or the fast arm has no measurable room inside the bound.
LeetCode's bounds keep many converted arms under the brief's 1-100 ms target at their largest size.

The last three are done too.

- **LC 2713:** the batch DP runs to 316 × 316, the largest square inside LeetCode's 10^5 cells. It
  takes 10.7 ms there. The rescan stops at 100 × 100, where it takes 7.4 ms against 1.3 ms for the
  batch DP (`90efa6e6`).
- **LC 1632:** raising the sizes exposed a defect in the fast arm.
  - Every equal-value batch allocated a fresh DisjointSet over all rows and columns, plus a HashMap.
    On LeetCode's 500 × 500 that meant 1.17 GB and 205 ms. Allocation grew with the square of the
    side: 2.8 MB at 50, 57 MB at 150.
  - Now one DisjointSet over the sorted positions is allocated once. A batch joins each cell to
    the batch's previous cell in its row and in its column, so no component crosses batches and
    nothing is reset. Cost: 11.7 MB and 31 ms.
  - Two hand-worked tie cases pin the result. In one, two equal cells share no row or column but
    must share a rank through a third. In the other, two equal cells that are not connected must
    rank apart. Off by one at the batch boundary, the mutated arm fails a pinned row.
  - The relaxation baseline stops at 50 × 50, where it takes 41 ms (`99d2fbfc`).
- **LC 3530:** one forward pair in twenty now becomes an edge, so the memo arm's placed-node sets
  multiply with the node count. The memo arm runs to LeetCode's n = 22 and takes 41 ms there. The
  backtracking baseline stops at 8 (`b41b150f`).

LeetCode also allows LC 3530's edgeless DAG, whose 2^22 placed sets all pass through
`Memoizer`'s `Dictionary`. A dense memo for int states in [0, 2^n), with flat arrays as the cache,
was expected to cut both time and memory. The owner approved it, and `DenseMemoizer` now sits
beside `Memoizer`. Measured with BenchmarkDotNet (two short-job passes), it cut only memory at
LeetCode's n = 22:

- Edgeless DAG: 38 MB against 324 MB, in about the same time (716-735 ms against 778-818 ms).
  The time is the recurrence's branching and cache misses on 32 MB of results indexed by mask.
- The benchmark's sparse DAG: the same memory, and about 15% slower (50-52 ms against 43-45 ms).
- From 6 to 15 nodes, where the arrays stay small, it is 1.1-2.6 times faster.

So LC 3530 keeps its `Dictionary` arm and gains `MaxProfitByDenseBitmaskMemoization` as a third.
Its benchmark now runs both DAGs, so the memory trade shows up in BenchmarkDotNet.

### Tiny examples and timed rebuilds — DONE

A scan for arms timing a published example or building their input inside the timed region
flagged 84 classes (the review's ~20 and 66 arms).

- 22 timed LeetCode's own example - a five-node tree, "aab", a four-house street - and now draw
  seeded workloads at two or three sizes up to the problem's cap (`a3d08b3c`, `f50fd3a7`,
  `6f93a722`). Six needed a generator that keeps the problem's promise - a count that fits an
  `int`, an RPN expression with no division by zero, a WordSearch word whose last letter is off the
  board so both searches exhaust it - and each generator's test pins that promise. Their companions
  re-derive every pin from the construction or a brute force, not from an arm.
- 8 keep a fixed input because the problem fixes it - a 32-bit word, a 9×9 board - and now say so.
- 7 copied or rebuilt input they did not have to: they now copy into a buffer allocated in
  `[GlobalSetup]`, or clone a prebuilt tree in O(n) instead of re-inserting it (`8031d354`,
  `eb470577`).
- 23 keep the rebuild because the strategy relinks the nodes it is given - 21 linked-list classes,
  DeleteNodeInABST, FlattenAMultilevelDoublyLinkedList - and their comments now say it is timed on
  purpose and paid by every arm (`7d44a631`, `40b656ec`). Two comments that said both arms mutate
  were wrong and are fixed.
- The rest were not rebuilds: a `readonly record struct` wrapper, or a strategy's own precompute
  that the class charges on purpose.

### Every benchmark inside LeetCode's constraints — DONE

The owner's rule, now in §17.7 (`92387476`): a harness that runs past its problem's stated
constraints is a defect, because the benchmarks exist to make the solutions as fast as possible on
the inputs LeetCode actually poses. All 1,105 per-problem classes were checked against the
constraints cached with their problems - sizes, call and query counts, drawn value ranges, and
guarantees - by six agents on alphabetical slices, in 47 commits, most titled "Keep / Hold /
Bound … inside … LeetCode's bounds". 398 classes changed, 706 were already inside, and the last
one, EscapeALargeMaze, is below:

- Sizes past the bound: AddTwoNumbers ran 5,000 nodes against 100, OrderlyQueue 100,000 characters
  against 1,000, KthAncestorOfATreeNode a million queries against 5 · 10^4.
- Values outside the stated range: zero where LeetCode requires at least 1, `"word123"` tokens where
  only letters are allowed, node values and coordinates past their bounds.
- Broken guarantees: repeated edges where multi-edges are forbidden, duplicate values where they must
  be distinct, workloads with no unique answer where one is promised (TwoSum, GasStation,
  MostCommonWord now plant theirs), and answers past `int` (CombinationSumIV and DecodeWays, besides
  UniquePaths), where both arms overflow to the same wrong number and the arm check passes.
- Inside the bounds some fast arms can no longer show their asymptotic gap (OrderlyQueue,
  DesignLinkedList, FindGreatestCommonDivisorOfArray); each comment says so. Keeping the existing
  smallest size, so companion pins stayed valid, left a few close pairs (SortColors 200 and 300).
- Workloads that did not measure what their comments said, found along the way: ParsingABooleanExpression
  timed the one-character expression `t` at both depths, RegularExpressionMatching's pattern
  matched its own text so the recursion never searched, and FindInMountainArray's target sat at
  index 2 (`27eb4084`, `fd323eae`). Hamming chains handed LC 126/127 repeated words (`f250ac66`).

EscapeALargeMaze timed 500 and 2,000 boards, though LC 1036 always poses a 10^6 × 10^6 grid with at
most 200 blocked cells: its full-board flood-fill baseline could not run on 10^12 cells. The flood
fill is gone. The capped traversal is now the one arm, timed on LeetCode's own board with 50 and 200
blocked cells (`e525dca9`). FindElementsInAContaminatedBinaryTree's arms wrote recovered values into
the shared tree, so from the second invocation the input was no longer all -1. Each invocation now
recovers a fresh clone (`87dd9b9f`).

### Shared generators — DONE

258 inline `Enumerable.Range(0,n).Select(_ => r.Next(a,b)).ToArray()` draws - the review's count
exactly - now call `SeededDraws.Values`, making identical draws (`442eaccb`; the one-argument
`Next(max)` form was checked equal to `Next(0, max)` over 480,000 seeded draws). 131 of 152 fixtures
serve one class, which §17.7 now records as the intended shape - a problem's workload and its
promised property, tested in one place - rather than a failure to share. The one orphan,
`SuperstringWordWorkloads`, is gone.

### Registry harness — RETIRED (`527a541d`), resolving P1

"Don't generate the benchmark classes": finishing the registry meant generating 1,100 classes from
registrations that sized workloads in tier 4. It is gone; LeetCodeWireFormat and LeetCodeAnswers
survive in `Conventions/` (ARCHITECTURE §17.11).

### Categories — DONE (`67f48363`)

One hook, as the review said: `LibraryCategoryDiscoverer` files every benchmark under its folder and
every library namespace its class's arms reach (66 categories over 2,207 arms).

### Per-class boilerplate — DONE (`da0c03f5`)

`[MemoryDiagnoser]` (BenchmarkConfig adds it) and `using BenchmarkDotNet.Attributes` (now a global
using) removed from 1,111 files.

---

## Found along the way

- The weighted-adjacency node shape was written once per problem folder (`NetworkNode`, `CityNode`,
  `PointNode`, `SpecialRoadNode`, `AssignableEdgeNode`, `BranchNode`), each comment justifying
  itself against the others. Fixed in `ad8a353d`: 32 LeetCode graphs (17 weighted, 15 unweighted)
  now use the core `AdjacencyNode`/`WeightedAdjacencyNode`, kept by name through aliases.
- This session's new workloads and tree harnesses drew 50 nomos findings; all are fixed in code or
  waived in the ledger's existing form (`1cc9c535`). That pass found a gap in the nomos exemption
  P6 depends on: it listed `ArgumentsSource`, but that attribute sits on the arm, so the
  `<Arm>Sizes` sources it names still read as untested public members, and an anchored glob waived
  them. The exemption now follows `nameof(...)` to the provider (code-standards `f92ca52bd`, ledger
  X84), and the waiver is gone. On Benchmarks and Benchmarks.Tests the check still reports the same
  11 findings, and the 154 the waiver had absorbed are not reported at all.
- 19 waivers had outlived the code they excused - the example-tree constants and the deleted
  `PathSumExampleTree` - and three presumption waivers described an expression their file no
  longer has; CountPairsWithXorInARange's claimed every bit-trie node has both children, which a
  bit trie does not promise. Removed and rewritten (`34adab38`).
- UniquePaths timed an 18 × 18 grid whose count, 2,333,606,220, is past `int.MaxValue` and LC 62's
  promise, so both arms wrapped to the same wrong number and agreed on it; it stops at 17 now and
  pins both counts (`13761e7c`). That case led to the rule and the sweep in "Every benchmark inside
  LeetCode's constraints" above.
- DesignATextEditor's script walked the cursor back over every chunk it added, so every report was
  the empty window and its full answer told the arms apart only by length. Each chunk is now a
  distinct letter followed by four filler characters, and the cursor steps back over the filler
  only. So every report is a window of real text, and the companion pins the last ten windows
  from the construction (`f8d88385`).
- Solutions that answered a different problem. MaximumSubarrayXORWithBoundedRange took a
  `[low, high]` range where LC 3845 takes a spread bound k, and its tests pinned hand-made examples
  of the invented problem, so everything passed; it is rewritten against LeetCode's statement
  (`59b66a04`). An audit then ran every public strategy of 91 solutions - all 56 numbered 3700 and
  up, and every one whose tests held none of LeetCode's example inputs - on LeetCode's published
  examples:
  - LC 3847 solved a different game (a two-player LC 2593) and failed all three examples; rewritten
    (`5baa1f3b`).
  - LC 3841 answered a static-tree version with no updates, in a signature that cannot take
    LeetCode's input; rewritten to LeetCode's mixed update/query commands (`91260f0b`, `1dc17d5f`).
  - LC 713's log-sum strategy counted subarrays whose product equals k, by rounding; replaced by an
    exact sliding window (`4977e421`).
  - LC 304 requires `sumRegion` in O(1) and neither strategy met it; a prefix-sum table joins them
    (`65a4178e`).
  - 18 correct solutions' tests left out some or all of LeetCode's examples; they state them now
    (`0e24bf42`, `3a533a55`).

  The other solutions were screened only by whether their tests contain a published example's
  numbers. That screen could not judge 334 of them: their examples carry fewer than three numbers,
  or no fixture was matched. Those 334 were audited the same way, in three parts. So every one of
  the 1,105 solutions has now either run on LeetCode's published examples or has tests that state
  them. The second audit found:
  - LC 2408 DesignSQL answered an older version of the problem, in which every call is valid. Its
    tests pinned that version's example as LeetCode's. It is rewritten to the current statement:
    refused inserts, `<null>` cells and `exp` (`56da46be`).
  - Three strategies that could not meet the problem as posed:
    - LC 43 multiplied through a `long`, which cannot hold its 200-digit operands; it now sums
      columns (`2e058eff`).
    - LC 470's second strategy folded one `Rand7()` draw by ten, so it could only return 1..7.
      It is now LeetCode's follow-up: rejection sampling that carries a rejected draw's leftover
      randomness into the next round (`02e65fb2`).
    - LC 1483 copied every node's root path, about 5 GB at LeetCode's limit; it now uses a
      binary-lifting table of about 3.2 MB (`fd8fa425`).
  - Five that broke a rule the statement sets:
    - LC 7 held its reversal in a `long`, which the statement forbids (`954d2adb`).
    - LC 69 called `Math.Sqrt`; it now uses integer Newton's method (`f3796508`).
    - LC 371 used `+`; it now uses a ripple-carry adder (`e836dc0d`).
    - LC 1510's memoized recursion overflowed the stack at n = 10^4, against LeetCode's 10^5; it
      is now a bottom-up table (`ac648532`).
    - LC 336 requires O(sum of words[i].length), and no arm met it; it now has a reversed-word
      trie (`1ddf4e19`).
  - 26 tests stated some of LeetCode's examples and not others (`6b339ee7`). Four tests held an
    any-answer problem to one answer; they now assert what LeetCode accepts (`a14bda79`).
  - LC 3943's own header said neither strategy was optimal at LeetCode's limits. A square-root
    decomposition, kept in the problem folder because the core trees aggregate by index, not by
    value, now runs to its 5 · 10^4 (`1730399b`).
- That rewrite was the third private copy of one technique: a `BitTrie` plus a `HashMap` of live
  counts per node, so values can be retired from a trie that has no Remove (CountPairsWithXorInARange
  and MaximumGeneticDifferenceQuery were the others). The LC 3841 rewrite found the same for trees:
  a pre-order with subtree ranges was hand-written in it, in ShortestPathInAWeightedTree and in
  KthSmallestPathXORSum. The core `LowestCommonAncestor.Find` is O(n) per query and recursive.
  Both are now core types, each beside the type it differs from:
  - **`CountedBitTrie`** (since `9013b12b` `PooledCountedBitTrie`, the XOR multiset's strategy)
    holds a multiset with removal. It keeps a count in every node, in flat arrays.
    - It is a type of its own because `BitTrie`'s four insert-only users would otherwise pay for
      counts they never read. It has no witness, for §13.9's reasons.
    - Measured beside the alternatives: a HashMap of counts was 5-10x slower than counts in the
      node, and array nodes beat class nodes by 15-40% from 2,000 values up.
    - All three solutions moved onto it and run 3-15x faster, allocating less (`6b675cb4`,
      `3012d2d1`, `14090679`, `b64b6e8c`).
  - **`PreOrderTour`** lays out a `RootedTreeNode` tree. Every subtree is one range of positions,
    and the walk is iterative.
    - `PreOrderLowestCommonAncestor` answers from it with one range minimum over parent
      positions: O(n) to prepare, O(log n) per query, no recursion.
    - LC 3841, 3515 and 3590 moved onto it with no arm measurably slower (`e2af1827`, `e7674dea`,
      `7ac821a1`, `adc2b24e`).
    - The LCA sits beside the tour, not in `Algorithms/Ancestry`, because it is hardwired to one
      concrete type (§13.5, `b26afb45`).

  Two smaller follow-ups, both done:
  - Rooting an undirected edge list (BFS to a parent array) was hand-written in LC 3515,
    MaximumPointsAfterCollectingCoins and ToggleTree. Each kept something different beside the
    parent: nothing, the edge's weight, or the edge's index. The core `EdgeListTree` returns the
    parent and the index of the joining edge, which covers all three, and all three use it now.
  - MaximumStrongPairXORII's comment ruled out a sliding window because `BitTrie` has no Remove.
    It now has a third strategy, `MaximumStrongPairXorBySlidingWindow`, over `CountedBitTrie`: one
    window of partners that grows on the right and drops values off the left. Over two passes it
    beats the bucket strategy, at 93 µs against 179-187 µs on 500 values and 4.0-4.1 ms against
    6.0 ms on 20,000, and allocates 40-60% less.
- On long words, LC 336's trie arm spends most of its time allocating each `LowercaseTrieNode`'s
  26-slot child array up front. Two sparser layouts were measured on 2026-11-02, outside the tree
  on `710a862b`, over two BenchmarkDotNet passes:
  - Packed: a 26-bit occupancy mask plus an array holding only the children present, in letter
    order, indexed by popcount.
    - LC 336 at 400 to 5,000 words of length 300: 2.2 to 5 times faster, with 3.4 times less
      allocation. At 2,000 words it went from 94 ms to 15.5 ms, and full gen-2 collections fell
      from 1.6 to 0.25 per call.
    - Every other trie user that builds its trie: 25-68% faster, with 3 to 4.4 times less
      allocation.
    - StreamOfCharacters, which only walks its trie: 52-70% slower.
  - Lazy: the 26-slot array is allocated on the first child. It saved almost nothing on LC 336,
    whose long random words make chains of single children rather than leaves.

  Owner ruling, 2026-11-02: the children layout becomes a witness on the generalized alphabet
  trie, with a dense preset (today's slot array) and a packed preset, and each adopter picks one
  by measurement. A packed node cannot take `Children[i] ??= child`, so the four production sites
  that do this move to a get-or-add call. Done: `AlphabetTrie<TAlphabet, TLayout, TValue>` replaces
  `LowercaseTrie`, with `DenseTrieLayout` and `PackedTrieLayout`; LC 1032 names dense and the other
  twelve adopters packed (ARCHITECTURE §13.8). It has since become the one trie's
  `AlphabetSlots<TAlphabet, TLayout, TValue>` store, `Trie<AlphabetSlots<...>, TValue>`.

  Since `fa7daad7` the benchmark's sizes are per arm: the brute force stops at 2,000 words, where a
  call at 300 letters takes 0.3 s against 2.2 s at 5,000, and the complement lookup and the trie
  run on to LeetCode's 5,000.
- `DSAExperimentation.Benchmarks/baseline.tsv` (`042cdaef`) predates seven fold, reduce and
  traversal commits (`b2d7514c` through `d57a8a57`), after which the tree-fold StrategySwaps arms run
  13-17% faster, so it is stale in the faster direction: a slowdown back to the old speed would pass. Open: re-record it with
  `baseline record --filter "*StrategySwaps*"` on a machine doing nothing else - not done on
  2026-10-03 because another repository's test run held about 2.6 cores.
- The constraint sweep emptied 25 waivers and created 19 duplicate-constant groups; the ledger now
  matches the tree, checked by running each check with its waivers stripped (`e57be372`).
  `check-duplicate-constant` has no live finding and no unused waiver. That still holds after this
  round's merges.
  - Four waivers lost their code and are gone (`14d6c21d`, `6cafeac2`).
  - Three reasons that named old arms or file counts are rewritten (`ff867068`, `14d6c21d`).
  - One new coincidence is waived: `NoPosition = -1` in two unrelated solutions (`99d2fbfc`).
  - One shared fact is no longer a second constant: LC 2408 numbers ids from 1, and its benchmark
    now reads `FirstId` from the solution (`60ad74f3`).

  Stripped of their waivers, the duplicate-constant, presumption, boolean-predicate and
  transposable-parameters checks leave no waiver unused.

---

## Earlier items

- **P0, documentation truth — DONE.** §17.10 says the migration is complete (`527a541d`), §18.5
  describes the architecture tests that exist, §17.6 lists the Domain tier's three folders and
  `standards.json` names the catalog's network client (`a0af7a6f`), §13 is in order (`f032a29e`).
  The two pre-migration "777" figures are gone too: the responsibility-extraction waiver is now
  described by its real path and its measured reach, 196 of 1,105 solution files.
- **P1, registry harness — RETIRED** (`527a541d`), above.
- **P2, the named core waivers — DONE**, above.
- **P3, measurable benchmarking — DONE.** Its one open item, `[BenchmarkCategory]`, is the
  category discoverer above.
- **P4, scope gaps — DONE.** Its follow-on (registrations for six newly armed problems) is moot:
  the registry is gone and `LeetCodeStrategyCoverageTests` covers every solution.
- **P5, hygiene — DONE.** Neither `BenchmarkDotNet.Artifacts/` is tracked (both are ignored), and
  `LeetCodeCatalog` lives in `DSAExperimentation.LeetCode.Solutions.Tests` (§17.6a). The `InternalsVisibleTo`
  lists (3, 3 and 1 entries) stay hand-written, by decision. The core's three are its test projects
  alone, since `149fa5db` (§17.6a).
  - Each entry names a project that really consumes the declaring one's internals.
  - A project cannot discover at build time who references it.
  - A `DSAExperimentation.*` wildcard would also grant the solution tier's internals to
    `DSAExperimentation.Tests`, which is kept unable to reach them.
- **P6, the companion tree — DONE.** The nomos exemption for BenchmarkDotNet entry points is
  committed in `code-standards` (`f92ca52bd`, ledger X84). An arm, a lifecycle hook, and the
  provider an `[ArgumentsSource(nameof(...))]` names are runner entry points there, so committed
  nomos no longer reports the arms that no companion test names as uncovered. The companions
  themselves now hold only what §17.9 says they are for: every rebuild check, every arm-against-arm comparison and every copy of
  one expected value asserted per arm that `BenchmarkArmsTests` already implies was removed
  (1,438 test methods down to 565; 9 files deleted). A repeat call on one harness, which
  BenchmarkDotNet makes on every iteration, is now a generic theory too
  (`Arms_SameHarnessCalledAgain_AnswerTheSameAgain`). It found two benchmarks timing a workload
  their first call had used up, and both are fixed: ImplementRand10UsingRand7 shared one seeded
  generator across calls, and MaximizeCountOfDistinctPrimesAfterSplit applied its queries to the
  array in place. The companions' hand-written repeat calls went with it (6 more methods and 3 more
  files deleted, and a repeat-call assertion dropped from 21 more tests). The 17 `…_AgreesWith…`
  methods left compare arms at a size the generic check never builds, in an order an unordered
  class's generic check ignores, or on one harness shared between two arms.

---

## What is healthy

Not everything here is debt, and the worklist should not obscure that:

- The tier order is enforced by tests that read the repo as text — `Architecture/LayeringTests.cs`,
  `Tier5WitnessTests.cs`, `RepositoryFiles.cs` — not by prose.
- Corpus coverage is complete: every one of the 1,105 solutions has a test class, and
  `LeetCodeStrategyCoverageTests` requires a named test method for every strategy and every
  input-preparation helper it exposes. Every solution has also either run on LeetCode's published
  examples or has tests that state them.
- Every `[Benchmark]` arm is run and compared with its baseline by `BenchmarkArmsTests`, which
  asserts by reflection that the arms agree on the full answer and that the workload and answers
  rebuild identically, at the smallest size the arms share.
- The benchmark test project is doing real work — it caught the fact that a harness whose
  arms disagree is timing two different problems.
