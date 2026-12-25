using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Relation.Constraint;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Algorithms.Search.ModelCounting;

// Constrained model counting over cardinality constraints (the review of cc92615f, finding 10: the
// computation Minesweeper's inference had written inside its game). Every assignment of boolean
// variables meeting every constraint is counted, by how many variables it makes true, in all and with
// each variable true; CardinalityModels answers from those counts, with or without a total.
//
// The variables fall into parts no constraint joins - the members of each constraint united in a
// disjoint set, a constraint being a hyperedge, so no adjacency lists are built - and a variable in no
// constraint is free. Each part is searched alone by backtracking: its variables tried true and false
// in rising order, a value kept only while every constraint on it can still be met (the members true
// so far within the upper bound, and enough members left open to reach the lower). The parts'
// assignments combine freely, so the counts of all the constrained variables are the parts' counts
// convolved - a product of polynomials in the number true - and a variable's are its part's convolved
// with every other part's, the others' product taken from prefix and suffix products so each part's
// neighbors are convolved once from either side. Free variables are never searched: they are counted
// by binomial coefficients when a total is asked (CardinalityModels).
//
// Exact, and exponential in the largest part at worst; whether such constraints can be met at all is
// NP-complete (Minesweeper's consistency is, Kaye 2000), so no shortcut is exact in general. Many small
// parts cost the sum of their searches, not the product. The exact-cover search (Search/ExactCover) is
// the nearest neighbour: exactly-one constraints over rows, enumerated rather than counted by weight.
/// <summary>Counts the assignments of boolean variables meeting a set of cardinality constraints, by how many variables each makes true.</summary>
public static class CardinalityModelCounting
{
    /// <summary>Counts every assignment of the variables that meets every constraint.</summary>
    /// <param name="variableCount">How many variables there are, numbered from 0.</param>
    /// <param name="constraints">The constraints; a variable in none is free.</param>
    /// <returns>The assignments' counts, all zero when the constraints cannot all be met.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The variable count is negative, or a constraint names a variable past it.</exception>
    public static CardinalityModels Count(int variableCount, ReadOnlySpan<BooleanCardinalityConstraint> constraints)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(variableCount);

        foreach (var constraint in constraints)
        {
            foreach (var member in constraint.Members)
            {
                ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(member, variableCount, nameof(constraints));
            }
        }

        var search = new PartSearch(variableCount, constraints);
        return search.Run();
    }

    // The backtracking state: each constraint, the constraints on each variable, the parts, and one
    // assignment shared by every part's search, since a part reads and writes only its own variables.
    private sealed class PartSearch
    {
        private readonly int _variableCount;
        private readonly BooleanCardinalityConstraint[] _constraints;
        private readonly List<int>[] _constraintsOf;
        private readonly bool[] _assignment;

        public PartSearch(int variableCount, ReadOnlySpan<BooleanCardinalityConstraint> constraints)
        {
            _variableCount = variableCount;
            _constraints = [.. constraints];
            _constraintsOf = new List<int>[variableCount];
            _assignment = new bool[variableCount];

            for (var constraint = 0; constraint < _constraints.Length; constraint++)
            {
                foreach (var member in _constraints[constraint].Members)
                {
                    var of = _constraintsOf[member] ??= [];

                    // A member listed twice is one variable under the constraint once; its count is the sum's.
                    if (of.Count == 0 || of[^1] != constraint)
                    {
                        of.Add(constraint);
                    }
                }
            }
        }

        // Searches each part alone and combines their counts; none at all when a constraint cannot be
        // met, even one with no members, which joins no part.
        public CardinalityModels Run()
        {
            if (!_constraints.All(constraint => constraint.IsSatisfiable))
            {
                return CardinalityModels.None(_variableCount);
            }

            var (parts, freeCount) = Parts();
            var counts = new List<PartCounts>(parts.Count);

            foreach (var part in parts)
            {
                var partCounts = new PartCounts(part);
                Place(part, 0, partCounts);

                if (partCounts.IsEmpty)
                {
                    return CardinalityModels.None(_variableCount);
                }

                counts.Add(partCounts);
            }

            var (holding, holdingWithTrue) = Combine(counts, _variableCount);
            return new CardinalityModels(freeCount, holding, holdingWithTrue);
        }

        // The constrained variables' parts, each constraint's members united, each part's variables in
        // rising order; and how many variables are free.
        private (List<int[]> Parts, int FreeCount) Parts()
        {
            var joined = new DisjointSet(_variableCount);

            foreach (var constraint in _constraints)
            {
                var members = constraint.Members;

                for (var member = 1; member < members.Length; member++)
                {
                    joined.Union(members[0], members[member]);
                }
            }

            var partOfRoot = new Dictionary<int, List<int>>();
            var parts = new List<List<int>>();
            var freeCount = 0;

            for (var variable = 0; variable < _variableCount; variable++)
            {
                if (_constraintsOf[variable] is null)
                {
                    freeCount++;
                    continue;
                }

                var root = joined.Find(variable);

                if (!partOfRoot.TryGetValue(root, out var part))
                {
                    part = [];
                    partOfRoot[root] = part;
                    parts.Add(part);
                }

                part.Add(variable);
            }

            return ([.. parts.Select(part => part.ToArray())], freeCount);
        }

        // Tries both values for the part's next variable, in rising order, counting each complete
        // assignment of the part.
        private void Place(int[] part, int position, PartCounts counts)
        {
            if (position == part.Length)
            {
                counts.Add(_assignment);
                return;
            }

            var variable = part[position];

            foreach (var value in (ReadOnlySpan<bool>)[true, false])
            {
                _assignment[variable] = value;

                if (_constraintsOf[variable].TrueForAll(constraint => IsStillSatisfiable(constraint, variable)))
                {
                    Place(part, position + 1, counts);
                }
            }
        }

        // With the part assigned up to and including the given variable, the constraint can still be
        // met: the members true so far do not exceed its upper bound, and the members still open could
        // bring it to its lower. A constraint's members all lie in one part, assigned in rising order, so
        // a member at or below the variable is assigned and one above it is open.
        private bool IsStillSatisfiable(int constraint, int assigned)
        {
            var bounds = _constraints[constraint];
            var placed = 0;
            var open = 0;

            foreach (var member in bounds.Members)
            {
                if (member > assigned)
                {
                    open++;
                }
                else if (_assignment[member])
                {
                    placed++;
                }
            }

            return placed <= bounds.Upper && placed + open >= bounds.Lower;
        }

        // The constrained variables' assignments by how many are true, in all and with each variable
        // true: a part's assignments go with any of the others', so the counts are the parts' convolved,
        // and a variable's are its part's convolved with every other part's. A free variable has no row.
        private static (BigInteger[] Holding, BigInteger[]?[] HoldingWithTrue) Combine(List<PartCounts> parts, int variableCount)
        {
            var before = new BigInteger[parts.Count + 1][];
            var after = new BigInteger[parts.Count + 1][];
            before[0] = [BigInteger.One];
            after[parts.Count] = [BigInteger.One];

            for (var part = 0; part < parts.Count; part++)
            {
                before[part + 1] = Convolve(before[part], parts[part].Holding);
                after[parts.Count - part - 1] = Convolve(after[parts.Count - part], parts[parts.Count - part - 1].Holding);
            }

            var holdingWithTrue = new BigInteger[]?[variableCount];

            for (var part = 0; part < parts.Count; part++)
            {
                var others = Convolve(before[part], after[part + 1]);

                for (var position = 0; position < parts[part].Variables.Length; position++)
                {
                    holdingWithTrue[parts[part].Variables[position]] = Convolve(others, parts[part].HoldingWithTrue(position));
                }
            }

            return (before[parts.Count], holdingWithTrue);
        }

        // The counts of a sum of two independent choices: entry k adds left[i] right[k - i] over i.
        private static BigInteger[] Convolve(BigInteger[] left, BigInteger[] right)
        {
            var sum = new BigInteger[left.Length + right.Length - 1];

            for (var i = 0; i < left.Length; i++)
            {
                for (var j = 0; j < right.Length; j++)
                {
                    sum[i + j] += left[i] * right[j];
                }
            }

            return sum;
        }
    }

    // One part's complete assignments, counted by how many of its variables each makes true: in all,
    // and with each of the part's variables true.
    //
    // The counts are longs, widened to BigInteger only when combined. Exactness is within that domain,
    // not unrestricted (the owner's qualification, 2026-12-07): each count rises by one per assignment
    // the search visits, so passing long.MaxValue would take some 9.2e18 visits of one part, and the
    // increments are checked, so a run that got there would be refused with OverflowException rather
    // than wrap to a wrong count - exact or refused, as CheckedMinPlus is. Counting a part in big
    // integers throughout is the unrestricted strategy, recorded for when a part could reach the bound.
    private sealed class PartCounts(int[] part)
    {
        // _holding[k]: assignments making k true; _holdingWithTrue[j][k]: those of them with the part's j-th variable true.
        private readonly long[] _holding = new long[part.Length + 1];
        private readonly long[][] _holdingWithTrue = [.. part.Select(_ => new long[part.Length + 1])];

        public int[] Variables => part;

        public bool IsEmpty => Array.TrueForAll(_holding, count => count == 0);

        public BigInteger[] Holding => [.. _holding.Select(count => new BigInteger(count))];

        public BigInteger[] HoldingWithTrue(int position) => [.. _holdingWithTrue[position].Select(count => new BigInteger(count))];

        public void Add(bool[] assignment)
        {
            var trueCount = 0;

            foreach (var variable in part)
            {
                if (assignment[variable])
                {
                    trueCount++;
                }
            }

            _holding[trueCount] = checked(_holding[trueCount] + 1);

            for (var position = 0; position < part.Length; position++)
            {
                if (assignment[part[position]])
                {
                    _holdingWithTrue[position][trueCount] = checked(_holdingWithTrue[position][trueCount] + 1);
                }
            }
        }
    }
}
