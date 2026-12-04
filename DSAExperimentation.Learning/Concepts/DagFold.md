# DAG fold

The graph fold with acyclicity taken as trusted: the topology's `IDagTopology` promise makes cycle
detection and the visiting set unnecessary, while the memo that evaluates a shared descendant once
stays. The library implementation is `DagFold`.

## Specialization: Graph fold to DAG fold

### The guarantee added

The topology is acyclic: no node is reachable from itself. `IDagTopology` states the guarantee, so the
fold need not discover a cycle.

### The state and operations removed

The in-progress set that `CycleCheckedFold` keeps to recognize a node still on the current path, its
membership test on every open and close, and the `TryFold` true-or-false channel that reports a cycle.
The completed-result memo stays, because a DAG still shares descendants.

### The proof obligation

The caller must supply an `IDagTopology` witness. Acyclicity is stated by the type argument and never
checked at run time.

### What fails when the guarantee is false

A node on a cycle re-enters itself with no in-progress set to stop it, so the recursion either never
terminates or overflows the stack. `DagFold` documents that `CheckedFold` is the fallback for a
structure whose acyclicity the caller cannot vouch for.

### The complexity changed

No asymptotic change: both fold each reachable node once for O(V + E) time and O(V) memo. Per node the
DAG fold saves an in-progress insertion and removal and an abort check, a constant-factor reduction in
the state it maintains.

### The kind of specialization

A capability added - acyclicity is promised by the topology - which is a parameter fixed to the
`IDagTopology` witness.

### How each property is realized

By a static policy: the acyclicity is encoded in the struct type argument the caller names, chosen at
compile time, with no run-time check.

### The abstractions eliminated

The `CycleCheckedFold` cycle-detection policy, its separate in-progress ledger, and the `TryFold`
success-or-failure result channel.
