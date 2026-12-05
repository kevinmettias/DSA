The prefix-and-suffix-indexing family is the storing of letter sequences so that a pattern is
answered by the time it takes to read the pattern rather than by the time it takes to scan what it
is sought in. Study it from the general case outward: the trie of keys, whose nodes are the keys'
prefixes and whose lookup walks one letter per step, and the suffix index of one fixed text, whose
keys are all the text's suffixes and whose three library configurations - sorted suffixes with their
common prefixes, the compressed trie built from them, and the minimal substring automaton - answer
presence, counting, locating and the longest repeat.

Read the two concepts in that order. The general concept states the path-of-letters representation,
the store each node keeps its children in, and the prefix queries that come with it; the
specialization fixes the keys to one text's suffixes, adds the common-prefix information that makes a
pattern's matches a contiguous run, and names each configuration's extra guarantee and cost. The
family's applications group under each concept's variations, each named for the store or the
structure it uses.
