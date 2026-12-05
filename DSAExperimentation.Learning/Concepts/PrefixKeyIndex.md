# Prefix key index

## Definition

Store keys as sequences of letters read as a path from a root, one edge per letter, with a node for
every distinct prefix of every key. A lookup walks the key one letter per step; a prefix query reads
the subtree under the prefix's node, which is every key that begins with it. The library states one
trie over three injected choices - the key type and its letter order, the store each node keeps its
children in, and the node's payload - and walks it with one `TrieWalk`. `Trie<TStore, TValue>` is the
word configuration, and `PrefixSet`/`IPrefixMap` are the set and map faces of the same tree.

## Mathematical foundations

The set of a key's prefixes is closed under taking a prefix, and the trie is exactly the tree of that
closure: the root is the empty prefix, a node's path is a prefix, its children extend it by one
letter, and a node is terminal exactly when some key is its path. Two keys sharing a prefix share the
path to it, which is the structure's space saving and its prefix query: the keys with a given prefix
are the terminals of one subtree. The key type decides the letter order - `TextKey` reads a string
from its first character, `Int32BitsKey` an int's bits from the most significant - and the store
decides how a node finds its next letter's child. Nothing about correctness depends on which store is
used; only the step's cost and the child order do.

## Computational model

The objective is to find - a key, a prefix's presence, or the keys under a prefix. The state is the
root and each node's child store, with the terminal flag and payload at terminal nodes. The
transition is a step along one letter: index the dense slot, search the packed letters, or hash the
letter. The evaluation policy is the store's child lookup, whose cost is the store's. Termination is
the key's last letter (answer found exactly when the node is terminal) or a letter with no child
(answer absent). A prefix query stops at the prefix's node and then enumerates the subtree beneath it,
reporting each terminal with its key.

## Preconditions

The letter order must match the key type and the store: `TLetter` joins a key to the store its
letters can be walked over, so a store taking characters cannot walk an int's bits. A store over
`AlphabetSlots` admits at most 64 distinct letters; its dense form allocates a slot per letter, so
the alphabet must be small and known, and an int key walks 32 slots per node. `HashedChildren` admits
any character and imposes no bound, but keeps no order - and so no tree-topology witness, because the
topology contract is what an ordered store buys. Keys are read, never mutated: a key inserted under
one letter sequence is retrieved under the same one.

## Invariants

Every node's path is a prefix of every key stored beneath it, and a node is terminal exactly when its
path is a stored key. The root is the empty prefix and is terminal only if the empty key was stored;
a subtree's terminals are exactly the keys beginning with the node's path. Two keys with a shared
prefix share the nodes down to their last common letter, so the tree's node count is the number of
distinct prefixes, not the sum of key lengths. The walk never revisits a node and reads each letter
once, so a lookup's steps equal the key's length.

## Derivation

A hash map answers exact lookup in expected O(1) but a prefix query must scan every key, because a
hash destroys adjacency. A sorted key array reduces the prefix query to a range but pays O(log n)
comparisons and still compares whole keys. The trie's premise is that a key is a sequence: make each
prefix a node, so the exact lookup and the prefix query share one walk, and a prefix becomes a
subtree rather than a range. The price is the space of the distinct prefixes and the per-node child
store, and the store is where the configurations differ: a small alphabet can index its children
directly, a sparse node can pack what it has, and an arbitrary character needs a hash and gives up
child order.

## General implementation

`Trie<TKey, TLetter, TStore, TValue>` holds the root and implements insert, lookup and prefix
enumeration through `TrieWalk`. `AlphabetSlots` keeps a slot per letter of an alphabet of at most 64,
as a dense array or packed in letter order, which makes a step an indexed access or a short search and
keeps the children ordered; `HashedChildren` keys children by character in a hash map, which bounds
no alphabet and orders nothing. The node class carries the payload: `TrieNode` a value and a terminal
flag, since a map's keys may end on another's path, while `BitTrie`'s keys all end at a fixed depth,
so its node carries no payload at all. `Trie<TStore, TValue>` is the word configuration derived from
the general one, and the walk is written once for every configuration, so a configuration pays only
its store's per-step cost.

## Specialization axes

Three choices are injected and each is a configuration, not a variation on the algorithm. The key
type and its letter order decide what a letter is and in what order a key is read. The child store
decides a step's cost and whether the children are ordered: dense or packed slots over a small
alphabet, or a hash over any character. The payload decides what a terminal means: a value and a flag
for keys ending anywhere, or nothing at all for fixed-depth keys. What stays fixed is the path-of-
letters representation, the shared prefixes and the one walk; a store's order is also what a
topology witness can be earned from, which hashed children withhold.

## Failure conditions

A letter outside the store's alphabet - a character under `AlphabetSlots`, or a wider letter set than
the store was built for - fails the step rather than silently mis-walking, but a store configured for
the wrong alphabet refuses keys the caller believed admissible. Treating a hashed store's children as
ordered reads a random enumeration, which matters to any caller enumerating a subtree expecting
lexicographic order. A dense slot per letter over a large or sparse alphabet wastes a slot per node
per letter, the classic trie memory blow-up; the packed store is the remedy, at the cost of a search.
A key whose letter sequence differs after insertion - a mutable key - is not found, since the trie
walks the sequence it was given. Two keys that compare equal under the store's equality but differ in
their other letters share only the path their equality admits, so the key type's equality is the
identity of a key.

## Deviations

`BitTrie` and its counted and pooled configurations are this concept over a fixed-depth bit key, with
no payload at a node: a set of ints, a multiset, or a max-xor query. Aho-Corasick's failure links are
the trie plus an automaton, which is a mechanism layered on the representation rather than a fourth
store. The suffix tree is a compressed trie of one text's suffixes - the path is a text range rather
than a letter - which the suffix index concept states. The rolling hash answers substring equality in
a window rather than storing keys; a sorted array or hash map answers exact lookup without the
prefix cost; both are alternatives a caller weighs against the trie's space.

## Complexity

With L the key's length and P the number of distinct prefixes across the stored keys: a lookup and an
insert are O(L) steps, whose per-step cost is O(1) for dense slots, a short search for packed slots
and expected O(1) for the hash. Enumerating a prefix's keys costs the subtree's size. Space is O(P)
nodes plus each node's store - A slots per node for a dense store over an alphabet of A, the present
children for the packed and hashed stores. The word trie over a small alphabet therefore trades space
for a constant step and ordered children.

## Interview derivation

The path from a statement to the concept is four questions. Are the objects sequences - strings,
digits, bits - and is the question about exact ones, or about ones sharing a beginning? Must the
shared prefixes be answered without scanning the keys? Is the alphabet small and known, or arbitrary?
Does a query need the children in order, or only their membership? Exact and prefix questions over
sequences fix the trie: a path per key, a node per distinct prefix, a store per node chosen by the
alphabet's size and whether order matters. Say the invariant - a node's path is a prefix, a terminal
is a key - and the space price of the distinct prefixes; those two sentences are the argument. The
library adds only the injected store and key types that compile each configuration's step.
