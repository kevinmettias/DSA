# Architecture rationale and detailed evidence

This file holds detailed operational notes, migration status and case studies linked from
[ARCHITECTURE.md](ARCHITECTURE.md). The section numbers are the architecture document's
stable IDs; these sections record the reasoning and detail behind the rules while
ARCHITECTURE.md states the rules in force. Nothing here is a rule; where this file and
ARCHITECTURE.md disagree, ARCHITECTURE.md is right.

Navigation: [DOCUMENTS.md](DOCUMENTS.md) · [ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md).


### 17.9 Gate-compliance notes for the new tiers

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#179-gate-compliance-notes-for-the-new-tiers).

§6 records the repo's standing gate notes; these are the ones §17's own conventions create.

- **`check-responsibility-extraction` is waived tier-wide over `DSAExperimentation.LeetCode.Solutions/*/*Solution.cs`.**
  The check reads three or more public declarations sharing a name prefix as a hidden module
  boundary. §17.3's `<Operation>By<Strategy>` naming produces that prefix wherever a problem has
  enough strategies or overloads — `MinTurnsByMutationQueue`/`MinTurnsByReduceGraph`, each with a
  LeetCode-shaped and a hoisted overload, is four declarations sharing `Min` — so the check fires on
  196 of the 1,105 solution files (measured 2026-10-03), on the convention working as designed. The
  boundary it infers is already the file: the shared prefix is the one operation the problem asks
  for, and splitting the strategies apart is exactly the drift §17.1 exists to undo. This is a
  waiver on the *convention*, not on any one file's shortcomings.
- **`check-constant-placement` was waived on the types whose subject IS their constants**,
  `ModularArithmetic` and LC 752's `LockWheels`. The check's own prescribed remedy is "move them to
  a type of its own, in its own file whose subject IS these values", and each already was that type,
  yet it still fired. Both waivers went with their types, when the general lock and the modulus
  witnesses replaced them (§17.10).
- **A search reports "no path" as `null`, not as a shared sentinel.** `HammingSearch` returns
  `int?`: a public `Unreachable = -1` on a search type is the smell `check-constant-placement`
  names, and with a nullable result each caller maps "no path" onto its own problem's convention
  (LC 127 reports `0`, LC 433 reports `-1`) instead of agreeing on a magic value in between.
- **LeetCode's reporting conventions are declared once, at the root of the tier.** `-1` for "no
  valid answer" is LeetCode's convention, not any one problem's value, so it is
  `LeetCode/LeetCodeAnswer.cs`'s, and `check-duplicate-constant` flags a solution that declares its
  own. `1_000_000_007` is the same kind of convention, and lives beside it as
  `LeetCode/LeetCodeModulus.cs`. What a modulus is belongs to `Domain/Mathematics/Modular`, and the
  arithmetic over one to `Algorithms/NumberTheory` (§17.6); which prime LeetCode reports in is
  LeetCode's.
- **`check-test-coverage` asks for a corresponding file and member-named methods, nothing more.**
  It wants a test file whose **name corresponds to the source file** and whose **method names
  mention the members**: `HeapTests`' ordinary `Push_Pop_MinHeap_ReturnsElementsInAscendingOrder` /
  `TryPeek_EmptyHeap_ReturnsFalse` satisfy it. Its findings are cleared by writing those tests,
  never by a waiver (§18.2).
- **A benchmark class's harness coverage is one generic check, plus a companion only where it pins
  something.** A benchmark's arms are entry points the runner invokes; whether each arm answers
  *correctly* is owed by the solution's own tests (§17.7), and what the harness owes is narrower:
  that its arms time the same question on a reproducible input. `Benchmarks.Tests/BenchmarkArmsTests`
  asserts that once for every class with a `[Benchmark]` method, found by reflection, so a new
  benchmark is covered the moment it exists. At each `[Params]` member's smallest value, on a fresh
  harness per arm: rebuilding the workload reproduces it, every arm answers the same on a rebuilt
  harness, every arm answers what the baseline answers, and every arm answers the same when called
  again on the harness it already ran on, with only its `[IterationSetup]` re-run in between, as
  BenchmarkDotNet calls it across iterations. Answers are compared by walking their
  fields (`AnswerGraphText`), so node-returning arms and void arms that rewrite the harness are
  compared by shape and value. The per-problem knowledge it cannot learn by reflection lives in
  `ArmAgreement`, each entry with its reason: answers LeetCode leaves unordered, random draws, and
  arms whose valid answers differ by design. An entry is for a difference the *problem* allows, not
  for a harness defect — an arm that drops what it builds, a solution that seeds itself, an arm that
  consumes the workload it was handed, a workload outside the problem's contract are fixed instead. A `<Benchmark>Tests` companion exists only to
  assert what that check cannot — an expected value derived independently of the arms, a property
  of the workload's shape, a size other than the smallest. A companion that compares arms only with
  each other restates the generic check under a different name, and is not written.
- **Every library tier owes direct unit tests, and the LeetCode tier is a layer on top, not a
  substitute.** A data structure, algorithm, mechanism or domain model is not covered because some
  LeetCode solution happens to compose it: a coverage tree shaped that way can only tell you a
  problem's answer changed, not which piece broke. `DSAExperimentation.Tests/` mirrors the source
  tree for exactly this reason: `Domain/Devices/Locks/CombinationLockTests.cs` tests
  `Domain/Devices/Locks/CombinationLock.cs`.
- **A type's rationale goes in prose here, never in `<remarks>`, and `check-doc-schema` is why.**
  `<remarks>` is C#'s catch-all bucket: the check projects it as free prose rather than a section,
  because a type's doc is otherwise only its summary plus the sections its signature implies
  (`<param>`/`<returns>`/`<exception>`/`<example>`), and an essay is none of those.
- **Two advisories are accepted rather than fixed.** `check-transposable-parameters` on signatures
  like `LadderLengthByMutationQueue(string beginWord, string endWord, ...)` is reporting LeetCode's
  own problem signature, which the solution tier deliberately mirrors; and `check-type-nature` on
  `AddBinarySolution.DigitWalk`. Both are advisory and neither fails the gate.
- **`check-abbreviations` is waived on `EnglishMultigraphs`, whose names are spellings.** Its
  named values are the digraphs and the trigraph themselves, `Ch`, `Sh` and `Tch`, which the
  check reads as abbreviations; a multigraph has no other name, and one called by an example
  word (`Church` for ch) would name the word, not the letters. `Language/Phonetics` went the
  other way: check-folder-organization flagged fifteen flat files, and they were grouped into
  `Vowels/` and `Consonants/`, the IPA chart's own division, rather than waived.
- **A preset's small numbers are internal constants behind public static members.**
  `SharedValueCopyTests` reads a public library constant as the source of every solution constant
  with its value that shares a word with its name or its type's, and a number over ten on its value
  alone. Public `TwoPlayers.Count`, `ConnectFourBoard.Rows` and `GomokuBoard.Size` made copies of a
  dozen solutions' unrelated 2s, 6s and 15s. The player counts and the m,n,k presets keep such
  numbers as `internal const`, which `TicTacToeRules.BoardSize` and the turn orders still fold, or
  as a literal in the witness member, as `EightPuzzle` does, and state them publicly as the witness
  members (`Players`, `Columns`, `Rows`, `InARow`), as `GridStep.QuarterTurnsPerTurn` stands behind
  `RotationOrder`. A solution that needs one reads the member.
- **Two waivers in `Domain/Mathematics/Metrics`, each narrowed to its message.**
  `check-abbreviations` reads the `Lp` of `LpNorm` and `LpNormTests` as an abbreviation; it is
  the norm family's mathematical name, as L1, L2 and L∞ are its members'.
  `check-doc-placement` pairs a member with an interface member by name alone, so it reads
  `L1Norm`'s and `LInfinityNorm`'s generic `Length` and `Distance` overloads as restating
  `ILpNorm`'s. None implements the contract, whose double members those types implement
  explicitly, and an `<inheritdoc/>` would document parameters they do not have. The members
  that do implement it, the exponents and `L2Norm`'s length and distance, carry
  `<inheritdoc/>`.
- **A search's axes are its parameters, and its table is a struct on purpose.**
  `check-parameter-count` is waived on `AlphaBeta`, whose three methods take the game, the
  evaluation, the move ordering, the position and the depth: the first three are struct
  witnesses the caller picks, and grouping them would only move the same type arguments onto a
  type that names nothing the search has (`DepthLimitedSearch` is that grouping, internal).
  `check-value-sharing` is waived on `TranspositionTable`, a struct around its dictionary so the
  search's instantiation stays exact (a reference-type argument makes it shared generic code);
  its copies share the one table, which is the point. `check-responsibility-extraction` is
  waived on `BitboardGame`, whose nine public declarations are the four `IAlternatingGame`
  members, the type and its constructor, and the three reads of its move numbering
  (`ChoicesOf`, `ChoiceOf`, `Replay`). The other value types that hold masks (`BitboardGame`,
  `OpenLinesEvaluation`) hold them as `ImmutableArray`, which `check-value-sharing` accepts, and
  `DepthLimitedSearch`'s stack-or-heap move buffer keeps C#'s conditional idiom, waived as in
  `SpragueGrundy`. `check-instance-free-members` is waived on its `UnsearchedValue`, which reads
  the primary constructor's captured game and evaluation; the check's C# front end lists only
  fields, properties and methods as instance members. `OpenLinesEvaluation`'s weights, 16 and 4, are internal constants, as the
  presets' small numbers are: `SharedValueCopyTests` read public ones as the source of two
  solutions' unrelated 16s.
- **Gomoku's wide board: one subject past eight declarations, internal small numbers, and a
  private constructor.** `check-responsibility-extraction` is waived on `Bitboard256`, a value type
  whose public surface is its arithmetic, as `ulong`'s is: the operators, the shifts that carry
  across its words, and the counting reads by which a game numbers its moves; on `InARowLines`, the
  padded layout and the rule's reads on it, which share the stride's line steps; and on
  `InARowGame`, as on `BitboardGame`, for the same layer. `check-primary-constructor` is waived on
  `Bitboard256`, whose private constructor keeps its words out of the contract, as `Ordinal`'s and
  `Cardinal`'s do. `check-test-coverage` is waived, scoped by message, on `Bitboard256`'s four
  operators: the check names an operator by its spelling, `operator &`, which no test method's
  name can spell, and one test holds all four to a `BigInteger`'s. `Bitboard256.Capacity` (256),
  `InARowLines.Stride` (16) and the line shortfalls `OneShort`, `TwoShort` and `ThreeShort` are
  internal: `SharedValueCopyTests` read a public 16 and 256 as the source of three solutions' own.
  `BitboardGame`'s `Draw` and `NotOpen` and `WinningSets`' `DifferentBoard` became internal, so
  `InARowGame` and `InARowLines` read them rather than declare copies
  (`check-duplicate-constant`). `check-folder-organization` is waived on
  `Domain/Games/PositionalGames`, twelve files with the wide board's three; a `Bitboards/` subfolder
  for the six bit-mask types would move Connect Four's, and is left to the owner as a batch of its
  own.
- **Algorithm X's visitors are structs passed by reference, and its links one structure.**
  `check-mutable-struct` is waived on `FirstCover` and `CoverCount`, and `check-value-sharing` on
  `FirstCover`: a visitor is a type argument constrained to struct and passed by ref, so the
  search compiles its call in and what it records stays in the caller's copy, the in-order hooks'
  reasoning; `FirstCover`'s array is the copy it made of a cover, never written through.
  `check-responsibility-extraction` is waived on `DancingLinks`, whose nine public members are the
  matrix's operations as Algorithm X makes them, every one over the same private link arrays, and
  on `AlgorithmX`'s three `Try` names, its two entry points and one level of its recursion, read
  as `CircularBuffer`'s waiver reads `Try`.
- **The polyomino presets keep their letters, and `Polyform` is one value's surface.**
  `check-single-letter-name` is waived on `Tetrominoes` and `Pentominoes`: each piece is named by
  the letter it is the shape of, Golomb's names and the Tetris Guideline's, read qualified by its
  set (`Pentominoes.X`), as `ChessPiece.Rook` is read; spelling a letter out would rename the piece
  to something no source calls it. `check-responsibility-extraction` is waived on `Polyform`, whose
  ten public declarations are one subject, a set of cells under the lattice's symmetry group: making
  one, the group's two generators acting on it, the orbit and stabilizer under an equivalence, each
  read through the same private walk of images, and the value protocol, as `Bitboard256`'s waiver
  reads. The implementations of `IPolyformCells`, `IPolyformEquivalence` and `IPieceSupply` inherit
  their contract's documentation (`check-doc-plagiarism`), and say what is particular to them in
  their type comments.

### 17.10 Migration status

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1710-migration-status).

Complete: every covered problem has its `<Problem>Solution` in
`DSAExperimentation.LeetCode.Solutions/<Problem>/`, and its test and benchmark are harnesses over it. Count
this by solution-file existence, not by the coverage manifest's tier tag, which under-reports.

In progress: moving the domain knowledge problem folders still hold into `Domain/` (§17.6). A pilot
of seven subjects, chosen to be unlike each other, has settled where the line falls:

- **Sudoku and tic-tac-toe moved.** `SudokuRules` (LC 36, LC 37) and `TicTacToeRules` (LC 1275)
  hold the board, its notation and its rule. Each problem folder keeps LeetCode's encoding of
  them, such as LC 1275's answer strings and its move replay. Since §17.5's rethink every arm reads
  the rules, the baselines among them.
- **Calendars was a shape.** That a booking is half-open, `[start, end)`, is said by five
  problems, so it is a shape, and shapes are tier 1 (§17.6). `IntervalSet` gained the half-open
  overlap question, and My Calendar I and II ask it instead of storing `end - 1`.
- **Accounts had no code to move.** With LC 721's strategy and LeetCode's row encoding taken
  away, what remained was a sentence.
- **Three were not domain at all.** Token expiry and the smallest free number apply a rule of
  their own that the caller sees, so they are mechanisms (§17.6b): `ExpiringSet` (LC 1797) and
  `SmallestFreeAllocator` (LC 1845, LC 2336). The history cursor drops only what an operation
  names by its position, so it is a data structure, `CursorSequence`. LC 2296 adopted it, and
  LC 1472 declined it on measurement (§13.3).
- **A bounded deque is a data structure.** Its bound refuses a push and drops nothing, so it is
  one configuration of `CircularBuffer`, with the deque, the queue and the bounded queue (§20).

The pilot's test for the rest: take away every strategy and LeetCode's encoding, and see what
stays. A rule of the problem's world, in that world's terms, is `Domain/`. A shape other problems
share is tier 1. A rule the structure applies on its own is a mechanism. If nothing stays, there
is nothing to move. The rest goes subject by subject, every arm reading `Domain/`, baselines
included (§17.5). When the pilot ran, baselines still kept their own copies; §17.5's rethink of
2026-11-02 ended that, and L8's sweeps moved the copies left onto their facts.

Two rules govern each move:

- **An adoption is done when breaking it breaks a test of the problem itself.** For every Domain
  member a problem adopts, a mutation of that member, made in a mirror of HEAD, must fail one of
  the problem's own tests, not only the Domain type's tests. LeetCode's published examples are
  often too few for this. LC 1041's never told a right turn from a left, LC 17's never named keys 4
  to 9, and LC 289's never crowded a cell. A mutation that survives gets the example that kills it,
  in the same commit.
- **The most general exact form.** In the owner's words (2026-11-02): "do the most general form for
  a die, and do the same for other things too. that is part of the goal of this entire
  dsaexperimentation, it applies not just to modularity of data structure and algorithms but also
  domain logic and mechanisms." A subject is built in the most general form that is still exact, its
  well-known real-world variants shipped as presets and its parameters measured to cost nothing.
  Where the general form would stop being exact, it stops and names what it assumes. This replaces
  the earlier rule, which generalized only once a second variant existed in the repo.

The migration waves, the Domain subject decisions and the chronological decision log that
followed are history; they are in
[ARCHITECTURE-HISTORY.md](ARCHITECTURE-HISTORY.md#1710-migration-status-and-decision-log).

## 19. The pieces the solutions kept writing

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#19-the-pieces-the-solutions-kept-writing).

A survey of the solution tier found the same mechanisms hand-written dozens of times over, each
copy a little different: the long spelling of `MergeSort`/`BinarySearch` over an array (§9.5), a
sorted copy of an input the solution may not reorder (§11.3), binary search on the answer (§9.6), a one-way union-find link (§10.1), and the six below. Each was
added to tiers 1–2 with its own tests (§18.4), and then the *composed* arms were moved onto it.
Baselines were left alone, along with any helper or constant a baseline reaches, because a baseline
is what you would write without this repo (§17.5). The classification calls, each made before the
code and reviewed against this document, follow.

### 19.1 `MonotonicDeque`: a window order, not a heap order or an element algebra

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#191-monotonicdeque-a-window-order-not-a-heap-order-or-an-element-algebra).

Fifteen solutions kept a `Deque<int>` of indices, popping from the back every entry the new value
dominated and from the front every index the window had passed. `DataStructures/Sequences/Deques/Monotonic/`
does it once, storing each key beside its position so a key computed on the fly (`dp[i]`, `y - x`)
needs no array to be read back from. Positions must be pushed in non-decreasing order, a
precondition law. Like Queue and Stack, it sits in a folder of its own beside the structure it
composes (§13.5).

Its one axis is `IWindowOrder.IsDominatedBy(resident, arriving)`: does the arriving key make the
resident unable ever to be the window's extremum again? That is a Topology witness under §5's first
row, because it is re-derived on every push and max versus min changes what the front reports.
Neither ready-made contract fits. `IHeapOrder` is `Heap`'s own Topology contract (§5 step 5).
`Maximum`/`Minimum` are monoids, and a monoid does not promise that `Combine` returns one
of its arguments, so a deque over `Addition` would compile and mean nothing. Ties are dominated,
because every hand-written copy evicted them; a "keep ties" order would be a third witness.

`MinMaxWindow<Key>` pairs the two orders. Six solutions bound a window by its range rather than its
width (LC 1438, 2762, 3578, 3589, 3835 and 3845). Each pushed every value into a max deque and a min
deque, stepped the left edge forward while max − min, or a cost built on it, was too large, and
evicted from both at every step. It adds no axis. Both orders are fixed, because a range is both
extrema, and a caller that wants one extremum wants `MonotonicDeque`. It reports the range as keys
alone, because none of the six read where an extremum sat. Every push and eviction reaches both
deques, so they are empty together. The shrink condition stays with each caller, since that is
where the six differ. It is a readonly struct, and its callers hold it in a local and pass it by
value, for the reasons §19.8 measured.

### 19.2 `PrefixSums`: a consumer of the group chain, with a view rather than an interface

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#192-prefixsums-a-consumer-of-the-group-chain-with-a-view-rather-than-an-interface).

`DataStructures/Sequences/Aggregates/` is the static sibling of `FenwickTree`: running totals under an
`IAbelianGroup` (§11.4), answering an inclusive range by one `Invert`. It joins the element-algebra
chain as a consumer and adds no contract to it. It is a sealed class that *exposes* an
`ArraySequence` view, `Totals`, for `BinarySearch`, rather than implementing
`IRandomAccessSequence` itself. That is §9.4's shape: the Sequence contracts belong to the algorithms
that consume them. The exclusive read is named `TotalBefore(end)`, not `PrefixQuery`, because
`FenwickTree.PrefixQuery` includes its index, and an exclusive member under the same name would be
the off-by-one this type exists to remove. Widening `int` input to `long` totals stays the caller's
choice, as choosing `Addition<long>` already is.

`MatrixPrefixSums` is the same totals over a matrix, which LC 304's region sums were building by
hand. LC 1738's coordinate xors build one too, but read every total in a loop, where `TotalBefore`'s
bounds checks measured about 10% slower at 300 x 300, so it keeps its own table. `TotalBefore(rowEnd, columnEnd)` combines the top-left
rectangle before both ends, and `Query(top, left, bottom, right)` answers an inclusive rectangle from
four of those totals: the bottom-right one and the corner, less the strip above and the strip to the
left. Regrouping the four is sound only because `IAbelianGroup`'s operations commute, a law a
one-dimensional range never needed. Rows arrive jagged, the shape the problems hand over, and a
ragged matrix is refused. It has no `Totals` view, because no caller binary-searches a 2-D table.

### 19.3 `CompressedCoordinates`: a data structure by shape, filed by what it composes

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#193-compressedcoordinates-a-data-structure-by-shape-filed-by-what-it-composes).

The sorted distinct values of an input, ranked so a Fenwick or segment tree can be sized by `Count`
and indexed by rank. By §5 step 7 it would be a data structure, hardwired to its one array. It
builds with `MergeSort` and answers with `BinarySearch`, though, so it lives in `Algorithms/Sequences/Searching/`
for the reason `HammingDistances` lives in `Algorithms/` (§17.6): in `DataStructures/` it would
invert the tiers. `RankOf` throws for a value the set was not built from. A caller ranking a derived
value finds out at once instead of reading a neighbour's slot, and `LowerBound`/`UpperBound` stay
for thresholds that need not be members.

### 19.4 `BreadthFirstDistances`: naming an engine call, not a new mechanism

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#194-breadthfirstdistances-naming-an-engine-call-not-a-new-mechanism).

`Reduce.Graph` in breadth-first order with `DistanceMapReduceAlgebra` was written out with all six
type arguments at a dozen call sites. `Algorithms/Graphs/ShortestPaths/BreadthFirstDistances.From` names
it once with the three that vary. `GridShortestPath` and `HammingDistances` now forward to it and
stay, because each still fixes those three types for its own family. It is its own file rather than
a `ShortestPath` method for §16.1's reason: same output shape, no shared mechanism.

### 19.5 `PascalTriangle`: the general form of `FactorialTable`

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#195-pascaltriangle-the-general-form-of-factorialtable).

`FactorialTable<TModulus>` divides by factorials through modular inverses, which only a prime
modulus guarantees, so it takes an `IPrimeModulus` witness (§17.6). `PascalTriangle`
builds by addition, so any modulus works — 10 and 5 are the ones LeetCode asks for — and an exact
mode holds coefficients through row 66, the last whose middle entry fits in `long`. The modulus is
the caller's, so it is an `Algorithms/NumberTheory` type beside `ModularPower`, not a LeetCode one.
Two composed arms use it today, fewer than the eight that moved `FactorialTable`, after a third went
back to a rolling row (§19.8). It was built anyway, on the owner's call that an exact and
composite-modulus binomial table belongs in the library before more solutions hand-roll one.

### 19.6 The alphabet: one contract, and its presets by language

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#196-the-alphabet-one-contract-and-its-presets-by-language).

`LowercaseAlphabet` was declared beside `LowercaseTrieNode`, while twenty-two solutions declared their
own `AlphabetSize = 26`. It moved to the root of `DataStructures/` and gained `IndexOf`/`LetterAt`,
which throw outside the alphabet rather than return -1, because a wrong slot silently reads another
letter's count. An uppercase twin followed for LC 424 and LC 621, and `LetterNumbers` and
`EnglishVowels` each restated part of the same alphabet. The owner asked for one general alphabet,
covering both cases and usable for other languages, built by composition (2026-11-02):

- **The contract is tier 1.** `DataStructures/Associative/Alphabets/IAlphabet` is an index scheme: `Size`,
  `IndexOf`, `TryIndexOf` and `LetterAt`, each static abstract, so code generic over a preset is
  compiled for that alphabet and a slot folds to arithmetic or a table read. It is a shape any
  structure can be generic over, so §17.6's first rule files it in `DataStructures/`. `LetterRun`
  is the layout of an alphabet that is one run of character codes, and `LetterTable` of one spelled
  out in order, with its slots read from a table: most of the world's alphabets are not one run
  (Russian's ё is coded after я), and a test-only Russian alphabet proves the contract beyond English. `ILetterSet` and `LetterSet` are
  a named subset of an alphabet's letters, read as a mask over its slots: a primitive static
  readonly field the JIT reads as a constant.
- **The presets are Domain's.** Which letters, in what order, is a writing system's fact:
  `EnglishLowercase` and `EnglishUppercase`; `CaseFolded`, two cases sharing slots, exact only
  where case pairs letter for letter; `EnglishLetters`, English's two cases folded, with English's
  numbering of its letters, which is English's and not every alphabet's; and `EnglishVowels`, a
  letter set over it.
- **Composition, not inheritance.** A preset is a struct that forwards to a layout, and folding case
  composes two alphabets. Nothing derives from anything.
- **A count belongs to the alphabet, not to a case.** English has 26 letters, and each case has 26
  slots because English pairs them one for one, so the one constant is `EnglishLetters.Size`, and
  the two case presets answer the interface from it. A count table reads `new int[EnglishLetters.Size]`,
  one slot per English letter, in whichever case the problem writes.
- **One source per fact.** `EnglishLetters.Size` stays `const`, with the interface member
  implemented explicitly, so a caller that needs a constant has one and `LibraryValueCopies` (§17.5)
  still sees a copy of it. A letter set's letters are an array, the one source its count and its
  spelled-out string are read from (the owner's ruling), so the vowels' count is derived rather than
  written beside them; as a non-constant it is no longer one `LibraryValueCopies` compares.

Graph/Hamming's `Alphabet` record, the letters a mutation substitutes from, was kept separate as a
runtime-chosen set (§5 step 5), but only two fixed values ever built it: the English lowercase letters
and DNA's bases. It folded into the contract: `HammingGraph.OneCharacterMutations<TAlphabet>` and
`HammingSearch.MutationDistance<TAlphabet>` take the alphabet as a type argument, which still cannot
be transposed with the value mutated, and `StandardAlphabets` went. When this was written, a solution
adopted an alphabet only when no baseline read its constant, because the owner had ruled on
2026-10-04 that a baseline may not read even a compile-time constant from a core type. §17.5's
rethink of 2026-11-02 retired that ruling: a baseline reads facts and contracts, and L8's sweeps
moved the copies that rule had left onto their facts (the harness's 26s among them).

### 19.7 `NearestBoundary` dispatches statically

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#197-nearestboundary-dispatches-statically).

The monotonic-stack sweep chose its relation and direction through two private enums, switched on
every comparison inside the pop loop. Both are now private struct witnesses, so each of the eight
public forms is its own instantiation with the comparison inlined. The public surface is unchanged,
and the sweep was then adopted by the composed arms whose hand-written stacks computed exactly a
boundary array.

The sweep keeps no stack either. Once it has placed a position p, a monotonic stack would hold
exactly the chain p, boundary(p), boundary(boundary(p)), and so on down. The sweep walks that chain
through the boundary array it is filling, so it makes the stack's comparisons in the stack's order
and allocates only its result. The chain must end at something that is not a position, so a
caller's `none` that is a position is swept with -1 and written in afterwards. The first
static-dispatch version kept a `Stack<int>`; measurement removed it (§19.8).

### 19.8 What adoption was measured to cost

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#198-what-adoption-was-measured-to-cost).

§12.4's rule held for every adoption here: measure a new axis before calling it free. Each
adopter's benchmark class ran out of process on the commit before its adoption and on the commit
after it, alternating the two sides class by class. The comparison is the composed arm's ratio to
its own baseline arm. The baseline's code is the same on both sides, so it absorbs whatever load the
machine carried while each side ran. When the baseline itself moved more than the change being
judged, the pair was re-run rather than read.

Three results changed the code instead of being recorded:

- `NearestBoundary` kept its pending positions in a `Stack<int>`, and four adopters regressed at one
  size or both, CountSubmatricesWithAllOnes by up to 51%. Now that it follows the boundary chain
  (§19.7), eight of the twelve benchmark classes that run it are 13–57% faster than before the
  adoption. CountSubmatricesWithAllOnes, NextGreaterNodeInLinkedList and OddEvenJump are no slower.
  NextGreaterElementI is faster at n = 200. At n = 1000 it read 22–30% slower in two passes, but
  on that same arm the chain then measured 16% faster than the stack. That reading is the
  machine's load (below), not the sweep.
- `PascalTriangle` reduced every entry with a 64-bit `%`, even in exact mode, where no entry ever
  reaches the modulus. NumberOfIntegersWithPopcountDepthEqualToKI ran at up to 2.3 times its own
  builder's time. A conditional subtraction replaced the division, and that arm is back inside
  BenchmarkDotNet's error bars.
- CheckIfDigitsAreEqualInStringAfterOperationsI read its one row off a triangle built for it: every
  row up to n − 2, 43 KB where its rolling row allocates 848 bytes, and up to 59% slower even after
  that fix. It has its rolling row back, the case `PascalTriangle`'s own complexity law names.

`CompressedCoordinates` made both of its measured adopters faster, CountNumberOfTeams by 17–20% and
ReversePairs by 5–16%, and cut their allocation by half or more. The deque, the predicate search,
the BFS facade and `PrefixSums` showed no cost on SlidingWindowMaximum, JumpGameVI, KokoEatingBananas,
OpenTheLock and MinimumSizeSubarraySum. The deque's other adopters read within this machine's noise.
LongestContinuousSubarrayWithAbsoluteDiffLessThanOrEqualToLimit, which keeps two deques, measured
anywhere from −1% to +19% across passes. The JIT's own output settled it instead. With everything
inlined, the hot path compiles to 306 instructions against the hand-written version's 298, with no
calls in either and the same twelve divisions, so the spread was the machine. Those divisions were
`CircularBuffer`'s `%` on every index, shared by every deque and queue alike. Its length is now
always a power of two, so an index is masked instead. Across the measured hot paths, the JIT output
went from 68 divisions to none, and the five `MonotonicDeque` adopters measured ran 7–40% faster.

One solution declines the deque, on measurement. MaximumSumOfMNonOverlappingSubarraysII ranks
starts by a two-part key, transition then fewer subarrays, and every key can be read back from its
arrays by position. Stored beside the position, the key made 24-byte entries and a tuple comparison
the JIT does not fold, about 10% slower in two passes. So that solution keeps a deque of bare starts.
Part I, whose key is one `long`, moved onto `MonotonicDeque` at no cost.

`MinMaxWindow` was a class at first, and it cost what any object between a caller and its storage
costs (§20). LC 1438's sweep went from 23 pointer loads to 32, and its composed arm ran 8–18% slower
in two passes, LC 2762's 16–42%. As a readonly struct it is no object of its own. But three adopters
kept it in a field of a nested class, so the JIT reached it by address and reloaded both deques on
every pass of the shrink loop. They now hold it in a local and pass it by value, as the other three
already did. The sweeps compile to fewer instructions than the hand-written pair and at most two more
pointer loads, with no calls: 321 instructions against 334 for LC 1438, 319 against 325 for LC 2762,
and 338 against 342 for LC 3835. The timings that followed showed no consistent cost. One pass read
LC 2762 10–15% slower, and LC 1438 19% slower at one size while its baseline arm moved 44%; the
next pass repeated neither.

Two adopters allocate more for the same time. CountSubmatricesWithAllOnes takes a boundary array per
row where its stack stayed shallow (109 KB to 188 KB at n = 150). ShortestSubarrayWithSumAtLeastK
keeps a (position, key) pair per deque entry where it kept an index, about twice the bytes.

On this machine, with other sessions building, identical code on both sides of one pass read 45%
apart, and NextGreaterElementI's composed arm measured 16 µs in one pass and 28 µs in another. So
no single pass is read alone. Every change that moved code was checked by a later pass. A result
that only one pass showed is reported as noise, not as a finding.

When a timing moves and the code did not change enough to explain it, the JIT's own inlining
decisions usually do. A call the JIT judged an unprofitable inline, or one through an interface it
cannot resolve, stays a call in the hot loop. The benchmark runner reads those decisions:

```bash
dotnet run -c Release --project DSAExperimentation.Benchmarks -- inlining WalkingRobotSimulation SetObstacles 3 MaxDistanceSquaredByObstacleSet
```

It builds the class the way BenchmarkDotNet does, with its first `[Params]` values and its
`[GlobalSetup]`, and calls the arm for the given seconds until it tiers up. It then prints the failed
inlines of the last compile, of the arm itself or of the method named last. It reads them in its own
process from the runtime's event source (the Jit and JitTracing keywords), which an out-of-process
BenchmarkDotNet run cannot report. It needs a Release build, since Debug code is compiled without
the inlining it would report.

### 19.9 Moving composed arms onto the engines

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#199-moving-composed-arms-onto-the-engines).

The owner asked for every composed arm that fits an engine to move onto it (2026-11-02). Three
read-only surveys covered about 250 traversal-heavy folders. About thirty fit cleanly. Most of the
rest need something the engines did not have: an in-order position, an early exit or a stop at a
target, a breadth-first search from several sources, state passed down from the root, weighted
edges, or a binary node's null children (`BinaryTreeChildren` compacts them away).

Each conversion was measured before and after, and an arm the engine made slower stayed
hand-written. The measurements sorted the arms by what they replaced:
- **Lambda and iterator traversals win.** Arms on `DepthFirstSearch.Traverse`'s successor lambda,
  or on LINQ over the nodes a traversal returned, got faster on the engines. They lost an
  allocation per node and a delegate call per edge. OperationsOnTree went from 204 to 6.2 us,
  DetonateTheMaximumBombs ran 33 to 50% faster, and NumberOfIslands 22 to 28%.
- **Direct recursion does not.** `DepthFirstTraversal`'s hooks cost 15 to 40% over a hand-written
  recursion on a tree (SerializeAndDeserializeBST and CheckIfDfsStringsArePalindromes, both
  reverted). `TreeFold` cost four to five times the recursion it stands for on HouseRobberIII, and
  the recursive evaluation allocated a child-results array per node. §19.10's span fold removed the
  array (65 KB a run down to 328 bytes), and the fold still costs three to four times the recursion.
  BalancedBinaryTree and BinaryTreeMaximumPathSum, the conversions it held back, were not retried.
- **Unit-weight Dijkstra was a breadth-first search.** JumpGameII and JumpGameIV ran
  `ShortestPath.Dijkstra` over graphs whose every edge weighs 1. `BreadthFirstDistances` answers
  the same distances 30 to 50% faster.
- **Large grid components pay per edge.** `GridChildren` built a new `GridNode` for every neighbour
  it listed, reached or not, and the visited set hashes each one. That outweighed the lambda's cost
  on big components: CountSubIslands at 120 x 120, NumberOfClosedIslands at 100 x 100 and
  MakingALargeIsland at 60 x 60 measured 22 to 98% slower. MaxAreaOfIsland,
  MaximumNumberOfFishInAGrid and CountIslandsWithTotalValueDivisibleByK moved onto
  `ConnectedComponents.ReduceEach` and went back: a pass on a quiet machine read them 7 to 54%
  slower at one size or both, where the first pass had overlapped a peer's unlocked benchmark job.
  All six were retried on `NodePerCell` (below), in two passes against 222694e2 (2026-11-03). They
  allocate 42 to 72% less, but only CountIslandsWithTotalValueDivisibleByK got faster, by 1 to 10%,
  and it now reads `ReduceEach`. The other five stay on `DepthFirstSearch.Traverse`'s lambda over
  value-tuple cells, since both passes read them slower at their larger board: CountSubIslands 36
  to 41%, MakingALargeIsland and NumberOfClosedIslands about 20 to 25%, MaxAreaOfIsland 15 to 20%
  and MaximumNumberOfFishInAGrid 9 to 10%. MinimumNumberOfDaysToDisconnectIsland, which builds a
  `Grid` for each of its n^2 queries, and JumpGameIII, whose hop graph cost far more to build than
  the few nodes its walk needs, stay hand-written.

Three pieces came out of it. `ConnectedComponents.ReduceEach` reduces each component on its own:
the multi-root walk `Count` rides, returning every component's state. `NodeCountReduceAlgebra`
counts the nodes a walk enters, which is a component's size. `Grid.Where` builds a board from an
`IGridCellFilter`, and `Grid.PassableNodes` lists its open cells as the roots a whole-board scan
needs; NumberOfIslands and SurroundedRegions read them. LastDayWhereYouCanStillCross and
CountIslandsWithTotalValueDivisibleByK read `ReduceEach`. The grid takes the choice between one node
per cell and a new one per neighbour as a type argument, an `IGridNodeSource`. `NodePerCell` hands
out the board's one node for each cell, made the first time it is asked for, and `NodePerStep` a
new node each time. The whole-board flood fills
take `NodePerCell`: NumberOfIslands, LastDayWhereYouCanStillCross, MatrixCellsInDistanceOrder,
FindTheSafestPathInAGrid, MaximumNumberOfPointsFromGridQueries and ConnectedComponentsOrder. They
allocate 16 to 44% less, and none runs slower. The largest boards run up to 60% faster
(ConnectedComponentsOrder's depth-first arm at 400 x 400). SurroundedRegions walks only the regions
touching the border, so it takes `NodePerStep` and allocates no table. A reduce algebra is static, so a value it reads, such as a cell's fish or
grid1's land, travels in the state it threads.

### 19.10 Stopping early, several roots, in-order, and a fold without an array per node

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#1910-stopping-early-several-roots-in-order-and-a-fold-without-an-array-per-node).

The survey in §19.9 named what the engines lacked, and the owner opted into closing three of the
gaps (2026-11-02). The design question was where each one belongs, and each went to the piece that
already knew the answer:

- **Stopping early belongs to the state.** `IReduceAlgebra` gains `IsDone(TState)`, because a
  search that has found its target or a count that has reached k is what knows the walk can end. A
  walk that is told true makes no further `Enter` or `Exit` call. Asking has a price. Every node type
  here is a reference type, so the walks run as shared generic code, and a call to the algebra's
  static members is a runtime lookup the JIT cannot inline. Asking `IsDone` at every node measured 14%
  on OperationsOnTree, whose algebra never stops. So an algebra also says whether it can stop at all,
  through `StopsEarly`, which defaults to false. The order strategy reads it once per walk and picks
  the walk's `IStopCheck` from it: `NoStopCheck` or `AlgebraStopCheck`. That check is a type argument,
  not a flag. A flag passed down the recursion still measured 20% on OperationsOnTree's one-node
  walks, while the `NoStopCheck` instantiation is the walk with no check in it at all. The read itself
  folds to a constant wherever the strategy inlines into a caller with exact types, as
  OperationsOnTree's does. Hooks still observe a whole walk: a `DepthFirstTraversal` or
  `InOrderTraversal` hook has no `IsDone`, and an arm that can stop uses a reduce.
- **Needing Exit belongs to the algebra, and refusing it to the order** (2026-12-24, D11). Breadth-first
  and in-order have no moment at which a subtree is finished, so they never call `Exit`, and an algebra
  whose answer comes from it used to get its seed back from them. C# has no constraint for "leaves this
  member at its default", and an algebra with an `Exit` would satisfy any contract asking for `Enter`
  alone. So an algebra that overrides `Exit` says so through `NeedsExit`, in the shape of `StopsEarly`,
  and those orders refuse it before they walk (`EnterOnlyOrder`). `ReduceAlgebraExitTests` holds every
  algebra in the repository to saying so. The refusal is at run time: a compile-time one would need a
  second contract and a second copy of each `Reduce` overload.
- **Several roots belong to the order.** `Reduce.GraphFromAll` takes several roots, and each order
  strategy says what "at once" means through `EvaluateFrom`. Breadth-first puts every root at depth 0,
  one frontier, so a node's depth is its distance from the nearest root: the multi-source search.
  Depth-first walks the roots in turn over one visited set. `BreadthFirstDistances.FromAll` names the
  multi-source distance map, and `BreadthFirstDistances.To` names the stopping search for one target.
  `GridShortestPath.Distance` and the new `HammingDistances.To` use it. A stopping algebra still pays
  the lookup at every node, so `To` wins only when the target is reached well before the search would
  end. JumpGameII's target is the last index the search reaches. MinimumNumberOfVisitedCellsInAGrid
  and MinimumOperationsToEqualizeBinaryString measured slower at one size in two passes. All three
  keep `From`. `FromAll` has no adopter. RottingOranges and ZeroOneMatrix measured 9 to 10 and 16 to
  18 times slower through it on a `NodePerCell` grid, at 5 to 25 cells a side in two passes, and
  allocated 8 to 13 times as much: their arms index an `int` array, where `FromAll` fills a
  `Dictionary` keyed by `GridNode`. Both keep their hand-written multi-source search.
- **In-order is a third order.** `InOrderReduceOrder<TValue>` walks a `BinaryTreeNode`'s left
  subtree, the node, then the right subtree, and fires `Enter` between them, the way breadth-first
  fires `Enter` alone. It reads `Left` and `Right` directly, since a compacted `IChildren` view cannot
  say which side a child was on. DataStructures' `InOrderTraversal` stays as it is:
  `BinarySearchTree` walks itself with it, and the layering lets DataStructures read no `Reducing`
  type (§17.6a). DesignMovieRentalSystem stops at the fifth key through it, and
  MinimumDepthOfBinaryTree stops at its first leaf in breadth-first order. KthSmallestElementInABST
  measured slower through it at 500 nodes in two passes (614 to 820 ns) and keeps its
  `InOrderTraversal` hooks.
- **A fold's child results live on one stack.** `IFoldAlgebra.Combine` takes `ReadOnlySpan<TResult>`
  rather than `IReadOnlyList<TResult>`. The recursive evaluations keep every open node's child results
  on one `FoldStack`: a node pushes each child's result, hands `Combine` its own span, and pops them.
  The iterative evaluation reuses one buffer. A fold no longer allocates an array per node, and
  `Combine` reads its children with no interface call. The span is valid for the one call, which a
  pure `Combine` never outlives.

Measured with bdn-ab against c7f8f09c (2026-11-02), on the composed arm. In two or three passes
each: OpenTheLock 21–38% faster with half the allocation, WordLadder 14–32%, HouseRobberIII 19–38%
from the span fold, DesignMovieRentalSystem 84–85% at 500 movies, and MinimumDepthOfBinaryTree 8–16%
at 100,000 nodes. At 50 movies and 1,000 nodes the passes were mixed within error. In one pass:
SlidingPuzzle 95–99% and JumpGameIV 91% at 200, both past the 45% this machine's noise has reached
(§19.8); SmallestIntegerDivisibleByK, MinimumGeneticMutation and DiameterOfBinaryTree 6–39%, which
says only that they are no slower, though DiameterOfBinaryTree's allocation fell from 64 KB to 88
bytes at 2,000 nodes. A walk that never stops costs what it did: NumberOfIslands and
MatrixCellsInDistanceOrder read level in every pass, and OperationsOnTree read between 4% slower
within error and 34% faster in two passes.
