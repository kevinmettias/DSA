# Coverage objectives

What the library should come to cover, in the words the objectives were recorded in. The field-coverage guard reads this
file: every sentence of a paragraph marked "(recorded ...)" is a requirement of
[WORKLIST-REQUIREMENTS.json](WORKLIST-REQUIREMENTS.json), which quotes it word for word. So changing a paragraph means
changing its requirement as well. How far each one is met is in [FIELD-COVERAGE.json](FIELD-COVERAGE.json), and
`dotnet run --project DSAExperimentation.Learning -- field-coverage` lists what is open.

This is a list of goals and not of work. Work that has been taken up is in [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md).

Navigation: [DOCUMENTS.md](DOCUMENTS.md).

## L12 recorded objectives (not yet specified or authorized)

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
