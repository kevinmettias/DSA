# Prefix difference

The range aggregate answered as a difference of two prefix totals: with inverses, the fold of
`[left, right]` is the fold of `[0, right]` combined with the inverse of the fold of `[0, left)`.
It is the specialization of [range aggregation](RangeAggregation.md) that fixes the algebra to a group
and the stored shape to the prefixes alone. The library implementation is `PrefixSums`.

## Specialization: Range aggregation to Prefix difference

### The guarantee added

Every range is answered in one inversion and one combination, from two stored totals, with no
decomposition of the range and no path into any tree.

### The state and operations removed

The tree of partial aggregates leaves: what remains is one running total per prefix, Count + 1 of
them, built by one combination per element. The query's selection of O(log n) partials and the update
path that rebuilt them both leave as well, because there is no update: the sequence is fixed at
construction, and a change is a rebuild.

### The proof obligation

The operation must be a group: associative, with an identity, and with an inverse for every element,
which the library states as `IAbelianGroup`. The proof is one equation - the fold of `[left, right]`
combined with the fold of `[0, left)` equals the fold of `[0, right + 1]` - and it holds precisely
because the inverse undoes the prefix contribution. The library does not check it.

### What fails when the guarantee is false

An operation with no real inverse still compiles and runs: `Combine(TotalBefore(right + 1),
Invert(TotalBefore(left)))` returns a value that is neither the range's fold nor any other derived
quantity, silently, for every range whose left index is not zero. The build itself is correct; only
the answers are wrong.

### The complexity changed

The tree configurations answer a query in O(log n) combinations; the prefix totals answer it in one
inversion and one combination, O(1), after an O(n) build. The price is on the other side: a point
update, O(log n) in the tree configurations, is an O(n) rebuild here, and range updates through an
action have no prefix form at all.

### The kind of specialization

An algebra strengthened from a monoid to a group, and a representation fixed to the running totals -
a parameter fixed and a representation chosen, in the same sense as the boundary family's lower
bound.

### How each property is realized

By the static algebra type: `PrefixSums<Element, TOperation>` constrains `TOperation` to
`IAbelianGroup<Element>`, so the combinations and the inversion are static calls the JIT inlines, and
the totals array is typed by the caller's choice of element - `Addition<long>` where `Addition<int>`
would overflow. `TotalBefore(0)` is the identity, and the contract refuses an end outside `[0, Count]`.

### The abstractions eliminated

The tree, its node shape, and the query's decomposition; what remains is the algebra, the totals
array, and the two indexes a range names.
