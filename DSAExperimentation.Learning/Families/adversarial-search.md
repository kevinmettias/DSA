The adversarial-search family is the valuing of a position when two players alternate and each
opposes the other's best play: what can the player to move force? Study it from the general forward
recursion outward - negamax, memoized when positions recur, depth-limited with a static evaluation
when the game is too large, and window-pruned when the moves can be ordered best first - and then
the two specializations of its value: a finite game graph valued in full backward from its decided
positions, and an impartial game valued by Grundy numbers whose exclusive or decides a sum of games.

Read the three concepts in that order. The general concept states the value, the negation between
turns and the three ways a search pays for its answer; the retrograde concept trades the forward
recursion for a full table and handles cycles the recursion cannot; the impartial concept changes
what the value is - a nimber rather than a score - and what a sum of games asks of it. The family's
applications group under each concept's variations, named for the search each pays for.
