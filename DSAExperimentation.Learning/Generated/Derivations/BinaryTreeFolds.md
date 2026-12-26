# From a fold over any graph to the program one writes by hand

Not written by hand: `dotnet run --project DSAExperimentation.Learning -- specialize`. Everything below comes out of running the general fold.

Every row of this table can be used in place of every other, wherever its last column holds. The tests hold them all to
the same results, and layers of different rows to the same results as well.

| fold | what is fixed | what stays open | what falls away | why it may |
|---|---|---|---|---|
| `CheckedFold` | nothing | graph, order, algebra | | |
| `DagFold` | no cycle | graph, order, algebra | the set of vertices that are open | no vertex is met again below itself |
| `TreeFold` | one parent each | tree, order, algebra | the results kept for a second visit | no vertex is met twice |
| `TwoSlotFoldRecurrence` | two places | tree or graph, algebra, recursion | the list of children, the loop, the array of results, 3 of 5 looks at a place | a place is taken or not, and that does not change while the vertex is worked on |
| `BinaryPathSum` | the algebra | tree, semiring, weight | the call to the algebra, and the questions its laws make needless | see each sum below |
| `WrittenOutPathSums` | the semiring and the nodes | nothing | the calls to the semiring, and what its laws make needless | see each sum below |

The first two are one body, `FoldRecursion`, that is told what to remember, and `TreeFold` is that body with nothing to
remember. The last three are worked out here: the general recurrence, `FoldRecurrence`, runs at a vertex about which
nothing is known. It has to ask whether a place is taken, and it is run once for each way the answers can fall. What it
gives is a formula in the results further down: `0` is "no way" and `1` "the empty way" of whatever semiring is used
later, `+` chooses or adds up, `*` extends a way, `w` is the weight of the vertex, and `left` and `right` are the
fold's own results there.

Four LeetCode problems are such sums, and each is solved there by hand, by the general fold and by `BinaryPathSum`:
104 (`Height`), 111 (`NearestLeaf`), 543 (`LongestPath`, less one to count edges) and 124 (`GreatestSum`).

## Size

The number of vertices. It is the sum over every path down, in plus and times, with weight 1.

What the general fold gives after each answer:

| left | right | result |
|---|---|---|
| empty | empty | `1` |
| empty | taken | `1 + right` |
| taken | empty | `1 + left` |
| taken | taken | `1 + left + right` |

The four are one formula, with `0` for the result at an empty place. That holds because adding 0 changes nothing, and neither does multiplying by 1.

In the semiring's own operations, with what may be left out because multiplication distributes over addition:

```csharp
/// <summary>The number of vertices.</summary>
public static int Size(BinaryTreeNode<int>? node)
{
    if (node is null)
    {
        return 0;
    }

    return 1 + Size(node.Left) + Size(node.Right);
}
```

## Height

The number of vertices on the longest path down. It is the sum over every path down, in maximum and plus, with a step as weight.

What the general fold gives after each answer:

| left | right | result |
|---|---|---|
| empty | empty | `w` |
| empty | taken | `w * (1 + right)` |
| taken | empty | `w * (1 + left)` |
| taken | taken | `w * (1 + left + right)` |

The four are one formula, with `1` for the result at an empty place. That holds because adding a value to itself gives that value.

In the semiring's own operations, with what may be left out because no weight is worse than the empty way:

```csharp
/// <summary>The number of vertices on the longest path down.</summary>
public static int Height(BinaryTreeNode<int>? node)
{
    if (node is null)
    {
        return 0;
    }

    return 1 + Math.Max(Height(node.Left), Height(node.Right));
}
```

## HeightAndSize

The height and the size, in one pass. It is the two sums above side by side.

What the general fold gives after each answer:

| left | right | result |
|---|---|---|
| empty | empty | `w` and `1` |
| empty | taken | `w * (1 + right.Height)` and `1 + right.Size` |
| taken | empty | `w * (1 + left.Height)` and `1 + left.Size` |
| taken | taken | `w * (1 + left.Height + right.Height)` and `1 + left.Size + right.Size` |

The four are one formula, with `1` and `0` for the result at an empty place. That holds because adding a value to itself gives that value and adding 0 changes nothing, and neither does multiplying by 1.

In the semiring's own operations, with what may be left out because no weight is worse than the empty way and multiplication distributes over addition:

```csharp
/// <summary>The height and the size, in one pass.</summary>
public static (int Height, int Size) HeightAndSize(BinaryTreeNode<int>? node)
{
    if (node is null)
    {
        return (0, 0);
    }

    var left = HeightAndSize(node.Left);
    var right = HeightAndSize(node.Right);

    return (1 + Math.Max(left.Height, right.Height), 1 + left.Size + right.Size);
}
```

## NearestLeaf

The number of vertices on the shortest path down to a leaf. It is the sum over every path to a leaf, in minimum and plus, with a step as weight.

What the general fold gives after each answer:

| left | right | result |
|---|---|---|
| empty | empty | `w` |
| empty | taken | `w * right` |
| taken | empty | `w * left` |
| taken | taken | `w * (left + right)` |

No value for the empty places makes the four one formula, so 3 cases stay, with `1` for the result at an empty place that is not asked about. That holds because adding 0 changes nothing, and neither does multiplying by 1.

In the semiring's own operations, with what may be left out because adding a value to itself gives that value:

```csharp
/// <summary>The number of vertices on the shortest path down to a leaf.</summary>
public static int NearestLeaf(BinaryTreeNode<int>? node)
{
    if (node is null)
    {
        return 0;
    }

    if (node.Left is not null)
    {
        if (node.Right is not null)
        {
            return 1 + Math.Min(NearestLeaf(node.Left), NearestLeaf(node.Right));
        }

        return 1 + NearestLeaf(node.Left);
    }

    return 1 + NearestLeaf(node.Right);
}
```

## LongestPath

The number of vertices on the longest path down, and on the longest path anywhere. It is the sum over every path, in maximum and plus, with a step as weight.

What the general fold gives after each answer:

| left | right | result |
|---|---|---|
| empty | empty | `w` and `w` |
| empty | taken | `w * (1 + right.Downward)` and `w * (1 + right.Downward) + right.Anywhere` |
| taken | empty | `w * (1 + left.Downward)` and `w * (1 + left.Downward) + left.Anywhere` |
| taken | taken | `w * (1 + left.Downward + right.Downward)` and `w * (1 + left.Downward + (1 + left.Downward) * right.Downward) + (left.Anywhere + right.Anywhere)` |

The four are one formula, with `1` and `1` for the result at an empty place. That holds because adding a value to itself gives that value and no weight is worse than the empty way.

In the semiring's own operations, with what may be left out because no weight is worse than the empty way:

```csharp
/// <summary>The number of vertices on the longest path down, and on the longest path anywhere.</summary>
public static (int Downward, int Anywhere) LongestPath(BinaryTreeNode<int>? node)
{
    if (node is null)
    {
        return (0, 0);
    }

    var left = LongestPath(node.Left);
    var right = LongestPath(node.Right);

    return (1 + Math.Max(left.Downward, right.Downward), Math.Max(1 + left.Downward + right.Downward, Math.Max(left.Anywhere, right.Anywhere)));
}
```

## GreatestSum

The greatest sum on a path down, and on a path anywhere. It is the sum over every path, in maximum and plus, with the vertex's value as weight.

What the general fold gives after each answer:

| left | right | result |
|---|---|---|
| empty | empty | `w` and `w` |
| empty | taken | `w * (1 + right.Downward)` and `w * (1 + right.Downward) + right.Anywhere` |
| taken | empty | `w * (1 + left.Downward)` and `w * (1 + left.Downward) + left.Anywhere` |
| taken | taken | `w * (1 + left.Downward + right.Downward)` and `w * (1 + left.Downward + (1 + left.Downward) * right.Downward) + (left.Anywhere + right.Anywhere)` |

The four are one formula, with `1` and `0` for the result at an empty place. That holds because adding a value to itself gives that value.

In the semiring's own operations, with what may be left out because adding a value to itself gives that value:

```csharp
/// <summary>The greatest sum on a path down, and on a path anywhere.</summary>
public static (int Downward, int Anywhere) GreatestSum(BinaryTreeNode<int>? node)
{
    if (node is null)
    {
        return (0, int.MinValue);
    }

    var left = GreatestSum(node.Left);
    var right = GreatestSum(node.Right);
    var shared1 = Math.Max(0, left.Downward);

    return (node.Value + Math.Max(shared1, right.Downward), Math.Max(node.Value + shared1 + Math.Max(0, right.Downward), Math.Max(left.Anywhere, right.Anywhere)));
}
```
