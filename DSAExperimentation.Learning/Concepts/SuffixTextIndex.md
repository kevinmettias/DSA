# Suffix text index

## Definition

Index every suffix of one fixed text so that any pattern is answered in time proportional to the
pattern rather than the text: whether it occurs, how many times, where, or the longest string that
repeats. The library states it three ways. `SuffixArray` sorts the suffixes lexicographically and
records the longest common prefix between neighbours, with `SuffixArrayIndex` keeping the text beside
it for pattern queries; `SuffixTree` is the compressed trie of the suffixes, each edge labelled by a
range of the text, answering presence, counting, locating and the longest repeat; `SuffixAutomaton`
is the minimal automaton recognizing exactly the text's substrings, answering presence, counting and
the longest repeat.

## Mathematical foundations

Every substring of a text is a prefix of some suffix - the suffix that starts where the substring
does - so indexing the suffixes indexes every substring. Sorting the suffixes lexicographically
groups all suffixes that begin with a given pattern contiguously: the pattern occurs wherever a run
of sorted suffixes starts with it, so a binary search over the order finds the run, and its length is
the occurrence count. The longest common prefix array makes the adjacency explicit: with Kasai's
array, two suffixes' shared prefix length is the minimum of the array between them, which is what
turns a search into a walk and a repeat into a range minimum. The compressed trie shares the sorted
suffixes' common prefixes as one edge labelled by a text range, and the automaton's states are the
sets of end positions - the suffix links form the suffix tree of the reversed text.

## Computational model

The objective is to find - a pattern's occurrences, their count, their positions, or the longest
repeat - not to scan. The state differs by configuration: the sorted suffix order with its adjacent
common prefixes; the edge-labelled compressed trie with per-node counts of suffixes running through;
or the automaton's states and transitions with their end-position counts. The transitions are a
binary search step within the order, a step along an edge label compared against the pattern, or a
transition per pattern character. The evaluation policy is the pattern's comparison with a suffix
prefix, an edge's label or a state's transition. Termination is the pattern fully consumed - then the
run, the node or the state answers - or a mismatch, which answers absence.

## Preconditions

The text is fixed: every configuration is built for one text and rebuilt if the text changes, since
the index is a precomputed representation. The comparison's order must match between construction and
query - the suffix array takes the caller's character comparer, ordinal by default, and a query that
compares differently searches the wrong order. The suffix tree's store is hashed, so it keeps no
child order and earns no tree-topology witness; a caller that enumerates the tree's children gets no
lexicographic order. The automaton's construction assumes an alphabet its transitions can key - any
character for the hashed transitions - and the suffix array's prefix-doubling build assumes its text
copy fits memory.

## Invariants

The sorted order is a permutation of the suffix start indices in lexicographic order, and the common
prefix array holds, for each adjacent pair, the length of their shared prefix - which Kasai's pass
computes in linear time from the order and its inverse. All suffixes beginning with a pattern form
one contiguous run, so the search's answer is a range and its length the count. In the compressed
trie, every edge's label is a text range and every node's path is the concatenation of its edge
labels; the suffixes ending at a node's subtree are counted once, and the deepest branching node's
path is a longest repeat. The automaton recognizes exactly the substrings: a state's language is the
set of substrings ending at its positions, and every transition preserves that.

## Derivation

Scanning the text per pattern costs O(n) comparisons per query. Sorting the suffixes once costs
O(n log² n) with prefix doubling and reduces a pattern to a binary search - O(m log n) - because the
order groups matches contiguously. The trie of the suffixes makes the search a walk - O(m) - at the
cost of the trie's nodes and, compressed, the edges labelled by text ranges; the common-prefix array
is what the compressed build consumes. The automaton's premise is stronger: the sets of end
positions define an equivalence, the minimal automaton of the substrings has O(n) states, and its
construction by following suffix links is O(n), while a query is one transition per pattern character.
Each step trades preparation for a query's work, and which trade is right is the workload's - count
once or ask many.

## General implementation

`SuffixArray` builds the order by prefix doubling - each round refines ranks by the pair of the
previous round's rank and the rank one half away - and Kasai's pass fills the common prefix array.
`SuffixArrayIndex` keeps the text and the order together and answers a pattern by bisecting the
suffixes, so presence and counting are a run to find. `SuffixTree` is built from the array and its
common prefixes by a stack of (node, string depth) pairs - a batch build, not Ukkonen's online one -
and a pattern walks it by `TrieWalk`'s edge-label walk; the node counts make counting O(m) and the
deepest branching node answers the longest repeat. `SuffixAutomaton` builds the minimal automaton
online in O(n) amortized time, and its states carry end-position counts for counting and a link tree
for the longest repeat.

## Specialization axes

The representation is the axis: the sorted order, the compressed trie, or the minimal automaton. It
decides which queries are supported - the array and the tree locate occurrences, the automaton does
not, since a state knows how many positions it ends at and only the first - and what construction
costs. The text's alphabet and comparison vary with the caller; the tree's store and the automaton's
transitions key on characters. What stays fixed is the premise - one fixed text indexed once - and
the query bound: time in the pattern's length, not in the text's.

## Failure conditions

An index built for one text and queried with another's pattern boundaries is meaningless, and a text
changed without rebuilding leaves every configuration stale. A suffix array built with one comparer
and searched with another bisects a different order and silently misses. The automaton cannot locate;
a caller treating its count as positions reads a question it does not answer. A pattern longer than
the text is absent by construction, but a pattern compared beyond the text's bounds is the caller's
slice, not the index's. The compressed trie's hashed store means an enumeration of children is
unordered, which a caller expecting lexicographic subtree order will misread.

## Deviations

`RollingHash` computes a window's hash rather than indexing suffixes: it answers equality of a
window in O(1) after O(n) preparation, with collisions a possibility the index does not have. The
prefix-function and Z arrays scan one text against one pattern in linear time, which is cheaper than
an index for a single pattern and useless for many. Ukkonen's online suffix tree is deliberately not
implemented - every text representation in the repository is batch, so the online construction buys
growth the callers do not need at a high bug rate. The automaton's suffix-link tree being the suffix
tree of the reversed text is the standard relation and the reason it does not convert to the text's
own tree cheaply.

## Complexity

With n the text's length and m the pattern's: `SuffixArray` builds in O(n log² n) - prefix doubling
with a comparison sort per round - and space O(n); a pattern query through `SuffixArrayIndex` is
O(m log n) comparisons. `SuffixTree` is built from the array and its common prefixes in O(n), answers
presence, counting and locating in O(m), and its longest repeat is found in one pass; space O(n).
`SuffixAutomaton` builds in O(n) amortized, answers presence and counting in O(m) and the longest
repeat from its link tree, with space O(n); locating is not part of its contract.

## Interview derivation

The path from a statement to the concept is four questions. Is one text queried many times, with
patterns chosen later? Does the question need presence only, or counts, positions and repeats too?
Is the alphabet and comparison stable between build and query? Is one pattern's scan enough, or is an
index worth its O(n) preparation? A fixed text with many patterns fixes a suffix index; the queries
fix the representation - sorted suffixes for counting and locating, the compressed trie for an O(m)
walk, the automaton when O(n) construction and no locating are enough. Say the premise that every
substring is a suffix prefix and that a pattern's matches are a contiguous run of sorted suffixes;
those two sentences are the argument an interviewer is asking for, and the library adds only the
batch constructions and the interfaces each configuration states.

## Specialization: Prefix key index to Suffix text index

### The guarantee added

The keys are fixed when the index is built: they are every suffix of one text, so every substring is
a prefix of some key and any pattern is answered in time proportional to the pattern's length, not
the text's. The indexes also answer occurrence counts, locating and the longest repeat, and need
only O(n) space rather than an explicit trie of every suffix.

### The state and operations removed

The caller's mutable key set and its per-key insert, remove and replace operations leave; the text
supplies all keys at construction and the index is rebuilt if the text changes. The explicit trie of
every suffix is not materialized: shared prefixes become edge labels over text ranges in the suffix
tree or suffix links and end-position counts in the automaton, and the sorted suffix array stores
only the order and adjacent common-prefix lengths.

### The proof obligation

The text must be fixed for the index's lifetime; the suffix array's comparer must match between
construction and query; the suffix tree's store is hashed and carries no child order; the alphabet
must be keyable by the transitions; and the suffix array's prefix-doubling build must fit its copy
of the text in memory. The engine checks none of these.

### What fails when the guarantee is false

An index queried against a different or changed text is stale and meaningless. A suffix array built
with one comparer and searched with another bisects a different order and silently misses; the
automaton cannot locate, so a caller reading its count as positions reads the wrong question; the
compressed trie's hashed children enumerate without lexicographic order. A pattern compared beyond
the text's bounds is the caller's slice, not the index's.

### The complexity changed

A general trie stores its caller's keys and walks one in O(m), with the explicit suffix trie needing
O(n²) nodes in the worst case. The suffix array builds in O(n log² n) with O(n) space and answers in
O(m log n); the suffix tree builds in O(n) from the array and its common prefixes, answers in O(m)
and takes O(n) space; the automaton builds in O(n) amortized, answers presence and counting in O(m)
and has O(n) states. Preparation is traded for query work, bounded by the pattern rather than the
text.

### The specialization mechanism

A parameter fixed - the key set becomes one text's suffixes - and a representation chosen: sorted
suffixes with adjacent common prefixes, a compressed trie with edge labels over text ranges, or the
minimal automaton of the substrings. Suffix sharing and state equivalence eliminate the explicit
suffix trie's quadratic nodes.

### How each property is realized

At construction time for the batch builds and at query time for the pattern walks; by the caller's
precondition for the fixed text, the consistent comparer and the alphabet; by the hashed store for
the suffix tree's unordered children. Each representation is a concrete type with its own
construction and the query contracts it implements.

### The abstractions eliminated

Dynamic key insertion, removal and replacement, the per-key payload map over arbitrary keys, and the
explicit uncompressed trie of every suffix with its quadratic node count; what remains is the fixed
text and the pattern queries the representation supports.

### The replaced contract

Prefix key index answers lookup, prefix queries and ordering over a caller-chosen set of keys. For
one fixed text, the suffix text index answers whether a pattern is a substring, how many times it
occurs, where (the suffix array and tree) or the longest repeat, in time proportional to the
pattern's length, with the text's suffixes as the implicitly indexed keys.

### The dimensions bound and left open

Bound: the key set to one fixed text's suffixes, the build to a batch index, and the query bound to
the pattern's length rather than the text's. Left open: the representation (sorted array, compressed
trie, minimal automaton), the alphabet and comparer, the child store, and which queries the
representation supports. Eliminated: dynamic key operations and the explicit suffix trie's nodes.

### The resource change

O(n) storage - suffix order and common-prefix arrays, compressed-trie nodes and edges, or automaton
states and transitions - instead of the O(n²) nodes of an explicit suffix trie; build costs
O(n log² n) for the array, O(n) for the tree from the array, and O(n) amortized for the automaton,
with pattern queries O(m log n) for the array and O(m) for the tree and automaton.
