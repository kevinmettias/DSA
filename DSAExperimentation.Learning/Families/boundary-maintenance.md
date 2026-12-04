The boundary-maintenance family is the search for the least candidate at which a condition that is
false on an initial segment and true on the rest first holds. Study it from the general case
outward: the monotone boundary search over any ordered domain, its specialization to a stored sorted
array, and its specialization to a computed rule over an integer interval. Each step fixes one axis
of the general search - the representation of the domain or the source of the predicate - and the
specialization records state what that fixing removes.

Read the three concepts in that order. The general search states the invariant every application
keeps; the two specializations show how little of it a problem needs once the domain or the rule is
already given. The family's problems group under the general concept's variations, so a reader meets
each variation beside the rule it computes rather than inside a specialization that hides it.
