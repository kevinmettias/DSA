# Exact cover search

## Definition

Choose a set of rows from a 0/1 matrix so that every primary column is met exactly once and every
secondary column at most once. The columns are the constraints, the rows the choices; a primary
constraint must hold once and only once, a secondary one may be left unmet. The library states the
problem as `IExactCoverProblem` and searches it with Knuth's Algorithm X (`AlgorithmX.TryFindCover`,
`CountCovers`, `TrySearch`) over a `DancingLinks` matrix, choosing at each step the row set meeting the
sparsest uncovered primary column.

## Mathematical foundations

In set-cover language: the rows are subsets of the column universe, and a cover is a family of
disjoint rows whose union is exactly the primary columns, with secondary columns allowed to be left
out. The 0/1 matrix makes the relation explicit: a row meets a column or it does not, and a cover is a
row set with exactly one 1 in every primary column and at most one in every secondary one. Algorithm
X's search space is the set of row sets meeting the primary columns found so far; each step picks an
uncovered primary column, so every choice removes at least that column, bounding the recursion's depth
by the primary column count. Choosing the column with the fewest rows meeting it minimizes the branch
factor at that step - a heuristic, not an exact bound, but the classic one.

## Computational model

The objective is to find - one cover, all covers, or their count. The state is the matrix's surviving
rows and columns (in the dancing-links representation, the linked lists after the current choices'
covers), plus the rows chosen. The transition picks the uncovered primary column with the fewest rows
meeting it, and for each such row: choose it, cover every column it meets - which removes every row
clashing with it - and recurse; then uncover in reverse order. The evaluation policy is the column's
row count and the row-to-column links. Termination is no uncovered primary column left (a cover is
the chosen rows) or no row meeting the chosen column (the branch fails, unwinds and tries the next
row).

## Preconditions

Each row lists distinct columns - a row meeting one column twice is refused with an exception - and
every chosen row must be one of the problem's rows meeting one of its columns, or the search refuses.
A row must meet at least one primary column, as Knuth assumes: a row meeting only secondary columns
could join any cover leaving them free, so the search never chooses one. Primary columns are numbered
first, secondary after them. Chosen rows, such as a puzzle's givens, are checked against the problem
and covered before the search starts, so they begin every cover reported.

## Invariants

Every row still in the matrix meets no already-chosen row's column: choosing a row covers its columns,
which removes every row clashing with it, so the surviving rows extend the current choices without
conflict. Every covered primary column was covered exactly once, by construction - a second meeting
row was removed when the first was chosen - and every secondary column at most once. The dancing-links
matrix is restored exactly when a choice is uncovered, because the nodes taken out in order keep their
own links and are put back in reverse order. The recursion's depth is at most the number of primary
columns, because each level covers at least one uncovered primary column.

## Derivation

The naive search tries every row subset and tests the cover condition: exponential with no reuse and
no pruning. The structure gives two improvements. First, a partial choice is extendable only by rows
meeting no chosen column, so the search state can be the matrix with the clashing rows removed - the
constraint check becomes structural, and remains true at every node. Second, the next choice need not
be arbitrary: pick a primary column still uncovered, since the eventual cover must meet it; and pick
the one with the fewest meeting rows, since that minimizes the branching at this step and succeeds at
once when no row meets it. Knuth's two observations compose into Algorithm X, and dancing links make
the remove-and-restore constant time per link, so the matrix is never copied.

## General implementation

`DancingLinks` lays the problem out once as flat integer arrays: a root node, a header per column, and
vertical circular lists of the 1s, with a spacer before each row and after the last so a walk along a
row knows where it begins. `AlgorithmX.TryFindCover` covers the chosen rows first, then searches; at
each step it scans the uncovered primary columns for the fewest rows, tries each meeting row in turn,
covers its columns, recurses and uncovers. `CountCovers` is the same search with a counting visitor,
and `TrySearch` takes a caller's `ICoverVisitor`, whose `ShouldStopAfter` lets a visitor keep the first
cover or any other subset. The problem is generic, so each problem's rows compile into its own
search, and a row writes its columns into a span so reading one allocates nothing.

## Specialization axes

The computation varies between the first cover, which stops the search, and every cover or its
count, which runs it to the end - the concept's two variations. The problem model varies with the
columns' kinds - primary exactly once, secondary at most once, the generalization the n-queens
diagonals need - and with the problem's own row and column choice, which is each reduction's fact
rather than the search's. What stays fixed is the loop, the sparsest-column choice and the
remove-and-restore matrix.

## Failure conditions

A row that meets one column twice is refused with an exception; a cover built from it would meet a
constraint twice at a single choice. A chosen row outside the problem is refused the same way. A model
that omits a constraint - a column a valid answer needs - reports covers that meet the matrix and
violate the intended problem, with no error: the matrix is the whole statement, and its fidelity is
the caller's. Treating a secondary column as primary forbids valid answers; treating a primary one as
secondary admits answers that omit it. A row meeting only secondary columns is never chosen, as the
assumption states, so modeling a choice that way silently removes it from consideration. A
caller that reads only the first cover's rows and ignores `TryFindCover`'s bool cannot distinguish "no
cover exists" from "the cover was empty", which is why the bool is the answer and the rows the
evidence.

## Deviations

Plain backtracking without the matrix keeps the constraints in the state and the candidates in the
caller; it is the general concept, and it pays a candidate test per extension that the matrix's
cover-and-restore compiles away. Forward checking and arc consistency are propagation ideas that prune
before the choice is made; the library expresses pruning through the caller's candidate iterator
rather than as a contract, so a propagation model is a caller's structure, not a fourth type here.
The reductions are the applications' own: Sudoku's cell/row/column/box constraints, the n-queens
puzzle's columns and diagonals, and polyomino tilings' placements each build a different matrix,
which is why `IExactCoverProblem` is an instance interface carrying the puzzle's input.

## Complexity

With C primary columns and the matrix's L links, the search is worst-case exponential - O(b^d) in the
sparsest-column branching factor b and depth d - and every cover reported costs the recursion's
span. Dancing links makes the cover-and-restore of a chosen row constant time per link touched, so a
node's cost is proportional to the row it chooses and the rows it removes. Space is O(L) for the
matrix, O(d) for the recursion and O(cover size) for the visitor's storage. The heuristic never
changes the worst case and regularly changes the constant by orders of magnitude, which is the measured part of the
technique.

## Interview derivation

The path from a statement to the concept is four questions. Can the constraints be written as
columns and the choices as rows, each row meeting some columns? Must every constraint be met exactly
once, or does some admit none - primary versus secondary? Is one answer asked for, or all of them, or
their count? Are the constraints sparse enough that a linked matrix beats a dense table? The answers
fix the model and the two variations: choose the sparsest uncovered primary column, try each meeting
row, remove the rows it clashes with, recurse, restore. Say the sparsest-column choice and the
remove-and-restore invariant aloud; those two sentences, plus the reductions of a puzzle to
cell/row/column/box columns, are the interview's answer. The library's `IExactCoverProblem` adds only
the type-parameter machinery that compiles a problem's rows into its own search.
