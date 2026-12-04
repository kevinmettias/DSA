# Graph fold

Compute one value per node of a structure that may share descendants and may hold cycles, combining a
node with its children's results. A shared descendant is combined once, and reaching a node still on
the current path is a cycle rather than a loop. The library implementation is `CheckedFold`, which
memoizes each node and reports a cycle through its `TryFold` result.
