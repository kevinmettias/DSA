# DSA improvement worklist

Prioritised from three read-only surveys of this repository (2026-10-01), then re-cut on
2026-10-03 against an external review of the testing and benchmarking layers. Every figure below
was measured on the tree, and where the review's count and the measurement differ, both are given.
Items are closed by the commits they name; what is still open says so.
The closed phase 0 to 4 ledgers and the loop-decision history are in
[IMPROVEMENT-WORKLIST-HISTORY.md](IMPROVEMENT-WORKLIST-HISTORY.md). Detailed programme specifications
and decision records are in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md). A
generated index of all worklist headings is in
[IMPROVEMENT-WORKLIST-REFERENCE.md](IMPROVEMENT-WORKLIST-REFERENCE.md); the repository-wide
navigation map is [DOCUMENTS.md](DOCUMENTS.md).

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
    with LC 273's composer arm (`a0b6d432`). Binary16, binary32 and bfloat16 stand beside binary64 as
    presets of one format witness (2026-12-24, ARCHITECTURE §17.10). No covered problem reads the Roman
    numerals (LC 12 and 13 are not covered).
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
    memoized negamax and Sprague-Grundy (Transitions/Games), with Nim Game, Stone Game III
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
    (`c4c67b4d`); they feed Tetris. Rows on any lattice board, victory by continuous threats, and
    candidate moves that let a search skip Gomoku's far cells, a game of fewer moves rather than a change
    to the shared search, are done (2026-12-24, ARCHITECTURE §17.10).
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
  - **Strong play and the larger cubes - DONE** (2026-12-24, ARCHITECTURE §17.10). What the paragraph above
    calls open is built: play for Go, Reversi, draughts, Pentago, Quarto and Hex, Mastermind's other rules,
    cubes of any side, and Tetris's kicks and play. Still open: the optimal Mastermind average of 4.34, a
    search over whole strategies; draughts' other national rules; LC 843 reading `ExactMatches`, which
    must be measured; and dominoes, which wait on the owner.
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
  ARCHITECTURE §17.10), and on the hexagonal lattice with B9 (`9556b18e4`). The most general form of the
  Mechanisms is done: the limits found on 2026-12-02 with D12-D14, and the cache's last two choices,
  admission and capacity by weight, on 2026-12-24 (ARCHITECTURE §17.10). Left: LC 497 adopting
  PrefixSumSampler, a solution change. Life on neighborhoods beyond eight steps is done as Larger than Life, in Golly's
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
  **DONE** (2026-12-24): documented and held by a test. Three solutions write nodes themselves to keep
  something of their own along a path, so a node's value is not always a key.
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
  over flat dancing links (`Relations/Constraints/ExactCovers`), the problem and its rule in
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
  (`DSAExperimentation/Relations/Graphs/Folding/ZipFoldAlgebra.cs`, `childrenA` and `childrenB`), the
  per-node allocation the other folds were built to avoid. `TreeMetrics` uses it, and through it LC
  104's `MaxDepthByTreeMetrics`, so phase 3's fold comparisons would carry the cost. Confirmed by
  two reviews on 2026-12-02. Keep the product algebra and change only how it runs. The fix is a
  specialization-frontier experiment (§21.2) comparing five ways of running it: the materialized
  projections of today, projected child views read without copying, incremental combination where
  the algebras allow it, a binary fold combining two child results directly, and a hand-fused
  product algebra. It is to be specified with phase 3 or the computation family in L12's recorded
  objectives. The allocation is **DONE** (`89e622fe7`): the two buffers are rented. The five ways exist
  as arms of `BinaryTreeFoldFormBenchmarks`. Left: measuring them and choosing one, which is P3.3-W2,
  deferred by the owner on 2026-12-04.
- **D11 — DONE** (2026-12-24). An algebra that overrides `Exit` says so through `NeedsExit`, and the
  orders that never call it - breadth-first, in-order over nodes and over slots, and the swept
  breadth-first - refuse it with an exception instead of answering wrongly (ARCHITECTURE-RATIONALE
  19.10). `ReduceAlgebraExitTests` finds any algebra in the repository that overrides `Exit` and does not
  say so. Found with it and fixed: `ZipReduceAlgebra` ignored `StopsEarly`, so a half that was done went
  on receiving nodes and gave another answer than it gives alone, and two halves that stop never stopped
  the walk. The entry as it stood: `IReduceAlgebra` exposes `Enter` and `Exit`, but `BreadthFirstWalk` calls only `Enter`.
  This is by design and documented on both: breadth-first search has no subtree-completion moment.
  The gap is in the contract, so it limits what the contract can express rather than being a bug:
  an algebra that depends on `Exit` satisfies the interface and still gives wrong results under
  breadth-first evaluation. Do not make breadth-first search call `Exit`. The fix belongs to the
  traversal and reduction redesign, for example by separating the event capabilities so that a
  breadth-first strategy accepts only algebras that need no `Exit`, and is to be specified with
  the computation family.
- **D12.** `ExpiringSet` (`DSAExperimentation/Transitions/Retention/Expiry/ExpiringSet.cs`), found by a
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
  - **DONE**, both. An expiry past `int.MaxValue` ends there (`bd55e5970`). Starting a life also lets the
    ended ones go once the queue has doubled (2026-12-24), so a caller that never counts keeps at most
    16 lives, or twice as many as one time-to-live has seen started.
- **D13.** `SmallestFreeAllocator`
  (`DSAExperimentation/Transitions/Allocation/SmallestFreeAllocator.cs`) has no
  exhaustion rule. `Allocate` returns `_nextFresh++`, unchecked. After `int.MaxValue - first + 1`
  allocations with no release, the counter wraps, and the next allocation returns `int.MinValue`, a
  number `IsIssued` then disowns, so `TryRelease` refuses it. That cannot happen under LeetCode
  (LC 1845: n at most 10^5; LC 2336: at most 1,000 calls). The general contract needs a rule: refuse
  past a bound, or widen the identifier. **DONE** (`8fd208043`): the counter is wider than the numbers,
  and `Allocate` refuses once every number through `int.MaxValue` is held.
- **D14.** Seat Reservation Manager (LC 1845): `CreateBySmallestFreeAllocator(seatCount)` never uses
  `seatCount`. With every seat reserved, `Reserve` would return `seatCount + 1` rather than refusing.
  LeetCode guarantees a free seat at every `reserve`, so the strategy is correct for the question.
  The gap is a missing capability, a bounded resource universe (L12's recorded objectives,
  Mechanisms), not a solution bug to patch locally. **DONE** (`471f3bd64`): `BoundedAllocator` is that
  universe. The solution stays as it is.
- **D15.** `BinaryTreeNode`'s `Left` and `Right` are public setters, so a caller can share a node or
  make a cycle, while `BinaryTreeTopology` implements `ITreeTopology`, whose guarantee is acyclicity
  and unique ancestry. Phase 2's explicit invariant assurance decides how the guarantee is kept: a
  construction that ensures it, or a contract test over what each caller builds. `RootedTreeNode`'s
  public `Children` list puts `RootedTreeTopology` in the same position for a hand-built tree (found
  2026-12-06 classifying each witness's realization, ARCHITECTURE.md §21.7); its comment now says so,
  and the same decision covers both. **Decided** (P2.5, 2026-12-03): the promise stays the caller's
  precondition, the contract suite holds the library's own builders to it, and `ParentArrayTree.Build`
  validates. Whether the setters should go is a question for the owner.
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
  fix removes it: an entry below marked DONE records that removal. **All DONE** (2026-12-24): the
  thirteen left take `ProcessIndependentStringComparer`, or `ProcessIndependentPairComparer` where the
  key is a pair of numbers, the register is empty, and two processes build one fingerprint for each of
  the 2,591 preparations. The comparer changes the hash a timed lookup uses, so a row of these classes in
  `baseline.tsv` taken before this is superseded and waits for D6's re-recording. The fix direction is per class: order the build (a sorted or
  insertion-ordered walk) so the workload is process-independent, or decide that an inert table's
  layout is outside the workload's identity and stop walking it. The parameter sets measured to
  differ:
  - **D16 — DONE.** Concatenated Words (`ConcatenatedWordsBenchmarks`), `Length` 6 and 30, from its
    `Set<string>`.
  - **D17 — DONE.** Design Movie Rental System (`DesignMovieRentalSystemBenchmarks`), `ShopsForTargetMovie`
    50 and 500, from the `HashMap`s in its binary-search-tree system.
  - **D18 — DONE.** Encode and Decode Tiny URL (`EncodeAndDecodeTinyURLBenchmarks`), `Length` 200 and 5,000,
    from `CodecByHashMap`.
  - **D19 — DONE.** Escape a Large Maze (`EscapeALargeMazeBenchmarks`), `BlockedCount` 50 and 200, from its
    `HashSet<(int Row, int Col)>`.
  - **D20 — DONE.** Maximum Area Rectangle With Point Constraints I
    (`MaximumAreaRectangleWithPointConstraintsIBenchmarks`), `GridSide` 2 and 3, from its
    `Set<(int X, int Y)>`.
  - **D21.** Minimum Genetic Mutation (`MinimumGeneticMutationBenchmarks`), `GeneCount` 3 and 10,
    from its `HammingGraph` — **DONE** (P2.9: the `Set<string>` and the `HammingGraph` take
    `ProcessIndependentStringComparer`).
  - **D22 — DONE.** Open the Lock (`OpenTheLockBenchmarks`), `DeadendCount` 50 and 500, from its
    `StateGraph` lock graph.
  - **D23 — DONE.** Prefix and Suffix Search (`PrefixAndSuffixSearchBenchmarks`), `WordCount` 200 and 2,000,
    from its `HashMap<string, int>` index.
  - **D24 — DONE.** Race Car (`RaceCarBenchmarks`), `Target` 6 and 25, from its `StateGraph` command graph.
  - **D25 — DONE.** Selling Pieces of Wood (`SellingPiecesOfWoodBenchmarks`), `size` 4, 6, 20 and 80, from
    its `Dictionary<int, HashMap<(int Height, int Width), int>>`.
  - **D26 — DONE.** Sliding Puzzle (`SlidingPuzzleBenchmarks`), both start states, from its `StateGraph`.
  - **D27 — DONE.** Time Based Key-Value Store (`TimeBasedKeyValueStoreBenchmarks`), `Length` 200 and 5,000,
    from the `HashMap<string, History>` system.
  - **D28 — DONE.** Tweet Counts Per Frequency (`TweetCountsPerFrequencyBenchmarks`), `TweetCount` 2,000 and
    9,999, from the `HashMap`-grouped system.
  - **D29 — DONE.** Walking Robot Simulation (`WalkingRobotSimulationBenchmarks`), `ObstacleCount` 50 and
    2,000, from its `Set<(int X, int Y)>` (`WalkingRobotSimulationBenchmarks.cs:24`, built at
    `:57-67`), not the Hamming graph an earlier record named. P2.9
    left it, having no comparer for pairs.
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
This detailed programme record is in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md#l12-phase-5-work-items-written-2026-12-09-specified-not-authorized).

### L12 owner decisions of 2026-12-06: work items
This detailed programme record is in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md#l12-owner-decisions-of-2026-12-06-work-items).

### L12 arity research specification (written 2026-12-06 for the owner's review; not authorized)
This detailed programme record is in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md#l12-arity-research-specification-written-2026-12-06-for-the-owners-review-not-authorized).

### Program B continued: the owner's decisions after the review of cc92615f (2026-12-07)
This detailed programme record is in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md#program-b-continued-the-owners-decisions-after-the-review-of-cc92615f-2026-12-07).

### Program S: strategy surfaces and the specialization frontier (owner, 2026-12-08)
This detailed programme record is in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md#program-s-strategy-surfaces-and-the-specialization-frontier-owner-2026-12-08).

### Program T: sequences as rooted functional graphs (2026-12-21)
This detailed programme record is in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md#program-t-sequences-as-rooted-functional-graphs-2026-12-21).

### Program U: the algebraic and categorical lattice (2026-12-22)
This detailed programme record is in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md#program-u-the-algebraic-and-categorical-lattice-2026-12-22).

### Program V: the layout's real primitives — contract, witness, interpretation, computation (2026-12-22)
This detailed programme record is in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md#program-v-the-layouts-real-primitives--contract-witness-interpretation-computation-2026-12-22). V1 (multiplicative role adapters) is done (`42d2e37ee`); V2 (the mathematics contract/engine boundary) is ruled and landed — the hybrid, one structural tree with declared Value-witness/Reference-object roles; V3 (generalize the guards) is done as nomos checks N52–N105; V4 (execute the boundary) is done (`9efcd5027`, `465435fda`, `085420377`) — the structural mathematics tree is in place. **Ruled (owner, 2026-12-23): files and type names are structural, never subject-named** — composition nests, extension rides interfaces + concept-index edges, orthogonal axes are siblings, one responsibility per file; an academic subject name is provenance in the concept index, never a folder, file or type name (see the Program V record).

- **V5. Re-file the subject-named content in the mathematics tree (done, 2026-12-23).** Every file and top-level type in `Domain/Mathematics` that was named for a field is now named for what it is, one primary type per file, with namespaces and tests mirrored and method bodies unchanged: `fedb3c9c3`, `c90a03e4c`, `f826115e0`, `b46a4ac6e`, `4b98af732`, `2865f6614`, `7355ff831` and `8600dd26c`. **Ruled (owner, 2026-12-23): a name stays when it is the name of the structure itself** - `TemporalLogic`, `DescriptionLogic`, `KTheory`, `LawvereTheory` - and goes when it names only the field the content came from. `ProgramVLayoutTests` fails on a mathematics file or top-level type named for a field, and declares the kept structure names beside the rule. The subject stays as provenance in `COVERAGE-OUTLINES.json` and `FIELD-COVERAGE.json`, which map each field to its types; the concept index has no provenance field. Not part of this item: 49 older mathematics files hold several types and are named for none of them, though not for a field either (N57's rule).

### Program W: the unentered algorithm families — flow and matching, probabilistic structures, persistence, approximation, online (2026-12-22)
This detailed programme record is in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md#program-w-the-unentered-algorithm-families--flow-and-matching-probabilistic-structures-persistence-approximation-online-2026-12-22). Surveyed from xvpe's collections and algorithms crates: DSA is already more complete on classical sequential DSA, so the value is whole families it has never entered (confirmed empty by name). W1 (max-flow, min-cut and matching) is the recommended first batch; W11 (the concurrency wing) is deferred pending an owner decision.

### Program X: correct the bulk-written code and its coverage claims (2026-12-23)

Origin: a review of the code DeepSeek wrote for this repository up to 2026-12-23. The build and the full test suite were green throughout, so neither is evidence for any item here. Entries name types, not paths, because files are still being re-filed. **Confirmed** means the compiled C# library was run and gave the wrong answer shown. **Reported** means a reviewer found it by reading the code or by running a Python port of it, so reproduce it on the library first and drop the entry if it does not reproduce.

Rules for every item: start each fix with a test that fails on the current code and takes its expected value from outside the implementation (a hand-worked case, a brute-force check or a cited result). Fix the algorithm, not the test's expectation, unless the entry says the test is what is wrong. If a type cannot be made to do what its name and doc comment claim, rename it to what it does or delete it, and correct its coverage entry in the same change. DeepSeek does not do this work.

- **X1. Fix the confirmed wrong results (done, 2026-12-23).** Done when each case below is a passing test that failed before the fix.
  - Graphs and search:
    - **Fixed in `a2dbbc6bc`.** `JonkerVolgenantAssignment.Solve` on `[[1,2],[1,100]]` costs 101; the optimum is 3. The potentials are never updated and only free columns seed the search.
    - **Fixed in `a2dbbc6bc`.** `KargerMinCut` on a 5-cycle returns 0; the answer is 2. It counts distinct parent pointers instead of roots.
    - **Fixed in `a2dbbc6bc`.** `BidirectionalWeightedSearch.AStar` with edges 0→1 (1), 0→2 (5), 1→2 (2) and heuristic (3,2,0) returns 5; the answer is 3. Its stopping rule is only valid without a heuristic.
  - Hashing, sketches and circuits:
    - **Fixed in `a2dbbc6bc`.** `MaglevHasher` with `node-1`..`node-3` at the default table size 65537 throws `IndexOutOfRangeException`, because `next * skip` overflows `int`. Its test uses size 97.
    - **Fixed in `a2dbbc6bc`.** `KllSketch` never sorts before compacting: after 64 alternating 0s and 1s, `Quantile(0.99)` is 0.
    - **Fixed in `a2dbbc6bc`.** `CentroidQuantileSketch` always merges into one centroid, so every quantile is the mean. Nothing uses it; delete it or fix it. Deleted.
    - **Fixed in `a2dbbc6bc`.** `QuineMcCluskey.Minimize` picks its cover greedily: minterms {0,1,3,4} over three variables give 3 terms, and 2 are enough.
  - Logic, types and languages:
    - **Fixed in `502f174e7`.** `BelnapLogic`: True∧False gives Neither (should be False) and True∨False gives Both (should be True). The falsity markers are combined the wrong way round.
    - **Fixed in `502f174e7`.** `LinearSequentCalculus.Derivable` proves `A⊸B ⊢ B` and cannot prove `A, A⊸B ⊢ B` in linear mode. The search is exact now, without depth or context limits; contraction without exchange is undecidable and is refused. Relevant sequents can still take very long: about 1 in 5,000 random small ones ran past half a second.
    - **Fixed in `502f174e7`.** `HindleyMilner.Infer` generalizes variables that are still in the environment: `λx. let y = λz. x z in y` infers `(a→b)→(c→d)`; it should be `(a→b)→(a→b)`.
    - **Fixed in `502f174e7`.** `SystemF.Infer` gives `(ΛX.λx:X.y)@Y` with `y:Y` the type `Y→∀Y'.Y'`; it should be `Y→Y`. Application now also accepts types that differ only in bound names.
    - **Fixed in `502f174e7`.** `NaturalDeduction.Verify` lets a discharged assumption be used again, so `assume P`, `P→P` discharging it, then `P` by elimination verifies as a proof of `P`. A bare `assume P` also verifies; the checker never reports open assumptions. `Verify` now means a closed proof, and `OpenAssumptions` reports what a derivation rests on.
    - **Fixed in `502f174e7`.** `EarleyParser.Accepts` says it handles any context-free grammar but rejects the empty string for S→AA, A→ε. `CykParser.Accepts` says it handles unit rules but rejects `a` for S→A, A→a. `CykParser` refuses a rule with no symbols or more than two instead of ignoring it.
    - **Fixed in `502f174e7`.** `BuchiAutomaton.AcceptsUltimatelyPeriodic` walks the cycle once. On `a^ω` it accepts 0→1*→2→2 (the accepting state is left for good) and rejects 0→1→2*→0 (it is revisited forever).
    - **Fixed in `502f174e7`.** `DefaultLogic.Extension` with facts {a}, rule a:¬c/b, then rule a:¬z/c returns {a,b,c}; it should be {a,c}. It never rechecks a rule that has already fired. A theory with no extension gives null, and mutually blocking rules resolve in favour of the earliest.
    - **Fixed in `502f174e7`.** `PcpVerifier.VerifyColoring` does not check the colour range: K4 coloured 0,1,2,3 passes as a 3-colouring.
    - **Fixed in `502f174e7`.** `AgmBeliefRevision.Revise` by p and then by ¬p does not entail ¬p. Its old test asserted `int.MaxValue` for a world the evidence rules out, which is what made this impossible.
  - Games, economics and probability:
    - **Fixed 2026-12-23.** `BayesianGame.IsPureEquilibrium` uses type index `1` where it means `typeOne`, and loops over player one's action count for player two. It rejects a strictly dominant profile.
    - **Fixed 2026-12-23.** `AssetPricing.IsArbitrageFree` accepts a risk-neutral probability of 0 or 1: u=1.2, d=1.0, r=0 returns true. `BinomialOptionPricing.CallValue` accepted the same boundary and now refuses it.
    - **Fixed 2026-12-23.** `RiskMeasures.ValueAtRisk` rounds `Floor((1−c)·n)` wrongly in floating point: 10 returns at 90% pick the worst one, and 20 at 95% pick the second worst. CVaR inherits it. Both tails hold exactly one observation, so both now give the second worst: the smallest loss l with P(L > l) ≤ 1 − c. Only the first of the two outputs was wrong.
    - **Fixed 2026-12-23.** `BellmanContraction.Solve` at discount 0.999 throws after 10,000 iterations; v = 1 + 0.999v has the answer 1000. It also stopped on a small step rather than a small error; both bounds now come from the discount.
    - **Fixed 2026-12-23.** `WeightedDistribution` sums its weights in `int`: two weights of `int.MaxValue` give total probability −4.7e-10.
  - Information, coding and control:
    - **Fixed 2026-12-23.** `NetworkInformationModels.GaussianMacSumCapacity` uses (√P₁+√P₂)²: P₁=P₂=N=1 gives 1.161; it should be 0.792. Its test asserts the wrong value.
    - **Fixed 2026-12-23.** `InformationInequalities.Ingleton` tests a different inequality. It should be I(A;B) ≤ I(A;B|C) + I(A;B|D) + I(C;D).
    - **Fixed 2026-12-23.** `Modulation.Qpsk` says it is Gray-coded, but some neighbouring points differ in two bits.
    - **Fixed 2026-12-23.** `TransferFunction.IsStable` calls (s²+3)(s+5) stable, although it has poles on the imaginary axis, and s²+10⁹s+1 unstable, although both poles are negative. The root finder's rounding decides the answer. `RouthHurwitzCriterion` now decides it exactly from the coefficients, and `PolynomialRoots` keeps the small root of a widely split quadratic.
    - **Fixed 2026-12-23.** `SignalFlowGraph.MasonGain` returns 1 whenever source and sink are the same node; a self-loop of 0.5 should give 2.
  - Algebra, geometry and numerics:
    - **Fixed in `f8b77bf30`.** `SubstitutionModels.MatrixExponential` said it used scaling but was a plain 40-term Taylor series: the Jukes-Cantor exp(Q·15) had diagonal 3331.776 instead of 0.25. `MatrixExponential.Of` replaces it and matches the closed form to 1e-13 for times from 0.1 to 200.
    - **Fixed 2026-12-23.** `S3RepresentationRing.TensorProductFormal` drops the cross terms, so (trivial − sign)² is 0; it should be 2·trivial − 2·sign.
    - **Fixed 2026-12-23.** `SymplecticModels.LegendreHamiltonian` searches velocities only up to 4: v²/2 at p=10 gives 32; it should be 50.
    - **Fixed 2026-12-23.** `FixedPoint.FromInt(2^40, 32)` returns 0 instead of throwing, because `checked` does not cover `<<`. The surreal-number code in `PartizanGames` had the same fault in addition, and `1` compared equal to `1/2^128`; both are fixed.

- **X2. Reproduce, then fix, the reported wrong results (done, 2026-12-23).** Done when each entry is either a failing test followed by a fix, or struck with the output that disproves it. Every entry pointed at a real defect. Two described it wrongly and are marked corrected.
  - Logic, types and rewriting:
    - **Fixed 2026-12-23.** `DependentTypeChecker` had no capture avoidance, did not check that a lambda's domain is a type, and did not convert terms that differ in bound names. It also skipped the domain of a binder that shadows the substituted variable, and confused an outer variable with a binder of the same name. Random terms now agree with an evaluator that never substitutes.
    - **Fixed 2026-12-23.** `SystemF` let ΛX quantify over an X that is free in the environment, so `(ΛX. x)@Int` with `x : X` had type `Int`. The binder is now renamed, and the type is `X`.
    - **Fixed 2026-12-23.** `UnionFindUnifier` succeeded on `a=b` and on `{x=a, y=b, x=y}`. It also ignored arguments, so `f(a)=f(b)` succeeded; it now refuses terms that are not flat.
    - **Fixed 2026-12-23.** `RewriteSystem`: outermost normalization never rechecked the root, `IsConfluentOn` was wrong in both directions, and f(?x)→g(?x) recursed forever. Confluence is now decided over all reducts, and `IsConfluentOn` throws when there are more than its limit.
    - **Fixed 2026-12-23.** **Corrected:** the type is `RdfOntology`, not `OntologyReasoner`. Its `inverseOf` worked one way only, and `subPropertyOf` was not transitive.
  - Automata:
    - **Fixed 2026-12-23.** The regex compiler gave the empty regex the empty string. `Minimize` also kept unreachable and dead states, and `SyntacticMonoid` threw on automata with missing transitions. **Reopened and fixed 2026-12-24:** with the smallest automaton of the empty language, `SyntacticMonoid` gave 2 elements. It gives 1 now, for the empty language and for `a*` over {a}. It also minimizes first, so an automaton with states to spare gives the same monoid.
    - **Fixed 2026-12-23.** `RegularLanguageClosure`: union and complement were wrong for partial DFAs. They now start from `Dfa.Completed`.
    - **Fixed 2026-12-23.** `PushdownAutomaton` did not terminate on a Z→ZZ ε-loop. It now tabulates where each stack symbol can be popped, which is finite.
    - **Fixed 2026-12-23.** `FormalLanguageFacts` never pumped down.
    - **Fixed 2026-12-23.** `ElementaryAutomata` labelled 224 rules "Complex". Every rule now has the class of its family in table 2 of Martínez, "A Note on Elementary Cellular Automata Classification" (arXiv:1306.5577).
    - **Fixed 2026-12-23.** The parsers could not read nonterminals with more than one character. `GrammarRule.Right` is now a list of symbols.
  - Graphs, search and geometry:
    - **Fixed with X1 in `a2dbbc6bc`.** `KargerMinCut` on `(3, [(0,0)])` never ended; it returns 0.
    - **Fixed 2026-12-23.** `IdaStar` never reported "unreachable" when it could reach a cycle; it overflowed the stack.
    - **Fixed 2026-12-23.** `MinCostFlow` looped on negative cycles. It fills them first, and matches every integral flow on small random networks.
    - **Fixed 2026-12-23.** `Epa` in `ConvexCollision` gave 2.0 for two identical unit diamonds; it gives √2. Random triangles match the separating-axis depth.
    - **Fixed 2026-12-23.** `Morphology.Dilate` did not reflect the structuring element, so it was not adjoint to erosion.
    - **Fixed 2026-12-23.** `ConvolutionKernels.Convolve` computed correlation. It now convolves, and `Correlate` does what it did before; the Sobel and Laplacian stencils use that.
  - Statistics, learning and games:
    - **Fixed 2026-12-23.** `SampleLikelihood.IsSufficient` treated 0/0 as equal, and `MaximumLikelihood` and `LikelihoodRatioStatistic` underflowed with many observations. All three now compare logarithms.
    - **Fixed 2026-12-23.** The decision tree in `ClassicLearning` collapsed XOR plus a constant column, because the constant column ties with the useful ones.
    - **Fixed 2026-12-23.** "Iterated strict dominance" in `NormalFormGames` was one pass of weak dominance over rows only.
  - Statistics and sketches:
    - **Fixed 2026-12-23.** **Corrected:** `GreenwaldKhannaSketch` did not exceed its own `RankErrorBound`, because that bound was 2εn. Its error did reach 2.00 εn, twice the εn that Greenwald and Khanna guarantee and that its parameter names, and it lost the minimum. The bound is now εn, and it holds.
    - **Fixed 2026-12-23.** `TDigestSketch` had its scale limit inverted, so its centroids were heaviest at the two ends, where they should be lightest.
    - **Fixed 2026-12-23.** `CountSketch` took its sign from bit 63 of a 32-bit hash, so all items of a row had the same sign and errors never cancelled.
    - **Fixed 2026-12-23.** `RiskMeasures.ConditionalValueAtRisk` was the tail conditional expectation, not expected shortfall, and its test asserted the first. Six returns at 80% gave −0.15; Rockafellar and Uryasev's definition gives −0.183.
  - Linear algebra, control and physics:
    - **Fixed 2026-12-23.** `MatrixRank` used an absolute 1e-12 tolerance, so `StateSpaceModel.IsControllable` was often wrong. **Reopened and fixed 2026-12-24:** the first fix made the rank relative to the matrix, and that still misjudged sparse systems. A = [[−3,0,0],[2,3,0],[2,0,0]] with B = (−3,1,0) was called controllable, although B, AB = (9,−3,−6) and A²B = −3AB span only a plane. The rank is now computed exactly from the stored values. 20,000 random integer systems with three states agree with the determinant of [B, AB, A²B]. **One expectation is reversed.** [[0.1,0.2],[0.3,0]] with B = (1,1) was expected to be not controllable, as if 0.1 + 0.2 were 0.3. The stored doubles do not add up to the stored 0.3, so the system as given is controllable, and the test now says so. The uncontrollable cases use [[1,2],[3,0]], whose entries are exact.
    - **Fixed 2026-12-23.** `OpenLoopResponse.NyquistEncirclements` threw for integrators and missed slow dynamics. It now counts the turns exactly with `SturmChain` and samples nothing, so its range and sample-count parameters are gone.
    - **Fixed 2026-12-23.** `GroundEnergy` and `SemidefiniteProgramming` were inaccurate with repeated eigenvalues. Both use `SymmetricSpectrum`, which `GraphLaplacian.Spectrum` now shares; that method stopped after 100 rotations whether or not it had converged.
    - **Fixed 2026-12-23.** `GroebnerBasis.Reduce` reduced leading terms only.
    - **Corrected 2026-12-23.** `GhzNonlocality` applied −Y. No output was wrong: Y occurs in pairs in every term, so the sign cancels and no test can tell the two apart.
  - Systems and text:
    - **Fixed 2026-12-23.** `BidirectionalText` misordered digits after Hebrew, and its test asserted the wrong order. It now follows rules W1 to W7, N1, N2, I1, I2, L1 and L2 of UAX #9. A one-time run over Unicode's `BidiTest.txt` gave 0 wrong results in the 45,292 cases without embedding controls, paragraph separators or boundary neutrals, which it does not implement.
    - **Fixed 2026-12-23.** `MvccStore` had no write-write conflict check. `TryCommit` lets the first committer win.
    - **Fixed 2026-12-23.** The R-tree's "quadratic" split was not Guttman's quadratic split.
    - **Fixed 2026-12-23.** `RrbVector` reached depth 997 after 1000 appends. It is now a relaxed radix tree whose leaves are all equally deep.
    - **Fixed 2026-12-23.** A duplicate `AddReference` leaked in `ReferenceCountingCollector`. A freed object also kept its references, and removing a root that was none lowered a count.
    - **Fixed 2026-12-23.** `InteractiveProofs` denied AC⊆NC.

- **X3. Replace or remove the hollow stand-ins and the tests that cannot fail (done, 2026-12-24).** These returned a constant, repeated their input or computed one side twice, so a covered topic has no implementation behind it. Done when each type computes what it claims or is gone, and each listed test fails if its subject is broken on purpose.
  - Each entry gives what was wrong and the answers its tests now expect. Afterwards 107 deliberate faults were put into the new code, one at a time. The tests caught 104, and a case was added for each of the other three.
  - Learning, choice and economics:
    - **Fixed 2026-12-24.** `NoFreeLunch.ExpectedAccuracy` ignored the prediction. It now runs a learner on every labelling of six points with three of them known: majority, minority and nearest-neighbour learners all give 1/2. Over the two constant labellings the majority learner gives 1 and the minority learner 0.
    - **Fixed 2026-12-24.** `ExpectedUtility.Theorem` was a string. `SatisfiesIndependence` checks the axiom over all lotteries on three outcomes in steps of 1/8: true for expected utility, false for a rule that adds a bonus for certainty (Allais).
    - **Fixed 2026-12-24.** `LimitTheorems` restated its theorems. `DeviationProbability` sums the binomial tails: 1/2 for two fair tosses missing the mean by half a head per toss or more, and 37/64 for three tosses at 1/4 and a margin of 1/4. `DistanceToNormal` is 0.341345 for one fair toss and 0.039795 for a hundred.
    - **Fixed 2026-12-24.** `EnvelopeTheorem` and `EnvelopeCorollaries` returned `utility`, `price/2`, `income/price` and `a*b`. They now optimize and differentiate. px − x³/3 at p = 4 has the choice 2 and the derivative 2. Cost 4√(pq) at prices (1,4) gives the demand (4,1), profit p²/(4w) at (4,1) gives the plan (2,−4), and a utility with shares 1/4 and 3/4 at prices (5,3) and income 100 gives the demand (5,25).
    - **Fixed 2026-12-24.** The fourth corollary, Myerson's, is now `SingleParameterMechanism`. A posted price of 2 against the values 1, 2 and 3 pays (0,2,2), has the virtual values (−1,1,3) and earns 4/3. Serving the positive virtual values earns the most of all monotone rules in steps of 1/4.
    - **Fixed 2026-12-24.** `DualitySpine` returned closed forms. It now optimizes over given choices: the cost q²/2 is recovered from its profits, and the costs 0, 5, 6 come back as 0, 3, 6, their convex hull.
    - **Fixed 2026-12-24.** `SocialChoiceAxioms` had no independence of irrelevant alternatives. `RespectsIndependence` is true for a dictator and false for the Borda count. `IndependentWelfareRule` goes through all rules over three alternatives that satisfy unanimity and independence and keeps those that never cycle: for 1, 2 and 3 voters exactly the 1, 2 and 3 dictatorships.
  - Computability, logic and complexity:
    - **Fixed 2026-12-24.** `RiceReduction` was `halts ? a : b`. It now builds the program that first runs a Turing machine and then the target, and any property that tells the target from a program that never halts answers whether the machine halts.
    - **Fixed 2026-12-24.** `UndecidabilityModels` diagonalized a table it was given. `HaltingTable` now runs three machines on three words: rows (1,0,0), (1,1,1), (0,0,0), diagonal row (0,0,1).
    - **Fixed 2026-12-24.** `InfinitaryLogic.OmegaRule` checked a finite list. `Proves` checks a proof that gives a premise for every number: "for every n there is an m > n" is proved by the witness n + 1 and not by n or by 10. `Search` cannot settle that sentence and says so.
    - **Fixed 2026-12-24.** `QuantumInteractiveProof` was `QmaVerifier` under another name. It now tells two states apart: probability 1 for orthogonal states, 1/2 for equal ones and 0.853553 for |0⟩ and |+⟩.
    - **Fixed 2026-12-24.** The commitment in `InteractiveProofs` was compared with itself. The prover now commits before it sees the challenge, and a prover that names another colour when it opens is rejected. A bad 3-colouring of K4 passes one round with probability 5/6.
  - Quantum and physics:
    - **Fixed 2026-12-24.** `ShorReduction` was trial division. It now measures the order: for 7 modulo 15 the outcomes 64 and 192 of 256 give 4, and 0 and 128 give nothing. 15, 21, 33, 35 and 22 are factored; 7, 9 and 13 give no factor.
      - Reopened and fixed 2026-12-24. It accepts a modulus up to 63 but measured 8 bits, and for 76 pairs of base and modulus no outcome of 8 bits gives the order. `Factor(41)`, `Factor(53)` and `Factor(61)` threw instead of giving no factor. It now measures 9 bits.
      - A test reads all 512 outcomes for every base and modulus up to 63: some outcome gives the order and none gives anything else. The order of 6 modulo 41 is 40, and no outcome of 8 bits gives it.
      - The transform of a register whose size is a power of two now uses `FastFourierTransform`, tested against the matrix entry by entry.
    - **Fixed 2026-12-24.** `AdversaryMethod.OrSpectralBound` gave 32 for ten bits, and its test expected that. The bound is √n for the or of n bits and n for their parity.
    - **Fixed 2026-12-24.** `StandardModelContent.GaugeGroupHasFundamentalDimensions` looked for substrings, and its test expected that. `GaugeAnomalies` sums the charges of the five multiplets exactly: all sums are 0, and leaving out a multiplet or moving any hypercharge by 1/6 breaks one.
    - **Fixed 2026-12-24.** `DiracIndexSpine` computed one sum twice. It now counts the kernel of d + d* in each degree: (1,1) for a circle, (1,0,1) for a sphere and (1,2,1) for the torus with seven vertices.
    - **Fixed 2026-12-24.** `HeisenbergLieAlgebra` multiplied its Jacobi terms by 0. The axioms are now checked on structure constants: true for this algebra and the cross product, false after [P,Z] is changed to P.
    - **Fixed 2026-12-24.** `TsirelsonBound.Correlator` returned a constant. It is now cos(α − β) from the Bell state. The best angles reach 2√2, and no pair of angles on a grid of 169 exceeds it.
    - **Fixed 2026-12-24.** `UniversalGateSets.SolovayKitaev` was a string and is gone. `ReachableRotations` counts products of gates: 4 for S, 24 for H and S, and more with every added length for H and T.
    - **Fixed 2026-12-24.** `SpacetimeLaws` were strings. `IsFreeFall` accepts straight lines in flat space and great circles on a sphere, and rejects a circle of latitude. `StressEnergy` of a static sphere of radius 2 has the energy density 1/(32π).
    - **Fixed 2026-12-24.** `YangMills.AbelianFieldsCommute` returned true. The curvature of the potentials 3iσx and 5iσy is −30iσz, a pure gauge potential has curvature 0, and a change of frame g turns F into g⁻¹Fg.
  - Dynamics, chemistry, geometry and circuits:
    - **Fixed 2026-12-24.** `IsLyapunov`, now in `LyapunovFunction`, accepted V ≡ 0. V has to be 0 at the equilibrium and positive elsewhere, and the equilibrium has to stay put.
    - **Fixed 2026-12-24.** `ChemistryModels.IsAromatic` counted ring atoms. `HuckelCycle.IsAromatic` takes atoms and electrons: true for (6,6), (5,6), (3,2), (7,6) and (8,10), false for (4,4), (5,4), (8,8) and (3,4).
    - **Fixed 2026-12-24.** "MPR" in `ConvexCollision` sampled angles. `Mpr` is now a portal search. For discs of radius 1 and 2 the depth is 3 minus the distance of the centres; for triangles it is the overlap along the normal of one of their sides, which can be more than the least one.
    - **Fixed 2026-12-24.** The high-level synthesis in `CircuitDag` was a ripple-carry adder. `HighLevelSynthesis.Lower` builds a circuit for any formula in +, −, × and ÷, checked against evaluating it on all inputs of three and four bits. Multiplying by 4 costs one gate.
    - **Fixed 2026-12-24.** The CDCL solver in `Rewriting` counted one-level backjumps as non-chronological. **One expectation is reversed.** Three pigeons in two holes was expected to need a backjump, but its only conflict undoes one decision, so the count is 0. The clauses (7∨1)(8∨2)(9∨3)(¬1∨¬3∨4)(¬1∨¬3∨¬4) skip the choice of 2 and count 1; without (8∨2) they count 0.
  - Tests that could not fail:
    - **Fixed 2026-12-24.** `QuantumModelsTests` compared values near 1e-34 to 15 decimal places. It now compares ratios: 1.2264e-10 m for an electron after 100 volts, 6.0247e-20 J for the lowest level of a 1 nm well, 2.417989e14 Hz for a work function of 1 eV.
    - **Fixed 2026-12-24.** The tests for fault detection and floorplans asserted little. Every fault of a full adder now needs an input that gives a wrong sum, and the one redundant gate of 4·x at three bits has no test for stuck at 0. Two blocks of 2×7 and 3×1 give 5×7 side by side and 3×8 stacked.
    - **Fixed 2026-12-24.** Asserts that a theorem's text is not empty are gone from `ComplexityBridgesTests`, `FormalLanguageFactsTests`, `QuantumComplexityTests` and `TuringDegreeTests`.
  - Fixed in `d066ea20e`, with the answers its tests expect:
    - **Fixed 2026-12-23.** `IsOrthogonalCyclicSubgroup` took an order and was always true. `PointGroupModels.IsPointGroup` takes the operations: true for the four rotations of C4; false when one is missing, when a stretch by 2 is added, or for a 2×2 matrix.
    - **Fixed 2026-12-23.** `IsShortExactExtension` was always true. It now asks `ShortExactSequence.IsExact` about the whole group, and is true for tori of side 2, 3 and 4. For C2 → C4 → C2 with `value % 2` as the second map, `IsExact` is true when the first map is `2 * value` and false when it is `value`.
    - **Fixed 2026-12-23.** `ChiralityModels.LinkingNumberShowsChirality` replaces `IsTopologicallyChiral`. Linking number 1 or −1 with both rings directed gives true; 1 without directed rings, and 0, give false, which means only that the linking number does not decide it.
    - **Fixed 2026-12-23.** `MathematicalChemistryTests` states expected values: projecting (1, 2, 3) onto the three irreducible representations of S3 gives (2, 2, 2), (0, 0, 0) and (−1, 0, 1). Breaking its subjects on purpose, one change at a time, fails a test each time.
  - Found while the entries above were checked, and fixed in `c5d830d13`. 35 deliberate faults were put into the new code, and the tests caught each one.
    - **Fixed 2026-12-24.** `ChiralityModels.IsChiral` took a flag and returned its negation. It takes the point group: true for the identity alone, C3 and the twelve rotations of the tetrahedron; false with a mirror, an inversion, or the fourfold rotation-reflection S4, whose group has neither.
    - **Fixed 2026-12-24.** `ReactionNetworkCrownLaws` was given every fact by the caller. `Deficiency` and `IsWeaklyReversible` read the network: A ⇌ 2B with A + C ⇌ D → B + E → A + C has deficiency 0 and is weakly reversible, and without its last reaction it is not. 2X ⇌ 3X with X ⇌ 0 has deficiency 1. `GuaranteesUniqueStableEquilibrium` replaces `HasUniqueStableEquilibrium`, because false means only that the theorem does not promise one.
    - **Fixed 2026-12-24.** `JahnTeller.PredictsDistortion` took two flags and returned `a && !b`. It works out the vibrations from the atoms and the point group and looks for one that lowers the symmetry and couples to the state: true for the degenerate states of a ring of three or four atoms, methane and SF6, false for their non-degenerate ones and for every state tried of CO2 and HCN. `MolecularVibrations` gives A1 + E + 2T2 for methane and four modes for CO2.
    - **Fixed 2026-12-24.** `ShellFilling.RepresentationDegeneracy` was the same formula as `Capacity`, and is gone. `Subshells` splits the SO(4) representation of a shell under the rotations, which gives 0 to n − 1, and `Capacity` adds those up: 2, 8, 18, 32.
    - **Fixed 2026-12-24.** `CrystallographicRestriction.IsAllowed` looked an order up in a fixed list. It now asks whether Euler's totient is at most 2, and agrees with the trace being whole for every order up to 60.
  - Left as they are:
    - Theorems kept as text, which compute nothing and are tested by nothing: `ComplexityBridges`, `FormalLanguageFacts.Decidability`, `UndecidabilityTheorems`, `ProofTheorems`, `FirstOrderTheorems`, `ProvabilityTheorems`, `WelfareTheorems`, `IntertemporalTheorems` and `ComplexityTheorems`. No requirement may count one as its implementation (X4).
    - The message of `6aa36a822` says that `RegistrationLawTests` hung and was not checked. The machine's virus scanner was holding up every process; run again on that commit, the tests passed in 8 seconds.

- **X4. Reset the coverage claims that were matched by word (done, 2026-12-24).** 363 of the 445 requirements in [WORKLIST-REQUIREMENTS.json](WORKLIST-REQUIREMENTS.json) said `covered`, 154 of them because `d3d935aff` had matched words of their text to a symbol: Hindley-Milner inference to Minesweeper inference, the Chomsky hierarchy to a bounding-volume hierarchy, prospect theory to K-theory. Done when no `covered` entry rests on a word match, and the `field-coverage` command reports the lower, true count.
  - The true count is 182 covered, 130 witnessed, 23 partial, 9 missing, 98 context and 3 out of scope. In [COVERAGE-OUTLINES.json](COVERAGE-OUTLINES.json) 37 items are covered instead of 78, 143 witnessed, 9 partial and 3 out of scope.
  - Every entry was read against its symbol and test, not only the 154. `covered` now means that the type computes the named thing for any finite input of its kind. `witnessed` means that only an instance, a table or a small case exists, `partial` that a named part is absent, and `missing` that nothing is there. Each note says what is absent.
  - Requirements and outline items that name the same symbol for the same subject agree at the weaker status. Items of one engineering field no longer cite the type of another.
  - The audit now also fails when no listed test uses the named symbol. 24 of the old entries failed that rule. It cannot tell whether a symbol is the right one; that still takes a reader.
  - Wrong results found by the reading:
    - `PacLearning` had a sample bound that was too small: 46,504 for a dimension of 10, an error of 0.1 and a risk of 0.05, where the Vapnik-Chervonenkis inequality it cites needs 88,053. It now returns the least size that satisfies the inequality.
    - `InvariantCatalog` called the character table of S3 icosahedral. Its test now computes every invariant in the catalog with an engine instead of comparing the catalog with itself.
    - The tests of `Concentration` compared formulas with themselves. All four bounds are now compared with exact binomial tails in 2,700 cases.
  - Left as they are: `StandardModel` still describes its groups in strings, 49 older files of the mathematics tree are named for none of their types, and the learning index does not say where a concept came from.

- **X5. Implement what X4 found missing (done, 2026-12-24).** X4 left 9 missing and 21 partial requirements, about 30 topics that no code computed. Each becomes a structure or an algorithm filed by what it is, not by its field, with expected values from outside the implementation. Done when each requirement below is `covered` or `witnessed` for what the code really does, or is struck because the owner does not want it.
  - Decisions and fixed points, done: `LanguageEquivalence` (r345, r350), `QLearning` (r297), `ProspectPreference` (r318, r322), `ExchangeEconomy` (r280, r285), `MeanVariancePortfolio` (r163) and `SupportVectorMachine` (r061). The last two are one quadratic program, `PairwiseQuadraticMinimizer`.
  - Networks, linear maps and spectra, done: `ScrewChain` (r164), `StandingWaves` (r170) and `AmplifierNetwork` (r151). `LinearSystem` replaces three private copies of Gaussian elimination.
  - Circuits, done: `SimulatedAnnealing` with `FloorplanAnnealing`, `QuadraticPlacement`, `MinCutPlacement` and `HypergraphBisection` (r149), `BoundedModelChecking` over `CircuitEncoding` (r155), and `PathOrientedTestGeneration` with `ScanChain` (r156).
  - Two faults in the code of the first three groups, found by a second session and fixed on 2026-12-24: `LinearSystem` returned solutions of singular systems whose rounding was not exactly 0, and the stopping rule of `PairwiseQuadraticMinimizer` depended on the unit of the objective. Both now measure rounding against the size of the terms that were added up.
  - Logic and types, done: `SeparationAlgebra` (r182), and strictly positive signatures with their inductive and coinductive types in the dependent type checker (r199, r204; indexed families are absent).
  - Ordinals and infinite combinatorics, done as far as they are computable: `OrdinalWord` decides club and stationary for sets that a word with infinite repetitions describes, and `DiamondSequence` shows that no sequence of guesses works on the natural numbers (r194, r198). A diamond sequence on ω₁ cannot be built, since the usual axioms do not settle whether there is one. `KleeneNotation` is Kleene's O (r217).
  - Computability and complexity, done: `InfiniteTimeMachine` on a finite tape and `OrderedRingMachine`, the machine of Blum, Shub and Smale (r219); `RandomizedDecider` for RP, coRP and BPP and `WeightedSatisfiability` over `WeftCircuit` for W[1] and W[2] (r227).
  - Words, done: `PostCorrespondence` carries the halting of a machine over to tiles and to a pushdown automaton, which is why no algorithm decides whether two context-free grammars have the same words (r350). `WeightedTransducer` composes over any semiring (r339).
  - Study, done. The math problem corpus is synced: the `sync-corpus` command writes 91 classes of elliptic curves and the characters of seven groups from LMFDB, and 77 surfaces from the Manifold Page, and the tests compute them again (r101, r103). Two engines were missing for that: `SymmetricGroupCharacters` and `GluedTriangles`. Exercises over the corpus are graded in three parts, value, law and reason (r114). `StudyPlan` says what to study next from the practice log and the concept graph (r104, r113), and `ReviewQueue` with `SuperMemoTwo` or `LeitnerBoxes` when to review again (r116).
  - Three faults found on the way and fixed: `EllipticCurveZeta` counted points wrongly over extension fields of large degree, from about 54 for a curve over 5 elements, because its power sums overflowed 64 bits. `SpaceCurves` accepted pieces that cover each other, and never answered for a curve that stays at one point (both found by a second session).
  - A fault in this item's own code, found by the second session after it was committed and fixed on 2026-12-24: `ReviewQueue` took an answer on a later day for a repeat of an earlier weak one, so it named a day in the past, or threw with a bucketed queue.
  - The count is now 201 covered, 143 witnessed, 98 context and 3 out of scope; nothing is partial or missing. The 143 witnessed ones, r114 among them, compute an instance, a table or a small case, and each note says what is absent.
  - Topology, done: `SpaceCurves` finds the crossings of curves in space. `JonesPolynomial` shows the chirality of knots and catenanes, though not of every chiral one, and `MobiusLadder` that of Möbius molecules by Simon's number (r7e of the chemistry objective). Adding that number up over neighbouring rungs gives Flapan's theorem for every odd number of rungs.

### Program Y: one compositional system (owner, 2026-12-24)

This detailed programme record is in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md#program-y-one-compositional-system-owner-2026-12-24). Mathematics, data structures and algorithms stop being separate parts of the library: every structure is defined by what sets it apart from its parent, and at least one version of it is built from that parent. The order is batch 1 (one check for cycles between families in place of the tier matrix), batch 2 (ten proofs, no file moves), batch 3 (nomos sees it, rules N147 to N172), batch 4 (one family at a time) and batch 5 (domains, views and measurement).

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

- **Does `Domain/` hold only world-facts, or also operations hardwired to a domain value?** What:
  `Permutation` (the value) and `PermutationCycles` (sign, order, cycle decomposition — algorithms over
  it) both sit in `Transformations/Permutations/`, while `StabilizerChain`
  (Schreier-Sims, another algorithm over permutations) sits in `Algorithms/PermutationGroups/`, and the
  symmetry canonical forms sit in `Domain/Mathematics/Symmetry/`. Why: §13.5 (operations hardwired to one
  representation co-locate) justifies `PermutationCycles` beside `Permutation`, but §17.6 describes
  `Domain/` as "what a problem says about its world" — facts, not algorithms — so the noun/verb split
  reappears at the Domain tier and one concept's value and operations land in three folders. Options:
  (a) keep `Domain/` as facts-plus-hardwired-operations and record that rule (recommended: it is §13.5 and
  §13.6 already in force, restated); (b) move hardwired operations out of `Domain/` to `Algorithms/`,
  leaving `Domain/` values-only. Recommendation: (a) — record the rule, don't move code; (b) relocates
  `PermutationCycles` and the symmetry forms for symmetry's sake, against §13.5.
  **Answered 2026-12-22: (a).** Domain holds a topic's objects, facts and capabilities; Algorithms
  holds its engines — the computations over them, generic over a capability (`IBinaryInteger<T>`,
  `IPrimeModulus`) or composing one. The four math folders in `Algorithms/` (`NumberTheory`, `Geometry`,
  `LinearAlgebra`, `PermutationGroups`) are engines, not duplicates of their `Domain/Mathematics/`
  counterparts: the same topic appears in both tiers by design, once per register. The rule lands in
  §17.6.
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
  (`Products/Sequences/`) is an empty refinement of `IMutableRandomAccessSequence<Element>`. It
  adds no member, and both laws its comment states - constant-time `Get` and `Set`, and a store
  behind a reference so every copy of a struct witness sees each write - are already stated by
  `IRandomAccessSequence` and `IMutableRandomAccessSequence`, whose own comment names the write half
  as the sorting domain's. Its one stated reason is §5's domain-reuse rule as §11.1 applies it
  (sorting names its own contract), written before the 2026-12-04 sequence refinement and before R1
  put both contracts in `Products/Sequences/`. Its witnesses are `ArrayIndexedSequence` and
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
| Language | The morphology layer between the existing phonetics and orthography and a later syntax: word classes (parts of speech), grammatical features (number, person, tense, polarity, modality, register, variety), and inflection (regular rules and irregular tables, lemma → forms) as `Domain/Language/` facts, from xvpe's linguistics-lexicon as a reference not a template (2026-12-22 survey); construction grammar (slots, frames, speech acts) noted and deferred as a larger, theory-laden step. **Built 2026-12-24** (ARCHITECTURE §17.10): the open word classes, number, person, tense, degree and variety, and the inflection of nouns, verbs, adjectives and auxiliaries, whose negative forms are the one place polarity inflects. Modality and register mark no form of a word, so they wait for a lexicon that needs them |
| Devices | The next problem devices beside the compass, locks and keypads, each holding only its defining facts, never the arithmetic or geometry those facts feed. An analog clock is its rates — twelve hours, sixty minutes, the hour hand at 1/720 of a rotation a minute and the minute hand at 1/60, the 1:12 ratio — with hand positions as fractions of the rotation; the angle between the hands is a geometry fact (the smaller arc between two radial positions) composed with the clock, not a clock fact (LC 1344, 539). A deck of cards is suits × ranks and composition (LC 384); a measuring jug is capacity and fill/pour (LC 365); a balance scale is its three outcomes (a maybe); the elevator is deferred. A device is modularized by its distinguishing property — a clock is fixed rates over a rotation, not angles — so degrees, arcs, the shuffle and the weighing bounds stay in their own domains. Clock placement Devices vs `Science/Time/` (calendars live there), cards Devices vs Games; per §17.6c a clock is a face model, not a time source. **Built 2026-12-24** (ARCHITECTURE §17.10), all but the elevator: the clock and the jugs under `Devices/`, the balance beside them, since weighing plans read its three outcomes, and cards under `Games/`, since a pack is what games are played with and measures nothing |
| Computing | The byte-level representation facts that bridge `Language` and `Binary`, split by distinguishing property: character encoding — Unicode code points, UTF-8's variable-width leading/continuation bytes, UTF-16's surrogate pairs, and the ASCII-is-a-prefix fact — as the byte facts, with the code-point-to-character assignment staying in `Language`, ASCII/UTF-8/UTF-16 as the instances, ANSI code pages as the legacy single-byte facts, the BOM as the endianness tie, and encode/decode as the `Algorithms/` bijection with the round-trip law; the other IEEE widths `Binary16` and `Binary32` beside `Binary64` (B6's recorded gap); and endianness (byte and bit order) as a small extension of `Binary/BitWidths`. Computer architecture is split by the structural/behavioral cut: the behavioral simulators (cache line, memory hierarchy, TLB, pipeline, ROB) stay deferred — simulators, not facts — but structural circuits and EDA are a direction (the Circuits and EDA note); branch prediction stays in the W13 secondary note. **Built 2026-12-24** (ARCHITECTURE §17.10): the encodings, the codec, the byte order marks, byte order and the other float widths. LC 190 keeps bit order as its own reversal, the one consumer it has |
| Science | The empirical-world facts beside `Dna` and `Time/Calendars`: the chemical elements (symbol ↔ atomic number ↔ name — the identity facts) and the chemical formula notation — a formula is a nested `(element, count)` with parenthesized groups, denoting a multiset of atoms (`H2O` ⟼ {H:2, O:1}), the notation a domain fact parallel to `IPathNotation` while its parser is an `Algorithms/` engine; the DNA complement relation (A↔T, C↔G — the fact reverse-complement's `Algorithms/` operation reads); the genetic code (codons → amino acids and stop, the table `Dna` seeds) and the amino acids it maps to (the twenty, by name and 1- and 3-letter codes — the identity facts); and crystallography — the 14 Bravais lattices in 7 crystal systems as witnesses of the geometric lattice and space-group symmetry. Identity is never behavior: an element's valence, bonding and reactions are chemistry theory; the central dogma as a process, protein folding, and amino-acid biochemical properties are biology theory — all out of scope, and molar-mass is an algorithm over the element weights and the formula. Fundamental physics is not an empirical-fact family here — QM, GR, EM and the standard model are witnesses of the algebraic lattice (U52), not a `Science/` row; units of measure belong with `Mathematics/Measure`; weekday names wait on B7. **Built 2026-12-24** (ARCHITECTURE §17.10): the amino acids by name and the Bravais lattices, the two that Programs W and X had left |
| Mechanisms | The most general cache, expiration and allocation (L7), policies kept apart from implementations (§21.2). Caches by eviction, capacity, admission, expiration and access tracking, the specialized linked LRU and bucketed LFU kept beside any policy-composed form and never reduced to comparators over one priority queue. A deadline-management family (arbitrary deadlines on a heap; a fixed lifetime with monotonic time on a FIFO queue, as `ExpiringSet` does; buckets for a bounded horizon) under expiring sets and maps, TTL caches, sliding-window counters, leases and rate limiters. Resource allocation by universe (bounded or growable), identity, selection, availability representation and allocation unit, contiguous allocation a stronger contract (D12-D14). Time, randomness and events stay injected (§17.6c). **Built 2026-12-24** (ARCHITECTURE §17.10): admission and weight, the last of these axes, and then the eviction algorithms W11 names, each a policy that remembers keys it gave up |
| Algebra | Semigroups, commutative monoids, semirings (one path recurrence for shortest, longest, counting, reachability and bottleneck paths), monoid actions (lazy propagation), semilattices and partial orders |
| Ordering | Shared ordering primitives (partial, total and strict orders; reverse, lexicographic and composite orders) used by `IHeapOrder`, the window orders and the search trees' comparers, each family keeping its own laws |
| Cross-family techniques | Augmentation (search-tree sizes, trie counts, prefix aggregates, union-find potentials), arity (d-ary trees, heaps and tries) and balance transformations (split, merge, rebuild), each studied once across the families that use it; study views by property and by strategy as well as by concept |
| Computation patterns | Partition, merge, relaxation and fixed-point iteration; hylomorphisms for divide and conquer, and when paramorphisms earn a place; a functional core over imperative execution, with backtracking's Unchoose(Choose(s, c), c) = s as a contract law; online algorithms (competitive ratio) as the theory under Mechanisms |
| Algorithms | The computational families the corpus does not yet use: network flow (Edmonds–Karp, Dinic, push–relabel, minimum-cost), matching (stable, Hungarian, online), optimization (knapsack, vertex cover, set cover, bin packing), scheduling, sequence alignment (Needleman–Wunsch, Hirschberg, matrix-chain order), online algorithms (paging, list update, ski rental, k-server), streaming, selection and the sorting family, transitive closure and reduction, bidirectional search, Dial's, Johnson's, Yen's and Borůvka. Each is stated in the library's own formulation; XVPE's implementations are a reference and a baseline, not a template (§21.8) |
| Other collections | Sparse sets, skip lists and ordered maps, CSR and dense graph representations, sparse tables, interval trees and maps, bitsets and packed arrays, persistent collections, radix and wavelet trees, spatial trees, probabilistic structures and boundary-tag allocation; concurrent collections stay deferred behind §17.6c's machine boundary and are a family of their own when taken up (linearizability, memory ordering, reclamation, progress), never another sequential representation |
| Maps | A map as the abstract data type, with ordering, persistence, iteration guarantees and complexity as independent refinements: hash-based (chaining, open addressing, Robin Hood), ordered (balanced search tree, skip list), direct-address and persistent (HAMT). The shared contract excludes what only some implementations provide, and an experiment tests the common contract first and measures each distinguishing capability separately |
| Capabilities and witnesses | The `Capabilities/` folder is an emergent boundary — "a question several shapes answer, since no one shape owns it" — that moves when a second implementation arrives (`IPrefixMap`/`IPrefixSet` moved from `Tries/` once a tree-less implementation existed). Reconsider capability-and-witness against concrete storage as the organizing axis: the map/set family is split across `Associative/` (`HashMap`, `Set`), `Capabilities/Properties/` (`IPropertyMap`) and `Graphs/Properties/` (`IVertexMap`, `HashMapVertexMap`, `ProbingVertexMap`), and one capability is answered by several shapes (`IRangeQuery` by `PrefixSums`, `SegmentTree`, `FenwickTree`); the Algorithms folder's shape-depth (`Sequences/`, `Graphs/Dags/Trees/`) against its subject folders (`NumberTheory`, `Geometry`, `Search`) is the same axis's upper tier, topology-bearing against topology-free; the immediate rule change is restating §13.3's boundary as "a contract answered across shapes is a capability, discovered not declared" (the N12 test), in place of the emergent "no one shape owns it" |
| Types and categories | The unifying vocabulary the knowledge model states over the joins, not a folder axis: a capability is an interface — a type with laws, so `IMonoid`/`IGroup`/`ISemiring` are the same kind of entity as `IRangeQuery` and `ITrySuccessor`, and the math/data-structure/algorithm split is an identity artifact, not a kind boundary; a witness is a typeclass instance (a struct dictionary, as `IHeapOrder` and `LinkedSuccessors` already are); an engine is a morphism; a fold is an F-algebra catamorphism (`IFoldAlgebra`, `IBinaryCutAlgebra`, `IChainAlgebra` — ARCHITECTURE already names `TreeFold`/`DagFold`/`CheckedFold` "three tiers of the same catamorphism"); and the successor chain (`ISuccessors` → `IDagSuccessors` → `ITreeSuccessors`) is a subcategory refinement. Record these as concept-index relationships (§21.4) so "mathematical object", "data structure" and "algorithm" read as registers of one theory — objects, witnesses and morphisms — rather than three folders; hylomorphisms and paramorphisms already stand beside this row. The mathematical structures enter the same way, as capability refinements and not a tier: extend the algebraic lattice (Magma→Semigroup→Monoid→Group→Ring→Field, semiring already the two-monoid composite) as interface refinements, state a monoid/group as a one-object graph so `ISuccessors` is the shared skeleton, and model every structure — constructive or definitional — as a contract, the model layer total: the law is checked by a suite where decidable and documented where not (as `IParentStep`'s acyclicity), an engine attached only where a computation exists, and a definitional structure earning its place by the refinement or composition it states, not by a computable core — so homology, homotopy, noncommutative algebra, non-Euclidean geometry and the definitional fields (topos theory, higher categories, model theory) enter as modeled contracts over the lattice, engines where constructive — and the analysis and continuous fields likewise: normed, inner-product, Hilbert and Banach spaces over `IVectorSpace` with completeness as a documented law, measure and probability spaces with σ-additivity as a law, channels and entropy with capacity as a supremum law, Pontryagin duality, Dirichlet series with the Euler product as a law, DCPOs with directed joins as a law, spectral triples and cyclic homology, and manifolds and vector bundles — each modeled with a documented law, an engine only where a finite or constructive form exists; T4 landed the linked configuration's concept without this vocabulary, so it is a follow-on concept-index pass |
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

**Survey synthesis — the five composition patterns and the three amendments (recorded 2026-12-22).** The field survey (~40 disciplines) converged on five composition patterns, not forty new things: witness (a field is specific instances over the lattice), reduction (a field's concept reduces to an existing structure), dual (a field is the counterpart — cooperative/partizan/coinductive/quantum), facts-vs-computation (the same cut everywhere), and structural-vs-numerical (the W12 line). This confirms the "Types and categories" thesis: every field entered as a witness, reduction, or dual over the U-lattice, so its correct home is the concept index's relationship rows (§21.4), not new folders or programmes — the field notes should be consolidated into those rows. Three amendments the survey surfaced: (1) the fixed-point duality is a named axis — least (U9) vs greatest (coinduction/bisimulation), recurring across induction, non-well-founded sets, and the Solow steady state; (2) the witness role is first-class — a `Domain/` file holds facts and witnesses, never a structure, engine, or mechanism (the physics violation is the worked example); (3) the structural/numerical line is one boundary, stated once, not a dozen per-field decisions.

**XVPE residue — interval arithmetic, the Complex field, PRNGs, dimensional analysis, and fixed-point (recorded 2026-12-22).** Re-evaluated in light of the full plan, five xvpe pieces the first pass under-valued now fit as lattice cells: interval arithmetic — the interval lattice with its inclusion-monotonicity law and fixed-point soundness, a U2/U9 witness (the validated root-finding stays numerical, W12); a Complex field — ℂ = ℝ[i], i² = −1, the U1 cell U52's QM needs (DSA has no Complex of its own); a PRNG family (PCG, xoroshiro/xoshiro, splitmix) — the randomness source beside Binary/Hashing, the foundation the samplers sit on; dimensional analysis — units as a vector space over the fundamental dimensions, a U1 module witness; and fixed-point arithmetic — the third numeric representation beside Binary and FloatingPoint.

**Media — image and audio: color spaces, morphology, kernels, and the audio facts (recorded 2026-12-22).** The covered core: an image is a 2D grid (Grids), components/flood-fill are ConnectedComponents/grid BFS, compression is W19, segmentation is min-cut (W1). The genuine additions: color spaces (RGB, HSV, CMYK, YCbCr) — coordinate-system facts, the same register as the time and encoding facts; morphology (erosion, dilation, opening/closing) — dilation is the max-filter and erosion the min-filter, the join and meet of a lattice over the image grid, reducing to U2's lattice content; and convolution kernels (Sobel, Gaussian, Laplacian) — the specific filter instances of the convolution content (U7). The image FFT and rendering stay numerical/presentation (W12). Audio: the equal-tempered scale (A4 = 440 Hz, 2^(n/12)) is a geometric-series fact; PCM/μ-law/A-law are the amplitude encodings; and resampling is the filter composition — the audio FFT staying numerical (W12). Residue: dithering (Floyd–Steinberg error diffusion) — a genuine small algorithm; the DCT — the cosine cousin of U7's DFT, structural as an orthogonal basis; and histogram equalization — a CDF transform reducing to W2's quantiles.

**UI layout math — Knuth–Plass, constraint layout, CSS specificity, and the bidi algorithm (recorded 2026-12-22).** UI as widgets/presentation stays out of scope, but its layout math is genuine: the Knuth–Plass line-breaking algorithm — optimal paragraph layout as a dynamic program over the paragraph (DSA has the DP machinery); constraint-based layout (Cassowary, flexbox/grid as linear constraints) — layout reduces to DSA's SimplexSolver and Constraints; CSS specificity — a lexicographic tuple ordering, a witness of U8's orders; and the Unicode bidirectional algorithm — right-to-left text over the character-encoding content. Hit-testing is W6, the widget tree and event routing are covered, and the rendering stays presentation.

**Statistical learning theory — the VC dimension, PAC learning, the Sauer–Shelah lemma, and bias-variance (recorded 2026-12-22).** The theory is genuine library DSA (combinatorics + concentration inequalities), distinct from the out-of-scope learning algorithms and neural networks. The genuine additions: the VC dimension — the combinatorial capacity measure, the largest set a hypothesis class shatters, over DSA's combinatorics and set theory; PAC learning — the framework whose sample-complexity bound is a concentration-inequality application (Chernoff/Hoeffding, the probability note); the Sauer–Shelah lemma — the combinatorial growth bound by VC dimension; and the bias-variance decomposition and Rademacher complexity — the facts. Algorithmic learning theory: the mistake-bound/Halving model (online learning's own framework, the cousin of W5's competitive ratio), Angluin's L* (exact DFA learning, reducing to the automata/Myhill–Nerode content), boosting/AdaBoost (over W5's experts), and the multi-armed bandit (over the probability content). Gold's identification-in-the-limit is the third, recursion-theoretic learning model (over U26 + formal languages), completing the PAC/mistake-bound triad.

**Machine learning algorithms — decision trees, k-means/EM, k-NN, and Naive Bayes (recorded 2026-12-22).** The theory is the statistical/algorithmic learning-theory note, and the neural/deep/gradient side is out of scope. The genuine middle is the classic algorithms: decision trees (ID3/C4.5/CART) — greedy induction by information gain, which is entropy reduction (W19's entropy); k-means (Lloyd's algorithm) and the EM algorithm — clustering as fixed-point iterations (U9's least fixed point); k-nearest neighbors — nearest-neighbor search over W6's kd-tree/R-tree; and Naive Bayes — Bayes' rule over the probability note. SVM/the kernel trick (the inner product, U2) and random forests are thin. Unsupervised: Apriori — frequent-itemset mining (the downward-closed pruning, over the set/combinatorics content); hierarchical clustering — the agglomerative dendrogram over the trees + distance; and DBSCAN — the spatial-density clustering over W6.

**Gröbner bases and the algorithmic residue (recorded 2026-12-22).** The reference library's shelves confirmed the survey, except one genuine algorithmic gap: Gröbner bases — the Buchberger algorithm computing the canonical basis of a polynomial ideal, the multivariate "Gaussian elimination" DSA's `PolynomialFactorization` does not reach (it is the univariate side). Beside it, a cluster of thin companions over existing content, each a known disposition: calculus of variations and dynamical systems as laws (the Euler–Lagrange stationarity equation, the Lyapunov stability criterion) over U49/U9; robotics motion planning as the configuration-space composition over the spatial + search content; geometry processing as the Laplacian-smoothing witness over U14/W24; computer vision as the convolution + matching instance over the image note and W6; and semidefinite programming as numerical (W12).

**Implementation audit — six residual strategy variants (recorded 2026-12-22).** A type-level audit of every recorded item against the shipped files found the cores all implemented, with six small residual gaps where a spec named a strategy or variant that did not ship: W1's Jonker-Volgenant (Hungarian shipped) and min-cost flow (max-flow + min-cut shipped); W7's transitive reduction (closure shipped); W8's median-of-medians (quickselect shipped); and W9's `IDA*` and bidirectional weighted `A*` (the unweighted bidirectional shipped). Each is a one-strategy follow-on, not a missing field or law. **Resolved `b8ba738e1` (2026-12-22):** all six shipped — Jonker-Volgenant assignment, successive-shortest-path min-cost flow, median-of-medians, `IDA*`, weighted bidirectional Dijkstra/`A*` (`BidirectionalWeightedSearch`), and the transitive reduction (already in `TransitiveClosure.cs`).

**Control and communication residue (recorded 2026-12-22).** The four signal/communication/control/learning subjects are uneven. Learning theory and signal processing are complete (VC/Sauer-Shelah/Hoeffding/Rademacher bounds; Fourier/FFT/convolution/DCT/wavelet). Communication has source coding, BSC/BEC channel capacity, and Reed-Solomon/Hamming codes, but not modulation (QAM/PSK) or advanced codes (BCH/LDPC/turbo). Control is the thinnest — only PID and Lyapunov as laws, folded into `VariationalCalculus.cs`; transfer functions, state-space models, frequency-domain analysis (Bode/Nyquist/root-locus), and the Kalman filter are not implemented. **Resolved `104210bc5` (2026-12-22):** modulation (QAM/PSK), BCH/LDPC/turbo codes, transfer functions, state-space, Bode/Nyquist/root-locus, and the Kalman filter all shipped (`Modulation.cs`, `AdvancedCodes.cs`, `ControlSystems.cs`).

**Recursion/complexity and economics/language residue (recorded 2026-12-22).** Type-level audit of the field notes against the code — checking each outlined concept, not the field-level status — found these missing: recursion theory — the **arithmetical hierarchy** and **Rice's theorem** (Kolmogorov complexity and Turing degrees shipped); complexity theory — **descriptive complexity** and **zero-knowledge proofs** (circuit and interactive bridges shipped); microeconomics — **Arrow's impossibility theorem** (revealed preference and the welfare theorems shipped, mechanism design has Vickrey); formal languages — the **pumping lemma** (syntactic monoid, closure, and decidability shipped). **Resolved `b6e0bbac0` + `dee79cb3a` (2026-12-23):** arithmetical hierarchy, descriptive complexity (finite model theory), zero-knowledge, Arrow's theorem, and the pumping lemma all shipped; Rice's theorem shipped too as `RiceReduction` (in `ArithmeticalHierarchy.cs`). All six resolved.

**Logic residue — the philosophical and substructural logics (recorded 2026-12-22).** Type-level audit of the logic notes found the mathematical-logic core shipped (Kripke/GL, Presburger, cut elimination, forcing, MV-algebra/fuzzy t-norms, sequent calculus) but the philosophical logics the survey listed are absent. **Resolved `418b70440` (2026-12-23):** `PhilosophicalLogics.cs` ships paraconsistent (Belnap), deontic+doxastic, dynamic, counterfactual, conditional, default, infinitary, free, spatial, fuzzy, and temporal (LTL) logic, and `SubstructuralLogic.cs` ships linear/affine/relevance. The only tail left is **abstract-fuzzy (AFL)** and **defeasible** (covered by the fuzzy and default-logic witnesses), plus **ordered** and **IFL** if read strictly. The U51–U56 witnesses all shipped (Christoffel/geodesic, matroids/incidence/betweenness, sheaves/locales/Finsler/conformal/SDG/tropical, A∞/L∞/enriched/Morita/TQFT, bi-/double-categories). Quantum-information is mostly present (Bell states, CHSH, teleportation, superdense coding, stabilizer); the thin spots are **Shor's period finding**, the **Tsirelson bound / no-cloning law**, and **Monte Carlo / MCMC**.

**Program W content audit — hollow strategies and missing variants (recorded 2026-12-23).** The Program W specs live in `IMPROVEMENT-WORKLIST-PROGRAM.md`, which `WORKLIST-REQUIREMENTS.json` does not read (none of its 38 tracked objectives is a W or U item), so no guard checks a W item's named algorithms and the "DONE" markers there record a commit, not its content. A content audit of W1–W24 against the code found three hollow strategies and six missing variants. W2's `TDigestSketch`, `GreenwaldKhannaSketch` and `KllSketch` all wrap the same `CentroidQuantileSketch` with capacities 24, 16 and 32, so none implements its algorithm (the t-digest scale function, the Greenwald–Khanna `(v, g, Δ)` tuples with their εn rank-error bound, the KLL compactor hierarchy) or states its own bound. W6's R-tree is a bounding-volume hierarchy rebuilt on every insert, with no node split, no M/m fanout bound and no least-enlargement insertion. W13's `Cdcl` calls the same solver as `Dpll` and differs only in trying `true` before `false`, with no clause learning, no watched literals, no conflict analysis and no non-chronological backjumping. W2's count sketch is missing (only Count-Min shipped). W7's Smith–Waterman local alignment and unit-cost edit distance are missing, and its Hirschberg returns only a score, not the linear-space alignment it exists to reconstruct. W20's Lengauer–Tarjan dominator algorithm is missing (an iterative dominator-set solution shipped instead). W21's rendezvous hashing and Maglev are missing (only the consistent-hash ring shipped). W22's two-phase locking is missing (conflict serializability shipped). W23's event-time watermarks are missing (tumbling, sliding and session windows shipped). A second pass, reading each strategy's body for its defining mechanism, found four more. W16's `Mpr` is a pure alias whose `Distance` returns `Gjk.Distance` and whose `PenetrationDepth` returns `Epa.PenetrationDepth`, so no portal refinement exists and its agreement test cannot fail; W16's EPA also returns only a depth, with no contact normal or contact points. W5's k-server surface has the offline optimum (`WorkFunctionOptimal`, a DP over configurations) but not the online work-function algorithm that moves to minimize the work function plus the move distance. W3's `RrbVector` is a chunked persistent tree with no relaxed size tables and no concatenation, the operation an RRB vector exists for. W17's `GenerationalCollector.CollectNursery` marks the whole heap from the roots, old generation included, and only restricts the sweep to the nursery, so it has no remembered set or write barrier and contradicts its own "without scanning the old generation" summary. A third pass over the U items (also untracked) found the U51–U56 witnesses largely real — Riemannian curvature computes Christoffel/Riemann/Ricci/Einstein and checks torsion-freeness, metric compatibility, the Bianchi law and the geodesic equation; sheaves/locales/tropical/SDG/A∞/L∞/enriched/Morita/TQFT/higher-category bodies all compute their law — with two thin spots: U53's oriented matroid (the chirotope/sign-vector "which side of a hyperplane" orientation) is missing, and U51's `WeylTensor` returns only the zero tensor in dimension two and throws otherwise, so no nonzero Weyl symmetry law is ever exercised. W21's Selective Repeat is also missing (only Go-Back-N shipped; a broader sweep confirmed no selective-retransmission buffer exists).

**The math problem corpus — a witness/invariant catalog (recorded 2026-12-22).** LeetCode problems give the algorithm tier its concrete "compute this output" corpus; the math tier's sibling is a *witness/invariant corpus*: a concrete finite object (S₃, the torus, a specific elliptic curve) paired with its known invariant (character table, homology groups, point count). Where a LeetCode harness holds an algorithm to the judge's answer, the math harness holds an engine to the known invariant, and the law suite holds the contract to the witness (mutation-killed, as now). The sources are the databases of finite invariants — the Atlas of Finite Groups and GAP's SmallGroups for U13/U16/U17, LMFDB for U44's elliptic curves, OEIS for sequence invariants, DLMF for the analytic wing, Project Euler for number theory — each a "problem bank" the corpus snapshots. The corpus lands as the math sibling of the LeetCode catalog (§17.12): a checked-in "what the source says about each object", written only by a sync tool and read only by harnesses. A witness is a concrete instance of a contract and an invariant is what an engine computes, so the corpus exercises the lattice without adding structure. U44 (elliptic curves over finite fields) is the natural first family to wire to LMFDB.

**The study ladder — adaptive study from Study Lab's architecture (recorded 2026-12-22).** Study Lab's one transferable idea is its DSA-specific study-method ladder, each rung a distinct activity defined by its own property, mapping one-to-one onto DSA's existing machinery: recognition → the concept index's relationships (§21.4); derivation → the architecture history and rationale; composition → §21.4's "composes" edges; construction → build the structure from first principles; comparison → the strategy-swap experiments and benchmarks (§21.2); specialization → the specialization frontier (§21.2). DSA's `study` command already emits study paths, blind lists and progress, but statically and without saying what kind of understanding each step builds; organizing the views by ladder rung adds that. Two companions: adaptive prerequisite-ordered study — layer a mastery/progress notion over the existing `requires` edges so the study view answers "what next" rather than a fixed list; and multi-dimensional grading for the math wing — the witness/invariant corpus grades "reproduce the invariant + state the law + explain why", which the U-items' law suites already check mechanically. Not to copy: Study Lab's plumbing — the CLI, SQLite store, verify backends, GUI, and board/evidence ceremony — the exact work a prior Study Lab loop spent on while the question-generator architecture stood still. Spaced repetition is the one non-DSA piece worth taking: the "when to review next" rule is a `Mechanisms/` scheduling family over `Timed/` and W8.

**The recognition objective — teach recognition, not just express generality (recorded 2026-12-22).** DSA's stated purpose is general-to-specific learning: study one structure, see the problems that use it and how they vary, and reason top-down from the structure rather than bottom-up from each problem. The Dec 3 review's one gap is that the architecture "expresses generality more explicitly than it teaches how to recognize and apply that generality." The concept index's `composes`/`specializes`/`represents` edges must answer it in both directions — "which problems use this structure and how they vary" (top-down) and "which structure does a problem reduce to" (bottom-up) — the same edges N56 checks for completeness, surfaced as the study view rather than only a tool-readable map. The study ladder's recognition rung is the method; this is the outcome it must produce. It ties the structural plan to the reason the repository exists.

**The six-stage learning interface — recognition as the capstone (recorded 2026-12-22).** The Dec 3 review's concrete method is a six-rung ladder, of which the study ladder is the first half: (01) understand the general structure — its mathematical object, operations, guarantees and invariants; (02) derive the algorithm — correctness, termination and complexity without a particular problem; (03) explore the variation space — change representations, constraints, objectives and policies; (04) compare problem reductions — how unrelated problems instantiate one structure; (05) implement without the library — reconstruct the specialized code in Rust/C/C# from the general model; (06) solve unseen, unclassified problems — the recognition test. The precise goal is *not* to eliminate bottom-up reasoning but to reduce it to recognizing the structure in an unfamiliar problem, after which top-down takes over; "studying classified problems teaches specialization, solving unclassified problems teaches recognition." Two companions the review names as the next milestone: navigability before breadth — "making the existing knowledge navigable, rather than simply adding more knowledge" (a computational concept graph, the same edges the recognition objective calls for); and delta-learning — study the *additional constraints* of a specialization, not the whole structure again ("learning a new data structure becomes understanding its additional constraints and compositions rather than starting from scratch").

**Learning-progress measurement and the phase-1 sequence (recorded 2026-12-22).** The review's assessment side: "problem count alone should not be the primary learning metric" — progress is measured by (1) time to identify the underlying computational model, (2) ability to identify the necessary invariants, (3) ability to derive a solution unaided, (4) ability to explain complexity and alternatives, (5) ability to solve unfamiliar problems with studied concepts — the last four of the six learning modes (blind solving, standalone reconstruction, generalization, transfer) being the ones that build independent recognition. The phase-1 sequence it names is the recognition objective's implementation plan: P1.1 a concept relationship model (typed relationships, evidence classification) → P1.2 a derived index (relationships extracted from declarations, constraints, Roslyn/IL analysis, benchmark bindings) → P1.3 curated semantic relationships (reductions, assumptions, alternatives, eliminated mechanisms) → P1.4 specialization records (strengthened guarantees, removed machinery, proof obligations) → P1.5 generated concept pages → P1.6 learning views (concept-first navigation, variation-based problem groups, unclassified practice lists) → P1.7 vertical-slice verification. P1.1/P1.2 are the same edges N56 checks for completeness and the recognition objective calls for.

**External reviews reconciled (recorded 2026-12-22).** Two external architecture reviews (Dec 18 and Dec 20) rated the design strong (8–9/10) and recommended consolidation over re-organization. Their specific findings are all addressed in the current tree: the strategy dimensions are modeled (`ImplementationDimensionState` Open/Bound/Eliminated/NotApplicable), the specialization kinds are typed (Refinement/Representation/Composition/Reduction/AlternativeImplementation), the binary-tree-fold and Memoizer concept pages now distinguish mathematical from implementation relationship, the BinarySlotFold tree precondition is documented, and the curated problem index has expanded from 14 to ~2,200. The one item both reviews agree remains — learning effectiveness is not yet demonstrated — is exactly the recognition objective's transfer/recognition experiment, recorded above but not yet run.

**Circuits and EDA — structural, not behavioral (recorded 2026-12-22).** Computer-engineering content enters DSA through a cut: a *behavioral* simulator (cache/pipeline/ROB/TLB modeled at runtime) stays out (§17.6c), but a *structural* circuit description is a data structure and is in scope. Three threads. (1) Circuits as facts and structures: a half-adder is `s = a⊕b, c = a∧b`, a full adder two half-adders and an OR, a ripple-carry adder a chain and a carry-lookahead adder a log-depth prefix tree — each a composable description whose defining property is its function and its depth/area; the circuit is a DAG of gates (the graph framework), a gate a witness of the Boolean algebra (U2), and the engines are graph algorithms — delay is the critical path (topological sort + relaxation), area, and logic optimization. (2) HLS is the lowering from a declared description ("add these N-bit numbers") to the structural realization, with the law that the realization computes the declared function. (3) EDA algorithms land beside existing machinery: floorplanning (slicing trees, sequence pairs, simulated annealing), placement (force-directed, quadratic, min-cut), routing (Lee's maze routing is grid BFS/`A*`, channel routing), partitioning (Kernighan–Lin / Fiduccia–Mattheyses is graph bisection = min-cut, W1), and Quine–McCluskey logic minimization reduces to exact cover. (4) Analog circuits are the chain-complex/Laplacian spine wearing an electrical hat: a circuit is a graph whose KCL (current conservation at a node) is the boundary/incidence operator's conservation and whose KVL (voltages around a loop sum to zero) is the cycle space — the U4/U41 homology and U14 graph-Laplacian content; nodal analysis reduces to solving the weighted Laplacian (`GraphLaplacian` + `ModularLinearSystem`), and the passives (R/L/C impedances) plus the ideal op-amp's virtual-ground rule are the small facts; the specialized subfields leave one algebraic witness each — S-parameters (a linear map, cascading = matrix product), the Smith chart (a Möbius transform, PSL(2,ℂ) acting on the complex plane), and symmetrical components (the Fortescue transform = a 3-point DFT, the character table of C₃, a U7 witness); transistor device models and frequency/transient analysis stay numerical/physics, out. Homes: `Domain/Computing/Circuits` for the facts, the circuit DAG in `Relations/Graphs`, `Relations/Graphs/Acyclic/Circuits` for the placement/routing/partitioning engines, and HLS as a lowering mechanism. Verification: the BDD is the canonical Boolean-function DAG (over U2's algebra), with equivalence checking, bounded model checking, and ATPG as the SAT-based companions (W13); ATPG's search is the D-algorithm/PODEM over the circuit DAG, with fault simulation, scan-chain DFT, and fault collapsing as its techniques.

**Mathematical chemistry — natural structures as compositions, extensions and specializations of advanced algebra (recorded 2026-12-23).** The repo's thesis is that a natural structure is a composition, extension or specialization of a mathematical one, and chemistry is the densest such field: its structures are advanced algebra wearing a molecule's hat, and the expansion makes each relationship explicit rather than adding a chemistry module. Specializations: a molecular point group is a finite subgroup of O(3) and a crystallographic space group is a crystallographic group — a group with an abelian translation subgroup of finite index — so molecular and crystal symmetry are specializations of group theory; the periodic table's shell filling (2, 8, 18, 32) is the representation theory of the hydrogen atom's SO(4) dynamical symmetry, so the periodic structure is a specialization of representation theory; a molecular orbital is an eigenvector of a finite Hermitian Hamiltonian and the Hückel Hamiltonian is the molecular graph's adjacency matrix (the existing single-chain α+2βcos formula is one spectral case, and Hückel's 4n+2 aromaticity rule is a spectral fact about a cycle); a Slater determinant is the exterior algebra — antisymmetry is the wedge product's sign (U45). Extensions: a space group is the group extension 1 → Z³ → G → point group → 1, so crystallography is a short exact sequence; the Hückel/quantum Hamiltonian extends the graph adjacency matrix by on-site α and coupling β terms; a reaction network extends the chain-complex boundary operator (U4/U41) by rate constants, so stoichiometry is the boundary operator and mass balance its kernel. Compositions: a molecule is the operadic composition of fragments under substitution (U46); a molecular orbital is the linear combination of atomic orbitals, a composition in the vector-space category (U1); a selection rule is the fusion of irreducible representations — a transition is allowed iff Γᵢ ⊗ Γⱼ ⊗ Γ_dipole contains the trivial representation (Clebsch–Gordan, U16/U17); isomer enumeration is the cycle-index composition of the automorphism group's action (Pólya/Burnside, U40); and the equilibrium set of a mass-action network is the composition of the linear stoichiometric map with polynomial kinetics, an algebraic variety whose steady-state ideal is computed by Gröbner bases. The crown laws: the deficiency-zero theorem (complexes minus linkage classes minus the rank of the stoichiometric matrix, a graph invariant whose zero plus weak reversibility forces a unique stable equilibrium), the crystallographic restriction (only 1-, 2-, 3-, 4-, 6-fold rotation in a lattice), and the Jahn–Teller theorem (a nonlinear molecule in a degenerate electronic state distorts, an irreps fact). Further relationships the same thesis yields: symmetry-adapted linear combinations are the group algebra's primitive idempotents — projecting an atomic basis onto an irrep is multiplying by the projection operator Σ χ(g)g, so SALCs are representation theory's concrete algebraic act (U16/U17); crystallographic diffraction is the abelian Fourier transform — the reciprocal lattice is the Pontryagin dual and the structure factor a character sum, so X-ray diffraction is U7's characters applied to the lattice; a Kekulé/resonance structure is a perfect matching of the molecular graph and its count the permanent, so resonance theory is the matching content (W1) and aromaticity its even–odd matching law; Hess's law is the cocycle condition — enthalpy is a 0-cochain on the reaction graph and the heat of reaction its coboundary, so path-independence is d² = 0 (U4/U41); chirality is an orientation fact — a molecule is chiral iff its point group contains no improper rotation — and topological chirality (Möbius molecules, knots, catenanes) is knot theory; chemical thermodynamics is convex analysis — the Gibbs free-energy minimum is a Legendre transform and the phase rule a rank-nullity fact (U21); and retrosynthesis is a term-rewriting system, synthesis planning an inverse search over the rewrite graph (W13). The boundary: chemistry adds no new structure — no bespoke molecule type that does not reduce to the graph/group/chain-complex framework, and no empirical thermochemistry or quantitative tables beyond what witnesses a law (the periodic-table identity facts stay the N127–N130 pinned data table); continuum quantum chemistry (real Hartree–Fock/DFT, basis sets, electron correlation) and the numerical energy/geometry side stay modeled or W12.

**Mathematical and computational biology — sequences, evolution and structure as compositions, extensions and specializations (recorded 2026-12-23).** The same thesis as chemistry, on the living side: biology's natural structures are advanced algebra and combinatorics wearing a genome's hat. Specializations: a sequence is a string over a finite alphabet, so DNA/RNA/protein and the central dogma's maps are the free monoid and the automata/formal-language content, and the genetic code is a degenerate block code — a code-theory object whose wobble is a relaxation of injectivity (the coding-theory content); a substitution model (Jukes–Cantor, Kimura, Felsenstein) is a continuous-time Markov chain whose transition matrix is the exponential exp(Qt) of a zero-row-sum rate matrix Q, so molecular evolution is matrix exponentials and Q a Lie-style generator (U13); epistasis is Walsh/Fourier analysis — the fitness function on the genotype hypercube (Z/2)ⁿ has a Fourier expansion and the interaction terms are the high-order coefficients, so epistasis is U7's abelian characters applied to the hypercube; RNA secondary structure is a noncrossing matching of the sequence, counted by Catalan numbers and folded by the Nussinov DP, so RNA folding is the Catalan/noncrossing-matching combinatorics; DNA supercoiling is the linking-number identity Lk = Tw + Wr (White's theorem), a knot-theory fact, and DNA knots/catenanes are molecular topology; population genetics is fixed points — Hardy-Weinberg is the fixed point of the random-mating quadratic map, selection-mutation balance a recurrence fixed point, the Wright-Fisher process a Markov chain and the coalescent a stochastic process (the probability content). Extensions: gene finding is a hidden Markov model or stochastic context-free grammar — the automaton extended by emission/transition probabilities (automata + probability); the phylogenetic likelihood is a sum-product (message-passing) computation over a tree, the graphical-model/belief-propagation content. Compositions: sequence alignment is a shortest path in the edit DAG (W7) and the edit distance its graph metric; assembly composes the de Bruijn graph with an Eulerian walk (W18); the Price equation is a covariance identity — the change in a trait mean is Cov(fitness, trait)/mean fitness plus transmission bias, so selection is the covariance operator (probability/stats); and a phylogenetic model's Zariski closure is a toric variety (the Cavender–Farris–Neyman model), so phylogenetic invariants are computed by Gröbner bases (the Gröbner note). The crown laws: the Price equation, the four-point condition (a metric is a tree metric iff every quartet satisfies it), White's theorem, Hardy-Weinberg equilibrium, and the Catalan/Nussinov noncrossing structure. The boundary: biology adds no new structure — no bespoke genome/protein type that does not reduce to the sequence/graph/Markov/probability framework, and no empirical data tables (the genetic code stays a pinned table like the periodic table); the continuous/empirical side (real protein folding, molecular dynamics, reaction-diffusion) stays modeled or W12.

**Mathematical economics — the fixed-point and duality spines (recorded 2026-12-23).** Economics is the deepest-covered natural science here — U24 already holds preferences/choice/general equilibrium and the micro/macro/finance/game notes name the reductions — so this note unifies rather than discovers, and it names the two spines and the three crown laws still implicit. The fixed-point spine: a Walrasian equilibrium is a fixed point of the excess-demand/tâtonnement correspondence (`WalrasianEquilibrium` already finds it by ascending fixed-point iteration over the price lattice, U9), a Nash equilibrium is a fixed point of the best-response correspondence, and the Bellman/value-function equation is a contraction fixed point — so Walrasian, Nash and Bellman are three witnesses of one U9 structure, and the Arrow–Debreu existence theorem is the fixed-point plus separating-hyperplane argument behind them. The duality spine: profit is the Legendre–Fenchel conjugate of cost (already in `Microeconomics.cs`), the expenditure function is the conjugate of utility, and a support function is the conjugate of a convex set — so micro's cost/profit/expenditure triple is U21's convex duality, the same Legendre transform chemical thermodynamics and information geometry use; von Neumann's minimax is LP duality / the separating hyperplane, the game-theoretic form of the same spine. The crown laws still to state explicitly: the envelope theorem — the derivative of the value function equals the Lagrangian's partial derivative, of which Shephard's lemma, Hotelling's lemma, Roy's identity and Myerson's revenue equivalence are corollaries; the min-max theorem as duality; and the Arrow–Debreu existence theorem. The boundary: the numerical/empirical side (DSGE estimation, calibration, real econometrics asymptotics, continuous equilibrium computation) stays W12; economics adds no new structure — a preference is an order, an equilibrium a fixed point, a price system a dual vector, and each must reduce to the U-lattice.

**Mathematical statistics — the exponential-family and Fisher-metric spines (recorded 2026-12-23).** Statistics is already deep here — U20 (information geometry), U22 (finite experiments), the Cramér-Rao bound, sufficiency, Neyman-Pearson, MLE, admissibility, OLS-as-projection, and the Bernoulli exponential family's log-partition function are all implemented — so this note unifies rather than discovers, and names the three crown laws still implicit. The exponential-family spine: a natural exponential family is its log-partition function A(θ), the cumulant generating function, and the mean parameter is its gradient μ = ∇A(θ) — so the mean and natural parameters are Legendre conjugates and the exponential family is U21's convex duality wearing a statistician's hat, the same Legendre transform chemistry thermodynamics, economics and U20's information geometry all use (the Bernoulli family in `InformationGeometry` already computes A(θ) = log(1+e^θ)). The Fisher-metric spine: a statistical model is a manifold, the Fisher information is a Riemannian metric on it, and the Cramér-Rao bound is the Riemannian length bound Var ≥ 1/Fisher — so statistical inference is U51's Riemannian geometry on the probability simplex, U20's Fisher information being the metric and the score the tangent vector. The crown laws still to state explicitly: the Rao-Blackwell theorem — conditioning an unbiased estimator on a sufficient statistic never increases its variance (Jensen), with Lehmann-Scheffé's completeness as the uniqueness companion; Cramér's theorem — the large-deviations rate function is the Legendre transform of the log-moment-generating function, so the asymptotics of concentration is the same convex duality; and the Gauss-Markov theorem — the least-squares estimator is the best linear unbiased estimator, an orthogonality/projection fact over the linear-algebra content. The boundary: the numerical side (real MLE optimization on continuous models, asymptotic/Le Cam theory, the full exponential-family calculus) stays W12; statistics adds no new structure — a model is a manifold, an estimator a statistic, a bound a curvature fact, and each must reduce to the U-lattice.

**Mathematical physics — the symplectic, Noether, gauge and index spines (recorded 2026-12-23).** Physics is already the deepest-covered field here — U52's QM/GR/EM/SM witnesses, U51's Riemannian geometry, U48's C*-algebras, and the quantum/relativity/solid-state files — so this note names the spine that makes mathematical physics "the physics that is pure math", the algebraic structures those witnesses rest on but do not yet state. The symplectic spine: classical mechanics is symplectic geometry — a closed nondegenerate 2-form ω on the phase space, the Hamiltonian flow its ω-preserving vector field (Liouville's theorem), and the Poisson bracket {f,g} a Lie algebra on observables (U12), with the Legendre transform L → H the same convex duality thermodynamics, economics, statistics and information geometry all use. The Noether spine: a Lie-group symmetry of the action yields a conserved quantity, the moment map into the dual of the Lie algebra — so Noether's theorem is the algebra→conservation bridge, the deepest single law in the field. The quantum spine: the canonical commutation relations [x,p] = iħ are the Heisenberg Lie algebra (U12), the uncertainty principle its commutator bound, and the Stone-von Neumann theorem the uniqueness of the CCR representation — so quantization is representation theory, and observables a C*-algebra (U48). The gauge spine: a gauge field is a connection on a principal bundle, its field strength the curvature F = dA + A∧A, and gauge invariance the Lie group acting on the fibers — EM is the U(1) case already witnessed, Yang-Mills the non-abelian extension to SU(n), and the Dirac equation the Clifford algebra's spinor representation (U19) whose operator is the square root of the Laplacian. The index spine: the Atiyah-Singer index theorem — the index of the Dirac operator equals a topological characteristic number — is the deepest fact, tying U16's K-theory and U4's homology to a PDE. The statistical spine: the partition function is the Laplace transform of the density of states and the free energy its cumulant −kT log Z, so thermodynamics is the Legendre transform and the Ising model spins on a graph (the conservative-network spine). The crown laws: Noether's theorem, the Stone-von Neumann theorem, Liouville's theorem, the uncertainty principle as a commutator bound, the Einstein equation, and the Atiyah-Singer index theorem. The boundary: the empirical/numerical residue (real QFT amplitudes, lattice gauge computation, numerical relativity, the continuum path integral) stays modeled or W12; mathematical physics adds no new structure — it is the algebra, and each concept must reduce to the U-lattice.

**Mathematical physics spine — three over-claimed crown laws (recorded 2026-12-23).** The mathematical-physics note was closed (`b5a1a474b`) with every requirement `covered`, but a body audit found three named crown laws with no implementation. The Stone-von Neumann theorem is absent — the code has the Heisenberg commutator `[X,P] = iħ` (the CCR premise) and the Robertson bound, but no uniqueness-of-representation witness; it is `missing`, not `covered`. Non-abelian Yang-Mills is absent — the code has only U(1) EM curvature, and the one "non-abelian" mention is an exclusion comment; the note named "Yang-Mills the non-abelian extension to SU(n)" but nothing implements `F = dA + A∧A` for a non-abelian gauge group, so it is `missing` (or `witnessed` by U(1)), not `covered`. The Atiyah-Singer theorem is present only as the finite Euler-characteristic witness (Fredholm index = alternating sum of Betti numbers), not the Dirac-operator/characteristic-class form, so it is `witnessed`, not `covered`. The dispositions in `WORKLIST-REQUIREMENTS.json` should be corrected from `covered` to `missing`/`witnessed` for these three.

**Conservative networks — one witness, not many fields (recorded 2026-12-22).** The survey closes on a unification: electrical circuits, structural trusses, chemical reaction networks, and hydraulic/power networks are all *one concept* — a graph with a conservation law, witnessed by the same chain-complex/Laplacian spine (U4/U41, U14, `GraphLaplacian`). KCL, force balance at a joint, mass balance over a stoichiometric graph, and flow conservation are the boundary operator's conservation; KVL, displacement compatibility, and the loop laws are the cycle space. The concept index records these as witnesses of one structure, not four fields. The remaining disciplines are instances of already-recorded patterns, not new fields: finance (Black–Scholes is an SDE, Markowitz is quadratic programming, the binomial model a recombining lattice) over the probability/SDE/optimization content; robotics kinematics over the matrix/geometry content; astronomy and ecology over the ODE witnesses (U49). The numerical residue — FEM, CFD, aerodynamics, device physics — stays deferred (W12). Solid-state physics is the same spine's condensed-matter edition: the tight-binding model makes the electron Hamiltonian the graph Laplacian (U14), the Bloch theorem makes band structure Fourier over the lattice (U7), and the Ising model makes spins on a graph (probability); topological phases make the Chern number a witness of U16's K-theory; polarization is the classical qubit (Jones vectors are U52's C²), and a lens is the DFT (U7); the Helmholtz equation makes sound the Laplacian's spectrum (U14).

**Logic semantics — the λ-calculus/Curry–Howard and Kripke frames (recorded 2026-12-22).** The U31–U38 lattice holds the algebras and proof systems of the logic hierarchy — Boolean algebra and SAT for propositional, model theory and institutions for first-order, Heyting algebras for intuitionistic, GL for modal, Lawvere theories and monads for higher-order. What is missing is the *semantic/proof-theoretic machinery* over them, two threads. (1) The simply-typed λ-calculus and the Curry–Howard correspondence: propositions are types, proofs are terms, βη-reduction is proof normalization — the concrete engine bridging U33's proof theory and U36/U42's categorical content, and the type-as-carrier vocabulary the "Types and categories" row names. (2) Kripke semantics / modal frames: a frame is a graph (an accessibility relation), and modal/intuitionistic validity is a graph-theoretic forcing fact over it, bridging U32's model theory and the graph framework, with GL (U35) as one instance. Second-order logic adds little beyond U38's set-theory interpretation and is not recorded. Substructural/linear logic is Curry–Howard over a monoidal category (U42), not Cartesian; the deontic, doxastic, temporal, counterfactual and conditional logics are Kripke frames with different accessibility relations — witnesses, not new structure. The substructural thread is a spectrum of four points by structural rules — linear (no weakening, no contraction), affine (weakening only), relevant (contraction only), Cartesian (both) — one monoidal-logic family, not four logics; dynamic logic is a Kripke frame over a program's transition relation. Non-monotonic logic (default/defeasible) is fixed-point semantics over U9's `AscendingFixedPoint` — the third semantics kind beside modal-frame and substructural; ordered logic adds the substructural exchange axis (a non-commutative monoidal category), separation logic is substructural over a heap monoid, and the fuzzy family (MVL/IFL/AFL) is U37. The proof systems are the missing syntax engines: natural deduction's intro/elim rules are the λ-calculus's term constructors (the Curry–Howard syntax half), sequent calculus carries the structural rules the substructural spectrum parameterizes, and Hilbert systems are the axiomatic form — U33's proof theory states the concept, these are the engines. Presburger arithmetic is the decidable fragment (integer addition, quantifier elimination) — the one computable logic with a runnable decision procedure. System F and Martin-Löf dependent types are the two remaining λ-rungs bridging the simply-typed λ to the modeled HoTT. Formal epistemology: AGM belief revision is the belief-change axiom system (a mechanism over the Kripke-frame knowledge/belief logic), with Aumann's agreement theorem and the Dutch-book coherence as thin facts.

**Program semantics — abstract interpretation and Hoare logic (recorded 2026-12-22).** Formal semantics maps onto the lattice point-for-point: denotational semantics is the fixed-point reading (U9's least fixed points, the DCPO law named in "Types and categories"), operational semantics is β-reduction (the recorded λ-calculus), categorical semantics is Curry–Howard–Lambek (U3), and game semantics is `GameTheory`. The two genuinely-new threads: abstract interpretation — it *is* a Galois connection (U8's `IGaloisConnection`) between a concrete and an abstract lattice, and a static analysis is the least fixed point (U9) of transfer functions over the abstract lattice, "Galois connection + fixed point" composed; and Hoare logic — Hoare triples `{P} C {Q}` and weakest preconditions, predicate logic (U32) over the recorded proof systems, with soundness/completeness tying the axiomatic and operational readings together. Compositionality — the metasemantic principle — is initial-algebra semantics: a semantics is the unique homomorphism from the free syntax algebra (U36's Lawvere theories, U3's morphism).

**Set theory — non-well-founded sets, bisimulation, and infinite combinatorics (recorded 2026-12-22).** The `SetTheory/` folder already carries Ordinal/Cardinal/Forcing (U38), ordinal notations (U34), and the provenance note maps inner models, large cardinals and descriptive set theory. The genuine additions: non-well-founded set theory (AFA) — a set is a graph and equality is bisimulation, with the universe V the greatest fixed point of `x ↦ P(x)` (the well-founded universe its least); bisimulation — the greatest-fixed-point dual of induction, U9's least fixed point dualized (the coalgebra side); and infinite combinatorics — Ramsey's `κ → (λ)^μ`, the tree property, stationary/club sets, and diamond over U34's ordinals.

**Type theory — inductive/coinductive types, the lambda cube, parametricity, and HM inference (recorded 2026-12-22).** The λ-rungs (simply-typed → System F → MLTT), Curry–Howard, substructural/linear types, monads (U42) and Lawvere theories (U36) are recorded, and HoTT is modeled. The genuine additions: inductive and coinductive types — an inductive type is a least fixed point (U9), a coinductive type a greatest fixed point (the bisimulation side), the type-theoretic reading of the induction/coinduction duality; the lambda cube — the three-dependency taxonomy of which the recorded rungs are vertices; parametricity — Reynolds' free theorems, the law that a polymorphic type constrains its inhabitants; and Hindley–Milner inference — unification (W13) plus let-polymorphism, the runnable engine.

**Recursion theory — Kolmogorov complexity, the arithmetical hierarchy, Turing degrees, and Rice's theorem (recorded 2026-12-22).** Turing machines and the recursion theorem (U26), the complexity classes (U27), and the halting problem are covered. The genuine additions: Kolmogorov complexity — the length of the shortest program that outputs a string, the computability cousin of W19's entropy (statistical vs algorithmic information, incompressibility as randomness); the arithmetical hierarchy — the quantifier-complexity stratification of the undecidable, the recursion-theory analog of U27's polynomial hierarchy (the halting problem Σ⁰₁-complete); Turing degrees — the "how unsolvable" partial order, a witness of U8's orders with the jump as its monotone map; and Rice's theorem — every nontrivial semantic property is undecidable. Recursive ordinals and Kleene's O connect to U34. The oracle machine is the model behind the jump (a Turing machine with a halting-problem oracle); infinite-time and real/BSS computation are the transfinite/real variants.

**Complexity theory — descriptive, circuit, and interactive bridges (recorded 2026-12-22).** U27 covers reductions, NP-completeness and the class hierarchy. The genuine additions are the bridges to other wings: descriptive complexity (Fagin's theorem) — NP is existential second-order logic, a complexity class as a logic fragment, bridging U32's model theory and second-order logic with U27; circuit complexity (NC, AC, P/poly) — a class as what a circuit family computes, the Circuits-and-EDA note's DAG reading; the polynomial hierarchy — the feasible analog of the arithmetical hierarchy (the recursion-theory note); and interactive proofs (IP = PSPACE), probabilistic classes (BPP, RP), and parameterized complexity (FPT, the W-hierarchy) — the game, probability, and parameter bridges.

**Information theory — mutual information, the data-processing inequality, channel capacity, and rate-distortion (recorded 2026-12-22).** Entropy + Huffman/arithmetic/LZW (W19), error-correcting codes (U5/W13), information geometry (U20), and Kolmogorov complexity are covered. The genuine additions are the core quantities and laws: mutual information — the shared-information quantity of which entropy is the diagonal (I(X;X) = H(X)); the data-processing inequality — a Markov chain only loses information (I(X;Z) ≤ I(X;Y)), the law over DSA's MarkovChains; channel capacity — the supremum over input distributions, the "capacity as a supremum law" made concrete and the bridge from entropy to the codes; and rate-distortion — lossy compression's tradeoff, tying W4's approximation to the entropy fact.

**Quantum information theory — von Neumann entropy, CPTP channels, Bell/nonlocal games, and QEC (recorded 2026-12-22).** U52's QM (qubits, Pauli, Born), U48's C*-algebras, U42's monoidal structure, and the classical information-theory note are covered. The genuine additions are the noncommutative reading: von Neumann entropy — S(ρ) = −Tr(ρ log ρ) over density matrices (positive trace-one operators in U48), Shannon's noncommutative cousin; quantum channels (CPTP) — completely-positive trace-preserving maps, the positive-map analog of the classical channels; Bell inequalities / nonlocal games — the CHSH game's classical value is less than its quantum value, a GameTheory witness with the inequality as the law; and quantum error correction (stabilizer codes) — U5's noncommutative cousin. The Holevo bound and quantum capacity are the "channels and entropy with capacity" row.

**Quantum computing — Shor/Grover, the QFT, quantum circuits, gate sets, and BQP/QMA (recorded 2026-12-22).** U52's qubits/Pauli/Hadamard/Born/entanglement and the quantum-information note are covered. The genuine additions are the algorithms and circuits: Shor's algorithm reduces to DSA's factorization (the number-theory content), Grover's to search, Simon's to period-finding, and Deutsch–Jozsa to query separation — simulated over the qubit vector space U52 ships; the quantum Fourier transform is U7's finite Fourier over a cyclic group, a quantum witness; quantum circuits are a DAG of unitary gates, the Circuits-and-EDA note's circuit DAG made reversible; universal gate sets and Solovay–Kitaev are the compilation facts; and BQP/QMA are the quantum complexity classes over U27's hierarchy. Quantum complexity theory, over those classes: QMA-completeness of the local Hamiltonian (Kitaev's theorem) is the quantum Cook–Levin, the quantum analog of SAT's NP-completeness (W13); quantum query complexity and the adversary method are the query measure; the inclusion hierarchy is BPP ⊆ BQP ⊆ QMA ⊆ PSPACE; and QIP = PSPACE is the quantum interactive-proofs analog.

**Probability theory — concentration inequalities, limit theorems, and Bayes' rule (recorded 2026-12-22).** The structures — distributions/samplers, Markov chains, martingales, measure spaces (U6/U15/U39), information geometry (U20) — are covered. The genuine additions are the laws: concentration inequalities (Markov, Chebyshev, Chernoff, Hoeffding) — the tail-bound laws that justify W2's sketches' accuracy guarantees; the limit theorems (law of large numbers, central limit theorem) — the convergence laws over the samplers; and Bayes' rule — the inference law the detection/communication notes already use implicitly.

**Mathematical statistics — the Cramér–Rao bound, hypothesis testing, sufficient statistics, and least squares (recorded 2026-12-22).** U22's estimation/admissibility, Welford (W8), and the probability note's Bayes/concentration are covered. The genuine additions are the laws: the Cramér–Rao bound — the variance lower bound `Var ≥ 1/Fisher`, over U20's Fisher information; hypothesis testing — the Neyman–Pearson decision law (noted in the communication facts); sufficient statistics — the factorization theorem, the mutual-information fact that a sufficient statistic preserves `I(θ; X)`; and least-squares regression — an orthogonal projection, the linear-algebra reading (the numeric fitting is W12's side).

**Microeconomics — Arrow's theorem, mechanism design, the welfare theorems, and revealed preference (recorded 2026-12-22).** U24's preferences/choice/general equilibrium (Walrasian being implemented), U23's game theory, and W1's matching are covered. The genuine additions are the aggregation and incentive side: Arrow's impossibility theorem — no non-dictatorial social-welfare rule satisfies unanimity and IIA, an order-aggregation impossibility over U8's orders and game theory; mechanism design and auctions (Vickrey, the revelation principle) — the incentive framework over U23's game theory; the welfare theorems — a competitive equilibrium is Pareto efficient, tying U24's equilibrium to efficiency; and revealed preference (WARP/SARP) — the consistency conditions over U24's choice content.

**Macroeconomics — the Solow model, OLG, the multiplier, and macro DP (recorded 2026-12-22).** Unlike micro (U24 + game theory), macro is entirely absent. The genuine additions: the Solow growth model — the capital-accumulation difference equation k_{t+1} = (1−δ)k_t + s·f(k_t) whose steady state is a fixed point (U9's content); the overlapping-generations model — an infinite sequence of two-period generations over DSA's Sequences; the Keynesian multiplier — Y = C + I + G with C = cY, a system of linear equations; and macro as dynamic programming — the intertemporal value function, U9's least fixed point / the DP machinery (the DSGE program as a fixed point of a Bellman operator). DSGE and business-cycle estimation stay numerical (W12). RL's core is the same Bellman fixed point: MDPs as the Markov-chain + actions model (U6), and value iteration / Q-learning as its synchronous/asynchronous fixed-point iterations (U9).

**Finance — the time value of money, the FTAP, the binomial model, and risk measures (recorded 2026-12-22).** Like macro, finance is entirely absent (only named in the conservative-networks note). The genuine additions: the time value of money — discounting, compounding, and annuities, geometric-series facts over DSA's Sequences; the fundamental theorem of asset pricing — no-arbitrage iff a risk-neutral measure exists, and risk-neutral means prices are a martingale (U15); the binomial option-pricing model — a recombining lattice, a tree over transition probabilities; and risk measures — VaR is a quantile, CVaR a tail average, reducing to W2's quantile sketches. Black–Scholes stays on U49's SDE side, and Markowitz needs quadratic optimization.

**Game theory — the Shapley value, surreal numbers, and replicator dynamics (recorded 2026-12-22).** The non-cooperative side (U23's Nash/minimax, the GameTheory contracts, GameSearch) and the impartial combinatorial side (Sprague–Grundy) are covered. The genuine additions are the missing counterparts: the Shapley value and the core — the cooperative dual of Nash, a fair-division axiom system and the stability condition; surreal numbers and partizan games — Conway's "a game is a number", the partizan dual of Sprague–Grundy (connecting to the "Types and categories" row's surreal arithmetic); and replicator dynamics — the evolutionary game ODE over U49's content. Repeated, Bayesian, and stochastic games are thin companions over the Markov/probability content.

**Decision theory — the vNM theorem, maximin/minimax regret, and prospect theory (recorded 2026-12-22).** Decision under certainty is U24's preferences/choice, and online decision is W5's competitive ratio. The genuine additions are the risk/uncertainty side: the von Neumann–Morgenstern theorem — rational preferences over lotteries are expected-utility maximization, under the vNM axioms (completeness, transitivity, continuity, independence), tying U24's preferences to the probability content; maximin and minimax regret — the no-probability uncertainty criteria, U23's minimax applied to decisions; and prospect theory with the Allais/Ellsberg paradoxes — the behavioral facts (expected utility fails descriptively).

**Cellular automata — elementary CA, subshifts of finite type, the Wolfram classification, and reversible CA (recorded 2026-12-22).** Conway's Life (Domain/Games/Life, plus the other lattices from B9) is covered. The genuine additions are the broader theory: elementary cellular automata (the 256 Wolfram rules) — rule 110 is Turing-complete (over U26's computability), rule 30 is random (over the probability content); subshifts of finite type — a CA's configuration space is a shift space, the Sequences + topological reading; the Wolfram classification — the four qualitative behaviors (homogeneous, periodic, chaotic, complex); and reversible cellular automata — the invertibility condition.

**Automata theory — pushdown automata, Büchi automata, weighted automata, and the Chomsky hierarchy (recorded 2026-12-22).** Finite automata, regular languages, Myhill–Nerode (U25), Turing machines (U26), Kleene algebra, Aho–Corasick, and suffix automata are covered. The genuine additions are the stack above finite: pushdown automata — the context-free automaton, the machine side of the noted grammars (W13's CYK/Earley); Büchi/ω-automata — the infinite-word machine for temporal logic, the automaton side of the recorded Kripke-frame/LTL; weighted automata and transducers — semiring-weighted machines, a witness of U1's ISemiring; and the Chomsky hierarchy — the four-level taxonomy (regular ⊆ context-free ⊆ context-sensitive ⊆ recursively enumerable). DFA minimization (Hopcroft) and tree automata are thin.

**Formal languages — the syntactic monoid, closure properties, the pumping lemmas, and decidability (recorded 2026-12-22).** Regular languages and Kleene algebra (U25), context-free (noted in W13), the Chomsky hierarchy, and the automata side are covered. The genuine additions: the syntactic monoid — a language's algebraic invariant, with "a language is regular iff its syntactic monoid is finite", algebraic language theory reducing to U1's monoids; closure properties — the per-class facts (regular closed under boolean operations, context-free closed under union but not intersection); the pumping lemmas — the non-membership conditions; and decidability results — regular equivalence decidable, context-free equivalence undecidable, over U26's computability.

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
    and stamped witnesses (`Relations/Graphs/Properties/`) are a partial map from an identity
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
  - *Scan:* `Operations/Monoids/`, read by `PrefixSums` (DataStructures) and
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
      `Relations/Constraints/` reading `DisjointSet` and `BinomialRow`, Minesweeper reading
      both - the exact-cover split (problem in Domain, solver in Algorithms). Natural, not forced.
    - Go's walks: `Domain/Games/Go` now reads `Relations/Graphs` and `Relations/Graphs/Grids`,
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
    - The LCA sits beside the tour, not in `Relations/Graphs/Acyclic/Forests/Trees/Ancestry`, because it is hardwired to one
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
