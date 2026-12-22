# Architecture evidence and run records

This file holds the measurements, run logs, generated-code inspections and standing tables that
support [ARCHITECTURE.md](ARCHITECTURE.md). The numbered headings carry the same stable section
IDs as the rules they evidence, so a citation such as `§21.23` still names the rule section in
ARCHITECTURE.md. Nothing here is a rule; where this file and ARCHITECTURE.md disagree,
ARCHITECTURE.md is right.

Navigation: [DOCUMENTS.md](DOCUMENTS.md) · [ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md).

## 21.12 What the frontier measurements say (2026-12-08)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2112-what-the-frontier-measurements-say-2026-12-08).

Program S has measured the frontier in many families (§17.10's decision log carries each entry's
figures, one pass each on this machine, so a single ratio is evidence, not proof). Read across
families, five patterns recur; each names the entries it rests on.

- **Injection costs little, and less as the work around it grows.** A component reached through a
  type argument rather than called directly costs nothing to a fifth when the component is a struct or
  its work dominates: the keyed partition over the composition's own map and partition runs level with
  the hand composition, the general tree heap over the binary shape costs 2% on a dense graph and 19%
  on a sparse one, Fenwick rows through the general rectangle arm 5-14%. It costs most where the
  injected call is small and frequent and the component a reference type whose generic code is shared:
  the general rectangle rows over prefix sums run 1.20-1.30 times the fixed composition.
- **What fills a slot matters more than whether the slot is injected.** A general composition over
  good components often beats a dedicated structure built for the job: coverage counts in a Fenwick
  tree answer a calendar six times faster than the merged interval set, grid counts in the rectangle
  family's Fenwick tree count points twenty-five times faster than the k-d tree, two stacks under the
  maximum monoid outrun the monotonic deque by up to two times, and the keyed partition over the BCL
  dictionary and the composed forest beats the hand-written `KeyedDisjointSet` by a fifth to a third.
  Swapping the component inside a general arm - the chained hash map for the dictionary, the general
  Fenwick tree for the dedicated sum tree - moves the cost more than removing the generality.
- **Dedicating pays modestly, when it pays.** Writing a structure by hand for its one algebra gains a
  tenth to a fifth at best (the sum Fenwick tree 0.81-0.91 of the general tree), sometimes nothing (the
  sum range Fenwick tree 0.96 at 16,000 and 1.24 at 1,000, against the general tree over its product
  group), and once lost (the hard-coded `DisjointSet`, whose extra accessor layer made it slower than
  the forest composed under its own policies). The dedicated arm's value is as often its memory or its
  simplicity as its speed.
- **The problem-minimal arm wins small or benign inputs outright.** Comparing characters answers a
  random text's common prefixes a hundred times faster than any index; comparing every pattern at every
  position beats the automaton at ten patterns; scanning a nine-cell block beats every composed
  rectangle structure; an association list ties hashing at sixteen keys and a scanned window ties the
  deque at width eight. Which arm wins is the workload's to decide, which is why every experiment
  carries a size or shape parameter.
- **Memory and allocation diverge more than time.** The sorted prefix map allocates a twenty-seventh of the
  dense-slot trie's memory at twice its time; the sparse table buys 30-45% over the segment tree with half
  again the memory; coverage counts spend eleven times the merged set's memory to be six times faster;
  and composing single-pattern searches allocated 3 GB a run, the rolling-hash search hashing the text
  again for every pattern. A composition that reuses a component written for one use can multiply its
  cost by the number of uses.

How these move with the hardware and the runtime - the eighth rung - is not yet measured.

## 21.13 What the later measurements add (runs 9 to 18, 2026-12-09)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2113-what-the-later-measurements-add-runs-9-to-18-2026-12-09).

Ten more runs measured the families §17.10's decision log added after §21.12 - disjoint sets in one array, meld,
least-recently and least-frequently used eviction, lowest common ancestors, expiring sets, deadline schedules, and
bounded deques and queues, and the Pareto frontier. They bear out §21.12's five patterns and add six more, each again resting on one pass.

- **A hard-wired component can be the slow part.** Fixing a component by hand fixes whatever it was: the hard-wired
  lowest-common-ancestor tour, built on the recursive segment tree, reads 6 to 9 times slower than the same technique
  over the sparse table and twice as slow as over the bottom-up segment tree; `DisjointSet`'s accessor layer made it
  slower than the forest composed under its own policies; and the deadline schedule's fixed binary heap is matched by
  the skew heap through the general arm. Running the general tour over the hard-wired tour's own segment tree reads
  0.97 to 1.01 of it: the injection costs nothing, and the deficit is all the component. Hard-wiring pays only when
  it fixes the best component.
- **An incidental choice can outweigh the design.** Three arms measured their accidents before their structure: the
  randomized meldable heap ran two to five times slower than its peers until its seeded `System.Random` became a
  three-shift coin, after which it sat among them; the scanned expiring set allocated 1.7 MB from a closure its count
  built each call, and allocated what the queue of lives does once the count compacted in place; and the one-array
  disjoint-set forest paid a store per find its compression did not need; and the scanned Pareto frontier's
  per-offer closure made the staircase look twice as fast on small skylines, where without it the two tie. Each was found by reading the measurement
  against the design, settled by the machine code where the code was the question, fixed, and measured again - and one
  gap, the one-array forest's remaining 12 to 34 percent with equivalent machine code, is recorded as open.
- **Dedication pays when the knowledge changes the complexity, not only the storage.** The ring of deadline buckets,
  which knows the horizon, reads 0.38 to 0.63 of the binary heap; the queue of lives, which knows the lifetime is
  fixed, runs two to four times faster than lives in an ordered set; the bucketed caches beat ranks in an ordered set
  six- to twelve-fold; the Pareto staircase, which knows the order is two objectives, runs twenty times faster than
  the scanned list once the skyline is large. Where the knowledge only fixes the storage - a bounded deque's array against any deque with a
  cap - it pays 12 to 30 percent.
- **Splitting a fused structure costs the boundary, about a third.** The dedicated caches keep one map and their order
  together; the same components split into a cache and a policy read 1.30 to 1.35 for LRU and 1.06 to 1.32 for LFU,
  every use looking its key up twice.
- **The problem-minimal arm's win reverses with size.** The scanned LFU arrays run four times faster than the bucketed
  cache at capacity 16 and thirteen times slower at 1,024; the climb answers ancestors at 0.06 of the tour on a shallow
  tree and 27 times slower on a chain; the scanned expiring set reads 0.80 at a short lifetime and 9.12 at a long one,
  the scanned deadline list 0.88 and 7.68. The crossover is the experiment's finding, not a flaw of either arm.
- **Nodes cost memory wherever they appear, and dedication is not automatically lean.** Heaps of nodes behind the
  deadline schedule allocate 5.5 times the array heap's memory, ordered-set policies six to seven times the caches',
  linked and block deques ten times the array's, and the graph's arrays per vertex five times the compressed runs' -
  yet the dedicated LFU cache allocates the most of its family at a small capacity, a new bucket list for every count
  a hot key reaches, where the scanned arrays allocate nothing.

What remains open is the eighth rung - how these move with the hardware and the runtime - and the one-array forest's
gap.

## 21.14 Measurement standing

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2114-exact-contracts-valid-compositions-and-the-standing-of-the-measurements-the-review-of-2026-12-09).

The figures in §17.10's runs 1 to 29 and in §21.12 and §21.13 are **exploratory measurements**: one BenchmarkDotNet
pass each, some taken while tests ran, none under §21.5's two passes and A/A. They carry different weight:

| Result | Standing |
| --- | --- |
| A ratio the code explains - the summing ring re-adding its window on every request, a scan that is quadratic where the alternative is linear, a closure allocated on every call | Holds on the mechanism; the figure illustrates it |
| A large ratio between different algorithms - the bucketed caches against ranks in an ordered set, the Pareto staircase against the scanned frontier | Strong; worth one confirming pass |
| A modest gain - the int-specialized heap's 19 to 36 percent, the free-list arena's halving, dedication's tenth to a fifth | A hypothesis until reproduced under §21.5 |
| A ratio within a few percent of 1 - "the injection costs nothing", the general allocator over the same heap at 0.92 to 1.04 | Not established: equivalence needs the A/A's variability, which no run measured |

Allocated bytes are BenchmarkDotNet's allocation per operation, not retained memory or peak working set, so the memory
statements in §21.12 and §21.13 are allocation statements, and so is every memory figure a family entry of the
decision log (§17.10) reads from a benchmark - "half the memory", "3.7 times the memory", "512 KB against 25.7 MB":
what one timed call allocates, the garbage it leaves included, in the stages that row times. What a structure holds
once built is its own reading, the `retained` verb's (§21.19), and it can rank arms differently; how high one call
reaches is a third, the `peak` verb's (§21.21). Reproduction is
selective - the results that bear on the architecture first, not all 67 strategy-swap classes. A ratio between arms needs no before and after, so it is
reproduced at one commit, two passes and an A/A (run 30 onward); a claim about a change still belongs to the phase-end
measurement pass (owner ruling 20862446). §21.16 to §21.18 and §21.20 to §21.22 record what the first seven such
passes established.

## 21.16 What reproduction says (run 30, 2026-12-10)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2116-what-reproduction-says-run-30-2026-12-10).

Run 30 is the first pass under §21.5 since the frontier work began: nine classes, chosen because a record's conclusion
rests on them, each read twice at bdb6fa663 by `bdn-ab run -aa` - the smallest-free allocator, the generational
arenas, both caches, the lowest common ancestors, both rate-limiting classes and the two graph classes. The machine
was a desktop under its ordinary load (a browser, the editor and its language server, about a sixth of the CPU) with no
build or test run beside it. The two passes run identical code, so how far the baseline itself moves between them is
the variability a conclusion has to clear. It moved by up to 5 percent in the LRU cache, the rate limiter and the
sliding window, and by -17 to +24 percent in the noisiest rows (the arena at 16,384, the smallest-free allocator's
sparse workloads, the LFU cache at 1,024). A ratio is kept only where both readings clear its class's spread.

| Exploratory claim | Run 30's two readings | Standing |
| --- | --- | --- |
| The smallest-free allocator over the int-specialized heap beats the dedicated allocator (0.64 to 0.81, run 26) | 0.58 to 0.89, below 1 in all eight | **Established**: specializing the component outweighs dedicating the composition |
| The general allocator over the dedicated allocator's own heap is level (0.92 to 1.04) | 0.92 to 1.12; one workload's two readings differ by 20 percent | **Not established**: consistent with level, but this machine cannot resolve a difference below about 10 percent |
| The pairing heap and the ordered AVL tree are slower in that slot | Pairing 1.04 to 2.43, slower in seven of eight; AVL 1.34 to 2.16 in all eight | Established in direction; the size is not |
| The free-list rule halves the arena's cost (run 28) | Fused 0.32 to 0.47, composed over `FreeListAllocator` 0.37 to 0.55 | **Established** |
| Composing the free list costs the arena something | The composed arm reads about 0.05 above the fused one, inside the spread | **Unresolved** |
| The arena over the int heap is a little faster; the retiring rule costs nothing; dense slots cost more | 0.84 to 0.89; 0.88 to 1.05; 1.20 to 1.52 | Established; consistent with level; established |
| The LRU cache composed from a store and an eviction policy pays for the lookup the boundary repeats | 1.27 to 1.35 at capacities 16 and 1,024, the spread within 5 percent | **Established**: the composition boundary's redundant work is about 30 percent |
| The LFU cache composed the same way | 0.99 to 1.08 at 16; 1.14 to 1.36 at 1,024, where the baseline moved 19 percent | Level at 16; **unresolved** at 1,024 |
| Ordered-set caches lose by a large factor; scanned arrays win only at 16 | Stamps and ranks 1.86 to 14.4; scans 0.27 to 1.14 at 16, 11 to 17 at 1,024 | Established |
| The Euler tour generic over its range-minimum component costs nothing over the hard-wired tour (run 21) | 0.93 to 1.03 over the same component | **Not established below 5 percent**: consistent with level |
| The component in that slot decides | Sparse table 0.12 to 0.18; bottom-up tree 0.20 to 0.55 | **Established** |
| Climbing to the ancestor is quadratic on chains | 4.95 and 5.2 at 1,000; 25.4 and 25.5 at 10,000 | Established, and the mechanism explains it |
| GCRA and the token bucket (first measurement) | GCRA 0.09 to 0.19 of the bucket in all eight, the spread within 4 percent | **Established**: one policy, two representations, 5 to 11 times apart |
| The summing ring's cost is its repeated summation (run 27) | The running total 0.34 and 0.35 at the short window, 0.0016 and 0.0017 at the long one (about 154 us against 97 ms) | **Established**, and the mechanism explains it |
| The admission logs beat the running total at the long window | 90 to 104 us against 154 us in both passes | Established |
| The compressed graph's lead, built and walked, is its build (runs 23 and 24) | Built and walked 0.51 to 0.60; walked alone 0.95 to 1.07 | **Established**: the representation leads on construction and is level on use |
| The node graph, the sorted edge list and the bit matrix trail the arrays | Built and walked 1.17 to 1.20, 7.3 to 8.9, and 1.85 to 7.3; walked alone 1.42 to 1.53, 6.65 to 11.7, and 10.5 to 18.5 | Established |

What the reproduction changes:

- **The review's §4A finding is established twice.** Specializing the component beats dedicating the composition in
  the smallest-free allocator, and the component in the slot decides the lowest common ancestor. That the general
  composition itself costs nothing is not established in either family: both read level, but level here means within
  the 5 to 10 percent this machine resolves. A claim of equivalence needs a quieter machine or more passes, and stays a
  hypothesis until it has them.
- **Redundant work at a composition boundary is established once.** The LRU cache pays about 30 percent for it, well
  outside its spread. The LFU cache at 1,024 and the arena's composed free list sit inside theirs, so those two
  boundaries stay unpriced.
- **A representation of one policy can matter as much as a change of algorithm.** GCRA and the token bucket admit the
  same requests 5 to 11 times apart; what differs in their code is the bucket's 64-bit division and remainder on every
  request against GCRA's comparison and addition.
- **Lifecycle stages separate as §21.15 says.** The compressed graph's lead is construction, reproduced on both sides.
- **Allocation is deterministic.** Every class allocated the same bytes in both passes - the sorted edge list's build
  differs by 430 bytes in 2.7 MB - so the allocation figures are exact, and remain allocation, not retained memory
  (§21.14).

Both passes' logs are kept at `F:/build/opus/bdn-rtl/repro/pass1/`, with `bdn-ab report`'s reading of them beside
(`report1.txt`); every figure above comes from that report. Run 34 read the general allocator, the arenas and the LFU
cache twice more at code these classes run unchanged, and settles three of the rows left open here (§21.20).

## 21.17 What the rungs and the use-only twins say (run 31, 2026-12-10)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2117-what-the-rungs-and-the-use-only-twins-say-run-31-2026-12-10).

Run 31 is the second pass under §21.5: twelve classes at 0da2b35e1, each read twice by `bdn-ab run -aa` on the same
machine and load as run 30 - the three families given an intermediate rung (§17.10, "three intermediate rungs") and
the five use-only twins (§21.15), each twin beside its build-and-use class so the two readings come from one machine
state. The baseline moved within 2 percent in the deadline queues and the rectangle and spatial build-and-use
classes, within 6 percent in both string families and the rectangle twin, by 4 to 13 percent in the two predecessor
classes, and by -13 to +8 percent in the meld rows. A ratio is kept only where both readings clear its class's spread.

| Exploratory claim | Run 31's two readings | Standing |
| --- | --- | --- |
| Melding by moving elements costs 3.46 at 16 runs and 21.78 at 512 (run 12, over the array heap) | Over the baseline's own pairing heap 4.8 to 5.4 and 18 to 20 melded; over the array heap 3.1 to 3.5 and 20.6 to 22.5 | **Established, and attributed**: the meld strategy is the cost; the heap under it is not |
| The general deadline queue over the baseline's own heap (never measured) | 1.01 in both passes at horizon 16; 1.03 to 1.05 at 1,024 | **Established at 1,024**: the composition boundary costs 3 to 5 percent; at 16, level within 1 percent |
| The skew heap leads in the deadline slot at the short horizon (0.96, run 17) | 0.89 to 0.93 at 16; 1.13 to 1.16 at 1,024 | Established as the heap's own lead, net of the boundary; it trails at the long horizon |
| The pairing heap in that slot (1.03) | 1.02 to 1.06 at 16; 1.22 to 1.25 at 1,024 | Level at 16 once the boundary is priced; slower at 1,024 |
| The sparse table buys 30 to 45 percent over the suffix array's segment tree | Built and used: the bottom-up tree in the same slot 0.74 to 0.82, the sparse table 0.58 to 0.81. Used alone: 0.34 to 0.54 and 0.03 to 0.07 | **Established, separated**: leaving the recursion saves about a fifth built and used and half to two thirds used; the O(1) query is 15 to 33 times faster used, and its O(n log n) build is most of what the built-and-used row read |
| On periodic text the hash, not the exact suffix array, is fastest (0.51 and 0.54) | Built and used 0.52 to 0.72; used alone 1.49 to 2.11 | **True of build and use only**: the hash's lead is its cheap build; on queries it is slower than every suffix-array arm |
| At ten patterns, comparing every one beats building the automaton (2026-12-08) | Built and used 0.57 and 0.58; used alone 0.64 in both passes, the automaton's build a negligible share of its time | **Corrected**: the naive comparison beats the automaton's matching, not its build |
| Composing single-pattern searches costs the most | Built and used and used alone alike: the prefix function 1.6 to 2.2 at ten patterns and 42 to 46 at a thousand, the rolling hash 13 to 14 and 332 to 412 | Established; the cost is the searches, not their preparation |
| The cost of a reverse relation is the cost of building one (predecessors) | Built and used: the compressed runs 0.59 to 0.76, the symmetric reading 0.12 to 0.36, the scan 14 to 41. Used alone: the compressed runs 0.82 to 1.08, the symmetric reading 0.98 to 1.31, the scan 41 to 364; the reversed lists walked alone take a third of their built-and-walked time at 1,000 vertices and an eighth at 4,000 | **Established**: walking any built relation is level within this class's spread (the baseline moved 10 to 13 percent), so the built-and-used differences are construction |
| The two-dimensional Fenwick tree loses the static reading by eighteen times, paying O(n log^2 n) to build where the prefix sums pay O(n) | Built and used 18.6 to 19.3 at side 256; used alone 18.3 to 19.7 | **Corrected**: the loss is the query - four O(log^2 n) prefix reads against four array reads; each build is about a third of its arm's time, so the ratio does not move between stages |
| The general rows over prefix sums cost 1.20 to 1.30 times the fixed composition in every workload | Built and used 1.24 to 1.27 at radius 1 and 1.40 to 1.68 at radius 16; used alone 1.15 to 1.55 | **Established at radius 1**; larger where blocks are wide. The cost is the query's, as recorded |
| Over Fenwick rows the injection costs 1.05 to 1.14, and the dedicated sum tree in the slot recovers it | 1.05 to 1.16 built and used, 1.01 to 1.16 used alone; over the sum tree 0.92 to 1.06 and 0.97 to 1.18 of the fixed rows | Established; the recovery is to level, not beyond |
| The problem-minimal scan beats every composed arm at radius 1 | Built and used, 1.32 to 1.36 against the fixed row sums' 1.38 to 1.44 at side 256 but 1.33 to 1.34 against 1.21 to 1.23 at 64; used alone 1.87 to 1.96 against 1.33 to 1.40 | **Not established**: it leads only built and used at side 256, by having nothing to build |
| Counts in the two-dimensional Fenwick tree beat the k-d tree by twenty-five times at 16,000 points | 0.041 in both passes; the row compositions 0.070 to 0.075, the grid buckets 0.58 to 0.59, the list 7.2 to 7.5 | **Established**: every ratio in the record reads again within 3 percent |
| At 1,000 points the same counts lose to the row compositions because the whole grid's build is fixed | Built and used 1.66 to 1.67 against the rows' 0.47 to 0.58; counting alone over every point 0.043 to 0.044 against 0.30 to 0.31 | **Established**: used alone the two-dimensional tree answers fastest at both sizes, so its loss at 1,000 is the build |

What run 31 changes:

- **Three intermediate rungs separate causes that one ratio had mixed.** The meld strategy, not the heap, is the cost
  of moving elements; the deadline queue's composition boundary is 3 to 5 percent at the long horizon and level at the
  short one; leaving the recursion is about a fifth of the sparse table's lead. Each changes one dimension against the
  baseline's own component - the review's controlled substitution - and each is now a reading, not an inference.
- **Lifecycle stages can reverse a ranking, not only shift it.** The rolling hash leads the suffix array built and used
  and trails every suffix-array arm used alone; the sparse table answers 15 to 33 times faster used, though built and
  used it barely passes the bottom-up tree on periodic text. Which strategy to choose depends on how many queries pay
  for the build, and a build-and-use row alone cannot say.
- **Three records gave the wrong reason for a right ratio.** The naive multi-pattern comparison beats the automaton's
  matching, not its build; the two-dimensional Fenwick tree loses the static rectangle reading on its queries, not
  its build; the scan's lead at radius 1 is having nothing to build. Each record now carries its correction. The
  reverse relation's "its cost is the cost of building one" and the spatial counts' "its build over the whole grid is
  fixed" are the two build attributions the twins confirmed.
- **The injection's cost is a query cost, and its size is the workload's.** Over prefix-sum rows it is 1.24 to 1.27 at
  radius 1 and up to 1.68 at radius 16, over Fenwick rows 1.05 to 1.16 throughout, and the dedicated component in the
  slot brings the general rows level. The record's single range was one workload's.

Both passes' logs are kept at `F:/build/opus/bdn-rtl/repro/pass2/`, with `bdn-ab report`'s reading of them beside
(`report2.txt`); every figure above comes from that report.

## 21.18 What the border twins say (run 32, 2026-12-10)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2118-what-the-border-twins-say-run-32-2026-12-10).

Run 32 is the third pass under §21.5: the two border classes' use-only twins (§17.10, "use-only twins for the two
border classes") at 0da3b2b53, each beside its build-and-use class, each class read twice by `bdn-ab run -aa`. The
baseline moved within 4 percent in both ancestry classes and within 6 percent in the interval build-and-use class; in
the interval twin it moved 1 percent at 10,000 bookings and 36 percent at 1,000, where every row was flagged noisy, so
the twin is read at 10,000 only. In the ancestry build-and-use class the chain of 1,000 nodes was disturbed in the
second pass - its fast rows rose 36 to 48 percent while the baseline rose 3 - so that workload's built-and-used
figures are the first pass's. Run 14's four figures per arm are, in order, a random tree of 1,000 and of 10,000 nodes
and a chain of 1,000 and of 10,000.

| Exploratory claim | Run 32's two readings | Standing |
| --- | --- | --- |
| The hard-wired tour is the slowest of the tour's configurations (run 14) | Built and used, the tour over every other range minimum beats it and the same recursive tree injected is level; used alone, the same. Its preparation is 3 to 10 percent of its built-and-used time | **Established, and attributed**: the recursive segment tree's queries are the deficit, not its build |
| Injecting the component costs nothing measurable (run 21: 0.97 to 1.01) | Built and used 0.97 to 1.01; used alone 0.99 to 1.05 | Level within this class's spread; "nothing" is not resolved below about 5 percent |
| The sparse table reads 0.11 to 0.19 | Built and used 0.12 to 0.19; used alone 0.05 to 0.08 | **Established, separated**: on queries it is 13 to 20 times faster than the hard-wired tour, and its O(n log n) build is half to three quarters of its own built-and-used time |
| The bottom-up segment tree reads 0.42 to 0.55 | Built and used 0.46 to 0.53 on three workloads and 0.17 on the chain of 1,000; used alone 0.40 to 0.56 and 0.18 | Established on three workloads; **corrected** on the chain of 1,000, which reads 0.17 to 0.24 where run 14 read 0.47 |
| The jump pointers read 0.16 to 0.36 | Built and used 0.16 to 0.36; used alone 0.11 to 0.32 | Established; the table's build is at most a third of their time |
| The climb is fastest on the shallow tree (0.06 and 0.14) and loses by 5 and 27 times on the chain | Built and used 0.067 to 0.072 and 0.14 to 0.15, 4.7 to 4.8 and 25.7 to 25.9; used alone 0.062 to 0.064 and 0.16 to 0.17, 5.5 and 27.5 to 28.1 | **Established**: both its lead and its loss are its queries; it has almost nothing to build |
| The interval search tree reads 0.31 at 10,000 bookings (0.75 at 1,000) | Built and used 0.31 (0.75 to 0.83); asked alone 1.07 to 1.17 | **True of build and use only**: on questions it is slower than the merged array; its lead is the merged array's insertions |
| Coverage counts in a Fenwick tree beat both interval structures (0.17), the merged array paying O(n) shifts per insertion | Built and used 0.16 to 0.18 (0.23 to 0.66); asked alone 0.26 to 0.29 | **Established, and widened**: the counts also answer questions in about a quarter of the merged array's time, so the lead is not only its insertions. Of the merged array's 3.9 ms built and used, questions against the finished calendar take 857 µs; most of the rest is insertion |
| The lazy segment tree's coverage reads 0.85 (4.45 at 1,000) | Built and used 0.73 to 0.75 (4.1 to 4.4); asked alone 1.49 to 1.61 | Its lead at 10,000 is the merged array's insertions; on questions it trails |
| The scanned list reads 14.1 (4.6) | Built and used 14.9 to 15.8 (4.4 to 4.8); asked alone 98 to 102 | Established. Asked alone it allocates 97 bytes a question - `IntervalList.HasOverlap` hands `List.Exists` a capturing lambda, a closure and a delegate each call |

What run 32 changes:

- **The interval family's ranking reverses between stages, as the common prefixes' did.** Built and used, the
  interval search tree beats the merged sorted array threefold; asked alone it trails it. The calendar's cost is
  the merged array's O(n) insertion, and a structure's place in this family depends on how many questions each
  insertion pays for.
- **The general arm's lead survives the stage split.** Coverage counts in a Fenwick tree beat the merged array on
  questions alone too, two prefix sums against a binary search over merged intervals - the review's finding A again:
  a general composition over a better component.
- **The ancestry family's deficits are query costs.** The hard-wired tour loses on the recursive segment tree's
  queries, not its build; the climb's lead and loss are both its climbing; only the sparse table's figures move much
  between stages, its O(n log n) build being most of what it costs to build and use.
- **One recorded figure was wrong.** The bottom-up segment tree at a chain of 1,000 nodes reads 0.17 to 0.24, not
  0.47; the family entry carries the correction.

Both passes' logs are kept at `F:/build/opus/bdn-rtl/repro/pass3/`, with `bdn-ab report`'s reading of them beside
(`report3.txt`); every figure above comes from that report. Run 34 read the interval twin's 1,000 bookings twice more
(§21.20).

## 21.19 What the structures hold (retained size, 2026-12-10)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2119-what-the-structures-hold-retained-size-2026-12-10).

The `retained` verb (§17.10, "retained size as its own reading") read every field of the seven use-only twins and
`GraphWalkBenchmarks` at e3bce4f36's benchmark code: each structure as its twin's setup builds it, the bytes it holds
beyond the workload every arm shares. Two runs in separate processes agreed byte for byte on all 162 fields, so these
are exact figures, not samples. Each row is the largest size the class runs, with the smallest in parentheses where
the ranking differs; the allocation column is what a family entry recorded from BenchmarkDotNet.

| Family | Retained, each structure beyond the shared workload | What allocation had said | Standing |
| --- | --- | --- | --- |
| Graph representations, 10,000 vertices (1,000) | Compressed runs 360 KB (36 KB), arrays per vertex 660 KB (66 KB), sorted edge list 640 KB (64 KB), nodes 1.83 MB (182 KB), bit matrix 12.6 MB (128 KB) | The compressed runs a fifth of the arrays' memory (51 KB against 238 KB at 1,000) | **Corrected**: they hold 0.55 of the arrays' memory at both sizes; the fifth was the arrays' build garbage, a list per vertex copied to an array. And the bit matrix, which allocates less than the arrays at 1,000 (137 KB), holds twice what they hold |
| Common prefixes, 10,000 characters | Suffix array's segment tree 160 KB, its bottom-up tree 80 KB, its sparse table 535 KB; rolling hash 320 KB; direct comparison 24 bytes | The sparse table half again the segment tree's memory | **Corrected**: it holds 3.3 times the segment tree's. The shared suffix array's construction, allocated in every row, had diluted the ratio |
| Interval overlap, 10,000 bookings | Merged array 66 KB, scanned list 66 KB, interval search tree 284 KB, coverage counts in any Fenwick configuration 1.6 MB, in the lazy segment tree 6.4 MB | Coverage counts eleven times the merged set's memory, the lazy tree 51 times | **Widened**: they hold 24 and 97 times the merged array, their counts spanning the universe where the others hold the bookings |
| Lowest common ancestors, 10,000 nodes, either shape | Climb 80 KB, bottom-up segment tree 80 KB, hard-wired tour and the injected recursive tree 160 KB each, sparse table 575 KB, jump pointers 601 KB | 157, 196, 274, 640 and 667 KB a call | Same order, at half the size or less: each call's figure included the reading's depths and answers. The injected tree holds exactly what the hard-wired one does |
| Reverse relations, 4,000 vertices | Reversed lists 344 KB, compressed runs 80 KB; the symmetric reading and the scan nothing of their own | The compressed runs half the memory | **Corrected**: the compressed runs hold a quarter of the lists'. The symmetric reading and the scan are views over the forward successors, holding nothing beyond them |
| Multi-pattern search, 1,000 patterns (10) | Automaton 1.03 MB (19 KB), length buckets 127 KB (2.4 KB), each per-pattern matcher and the naive one 8 KB (128 bytes) | - | The automaton holds eight times the buckets and 128 times the matchers that keep only the patterns |
| Spatial counts, 16,000 points (1,000) | Grid counts 264 to 303 KB at either size, k-d tree 590 KB (37 KB), grid buckets 210 KB (37 KB), listed points 131 KB (8 KB) | - | At 1,000 points the counts' fixed grid holds seven times the k-d tree; at 16,000, half of it |
| Rectangle queries, side 256 | Every structure 264 to 303 KB: the fixed prefix matrix and the matrix Fenwick tree 264 KB, the general rows 279 to 303 KB, the scan 270 KB | - | Generality costs 5 to 15 percent in what the rows hold, beside the time §21.17 records |

What the readings change:

- **Allocation misstated memory by a factor of two or more in four of the five families where both exist, and once
  misranked it.** The compressed graph, the sparse table, the compressed reverse relation and the coverage counts each
  hold between two and three times a different share than their allocation said, and at 1,000 vertices the bit matrix
  allocates less than the arrays but holds twice as much. Allocation counts the build's garbage and whatever the timed
  call shares with every arm, so it cannot stand in for what a structure keeps; a strategy chosen for its memory needs
  this reading.
- **A view holds nothing, and the reading shows it.** The symmetric reverse relation and the scan hold no bytes of
  their own beyond the forward successors - the review's finding A from the memory side: a general arm that reads a
  stronger guarantee off the input it was given needs no storage of its own.
- **Injection costs no memory either.** The tour over the injected recursive tree holds exactly what the hard-wired
  tour holds, as its time read level (§21.18).

The readings are kept at `F:/build/opus/bdn-rtl/repro/retained1.tsv`, with the second process's `retained2.tsv` and
the final code's `retained3.tsv` beside it; every figure above comes from them.

## 21.20 Where a bound lives, and the open rows read again (runs 33 and 34, 2026-12-10)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2120-where-a-bound-lives-and-the-open-rows-read-again-runs-33-and-34-2026-12-10).

Run 33 read `WindowAggregateImplementationBenchmarks` twice at ec382e53a, the commit that gave it the three arms of
`BoundedMonotonicWindow` (§17.10, "the sliding window's compare-and-evict over bounded storage"), by `bdn-ab run -aa`
with no build or test beside it. Every row times preparation, execution and output over 100,000 seeded values. The
baseline, the monotonic deque over its unbounded circular buffer, moved -7 percent between the passes at width 8,
lifting every ratio there by 7 to 12 percent, and +5 percent at width 1,024.

| Claim | Run 33's readings, width 8 then 1,024 | Standing |
| --- | --- | --- |
| The deque's storage is not what loses to the two stacks | Two stacks 0.79 and 0.86, 0.45 and 0.44; no storage under compare-and-evict reads below 0.94 | **Established**: the lead is the technique's |
| Compare-and-evict over a bound derived into the same buffer costs nothing | 0.94 and 1.01, 1.03 and 0.98 | **Not established below the spread**: consistent with level |
| The same buffer behind a wrapping cap costs more | 1.25 and 1.36, 1.41 and 1.28 | **Established**: a quarter to two-fifths |
| The linked list costs more again, and allocates per push | 1.66 and 1.84, 1.56 and 1.52; 4.4 MB against 0.4 MB in both passes | Established |
| The one pass of 2026-12-08: two stacks 0.86 and 0.45, the heap with lazy deletion 7.1 and 1.64, the scan 1.09 and 38.1 | Heap 6.7 and 7.2, 1.58 and 1.58; scan 1.00 and 1.12, 38.6 and 37.6; the two stacks as above | Reproduced |

What it adds:

- **The frontier audit's open question is closed.** The two stacks beat a deque that fixes both its technique and its
  storage, and with the storage varied - unbounded, bounded by derivation, wrapped, linked - none comes near them.
- **Where a bound lives decides what it costs.** `BoundedDeque` derives from the circular buffer with a bounded
  capacity witness, and `CappedDeque<Deque>` wraps exactly the deque's buffer: one storage, two placements of the same
  bound. Derived, the window over it reads level with the hard-wired deque, so the generic window and the bounded
  contract cost nothing measurable. Wrapped, the same buffer pays 25 to 41 percent: before each push the cap asks the
  wrapped deque for its count through the interface, and every call crosses one more object. It is the review's §4C
  from the other side - not work repeated at a boundary, but a boundary that knowing the bound earlier removes - and
  §20's choice measured again: the deques derive from the buffer so that a deque reaches its array through one object,
  not two.

Run 34 read again, at the same commit and the same way, the four classes whose rows runs 30 and 32 left open: the
smallest-free allocator, the generational arenas, the LFU cache and the interval twin. No file these classes run has
changed since run 30's bdb6fa663 - every commit since only adds files - so each row now has four readings of one code,
taken in two sessions some eighteen hours apart. The baseline moved within 5 percent in the allocator and the
arenas, but 56 percent in the LFU cache at 1,024 and 46 percent in the interval twin at 1,000.

| Open row | Four readings, runs 30 or 32 then run 34 | Standing now |
| --- | --- | --- |
| The general smallest-free allocator over the dedicated allocator's own heap is level (§21.16: not established) | 32 held, one hole: 1.10, 1.05, 1.09, 1.05. 2,048 held, one hole: 1.05, 0.94, 0.96, 0.90. 2,048 half released: 1.02, 1.12, 1.00, 1.17. 32 half released: 0.92, 1.12, 1.43, 1.39 | **Not level everywhere**: 5 to 10 percent dearer at 32 held with one hole in all four; consistent with level at 2,048; at 32 half released it moves from 0.92 to 1.43 between processes |
| The int-specialized heap beats the dedicated allocator | 0.58 to 0.91 in all sixteen | **Established** again |
| Composing the free list costs the arena something (§21.16: unresolved) | Composed over fused, pass by pass: 2 to 15 percent of the fused arm at 64 slots, 16 to 35 percent at 16,384 | **Established in direction**, in all eight pairs; modest, and larger as the arena grows |
| The LFU cache composed from a store and a policy, at 1,024 (§21.16: unresolved) | 1.14, 1.36, 1.32, 1.33 | **Established in direction**: 14 to 36 percent, the LRU cache's boundary again. Level at 16: 1.08, 0.99, 1.07, and one disturbed 1.36 |
| The interval twin at 1,000 bookings (§21.18: not read) | The tree 0.73, 1.19, 1.04, 0.71; coverage in the range Fenwick tree 0.34, 0.41, 0.38, 0.23; the lazy segment tree 2.19, 2.96, 2.44, 2.03; the scanned list 19 to 46 | The ranking holds in all four; the tree against the merged array is **unresolved** at a 24 microsecond workload |

What it adds:

- **"The general composition costs nothing" fails in one workload.** Over the dedicated allocator's own heap the
  general allocator is dearer by 5 to 10 percent at 32 held with one hole, in four readings of four; at 2,048 it reads
  level. The review's §4A finding stands beside it: the component in the slot - the int-specialized heap, 0.58 to
  0.91 in sixteen readings - moves the cost far more than generalizing the composition does.
- **Three composition boundaries are now priced.** The LRU cache's repeated lookup (about 30 percent, §21.16), the
  LFU cache's at 1,024 (14 to 36 percent) and the arena's composed free list (2 to 35 percent, growing with the
  arena). The review's §4C holds in all three; the two that sat inside run 30's spread needed the third and fourth
  readings to show it.
- **Two passes of one session are not enough for a small effect.** The allocator at 32 half released read 0.92 and
  1.12 in run 30 and 1.43 and 1.39 in run 34: each pair agrees with itself and not with the other, and one run-34
  pass shows a ratio deviation of 0.24 within itself. The arm behaves differently from one process to the next, so a
  ratio within about 15 percent of 1 needs readings from more than one session before it is recorded as established.
  Run 36 read both open rows in a third session (§21.22).

The logs are kept at `F:/build/opus/bdn-rtl/repro/pass4/` (run 33) and `pass5/` (run 34), with `bdn-ab report`'s
readings beside (`report4.txt`, `report5.txt`); every figure above comes from those reports and from runs 30 and 32's
(`report1.txt`, `report3.txt`).

## 21.21 The window over stacks, and what one call reaches (run 35 and the first peak readings, 2026-12-14)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2121-the-window-over-stacks-and-what-one-call-reaches-run-35-and-the-first-peak-readings-2026-12-14).

Run 35 read `WindowAggregateImplementationBenchmarks` twice at 79961de14, the commit that gave it the deque built from
stacks as a fourth bounded storage (§17.10, "the sliding window's compare-and-evict over bounded storage"). It used
`bdn-ab run -aa` with nothing built or tested beside it, under SDK 10.0.405 and runtime 10.0.16, which the machine
gained on 2026-12-14. Ratios here are read within the run, not against runs 1 to 34. The baseline moved +12 percent
between the passes at width 8, where BenchmarkDotNet flagged it noisy, and +5 percent at 1,024.

| Arm | Width 8, pass 1 then 2 | Width 1,024 | Allocated a call |
| --- | --- | --- | --- |
| Two stacks of running totals | 1.02, 0.88 | 0.47, 0.51 | 401 KB, 446 KB |
| Compare-and-evict over the bounded deque | 1.04, 1.00 | 1.07, 1.08 | 400 KB |
| Over the capped circular buffer | 1.33, 1.28 | 1.39, 1.49 | 400 KB |
| Over the capped linked list | 1.97, 1.79 | 1.68, 1.82 | 4.4 MB |
| Over the capped deque built from three stacks | 3.20, 2.91 | 2.33, 2.37 | 400 KB |

Run 33's rows reproduce, the two stacks at width 8 excepted, which read 0.79 to 0.86 there and 0.88 to 1.02 here
under a noisy baseline. The new configuration is the slowest bounded storage, though it allocates what the circular
buffer allocates. Its cost is the moves: compare-and-evict peeks both ends at every key, the deque refills an empty side
at a peek, and its stacks take three or four pushes per key (`BoundedMonotonicWindowTests`). Stacks therefore give
both the fastest window and the slowest storage. As running totals they move each key once. As a deque's storage they
shuttle the held keys between the stacks as the window peeks one end and then the other.

The `peak` verb (§17.10, "peak working set as its own reading") then read fifteen classes at 1f4bfbf48, the verb added,
from a Release build, twice. Each pass took the median of three fresh processes per case, 274 cases in five minutes.
The classes are the seven families of §21.19 through the classes that build each structure inside the call, the
arenas, both allocators, both caches, the expiring sets, the window and the right-to-left tree construction. Each row is
how far one call raised the process's high-water mark, in MB, with both passes' figures where they differ. A prepared
process stood at 60 to 72 MB. Of the 78 rows that rose 1 MB or more, 69 agree within 15 percent between the passes.

| Family, largest size | Rise of one call | What allocation or retained size had said | Standing |
| --- | --- | --- | --- |
| Graph representations, 10,000 vertices | Bit matrix 12.9, nodes 2.6, arrays per vertex 2.4, sorted edges 1.9, compressed runs 0.5 to 0.54 | Retained: bit matrix 12.6 MB, nodes 1.83 MB, arrays 660 KB, sorted edges 640 KB, compressed 360 KB | The bit matrix's peak is its structure. The arrays per vertex reach 3.6 times what they keep, the build's per-vertex lists, and the compressed runs reach least |
| Interval overlap, 10,000 bookings | Coverage counts in the lazy segment tree 9.6, in the Fenwick configurations 2.1 to 2.8, merged array 1.0, search tree 0.14 | Retained: lazy tree 6.4 MB, the Fenwick counts 1.6 MB, merged 66 KB | Same order as retained; each structure's peak is its counts plus their build |
| Multi-pattern search, 1,000 patterns | Length buckets 6.2, per-pattern prefix and Z functions 2.6 to 2.8, automaton 2.4, naive 1.8 to 2.0; per-pattern rolling hash 3.1, and 17.2 in one pass | Retained: automaton 1.03 MB, buckets 127 KB, each matcher 8 KB | **Reversed**: the buckets hold an eighth of the automaton and reach two and a half times its peak. Ten more readings of the rolling hash, each alone, read 2.7 to 3.2. The 17.2 was one pass's event, from the same prepared mark, and is unexplained |
| LFU caches, capacity 1,024 (16 alike) | Skip-list ranks 6.4 to 6.5, bucket policy 5.5, AVL ranks 4.9 to 5.0, dedicated 2.6, scanned arrays 0.2 | - | The composed caches reach 1.8 to 2.5 times the dedicated one's peak, at capacity 16 as at 1,024: garbage per operation, not capacity |
| LRU caches, capacity 1,024 (16 alike) | Skip-list stamps 5.7, treap stamps 4.3 to 4.4, AVL stamps 4.2, linked policy 3.1 to 3.2, dedicated 1.4, scanned arrays 0.25 to 0.31 | - | The composed caches reach 2.2 to 4.0 times the dedicated one's peak |
| Expiring sets, time to live 1,024 (8 alike) | Deadline-cache lives 5.0, deadline heap 3.8, scanned deadlines 3.7, buckets 2.9, dedicated 2.4, AVL tree 1.8, skip list 1.8, scanned list 0.8 | - | Composition does not always cost peak: over an AVL tree or a skip list the general set peaks below the dedicated one |
| Generational arenas, 16,384 | Dense 1.5, scanned slots 1.2, every other arm 0.93 to 0.99 | - | The general arena over any slot allocator but the scan reaches what the fused free list reaches |
| Spatial counts, 16,000 points | Grid buckets 3.0, k-d tree 1.6, counts 0.45 to 0.93, listed points 0.85 | Retained: k-d tree 590 KB, buckets 210 KB, counts 264 to 303 KB | The buckets hold a third of the k-d tree and reach twice its peak |
| Right-to-left tree construction, 100,000 nodes | Configured positional DAG 12.9 to 15.7, configured positional graph 7.9 to 13.6, slot trees 1.7 to 2.6; dedicated 2.4 to 6.1 and bounded tree 2.8 to 8.7, varying between passes | - | The configured positional DAG reaches 12.9 to 15.7 MB in every reading: five to nine times the slot trees and 2.5 to 5 times the dedicated tree. That is composition's cost while building, the widest of the session |
| Sliding windows, width 1,024 (8 alike) | Heap with lazy deletion 2.7, every other arm 0.76 to 1.08 | Allocation: the capped linked list 4.4 MB a call, ten times the others | **Corrected**: the linked list's nodes are garbage the collector reclaims within the call, and its peak is the circular buffer's. No bounded storage changes the peak |
| Lowest common ancestors, 10,000 nodes | 0.09 to 0.37 | Retained: sparse table 575 KB, jump pointers 601 KB | **Masked**: preparation's own peak was higher, so these rises are lower bounds below the structures' retained sizes |

What the readings change:

- **Peak working set ranks arms differently again, and it can reverse retained size.** The length buckets hold an
  eighth of the automaton's memory and reach two and a half times its peak; the grid buckets hold a third of the k-d
  tree's and reach twice its peak. What a structure keeps and what building it and running it need are different
  resources, and a strategy chosen for its memory needs the reading that matches the constraint: retained size for what
  stays resident, peak for what a run must have.
- **Modularity's memory cost shows here, where time and retained size did not show it.** The composed LRU and LFU
  caches reach 1.8 to 4 times the dedicated caches' peaks, and the configured positional DAG 2.5 to 5 times the
  dedicated tree's. Neither difference depends on capacity: it is the garbage each composed operation leaves, which
  the collector reclaims later and allocation counts but cannot place in time. Composition is not always dearer: the
  expiring set composed over an AVL tree or a skip list peaks below the dedicated set.
- **Garbage that is reclaimed within the call costs no peak.** The capped linked list allocates ten times what the
  other windows allocate and reaches what they reach; §21.14's warning that allocation is not memory holds in this
  direction too.
- **The reading has two limits, both shown.** Preparation can mask a call: the ancestor structures rise less than they
  keep. And a peak made of garbage depends on when the collector runs: the rolling hash read 3.1 and 17.2 MB in two
  passes, each the median of three processes, though ten more readings read 2.7 to 3.2; and the dedicated and bounded
  trees varied by up to three times. Rows
  whose peak is their structure, such as the bit matrix, the coverage counts and the arenas, agree to a few percent.

The readings are kept at `F:/build/opus/bdn-rtl/peak/peak1.tsv` and `peak2.tsv`, with run 35's logs at
`F:/build/opus/bdn-rtl/repro/pass6/` and its report at `report6.txt`; every figure above comes from them.

## 21.22 The open rows in a third session (run 36, 2026-12-15)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2122-the-open-rows-in-a-third-session-run-36-2026-12-15).

Run 36 read `SmallestFreeAllocatorBenchmarks` and `IntervalOverlapUseBenchmarks` twice at 833fdcc1b. It used
`bdn-ab run -aa` with nothing built or tested beside it, under §21.21's runtime. No code either class runs has changed
since run 34: every commit since touches other families, tests or declarations. Each row §21.20 left open now has six
readings from three sessions. The baseline moved -13 and -9 percent in the allocator at 32 and +45 percent in the
interval twin at 1,000, all three flagged noisy.

| Open row | Six readings: runs 30 or 32, then 34, then 36 | Standing now |
| --- | --- | --- |
| The general smallest-free allocator over the dedicated allocator's own heap, 32 held with one hole | 1.10, 1.05, 1.09, 1.05, 1.10, 1.07 | **Established**: 5 to 10 percent dearer in all six |
| The same, 32 half released | 0.92, 1.12, 1.43, 1.39, 1.09, 1.13 | **Dearer** in five of six, by about a tenth at the median. The spread between processes, 0.92 to 1.43, belongs to the arm |
| The same, 2,048 half released | 1.02, 1.12, 1.00, 1.17, 1.13, 1.22 | **Dearer or level**, 0 to 22 percent, and never cheaper |
| The same, 2,048 held with one hole | 1.05, 0.94, 0.96, 0.90, 1.29, 0.96 | Level: four of six within 6 percent of 1, with one high reading and one low |
| The int-specialized heap beats the dedicated allocator | Run 36: 0.65 to 0.92 in seven of eight, and 0.995 at 2,048 held with one hole | **Established**, with that one reading level |
| The interval twin at 1,000 bookings, the tree against the merged array | 0.73, 1.19, 1.04, 0.71, 1.13, 0.87 | **Not resolvable by more passes**: 1.13 and 0.87 within one session while the baseline moved 45 percent. The ranking holds in all six: coverage in the range Fenwick tree 0.23 to 0.41, the lazy segment tree 2.0 to 3.2, the scanned list 19 to 46 |

What it settles:

- **Generality over the same component is dearer, not level.** The general allocator over the dedicated allocator's
  own heap is dearer in fifteen of eighteen readings, at 32 numbers and at 2,048 half released, and level only at
  2,048 with one hole. The queue boundary that run 26 read as costing nothing measurable costs 8 to 13 percent at
  the median of each of those three rows.
- **A ratio at 24 microseconds is beyond this method.** Six readings of the interval tree straddle 1 within and
  between sessions, and its baseline moves by half between passes. Resolving it needs a longer workload, not more
  readings of this one, so the row stays recorded by its ranking.

The logs are kept at `F:/build/opus/bdn-rtl/repro/pass7/`, with `bdn-ab report`'s readings at `report7.txt`; every
figure above comes from that report and from §21.20's.

## 21.23 Generated-code inspection of the right-to-left readings and the representation matrix (2026-12-19)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2123-generated-code-inspection-of-the-right-to-left-readings-and-the-representation-matrix-2026-12-19).

The `inlining` verb (§19.8) was run at `54d777ee4` on a Release build over the right-to-left right-side arms and the
binary-tree representation matrix, reading the JIT's inlining decisions rather than timings:

```bash
dotnet run -c Release --no-build --project DSAExperimentation.Benchmarks -- inlining RightToLeftBinaryTreeRightSideBenchmarks Dedicated 2 RightSide
dotnet run -c Release --no-build --project DSAExperimentation.Benchmarks -- inlining BinaryTreeRepresentationBenchmarks TreeTierOverDedicatedTree 2 Measure
```

- **Right-to-left right-side readings.** Watching `RightToLeftBinaryTreeViews.RightSide`, the value-vertex arms make
  their inline decisions on the walk's fast paths and decline only the standard list growth and exception paths:
  `HandWrittenOverArrays` 25 inline attempts, `Dedicated` 30, `PositionalGraphConfigured` 38, `PositionalDagConfigured`
  39, `BoundedTreeConfigured` 46, `SlotTreeOverForm` 66. `SlotTreeOverLinkedNodes` makes 13 and is the only arm
  declined on the walk itself: `BreadthFirstWalk.NextLevel` is refused as an unprofitable inline, and its list
  instantiates over `System.__Canon`. That is the shared-generic cost of a reference vertex: the linked arm compiles
  generic code shared across reference types, where every index-vertex arm compiles for `int`.
- **Right-to-left reverse-in-order readings.** Watching `RightToLeftBinaryTreeViews.ReverseInOrder`, the index/value
  arms decline only the stack growth path (`Stack<int>.PushWithResize`) besides exception paths, with `HandWrittenOverArrays`
  15 inline attempts, `Dedicated` 37, `PositionalGraphConfigured` 61, `PositionalDagConfigured` 61,
  `BoundedTreeConfigured` 55 and `SlotTreeOverForm` 53. `SlotTreeOverLinkedNodes` makes 38 and also declines its own
  `ReverseInOrder` and `PushRightSpine` calls with `<null>.<null>: target not direct managed`; a `DOTNET_JitDisasm`
  listing of that instantiation shows `CORINFO_HELP_RUNTIMEHANDLE_METHOD`/`_CLASS` lookups and an indirect call where
  the `int` arms are exact code. The linked arm's extra generated-code cost is therefore shared-generic lookup in
  both readings, not the slot view, which inlines fully over the form.
- **Representation matrix, tree and binary tiers.** `TreeTierOverTreeForm` and `TreeTierOverDedicatedTree` each try
  82 inlines in `Measure`; both decline the recursion itself (`TreeFoldRecursion.Visit: recursive`), the
  `ZipFoldAlgebra` pool calls and only exception-construction paths, so the form's view layer adds no un-inlined
  hot call. `BinaryTierOverFormSlots` and `BinaryTierOverDedicatedSlots` each try 36 and both decline
  `InOrderSlotsRecursion.Visit` as recursive/unprofitable; the dedicated arm's instantiation is over `__Canon`, the
  form's over `int`.
- **Recursive versus iterative fold evaluation.** On `BalancedTreeFoldBenchmarks.Evaluate`, `Recursive` makes 43
  inline attempts and declines only `TreeFoldRecursion.Visit` (recursive) and the shared-generic static call, while
  `Iterative` makes 93 and additionally declines `Queue<__Canon>.Grow`, `Array.Copy`, `SpanHelpers.Memmove` and
  `DiscoverChildren`'s shared-generic call under the budget; the iterative arm's extra storage and array movement
  are visible in its generated code.
- **Unweighted graph walks.** On `GraphWalkBenchmarks.DistancesFrom`, `ArraysPerVertex` makes 50 inline attempts,
  `Nodes` 54, `Compressed` 50, `SortedEdges` 52 and `BitMatrix` 52; every arm declines the same BCL paths
  (`Queue<int>.Grow`, `Array.Copy`, `Buffer.BulkMoveWithWriteBarrier` and `MemmoveInternal`) and none a
  representation-specific hot call, so the representation swap adds no un-inlined call to the walk.
- **Array tree walk and ordered-set comparers.** On `ArrayTreeWalkBenchmarks.Count`, `ClassNodes` makes 33 inline
  attempts and `ArrayIndices` 24; both decline only the recursive `TreeFoldRecursion.Visit`, so the array witness
  adds no un-inlined hot call. On `OrderedSetImplementationBenchmarks.SpreadsAfterEach`, `AvlTree` makes 208 and
  `AvlTreeStructComparer` 204; both decline `Delete`/`RemoveMin` as recursive and `BalanceOf`, `RotateLeft`/`Right`
  and `Refresh` as unprofitable, the same hot-path profile, matching run 22's measured level cost of the struct
  comparer.
- **Heap sift and fold tiers.** On `HeapSiftBenchmarks.Checksum`, `HandWritten` makes 98 inline attempts,
  `GeneralWalk` 89, `ComposedSwapSift` 89, `ComposedHoleSift` 82, `ComposedBottomUpSift` 78 and
  `ComposedWalkSift` 91; all decline the list growth and exception paths, and the general arm additionally declines
  `TopDownWalk.Walk` as recursive and `TopDownTraversal.Walk` and `HeapArraySuccessors.ChildCountOf` as exceeding
  the inline budget - the wrapper call and the witness constructor's helper, over the witness rebuild per pop the
  class comment already records. The composed arms decline their hot accessors and maintenance helpers under the
  same budget (`GrowableIndexedBuffer.Get`/`Set`, `HeapChildren.HighestPriority`, `MinHeapOrder.HasPriority`,
  `SwapSift.Swap`, `BottomUpSift.PlaceOnPath`, `HeapArray.Set`/`RemoveLast`, `List<int>.get_Item`, and
  `WalkSift.SiftDown`, besides the recursive `TopDownWalk.Walk`), so the like-for-like maintenance comparison is
  admitted with its budget effects visible. On `FoldTierBenchmarks.Evaluate`, `TreeTier` makes 43 inline attempts,
  `DagTier` 67 and `GraphTier` 80; the tree tier declines only the recursive `TreeFoldRecursion.Visit` and cold
  paths, while the DAG and graph tiers additionally decline the added memo and guard work (`HashVertexMap.Set`,
  `FoldStack.PopTo`/`Since`, `SizeAlgebra.Combine`, `HashSet<__Canon>.AddIfNotPresent`, `CycleCheckedFold.Close`)
  on the inline budget, matching the state each tier adds.
- **Representation matrix, graph tier and the tracked-guard cell.** The dense form arm (`GraphTierOverTreeForm`, 63
  attempts) and the new tracked-guard form arm (`GraphTierOverTreeFormTrackedGuard`, 91) separate guard storage from
  representation: the tracked arm declines `HashSet<int>`'s initialize, resize and comparer calls as the dedicated
  tree's `HashSet<__Canon>` does (88 attempts), while the dense arm carries no hash set; all three decline
  `DepthFirstWalk.Walk` as unprofitable/recursive. The DAG-tier dedicated arm carries a
  `Dictionary<System.__Canon, ...>` with `RuntimeHelpers.GetHashCode` not inlined where the form arm's dictionary is
  keyed by `int`. Those tiers' representation difference therefore includes vertex identity and the guard it selects;
  the tree and binary tiers are the matrix's one-factor representation comparisons.

This is generated-code evidence for the arms, not a timing measurement. The representation matrix's phase-3 timing
(P3.4-1) remains deferred in the ledger.

## 21.24 Generated-code inspection of the right-to-left construction arms, the window storages and the composed caches (2026-12-19)

Active rule: [ARCHITECTURE.md](ARCHITECTURE.md#2124-generated-code-inspection-of-the-right-to-left-construction-arms-the-window-storages-and-the-composed-caches-2026-12-19).

The `inlining` verb (§19.8) was run on a rebuilt Release build over three groups the memory and timing readings
single out (the review's finding 7.2): the right-to-left tree construction arms, the sliding-window storages and the
dedicated and composed LRU/LFU cache arms. It reads the JIT's inlining decisions, not timings:

```bash
dotnet run -c Release --no-build --project DSAExperimentation.Benchmarks -- inlining RightToLeftBinaryTreeConstructionBenchmarks PositionalDagConfigured 1 Root
dotnet run -c Release --no-build --project DSAExperimentation.Benchmarks -- inlining WindowAggregateImplementationBenchmarks MonotonicOverCappedStackTriple 1
dotnet run -c Release --no-build --project DSAExperimentation.Benchmarks -- inlining LruCacheImplementationBenchmarks LinkedPolicy 1
```

- **Right-to-left tree construction, watching `Root`.** The dedicated arm makes 62 inline attempts, `BoundedTree`
  55, `SlotTreeOverForm` 62, `SlotTreeOverLinkedNodes` 70, `PositionalGraphConfigured` 116 and
  `PositionalDagConfigured` 117 in the fuller of two reads (72 in the other, where `PositionalDag.RequireAcyclic` was
  counted as declining rather than its body tried). Every arm declines `Array.Copy`/`SpanHelpers.Memmove`/the
  write-barrier bulk move and exception-construction paths; the slot arms add `BinaryTreeForm.Validate` and, for the
  linked nodes, `CountParents`, `RootOf`, `ReachedFrom` and `ToBinaryTreeNode` over the inline budget. The dedicated
  arm's shape check declines `TreeShapeCheck.ParentsOf` and `RequireReachable`, `BinaryEdges.Of`, and LINQ
  `Enumerable.Range`/`Where`/`ToList`/`ToArray` iterator helpers; `BoundedTree` instead declines
  `Enumerable.Where`/`Select`, `List<(int,int)>.AddRange` and `TreeShapeCheck.RootOf`. The positional graph adds
  `PositionalGraph.Compressed`, LINQ `Where` iterator constructors, `List<int>` growth and `ReadOnlySpan`/`Span`
  copies. The positional DAG is alone in also declining `PositionalDag.RequireAcyclic`, `VertexEnumeration.<Of>`'s
  iterator constructor and `MoveNext`, and `HashSet<int>`'s `Initialize`, `AddIfNotPresent`, `GetPrime` and
  `TrimExcess`. The extra acyclicity guard, vertex enumeration and compaction are therefore visible in its compiled
  code, beside the 12.9 to 15.7 MB peak increase §21.21 reads against 1.7 to 2.6 MB for the slot trees.
- **Sliding-window storages.** `Monotonic` makes 4 inline attempts and `TwoStacks` 8, with none declined;
  `MonotonicOverCappedLinked` makes 18 and `MonotonicOverCappedStackTriple` 66, both declining only validation and
  exception paths (`ArgumentException..ctor`, `ArgumentNullException.Throw`, `ArgumentOutOfRangeException.ThrowLess`)
  and no hot walk or storage call. The cost run 35 measures over the capped storages is therefore the moves and
  peeks themselves, not an un-inlined call between the window and its storage.
- **Composed caches.** `LruCacheImplementationBenchmarks.Dedicated` makes 30 inline attempts and `LinkedPolicy` 45;
  `LfuCacheImplementationBenchmarks.Dedicated` 34 and `BucketPolicy` 51. Both composed arms decline only
  exception-construction paths and `SpanHelpers.Fill` (inline exceeds budget), the fill the dedicated LFU arm also
  declines; no `PolicyCache` store or eviction-policy call is declined in any arm. The 1.8 to 4 times peak increase
  run 35 reads for the composed caches is therefore consistent with garbage from the policy machinery, not an
  inlining barrier.

This is generated-code evidence, not a timing measurement; runs 30 to 36 remain the timing evidence.

