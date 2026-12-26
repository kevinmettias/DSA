# Maintained fold

## Definition

The DAG fold of a graph that goes on changing, with its results kept between questions. A vertex can be
given other children or another value of its own, vertices can be added, and any vertex can be asked for
at any time. The answer is always what the DAG fold would give for the graph as it is now; what differs
is how much of the earlier work is used again. The library implementation is `MaintainedFold` over an
`EditableDag`, and `RecomputedFold` is the reference that keeps nothing.

## Mathematical foundations

A fold's value at a vertex is a function of the vertex and of its children's values, so a change can only
matter to the vertices it is made at and to their ancestors. Everything else keeps its value, and that is
the whole licence for keeping results. Among the ancestors a second cut is possible: when a vertex comes
out equal to what it was, its parents see no difference through it, so a change ends there.

How a vertex is brought up to date depends on the algebra. In general its value is combined again from
all children. When the values form a commutative group, a sum follows a change of one term by the
difference alone: f(x + d) = f(x) + d. When they only form a monoid, a balanced tree over the children
gives the new combination in a logarithm of their number, by associativity. Each of these is a theorem
about the original computation, not a new computation.

## Computational model

The objective is the value of the asked vertex in the present graph. The state is one result per vertex,
the set of stale vertices, whatever the repair keeps per vertex, and the graph's own order in which
children come before parents. The transitions are: an edit makes the edited vertices stale; settling a
vertex repairs it, and when its result differs tells each parent, which becomes stale; asking settles
what the schedule says has to be settled first. Two choices are left open and do not depend on each
other: the schedule, which says what is settled and when, and the repair, which says what is done at one
vertex. Termination follows from the order: a vertex only makes vertices with a later place stale.

## Preconditions

The graph has no cycle, which `EditableDag` keeps up: an edit that would close one is refused and
changes nothing. What a vertex contributes is a function the fold cannot watch, so whoever changes it
has to say so with `Refresh`. A repair by differences needs a commutative group, and a repair by a child
tree needs an associative operation with an identity. The comparer that ends a change must only call two
results equal when they do equally well everywhere above.

## Invariants

The structural invariant is the order: every child stands before its parents after each edit, whether
the order is sorted afresh or repaired where the edit disturbed it. The algorithmic invariant is that a
vertex which is not stale, and has no stale vertex below it, holds the value the DAG fold would give.
A vertex is settled only after everything below it that is stale. With differences, a stale vertex's
result plus its outstanding difference is the sum of its children's present results and its own value.
A result that depends on a stale vertex is never given out, not even after a repair has failed.

## Derivation

Start from folding afresh for each question. Its answer depends on the graph only through the vertices
below the asked one, so results may be kept as long as nothing below them changes; that asks for the
parents of a vertex, to find whom a change concerns. Going from a changed vertex to its parents by depth
or breadth would combine a vertex once for each way that leads to it, and with results that are still
wrong; taking the stale vertices in the graph's order combines each once. Then compare a new result with
the old one and stop where they agree. What remains is work at one vertex, which reads every child
although one has changed; the algebra's laws take that down to one difference or to one path of a small
tree. Last, a result nobody asks for need not be repaired: mark what a change can reach, and repair on
the way down from the question.

## General implementation

`MaintainedFold` holds the results and carries the news between an `IVertexRepair` and an
`IRepairSchedule`. `PushInOrder` repairs everything a change reaches, with a heap over the places of the
order; `PullOnDemand` marks what may be stale and settles only what the asked vertex is made from.
`RecombineChildren` applies an algebra to all children, `AddDifferences` adds up what has changed, and
`KeepChildTree` keeps a segment tree over each row. `EditableDag` keeps rows, parents by slot and an
`IOnlineOrder`, of which `ShiftedOrder` moves only the vertices between the two ends of a new edge.
`ComputationGraph` is the same thing with a formula per vertex.

## Specialization axes

Four axes vary. The schedule: push or pull. The repair: all children, differences, or a tree over the
children, each asking a stronger or a different law of the algebra. The upkeep of the order: sorted
afresh or shifted. And the shape of the graph: over a complete binary tree the parents and the order are
known from the places, and what is left is the point update of `BottomUpSegmentTree`.

## Failure conditions

A change of a vertex's own value that nobody reports leaves a wrong result with no error. A comparer
that calls different results equal ends a change too early. Differences over a type that only looks like
a group drift: with floating-point numbers taking a term out does not restore the sum there was before.
Pushing repairs vertices that nobody asks for, so one repair that throws stands in the way of all
questions; pulling confines that to the vertices above it. When most values change between two
questions, folding afresh is the cheaper way, because it keeps no parents, marks or heap.

## Deviations

The fold does not go back in time: it keeps the present results only, and an earlier graph is not
available after an edit. It does not count the unfinished children of a vertex either, which is the other
usual way of getting the order right. That count is set up over everything a change could reach before
the first repair, and so gives up the saving of a change that ends early; places in a kept order do not
ask for it. Results are kept by vertex, which is enough only because a fold's value depends on nothing
else. A recurrence whose value also depends on something handed down has to be kept by both.

## Complexity

Folding afresh costs O(V + E) for every question. A maintained fold costs, for each vertex that is
repaired, one heap operation or one mark, plus the repair: its number of children k, or O(1) for
each changed child with differences, or O(log k) for each changed child with a tree. Between them stand
the vertices whose result really changes and their parents; only those are repaired when pushing. Pulling
adds a mark for everything above a change, once until the next question, and saves the repairs nobody
needs. An edge that agrees with the order costs its row alone; one that does not costs the vertices
between its ends that lie below the child or above the parent, and a sort of those. The memory
is O(V + E).

## Interview derivation

The statement gives itself away by updates and queries in alternation over something that is computed
from parts: a spreadsheet, a build, totals over a hierarchy. Ask what a query depends on, what an update
can reach, and whether a changed part can be taken out of a result. Answer the first with folding afresh
and state its cost. Then keep results, find the parents, and process the affected vertices children
first. If the shape is a fixed tree, say that this is a segment tree and drop the lists; if the values
can be subtracted, say that one difference per level will do. Name what the caller must report, because
that is where such solutions go wrong.

## Specialization: DAG fold to Maintained fold

### The guarantee added

Whoever changes the graph does it through the graph: every changed row is told, and every changed own
value is reported with `Refresh`. A result can therefore be kept until something below it is reported.

### The state and operations removed

The walk over everything below the asked vertex, and the memo that is thrown away after each question.
In their place come the results of all vertices, the parents by slot, and the order of the graph.

### The proof obligation

After any sequence of changes, a result that is given out equals what `DagFold` gives for the graph as it
is. `MaintainedFoldContractTests` states it for each way of keeping results, over random edits.

### What fails when the guarantee is false

A value that changes unreported stays in every result above it. Nothing notices, because the fold never
looks at what it was not told about.

### The complexity changed

From O(V + E) for each question to the size of what the changes since the last question reach. Over a
balanced tree that is one path; over a chain changed at its end it is everything, and nothing is gained.

### The specialization mechanism

Another way of answering the same question, chosen by three type arguments: the result, the repair and
the schedule.

### How each property is realized

The order of repair by the graph's kept places; the early end by a comparer; the work at one vertex by a
static policy whose law is a constraint on its type argument.

### The abstractions eliminated

None: the algebra of the DAG fold is used as it is by `RecombineChildren`, and `RecomputedFold` calls the
DAG fold itself.

### The replaced contract

`IMaintainedFold.ResultAt` answers what `DagFold.Fold` answers for the present graph and the same vertex.

### The dimensions bound and left open

Bound: the graph, which is an `EditableDag`, and the vertices, which are dense numbers. Left open: the
algebra, the repair, the schedule, the order's upkeep, and when two results count as the same.

### The resource change

O(V + E) memory that stays, for results, parents and places, in exchange for the walk at each question.

## Specialization: Range aggregation to Maintained fold

### The guarantee added

The sequence is the children of one vertex, and only the combination of all of them is ever asked for. An
element changes when that child's result does, and the fold tells the vertex which child it was.

### The state and operations removed

The queries over a part of the sequence. A row that gets another length is not edited either: its tree is
dropped, and the next repair builds one over the new row.

### The proof obligation

Combining must be associative with an identity (`IMonoid`), as for any range aggregation. In addition the
fold has to report every change of a child before the vertex is repaired, or the tree combines an old
result. The maintained fold's order gives that, because a child is settled before its parents.

### What fails when the guarantee is false

With an operation that is not associative, the tree brackets the children in another way than folding from
left to right does, and the two answers differ.

### The complexity changed

A repair after one changed child of k costs O(log k) in place of the O(k) that reading all children costs.
The first repair of a row costs O(k).

### The specialization mechanism

Composition: the repair of a vertex holds a segment tree and passes each change on to it.

### How each property is realized

`KeepChildTree` keeps a `BottomUpSegmentTree` for each vertex. The slot of a child in the row is the index
of its element in the tree.

### The abstractions eliminated

None: the segment tree is used through its own `Update` and `Query`.

### The replaced contract

Combining a row's results from left to right, which `RecombineChildren` does, becomes `Query` over the
whole tree. `MaintainedFoldContractTests` holds both to the same answers.

### The dimensions bound and left open

Bound: the range, to all elements, and the decomposition, to the bottom-up tree. Left open: the element and
the monoid.

### The resource change

About two more results for each edge of the graph. On a graph whose vertices have few children this costs
more than it saves.
