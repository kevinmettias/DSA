The equivalence-relations family is the maintaining and the computing of a partition: which elements
are interchangeable under a relation - the same block of a merge sequence, the same undirected
component, the same strongly connected component. Study it from the maintained partition outward: the
disjoint-set forest under caller-assigned identities, its undirected refinement whose merges are a
graph's edges, and its directed refinement whose classes are mutual reachability.

Read the three concepts in that order. The general concept states the equivalence relation, the
representative that names a class and the near-constant cost of a merge and a query; the two
specializations fix where the merges come from - an undirected graph's paths, computed offline by one
traversal, and a directed graph's cycles, found by one low-link traversal - and the refinements state
what each guarantee adds. The family's applications group under the general concept's variations,
each named for the identities its elements carry.
