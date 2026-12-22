# Character-sequence scanning

## Definition

Scan a string or character sequence through cursors, stacks, delimiters, mappings or split passes.

## Mathematical foundations

The concept covers the following concrete evaluation shapes: Mirror-pointer scan, Parenthesis-insertion enumeration, Position-suffix ordering, Reverse stamp elimination, Prefix totals, Backspace replay comparison, Bijective character mapping, Camel-case subsequence match, Character-split divide and conquer, Complex-pair product parse, Incremental target-prefix sequence, Linear expression parse, Palindrome greedy swaps, Replacement pair matching, Reversed-prefix replay, Subsequence waiting buckets, Vertical column read. Each preserves the stated state and transition relation over its input.

## Computational model

Advance one or more character cursors, transform characters or replay delimiters and token fragments in order.

## Preconditions

The input is finite and satisfies the problem's stated bounds; operations depend only on the state represented by the chosen variation.

## Invariants

Cursor bounds, matched delimiters and parsed fragments reflect the prefix processed so far.

## Derivation

The direct formulation repeatedly rescans or recomputes the needed quantity; each variation below records a concrete representation or evaluation order that avoids that repeated work.

## General implementation

The repository realizes the concept through the strategies reduced to it, with the concrete representation and evaluation policy recorded by each strategy's variation.

## Specialization axes

Mirror-pointer scan: two pointers close inward comparing mirrored characters, optionally retrying after skipping one side at the first mismatch; Parenthesis-insertion enumeration: every split position and parenthesis placement is generated between two coordinate numbers and validated as an integer or decimal; Position-suffix ordering: tokens carrying a trailing position digit are placed directly at the index that digit names; Reverse stamp elimination: matching stamp placements are removed from the target in reverse order, clearing positions until only wildcards remain; Prefix totals: one running total per position is stored once, so every range is the upper total with the lower total inverted out of it; Backspace replay comparison: each text is replayed through a stack that pops on a backspace character, and the resulting stacks are compared for equality; Bijective character mapping: paired forward and backward maps enforce a one-to-one character correspondence at every position; Camel-case subsequence match: a pattern is matched as a subsequence of a query while every uppercase query letter must be consumed by the pattern; Character-split divide and conquer: a character whose count cannot satisfy the property splits the range at its occurrences and both sides recurse; Complex-pair product parse: two complex number strings are parsed into real and imaginary parts before multiplying and formatting the product; Incremental target-prefix sequence: a target string is built one character at a time, appending 'a' and incrementing the last character while recording every intermediate prefix; Linear expression parse: an equation string is parsed into left and right coefficient and constant totals, solving the one linear equation they form; Palindrome greedy swaps: outer characters are matched against the nearest equal occurrence from the opposite end, charging each adjacent swap as it walks inward; Replacement pair matching: each pattern position matches a source character directly or through an allowed replacement pair checked by hash lookup; Reversed-prefix replay: keystrokes are replayed with each special character reversing the string built so far; Subsequence waiting buckets: candidate words wait in buckets keyed by their next needed character, so one scan of the text advances every waiting subsequence in step; Vertical column read: words are read column by column for each character index, trimming trailing spaces from every column

## Failure conditions

Ignoring the stated preconditions, mixing states from different variations, or failing to account for boundary and empty input cases can produce a result that violates the invariants above.

## Deviations

Strategies that combine this computation with another concept family are listed elsewhere; this concept records only the strategies assigned to its own computation.

## Complexity

O(n) or O(n × alphabet) time and O(output, stack or mapping) space.

## Interview derivation

Identify the input's structural bound, state the invariant that a direct approach would recompute, and derive the representation and evaluation order from the variation matching the problem's constraint.
