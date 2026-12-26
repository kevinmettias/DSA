# From the walks of any graph to a loop with two variables

Not written by hand: `dotnet run --project DSAExperimentation.Learning -- specialize`. Everything below comes out of running the general recurrence.

`WalkSumRecurrence` adds up all walks from a vertex, each with the product of its weights. It is told a graph, where a walk
may end and a semiring, and it is handed the recursion. Much of what is called dynamic programming in one dimension is this sum
over a line, where an edge is a step from a place one, two or a few places back:

| problem | semiring | steps | weight of a step |
|---|---|---|---|
| 70 Climbing Stairs | plus and times | 1, 2 | 1 |
| 509 Fibonacci Number | plus and times | 1, 2 | 1, and the place asked for is one before |
| 1137 N-th Tribonacci Number | plus and times | 1, 2, 3 | 1, and the place asked for is one before |
| 91 Decode Ways | plus and times | 1, 2 | 1 if the digits passed over are a letter, else 0 |
| 746 Min Cost Climbing Stairs | minimum and plus | 1, 2 | the cost of the stair it leaves |
| 198 House Robber | maximum and plus | 1, 2 | 0 for passing a house, its value for robbing it and passing the next |

Every row of the next table can be used in place of every other, wherever its last column holds. The tests hold them all
to the list of all walks.

| program | what is fixed | what stays open | what falls away | why it may |
|---|---|---|---|---|
| `WalkSumRecurrence`, handed to itself | no cycle | graph, semiring, weights | | |
| the same under `Memoizer` | | graph, semiring, weights | working a vertex out again | its result is the same every time |
| `LineWalks.To` | a line | the longest step, semiring, weights | the call stack, and all results but the last few | places come in order, and no step reaches further back |
| `ShortStepWalks` | the longest step | semiring, weights | the edges, the loop over them, the ring of results | each place has as many steps to it as the longest is long, but for the first few |
| `WrittenOutWalks` | semiring and weights | nothing | the calls to the semiring and the weights, and where no weight is asked for the first few places too | see below |

The last two are worked out here. The general recurrence runs at one place after another. The weights of the steps and
the results at earlier places are names: `w1` is the weight of a step of one, and `one` the result one place back. `0` is
"no way" and `1` "the empty way" of the semiring.

## `ShortStepWalks.ReachingTwo`

Steps reach back two places at most, and nothing is known of their weights.

| place | what the recurrence gives |
|---|---|
| 0 | `1` |
| 1 | `w1` |
| 2 and every later one | `w1 * one + w2 * two` |

The first places keep formulas of their own, because the last formula asks for the weight of a step from before the beginning, and there is none.

## `ShortStepWalks.ReachingThree`

Steps reach back three places at most, and nothing is known of their weights.

| place | what the recurrence gives |
|---|---|
| 0 | `1` |
| 1 | `w1` |
| 2 | `w1 * one + w2` |
| 3 and every later one | `w1 * one + w2 * two + w3 * three` |

The first places keep formulas of their own, because the last formula asks for the weight of a step from before the beginning, and there is none.

## `WrittenOutWalks.WaysInStepsOfUpToTwo`

The number of ways to a place in steps of one or two. It is the sum over the walks, in plus and times, where every step weighs 1.

| place | what the recurrence gives |
|---|---|
| 0 | `1` |
| 1 | `1` |
| 2 and every later one | `one + two` |

The last formula does for all but the place 0, with `0` for the results before the beginning. That holds because adding 0 changes nothing.

```csharp
    /// <summary>The number of ways to a place in steps of one or two.</summary>
    public static int WaysInStepsOfUpToTwo(int place)
    {
        var (oneBack, twoBack) = (1, 0);

        for (var next = 1; next <= place; next++)
        {
            (oneBack, twoBack) = (oneBack + twoBack, oneBack);
        }

        return oneBack;
    }
```

## `WrittenOutWalks.WaysInStepsOfUpToThree`

The number of ways to a place in steps of one, two or three. It is the sum over the walks, in plus and times, where every step weighs 1.

| place | what the recurrence gives |
|---|---|
| 0 | `1` |
| 1 | `1` |
| 2 | `one + 1` |
| 3 and every later one | `one + two + three` |

The last formula does for all but the place 0, with `0` for the results before the beginning. That holds because adding 0 changes nothing.

```csharp
    /// <summary>The number of ways to a place in steps of one, two or three.</summary>
    public static int WaysInStepsOfUpToThree(int place)
    {
        var (oneBack, twoBack, threeBack) = (1, 0, 0);

        for (var next = 1; next <= place; next++)
        {
            (oneBack, twoBack, threeBack) = (oneBack + twoBack + threeBack, oneBack, twoBack);
        }

        return oneBack;
    }
```

## `WrittenOutWalks.GreatestSumWithoutNeighbors`

The greatest sum of values no two of which stand side by side. It is the sum over the walks, in maximum and plus, where a step of one passes over a value and weighs 0, and a step of two takes a value and passes over the next.

| place | what the recurrence gives |
|---|---|
| 0 | `1` |
| 1 | `1` |
| 2 and every later one | `one + w2 * two` |

The first places keep formulas of their own, because the last formula asks for the weight of a step from before the beginning, and there is none.

```csharp
    /// <summary>The greatest sum of values no two of which stand side by side.</summary>
    public static int GreatestSumWithoutNeighbors(ReadOnlySpan<int> values)
    {
        var twoBack = 0;
        var oneBack = 0;

        for (var next = 2; next <= values.Length + 1; next++)
        {
            (oneBack, twoBack) = (Math.Max(oneBack, values[next - 2] + twoBack), oneBack);
        }

        return oneBack;
    }
```
