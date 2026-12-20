# DSA improvement worklist

Prioritised from three read-only surveys of this repository (2026-10-01), then re-cut on
2026-10-03 against an external review of the testing and benchmarking layers. Every figure below
was measured on the tree, and where the review's count and the measurement differ, both are given.
Items are closed by the commits they name; what is still open says so.
The closed phase 0 to 4 ledgers and the loop-decision history are in
[IMPROVEMENT-WORKLIST-HISTORY.md](IMPROVEMENT-WORKLIST-HISTORY.md).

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
    The hexagonal lattice is done (`9556b18e4`, ARCHITECTURE §17.10): `HexStep` in the library, its six
    neighbors, and hexagonal boards as a `GridRegion` under them, Life's among them. Z^n is done
    (`d77201f63`, ARCHITECTURE §17.10): its vectors, boxes bounded or toroidal, and Moore's and von
    Neumann's neighborhoods of any range; and Life on Z^n, as Larger than Life (`b27ef1c34`,
    ARCHITECTURE §17.10); and the triangular grid, no lattice but a grid of up and down triangles with
    their edge and vertex neighbors (`f375aeaaa`), and Life on it, the box and diamond as distances
    across vertices and edges (2026-12-07, ARCHITECTURE §17.10). B9 is done.
  - O8 below is this plan's open question.
- **L3. The games program.** 2026-11-02: "we should also include, go, checkers, connect 4, dominos,
  quatro, pentago, hex, reversi, five in a row, and other popular games that are a matter of logic,
  combinatorics, geometry, information or abstract strategy. also other games that arent purely
  logical or mathematical, but highly so, like rubik cube, tetris, etc. and like always generalized
  them as much as possible and make use of composition, generics and functional design." Planned
  with L5 and approved on 2026-11-05: the two interleave, games with no LeetCode problem get strong
  play of their own beyond the generic solvers, and game states are functional unless measured
  slower than make/unmake. The plan folds in L2's B3, B4 and B9.
  - **Direction (owner, 2026-12-07, after the review of cc92615f): change the emphasis, not the
    scope.** Game models continue; the priority moves from adding games to finding the computation
    beneath them - connectivity, constraint propagation and incremental state (Go, Hex,
    Minesweeper); symmetry, group actions and canonical forms (the cube, permutation puzzles);
    neighborhood operators, synchronous evaluation and locality (Life, cellular automata); reversible
    transitions, search and state representation (chess, draughts, Reversi); spatial indexing,
    transformations and occupancy (Tetris, polyforms); information reduction and candidate
    elimination (Mastermind); algebraic systems, optimization and decomposition (Lights Out). Add a
    domain when it brings a new mathematical rule, computational requirement or specialization
    opportunity. A second consumer is useful evidence for extracting a computation, not a
    requirement when the computation already has an independently meaningful general form
    (Minesweeper's counting was extracted on that ground). A session building models reads this
    first; the other DSA session (dsa-26) was no longer running to be told directly.
  - Foundations first. Done (`0b7cf7f0`): the game contract (Domain/Mathematics/GameTheory),
    memoized negamax and Sprague-Grundy (Algorithms/Search/GameSearch), with Nim Game, Stone Game III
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
    their strong play, `9dee5e01` and `a032d25f`; Pentago's rules are done, `f765df813`, its strong
    play open; Quarto's rules are done, `326ad294c`, its strong play open),
    capture (Go, Reversi, checkers; Reversi is done, `f4a8d4b38`, 4x4 solved and larger
    boards' strong play open; Go's rules are done, `9cb21344b`, its strong play open; checkers'
    rules are done, `c0cfd3968`, English and international draughts as presets,
    other rule sets' choices, boards past 64 dark squares and strong play open), connection (Hex, on union-find), dominoes, Tetris (its well done
    `73cbae0f5`; wall kicks and play open), the Rubik cube
    n × n × n (done `599cdd452`, with Schreier-Sims; the 2x2x2 solved optimally, 2026-12-07,
    ARCHITECTURE §17.10, God's number 11; solving larger cubes open), Nim,
    Mastermind, Minesweeper and Lights Out. Nim is done as the octal games
    (`bf9a8a60f`, ARCHITECTURE §17.10): the take-and-break codes with Nim, Kayles and Dawson's Kayles
    as presets, their Grundy tables, strong play under normal play, and Bouton's closed forms for
    Nim under normal and misere play. The hexadecimal games and Grundy's game, which a code of octal
    digits cannot state, are done as take-and-break games (2026-12-07, ARCHITECTURE §17.10), and
    misere play of octal games beyond Nim, which has no closed form, is searched exactly over whole
    positions (2026-12-07, ARCHITECTURE §17.10). The octal games are done.
    Lights Out is done (`146209bd9`, ARCHITECTURE §17.10): any number of light states and any press
    patterns, grid neighborhoods wrapping or not and Merlin's magic square among them, a board's
    solution as a linear system, and `Algorithms/LinearAlgebra` solving linear systems modulo a
    prime. The fewest presses are done (`1ff0c4e0d`, ARCHITECTURE §17.10), the least sum over the
    null space's combinations, and so are composite numbers of states (`76473f1ce`, ARCHITECTURE
    §17.10), by the Smith normal form's moves. Mastermind is done as code breaking (`dea68e9f6`,
    ARCHITECTURE §17.10): code spaces with Mastermind, Super Mastermind and Bulls and Cows as
    presets, black-and-white and black-only answers, Knuth's minimax and the first consistent guess,
    held to Knuth's published distribution. Open: strategies beyond Knuth's (the expected-size and
    most-parts rules, an optimal average of 4.34 by Koyama and Lai), and LC 843 reading
    `ExactMatches`, a solution change to measure. Hex is done (`483a2378e`, ARCHITECTURE §17.10): the
    rhombus on B9's hexagonal lattice, connection by union-find, and the game for a generic solver,
    held to the Hex theorem and the small boards' first-player wins. Open: strong play on larger
    boards (virtual connections, H-search). Minesweeper is done (`9dc3a0c49`, ARCHITECTURE §17.10):
    the rules on any lattice board and neighborhood, Windows' levels, and exact inference of certain
    mines and safe cells by backtracking over the frontier. With the mine total, every layout is
    counted, each cell's exact chance and the cells the mines left decide (`391c68623`, ARCHITECTURE
    §17.10), each independent part of the frontier searched apart (2026-12-07, ARCHITECTURE §17.10).
    Dominoes wait on the owner: a double-n set forms one
    ring exactly when n is even, an Eulerian circuit, and building it would be the first algorithm
    needing edge identity, which is program A's question.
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
    its configuration over a text, its queries at 1,000 letters 5-16% faster. A compressed word
    trie (a radix tree) — DONE (`5971189ab`): `RadixTrie<TValue>` implements `IPrefixMap` with
    edge-label compression and edge splits on insert, declared as `PrefixMapConfigurations.RadixTrie`
    and configured in the prefix-trie specialization matrix. Open for the owner: a slot store for
    the suffix tree, and a lazy store for its leaves' empty maps;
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
  Sudoku's names; the compass rose of any number of points, with 4, 8, 16 and 32 as presets
  (`b7c73bcc7`, ARCHITECTURE §17.10); Java package names as a path notation (`87553e1b3`); Life on
  any square-lattice neighborhood of up to eight steps and a bounded or toroidal edge (`754af6576`,
  ARCHITECTURE §17.10), and on the hexagonal lattice with B9 (`9556b18e4`). Left: the most general
  form of the Mechanisms (Cache, ExpiringSet, SmallestFreeAllocator; its axes and the limits found
  on 2026-12-02 are in L12's recorded objectives and D12-D14), and LC 497 adopting
  PrefixSumSampler. Life on neighborhoods beyond eight steps is done as Larger than Life, in Golly's
  notation and on Z^n (`b27ef1c34`, ARCHITECTURE §17.10).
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
  over flat dancing links (`Algorithms/Search/ExactCover`), the problem and its rule in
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
  (`DSAExperimentation/Algorithms/Graphs/Folding/ZipFoldAlgebra.cs`, `childrenA` and `childrenB`), the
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
- **D12.** `ExpiringSet` (`DSAExperimentation/Mechanisms/Timed/ExpiringSet.cs`), found by a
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
  (`DSAExperimentation/Mechanisms/Allocation/SmallestFreeAllocator.cs`) has no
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
  construction that ensures it, or a contract test over what each caller builds. `RootedTreeNode`'s
  public `Children` list puts `RootedTreeTopology` in the same position for a hand-built tree (found
  2026-12-06 classifying each witness's realization, ARCHITECTURE.md §21.7); its comment now says so,
  and the same decision covers both.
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

### L12 phases 0 to 4: work items, measurements and audits — MOVED

The closed phase 0 to 4 ledgers, measurements and audits, and the loop-decision record, are
history; they are in [IMPROVEMENT-WORKLIST-HISTORY.md](IMPROVEMENT-WORKLIST-HISTORY.md) with
their headings unchanged.

### L12 phase 5: work items (written 2026-12-09; specified, not authorized)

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
    `TreeFoldRecursion` to `Algorithms/Graphs/Dags/Trees/Folding/` beside `TreeFold`;
    `IBinaryOrderStrategy` and `InOrderSlotReduceOrder` to `Algorithms/Graphs/Dags/Trees/Reducing/`;
    `LevelGroupedBreadthFirstTraversal` to `Algorithms/Graphs/Dags/Trees/Traversal/BreadthFirst/`;
    `Algorithms/Graphs/Dags/TopologicalSort/` (the sort and its ready frontiers) to
    `Algorithms/Graphs/TopologicalSort/`. Namespaces follow the folders (§13.1); the moved types'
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
  `DSAExperimentation.Tests/Architecture/` judges the 48 types under `Algorithms/Graphs/` whose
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
  - Change: a test over every type under `Algorithms/Graphs/` that reads the topology tier each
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
  `IndexRangeChildren` (`DataStructures/Graphs/`, a computed run - no existing view served: `OffsetChildren`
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
      topology, so it lives in `DataStructures/Graphs/` by the standing rule (§13), unless one of the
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
  `CheckedMinPlus<Element>` (`Domain/Mathematics/Algebra/Semirings/`), for `IBinaryInteger`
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
  and (c).** Both in `Domain/Mathematics/Algebra/Semirings/`, beside `MinPlus` and `CheckedMinPlus`;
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
    `SemiringRelaxation.TryFromSource` (`Algorithms/Graphs/Paths/`) is Bellman-Ford over one: rounds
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
      engine reads the cursor: `SweepReduce.BreadthFirst` (`Algorithms/Graphs/Dags/Trees/Reducing/`, tree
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
      `IPropertyMap` and `IPropertySet` in `DataStructures/Capabilities/Properties/` - the vertex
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
    1. *Minesweeper's inference* (`Algorithms/Search/GameSearch/Minesweeper/MinesweeperInference.cs`):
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
         (`Algorithms/Search/ModelCounting/`): parts by `DisjointSet` (a constraint is a hyperedge, so no
         adjacency for `ConnectedComponents` is built), per-part backtracking with bounds pruning and
         long counts by weight, prefix/suffix convolution, free variables completed by binomials when a
         total is asked. `MinesweeperInference` states the board as constraints and reads its answers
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
    `DataStructures/Graphs/Cursors/`. The engine is C2's `BoundedReduce`. Every strategy enters and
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
    `DataStructures/Sequences/Arrays/`; `SegmentedIndexedBufferTests` (10: a list model at three chunk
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
    `IRemovableOrderedSet`, `IOrderStatisticSet` in `DataStructures/Capabilities/OrderedSets/`; each tree
    declares its level and answers minimum and maximum through `SearchTreeExtremes`;
    `OrderedSetContractTests` replaces the delegate law test (renamed from `OrderedSetLawTests`). Left: a
    static order witness beside the runtime comparer, a general balanced-tree composition with balance and
    augmentation policies, and the folds' records (S5).
  - **S5 built (2026-12-08): the fold family's records and binary rung.** Every Learning specialization
    record now carries three more required aspects (the replaced contract, the dimensions bound and left
    open, the resource change), all six existing records updated; `BinarySlotFold` and
    `IBinarySlotFoldAlgebra` in `Algorithms/Graphs/Dags/Trees/Folding/`, the fold-form benchmark's slot arm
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
    `Algorithms/Graphs/Dags/Trees/Sifting/`, swapped through `ComposedHeap` over any shape and storage;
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
    `RuntimeComparer` (any comparer object) in `DataStructures/Capabilities/OrderedSets/`; the one-argument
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
      `HeapSelection` in `Algorithms/Sequences/Selection/`), constrained to the binary instance: the k
      elements the heap would release first, in that order, without changing it, in O(k log k), by a
      best-first walk of the heap's tree from position 0 with an auxiliary queue of (element, position)
      pairs ordered by `TOrder` on the element. It needs exactly what the composite adds - a heap-ordered
      binary topology readable in place - and nothing an arm could not provide. A quaternary `DaryHeap`
      does not satisfy the binary instance, so the compiler, not a test, shows the boundary is narrow.
    - Territory: the new contract, heap and consumer files; `ComposedHeap.cs`, `DaryHeap.cs`,
      `BinaryHeap.cs`, `Heap.cs` (the declaration and `ElementAt` only); new
      `DSAExperimentation.Tests/DataStructures/Capabilities/PriorityQueues/CompleteTreeHeapContractTests.cs`,
      `DSAExperimentation.Tests/DataStructures/Graphs/Dags/Trees/Heaps/IntMinBinaryHeapTests.cs`,
      `DSAExperimentation.Tests/Algorithms/Sequences/Selection/HeapTreeSelectionTests.cs`; the dedicated heap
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
    - Territory: the new types in `DataStructures/Graphs/Dags/Trees/Binary/Search/Composed/` (the two trees, the node,
      the rotator, the balance contract and its three policies, the two augmentation contracts and their two
      witnesses); new `DSAExperimentation.Tests/DataStructures/Graphs/Dags/Trees/Binary/Search/Composed/ComposedSearchTreeTests.cs`;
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
    - *The boundary.* `IPositionSymmetry<TState>`, a static witness in `Algorithms/Search/GameSearch/` beside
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
    - Territory: the contract and the table in `Algorithms/Search/GameSearch/`; the two witnesses in
      `Domain/Games/PositionalGames/InARow/`; new tests in `DSAExperimentation.Tests/Algorithms/Search/GameSearch/`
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
    - Territory: `DataStructures/Sequences/Deques/StackTripleDeque.cs`; its configurations in the deque, queue and stack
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
    - Territory: the three new types and `RetiringGenerations`' declaration in `Mechanisms/Allocation/Arenas/`;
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

### Nomos tooling issues, for Nomos's own track (recorded 2026-12-08)

Found while linting Program S and recorded at the owner's direction for Nomos's separate development
(the standards repository keeps its own work ledger, which this repository does not edit). DSA keeps its
valid C# as it is; each issue is Nomos's to fix. Observed with Nomos at `8747db1c`, `check.exe` built from
`./cmd/check`; DSA targets net10.0, whose default language version is C# 14.

- **N1. The C# grammar cannot read current C#, so five DSA files are unread.** Nomos parses C# with
  `github.com/tree-sitter/tree-sitter-c-sharp` v0.23.5 and refuses any tree with an ERROR node
  (`csharpsource.Parse_CSharp`). Three constructs fail, each valid C#:

  | Construct (language version) | DSA file and line | v0.23.5 | v0.24.0 |
  | --- | --- | --- | --- |
  | `allows ref struct` anti-constraint (C# 13) | `DataStructures/Graphs/ICursorChildren.cs:11`, `Algorithms/Graphs/Dags/Trees/Reducing/SweepReduce.cs:27`, `Benchmarks/StrategySwaps/BinaryTreeFoldForms.cs:63, 162, 180` | ERROR at `allows` | ERROR at `allows` |
  | null-conditional assignment, `a?.Next = b` (C# 14) | `LeetCode.Solutions/FlattenAMultilevelDoublyLinkedList/MultilevelListNotation.cs:53` | ERROR | reads |
  | list-pattern slice with a subpattern, `[x, .. var rest]` (C# 11) | `LeetCode.Solutions/ParseLispExpression/ParseLispExpressionPromise.cs:174` | ERROR, MISSING | reads |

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

The waivers behind N5 to N9 are provisional (owner, 2026-12-08): they keep their expiry, are not made
permanent and are not widened to families; each is removed when Nomos's rule understands the case. Not a
Nomos defect but a gap in the tooling around it: no built `check.exe` ships, and the personal sweep
wrappers have no source, so a session builds `check.exe` itself (recorded in the Program S lint entries).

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
  (2026-12-06: those builders validate the tree they return, but the nodes stay mutable, so the
  promise holds when built and afterwards rests on whoever mutates them - §21.7.)
  **Answered 2026-12-06: (a).** The nodes stay mutable and the tree tier stays the caller's
  trusted precondition (§21.7). Invariant-preserving mutation is revisited as a strategy of its
  own when phase 7 redesigns the search-tree node, not as a change to these nodes.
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
  **Answered 2026-12-06: (a), modified.** The cases stay out of the typed catalog: their inputs
  have no value in the question's declared types, which the owner's distinction places outside
  the valid problem domain (a valid input with a missing or malformed recorded answer would be a
  potential differential or execution-only case instead; an invalid input is excluded). The
  typed case representation is not widened for malformed source data. The exclusion must keep
  the source record and its reason: today a dropped case is regenerated on demand by
  `dataset-report` from an upstream source that resolves `main`, so neither the record nor its
  provenance is preserved. P2.8f specifies keeping them, deferred with the LeetCode tiers; the
  differential use of valid inputs with malformed answers is a recorded objective.
  The deferral to P2.8f is accepted (owner, 2026-12-06): when the tiers reopen, the upstream
  revision is pinned and each excluded record is kept with its provenance and exclusion reason.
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
  audit removes it once M1a and M1b are recorded. **Updated 2026-12-05 (phase-2 audit):** the base
  stays. The owner's architectural-stabilization directive deferred P2.7-M and the selection, so M1b
  is not recorded this round and no pass removes the base; the pass that records M1b removes it.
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
  **Recurred 2026-12-04, held by the phase-3 measurement (not stale):** a pass that claimed
  `measure-phase-2` found the lock present at every check from 20:19:49 to 20:24:52 while the
  phase-3 measurement was live: `measure-phase-3` was claimed at 20:20, w4's
  `F:/build/loop/scratch/w4/P3.4-1/` wrote `a-*`, `b0-*`, `b-*` and `report1/` before/after log
  pairs between 20:24:22 and 20:24:35, and its `bdn-ab` runs held the lock. So it was doing its
  job — it serialized the peer's runs — and no pass could clear
  it; the phase-2 sub-pass M1a-9 stayed unmeasured at that moment and its first record states that
  reason (P2.7-M's "Record — M1a-9 ... not measured"). M1a-9 was measured afterwards from a clear
  lock (P2.7-M's second M1a-9 record, whose rows this pass re-read against its logs), so M1a's nine
  sub-passes are recorded. The scheduling question this raises is not the stale-lock one:
  both `measure-phase-2` and `measure-phase-3` were claimed at 20:20, and one lock cannot give two
  measurement passes a window each while both are live, so the later pass either burns its window
  reporting or collides with the peer's next run. Phase 2's selection gates the phase-2 audit, which
  gates phase 3's audit, so phase 2's remaining sub-passes are the ones that unblock the loop. What:
  should the driver grant only one measurement claim at a time, and which measurement goes first?
  Options: (a) the driver starts a second measurement claim only after the first is released and
  gives phase 2's measurement priority until P2.7-M's parts are recorded (recommended: the two
  phases' rows are independent, but their runs cannot be concurrent and phase 2's audit is the
  earlier gate); (b) the loop orders measurements by phase and a worker defers a later phase's
  measurement while an earlier phase's is unrecorded (the order is already §21.6's, but nothing
  enforces it across workers); (c) leave it to the lock and accept passes that report rather than
  measure, as M1a-9's first record did. Recommendation: (a), with (c) meanwhile.
  **Recurred 2026-12-04 (23:31 to 23:34, with no measurement visible in the loop's scratch):** the
  pass that claimed `measure-phase-2` to run M1b-1 `ShortestPathHeuristicBenchmarks` found the lock
  at every check; its three `bdn-ab run` attempts exited 3 before building or starting a class. No
  log under `F:/build/loop/scratch` is newer than 22:05:24, the newest scratch file of any kind is
  w2's 23:32:55 proof backup, and no peer had claimed `measure-phase-2` or `measure-phase-3`, so
  the holder is either a run writing outside the loop's scratch or a stale lock — a worker can
  neither tell the cases apart nor clear the directory. The sub-pass stays unmeasured (P2.7-M's
  "Record — M1b-1 ... not measured") and the next measurement pass reads the lock again; if the
  driver's option (a) check ran before this pass, it found a process it took for a live measurement.
  **Recurred 2026-12-05 (the lock outlived an inter-pass window):** this round's pass that claimed
  `measure-phase-2` for M1b-1 found the lock held at about 00:37:50 and 00:38:10 (both runs exited 3
  before `buildSides`), with no measurement claim live — the claims dir held only `audit-phase-2`,
  `records-p0.1-w4b-audit`, `records-p1.5-w2-audit`, `records-p2.11` and its own `measure-phase-2` —
  and nothing under `F:/build/loop/scratch` written after 23:00 except w4's `audit-ledger.diff`. So
  option (a)'s per-pass `stale_locks` did not clear the directory across a pass boundary even though
  no measurement was writing, which points to a surviving BenchmarkDotNet child process the policy
  still reads as live (the README warns a benchmark child outlives a killed parent). What: the
  phase-2 measurement cannot resume while the directory exists, and a worker's permission layer can
  neither list processes nor `rmdir` it. Options: (a) the owner or driver kills any surviving
  `bdn-ab.exe`/BenchmarkDotNet child and removes `F:/build/bdn-ab.lock` once (recommended: this is
  the only recovery a worker cannot perform); (b) extend `stale_locks` to remove the lock when no
  `bdn-ab.exe` has run for longer than the longest class-run even if a child is still alive, at the
  risk of colliding with a live benchmark; (c) leave it and let each measurement pass report.
  Recommendation: (a) now, then (b) as the durable fix. The sub-pass's record states the evidence
  (P2.7-M, "Record — M1b-1 ... not measured", 2026-12-05).
  **Recurred 2026-12-05, across a second round boundary:** a pass that claimed `measure-phase-3`
  to run P3.4-1 found the lock held at about 02:51:30 (its `bdn-ab run -aa -build` exited 3 before
  `buildSides`; `F:/build/loop/scratch/w5/P3.4/` was not created), with no measurement claim live
  (the dir held `audit-phase-2`, an empty-owner `measure-phase-2`, four records passes and its own
  `measure-phase-3`) and no scratch file written after 23:00 except w4's `audit-prev.diff` at
  02:50. P3.4-1's record states the evidence. So the directory now spans two inter-pass windows
  with no measurement writing into loop scratch, and phase 3's measurement is blocked as phase 2's
  is; the recommendation above is unchanged and now recovers both phases.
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
  **Answered 2026-12-06: (a).** `EquivalentTo` and `DualOf` are ratified as distinct
  relationships, and §21.4's twelve kinds stand.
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
  **Answered 2026-12-06: (a), when the loop tooling is next rebuilt.** The item-name grammar is
  widened in the driver then, with regression tests; nothing changes while the loop's tools are
  missing.
- **What time limit governs the phase-2 measurement: one hour per item, or three hours per
  measurement pass?** What: "L12 continuous operation" (owner, 2026-12-03) makes "more than an hour
  of BenchmarkDotNet time on one item" an owner decision, while P2.7-M cited "the loop's three-hour
  cap" — the threshold the loop's pass instructions state for one measurement pass — and its
  done-when let a part spend three hours. No ledger entry, §21.5 or §21.6 records three hours.
  Why: P2.7-M's four parts are each about 1 h 30 m to 2 h 45 m of BenchmarkDotNet
  (M1a's nine sub-passes at about 13 m 36 s each, M1b's seven, M2a's and M2b's nine and five at
  about 18 m), and the item as planned is about 9 h, so which unit the owner's one-hour rule counts
  decides whether a part may run to completion or needs the owner's word first. What has run so far is nine
  of M1a's nine sub-passes — M1a-1 `FoldTierBenchmarks` (about 14 m), M1a-2
  `SkewedFoldTierBenchmarks`, M1a-3 `BalancedTreeFoldBenchmarks` and M1a-4
  `SkewedTreeFoldBenchmarks` (M1a-2 to M1a-4 by the owner's session), M1a-5
  `ReduceOrderBenchmarks`, M1a-6 `VisitGuardBenchmarks` (recorded twice, by w2 and by w4),
  M1a-7 `ConnectedComponentsOrderBenchmarks`, M1a-8
  `NumberOfRestrictedPathsFromFirstToLastNodeBenchmarks` and M1a-9
  `NumberOfWaysToArriveAtDestinationBenchmarks`, each
  run with its two A/B passes and one A/A of the phase base — and five of M2a's nine: M2a-1
  `HeapSiftBenchmarks` and `ArrayTreeWalkBenchmarks`, M2a-2 `GridShortestPathBenchmarks` and
  `HammingValueDistanceBenchmarks`, M2a-3 `HammingMutationSearchBenchmarks` and
  `StateSpaceWalkBenchmarks`, M2a-4 `RetrogradeAnalysisBenchmarks` and
  `CountVisitedNodesInADirectedGraphBenchmarks` after the driver cleared the lock the 12:30 attempt
  left, and M2a-5 `CountVisitedNodesInADirectedGraphCatalogBenchmarks` and
  `MinimumWeightedSubgraphWithTheRequiredPathsBenchmarks` (each a recorded two-pass sub-pass); M1b
  and M2b have none. By the item's own per-sub-pass
  figures those runs come to about 233 m — ten retarget sub-pass runs at about 13 m 36 s,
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
  **Answered 2026-12-06: (a), provisionally.** One hour per item and three per pass are
  execution budgets, not completion deadlines: a measurement unfinished within its budget is
  kept as pending, never discarded. Measurement itself stays deferred by the 2026-12-04
  directive.
- **Two walk tests for the vertical slices: should one be retired?** What:
  `DSAExperimentation.Learning.Tests` carries both
  `VerticalSliceWalkTests.TheTwoSlices_WalkFromTheCodeToThePagesAndBack` (`ae5011c85`) and
  `SliceWalkTests.TheTwoSlices_AgreeEndToEnd` (`9cd41ffc6`), two implementations of P1.7. They
  overlap on most facts — LC 875's derived reach and curated reduction with the seven problems under
  their four variations, LC 104's reach and reduction through the fold tiers, the two specialization
  records and their evidence, and every blind list against its key — and each builds the full
  `GeneratedIndex` and the five concept pages, so the two are the suite's long pole (the filtered
  two-test run and the full 205-test suite both take about 27 s). `SliceWalkTests` is the broader: it
  adds the page-applications-versus-curation agreement, the all-blind list's union, `BinaryTreeFold`'s
  applications, both records' benchmarked-against rows and the refines chain. `VerticalSliceWalkTests`
  keeps checks `SliceWalkTests` lacks: the derived-evidence requirement on the reach rows, and the
  record's heading paired with `ConceptDocuments.SpecializationHeading` from the
  `ConceptSet.SpecializationRecordsOf` discovery. Why:
  two tests for one proof pay the full index build twice and fail twice on a slice defect; retiring a
  test is the owner's decision, not the loop's. Options: (a) keep both (no work; the cost is paid
  twice); (b) port the two checks into `SliceWalkTests` and retire
  `VerticalSliceWalkTests` (recommended — one walk states every fact the item names, one index
  build); (c) retire `SliceWalkTests` and keep the narrower one (cheapest, but it loses the
  page-versus-curation, all-list and `BinaryTreeFold` checks). Recommendation: (b), in a later pass
  after the owner's word.
  **Answered 2026-12-06: (b).** The two are consolidated into one walk without losing any
  assertion or verified fact; the work is O9.

- **Is P2.8c landed? The owner's 2026-12-04 directive names P2.8a, P2.8d and P2.8e as standing, while
  P2.8c's two halves are recorded DONE.** What: P2.8's split records P2.8c
  (`AnswerNotOfDeclaredType` and `NoAnswer` together) as DONE (`d24badfb`, `d2862194f`), and the
  phase-2 audit finds its artifacts at HEAD: neither drop reason remains, the seven promises exist
  with their tests, and the re-imported dataset rows are present. The directive's completed-parts
  list omits P2.8c. Why: a later pass repairing the LeetCode tiers needs to know whether P2.8c is
  settled or must be redone, and the loop may not rule on the owner's own directive. Options:
  (a) treat P2.8c as landed on its records (recommended: both proofs ran and their artifacts are
  present); (b) treat the directive's list as exhaustive, so P2.8c is re-audited or re-run when the
  tiers resume; (c) amend the directive's list to name P2.8c. Recommendation: (a).
  **Answered 2026-12-06: (a), on the condition that its implementation and both proofs meet
  the original requirements.** Reconciled with the 2026-12-04 directive the same day: P2.8's
  done-when holds for P2.8c's two reasons (neither drop reason remains in `DatasetDropReason`,
  the counts before and after are recorded, every newly kept case is outside its question's
  promise, and the nine promises and their tests stand at HEAD with every suite passing). The
  `AnswerNotOfDeclaredType` half ran P2.8's prescribed proof. The `NoAnswer` half could not -
  `CatalogJudge` never judges a case without a recorded output, so removing its promise cannot
  fail `CatalogCaseTests` - and its record substitutes the promise tests' pinned counts as the
  load-bearing proof; that one deviation is stated here rather than read as the prescribed proof.
  Why the prescribed proof was ineffective, and why the substitute carries the same obligation
  (owner's condition, recorded 2026-12-06): P2.8's proof shows a promise is load-bearing by
  removing it and watching its newly kept cases fail `CatalogCaseTests`. A `NoAnswer` case has no
  recorded output, so `CatalogJudge` never judges it and removing its promise can change no
  verdict - the proof would pass with or without the promise and so proves nothing. What the
  obligation asks of such a case is that the promise is what keeps it out of the judged set; the
  promise tests pin, over the whole catalog, exactly which cases each promise keeps and excludes,
  and deleting a promise's check fails those pins and restoring it passes them. That is the same
  obligation stated where it can fail.
  P2.8c stands beside P2.8a, P2.8d and P2.8e as landed.

- **Fold `IIndexedSequence` into `IMutableRandomAccessSequence`? — ANSWERED 2026-12-06.** What: `IIndexedSequence<Element>`
  (`DataStructures/Sequences/`) is an empty refinement of `IMutableRandomAccessSequence<Element>`. It
  adds no member, and both laws its comment states - constant-time `Get` and `Set`, and a store
  behind a reference so every copy of a struct witness sees each write - are already stated by
  `IRandomAccessSequence` and `IMutableRandomAccessSequence`, whose own comment names the write half
  as the sorting domain's. Its one stated reason is §5's domain-reuse rule as §11.1 applies it
  (sorting names its own contract), written before the 2026-12-04 sequence refinement and before R1
  put both contracts in `DataStructures/Sequences/`. Its witnesses are `ArrayIndexedSequence` and
  `DynamicArrayIndexedSequence`, its consumers `MergeSort` (six constraints) and LC 912's solution; no
  other type implements `IMutableRandomAccessSequence`, so nothing is shut out of `MergeSort` today.
  Why: the external review of 2f68b5bc asks that it be justified by a distinct law or capability
  rather than by domain ownership, and §11.1 is an owner-ruled section, so retiring it is the
  owner's decision. Options: (a) fold it - `MergeSort` constrains on `IMutableRandomAccessSequence`,
  the two witnesses keep their names and implement it directly, `IIndexedSequence` and §11.1's
  paragraph go, recorded in ARCHITECTURE-HISTORY.md (recommended: one contract per capability, and
  the next mutable witness - a span view, a matrix row - is sortable without implementing an empty
  marker); (b) keep it and give it a law of its own, which means adding one, since none exists
  today; (c) keep it as it is and reword §11.1 to say it is kept for the sorting domain's name
  alone. Recommendation: (a).
  **Answered 2026-12-06: (a).** The owner folds it, with the rule that a refinement must introduce
  a meaningful capability, guarantee or restriction (§21.9); the work is O1.

- **Begin Rust reconstruction of mature families before the C# library stabilizes? — ANSWERED
  2026-12-06.** What: the
  external review of 2f68b5bc recommends studying and reconstructing sufficiently mature families in
  Rust now, so that translating them informs the C# library's remaining decisions instead of
  following them. Why: §21.8's order (owner, 2026-12-03) develops the C# library fully before any
  port, and only work that needs the Rust side follows it, so the suggestion would change an owner
  decision. Options: (a) keep §21.8's order (no change); (b) allow a family's Rust reconstruction
  once its contracts and laws have a recorded phase audit, the C# library staying the reference, and
  amend §21.8 to say so; (c) begin Rust work across the families now. Recommendation: (b) - the C#
  reference and §21.8's division of labour stay, while translation feedback reaches the families
  whose design is settled enough to learn from it; (a) costs nothing if that feedback can wait.
  **Answered 2026-12-06:** kept apart from the loop. No AI-directed Rust port is authorized, §21.8's
  order stands for the loop, and the owner's own educational reconstruction is the owner's schedule
  (§21.8).

- **What does `represents` mean in the concept index? — ANSWERED 2026-12-06.** What: §21.4 lists `represents` among the
  twelve relationships and `RelationshipKind` declares it, but nothing defines it, no
  `Relationship` factory builds it and no row uses it. The external review of 2f68b5bc (its §10A)
  asks the index to carry the relations the depth layout cannot: a heap's tree, order,
  priority-queue and array relations, a Fenwick tree's two forests, a trie's tree and transition
  system. The index holds each on a separate witness (`HeapArraySuccessors`,
  `FenwickQueryTreeSuccessors` and `FenwickUpdateTreeSuccessors`, `TrieTopology`,
  `TrieTransitionStore`), and nothing joins a witness to the structure it presents; `composes`
  covers the parts a structure holds, not views computed over its positions (the measurement is
  under "From the external review of 2026-12-06" in L12's recorded objectives). Why: giving a
  relationship kind its meaning is a §21.4 model decision. Options: (a) define `represents` as
  "this witness presents that structure under a contract" (witness to structure), curated with
  `typeof` like the other curated kinds, with a `Relationship.Represents` factory and one §21.4
  sentence, while a structure's storage stays a `composes` row (`Heap` composes `HeapArray`);
  (b) derive the link from code, a witness constructed over a structure's storage, which misses
  the Fenwick forests and the heap's tree since they hold layouts computed from a size; (c) add a
  new kind such as `exposes` and keep `represents` for a representation of an abstract type (an
  array representing a heap). Recommendation: (a) - the kind already exists unused, its ends are
  compiler-checked, and each witness's own `implements` rows then name the contract it presents
  the structure under.
  **Answered 2026-12-06: (a),** with the distinctions §21.4 now states (implements, composes,
  refines, represents, reduces to, uses) and, where several witnesses represent one structure, the
  interpretation each presents; the work is O4.

- **Keep the static graph chain beside the successor chain? — ANSWERED 2026-12-06.** What: §3.2 states the three graph
  promises twice, as static abstract witnesses (`IGraphTopology`, `IDagTopology`, `ITreeTopology`)
  and as successor values (`ISuccessors`, `IDagSuccessors`, `ITreeSuccessors`), joined by the
  `Static*Successors` adapters. The external review of 2f68b5bc names consolidating them its
  second track. Measured (under "From the external review of 2026-12-06" in L12's recorded
  objectives): 16 algorithms run one body over the successor chain with static overloads
  forwarding through the adapters, 13 take the successor chain alone, and three bodies stay
  static-only - `BipartiteCheck`, `TopologicalSort` and `IFoldEvaluationStrategy`'s members; six
  of the nine static witnesses have no successor-chain twin. Why: retiring a chain §3.2 defines,
  or the static overloads phase 2 kept on purpose, changes public surface and an owner-reviewed
  section. Options: (a) keep both chains, the static one as the authoring form for a
  context-free topology over reference nodes, and finish the one-body pattern - specify items
  that move `BipartiteCheck` and `TopologicalSort` onto the successor chain with their static
  overloads forwarding, and retarget `IFoldEvaluationStrategy` - with §3.2 saying the successor
  chain is where engines are written (recommended: a stateless witness stays the shortest way to
  write such a topology, the adapter costs no frame, and only three bodies remain outside the
  pattern); (b) retire the static chain - rewrite the nine static witnesses as successor values,
  drop the adapters and every static overload, and migrate every solution and benchmark that names
  a static witness; (c) leave it as it is. Recommendation: (a).
  **Answered 2026-12-06: (a), qualified.** The successor chain is the common implementation surface
  (§3.2). The static chain is C#'s authoring convenience: no duplicated bodies, no static twin
  required for a new successor-chain contract, no obligation on Rust to reproduce it, and the
  adapters' cost is measured rather than assumed. The work is O2, O3 and O5.

- **Does an algorithm's folder name its minimum input tier, or its subject? — ANSWERED
  2026-12-06.** What: §13 says an
  algorithm lives under the most general shape it needs, so the tier it needs is read off its
  path. The external review of 069d2ef4 named two types that do not match; measured against every
  graph algorithm's constraints (`Generated/relationships.tsv` at `069d2ef44`), eight do.
  `TopologicalSort` sits under `Graphs/Dags/` but needs only the graph tier, since it accepts any
  graph in order to report a cycle. Seven need only the tree tier but sit in graph-tier folders:
  `IFoldEvaluationStrategy`, `RecursiveFoldEvaluation`, `IterativeFoldEvaluation` and
  `TreeFoldRecursion` in `Graphs/Folding/` (whose §13.3 row calls them machinery every tier
  shares), `IBinaryOrderStrategy` and `InOrderSlotReduceOrder` in `Graphs/Reducing/`, and
  `LevelGroupedBreadthFirstTraversal` in `Graphs/Traversal/`. Shallower folders reach the seven
  only in comments, so each could move without a code change. Four more types (`Reduce` and the
  breadth-first, depth-first and top-down traversals) carry overloads at both the graph and the
  tree tier and sit at the weaker, which §13 does not address. Why: §13 is the owner's ruling
  of 2026-12-05, and the review advises settling the rule before moving any file. Options: (a)
  minimum input tier for every type - the seven move to tree-tier folders beside their families
  (`Graphs/Dags/Trees/Folding/` for the fold machinery) and `TopologicalSort` moves to `Graphs/`;
  (b) minimum input tier with one stated exception - the seven move as in (a), `TopologicalSort`
  stays under `Dags/` because what it computes exists only for a DAG and it takes a graph only to
  report that none exists, and §13 says so, adding that a type with overloads at several tiers
  lives at its weakest (recommended: it keeps the 2026-12-05 rule as the primary classification,
  names the one real exception, and moves only what moves cleanly); (c) computational subject -
  every file stays, and §13 is reworded so the path names the family and the tier is read from
  the constraints. A guard on constraints, beside `DepthLayoutTests`' base-list check, would hold
  (a) or (b) mechanically; the review advises keeping the guard narrow, so it waits for the
  answer. Recommendation: (b).
  **Answered 2026-12-06: (a), with an explicit rule for types at several tiers.** No exception
  for `TopologicalSort`: a DAG is a condition of its success, not a precondition of calling it, so
  it moves to the graph tier. A type whose entry points at several tiers run one engine stays at
  its weakest; independent implementations exploiting different guarantees each go to their own
  tier; forwarding adapters do not decide placement; a coherent API is not split for symmetry.
  §13 states the rule and the standing principle behind it. A constraint-placement test is
  authorized, kept apart from `DepthLayoutTests`' interface check. The work is O6 and O7.

- **Which identity guarantee should `IGenerationalArena` promise?** What: a removed handle stays
  stale only until its slot has been reused `int.MaxValue - 1` more times (`ArenaGenerations`
  wraps the generation back to 1), and a handle resolves only in its own arena while fewer than
  2^32 - 1 arenas have been made in the process (`ScopeIssuer`'s shared counter wraps). Until the
  review of 2026-12-09 the contract promised permanence; it states both bounds now (§17.10's
  decision log, §21.14). Why it is the owner's: each stronger guarantee costs something different,
  and XVPE's entity identity and deterministic replay inherit the choice. Options: (a) keep the
  bounds, stated - no cost, and no test reaches a window of 2^31 reuses; (b) retire a slot whose
  generation is exhausted, never reissuing it - permanence for one slot per 2^31 removals from it,
  at one compare per removal; (c) a 64-bit generation - the window beyond reach, at four bytes
  more per slot and per handle; (d) a scope the caller supplies, the process-wide counter one
  supplier among others - no shared state, replayable identities, and a scope collision becomes
  the caller's to prevent. Recommendation: (b) for generations, the cheapest route to the original
  promise, built as an arm beside the wrapping arenas so the benchmark measures it; and (d) for
  scopes, because a process-wide counter cannot belong to a bare-metal or replayed identity model.
  (2026-12-09, later: the review asked that the strategies be investigated, so the arms now exist without
  deciding this - `RetiringGenerations` as the general arena's generation rule, beside
  `WrappingGenerations`, and a caller's scope in a second constructor of every arena; §17.10's decision
  log. A 64-bit generation, option (c), needs a wider handle and is not built. What remains the owner's is
  which of them `IGenerationalArena` itself promises, and whether the dedicated arenas follow.)
  **Answered 2026-12-10: a hybrid.** The owner asked whether more than one could be chosen, or what best matches
  the project's long-term goals; the loop's answer, recorded as the decision, layers them as §21.14 layers every
  stronger promise. `IGenerationalArena` keeps (a), the two stated bounds, which every arena meets, the fast
  dedicated ones included, so no arm pays for a promise its use does not need. A refinement names (b) with (d):
  a removed handle never resolves again, and handles are scoped by a scope the caller supplies, so identities replay
  - XVPE's entity identity and deterministic replay need exactly that. The general arena over `RetiringGenerations`
  with a caller's scope states it. The dedicated arenas stay on the base contract. (c) stays unbuilt: the refinement
  gives exact permanence without widening every handle. The work is R9 below.

- **Phase 5's prerequisites: may its library slice precede phase 4, in which declaration format, and in
  which assembly?** What, why and the options are P5.0 under "L12 phase 5: work items" (written
  2026-12-09 at the review's request, from the completed families' evidence). Recommendation: the
  library slice may start before phase 4; attributes on one declaration class per family; a
  `DSAExperimentation.Experiments` assembly referenced by the tests and the benchmarks. Nothing in
  phase 5 is started until the owner answers and authorizes the phase.
  **Answered 2026-12-10:** the library slice starts now; the declarations live in `DSAExperimentation.Experiments`;
  the format is attributed factory methods read by a source generator, as P5.0 now records with its reasons.

### L12 recorded objectives (not yet specified or authorized)

Recorded so that none is lost under phase 7's "the families". Each is specified like phase 0, with
the owner's go-ahead, before it starts. They come from the reviews of 2026-12-02 and the design
discussion behind §21, and from the review's final clarification of the repository's purpose,
recorded here on 2026-12-03 (§21.8).

| Family | Open questions |
| --- | --- |
| Graphs | Orthogonal topology guarantees, context-bearing witnesses, value vertices, and explicit invariant assurance (phase 2); identity kept apart from representation, since an integer vertex id does not imply a dense vertex universe and an algorithm indexing arrays by id needs a stronger guarantee than one using an associative map; read-only and mutable capabilities separated, incoming-edge access optional, vertex enumeration (a universe) a capability of its own rather than implied by successor access, and indexed identity a stronger guarantee than an associative map; a minimal successor capability beside the richer topology, so a consumer needing only successors does not inherit edges and weights; taking `Engines` out of `Graph/Engines/Dags/Trees`, a small rename the review accepted |
| Sequences | Read and write refinement, cursor access, endpoint capabilities, contiguous views (a run of elements read or written in place, span-like) |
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
| Evidence | An infrastructure consolidation objective (owner, 2026-12-06), not authorized during the current stabilization: nothing is built and no report is relocated. Benchmark evidence gets a lifecycle of its own, so a worktree can be discarded without losing what supports a decision. Experimental definitions live in the repository; measurement results and their provenance in a durable archive - source commits and compared configurations, hardware, operating system, compiler and runtime, workload specifications and fingerprints, raw results including inconclusive ones, A/A and A/B comparisons, correctness and verification status, and links to the decisions they support - with small machine-readable results in the repository and larger raw artifacts in external storage behind version-controlled references and content hashes; conclusions in the architecture records; execution scratch and worktrees stay disposable. Eventually an ecosystem capability rather than this repository's: XVPE executes and instruments experiments, Nomos collects and validates the evidence, KWB indexes evidence, conclusions and their relationships, Study Lab consumes them, and this repository defines the experiments and their hypotheses, for graphics, networking, databases, scheduling and compiler research as well. Until a verified permanent home exists, the worktrees `F:/build/loop/scratch/phase2-base`, `F:/build/p27m/after` and `F:/build/p27m/base-514c86d5` hold BenchmarkDotNet reports this ledger cites (32, 12 and 4 report files at the 2026-12-06 inventory) and are kept; `F:/build/loop/land` stays while the agent loop is part of the workflow |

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

The top-level layer folders and the wholesale reorganization stay rejected by §21.1 and §21.6. (The
depth layout of 2026-12-05, §13, is a different reorganization, made by the owner's ruling: it
nests families by the contracts they refine and adds no top-level folder per conceptual layer.)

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
  identities, relationships, reductions, specialization records (the Learning records and the
  decision log's implementation records and rung tables, owner 2026-12-08), strategy roles,
  verification and benchmark evidence, and language realizations. Study Lab owns competency identities,
  prerequisite policy, activities, assessment and adaptation; executable visualization,
  constraint-perturbation exercises and debugging scenarios built from the repository's real defects
  consume the index and live outside this repository.

From the external review of 2026-12-06 (of `2f68b5bc`), recorded and not specified; each needs the
owner's go-ahead and a specification like phase 0's before it starts:

- **Arity as a property of a relationship.** `IChildSlots` is binary by design (slots 0 and 1),
  while `DaryHeap`/`DaryHeapIndex`, the tries' labeled children and the grids' neighborhoods each
  express arity their own way. The review separates variable, bounded and exact degree, fixed
  positional slots, computed positions (an implicit d-ary heap), labeled positions (an
  alphabet-indexed trie) and multidirectional neighborhoods (a grid), and advises studying binary
  trees, d-ary heaps, tries and grids before introducing any universal arity interface.
- **Physical and execution models.** Extends the Storage row: caller-owned storage and reusable
  workspace across the algorithms, not only inside isolated structures - ownership (owned, borrowed,
  intrusive), allocation (dynamic, fixed, pooled, externally provided), identity (dense, stable,
  generational, external), workspace (internal, reusable, caller-supplied), layout (contiguous,
  segmented, AoS, SoA), failure (fallible allocation, exhaustion, invalid handles) and lifetime
  (temporary, persistent, reusable). §21.8 states the objectives; the implementation and its
  experiments are outstanding. Concurrency and parallel evaluation stay deferred.
- **Semirings over the monoid witnesses.** Whether `ISemiring`'s add and multiply can reuse the
  monoid witnesses (`Minimum`, `Addition` and the rest) without adding type parameters; adopted only
  if it yields real implementation reuse (the Algebra row).
- **The documents' shape.** ARCHITECTURE.md (about 5,600 lines) and this ledger (about 22,000) mix
  current rules, active work, history and evidence. The review suggests separate, independently
  addressable records for each, keeping every ID and cross-reference.
- **Learning priorities.** The review's eight: stable language-neutral concept identities,
  strategy-specific prerequisites and mastery levels, explicit variation signatures, representative
  strategy selection, language-specific implementation provenance, independent competency evidence,
  a versioned export to Study Lab, and verified problem generation with constraint transformations.
  Identities, provenance and the export are the bullet above and competency evidence is Study Lab's;
  prerequisites, variation signatures, strategy selection and problem generation are new. It also
  counts the curated coverage as narrow: 27 authored concepts and 12 problem study pages against
  1,105 solutions.

- **Overlapping relations in the concept index.** The review (its §10A) keeps the depth layout as
  the primary classification and gives the overlaps to the index: a heap is at once a tree, a heap
  order, a priority-queue implementation and a contiguous array; a Fenwick tree exposes a query
  forest and an update forest; a trie is a tree and a labeled transition system. Measured on
  `Generated/relationships.tsv` at `4d36ad958`: each of those relations is in the index, but on a
  witness of its own - `Heap` implements `IPriorityQueue` and requires `IHeapOrder`, `HeapArray`
  implements `IIndexedBuffer` and `HeapArraySuccessors` `ITreeSuccessors`;
  `FenwickQueryTreeSuccessors` and `FenwickUpdateTreeSuccessors` each implement `ITreeSuccessors`;
  `TrieTopology` implements `ITreeTopology` and `TrieTransitionStore` the automata's
  `ILabeledTransitionStore` - and no row joins a structure to the witnesses that carry its other
  relations, so "every relation a heap takes part in" cannot be read from the index. The index
  holds 2,773 `implements`, 509 `requires`, 8,895 `uses` and 2,331 `benchmarked against` rows and no
  `composes` or `represents` row, although §21.4's evidence table names composition analysis as
  derived evidence. The model can state a structure's parts today, as `composes` curated through
  `Relationship.Composes` or derived from field types (`Heap` holds a `HeapArray`, `Trie` a
  `TrieNode` root). It cannot state a witness presenting a structure under another contract
  without a decision: the Fenwick forests and `HeapArraySuccessors` hold layouts, not the structure
  they present, so no part-of row reaches them. That is `represents`, which §21.4 and
  `RelationshipKind` list but nothing defines, builds or uses; its meaning is in the L12 owner
  queue. §13 now states the principle.

- **The two graph contract families.** The review's second track asks that the static chain
  (`IGraphTopology`, `IDagTopology`, `ITreeTopology`: static abstract witnesses over reference
  nodes) and the successor chain (`ISuccessors`, `IDagSuccessors`, `ITreeSuccessors`: witness values
  carrying their context, over value vertices) be consolidated. Measured at `b6f5473ca`, the
  constraints from `Generated/relationships.tsv` and the bodies by reading the sources: 29
  algorithm types constrain on the successor chain and 20 on the static chain. 16 take both, and
  their static overloads forward through `StaticGraphSuccessors`, `StaticDagSuccessors` and
  `StaticTreeSuccessors`, which §3.2 says the JIT inlines; 13 take the successor chain alone.
  Outside that one-body pattern stand `BipartiteCheck` and `TopologicalSort`, whose only bodies
  call `GetChildren` on a static witness, and the fold evaluation strategy
  `IFoldEvaluationStrategy`, whose members still constrain on `ITreeTopology` over `TNode : class`
  (`RecursiveFoldEvaluation` forwards through the adapter inside). Nine witnesses implement the
  static chain; three have a successor-chain twin (`GridTopology` and `GridSuccessors`,
  `HammingTopology` and `HammingSuccessors`, `StateTopology` and `StateSpaceSuccessors`), while
  `AdjacencyTopology`, `BinaryTreeTopology`, `RootedTreeTopology`, `TrieTopology`,
  `TrieNodeTopology` and `EdgeTopologyAsGraphTopology` reach the successor engines only through the
  adapters. Strategies reach `IGraphTopology` in 17 `uses` rows and `ISuccessors` in 22. The
  successor chain therefore already carries every engine but three bodies; whether the static
  chain stays as an authoring form or goes is in the L12 owner queue.
- **The review's order of tracks.** Its suggestion, not adopted: (1) identity and representation -
  stable handles, dense indexing, storage and workspace; (2) relations and topology - the two
  contract families above; (3) arity and labeling - positional, bounded and labeled relationships;
  (4) sequence capabilities - read and write, cursors, contiguous views, endpoint operations;
  (5) ordering and associative access - maps, hashing, heaps, priority selection, search trees;
  (6) algebraic computation - fusion, folds, scans, range decomposition, path algebras;
  (7) state-space computation - recurrences, backtracking, relaxation, constraint composition;
  (8) stateful mechanisms - allocation, caching, expiration, incremental maintenance;
  (9) execution and concurrency - parallel evaluation, synchronization, locality; (10) Rust
  replacement experiments on real XVPE workloads. Phase order stays the owner's (phases 4 to 7 as
  recorded, under the 2026-12-04 directive); recording this list reorders nothing.

From the external review of 069d2ef4, recorded and not specified:

- **Fold strategies over value vertices** (done by O8, 2026-12-06). Since O3, `IFoldEvaluationStrategy<TVertex>` admits any
  `TVertex : notnull`, but `RecursiveFoldEvaluation` and `IterativeFoldEvaluation` stay `where
  TNode : class`, because each keeps a reference-node `Evaluate` naming `ITreeTopology`. A value-vertex
  strategy (or moving the reference-node entry points out of the strategy types) would let the
  interface's generality reach its implementations.
- **Machine-readable interpretations.** A `RepresentsAttribute` interpretation is free text, which
  is enough for a descriptive index; the review would give an interpretation a formal form only
  once it acquires formal semantics, and no universal relationship language before then (owner,
  2026-12-06: deferred until a concrete consumer requires one).
- **Valid inputs with malformed recorded answers** (owner, 2026-12-06, from P2.8b). Input validity
  and answer validity are separate: a valid input whose recorded answer is missing or malformed
  could still run as a differential or execution-only case, where strategies are compared with
  one another rather than with the record. If that needs a harness redesign it waits; it matters
  most for verified problem generation.
- **Exhaustive exact-cover enumeration** (owner, 2026-12-06, from P2.168 Q1). A strategy that
  enumerates every row set the cover predicate accepts, optional secondary-only extensions
  included, as a future experiment beside Algorithm X's primary-cover enumeration.

From the external review of 6e42a528 (2026-12-06), reconciled against these objectives at the owner's
request; recorded, not authorized. The owner's instruction stands: keep the arity sequence, then turn
toward identity, representation and workspace, with no wider authorization and no measurement.

- **Eight research programs.** The review groups the remaining work, consolidation and
  generalization first and new families only as stress tests. Existing rows fall into them:
  - A, relational structure: the Graphs, Linked structures and Automata rows, arity (the
    specification above), edge identity and labeled relationships.
  - B, identity and representation: the Storage row's identity and layout half, Other collections'
    sparse sets and slot maps, and access capabilities and views.
  - C, resources and workspace: the Storage row's workspace half, the physical and execution models
    bullet, and property maps.
  - D, mathematical contracts: the Algebra and Ordering rows, equality and hashing, numeric domains,
    and symmetry from the Domain row.
  - E, general computational machinery: the Computation and Computation patterns rows, D10, D11, and
    the Domain row's state transitions.
  - F, dynamic structure and behavior: Cross-family techniques (augmentation, balance), the
    Mechanisms row, and incremental computation.
  - G, architectural stress tests: the Algorithms and Other collections rows' families, chosen for
    the requirements they expose.
  - H, execution and portability: the Portability row, determinism, concurrency, and the Rust
    realization (§21.8).
- **The review's ten findings, each checked against the code.**
  - *Property storage beyond graphs.* `IVertexMap` and `IVertexSet` with their dense, hashed, packed
    and stamped witnesses (`DataStructures/Graphs/Properties/`) are a partial map from an identity
    universe to values; search states, components and memo entries would use them as readily. Not
    recorded before. Question: can the graph witnesses be derived from identity-indexed property
    storage, with graph adapters kept only where they add meaning?
  - *Output sinks against retained storage.* `DiscardingVertexMap` satisfies `IVertexMap` while
    `Set` keeps nothing and `TryGetValue` never finds a value - right for an output nobody asked
    for, wrong for an algorithm that reads back what it wrote, and the contract cannot tell them
    apart. Not recorded before. Question: separate readable properties, writable output and
    retained storage, so a sink cannot satisfy a consumer that needs retention.
  - *Logical reset against physical cleanup.* `StampedDenseVertexMap.Clear` advances a generation in
    O(1), but `Generation.Advance` wipes every stamp, O(n), once the generation reaches
    `int.MaxValue`, and stale values stay in the array - for reference values, objects kept alive
    past their use. Its comment states the wrap but calls `Clear` O(1). Not recorded before.
    Question: keep logical clearing, physical clearing, reference lifetime and worst-case cost apart
    in the contract and the comment.
  - *Storage ownership against metadata ownership.* `FixedIndexedBuffer` takes the caller's array but
    allocates its shared fill cell itself. Extends the Storage row: owning the elements and owning
    the bookkeeping are separate decisions.
  - *Numeric domains against algebraic laws.* `MinPlus` uses the type's maximum as unreachable and
    saturates an overflowing sum there, and states no restriction on the operands. With a negative
    operand associativity fails: for M the maximum, (M - 1) times 10 overflows to M and stays M when
    extended by -10, while (M - 1) extended by (10 extended by -10) is M - 1. Within a nonnegative
    path domain the laws hold. Not recorded before. Question: audit each algebraic witness's
    claimed laws against its actual numeric domain - exact, checked, saturating, modular,
    floating-point, extended values - before any numeric framework.
  - *A minimal state-transition capability.* `IStateSpace` requires `StateCount`, `MaxSuccessors`
    and `StateAt`, a finite numbered universe with a successor bound - a specialization. A search
    over a computed `ISuccessors` already needs neither. Partly recorded (the Domain row's
    state-transition capabilities at the weakest meaningful contract). Question: separate local
    transition, universe enumeration and bounded successor materialization.
  - *Edge identity and multiplicity.* `IEdges` gives an edge's data and target and no identity of
    its own, enough for weighted traversal but not for multigraphs, flow networks, edge mutation or
    reconstructing a path through parallel edges. Not recorded before. Question: add edge identity
    only when such an algorithm arrives.
  - *Algorithms owning scratch storage.* `DenseVertexMap` and `StampedDenseVertexMap` allocate
    their arrays, `IterativeFoldEvaluation` its discovery collections, child lists and result
    dictionary, `SemiringPathSearch` its map, indexed heap and settled array, `ZipFoldAlgebra` its
    pooled buffers (D10). Recorded in the Storage row and the physical and execution models bullet.
    Added: the three execution surfaces - convenience, reusable workspace, bounded execution - and a
    workspace's lifecycle (what stays valid after a failed run, whether it can be reused at once,
    which results survive a reset, what a reset costs).
  - *Foundational operations against the tier rules.* `Scan` sits in Domain because `PrefixSums`
    needs it and DataStructures may not read Algorithms (§13). Not recorded as a question before.
    Question: if rank/select, partitioning, compaction, hashing, copying or maintenance repeat the
    pressure, audit the dependency direction or find a narrow foundation - never a generic `Core`.
  - *Directory placement is one classification.* Recorded: §13's standing rule and the concept
    index's overlaps (the record of 2026-12-06 above).
- **Restated by the review and already recorded:** allocation-free `HashMap` enumeration (the Tries
  and Maps rows; the review adds that live and snapshot views need different lifetime contracts, and
  that snapshots stay where useful); traversal event capabilities (D11, the Computation row; the
  review lists discovery, enter, edge examination, exit, level completion, relaxation,
  finalization and cancellation); dependency evaluation across folds, memoization and tabulation
  (the Computation row); augmentation (Cross-family techniques); temporal, online and incremental
  models (the Mechanisms row); associative contracts apart from `HashMap` (the Maps row); and the
  new families (the Algorithms and Other collections rows). Its verification dimensions - laws,
  invariants, observational equivalence, mutation preservation, resource, lifetime and failure
  guarantees, determinism, applicability - extend §21.5.
- **Addressed without an owner decision (2026-12-06, at the owner's request).** Comments made true and
  limits pinned, no behaviour changed:
  - *The numeric-domain audit.* Every algebraic witness's claimed laws were read against its numeric
    domain, and each now states it. `IMonoid` and `ISemiring` say a witness's laws hold on a stated
    domain.

    | Witness | Laws hold exactly | Where they fail or are approximate |
    | --- | --- | --- |
    | `Addition`, `Multiplication` | fixed-width integers, as arithmetic modulo 2^width (overflow is unchecked); a range sum from wrapped prefix differences is right whenever it fits | floating point: up to rounding |
    | `Minimum`, `Maximum` | values within MaxValue (MinValue) | a floating type's infinity beyond the identity; NaN acts as the minimum under `CompareTo` |
    | `BitwiseXor`, `BooleanSemiring` | everywhere | - |
    | `DirectProduct`, `LexicographicProduct` | where their components' laws hold (and, for the lexicographic product, a cancellative first Multiply, as stated) | - |
    | `MinPlus` | non-negative values, saturation included (a true distance equal to the maximum reads as unreachable); small values whose sums stay in range | a negative operand at the type's edge breaks associativity; a sum past the minimum reads as unreachable |
    | `MaxMin` | values between MinValue and MaxValue | a floating type's infinities and NaN |
    | `MaxTimes` | dyadic probabilities | floating point generally: up to rounding, and underflow reads as no path |

    `SemiringLawTests` was asserting min-plus's laws over a sample with negatives, which passed only
    because no value sat near the maximum but the maximum itself. It now checks two domains where the
    laws hold - the original small values, and non-negative values through saturation (`int.MaxValue
    - 2` to `int.MaxValue`) - and pins the review's counterexample as the stated limit, as P2.162 made
    the exact-cover boundary a law. Whether min-plus should refuse negative operands, clamp at the
    minimum, or keep its behaviour is the owner's.
  - *Stamped clearing.* `StampedDenseVertexMap` and `StampedDenseVertexSet` now call `Clear` O(1)
    amortized, with the O(n) stamp wipe at the generation's wrap, and the map says its clearing is
    logical: values stay in place, unreadable, and a reference-typed value stays reachable until
    overwritten.
  - *Discarding output.* Audited: `ShortestPath`, its one consumer, only ever `Set`s the predecessors it
    is given, and its path reconstruction reads the caller's `Dictionary`, so no algorithm reads back a
    discarding map today. `DiscardingVertexMap`'s comment states the condition the contract cannot.
  - *Storage and metadata ownership.* `FixedIndexedBuffer`'s comment said it never allocates; it
    allocates its fill cell at construction. It now says so, and that the caller owns the elements and
    the buffer its bookkeeping.
  - *Scratch storage, stated.* `SemiringPathSearch` and `IterativeFoldEvaluation` now say what each
    call allocates.
  - *Contracts' limits, stated.* `IStateSpace` names itself the bounded, enumerable specialization and
    points to `ISuccessors` (through `StateSpaceSuccessors`) for local transitions; `IEdges` says an
    edge has no identity of its own; `IChildren` says `Get` carries no complexity law, unlike
    `IRandomAccessSequence`'s.
- **Still the owner's** (as of 2026-12-06; the sink split and `HashMap`'s live view have since landed,
  and the round 6 close-out below restates what remains): separating readable, writable and retained property contracts;
  identity-indexed property storage beyond graphs; reusable-workspace and bounded execution surfaces;
  allocation-free `HashMap` enumeration and live views; a minimal state-transition contract; edge
  identity; min-plus's behaviour on negative operands; the audit of foundational operations against
  the tier rules; and every program's ordering beyond the arity sequence.
- **The owner's answer (2026-12-06, fifth of the day).**
  - *Program order:* A relational structure (finishing arity, positional access and the relevant
    topology extensions), B identity and representation, C resources and workspace, D mathematical
    contracts, E general computational machinery, F dynamic structure and behavior, G stress tests,
    H execution and portability - with G interleaved through the others, since new structures are
    often what shows whether a generalization means anything, and verification in every program
    rather than at the end.
  - *Approved research directions, not blanket authorization:* readable, writable and retained
    properties, and property storage beyond graphs - investigate and specify (B/C); allocation-free
    `HashMap` enumeration as a live view distinct from the snapshots (B); reusable algorithm
    workspace and fixed-capacity execution - major development objectives (C); the numeric
    realization of algebra, apart from its mathematical laws (D); a minimal state-transition
    capability, with the successor and labeled-transition contracts (A/E); edge identity, with
    multigraphs, residual networks and mutation (A); and the foundational dependency rules - audit
    concrete cases (cross-cutting; the read-only audit is authorized now).
  - *Min-plus:* its behaviour stays, and its exact laws are claimed only on the restricted domain
    its comment now states. Neither rejecting negative operands nor clamping at the minimum: the
    mathematical min-plus semiring has negative finite values, and clamping at both extremes still
    lets grouping change a result, since the trouble is an intermediate result the representation
    cannot hold. The numeric-realization objective below takes it up.
- **Property storage, a research program (owner, 2026-12-06; programs B and C).** The vertex maps
  and sets are close to a general abstraction for information kept per identity, which graph
  traversal (visited), shortest paths (distance, predecessor), an entity-component system (component
  data, dirty state), a scheduler (dependency counts, readiness), an arena (occupancy, generations),
  memoization, resource management and incremental computation (cached results, invalidation) all
  keep. Capabilities separated by guarantee: readable properties; an output sink that accepts what a
  computation produces; mutable retained storage, where later reads observe successful writes;
  reset, removal, enumeration and capacity further capabilities where required. Representations:
  dense array, hash map, stamped storage (cheap logical reset, retained values), sparse set (dense
  iteration over occupied identities), packed storage, a discarding sink (no unrequested output),
  and an external storage view (explicit ownership and workspace). `DiscardingVertexMap`'s safe use
  rests on a convention today; separating the sink from retained storage is the eventual answer,
  less urgent because its one consumer is correct. The program connects identity, representation,
  workspace and associative access, never another graph-specific family.
  - **The sink separated from retained storage - DONE (2026-12-07), on the owner's "address all
    that you can and implement".** `IVertexSink<TVertex, TValue>` (`Graphs/Properties/`) promises
    only that `Set` accepts a value. `IVertexMap` now extends it and states the retention law in
    its comment - after `Set(v, x)`, `TryGetValue(v)` finds `x` until `v` is set again or the map
    is cleared - which `VertexPropertyMapContractTests` already holds every map to.
    `DiscardingVertexMap` became `DiscardingVertexSink`, a sink and not a map, so the compiler now
    refuses it wherever reads are required; `ShortestPath`'s `TPredecessors` (its `Explore` and
    `RelaxNeighbors`) asks only for the sink, and the recording overloads still pass a
    `HashVertexMap`. Behaviour is unchanged. The test that the discarding witness reads back nothing
    became a test that it is a sink and not a map.
    - Judgment calls: the rename, since a type named a map that is not one would state the wrong
      guarantee (as AR2.3 renamed the slot contracts); and no readable-properties contract yet -
      the program names one, but no algorithm here reads per-vertex values it never writes, so it
      would have no consumer (§13.7).
  - **`HashMap`'s live view beside its snapshots - DONE (2026-12-07), the owner's approved direction
    (program B).** `HashMap.LiveEntries` returns `HashMapLiveEntries`, a ref struct whose
    `HashMapLiveEntriesEnumerator` (also a ref struct) walks the entries in the snapshots' bucket-chain
    order, yielding `(Key, Value)`, with no copy and no allocation; `Keys` and `Values` stay snapshots.
    Its lifetime is stated on the view: the view never goes stale (walked after a change, it walks
    the map as it then is) and cannot be kept on the heap; a walk lasts until a key is added or
    removed, then its next step throws `InvalidOperationException`, by a version stamp in
    `HashMapStorage` that `Insert` and `Unlink` move; a value replaced in place moves no key, so the
    walk goes on and reads the new value if it has not yet passed it. `HashMapLiveEntriesTests` (8):
    4,000 random sets and removals against the snapshots and a dictionary model, each refusal, a
    removal of an absent key that leaves the walk going, a replaced value seen, a view taken before a
    change, empty and default views, and walking 1,000 times within a 1 KiB allocation allowance where
    one snapshot read allocates at least the keys' size. Load-bearing check: removing the version bump
    from `Unlink`, then from `Insert`, each fails exactly one test; both restored byte-identically.
    - Judgment calls: one entries view rather than live keys and live values (one enumerator, and a
      caller wanting keys reads `.Key`); duck-typed `foreach` only, no `IEnumerable`, which would box
      and allocate - so LINQ does not apply to it.
  - **Stamped storage's physical reset - DONE (2026-12-07), the review's "logical reset against
    physical cleanup".** `StampedDenseVertexMap.ClearAndRelease()` unsets every vertex as `Clear`
    does and also drops the values, so nothing the map held stays reachable through it: O(n) when
    the value type holds references (`RuntimeHelpers.IsReferenceOrContainsReferences`), otherwise no
    more than `Clear`, since such a value keeps nothing alive. `Clear` stays the logical, O(1)
    amortized reset; the type's comment and ARCHITECTURE.md's property-map paragraph name both and
    when to use each. Not on `IVertexMap`: no other map retains unreadable values, so the
    distinction belongs to the stamped representation. Tests: a random model run mixing both
    resets agrees with a dictionary; after `Clear` a weakly held value is still alive and after
    `ClearAndRelease` it is collected; and the stamped map joins the "default is a value" law it
    had been left out of. Load-bearing check: removing the value wipe fails the release test;
    restored byte-identically.
    - On the way: six comments carried a line repeated twice in a row (`IChildren`, `IEdges`,
      `IStateSpace`, `SemiringPathSearch`, `StampedDenseVertexMap`, and `DiscardingVertexMap`, the
      last rewritten with the sink); each now reads once. Found by a scan of every tracked C# file.
- **Numeric realization of algebra, a research objective (owner, 2026-12-06; program D).** Three
  dimensions investigated independently where that helps: the mathematical algebra (min-plus,
  max-min, additive groups, monoids, semirings), the numeric representation (fixed-width integer,
  floating point, arbitrary precision, extended values) and the arithmetic semantics (exact,
  checked, modular, saturating, approximate). Candidate min-plus realizations: exact signed values
  with a distinct positive infinity; non-negative saturating values; checked bounded arithmetic that
  reports an unrepresentable intermediate; floating point with explicit infinity and NaN semantics;
  wrapping arithmetic, generally unsuitable for shortest-path ordering. A semiring's laws are kept
  apart from what a path algorithm additionally assumes: Dijkstra's non-negative weights are the
  algorithm's restriction, not min-plus's. No universal arithmetic-policy framework yet.
- **The foundational dependency audit (2026-12-06, read-only, authorized by the owner).** Whether
  the tier rules - DataStructures reads only Domain, Algorithms reads both - force general
  computations into the wrong area. For each operation, where it lives and who reads it:
  - *Scan:* `Domain/Mathematics/Algebra/Monoids/`, read by `PrefixSums` (DataStructures) and
    `ExceptSelf` (Algorithms). The one file in Domain whose comment gives the tier rule as its
    reason for being there: forced.
  - *Rank and select under a mask:* written out with the BCL's `PopCount` at nine sites across all
    three tiers - DataStructures (`LetterSet`, `AlphabetSlots`, `PackedTrieLayout`, `GridChildren`,
    `CellChildren`), Domain (`Bitboard256`, `BitboardGame`) and Algorithms (`CentreFirstColumns`,
    `OpenLinesEvaluation`). No shared helper exists, so nothing is misplaced today, but extracting
    one would force it into Domain as `Scan` was: latent.
  - *Partition:* no general partition exists (no quicksort, quickselect or partitioning helper);
    `DisjointSet` is the equivalence-partition structure. No evidence either way.
  - *Merge:* each merge belongs to its structure - `MergeSort`'s in Algorithms, the leftist and skew
    heaps' and the treaps' in DataStructures - and they share no code. No pressure.
  - *Hashing:* `HashMap` and `RollingHash` live in DataStructures; `RollingHashSearch` (Algorithms)
    reads them downward, as allowed. No pressure.
  - *Index transformations:* `HeapArrayIndex`, `BinaryHeapIndex`, `DaryHeapIndex`, `FenwickIndex` and
    `SegmentTreeIndex` live in DataStructures beside their structures; Algorithms reads them through
    the witnesses, downward. No pressure.
  - *Compaction:* the tries' and grids' mask compaction is the rank idiom above, inside
    DataStructures. No pressure beyond rank's.
  - *Rotation:* `BinaryTreeRotations` in `Binary/Search/`, read only by the search trees beside it.
    No pressure.
  - *Constants:* `BitWidths` in `Domain/Computing/Binary/` is a fact about machine integers, not a
    computation.
  - Conclusion: one forced case (`Scan`) and one latent (rank and select). The owner's threshold -
    several concrete cases before changing the four areas or the dependency policy - is not met, so
    nothing changes. To watch: if program B's sparse storage extracts a shared rank, select or
    compaction primitive, its placement reopens the question with a second real case.
  - Cases since (2026-12-07; the review of cc92615f, finding 9: keep collecting concrete cases):
    - `RankSelect` (`Domain/Computing/Binary/`, round 8 H2): the second forced case, as foreseen -
      its readers span all three tiers, so Domain is the only home all can read.
    - Cardinality model counting: the constraint in `Domain/Mathematics/Constraints/`, its counter in
      `Algorithms/Search/ModelCounting/` reading `DisjointSet` and `BinomialRow`, Minesweeper reading
      both - the exact-cover split (problem in Domain, solver in Algorithms). Natural, not forced.
    - Go's walks: `Domain/Games/Go` now reads `Algorithms/Graphs` and `DataStructures/Graphs/Grids`,
      peers reading peers with no folder cycle (the layering guard passes). Natural.
    - The quad tree's occurrences sit in `DataStructures/.../Quad/` beside the node. Natural.
    - Tally: two forced (`Scan`, `RankSelect`), none new. The owner's threshold of several is not met;
      the four areas and the dependency policy stay. Program H keeps the review's other point, the
      bit operation apart from its hardware realization (`RankSelect`'s PDEP and portable paths).
- **Round 6 close-out (2026-12-07): what "address all that you can and implement" left for the
  owner.** Landed this round: AR2.3 (binary slot contract), AR2.4 (quad tree witness), the vertex
  sink separated from retained storage, `HashMap`'s live view, and the stamped map's physical reset
  (each recorded at its own entry). What remains needs a design decision, a measurement the owner
  has deferred, or a LeetCode-tier change the owner has deferred. Each with a recommendation:
  - *Publish `BinaryChildSlot`* (new this round). Internal because, public, §17.5 would make it the
    source of eighteen LeetCode-tier and benchmark constants. Needs the LeetCode tier reopened:
    read the genuine copies from the library (heap-index arithmetic's two children) and allow the
    rest. Recommended: do it with the next LeetCode-tier pass; nothing in the library needs it public.
  - *AR2's remaining candidates* (each "specified in full only after the owner's answer"):
    - RQ3, the shared mask compaction: one rank-under-a-mask view for the tries, grids and cells. The
      dependency audit found that extracting it forces the helper into Domain, as `Scan` was.
      Recommended: specify it as a Domain bit-rank operation (a fact about machine words, beside
      `BitWidths`) with the nine `PopCount` sites as its consumers, then decide.
    - RQ6, one parent capability over the five parent spellings (`IParentStep` the candidate).
      Recommended: survey the five against `IParentStep` before any change; no consumer is blocked.
    - RQ5, labeled transitions, with the word trie and the automata as consumers (AR2's sixth
      priority). Recommended: next, since two lookups already exist and agree in shape.
    - RQ4's general form: a full-or-none contract an algorithm can rely on, as `IBinarySplit` is for
      `BinaryCutFold`. The quad tree now checks it when read; no algorithm yet needs it as a type.
      Recommended: wait for a consumer.
  - *AR3 measurement and O5's adapter measurement*: deferred with measurement (2026-12-04).
  - *AR4, the arity decision record*: after AR2 and AR3.
  - *Computed adjacency for the binary heap*: a comparative question (the owner: the binary
    implementation is not replaced); it needs measurement.
  - *Workspace surfaces and lifecycle* (program C): convenience, reusable workspace and bounded
    execution as three API surfaces, and what a workspace promises after a failed run. A design
    decision; the stamped map's two resets are the first concrete lifecycle facts.
  - *Numeric realizations* (program D): which min-plus realizations to build - exact signed values
    with a distinct infinity, non-negative saturating, checked bounded. Recommended: start with the
    checked bounded one, which reports exactly the intermediate results the current saturation
    misreads.
  - *Property storage beyond graphs* (programs B and C): identity-indexed storage for the
    non-graph clients the program lists; a readable-properties contract waits for a consumer.
  - *A minimal state-transition contract*: separating local transition, universe enumeration and
    bounded successor materialization out of `IStateSpace`.
  - *Edge identity*: only with a multigraph, flow or edge-mutation algorithm to need it.
  - *The hashed trie's tree topology*: the Tries row named an allocation-free `HashMap`
    enumeration as its prerequisite, and `LiveEntries` now is one; `HashedChildren` still fetches a
    child by rank in O(n). Recommended: take it up with RQ5's labeled transitions, where the
    hashed trie is a consumer.
  - *P2.8f* (excluded dataset cases' records): deferred with the LeetCode tiers.
  - Standing: D15 (retiring `BinaryTreeNode`'s setters) and the rest of the L12 owner queue.

Not recorded as work: `ZipFoldAlgebra`'s two pooled buffers per combination, which its comment
documents and phase 3's deferred measurement (P3.4) compares with the other fold forms. The review's
suggestion to begin Rust reconstruction before the C# library stabilizes is in the L12 owner queue,
since it would change §21.8's order.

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
    - The LCA sits beside the tour, not in `Algorithms/Graphs/Dags/Trees/Ancestry`, because it is hardwired to one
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
