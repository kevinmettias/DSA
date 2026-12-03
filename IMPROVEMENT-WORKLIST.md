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
    test). Open for the owner: LC 2528, 3515 and 3943 read single points only, so a range-add,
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
  the most general form of the Mechanisms (Cache, ExpiringSet, SmallestFreeAllocator), Life on any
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
  repository (`~/.claude/tools/dotnet-gate`, in place or in a temporary git worktree).
  - Phase 0, correctness and measurement integrity: six items, a commit each, specified for the
    implementation phase under "L12 phase 0: work items" below.
    - P0.1 per-strategy reach: adding a slower strategy cannot reduce another strategy's coverage;
    - P0.2 per-strategy input rewriting: every call gets the input state it needs, with no needless
      copy;
    - P0.3 verification reporting: each case judged, differential, execution-only, skipped (with its
      reason) or failed, and a strategy excused from a named test only when the catalog judged it;
    - P0.4 baselines per comparison: stable, and independent of declaration order;
    - P0.5 benchmark scopes: each report says which preparation, validation, execution and output
      costs it includes;
    - P0.6 what a measurement records: workload identity, runtime and machine, and a difference inside
      the A/A's variability reported as inconclusive.
  - Phase 1, the initial concept index; phase 2, the additive graph contract redesign; phase 3,
    binary-tree specialization experiments, whose contract suites state their laws and metamorphic
    properties (§21.5); phase 4, LC 104 on them; phase 5, library experiment declarations and their
    generation (their format left open until phase 3); phase 6, alternative reductions and stateful
    problems, with the design questions' hand-written replays moved onto the catalog's call scripts;
    phase 7, the other families. Also: an interview export that inlines shared facts, and is itself
    tested (§21.3). Phases 1 to 7 are specified like phase 0 before each starts.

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
says something the item did not expect.

Rules for every item:

- **Gate**: `dotnet-gate -repo F:/repos/DSA -paths <file> [-replacements <json>] -logs F:/build/<item>/gate`
  (`~/.claude/tools/dotnet-gate`): HEAD plus exactly the change, every test project, PASS. In place
  when the tree holds only the change, else a temporary git worktree; re-gate after any edit.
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
  the A/A's variability is inconclusive. Remove the worktrees afterwards.
- **Scratch** goes under `F:/build/<item>/` and is deleted when the item lands. A probe written to
  measure something is never committed.

- **P0.1 Per-strategy reach.** `LeetCodeQuestionAttribute.Reach` limits every strategy of a question
  to the cases its slowest strategy finishes, so one slow strategy cuts every other strategy's
  correctness coverage (125 questions carry one).
  - Change: a `LeetCodeReachAttribute(Type reach)` in `DSAExperimentation.LeetCode`, on one overload
    of a strategy's name (the one the catalog binds), naming a reach type whose `IsWithin` takes that
    overload's inputs; at most one per strategy, a second refused by name. `Reach` leaves
    `LeetCodeQuestionAttribute`. A strategy's own correctness run (`CatalogStrategy.Columns`, so
    `CatalogCaseTests`) applies only its own reach. `CatalogColumns.For(solution, types)`, which every
    generated arm calls, keeps its signature and means the comparison: the cases within the reach of
    every strategy of the solution, each reach evaluated over its own strategy's inputs, so every
    compared arm still answers the same cases.
  - Migration, measured: each of the 125 reaches moves onto exactly the strategies that need it. A
    strategy needs its question's reach when, on any case the reach excludes, it runs longer than
    250 ms in the Debug build the tests run, overflows the stack or throws; otherwise it gets none.
    Measure with a probe that runs one question per process (a stack overflow ends a process), each
    excluded case on a thread of 1 MB stack with a 2 s abandon deadline, judging every answer with
    `CatalogJudge`. The harness is internal to its test projects, so the probe is a temporary test in
    `DSAExperimentation.LeetCode.Solutions.Tests`, run with a filter and an environment variable naming
    the question, one `dotnet test` per question; never widen the harness's visibility for it. A strategy that answers an excluded case wrongly keeps the reach, and the commit
    and this ledger name the case: that is a finding, never a reason to tighten a bound. When no
    strategy of a question needs its reach any more, the slowest one keeps it, so the generated
    comparison's workload does not change in this item, and the commit lists the question with its
    measured times; widening such a comparison is a separate decision.
  - Territory: `DSAExperimentation.LeetCode/LeetCodeQuestionAttribute.cs` and a new
    `LeetCodeReachAttribute.cs` beside it; `DSAExperimentation.LeetCode.Harness/CatalogColumns.cs`
    and `CatalogStrategy.cs`; `DSAExperimentation.LeetCode.Harness.Tests/**`; in the 125 solution
    files, the attribute line and the new reach lines only; comments in the reach types that say they
    limit every strategy; §17.13's paragraph on reaches; this item.
  - Done when: no solution sets `Reach =`; each `[LeetCodeReach(...)]` sits on a strategy the probe
    measured slow, and the commit lists every question with its slow and freed strategies; harness
    tests show (1) a strategy with no reach answers cases beyond another strategy's reach, (2) the
    comparison drops a case beyond any strategy's reach, (3) a strategy's own run drops cases beyond
    its own reach, (4) adding a second, reach-limited strategy leaves the first strategy's own case
    list identical, (5) two reaches on one strategy are refused; for every one of the 125 questions
    the comparison's case set equals the old question reach's set, checked by a probe and stated in
    the commit; the Solutions.Tests run time before and after is in the commit message; gate PASS;
    lint clean.
  - Must not: keep a question-level reach for compatibility or as a default for all strategies;
    change any reach type's bound or `IsWithin`; measure in Release or loosen the 250 ms rule;
    add a reach to hide a wrong answer; touch the generated benchmark writers for this item; commit
    the probe.
  - Proof: with (4) in place, putting the reach back on the fast strategy of one migrated question
    must fail a test or the commit's comparison check, then be restored byte for byte.

- **P0.2 Per-strategy input rewriting.** `RewritesInput` makes the generated benchmark copy every
  arm's inputs before each iteration when perhaps one strategy of the question rewrites them
  (36 questions set it).
  - Change: a `RewritesInputAttribute` on one overload of the strategies that rewrite their inputs,
    replacing the question flag. The generator copies an arm's inputs (its `[IterationSetup(Target =
    ...)]`) only for an arm whose strategy carries it, or for every arm of a question answered in place
    (`AnswersInPlace` stays on the question: it is the problem's shape). The class keeps
    `[InvocationCount(CopiesPerIteration, 1)]` when any arm copies, since BenchmarkDotNet sets it per
    class. A new permanent check in `CatalogCaseTests`: a strategy that neither carries the attribute
    nor answers in place leaves every input as it was read (compared by `AnswerNotation`), and a
    failure names the strategy, the case and the input.
  - Migration, measured: for the 36 questions, run each strategy on every case and compare each input
    before and after; a strategy that changed one carries the attribute, one that never did does not.
    The probe is a temporary test in `DSAExperimentation.LeetCode.Solutions.Tests`, as P0.1's is.
  - Territory: `DSAExperimentation.LeetCode/LeetCodeQuestionAttribute.cs` and a new attribute file
    beside it; `DSAExperimentation.Benchmarks.Generators/CatalogBenchmarkGenerator.cs`,
    `CatalogBenchmarkWriter.cs`, `CatalogScriptWriter.cs`, `StrategyShape.cs`, `ScriptShape.cs`;
    `DSAExperimentation.Benchmarks.Tests/Generators/**`; `DSAExperimentation.LeetCode.Harness/**`;
    `DSAExperimentation.LeetCode.Solutions.Tests/CatalogCaseTests.cs`; the 36 solution files' attribute
    lines and new attribute lines only; §17.13's paragraph on copying; this item.
  - Done when: no solution sets `RewritesInput =`; the attribute sits on exactly the strategies
    measured to rewrite; a generator test shows a class with one rewriting and one plain arm emits an
    `[IterationSetup]` for the rewriting arm alone; the input check passes for every strategy; the
    Solutions.Tests time before and after is in the commit (if the check adds more than 20 s, it
    compares the first 20 cases of each strategy and says so); the timed loop of every arm is
    unchanged; gate PASS; lint clean.
  - Must not: mark every strategy of a question to be safe; copy inside the timed loop; stop copying
    for in-place questions; change `CopiesPerIteration`.
  - Proof: removing the attribute from one strategy measured to rewrite must fail the input check.

- **P0.3 Verification reporting.** `CatalogJudge` skips a case with no recorded output, and nothing
  says how much of a strategy's run was judged; `LeetCodeStrategyCoverageTests` exempts a strategy
  from a named test because the catalog runs it, whatever the run proved.
  - Change: a verdict per strategy per case, computed in the harness: **judged** (a recorded output or
    an answer check accepted it), **differential** (no oracle, and it agrees with every other strategy
    of the solution by the order rule; computed only for cases with no recorded output, so other
    strategies run only there), **execution-only** (no oracle and no second strategy), **skipped**
    with its reason (the promise, or the strategy's reach after P0.1) and **failed** (refused,
    disagreed or threw). `CatalogCaseTests` fails on any failed case and writes each strategy's counts
    to its test output. A catalog strategy is exempt from a named test in
    `LeetCodeStrategyCoverageTests` only when at least one of its cases is judged.
  - Territory: `DSAExperimentation.LeetCode.Harness/**` (a new verdict type beside `CatalogJudge`),
    `DSAExperimentation.LeetCode.Harness.Tests/**`,
    `DSAExperimentation.LeetCode.Solutions.Tests/CatalogCaseTests.cs` and
    `LeetCodeStrategyCoverageTests.cs`, §17.13 and §18's paragraphs on what the catalog checks, this
    item.
  - Done when: every case of every enrolled strategy lands in exactly one class, and a test holds the
    counts to the case total; harness tests cover each class with a probe solution; the commit gives
    the corpus's totals per class; any strategy the new coverage rule leaves needing a named test is
    listed in the commit and given one, or the item stops and reports when there are more than ten;
    gate PASS; lint clean.
  - Must not: count agreement as judged; count a case no strategy could judge as passed; drop the
    per-strategy rows; change any recorded output or answer check.
  - Proof: a strategy made to answer one unjudged case differently must turn that case from
    differential to failed.

- **P0.4 Baselines per comparison.** A generated class makes the solution's first-declared strategy
  its baseline, so reordering two methods changes every ratio its benchmark reports.
  - Change: a `CatalogBaselineAttribute(Type solution, string strategy)` the Benchmarks project
    applies at assembly level, one per generated comparison of two or more arms, in one file
    (`DSAExperimentation.Benchmarks/Catalog/CatalogBaselines.cs`): the baseline is a measurement
    decision and stays in the benchmark tier (§17.7). The table is seeded with each solution's current
    first-declared strategy, so no baseline changes. The generator reads it; a comparison of two or
    more arms with no entry, or an entry naming no arm, is a generator error beside DSACAT001.
    Hand-written benchmark classes keep their own `Baseline = true` marks.
  - Territory: `DSAExperimentation.Benchmarks/Catalog/**`, `DSAExperimentation.Benchmarks.Generators/**`,
    `DSAExperimentation.Benchmarks.Tests/Generators/**`, §17.13's paragraph on the baseline, this item.
  - Done when: every generated class's baseline equals its first-declared strategy at the commit
    before (a test or probe states it); a generator test shows swapping two strategies' declaration
    order leaves the baseline in place; the missing-entry and wrong-entry errors each have a test;
    gate PASS; lint clean.
  - Must not: derive the baseline from declaration order, a role or a name pattern; put it on
    `LeetCodeQuestionAttribute` or on a strategy; change any current baseline.
  - Proof: deleting one table entry must fail the build with the new error.

- **P0.5 Benchmark scopes.** Nothing states which costs a benchmark times. The difference decided the
  Online Stock Span regression of 2026-11-07, whose baseline silently began timing the streaming
  object (`b3a180f7`).
  - Change: a scope vocabulary in the Benchmarks project, flags over **preparation** (building the
    strategy's own structures from its inputs), **validation**, **execution** and **output** (writing
    the answer in its returned form), with notation parsing and workload generation always outside;
    a `Scope` column in every report. Generated classes state theirs (preparation, execution and
    output: the strategy is called with LeetCode's inputs, read in `[GlobalSetup]`). The 19
    `StrategySwaps` classes are labeled by hand. The 1,105 hand-written problem classes are classified
    at build time from what each arm calls (a strategy's LeetCode-shaped overload: preparation,
    execution, output; an overload or nested algorithm taking structures built in `[GlobalSetup]`:
    execution and output; a factory with calls replayed on its object: preparation, execution and
    output over the object's lifetime), and an arm the classifier cannot place carries an explicit
    attribute. A test lists any arm with no scope.
  - Territory: `DSAExperimentation.Benchmarks/**` (columns, the attribute and any explicit labels),
    `DSAExperimentation.Benchmarks.Generators/**`, `DSAExperimentation.Benchmarks.Tests/**`, §17.7 and
    §17.13's paragraphs on what a benchmark times, this item.
  - Done when: every benchmark arm in the project reports a scope; the classifier's counts per scope
    and the explicitly labeled arms are in the commit; one hand-written arm of each kind is tested;
    gate PASS; lint clean. If more than 100 arms need explicit labels, stop and report before
    labeling them.
  - Must not: change what any arm times; guess a scope the classifier cannot establish; drop the
    column from a report.
  - Proof: re-pointing one classified arm at a prepared overload must change its reported scope.

- **P0.6 What a measurement records.** §21.5 asks every performance claim for workload identity,
  runtime and machine, variability and an A/A judgment, and `bdn-ab` judges a change only against
  the run's own error.
  - Change: `bdn-ab report` (`~/.claude/tools/bdn-ab`, Go) takes an A/A run (`-aa <dir>`) and marks a
    row **inconclusive** when its change lies within the A/A's change for the same class, parameters
    and arm (or that class's widest A/A change when the arm is missing there). It prints the runtime,
    SDK, OS and CPU from BenchmarkDotNet's log header once per report, and the `Scope` column when
    present. A `Workload` column in the Benchmarks project names a generated class's catalog snapshot
    (question, case count and a hash of the cases' inputs) and a hand-written class's parameters and
    seed constants.
  - Territory: `~/.claude/tools/bdn-ab/**` (its README included), `DSAExperimentation.Benchmarks/**`
    (the column), `DSAExperimentation.Benchmarks.Tests/**`, §21.5 if a detail changes, this item.
  - Done when: `bdn-ab` tests cover inconclusive, conclusive and arm-missing rows and the environment
    block; an A/A run of three classes reports every row inconclusive; the `Workload` column shows on a
    generated and a hand-written class; gate PASS; lint clean (the Go tool: `go vet`, `go test`).
  - Must not: call a row a regression or an improvement when it is inconclusive; hide the run's own
    error column; change any benchmark's workload.
  - Proof: an A/A directory whose recorded change is shrunk below a row's change must flip that row
    from inconclusive to conclusive.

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
